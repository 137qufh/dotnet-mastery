namespace DotNetMastery.Capstone.Tests;

public class SnapshotTests
{
    [Fact]
    public Task A_days_report_matches_the_verified_text()
    {
        string text = ReportText.Format("2026-12-05", ["alpha", "beta"]);
        return Verify(text).DisableDiff();
    }
}
