using System;
using System.IO;
using Guardian.Shared;

namespace Guardian.Service;

public sealed class ActivityLogger
{
    private readonly object _lock = new();

    public void Log(string domain, string action, string reason)
    {
        Directory.CreateDirectory(AppPaths.BaseDir);
        var line = $"{DateTimeOffset.Now:o}\t{domain}\t{action}\t{reason}";
        lock (_lock)
        {
            File.AppendAllLines(AppPaths.LogPath, new[] { line });
        }
    }
}