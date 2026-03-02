using System;
using System.IO;
using System.Threading;
using Guardian.Shared;

namespace Guardian.Service;

public sealed class PolicyManager
{
    private readonly PolicyStore _store = new();
    private readonly ReaderWriterLockSlim _lock = new();
    private FileSystemWatcher? _watcher;

    public Policy Current { get; private set; }

    public PolicyManager()
    {
        Current = _store.LoadOrCreateDefault();
    }

    public void StartWatching()
    {
        Directory.CreateDirectory(AppPaths.BaseDir);

        _watcher = new FileSystemWatcher(AppPaths.BaseDir, Path.GetFileName(AppPaths.PolicyPath))
        {
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.FileName
        };

        _watcher.Changed += (_, __) => Reload();
        _watcher.Created += (_, __) => Reload();
        _watcher.Renamed += (_, __) => Reload();
        _watcher.EnableRaisingEvents = true;
    }

    public Policy Snapshot()
    {
        _lock.EnterReadLock();
        try { return Current; }
        finally { _lock.ExitReadLock(); }
    }

    private void Reload()
    {
        // Simple debounce
        Thread.Sleep(150);

        _lock.EnterWriteLock();
        try
        {
            Current = _store.LoadOrCreateDefault();
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }
}