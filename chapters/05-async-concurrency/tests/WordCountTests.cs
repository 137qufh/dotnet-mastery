namespace DotNetMastery.Chapter05.Tests;

public class WordCountTests
{
    [Fact]
    public async Task Repeated_words_are_counted_with_ordinal_equality()
    {
        IReadOnlyDictionary<string, int> counts = await WordCounts.CountAsync(["Bug", "bug", "bug"], 2);
        Assert.Equal(1, counts["Bug"]);
        Assert.Equal(2, counts["bug"]);
    }

    [Fact]
    public async Task An_empty_list_is_an_empty_dictionary()
    {
        IReadOnlyDictionary<string, int> counts = await WordCounts.CountAsync([], 4);
        Assert.Empty(counts);
    }

    [Fact]
    public async Task One_worker_counts_the_whole_list()
    {
        IReadOnlyDictionary<string, int> counts = await WordCounts.CountAsync(["a", "b", "a"], 1);
        Assert.Equal(2, counts["a"]);
        Assert.Equal(1, counts["b"]);
    }

    [Fact]
    public async Task Bad_arguments_are_rejected()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => WordCounts.CountAsync(null!, 1));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => WordCounts.CountAsync(["a"], 0));
    }

    [Fact]
    public async Task A_null_word_fails_the_count()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => WordCounts.CountAsync(["a", null!], 1));
    }

    [Fact]
    public async Task An_already_cancelled_token_fails()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        await WorkerTests.AssertCanceled(() => WordCounts.CountAsync(["a", "b"], 2, source.Token));
    }
}
