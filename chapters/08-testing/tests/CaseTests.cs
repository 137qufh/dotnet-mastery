namespace DotNetMastery.Chapter08.Tests;

public class CaseTests
{
    [Fact]
    public void Merge_sorts_before_it_joins() =>
        Assert.Equal([new Interval(1, 4)], IntervalMerge.Merge([new Interval(3, 4), new Interval(1, 2)]));

    [Fact]
    public void A_range_that_only_touches_the_end_is_absorbed() =>
        Assert.Equal([new Interval(1, 4)], IntervalMerge.Merge([new Interval(1, 3), new Interval(4, 4)]));

    [Fact]
    public void Two_disjoint_pairs_stay_two_ranges() =>
        Assert.Equal(
            [new Interval(1, 1), new Interval(3, 3)],
            IntervalMerge.Merge([new Interval(3, 3), new Interval(1, 1)]));

    [Fact]
    public void Busy_day_ignores_duplicate_mentions_of_the_leader()
    {
        var day = new DateOnly(2026, 4, 4);
        Assert.Equal(day, BusyDay.Earliest([day, day, day]));
    }

    [Fact]
    public void An_earlier_day_with_fewer_entries_loses()
    {
        var early = new DateOnly(2026, 1, 1);
        var late = new DateOnly(2026, 2, 1);
        Assert.Equal(late, BusyDay.Earliest([early, late, late]));
    }

    [Fact]
    public void Band_of_the_inclusive_A_boundary_is_A() =>
        Assert.Equal("A", Grade.Band(90));

    [Fact]
    public void Band_just_below_A_is_B() =>
        Assert.Equal("B", Grade.Band(89));

    [Fact]
    public void Band_just_below_B_is_C() =>
        Assert.Equal("C", Grade.Band(79));

    [Fact]
    public void Band_just_below_C_is_D() =>
        Assert.Equal("D", Grade.Band(69));

    [Fact]
    public void Band_just_below_D_is_F() =>
        Assert.Equal("F", Grade.Band(59));

    [Fact]
    public void Clamp_below_zero_and_above_ten_are_the_ends()
    {
        Assert.Equal(0, CoverageSample.Clamp(-1));
        Assert.Equal(10, CoverageSample.Clamp(11));
    }

    [Fact]
    public void Baseline_top_band() =>
        Assert.Equal("A", Grade.Band(95));

    [Fact]
    public void A_six_sided_roll_with_seed_one_is_stable()
    {
        Assert.Equal(Dice.Roll(new Random(1), 6), Dice.Roll(new Random(1), 6));
    }

    [Fact]
    public void Save_of_already_trimmed_text_is_unchanged()
    {
        var store = new MemoryTextStore();
        Assert.Equal("note", NoteFile.Save(store, "file", "note"));
    }

    [Fact]
    public void Overwrite_does_not_leave_the_old_text()
    {
        var store = new MemoryTextStore();
        NoteFile.Save(store, "file", "old");
        NoteFile.Save(store, "file", "new");
        Assert.Equal("new", store.Read("file"));
    }

    [Fact]
    public void A_fake_notifier_can_record_nothing()
    {
        var notifier = new RecordingNotifier();
        Publisher.Publish(notifier, " ");
        Assert.Empty(notifier.Messages);
    }

    [Fact]
    public void Due_after_several_advances()
    {
        var time = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
        var gate = new DueGate(time);
        var due = new DateTimeOffset(2026, 1, 1, 0, 3, 0, TimeSpan.Zero);
        time.Advance(TimeSpan.FromMinutes(1));
        Assert.False(gate.IsDue(due));
        time.Advance(TimeSpan.FromMinutes(2));
        Assert.True(gate.IsDue(due));
    }

    [Fact]
    public void Render_joins_titles_with_newlines()
    {
        string text = JournalText.Render(new DateOnly(2026, 7, 4), ["one", "two", "three"]);
        Assert.Equal(3, text.Split('\n').Length - 1);
    }

    [Fact]
    public void Contains_is_false_outside_a_point()
    {
        var point = new Interval(8, 8);
        Assert.True(point.Contains(8));
        Assert.False(point.Contains(7));
    }

    [Fact]
    public void Merge_of_one_range_returns_that_range() =>
        Assert.Equal([new Interval(-1, 4)], IntervalMerge.Merge([new Interval(-1, 4)]));

    [Fact]
    public void Planted_merge_of_an_overlap_matches_the_correct_merge()
    {
        Interval[] input = [new Interval(1, 4), new Interval(2, 3)];
        Assert.Equal(IntervalMerge.Merge(input), PlantedMerge.Merge(input));
    }

    [Fact]
    public void A_gap_point_is_outside_both_merged_ranges()
    {
        Interval[] merged = IntervalMerge.Merge([new Interval(1, 2), new Interval(4, 5)]);
        Assert.False(merged[0].Contains(3));
        Assert.False(merged[1].Contains(3));
    }

    [Fact]
    public void Publish_of_trimmed_text_returns_one()
    {
        Assert.Equal(1, Publisher.Publish(new RecordingNotifier(), " ok "));
    }

    [Fact]
    public void NonEmpty_of_a_word_is_true() =>
        Assert.True(CoverageSample.NonEmpty("word"));

    [Fact]
    public void Band_of_one_hundred_is_A() =>
        Assert.Equal("A", Grade.Band(100));

    [Fact]
    public void Band_of_zero_is_F() =>
        Assert.Equal("F", Grade.Band(0));

    [Fact]
    public void A_null_title_list_is_rejected_by_the_stamp()
    {
        var time = new Microsoft.Extensions.Time.Testing.FakeTimeProvider();
        Assert.Throws<ArgumentNullException>(() => JournalText.RenderStamp(time, new DateOnly(2026, 1, 1), null!));
    }
}
