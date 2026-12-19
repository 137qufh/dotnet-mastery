namespace DotNetMastery.Chapter12.Tests;

public class ListenerTests
{
    [Fact]
    public async Task A_forced_collection_increments_the_gc_listener()
    {
        using var counter = new GcEventCounter();
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
        await counter.WaitForCollectionAsync(TestContext.Current.CancellationToken);
        Assert.True(counter.Starts > 0);
    }

    [Fact]
    public void The_meter_name_is_stable()
    {
        Assert.Equal("DotNetMastery.Chapter12", JournalMetrics.MeterName);
    }

    [Fact]
    public async Task Wait_returns_immediately_after_a_collection_was_seen()
    {
        using var counter = new GcEventCounter();
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
        await counter.WaitForCollectionAsync(TestContext.Current.CancellationToken);
        await counter.WaitForCollectionAsync(TestContext.Current.CancellationToken);
        Assert.True(counter.Starts > 0);
    }

    [Fact]
    public void A_new_counter_starts_at_zero()
    {
        using var counter = new GcEventCounter();
        Assert.Equal(0, counter.Starts);
    }

    [Fact]
    public void Meter_name_is_not_the_chapter_11_source()
    {
        Assert.NotEqual("DotNetMastery.Chapter11", JournalMetrics.MeterName);
    }
}
