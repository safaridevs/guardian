using System;
using System.IO;
using System.Text.Json;

namespace Guardian.Shared;

public sealed class PolicyStore
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public Policy LoadOrCreateDefault()
    {
        Directory.CreateDirectory(AppPaths.BaseDir);

        if (!File.Exists(AppPaths.PolicyPath))
        {
            var p = new Policy
            {
                Mode = FilterMode.Blocklist,
                BlockedDomains = new() { "pornhub.com", "tiktok.com" },
                AllowedDomains = new() { "khanacademy.org", "google.com" },
                ParentPin = "1234"
            };
            Save(p);
            return p;
        }

        var json = File.ReadAllText(AppPaths.PolicyPath);
        return JsonSerializer.Deserialize<Policy>(json, JsonOpts) ?? new Policy();
    }

    public void Save(Policy policy)
    {
        Directory.CreateDirectory(AppPaths.BaseDir);
        var json = JsonSerializer.Serialize(policy, JsonOpts);
        File.WriteAllText(AppPaths.PolicyPath, json);
    }
}