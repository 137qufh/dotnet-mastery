using NSubstitute;

namespace DotNetMastery.Chapter08.Tests;

public class DrillTests
{
    [Fact]
    public void Nested_ranges_collapse_to_the_outer_one() =>
        Assert.Equal([new Interval(0, 10)], IntervalMerge.Merge([new Interval(0, 10), new Interval(2, 3), new Interval(4, 8)]));

    [Fact]
    public void Three_touching_points_become_one_range() =>
        Assert.Equal([new Interval(1, 3)], IntervalMerge.Merge([new Interval(1, 1), new Interval(2, 2), new Interval(3, 3)]));

    [Fact]
    public void Duplicate_ranges_are_kept_once() =>
        Assert.Equal([new Interval(1, 2)], IntervalMerge.Merge([new Interval(1, 2), new Interval(1, 2)]));

    [Fact]
    public void A_later_range_can_extend_the_end() =>
        Assert.Equal([new Interval(1, 6)], IntervalMerge.Merge([new Interval(1, 3), new Interval(2, 6)]));

    [Fact]
    public void The_planted_merger_leaves_a_known_touching_pair_apart()
    {
        Interval[] input = [new Interval(0, 0), new Interval(1, 1)];
        Assert.Equal(2, PlantedMerge.Merge(input).Length);
        Assert.Single(IntervalMerge.Merge(input));
    }

    [Fact]
    public void The_planted_merger_still_merges_an_overlap() =>
        Assert.Equal([new Interval(1, 4)], PlantedMerge.Merge([new Interval(1, 3), new Interval(3, 4)]));

    [Fact]
    public void One_day_is_its_own_busiest_day()
    {
        var day = new DateOnly(2026, 1, 2);
        Assert.Equal(day, BusyDay.Earliest([day]));
    }

    [Fact]
    public void Three_way_tie_picks_the_earliest()
    {
        var a = new DateOnly(2026, 3, 3);
        var b = new DateOnly(2026, 1, 1);
        var c = new DateOnly(2026, 2, 2);
        Assert.Equal(b, BusyDay.Earliest([a, b, c]));
    }

    [Fact]
    public void Render_with_no_titles_is_only_the_day_line() =>
        Assert.Equal("day=2026-12-05", JournalText.Render(new DateOnly(2026, 12, 5), []));

    [Fact]
    public void A_title_is_not_trimmed_by_render() =>
        Assert.Contains("-  spaced ", JournalText.Render(new DateOnly(2026, 12, 5), [" spaced "]), StringComparison.Ordinal);

    [Fact]
    public void Write_then_read_replaces_the_previous_text()
    {
        var store = new MemoryTextStore();
        store.Write("n", "one");
        store.Write("n", "two");
        Assert.Equal("two", store.Read("n"));
    }

    [Fact]
    public void Read_rejects_a_null_name() =>
        Assert.Throws<ArgumentNullException>(() => new MemoryTextStore().Read(null!));

    [Fact]
    public void Write_rejects_a_null_text() =>
        Assert.Throws<ArgumentNullException>(() => new MemoryTextStore().Write("n", null!));

    [Fact]
    public void Save_rejects_a_null_name() =>
        Assert.Throws<ArgumentNullException>(() => NoteFile.Save(new MemoryTextStore(), null!, "body"));

    [Fact]
    public void Save_rejects_a_null_text() =>
        Assert.Throws<ArgumentNullException>(() => NoteFile.Save(new MemoryTextStore(), "n", null!));

    [Fact]
    public void Two_names_do_not_share_text()
    {
        var store = new MemoryTextStore();
        NoteFile.Save(store, "a", "one");
        NoteFile.Save(store, "b", "two");
        Assert.Equal("one", store.Read("a"));
        Assert.Equal("two", store.Read("b"));
    }

    [Fact]
    public void Publish_of_a_single_space_is_a_skip()
    {
        var notifier = new RecordingNotifier();
        Assert.Equal(0, Publisher.Publish(notifier, " "));
        Assert.Empty(notifier.Messages);
    }

    [Fact]
    public void NSubstitute_records_two_publishes_in_order()
    {
        INotifier notifier = Substitute.For<INotifier>();
        Publisher.Publish(notifier, "a");
        Publisher.Publish(notifier, "b");
        Received.InOrder(() =>
        {
            notifier.Notify("a");
            notifier.Notify("b");
        });
    }

    [Fact]
    public void Advancing_zero_does_not_make_a_future_instant_due()
    {
        var start = new DateTimeOffset(2026, 12, 5, 9, 0, 0, TimeSpan.Zero);
        var time = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(start);
        var gate = new DueGate(time);
        time.Advance(TimeSpan.Zero);
        Assert.False(gate.IsDue(start.AddMinutes(1)));
    }

    [Fact]
    public void A_second_seed_replays_when_constructed_again()
    {
        int[] left = [Dice.Roll(new Random(42), 6), Dice.Roll(new Random(42), 6)];
        Assert.Equal(left[0], left[1]);
    }

    [Fact]
    public void NonEmpty_accepts_whitespace() =>
        Assert.True(CoverageSample.NonEmpty(" "));

    [Fact]
    public void Clamp_of_the_upper_bound_is_the_bound() =>
        Assert.Equal(10, CoverageSample.Clamp(10));

    [Fact]
    public void The_origin_fixture_offset_is_utc()
    {
        var origin = new OriginFixture();
        Assert.Equal(TimeSpan.Zero, origin.Start.Offset);
        Assert.Equal(2026, origin.Start.Year);
    }
}
