namespace DotNetMastery.Chapter08.Tests;

public class MoreTests
{
    [Theory]
    [InlineData(1, 1, 2, 2, 1, 2)]
    [InlineData(1, 2, 3, 4, 1, 4)]
    [InlineData(4, 5, 1, 3, 1, 5)]
    public void Two_ranges_merge_when_they_touch(int a0, int a1, int b0, int b1, int s, int e)
    {
        Interval[] merged = IntervalMerge.Merge([new Interval(a0, a1), new Interval(b0, b1)]);
        Assert.Equal([new Interval(s, e)], merged);
    }

    [Theory]
    [InlineData(1, 1, 3, 3)]
    [InlineData(0, 0, 2, 2)]
    [InlineData(-2, -2, 1, 1)]
    public void Two_ranges_stay_apart_when_a_gap_remains(int a0, int a1, int b0, int b1)
    {
        Interval[] merged = IntervalMerge.Merge([new Interval(a0, a1), new Interval(b0, b1)]);
        Assert.Equal(2, merged.Length);
    }

    [Theory]
    [InlineData(2026, 1, 2, 2026, 1, 1)]
    [InlineData(2026, 12, 31, 2026, 1, 1)]
    [InlineData(2024, 2, 29, 2024, 2, 28)]
    public void A_two_day_tie_picks_the_smaller_date(int y1, int m1, int d1, int y2, int m2, int d2)
    {
        var left = new DateOnly(y1, m1, d1);
        var right = new DateOnly(y2, m2, d2);
        DateOnly expected = left < right ? left : right;
        Assert.Equal(expected, BusyDay.Earliest([left, right]));
    }

    [Theory]
    [InlineData("A")]
    [InlineData("B")]
    [InlineData("C")]
    [InlineData("D")]
    [InlineData("F")]
    public void Every_band_letter_is_reached(string band)
    {
        int score = band switch
        {
            "A" => 90,
            "B" => 80,
            "C" => 70,
            "D" => 60,
            _ => 0,
        };
        Assert.Equal(band, Grade.Band(score));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(9, 9)]
    public void Seeded_rolls_repeat(int seed, int sides)
    {
        int first = Dice.Roll(new Random(seed), sides);
        int second = Dice.Roll(new Random(seed), sides);
        Assert.Equal(first, second);
    }

    [Fact]
    public void Merge_of_a_gap_after_a_touch_keeps_two_ranges()
    {
        Interval[] merged = IntervalMerge.Merge([new Interval(1, 1), new Interval(2, 2), new Interval(5, 6)]);
        Assert.Equal([new Interval(1, 2), new Interval(5, 6)], merged);
    }

    [Fact]
    public void A_busier_later_day_beats_an_earlier_single()
    {
        var early = new DateOnly(2026, 1, 1);
        var late = new DateOnly(2026, 6, 1);
        Assert.Equal(late, BusyDay.Earliest([early, late, late, late]));
    }

    [Fact]
    public void Render_stamp_keeps_the_day_line()
    {
        var time = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero));
        string text = JournalText.RenderStamp(time, new DateOnly(2026, 1, 2), []);
        Assert.StartsWith("day=2026-01-02", text, StringComparison.Ordinal);
        Assert.EndsWith("generated=2026-01-02T03:04:05Z", text, StringComparison.Ordinal);
    }

    [Fact]
    public void The_memory_store_treats_names_as_ordinal()
    {
        var store = new MemoryTextStore();
        store.Write("A", "upper");
        store.Write("a", "lower");
        Assert.Equal("upper", store.Read("A"));
        Assert.Equal("lower", store.Read("a"));
    }

    [Fact]
    public void Publish_does_not_notify_when_trim_is_empty()
    {
        var notifier = new RecordingNotifier();
        Assert.Equal(0, Publisher.Publish(notifier, "\n\t"));
        Assert.Empty(notifier.Messages);
    }

    [Fact]
    public void Due_is_false_one_tick_before()
    {
        var due = new DateTimeOffset(2026, 5, 1, 0, 0, 0, TimeSpan.Zero);
        var gate = new DueGate(new Microsoft.Extensions.Time.Testing.FakeTimeProvider(due.AddTicks(-1)));
        Assert.False(gate.IsDue(due));
    }

    [Fact]
    public void Clamp_of_a_negative_is_zero() =>
        Assert.Equal(0, CoverageSample.Clamp(-100));

    [Fact]
    public void NonEmpty_rejects_null_and_accepts_empty()
    {
        Assert.False(CoverageSample.NonEmpty(null));
        Assert.True(CoverageSample.NonEmpty(string.Empty));
    }

    [Fact]
    public void Interval_equality_follows_both_ends()
    {
        Assert.Equal(new Interval(1, 2), new Interval(1, 2));
        Assert.NotEqual(new Interval(1, 2), new Interval(1, 3));
    }

    [Fact]
    public void A_point_inside_a_merged_span_is_contained()
    {
        Interval merged = Assert.Single(IntervalMerge.Merge([new Interval(1, 2), new Interval(3, 5)]));
        Assert.True(merged.Contains(4));
        Assert.False(merged.Contains(6));
    }
}
