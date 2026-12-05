namespace DotNetMastery.Chapter04.Tests;

public class ExtraTests
{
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
        Span<char> titleBuffer = stackalloc char[32];
        Span<char> tagBuffer = stackalloc char[32];
        Assert.True(LineParser.TryParse(line, titleBuffer, tagBuffer, out int titleWritten, out int tagWritten, out int parsed));
        Assert.Equal(title, new string(titleBuffer[..titleWritten]));
        Assert.Equal(tag, new string(tagBuffer[..tagWritten]));
        Assert.Equal(minutes, parsed);
    }

    [Fact]
    public void Gate_dispose_is_idempotent()
    {
        var gate = new Gate();
        gate.Dispose();
        gate.Dispose();
        Assert.Equal(1, gate.ManagedReleases);
    }

    [Fact]
    public void Span_sum_of_one_value_is_that_value()
    {
        Assert.Equal(4, Spans.Sum([4]));
    }

    [Fact]
    public void Ordinary_and_pinned_generations_differ_at_length_8()
    {
        Assert.Equal(0, Heaps.GenerationOfOrdinaryBytes(8));
        Assert.Equal(2, Heaps.GenerationOfPinnedBytes(8));
    }

    [Fact]
    public void Weak_cache_rejects_a_null_value_for_a_live_key()
    {
        Assert.Throws<ArgumentNullException>(() => new WeakCache().Set(new object(), null!));
    }

    [Fact]
    public void Report_ignores_a_different_tag_on_the_same_line_shape()
    {
        Assert.Equal(0, ReportText.SumForTag("name,other,9", "bug"));
    }
}
