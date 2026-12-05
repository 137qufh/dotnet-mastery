namespace DotNetMastery.Chapter04.Tests;

public class ParserTests
{
    [Fact]
    public void TryParse_reads_three_plain_fields()
    {
        Assert.True(Parse("fix parser,bug,12", out string title, out string tag, out int minutes));
        Assert.Equal("fix parser", title);
        Assert.Equal("bug", tag);
        Assert.Equal(12, minutes);
    }

    [Fact]
    public void TryParse_trims_unquoted_fields()
    {
        Assert.True(Parse("  a , b , 7", out string title, out string tag, out int minutes));
        Assert.Equal("a", title);
        Assert.Equal("b", tag);
        Assert.Equal(7, minutes);
    }

    [Fact]
    public void TryParse_unescapes_quotes_without_the_heap()
    {
        Assert.True(Parse("\"a,b\",bug,3", out string title, out string tag, out int minutes));
        Assert.Equal("a,b", title);
        Assert.Equal("bug", tag);
        Assert.Equal(3, minutes);
        Assert.True(Parse("\"a\"\"b\",t,1", out title, out tag, out minutes));
        Assert.Equal("a\"b", title);
        Assert.Equal("t", tag);
        Assert.Equal(1, minutes);
    }

    [Theory]
    [InlineData("a,b")]
    [InlineData("a,b,x")]
    [InlineData("a,b,-1")]
    [InlineData("a,b,")]
    [InlineData(",b,1")]
    [InlineData("a,,1")]
    [InlineData("")]
    [InlineData("a,b,2147483648")]
    public void TryParse_rejects_malformed_lines(string line)
    {
        Assert.False(Parse(line, out _, out _, out _));
    }

    [Fact]
    public void TryParse_fails_when_the_destination_is_too_small()
    {
        Span<char> title = stackalloc char[2];
        Span<char> tag = stackalloc char[8];
        Assert.False(LineParser.TryParse("abcd,t,1", title, tag, out _, out _, out _));
    }

    [Fact]
    public void TryParse_does_not_allocate()
    {
        const string Line = "fix parser,bug,12";
        Span<char> title = stackalloc char[32];
        Span<char> tag = stackalloc char[16];
        LineParser.TryParse(Line, title, tag, out _, out _, out _);
        long start = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 200; i++)
        {
            LineParser.TryParse(Line, title, tag, out _, out _, out _);
        }

        long after = GC.GetAllocatedBytesForCurrentThread();
        Assert.Equal(0, after - start);
    }

    [Fact]
    public void Minutes_may_be_zero()
    {
        Assert.True(Parse("a,b,0", out _, out _, out int minutes));
        Assert.Equal(0, minutes);
    }

    [Fact]
    public void Minutes_keep_leading_zeros_as_a_number()
    {
        Assert.True(Parse("a,b,007", out _, out _, out int minutes));
        Assert.Equal(7, minutes);
    }

    [Fact]
    public void Quoted_title_keeps_internal_spaces()
    {
        Assert.True(Parse("\" a b \",t,1", out string title, out _, out _));
        Assert.Equal(" a b ", title);
    }

    [Fact]
    public void An_extra_field_is_rejected()
    {
        Assert.False(Parse("a,b,1,2", out _, out _, out _));
    }

    [Fact]
    public void An_unclosed_quote_is_rejected()
    {
        Assert.False(Parse("\"ab,t,1", out _, out _, out _));
    }

    [Fact]
    public void A_short_tag_buffer_is_rejected()
    {
        Span<char> title = stackalloc char[8];
        Span<char> tag = stackalloc char[1];
        Assert.False(LineParser.TryParse("a,bug,1", title, tag, out _, out _, out _));
    }

    [Fact]
    public void Tabs_are_trimmed_around_plain_fields()
    {
        Assert.True(Parse("\ta\t,\tb\t,\t3\t", out string title, out string tag, out int minutes));
        Assert.Equal("a", title);
        Assert.Equal("b", tag);
        Assert.Equal(3, minutes);
    }

    [Fact]
    public void A_quoted_empty_field_is_rejected()
    {
        Assert.False(Parse("\"\",b,1", out _, out _, out _));
    }

    [Theory]
    [InlineData("a,b,1", "a", "b", 1)]
    [InlineData("  z , y , 10", "z", "y", 10)]
    [InlineData("\"q\"\"r\",s,2", "q\"r", "s", 2)]
    [InlineData("\"a,b\",c,3", "a,b", "c", 3)]
    [InlineData("one,two,0", "one", "two", 0)]
    [InlineData("\tx\t,\ty\t,\t8\t", "x", "y", 8)]
    [InlineData("aa,bb,11", "aa", "bb", 11)]
    [InlineData("  c  ,  d  ,  12 ", "c", "d", 12)]
    [InlineData("\" \",e,4", " ", "e", 4)]
    [InlineData("f,\"g,h\",5", "f", "g,h", 5)]
    public void Parsed_fields_match(string line, string title, string tag, int minutes)
    {
        Assert.True(Parse(line, out string parsedTitle, out string parsedTag, out int parsedMinutes));
        Assert.Equal(title, parsedTitle);
        Assert.Equal(tag, parsedTag);
        Assert.Equal(minutes, parsedMinutes);
    }

    private static bool Parse(string line, out string title, out string tag, out int minutes)
    {
        Span<char> titleBuffer = stackalloc char[64];
        Span<char> tagBuffer = stackalloc char[64];
        bool ok = LineParser.TryParse(line, titleBuffer, tagBuffer, out int titleWritten, out int tagWritten, out minutes);
        title = ok ? titleBuffer[..titleWritten].ToString() : "";
        tag = ok ? tagBuffer[..tagWritten].ToString() : "";
        return ok;
    }
}
