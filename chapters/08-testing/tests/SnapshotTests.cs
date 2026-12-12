namespace DotNetMastery.Chapter08.Tests;

public class SnapshotTests
{
    [Fact]
    public Task A_journal_day_matches_the_verified_text()
    {
        string text = JournalText.Render(new DateOnly(2026, 12, 5), ["alpha", "beta"]);
        return Verify(text).DisableDiff();
    }

    [Fact]
    public Task A_stamp_scrubs_the_clock()
    {
        var time = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(new DateTimeOffset(2026, 12, 5, 8, 30, 0, TimeSpan.Zero));
        string text = JournalText.RenderStamp(time, new DateOnly(2026, 12, 5), ["note"]);
        return Verify(text).DisableDiff().ScrubLinesWithReplace(line => line.StartsWith("generated=", StringComparison.Ordinal) ? "generated=<clock>" : line);
    }
}
