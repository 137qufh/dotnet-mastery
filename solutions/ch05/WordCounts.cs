using System.Collections.Concurrent;

namespace DotNetMastery.Chapter05;

public static class WordCounts
{
    public static Task<IReadOnlyDictionary<string, int>> CountAsync(
        IReadOnlyList<string> words,
        int workers,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(words);
        if (workers < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(workers));
        }

        var counts = new ConcurrentDictionary<string, int>(StringComparer.Ordinal);
        if (words.Count == 0)
        {
            return Task.FromResult<IReadOnlyDictionary<string, int>>(counts);
        }

        int width = Math.Min(workers, words.Count);
        int chunk = (words.Count + width - 1) / width;
        var tasks = new Task[width];
        for (int worker = 0; worker < width; worker++)
        {
            int start = worker * chunk;
            int end = Math.Min(words.Count, start + chunk);
            tasks[worker] = Task.Run(() => CountRange(words, start, end, counts, cancellationToken), cancellationToken);
        }

        return FinishAsync(tasks, counts);
    }

    private static void CountRange(
        IReadOnlyList<string> words,
        int start,
        int end,
        ConcurrentDictionary<string, int> counts,
        CancellationToken cancellationToken)
    {
        for (int i = start; i < end; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string word = words[i] ?? throw new ArgumentNullException(nameof(words));
            counts.AddOrUpdate(word, 1, static (_, count) => count + 1);
        }
    }

    private static async Task<IReadOnlyDictionary<string, int>> FinishAsync(
        Task[] tasks,
        ConcurrentDictionary<string, int> counts)
    {
        await Task.WhenAll(tasks).ConfigureAwait(false);
        return counts;
    }
}
