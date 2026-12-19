namespace DotNetMastery.Chapter11.Tests;

public class DrillTests
{
    [Fact]
    public void A_carriage_return_title_is_rejected()
    {
        Assert.Equal("Title must not contain a newline.", EntryTitle.Parse("a\rb").Error);
    }

    [Fact]
    public void Success_marks_the_result()
    {
        Result<int> result = Results.Success(3);
        Assert.True(result.IsSuccess);
        Assert.Equal(3, result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void The_store_ids_increase()
    {
        var store = new MemoryEntryStore();
        Assert.Equal(1, store.NextId());
        Assert.Equal(2, store.NextId());
    }

    [Fact]
    public void Find_returns_null_when_the_id_is_absent()
    {
        var store = new MemoryEntryStore();
        Assert.Null(store.Find(1));
    }

    [Fact]
    public void Add_rejects_a_null_entry()
    {
        var store = new MemoryEntryStore();
        Assert.Throws<ArgumentNullException>(() => store.Add(null!));
    }

    [Fact]
    public void Rename_rejects_a_null_store()
    {
        Assert.Throws<ArgumentNullException>(() => EntryCommands.Rename(null!, 1, "ship"));
    }

    [Fact]
    public async Task The_breaker_rejects_a_null_action()
    {
        var gate = new JournalBreaker(TimeProvider.System, new BreakerSettings());
        await Assert.ThrowsAsync<ArgumentNullException>(() => gate.ExecuteAsync<int>(null!, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task The_polly_gate_rejects_a_null_action()
    {
        var gate = new PollyGate(TimeProvider.System, new BreakerSettings());
        await Assert.ThrowsAsync<ArgumentNullException>(() => gate.ExecuteAsync<int>(null!, TestContext.Current.CancellationToken));
    }

    [Fact]
    public void The_breaker_rejects_a_null_clock()
    {
        Assert.Throws<ArgumentNullException>(() => new JournalBreaker(null!, new BreakerSettings()));
    }

    [Fact]
    public async Task Retry_rejects_zero_attempts()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => RetrySchedule.ExecuteAsync(_ => Task.FromResult(1), 0, TestContext.Current.CancellationToken));
    }

    [Fact]
    public void A_negative_first_delay_is_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RetrySchedule.Exponential(TimeSpan.FromMilliseconds(-1), 0));
    }

    [Fact]
    public async Task Hedge_rejects_a_null_signal()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Hedge.RunAsync(_ => Task.FromResult(1), _ => Task.FromResult(2), null!, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Invalidate_rejects_a_blank_key()
    {
        var cache = new StampedeCache();
        Assert.Throws<ArgumentException>(() => cache.Invalidate(" "));
        await Task.CompletedTask;
    }

    [Fact]
    public void Inbox_handle_rejects_a_null_handler()
    {
        var inbox = new Inbox();
        Assert.Throws<ArgumentNullException>(() => inbox.Handle(null!));
    }

    [Fact]
    public void An_empty_inbox_handles_nothing()
    {
        var inbox = new Inbox();
        Assert.Equal(0, inbox.Handle((_, _) => true));
        Assert.Equal(0, inbox.Pending);
    }

    [Fact]
    public void Feature_gate_rejects_a_null_configuration()
    {
        Assert.Throws<ArgumentNullException>(() => FeatureGate.Enabled(null!, "Cache"));
    }

    [Fact]
    public void Aspire_lists_four_local_registrations()
    {
        Assert.Equal(4, AspireBoundary.LocalComposition().Count);
    }

    [Fact]
    public async Task The_typed_client_rejects_a_null_handler()
    {
        Assert.Throws<ArgumentNullException>(() => JournalClients.Build(null!, TimeSpan.FromMinutes(1)));
        await Task.CompletedTask;
    }

    [Fact]
    public void Two_distinct_keys_are_both_applied()
    {
        var inbox = new Inbox();
        inbox.Publish("a", "one");
        inbox.Publish("b", "two");
        Assert.Equal(1, inbox.Handle((_, _) => true));
        Assert.Equal(1, inbox.Handle((_, _) => true));
        Assert.Equal(0, inbox.Pending);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(8)]
    public void Next_ids_cover_the_requested_count(int count)
    {
        var store = new MemoryEntryStore();
        var ids = new List<int>();
        for (int i = 0; i < count; i++)
        {
            ids.Add(store.NextId());
        }

        Assert.Equal(Enumerable.Range(1, count), ids);
    }

    [Theory]
    [InlineData("ship")]
    [InlineData(" note ")]
    [InlineData("a")]
    public void Parsed_titles_are_trimmed(string text)
    {
        Result<EntryTitle> parsed = EntryTitle.Parse(text);
        Assert.Equal(text.Trim(), parsed.Value.Text);
    }
}
