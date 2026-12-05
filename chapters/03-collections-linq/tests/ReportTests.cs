namespace DotNetMastery.Chapter03.Tests;

public class ReportTests
{
    [Fact]
    public void WithTag_is_deferred_and_ordinal()
    {
        var lines = new List<LogLine> { new("a", "bug", 10) };
        IEnumerable<LogLine> query = JournalReports.WithTag(lines, "bug");
        lines.Add(new LogLine("b", "bug", 5));
        lines.Add(new LogLine("c", "Bug", 7));
        Assert.Equal(2, query.Count());
        Assert.Equal(15, query.Sum(line => line.Minutes));
    }

    [Fact]
    public void Page_materializes_and_ignores_later_appends()
    {
        var lines = new List<LogLine>
        {
            new("a", "bug", 1),
            new("b", "bug", 2),
            new("c", "bug", 3),
        };
        LogLine[] page = JournalReports.Page(lines, 0, 2);
        lines.Add(new LogLine("d", "bug", 4));
        Assert.Equal(2, page.Length);
        Assert.Equal("a", page[0].Title);
        Assert.Equal("b", page[1].Title);
        Assert.Equal([new LogLine("c", "bug", 3)], JournalReports.Page(lines, 1, 2).Take(1).ToArray());
        Assert.Empty(JournalReports.Page(lines, 3, 2));
    }

    [Fact]
    public void TotalMinutes_and_grouped_minutes_sum_checked()
    {
        LogLine[] lines =
        [
            new("a", "bug", 10),
            new("b", "task", 4),
            new("c", "bug", 6),
        ];
        Assert.Equal(20, JournalReports.TotalMinutes(lines));
        Assert.Equal([("bug", 16L), ("task", 4L)], JournalReports.MinutesByTag(lines));
        Assert.Throws<ArgumentOutOfRangeException>(() => JournalReports.TotalMinutes([new("a", "bug", -1)]));
    }

    [Fact]
    public void Page_and_tag_queries_reject_bad_arguments()
    {
        LogLine[] lines = [new("a", "bug", 1)];
        Assert.Throws<ArgumentOutOfRangeException>(() => JournalReports.Page(lines, -1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => JournalReports.Page(lines, 0, 0));
        Assert.Throws<OverflowException>(() => JournalReports.Page(lines, int.MaxValue, 2));
        Assert.Throws<ArgumentNullException>(() => JournalReports.WithTag(null!, "bug"));
        Assert.Throws<ArgumentNullException>(() => JournalReports.WithTag(lines, null!));
        Assert.Throws<ArgumentNullException>(() => JournalReports.MinutesByTag(null!));
    }

    [Fact]
    public void Filtered_page_combines_deferral_and_materialization()
    {
        var lines = new List<LogLine>
        {
            new("a", "bug", 3),
            new("b", "task", 9),
            new("c", "bug", 4),
            new("d", "bug", 5),
        };
        IEnumerable<LogLine> bugs = JournalReports.WithTag(lines, "bug");
        LogLine[] page = JournalReports.Page(bugs, 1, 2);
        Assert.Equal([new LogLine("d", "bug", 5)], page);
        Assert.Equal(5, JournalReports.TotalMinutes(page));
    }
}
