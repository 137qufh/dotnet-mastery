namespace DotNetMastery.Chapter05;

public sealed class BoundedWorkers : IAsyncDisposable
{
    public BoundedWorkers(int maxConcurrency)
    {
        throw new NotImplementedException();
    }

    public Task RunAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public ValueTask DisposeAsync()
    {
        throw new NotImplementedException();
    }
}
