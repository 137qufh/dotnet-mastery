namespace DotNetMastery.Chapter08.Tests;

internal static class PlantedMerge
{
    public static Interval[] Merge(IReadOnlyList<Interval> intervals)
    {
        if (intervals.Count == 0)
        {
            return [];
        }

        var ordered = intervals.OrderBy(item => item.Start).ThenBy(item => item.End).ToArray();
        var merged = new List<Interval>();
        int start = ordered[0].Start;
        int end = ordered[0].End;
        for (int i = 1; i < ordered.Length; i++)
        {
            Interval next = ordered[i];
            // Planted bug: touching inclusive ranges are left apart.
            // [1,2] and [3,4] overlap none of each other's points, but they form [1,4].
            if (next.Start <= end)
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
}
