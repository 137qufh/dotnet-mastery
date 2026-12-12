namespace DotNetMastery.Chapter09.Tests;

public class StoreTests
{
    [Fact]
    public void Add_trims_the_title_and_numbers_ids()
    {
        JournalStore store = Store();
        StoredEntry first = store.Add("ada", new DateOnly(2026, 12, 5), "  ship  ", " work ");
        StoredEntry second = store.Add("ada", new DateOnly(2026, 12, 6), "rest", "");
        Assert.Equal("1", first.Id);
        Assert.Equal("2", second.Id);
        Assert.Equal("ship", first.Title);
        Assert.Equal("work", first.Tag);
        Assert.Equal(string.Empty, second.Tag);
    }

    [Fact]
    public void A_blank_title_throws_before_an_id_is_used()
    {
        JournalStore store = Store();
        ArgumentException ex = Assert.Throws<ArgumentException>(() => store.Add("ada", new DateOnly(2026, 12, 5), " ", "work"));
        Assert.Contains("Title is required.", ex.Message, StringComparison.Ordinal);
        Assert.Null(store.Find("1"));
    }

    [Fact]
    public void A_newline_tag_is_rejected()
    {
        JournalStore store = Store();
        Assert.Throws<ArgumentException>(() => store.Add("ada", new DateOnly(2026, 12, 5), "ship", "a\nb"));
    }

    [Fact]
    public void Find_returns_null_for_an_unknown_id()
    {
        Assert.Null(Store().Find("missing"));
    }

    [Fact]
    public void Retitle_replaces_only_the_title()
    {
        JournalStore store = Store();
        store.Add("ada", new DateOnly(2026, 12, 5), "ship", "work");
        Assert.True(store.TryRetitle("1", "  shipped  ", out StoredEntry updated));
        Assert.Equal("shipped", updated.Title);
        Assert.Equal("work", updated.Tag);
        Assert.Equal("ada", updated.Owner);
        Assert.Equal(new DateOnly(2026, 12, 5), updated.Day);
    }

    [Fact]
    public void Retitle_of_a_missing_id_returns_false()
    {
        Assert.False(Store().TryRetitle("1", "ship", out _));
    }

    [Fact]
    public void List_filters_and_orders_by_id()
    {
        JournalStore store = Store();
        store.Add("ada", new DateOnly(2026, 12, 5), "ship", "work");
        store.Add("bea", new DateOnly(2026, 12, 6), "rest", "home");
        store.Add("ada", new DateOnly(2026, 12, 7), "fix", "work");
        IReadOnlyList<StoredEntry> work = store.List("work");
        Assert.Equal(["1", "3"], work.Select(entry => entry.Id).ToArray());
        Assert.Equal(["1", "2", "3"], store.List(null).Select(entry => entry.Id).ToArray());
        Assert.Equal(["1", "2", "3"], store.List("").Select(entry => entry.Id).ToArray());
    }

    [Fact]
    public void The_maximum_is_read_on_each_call()
    {
        var monitor = new MutableLimits(2);
        var store = new JournalStore(monitor, new IdSource());
        Assert.Throws<ArgumentException>(() => store.Add("ada", new DateOnly(2026, 12, 5), "ship", ""));
        monitor.Max = 80;
        Assert.Equal("ship", store.Add("ada", new DateOnly(2026, 12, 5), "ship", "").Title);
    }

    private static JournalStore Store() => new(new MutableLimits(80), new IdSource());

    private sealed class MutableLimits(int max) : IOptionsMonitor<JournalLimits>
    {
        public int Max { get; set; } = max;

        public JournalLimits CurrentValue => new() { MaxTitleLength = Max, SigningKey = JournalFactory.Key };

        public JournalLimits Get(string? name) => CurrentValue;

        public IDisposable? OnChange(Action<JournalLimits, string?> listener) => null;
    }
}
