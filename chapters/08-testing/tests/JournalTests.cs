namespace DotNetMastery.Chapter08.Tests;

public class JournalTests
{
    [Fact]
    public void An_empty_log_has_no_busiest_day()
    {
        Assert.Null(BusyDay.Earliest([]));
    }

    [Fact]
    public void A_tie_picks_the_earlier_day()
    {
        DateOnly later = new(2026, 12, 6);
        DateOnly earlier = new(2026, 12, 5);
        Assert.Equal(earlier, BusyDay.Earliest([later, earlier]));
    }

    [Fact]
    public void A_tie_still_picks_the_earlier_day_when_the_later_day_repeats_afterwards()
    {
        DateOnly later = new(2026, 12, 6);
        DateOnly earlier = new(2026, 12, 5);
        Assert.Equal(earlier, BusyDay.Earliest([later, earlier, earlier, later]));
    }

    [Fact]
    public void A_strictly_busier_day_wins_over_an_earlier_quiet_one()
    {
        DateOnly quiet = new(2026, 12, 1);
        DateOnly busy = new(2026, 12, 8);
        Assert.Equal(busy, BusyDay.Earliest([quiet, busy, busy]));
    }

    [Fact]
    public void Null_days_are_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => BusyDay.Earliest(null!));
    }

    [Fact]
    public void Render_lists_titles_under_the_day()
    {
        string text = JournalText.Render(new DateOnly(2026, 12, 5), ["first", "second"]);
        Assert.Equal("day=2026-12-05\n- first\n- second", text);
    }

    [Fact]
    public void Render_rejects_null_titles()
    {
        Assert.Throws<ArgumentNullException>(() => JournalText.Render(new DateOnly(2026, 12, 5), null!));
    }

    [Fact]
    public void The_stamp_uses_the_injected_clock()
    {
        var time = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(new DateTimeOffset(2026, 12, 5, 8, 30, 0, TimeSpan.Zero));
        string text = JournalText.RenderStamp(time, new DateOnly(2026, 12, 5), ["note"]);
        Assert.Contains("generated=2026-12-05T08:30:00Z", text, StringComparison.Ordinal);
    }

    [Fact]
    public void The_stamp_rejects_a_null_clock()
    {
        Assert.Throws<ArgumentNullException>(() => JournalText.RenderStamp(null!, new DateOnly(2026, 12, 5), []));
    }
}
