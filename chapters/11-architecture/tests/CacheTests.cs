namespace DotNetMastery.Chapter11.Tests;

public class CacheTests
{
    [Fact]
    public async Task Concurrent_callers_share_one_factory_call()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var cache = new StampedeCache();
        var gate = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        int calls = 0;
        Task<string> Factory(CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref calls);
            return gate.Task.WaitAsync(cancellationToken);
        }

        Task<string> first = cache.GetOrAddAsync("ship", Factory, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1), time, TestContext.Current.CancellationToken);
        Task<string> second = cache.GetOrAddAsync("ship", Factory, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1), time, TestContext.Current.CancellationToken);
        Assert.Equal(1, calls);
        gate.SetResult("ok");
        Assert.Equal("ok", await first);
        Assert.Equal("ok", await second);
    }

    [Fact]
    public async Task A_fresh_value_does_not_call_the_factory_again()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var cache = new StampedeCache();
        int calls = 0;
        Task<string> Factory(CancellationToken _)
        {
            calls++;
            return Task.FromResult("a");
        }

        Assert.Equal("a", await cache.GetOrAddAsync("k", Factory, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1), time, TestContext.Current.CancellationToken));
        time.Advance(TimeSpan.FromSeconds(30));
        Assert.Equal("a", await cache.GetOrAddAsync("k", Factory, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1), time, TestContext.Current.CancellationToken));
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task A_stale_value_is_returned_while_refresh_runs()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var cache = new StampedeCache();
        var gate = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        int calls = 0;
        Task<string> Factory(CancellationToken cancellationToken)
        {
            calls++;
            if (calls == 1)
            {
                return Task.FromResult("a");
            }

            return gate.Task.WaitAsync(cancellationToken);
        }

        Assert.Equal("a", await cache.GetOrAddAsync("k", Factory, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1), time, TestContext.Current.CancellationToken));
        time.Advance(TimeSpan.FromSeconds(90));
        Assert.Equal("a", await cache.GetOrAddAsync("k", Factory, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1), time, TestContext.Current.CancellationToken));
        Assert.Equal(2, calls);
        gate.SetResult("b");
        await cache.DrainAsync();
        Assert.Equal("b", await cache.GetOrAddAsync("k", Factory, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1), time, TestContext.Current.CancellationToken));
        Assert.Equal(2, calls);
    }

    [Fact]
    public async Task An_expired_value_waits_for_the_factory()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var cache = new StampedeCache();
        int calls = 0;
        Assert.Equal("a", await cache.GetOrAddAsync("k", _ =>
        {
            calls++;
            return Task.FromResult("a");
        }, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1), time, TestContext.Current.CancellationToken));
        time.Advance(TimeSpan.FromMinutes(3));
        Assert.Equal("b", await cache.GetOrAddAsync("k", _ =>
        {
            calls++;
            return Task.FromResult("b");
        }, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1), time, TestContext.Current.CancellationToken));
        Assert.Equal(2, calls);
    }

    [Fact]
    public async Task Invalidate_forces_the_next_read_to_call_the_factory()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var cache = new StampedeCache();
        int calls = 0;
        Task<string> Factory(CancellationToken _)
        {
            calls++;
            return Task.FromResult("v" + calls);
        }

        await cache.GetOrAddAsync("k", Factory, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1), time, TestContext.Current.CancellationToken);
        cache.Invalidate("k");
        Assert.Equal("v2", await cache.GetOrAddAsync("k", Factory, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1), time, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task An_empty_key_is_rejected()
    {
        var cache = new StampedeCache();
        await Assert.ThrowsAsync<ArgumentException>(() => cache.GetOrAddAsync(" ", _ => Task.FromResult("a"), TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1), TimeProvider.System, TestContext.Current.CancellationToken));
    }
}
