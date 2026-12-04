namespace DotNetMastery.Chapter01;

public sealed class JournalSummary
{
    public JournalSummary(int entryCount, DateOnly? busiestDay, int distinctTagCount)
    {
        if (entryCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(entryCount));
        }

        if (distinctTagCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(distinctTagCount));
        }

        if (entryCount == 0 && busiestDay is not null)
        {
            throw new ArgumentException("An empty journal has no busiest day.", nameof(busiestDay));
        }

        EntryCount = entryCount;
        BusiestDay = busiestDay;
        DistinctTagCount = distinctTagCount;
    }

    public int EntryCount { get; }

    public DateOnly? BusiestDay { get; }

    public int DistinctTagCount { get; }
}
