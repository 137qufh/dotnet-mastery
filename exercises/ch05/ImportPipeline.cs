namespace DotNetMastery.Chapter05;

public sealed class ImportPipeline<T> : IAsyncDisposable
{
    public ImportPipeline(int capacity, int workers, Func<T, CancellationToken, ValueTask> handle)
    {
        throw new NotImplementedException();
    }

    public ValueTask WriteAsync(T item, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task CompleteAsync()
    {
        throw new NotImplementedException();
    }

    public ValueTask DisposeAsync()
    {
        throw new NotImplementedException();
    }
}
