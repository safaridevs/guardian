using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Guardian.Service;

public sealed class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly PolicyManager _policyManager;
    private readonly DnsProxy _dnsProxy;
    private readonly DnsEnforcer _dnsEnforcer;

    public Worker(
        ILogger<Worker> logger,
        PolicyManager policyManager,
        DnsProxy dnsProxy,
        DnsEnforcer dnsEnforcer)
    {
        _logger = logger;
        _policyManager = policyManager;
        _dnsProxy = dnsProxy;
        _dnsEnforcer = dnsEnforcer;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("GuardianDNS starting...");

        _policyManager.StartWatching();
        await _dnsProxy.StartAsync(stoppingToken);

        // Enforce adapter DNS periodically
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _dnsEnforcer.EnforceDnsToLocalhost();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DNS enforcement failed");
            }

            await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken);
        }

        await _dnsProxy.StopAsync();
        _logger.LogInformation("GuardianDNS stopped.");
    }
}