using System.Runtime.CompilerServices;

namespace DotNetMastery.Chapter04.Tests;

public class WeakTests
{
    [Fact]
    public void Set_and_replace_are_visible_while_the_key_is_rooted()
    {
        var cache = new WeakCache();
        var key = new object();
        cache.Set(key, "one");
        Assert.True(cache.TryGet(key, out object? value));
        Assert.Equal("one", value);
        cache.Set(key, "two");
        Assert.True(cache.TryGet(key, out value));
        Assert.Equal("two", value);
    }

    [Fact]
    public void Null_key_or_value_is_rejected()
    {
        var cache = new WeakCache();
        Assert.Throws<ArgumentNullException>(() => cache.Set(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => cache.Set(new object(), null!));
        Assert.Throws<ArgumentNullException>(() => cache.TryGet(null!, out _));
    }

    [Fact]
    public void An_unreachable_key_is_collected_with_its_entry()
    {
        var cache = new WeakCache();
        WeakReference<object> keyRef = Create(cache);
        Collect();
        Assert.False(keyRef.TryGetTarget(out _));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference<object> Create(WeakCache cache)
    {
        var key = new object();
        cache.Set(key, "kept-only-by-the-table");
        Assert.True(cache.TryGet(key, out object? value));
        Assert.Equal("kept-only-by-the-table", value);
        return new WeakReference<object>(key);
    }

    private static void Collect()
    {
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
        GC.WaitForPendingFinalizers();
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
    }
}
