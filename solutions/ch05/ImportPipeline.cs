using System.Threading.Channels;

namespace DotNetMastery.Chapter05;

public sealed class ImportPipeline<T> : IAsyncDisposable
{
    private readonly Channel<T> _channel;
    private readonly Func<T, CancellationToken, ValueTask> _handle;
    private readonly Task[] _workers;
    private readonly object _gate = new();
    private Task? _completion;
    private int _closed;

    public ImportPipeline(int capacity, int workers, Func<T, CancellationToken, ValueTask> handle)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity));
        }

        if (workers < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(workers));
        }

        ArgumentNullException.ThrowIfNull(handle);
        _handle = handle;
        _channel = Channel.CreateBounded<T>(new BoundedChannelOptions(capacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = workers == 1,
            SingleWriter = false,
        });
        _workers = new Task[workers];
        for (int i = 0; i < workers; i++)
        {
            _workers[i] = Task.Run(WorkerAsync);
        }
    }

    public ValueTask WriteAsync(T item, CancellationToken cancellationToken = default)
    {
        if (Volatile.Read(ref _closed) != 0)
        {
            throw new InvalidOperationException("The pipeline is no longer accepting items.");
        }

        return _channel.Writer.WriteAsync(item, cancellationToken);
    }

    public Task CompleteAsync()
    {
        lock (_gate)
        {
            _completion ??= FinishAsync();
            return _completion;
        }
    }

    public ValueTask DisposeAsync() => new(CompleteAsync());

    private async Task FinishAsync()
    {
        Interlocked.Exchange(ref _closed, 1);
        _channel.Writer.TryComplete();
        await Task.WhenAll(_workers).ConfigureAwait(false);
    }

    private async Task WorkerAsync()
    {
        await foreach (T item in _channel.Reader.ReadAllAsync().ConfigureAwait(false))
        {
            await _handle(item, CancellationToken.None).ConfigureAwait(false);
        }
    }
}
