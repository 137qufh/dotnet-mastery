namespace DotNetMastery.Chapter05.Tests;

public class RegistryTests
{
    [Fact]
    public void Set_then_get_returns_the_value()
    {
        using var registry = new ReadWriteRegistry();
        registry.Set("bug", 3);
        Assert.True(registry.TryGet("bug", out int value));
        Assert.Equal(3, value);
        Assert.Equal(1, registry.Count());
    }

    [Fact]
    public void A_missing_key_is_not_found()
    {
        using var registry = new ReadWriteRegistry();
        Assert.False(registry.TryGet("missing", out int value));
        Assert.Equal(0, value);
        Assert.Equal(0, registry.Count());
    }

    [Fact]
    public void Keys_are_ordinal()
    {
        using var registry = new ReadWriteRegistry();
        registry.Set("Bug", 1);
        Assert.False(registry.TryGet("bug", out _));
    }

    [Fact]
    public void Null_keys_are_rejected()
    {
        using var registry = new ReadWriteRegistry();
        Assert.Throws<ArgumentNullException>(() => registry.Set(null!, 1));
        Assert.Throws<ArgumentNullException>(() => registry.TryGet(null!, out _));
    }

    [Fact]
    public void Dispose_rejects_later_use()
    {
        var registry = new ReadWriteRegistry();
        registry.Dispose();
        Assert.Throws<ObjectDisposedException>(() => registry.Set("a", 1));
        Assert.Throws<ObjectDisposedException>(() => registry.TryGet("a", out _));
        Assert.Throws<ObjectDisposedException>(() => registry.Count());
    }

    [Fact]
    public async Task Concurrent_writers_keep_every_distinct_key()
    {
        using var registry = new ReadWriteRegistry();
        Task[] tasks = new Task[20];
        for (int i = 0; i < tasks.Length; i++)
        {
            int key = i;
            tasks[i] = Task.Run(() => registry.Set(key.ToString(System.Globalization.CultureInfo.InvariantCulture), key));
        }

        await Task.WhenAll(tasks);
        Assert.Equal(20, registry.Count());
        Assert.True(registry.TryGet("7", out int value));
        Assert.Equal(7, value);
    }
}
