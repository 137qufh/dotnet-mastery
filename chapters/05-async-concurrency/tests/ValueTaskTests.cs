namespace DotNetMastery.Chapter05.Tests;

public class ValueTaskTests
{
    [Fact]
    public async Task A_completed_cache_can_be_read_twice()
    {
        var cache = new CompletedCache<int>(42);
        Assert.Equal(42, await cache.ReadAsync());
        Assert.Equal(42, await cache.ReadAsync());
    }

    [Fact]
    public async Task Each_read_returns_the_stored_reference()
    {
        var item = new object();
        var cache = new CompletedCache<object>(item);
        Assert.Same(item, await cache.ReadAsync());
        Assert.Same(item, await cache.ReadAsync());
    }

    [Fact]
    public async Task The_default_value_is_a_legal_cache_entry()
    {
        var cache = new CompletedCache<string?>(null);
        Assert.Null(await cache.ReadAsync());
    }

    [Fact]
    public async Task Two_caches_do_not_share_a_value()
    {
        var first = new CompletedCache<int>(1);
        var second = new CompletedCache<int>(2);
        Assert.Equal(1, await first.ReadAsync());
        Assert.Equal(2, await second.ReadAsync());
    }
}
