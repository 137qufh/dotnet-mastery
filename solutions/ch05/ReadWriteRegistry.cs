namespace DotNetMastery.Chapter05;

public sealed class ReadWriteRegistry : IDisposable
{
    private readonly ReaderWriterLockSlim _lock = new();
    private readonly Dictionary<string, int> _values = new(StringComparer.Ordinal);
    private int _disposed;

    public void Set(string key, int value)
    {
        ArgumentNullException.ThrowIfNull(key);
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        _lock.EnterWriteLock();
        try
        {
            _values[key] = value;
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    public bool TryGet(string key, out int value)
    {
        ArgumentNullException.ThrowIfNull(key);
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        _lock.EnterReadLock();
        try
        {
            return _values.TryGetValue(key, out value);
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    public int Count()
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        _lock.EnterReadLock();
        try
        {
            return _values.Count;
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
        {
            _lock.Dispose();
        }
    }
}
