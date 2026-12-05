namespace DotNetMastery.Chapter03.Tests;

public class LruTests
{
    [Fact]
    public void Set_evicts_the_least_recently_used_key()
    {
        var cache = new LruCache<string, int>(2);
        cache.Set("a", 1);
        cache.Set("b", 2);
        Assert.True(cache.TryGet("a", out int value));
        Assert.Equal(1, value);
        cache.Set("c", 3);
        Assert.False(cache.Contains("b"));
        Assert.True(cache.Contains("a"));
        Assert.True(cache.Contains("c"));
        Assert.Equal(2, cache.Count);
    }

    [Fact]
    public void Contains_does_not_refresh_recency()
    {
        var cache = new LruCache<string, int>(2);
        cache.Set("a", 1);
        cache.Set("b", 2);
        Assert.True(cache.Contains("a"));
        cache.Set("c", 3);
        Assert.False(cache.Contains("a"));
        Assert.True(cache.Contains("b"));
    }

    [Fact]
    public void Set_of_an_existing_key_updates_the_value_and_recency()
    {
        var cache = new LruCache<string, int>(2);
        cache.Set("a", 1);
        cache.Set("b", 2);
        cache.Set("a", 9);
        cache.Set("c", 3);
        Assert.False(cache.Contains("b"));
        Assert.True(cache.TryGet("a", out int value));
        Assert.Equal(9, value);
        Assert.Equal(2, cache.Count);
        Assert.Equal(2, cache.Capacity);
    }

    [Fact]
    public void Capacity_one_keeps_only_the_newest_key()
    {
        var cache = new LruCache<int, string>(1);
        cache.Set(1, "a");
        cache.Set(2, "b");
        Assert.False(cache.TryGet(1, out _));
        Assert.True(cache.TryGet(2, out string? text));
        Assert.Equal("b", text);
    }

    [Fact]
    public void TryGet_miss_does_not_change_eviction_order()
    {
        var cache = new LruCache<string, int>(2);
        cache.Set("a", 1);
        cache.Set("b", 2);
        Assert.False(cache.TryGet("missing", out _));
        cache.Set("c", 3);
        Assert.False(cache.Contains("a"));
        Assert.True(cache.Contains("b"));
    }

    [Fact]
    public void Cache_rejects_a_non_positive_capacity_and_a_null_key()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new LruCache<string, int>(0));
        var cache = new LruCache<string, int>(1);
        Assert.Throws<ArgumentNullException>(() => cache.Set(null!, 1));
        Assert.Throws<ArgumentNullException>(() => cache.TryGet(null!, out _));
        Assert.Throws<ArgumentNullException>(() => cache.Contains(null!));
    }
}
