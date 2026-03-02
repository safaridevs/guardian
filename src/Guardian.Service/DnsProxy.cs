using System;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using ARSoft.Tools.Net;
using ARSoft.Tools.Net.Dns;

namespace Guardian.Service;

public sealed class DnsProxy
{
    private readonly PolicyManager _policyManager;
    private readonly ActivityLogger _logger;

    private DnsServer? _server;

    public DnsProxy(PolicyManager policyManager, ActivityLogger logger)
    {
        _policyManager = policyManager;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken ct)
    {
        try
        {
            // UDP + TCP DNS on localhost
            _server = new ARSoft.Tools.Net.Dns.DnsServer(10, 10);
            _server.QueryReceived += OnQueryReceived;
            _server.Start();
            
            _logger.Log("DNS_PROXY_STARTED", "info", "Service started successfully");
        }
        catch (Exception ex)
        {
            _logger.Log("DNS_PROXY_ERROR", "error", ex.ToString());
            throw;
        }

        return Task.CompletedTask;
    }

    public Task StopAsync()
    {
        _server?.Stop();
        _server = null;
        return Task.CompletedTask;
    }

    private async Task OnQueryReceived(object sender, QueryReceivedEventArgs e)
    {
        var request = e.Query as DnsMessage;
        if (request == null)
            return;

        var question = request.Questions.FirstOrDefault();
        if (question == null)
            return;

        var qName = question.Name.ToString().TrimEnd('.');
        var policy = _policyManager.Snapshot();

        // Pause logic
        if (policy.PauseUntil.HasValue && policy.PauseUntil.Value > DateTimeOffset.Now)
        {
            e.Response = await ForwardAsync(request, policy);
            _logger.Log(qName, "allowed", "paused");
            return;
        }

        // Schedule logic: if not in active window, allow
        if (!IsWithinActiveWindow(policy))
        {
            e.Response = await ForwardAsync(request, policy);
            _logger.Log(qName, "allowed", "outside_schedule");
            return;
        }

        bool blocked = IsBlocked(qName, policy);

        if (blocked)
        {
            var resp = request.CreateResponseInstance();
            resp.ReturnCode = ReturnCode.NxDomain;
            e.Response = resp;
            _logger.Log(qName, "blocked", "policy");
            return;
        }

        e.Response = await ForwardAsync(request, policy);
        _logger.Log(qName, "allowed", "policy");
    }

    private static bool IsBlocked(string qName, Guardian.Shared.Policy policy)
    {
        bool InList(string domain, System.Collections.Generic.List<string> list)
        {
            // Match exact domain or any parent suffix:
            // example: block tiktok.com should also block www.tiktok.com
            domain = domain.ToLowerInvariant();
            return list.Any(item =>
            {
                var d = item.Trim().Trim('.').ToLowerInvariant();
                return domain == d || domain.EndsWith("." + d);
            });
        }

        return policy.Mode switch
        {
            Guardian.Shared.FilterMode.Blocklist => InList(qName, policy.BlockedDomains),
            Guardian.Shared.FilterMode.Allowlist => !InList(qName, policy.AllowedDomains),
            _ => false
        };
    }

    private static bool IsWithinActiveWindow(Guardian.Shared.Policy policy)
    {
        var now = DateTime.Now;
        var day = now.DayOfWeek.ToString().Substring(0, 3); // Mon/Tue...

        foreach (var w in policy.ActiveWindows)
        {
            if (!w.Days.Contains(day, StringComparer.OrdinalIgnoreCase))
                continue;

            if (!TimeSpan.TryParse(w.Start, out var start)) continue;
            if (!TimeSpan.TryParse(w.End, out var end)) continue;

            var t = now.TimeOfDay;

            // Handle windows that cross midnight
            if (start <= end)
            {
                if (t >= start && t <= end) return true;
            }
            else
            {
                if (t >= start || t <= end) return true;
            }
        }
        return false;
    }

    private static async Task<DnsMessage> ForwardAsync(DnsMessage request, Guardian.Shared.Policy policy)
    {
        var upstreamIp = IPAddress.Parse(policy.UpstreamDns);
        var client = new DnsClient(upstreamIp, 2500);

        var question = request.Questions.FirstOrDefault();
        if (question == null)
            return request.CreateResponseInstance();

        var result = await client.ResolveAsync(question.Name, question.RecordType, question.RecordClass);
        return result ?? request.CreateResponseInstance();
    }
}