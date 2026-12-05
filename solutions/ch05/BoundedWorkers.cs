namespace DotNetMastery.Chapter05;

public sealed class BoundedWorkers : IAsyncDisposable
{
    private readonly SemaphoreSlim _slots;
    private readonly CancellationTokenSource _disposed = new();
    private int _disposedFlag;

    public BoundedWorkers(int maxConcurrency)
    {
        if (maxConcurrency < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxConcurrency));
        }

        _slots = new SemaphoreSlim(maxConcurrency, maxConcurrency);
    }

    public Task RunAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(work);
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposedFlag) != 0, this);
        return RunCoreAsync(work, cancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposedFlag, 1) == 0)
        {
            _disposed.Cancel();
        }

        return ValueTask.CompletedTask;
    }

    private async Task RunCoreAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken)
    {
        using CancellationTokenSource linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _disposed.Token);
        await _slots.WaitAsync(linked.Token).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposedFlag) != 0, this);
            await work(linked.Token).ConfigureAwait(false);
        }
        finally
        {
            _slots.Release();
        }
    }
}
