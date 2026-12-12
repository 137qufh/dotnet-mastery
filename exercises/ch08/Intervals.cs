namespace DotNetMastery.Chapter08;

public readonly record struct Interval
{
    public Interval(int start, int end)
    {
        throw new NotImplementedException();
    }

    public int Start { get; }

    public int End { get; }

    public bool Contains(int point)
    {
        throw new NotImplementedException();
    }
}

public static class IntervalMerge
{
    public static Interval[] Merge(IReadOnlyList<Interval> intervals)
    {
        throw new NotImplementedException();
    }
}
