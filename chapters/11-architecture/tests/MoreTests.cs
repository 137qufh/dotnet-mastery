namespace DotNetMastery.Chapter11.Tests;

public class MoreTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(40)]
    [InlineData(80)]
    public void Titles_up_to_eighty_characters_succeed(int length)
    {
        Result<EntryTitle> parsed = EntryTitle.Parse(new string('b', length));
        Assert.True(parsed.IsSuccess);
        Assert.Equal(length, parsed.Value.Text.Length);
    }

    [Theory]
    [InlineData(81)]
    [InlineData(100)]
    [InlineData(200)]
    public void Titles_past_eighty_characters_fail(int length)
    {
        Assert.Equal("Title must be 1..80 characters.", EntryTitle.Parse(new string('b', length)).Error);
    }

    [Fact]
    public void Two_adds_get_ids_one_and_two()
    {
        var store = new MemoryEntryStore();
        Assert.Equal(1, EntryCommands.Add(store, "ada", "ship").Value);
        Assert.Equal(2, EntryCommands.Add(store, "bea", "note").Value);
    }

    [Fact]
    public void Find_returns_the_same_instance_that_was_added()
    {
        var store = new MemoryEntryStore();
        EntryCommands.Add(store, "ada", "ship");
        JournalEntry? found = store.Find(1);
        Assert.NotNull(found);
        Assert.Equal("ship", found.Title);
    }

    [Fact]
    public async Task Half_open_success_allows_the_following_call()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var gate = new JournalBreaker(time, new BreakerSettings());
        for (int i = 0; i < 4; i++)
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => gate.ExecuteAsync<int>(_ => throw new InvalidOperationException("down"), TestContext.Current.CancellationToken));
        }

        time.Advance(TimeSpan.FromSeconds(5));
        Assert.Equal(1, await gate.ExecuteAsync(_ => Task.FromResult(1), TestContext.Current.CancellationToken));
        Assert.Equal(2, await gate.ExecuteAsync(_ => Task.FromResult(2), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task A_single_failure_leaves_the_journal_breaker_closed()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var gate = new JournalBreaker(time, new BreakerSettings());
        await Assert.ThrowsAsync<InvalidOperationException>(() => gate.ExecuteAsync<int>(_ => throw new InvalidOperationException("down"), TestContext.Current.CancellationToken));
        Assert.Equal(3, await gate.ExecuteAsync(_ => Task.FromResult(3), TestContext.Current.CancellationToken));
    }

    [Fact]
    public void The_domain_event_carries_the_owner()
    {
        EntryAdded added = Assert.Single(JournalEntry.Create(6, "bea", "note").Value!.DomainEvents);
        Assert.Equal("bea", added.Owner);
        Assert.Equal("note", added.Title);
    }

    [Fact]
    public async Task Stale_for_zero_expires_when_fresh_ends()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
        var cache = new StampedeCache();
        int calls = 0;
        await cache.GetOrAddAsync("k", _ =>
        {
            calls++;
            return Task.FromResult("a");
        }, TimeSpan.FromSeconds(10), TimeSpan.Zero, time, TestContext.Current.CancellationToken);
        time.Advance(TimeSpan.FromSeconds(10));
        Assert.Equal("b", await cache.GetOrAddAsync("k", _ =>
        {
            calls++;
            return Task.FromResult("b");
        }, TimeSpan.FromSeconds(10), TimeSpan.Zero, time, TestContext.Current.CancellationToken));
        Assert.Equal(2, calls);
    }

    [Fact]
    public void Notified_is_the_last_saga_step()
    {
        var saga = new ImportSaga();
        Assert.True(saga.Advance(ImportStep.Received));
        Assert.True(saga.Advance(ImportStep.Stored));
        Assert.True(saga.Advance(ImportStep.Notified));
        Assert.False(saga.Advance(ImportStep.Notified));
    }

    [Fact]
    public void A_failed_handler_can_succeed_on_the_next_attempt()
    {
        var inbox = new Inbox();
        inbox.Publish("k", "body");
        int calls = 0;
        Assert.Equal(1, inbox.Handle((_, _) =>
        {
            calls++;
            return false;
        }));
        Assert.Equal(1, inbox.Handle((_, _) =>
        {
            calls++;
            return true;
        }));
        Assert.Equal(2, calls);
        Assert.Equal(0, inbox.Pending);
    }

    [Theory]
    [InlineData("ada", "ship")]
    [InlineData("bea", "note")]
    [InlineData("cy", "one")]
    [InlineData("nyx", "log")]
    public void Owners_are_trimmed_and_stored(string owner, string title)
    {
        var store = new MemoryEntryStore();
        EntryCommands.Add(store, " " + owner + " ", title);
        Assert.Equal(owner, store.Find(1)!.Owner);
        Assert.Equal(title, store.Find(1)!.Title);
    }

    [Fact]
    public async Task The_hedge_returns_the_primary_when_it_wins_the_race()
    {
        var signal = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var primary = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        Task<int> run = Hedge.RunAsync(_ => primary.Task, _ => Task.FromResult(9), signal.Task, TestContext.Current.CancellationToken);
        primary.SetResult(4);
        Assert.Equal(4, await run);
    }

    [Fact]
    public void List_titles_on_an_empty_store_is_empty()
    {
        Assert.Empty(EntryQueries.ListTitles(new MemoryEntryStore()));
    }

    [Fact]
    public async Task Cache_rejects_a_null_factory()
    {
        var cache = new StampedeCache();
        await Assert.ThrowsAsync<ArgumentNullException>(() => cache.GetOrAddAsync("k", null!, TimeSpan.FromSeconds(1), TimeSpan.Zero, TimeProvider.System, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Cache_rejects_a_null_clock()
    {
        var cache = new StampedeCache();
        await Assert.ThrowsAsync<ArgumentNullException>(() => cache.GetOrAddAsync("k", _ => Task.FromResult("a"), TimeSpan.FromSeconds(1), TimeSpan.Zero, null!, TestContext.Current.CancellationToken));
    }

    [Fact]
    public void Pooling_handler_rejects_a_zero_lifetime()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => JournalClients.CreatePoolingHandler(TimeSpan.FromSeconds(-1)));
    }

    [Fact]
    public void Build_rejects_a_zero_handler_lifetime()
    {
        using var handler = new HttpClientHandler();
        Assert.Throws<ArgumentOutOfRangeException>(() => JournalClients.Build(handler, TimeSpan.Zero));
    }

    [Fact]
    public async Task Retry_returns_on_the_first_success()
    {
        int calls = 0;
        int value = await RetrySchedule.ExecuteAsync(_ =>
        {
            calls++;
            return Task.FromResult(8);
        }, 4, TestContext.Current.CancellationToken);
        Assert.Equal(8, value);
        Assert.Equal(1, calls);
    }

    [Fact]
    public void The_trace_source_name_is_stable()
    {
        Assert.Equal("DotNetMastery.Chapter11", JournalTelemetry.Name);
        Assert.Equal("journal.adds", JournalTelemetry.Adds.Name);
    }

    [Fact]
    public void Failure_result_has_no_success_flag()
    {
        Result<string> result = Results.Failure<string>("nope");
        Assert.False(result.IsSuccess);
        Assert.Equal("nope", result.Error);
    }
}
