using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

namespace DotNetMastery.Chapter11.Tests;

public class LayerTests
{
    [Fact]
    public void Two_memory_cache_factories_both_run()
    {
        using MemoryCache cache = new(new MemoryCacheOptions());
        int calls = 0;
        cache.GetOrCreate("k", _ =>
        {
            calls++;
            return "a";
        });
        string? second = cache.GetOrCreate("k", _ =>
        {
            calls++;
            return "b";
        });
        Assert.Equal("a", second);
        Assert.Equal(1, calls);
        cache.Remove("k");
        cache.GetOrCreate("other", _ =>
        {
            calls++;
            return "c";
        });
        Assert.Equal(2, calls);
    }

    [Fact]
    public async Task HybridCache_calls_the_factory_once_for_a_repeated_key()
    {
        HybridCache cache = CacheLayers.CreateHybrid();
        int calls = 0;
        string first = await cache.GetOrCreateAsync("k", _ =>
        {
            calls++;
            return new ValueTask<string>("v");
        }, cancellationToken: TestContext.Current.CancellationToken);
        string second = await cache.GetOrCreateAsync("k", _ =>
        {
            calls++;
            return new ValueTask<string>("w");
        }, cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal("v", first);
        Assert.Equal("v", second);
        Assert.Equal(1, calls);
    }

    [Fact]
    public void The_distributed_memory_cache_round_trips_bytes()
    {
        Microsoft.Extensions.Caching.Distributed.IDistributedCache cache = CacheLayers.CreateDistributed();
        cache.Set("k", "ship"u8.ToArray(), new DistributedCacheEntryOptions());
        byte[]? stored = cache.Get("k");
        Assert.Equal("ship"u8.ToArray(), stored);
    }

    [Fact]
    public async Task A_negative_fresh_window_is_rejected()
    {
        var cache = new StampedeCache();
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => cache.GetOrAddAsync("k", _ => Task.FromResult("a"), TimeSpan.FromSeconds(-1), TimeSpan.Zero, TimeProvider.System, TestContext.Current.CancellationToken));
    }
}
