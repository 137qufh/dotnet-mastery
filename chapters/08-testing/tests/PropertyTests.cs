using CsCheck;

namespace DotNetMastery.Chapter08.Tests;

public class PropertyTests
{
    private static readonly Gen<Interval> IntervalGen =
        Gen.Int[-3, 3].SelectMany(start => Gen.Int[start, Math.Min(start + 3, 6)].Select(end => new Interval(start, end)));

    [Fact]
    public void Merging_preserves_the_covered_points_and_does_not_leave_gaps()
    {
        IntervalGen.Array[0, 5].Sample(intervals =>
        {
            Interval[] merged = IntervalMerge.Merge(intervals);
            return SamePoints(intervals, merged) && NotTouching(merged);
        });
    }

    [Fact]
    public void Merging_is_idempotent()
    {
        IntervalGen.Array[0, 5].Sample(intervals =>
        {
            Interval[] once = IntervalMerge.Merge(intervals);
            Interval[] twice = IntervalMerge.Merge(once);
            return once.SequenceEqual(twice);
        });
    }

    [Fact]
    public void Adding_intervals_matches_the_covered_point_model()
    {
        Gen<(List<Interval> Actual, HashSet<int> Model)> initial = Gen.Int[0, 0].Select(_ =>
            (new List<Interval>(), new HashSet<int>()));
        GenOperation<List<Interval>, HashSet<int>> add = IntervalGen.Operation<List<Interval>, HashSet<int>>(
            (actual, interval) => actual.Add(interval),
            (model, interval) =>
            {
                for (int point = interval.Start; point <= interval.End; point++)
                {
                    model.Add(point);
                }
            });
        initial.SampleModelBased(add, static (actual, model) => Covered(IntervalMerge.Merge(actual)).SetEquals(model));
    }

    [Fact]
    public void The_planted_merger_shrinks_to_a_touching_pair()
    {
        Gen<Interval> points = Gen.Int[0, 4].Select(point => new Interval(point, point));
        Exception? failure = Record.Exception(() =>
            points.Array[2, 3].Sample(intervals =>
                PlantedMerge.Merge(intervals).SequenceEqual(IntervalMerge.Merge(intervals))));
        Assert.NotNull(failure);
        string text = failure.ToString();
        Assert.Contains("Start = 0, End = 0", text, StringComparison.Ordinal);
        Assert.Contains("Start = 1, End = 1", text, StringComparison.Ordinal);
    }

    private static HashSet<int> Covered(IReadOnlyList<Interval> intervals)
    {
        var points = new HashSet<int>();
        foreach (Interval interval in intervals)
        {
            for (int point = interval.Start; point <= interval.End; point++)
            {
                points.Add(point);
            }
        }

        return points;
    }

    private static bool SamePoints(IReadOnlyList<Interval> left, IReadOnlyList<Interval> right) =>
        Covered(left).SetEquals(Covered(right));

    private static bool NotTouching(Interval[] merged)
    {
        for (int i = 1; i < merged.Length; i++)
        {
            if (merged[i].Start <= merged[i - 1].End + 1)
            {
                return false;
            }
        }

        for (int i = 1; i < merged.Length; i++)
        {
            if (merged[i].Start < merged[i - 1].Start)
            {
                return false;
            }
        }

        return true;
    }
}
