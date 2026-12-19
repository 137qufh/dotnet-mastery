using Microsoft.Extensions.Configuration;

namespace DotNetMastery.Chapter11.Tests;

public class CaseTests
{
    [Fact]
    public async Task A_custom_minimum_of_two_opens_after_two_failures()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var settings = new BreakerSettings { MinimumThroughput = 2, FailureRatio = 1 };
        var gate = new JournalBreaker(time, settings);
        await Assert.ThrowsAsync<InvalidOperationException>(() => gate.ExecuteAsync<int>(_ => throw new InvalidOperationException("down"), TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<InvalidOperationException>(() => gate.ExecuteAsync<int>(_ => throw new InvalidOperationException("down"), TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<CircuitOpenException>(() => gate.ExecuteAsync(_ => Task.FromResult(1), TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Polly_gate_rejects_a_null_clock()
    {
        Assert.Throws<ArgumentNullException>(() => new PollyGate(null!, new BreakerSettings()));
    }

    [Fact]
    public void Journal_breaker_rejects_null_settings()
    {
        Assert.Throws<ArgumentNullException>(() => new JournalBreaker(TimeProvider.System, null!));
    }

    [Fact]
    public async Task Invalidate_of_a_missing_key_does_not_throw()
    {
        var cache = new StampedeCache();
        cache.Invalidate("missing");
        Assert.Equal("a", await cache.GetOrAddAsync("missing", _ => Task.FromResult("a"), TimeSpan.FromSeconds(1), TimeSpan.Zero, TimeProvider.System, TestContext.Current.CancellationToken));
    }

    [Fact]
    public void A_missing_distributed_key_is_null()
    {
        Microsoft.Extensions.Caching.Distributed.IDistributedCache cache = CacheLayers.CreateDistributed();
        Assert.Null(cache.Get("missing"));
    }

    [Fact]
    public void A_missing_memory_key_is_null()
    {
        using Microsoft.Extensions.Caching.Memory.MemoryCache cache = new(new Microsoft.Extensions.Caching.Memory.MemoryCacheOptions());
        Assert.False(cache.TryGetValue("missing", out object? value));
        Assert.Null(value);
    }

    [Fact]
    public void Stored_then_notified_is_rejected_from_the_start()
    {
        var saga = new ImportSaga();
        Assert.False(saga.Advance(ImportStep.Notified));
        Assert.Equal(ImportStep.None, saga.Step);
    }

    [Fact]
    public void Rename_failure_names_the_title_rule()
    {
        JournalEntry entry = JournalEntry.Create(1, "ada", "ship").Value!;
        Assert.Equal("Title must be 1..80 characters.", entry.Rename(new string('z', 81)).Error);
    }

    [Fact]
    public async Task Hedge_rejects_a_null_primary()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Hedge.RunAsync<int>(null!, _ => Task.FromResult(1), Task.CompletedTask, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Retry_rejects_a_null_action()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => RetrySchedule.ExecuteAsync<int>(null!, 1, TestContext.Current.CancellationToken));
    }

    [Fact]
    public void The_meter_name_matches_the_activity_source()
    {
        Assert.Equal(JournalTelemetry.Source.Name, JournalTelemetry.Meter.Name);
    }

    [Fact]
    public async Task Two_fresh_keys_keep_independent_values()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var cache = new StampedeCache();
        await cache.GetOrAddAsync("a", _ => Task.FromResult("one"), TimeSpan.FromMinutes(1), TimeSpan.Zero, time, TestContext.Current.CancellationToken);
        await cache.GetOrAddAsync("b", _ => Task.FromResult("two"), TimeSpan.FromMinutes(1), TimeSpan.Zero, time, TestContext.Current.CancellationToken);
        Assert.Equal("one", await cache.GetOrAddAsync("a", _ => Task.FromResult("no"), TimeSpan.FromMinutes(1), TimeSpan.Zero, time, TestContext.Current.CancellationToken));
        Assert.Equal("two", await cache.GetOrAddAsync("b", _ => Task.FromResult("no"), TimeSpan.FromMinutes(1), TimeSpan.Zero, time, TestContext.Current.CancellationToken));
    }

    [Fact]
    public void A_negative_id_is_rejected()
    {
        Assert.Equal("Id must be positive.", JournalEntry.Create(-3, "ada", "ship").Error);
    }

    [Fact]
    public void Owner_whitespace_is_trimmed()
    {
        Assert.Equal("ada", JournalEntry.Create(1, "\tada\t", "ship").Value!.Owner);
    }

    [Theory]
    [InlineData("yes")]
    [InlineData("1")]
    [InlineData("on")]
    [InlineData("True ")]
    public void Only_the_word_true_enables_a_flag(string value)
    {
        Microsoft.Extensions.Configuration.IConfiguration configuration = new Microsoft.Extensions.Configuration.ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Features:Cache"] = value })
            .Build();
        Assert.False(FeatureGate.Enabled(configuration, "Cache"));
    }

    [Fact]
    public async Task The_open_exception_names_the_circuit()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var gate = new JournalBreaker(time, new BreakerSettings { MinimumThroughput = 1, FailureRatio = 0 });
        await Assert.ThrowsAsync<InvalidOperationException>(() => gate.ExecuteAsync<int>(_ => throw new InvalidOperationException("down"), TestContext.Current.CancellationToken));
        CircuitOpenException ex = await Assert.ThrowsAsync<CircuitOpenException>(() => gate.ExecuteAsync(_ => Task.FromResult(1), TestContext.Current.CancellationToken));
        Assert.Contains("circuit is open", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Memory_store_find_does_not_confuse_ids()
    {
        var store = new MemoryEntryStore();
        EntryCommands.Add(store, "ada", "ship");
        EntryCommands.Add(store, "bea", "note");
        Assert.Equal("note", store.Find(2)!.Title);
        Assert.Equal("ship", store.Find(1)!.Title);
    }

    [Fact]
    public async Task Drain_on_an_empty_cache_completes()
    {
        var cache = new StampedeCache();
        await cache.DrainAsync();
    }

    [Fact]
    public void Inbox_pending_starts_at_zero()
    {
        Assert.Equal(0, new Inbox().Pending);
    }

    [Fact]
    public void Saga_starts_at_none()
    {
        Assert.Equal(ImportStep.None, new ImportSaga().Step);
    }

    [Fact]
    public async Task A_pooling_handler_of_one_second_keeps_that_lifetime()
    {
        using SocketsHttpHandler handler = JournalClients.CreatePoolingHandler(TimeSpan.FromSeconds(1));
        Assert.Equal(TimeSpan.FromSeconds(1), handler.PooledConnectionLifetime);
        await Task.CompletedTask;
    }

    [Fact]
    public void Commands_do_not_share_static_state()
    {
        var first = new MemoryEntryStore();
        var second = new MemoryEntryStore();
        EntryCommands.Add(first, "ada", "ship");
        Assert.Empty(EntryQueries.ListTitles(second));
    }

    [Fact]
    public void Domain_events_survive_a_failed_rename()
    {
        JournalEntry entry = JournalEntry.Create(1, "ada", "ship").Value!;
        entry.Rename(" ");
        Assert.Equal("ship", Assert.Single(entry.DomainEvents).Title);
    }

    [Fact]
    public async Task Exponential_attempt_zero_is_the_base_delay()
    {
        Assert.Equal(TimeSpan.FromSeconds(1), RetrySchedule.Exponential(TimeSpan.FromSeconds(1), 0));
        await Task.CompletedTask;
    }
}
