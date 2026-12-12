namespace DotNetMastery.Chapter08.Tests;

public class IntervalTests
{
    [Fact]
    public void Touching_inclusive_ranges_become_one()
    {
        Interval[] merged = IntervalMerge.Merge([new Interval(1, 2), new Interval(3, 4)]);
        Assert.Equal([new Interval(1, 4)], merged);
    }

    [Fact]
    public void Overlapping_ranges_become_one()
    {
        Interval[] merged = IntervalMerge.Merge([new Interval(1, 5), new Interval(3, 4)]);
        Assert.Equal([new Interval(1, 5)], merged);
    }

    [Fact]
    public void A_gap_stays_two_ranges()
    {
        Interval[] merged = IntervalMerge.Merge([new Interval(1, 2), new Interval(4, 5)]);
        Assert.Equal([new Interval(1, 2), new Interval(4, 5)], merged);
    }

    [Fact]
    public void Order_does_not_matter()
    {
        Interval[] forward = IntervalMerge.Merge([new Interval(5, 6), new Interval(1, 2)]);
        Interval[] backward = IntervalMerge.Merge([new Interval(1, 2), new Interval(5, 6)]);
        Assert.Equal(forward, backward);
    }

    [Fact]
    public void Empty_input_is_empty()
    {
        Assert.Empty(IntervalMerge.Merge([]));
    }

    [Fact]
    public void Null_input_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => IntervalMerge.Merge(null!));
    }

    [Fact]
    public void End_before_start_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => new Interval(3, 2));
    }

    [Fact]
    public void Contains_includes_both_ends()
    {
        var interval = new Interval(2, 4);
        Assert.True(interval.Contains(2));
        Assert.True(interval.Contains(4));
        Assert.False(interval.Contains(1));
        Assert.False(interval.Contains(5));
    }

    [Fact]
    public void A_single_point_range_is_kept()
    {
        Assert.Equal([new Interval(0, 0)], IntervalMerge.Merge([new Interval(0, 0)]));
    }

    [Fact]
    public void MaxValue_does_not_overflow_the_touch_check()
    {
        Interval[] merged = IntervalMerge.Merge([new Interval(int.MaxValue - 1, int.MaxValue), new Interval(int.MaxValue, int.MaxValue)]);
        Assert.Equal([new Interval(int.MaxValue - 1, int.MaxValue)], merged);
    }
}
