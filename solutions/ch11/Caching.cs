namespace DotNetMastery.Chapter11.Caching;

public sealed class StampedeCache
{
    private readonly ConcurrentDictionary<string, Slot> slots = new(StringComparer.Ordinal);

    public Task<string> GetOrAddAsync(
        string key,
        Func<CancellationToken, Task<string>> factory,
        TimeSpan freshFor,
        TimeSpan staleFor,
        TimeProvider time,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(time);
        if (freshFor < TimeSpan.Zero || staleFor < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(freshFor));
        }

        return GetCore(key, factory, freshFor, staleFor, time, cancellationToken);
    }

    public void Invalidate(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        slots.TryRemove(key, out _);
    }

    public Task DrainAsync()
    {
        Task[] flights = slots.Values.Select(slot => slot.Flight ?? Task.CompletedTask).ToArray();
        return Task.WhenAll(flights);
    }

    private async Task<string> GetCore(
        string key,
        Func<CancellationToken, Task<string>> factory,
        TimeSpan freshFor,
        TimeSpan staleFor,
        TimeProvider time,
        CancellationToken cancellationToken)
    {
        Slot slot = slots.GetOrAdd(key, static _ => new Slot());
        DateTimeOffset now = time.GetUtcNow();
        lock (slot.Gate)
        {
            if (slot.Value is not null && now < slot.FreshUntil)
            {
                return slot.Value;
            }

            if (slot.Value is not null && now < slot.StaleUntil)
            {
                if (slot.Flight is null || slot.Flight.IsCompleted)
                {
                    slot.Flight = Refresh(slot, factory, freshFor, staleFor, time, cancellationToken);
                }

                return slot.Value;
            }

            if (slot.Flight is { IsCompleted: false })
            {
                // A caller is already producing the value.
            }
            else
            {
                slot.Flight = Refresh(slot, factory, freshFor, staleFor, time, cancellationToken);
            }
        }

        return await slot.Flight!.ConfigureAwait(false);
    }

    private static async Task<string> Refresh(
        Slot slot,
        Func<CancellationToken, Task<string>> factory,
        TimeSpan freshFor,
        TimeSpan staleFor,
        TimeProvider time,
        CancellationToken cancellationToken)
    {
        string value = await factory(cancellationToken).ConfigureAwait(false);
        DateTimeOffset storedAt = time.GetUtcNow();
        lock (slot.Gate)
        {
            slot.Value = value;
            slot.FreshUntil = storedAt + freshFor;
            slot.StaleUntil = slot.FreshUntil + staleFor;
        }

        return value;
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
        return new MemoryCache(new MemoryCacheOptions());
    }

    public static HybridCache CreateHybrid()
    {
        var services = new ServiceCollection();
        services.AddHybridCache();
        return services.BuildServiceProvider().GetRequiredService<HybridCache>();
    }

    public static Microsoft.Extensions.Caching.Distributed.IDistributedCache CreateDistributed()
    {
        var services = new ServiceCollection();
        services.AddDistributedMemoryCache();
        return services.BuildServiceProvider().GetRequiredService<Microsoft.Extensions.Caching.Distributed.IDistributedCache>();
    }
}
