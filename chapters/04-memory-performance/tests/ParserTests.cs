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
