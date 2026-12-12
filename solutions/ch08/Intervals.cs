namespace DotNetMastery.Chapter08;

public readonly record struct Interval
{
    public Interval(int start, int end)
    {
        if (end < start)
        {
            throw new ArgumentException("End is before start.", nameof(end));
        }

        Start = start;
        End = end;
    }

    public int Start { get; }

    public int End { get; }

    public bool Contains(int point) => point >= Start && point <= End;
}

public static class IntervalMerge
{
    public static Interval[] Merge(IReadOnlyList<Interval> intervals)
    {
        ArgumentNullException.ThrowIfNull(intervals);
        if (intervals.Count == 0)
        {
            return [];
        }

        var ordered = intervals.OrderBy(item => item.Start).ThenBy(item => item.End).ToArray();
        var merged = new List<Interval>(ordered.Length);
        int start = ordered[0].Start;
        int end = ordered[0].End;
        for (int i = 1; i < ordered.Length; i++)
        {
            Interval next = ordered[i];
            if (Touches(end, next.Start))
            {
                if (next.End > end)
                {
                    end = next.End;
                }
            }
            else
            {
                merged.Add(new Interval(start, end));
                start = next.Start;
                end = next.End;
            }
        }

        merged.Add(new Interval(start, end));
        return merged.ToArray();
    }

    // Inclusive ranges that touch at an integer, such as [1,2] and [3,4], are one range.
    internal static bool Touches(int end, int nextStart) =>
        end == int.MaxValue || nextStart <= end + 1;
}
