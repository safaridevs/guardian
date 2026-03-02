using System;
using System.Diagnostics;

namespace Guardian.Service;

public sealed class DnsEnforcer
{
    public void EnforceDnsToLocalhost()
    {
        // Sets DNS on all adapters with status "Up"
        // Requires admin. Running as Windows Service (LocalSystem) is fine.
        var script =
            "Get-NetAdapter | Where-Object {$_.Status -eq 'Up'} | " +
            "ForEach-Object { Set-DnsClientServerAddress -InterfaceIndex $_.InterfaceIndex -ServerAddresses 127.0.0.1 }";

        RunPowerShell(script);
    }

    private static void RunPowerShell(string script)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{script}\"",
            CreateNoWindow = true,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        using var p = Process.Start(psi);
        if (p == null) throw new InvalidOperationException("Failed to start PowerShell");

        p.WaitForExit(5000);
        // You can capture output/errors if you want
    }
}