namespace DotNetMastery.Chapter11.Tests;

public class TableTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    [InlineData("\n")]
    public void Blank_titles_all_say_required(string text)
    {
        Assert.Equal("Title is required.", EntryTitle.Parse(text).Error);
    }

    [Theory]
    [InlineData(1, "ship")]
    [InlineData(2, "note")]
    [InlineData(3, "log")]
    public void Each_added_title_is_listed(int ignored, string title)
    {
        var store = new MemoryEntryStore();
        EntryCommands.Add(store, "ada", title);
        Assert.Equal([title], EntryQueries.ListTitles(store));
        _ = ignored;
    }

    [Theory]
    [InlineData("a")]
    [InlineData("ab")]
    [InlineData("ship")]
    [InlineData("note")]
    [InlineData("log")]
    [InlineData("work")]
    [InlineData("home")]
    [InlineData("plain")]
    [InlineData("alpha")]
    [InlineData("beta")]
    [InlineData("gamma")]
    [InlineData("delta")]
    [InlineData("entry")]
    [InlineData("journal")]
    [InlineData("cache")]
    [InlineData("trace")]
    public void Short_titles_round_trip(string text)
    {
        Assert.Equal(text, EntryTitle.Parse(text).Value.Text);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(5)]
    public async Task Retry_attempts_match_the_limit_when_every_call_fails(int attempts)
    {
        int calls = 0;
        await Assert.ThrowsAsync<InvalidOperationException>(() => RetrySchedule.ExecuteAsync<int>(_ =>
        {
            calls++;
            throw new InvalidOperationException("down");
        }, attempts, TestContext.Current.CancellationToken));
        Assert.Equal(attempts, calls);
    }
}
