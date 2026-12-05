namespace DotNetMastery.Chapter04;

public sealed class CounterResource : IDisposable
{
    public int DisposeCalls { get; private set; }

    public bool IsDisposed => throw new NotImplementedException();

    public void Use()
    {
        throw new NotImplementedException();
    }

    public void Dispose()
    {
        throw new NotImplementedException();
    }
}

public class Gate : IDisposable
{
    public int ManagedReleases { get; private set; }

    public bool IsDisposed => throw new NotImplementedException();

#pragma warning disable CA1816 // Stub throws; the solution calls SuppressFinalize.
    public void Dispose()
    {
        throw new NotImplementedException();
    }
#pragma warning restore CA1816

    protected virtual void Dispose(bool disposing)
    {
        throw new NotImplementedException();
    }
}

public sealed class AsyncCounter : IAsyncDisposable
{
    public int DisposeCalls { get; private set; }

    public ValueTask DisposeAsync()
    {
        throw new NotImplementedException();
    }
}
