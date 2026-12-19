using Microsoft.Extensions.Configuration;

namespace DotNetMastery.Chapter11.Tests;

public class EdgeTests
{
    [Fact]
    public void Rename_of_the_same_title_still_emits_an_event()
    {
        JournalEntry entry = JournalEntry.Create(2, "ada", "ship").Value!;
        entry.Rename("ship");
        Assert.Equal(2, entry.DomainEvents.Count);
    }

    [Fact]
    public async Task A_closed_breaker_returns_the_value()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var gate = new JournalBreaker(time, new BreakerSettings());
        Assert.Equal("ok", await gate.ExecuteAsync(_ => Task.FromResult("ok"), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Polly_returns_the_value_while_closed()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var gate = new PollyGate(time, new BreakerSettings());
        Assert.Equal("ok", await gate.ExecuteAsync(_ => Task.FromResult("ok"), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Different_cache_keys_do_not_share_a_flight()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var cache = new StampedeCache();
        int calls = 0;
        await cache.GetOrAddAsync("a", _ =>
        {
            calls++;
            return Task.FromResult("a");
        }, TimeSpan.FromMinutes(1), TimeSpan.Zero, time, TestContext.Current.CancellationToken);
        await cache.GetOrAddAsync("b", _ =>
        {
            calls++;
            return Task.FromResult("b");
        }, TimeSpan.FromMinutes(1), TimeSpan.Zero, time, TestContext.Current.CancellationToken);
        Assert.Equal(2, calls);
    }

    [Fact]
    public void The_saga_rejects_a_repeat_of_the_current_step()
    {
        var saga = new ImportSaga();
        Assert.True(saga.Advance(ImportStep.Received));
        Assert.False(saga.Advance(ImportStep.Received));
        Assert.Equal(ImportStep.Received, saga.Step);
    }

    [Fact]
    public async Task Retry_does_not_swallow_a_different_exception()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => RetrySchedule.ExecuteAsync<int>(_ => throw new ArgumentException("no"), 3, TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Publish_rejects_a_null_body()
    {
        var inbox = new Inbox();
        Assert.Throws<ArgumentNullException>(() => inbox.Publish("key", null!));
    }

    [Theory]
    [InlineData("Cache", "true", true)]
    [InlineData("Imports", "true", true)]
    [InlineData("Imports", "no", false)]
    [InlineData("Traces", "false", false)]
    public void Each_flag_is_read_from_its_own_key(string name, string value, bool enabled)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Features:" + name] = value })
            .Build();
        Assert.Equal(enabled, FeatureGate.Enabled(configuration, name));
    }
}
