namespace DotNetMastery.Chapter04;

public sealed class CounterResource : IDisposable
{
    private bool _disposed;

    public int DisposeCalls { get; private set; }

    public bool IsDisposed => _disposed;

    public void Use()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        DisposeCalls++;
    }
}

public class Gate : IDisposable
{
    private bool _disposed;

    public int ManagedReleases { get; private set; }

    public bool IsDisposed => _disposed;

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (disposing)
        {
            ManagedReleases++;
        }
    }
}

public sealed class AsyncCounter : IAsyncDisposable
{
    private bool _disposed;

    public int DisposeCalls { get; private set; }

    public ValueTask DisposeAsync()
    {
        if (!_disposed)
        {
            _disposed = true;
            DisposeCalls++;
        }

        return ValueTask.CompletedTask;
    }
}
