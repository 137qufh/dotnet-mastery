namespace DotNetMastery.Chapter11.Caching;

public sealed class StampedeCache
{
    public Task<string> GetOrAddAsync(
        string key,
        Func<CancellationToken, Task<string>> factory,
        TimeSpan freshFor,
        TimeSpan staleFor,
        TimeProvider time,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public void Invalidate(string key)
    {
        throw new NotImplementedException();
    }

    public Task DrainAsync()
    {
        throw new NotImplementedException();
    }

    private Task<string> GetCore(
        string key,
        Func<CancellationToken, Task<string>> factory,
        TimeSpan freshFor,
        TimeSpan staleFor,
        TimeProvider time,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static Task<string> Refresh(
        Slot slot,
        Func<CancellationToken, Task<string>> factory,
        TimeSpan freshFor,
        TimeSpan staleFor,
        TimeProvider time,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private sealed class Slot
    {
        public object Gate { get; } = new();

        public string? Value { get; set; }

        public DateTimeOffset FreshUntil { get; set; }

        public DateTimeOffset StaleUntil { get; set; }

        public Task<string>? Flight { get; set; }
    }
}

public static class CacheLayers
{
    public static IMemoryCache CreateMemory()
    {
        throw new NotImplementedException();
    }

    public static HybridCache CreateHybrid()
    {
        throw new NotImplementedException();
    }

    public static Microsoft.Extensions.Caching.Distributed.IDistributedCache CreateDistributed()
    {
        throw new NotImplementedException();
    }
}
