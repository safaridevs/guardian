using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Guardian.Shared;

namespace Guardian.Tray;

public sealed class TrayAppContext : ApplicationContext
{
    private readonly NotifyIcon _tray;
    private readonly PolicyStore _store = new();
    private Policy _policy;

    public TrayAppContext()
    {
        _policy = _store.LoadOrCreateDefault();

        var menu = new ContextMenuStrip();
        menu.Items.Add("Open Policy File", null, (_, __) => OpenPolicy());
        menu.Items.Add("Add Blocked Domain...", null, (_, __) => AddBlocked());
        menu.Items.Add("Pause 10 minutes (PIN)...", null, (_, __) => Pause10());
        menu.Items.Add("View Activity Log", null, (_, __) => OpenLog());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, __) => ExitThread());

        _tray = new NotifyIcon
        {
            Text = "GuardianDNS",
            Visible = true,
            Icon = System.Drawing.SystemIcons.Shield,
            ContextMenuStrip = menu
        };

        _tray.DoubleClick += (_, __) => OpenPolicy();
    }

    private void OpenPolicy()
    {
        Directory.CreateDirectory(AppPaths.BaseDir);
        Process.Start(new ProcessStartInfo
        {
            FileName = AppPaths.PolicyPath,
            UseShellExecute = true
        });
    }

    private void OpenLog()
    {
        Directory.CreateDirectory(AppPaths.BaseDir);
        if (!File.Exists(AppPaths.LogPath)) File.WriteAllText(AppPaths.LogPath, "");
        Process.Start(new ProcessStartInfo
        {
            FileName = AppPaths.LogPath,
            UseShellExecute = true
        });
    }

    private void AddBlocked()
    {
        _policy = _store.LoadOrCreateDefault();

        var input = Microsoft.VisualBasic.Interaction.InputBox(
            "Enter a domain to block (example: tiktok.com):",
            "Add Blocked Domain",
            "");

        if (string.IsNullOrWhiteSpace(input)) return;

        var domain = input.Trim().Trim('.').ToLowerInvariant();
        if (!_policy.BlockedDomains.Contains(domain))
        {
            _policy.BlockedDomains.Add(domain);
            _policy.BlockedDomains = _policy.BlockedDomains.Distinct().OrderBy(x => x).ToList();
            _store.Save(_policy);
            MessageBox.Show($"Blocked: {domain}\n\nPolicy saved.", "GuardianDNS");
        }
    }

    private void Pause10()
    {
        _policy = _store.LoadOrCreateDefault();

        var pin = Microsoft.VisualBasic.Interaction.InputBox(
            "Enter Parent PIN to pause filtering for 10 minutes:",
            "Parent PIN Required",
            "");

        if (pin != _policy.ParentPin)
        {
            MessageBox.Show("Incorrect PIN.", "GuardianDNS");
            return;
        }

        _policy.PauseUntil = DateTimeOffset.Now.AddMinutes(10);
        _store.Save(_policy);

        MessageBox.Show("Filtering paused for 10 minutes.", "GuardianDNS");
    }

    protected override void ExitThreadCore()
    {
        _tray.Visible = false;
        _tray.Dispose();
        base.ExitThreadCore();
    }
}