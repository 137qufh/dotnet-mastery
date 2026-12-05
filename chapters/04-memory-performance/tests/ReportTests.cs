namespace DotNetMastery.Chapter04.Tests;

public class ReportTests
{
    [Fact]
    public void SumForTag_adds_only_matching_lines()
    {
        string document = "fix parser,bug,12\nwrite tests,task,4\r\nreview,bug,3\n";
        Assert.Equal(15, ReportText.SumForTag(document, "bug"));
        Assert.Equal(4, ReportText.SumForTag(document, "task"));
        Assert.Equal(0, ReportText.SumForTag(document, "missing"));
    }

    [Fact]
    public void SumForTag_skips_blank_lines_and_rejects_a_bad_line()
    {
        Assert.Equal(2, ReportText.SumForTag("\n\na,bug,2\n\n", "bug"));
        Assert.Throws<FormatException>(() => ReportText.SumForTag("a,bug,nope", "bug"));
        Assert.Throws<ArgumentException>(() => ReportText.SumForTag("a,bug,1", ""));
        Assert.Equal(0, ReportText.SumForTag("", "bug"));
    }

    [Fact]
    public void Carriage_return_alone_separates_lines()
    {
        Assert.Equal(3, ReportText.SumForTag("a,bug,1\rb,bug,2", "bug"));
    }

    [Fact]
    public void Trailing_space_after_minutes_is_ignored()
    {
        Span<char> title = stackalloc char[8];
        Span<char> tag = stackalloc char[8];
        Assert.True(LineParser.TryParse("a,b,1 ", title, tag, out _, out _, out int minutes));
        Assert.Equal(1, minutes);
    }

    [Fact]
    public void SumForTag_parses_a_quoted_title()
    {
        Assert.Equal(8, ReportText.SumForTag("\"a,b\",bug,8", "bug"));
    }

    [Fact]
    public void SumForTag_does_not_allocate_per_line_after_warmup()
    {
        string document = "alpha,bug,1\nbeta,bug,2\n";
        _ = ReportText.SumForTag(document, "bug");
        long start = GC.GetAllocatedBytesForCurrentThread();
        long total = 0;
        for (int i = 0; i < 100; i++)
        {
            total += ReportText.SumForTag(document, "bug");
        }

        long after = GC.GetAllocatedBytesForCurrentThread();
        Assert.Equal(300, total);
        Assert.Equal(0, after - start);
    }

    [Fact]
    public void Tag_matching_is_ordinal()
    {
        Assert.Equal(0, ReportText.SumForTag("a,Bug,4", "bug"));
        Assert.Equal(4, ReportText.SumForTag("a,bug,4", "bug"));
    }

    [Fact]
    public void A_line_without_a_trailing_newline_still_counts()
    {
        Assert.Equal(6, ReportText.SumForTag("title,bug,6", "bug"));
    }

    [Fact]
    public void Large_minute_totals_fit_in_a_long()
    {
        string max = int.MaxValue.ToString(System.Globalization.CultureInfo.InvariantCulture);
        string document = "a,bug," + max + "\nb,bug," + max;
        Assert.Equal(2L * int.MaxValue, ReportText.SumForTag(document, "bug"));
    }

    [Fact]
    public void Report_ignores_a_different_tag_on_the_same_line_shape()
    {
        Assert.Equal(0, ReportText.SumForTag("name,other,9", "bug"));
    }
}
