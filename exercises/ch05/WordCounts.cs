namespace DotNetMastery.Chapter05;

public static class WordCounts
{
    public static Task<IReadOnlyDictionary<string, int>> CountAsync(
        IReadOnlyList<string> words,
        int workers,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
