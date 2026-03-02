using System;
using System.Collections.Generic;

namespace Guardian.Shared;

public enum FilterMode
{
    Blocklist,
    Allowlist
}

public sealed class Policy
{
    public FilterMode Mode { get; set; } = FilterMode.Blocklist;

    // Basic rules
    public List<string> BlockedDomains { get; set; } = new();
    public List<string> AllowedDomains { get; set; } = new();

    // Schedule windows when filtering is active (local time)
    public List<ScheduleWindow> ActiveWindows { get; set; } = new()
    {
        // Default: always on
        new ScheduleWindow { Days = new() { "Mon","Tue","Wed","Thu","Fri","Sat","Sun" }, Start = "00:00", End = "23:59" }
    };

    // Pause filtering until a time (optional)
    public DateTimeOffset? PauseUntil { get; set; } = null;

    // Upstream resolver
    public string UpstreamDns { get; set; } = "1.1.1.1"; // Cloudflare

    // Parent PIN (MVP: hashed is better; keep plain ONLY for your first local test)
    public string ParentPin { get; set; } = "1234";
}

public sealed class ScheduleWindow
{
    // Days like: Mon Tue Wed Thu Fri Sat Sun
    public List<string> Days { get; set; } = new();
    public string Start { get; set; } = "00:00"; // HH:mm
    public string End { get; set; } = "23:59";   // HH:mm
}