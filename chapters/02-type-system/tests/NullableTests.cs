namespace DotNetMastery.Chapter02.Tests;

public class NullableTests
{
    [Theory]
    [InlineData("443", true, 443)]
    [InlineData(" 80 ", true, 80)]
    [InlineData("0", true, 0)]
    [InlineData("65535", true, 65535)]
    [InlineData("00080", true, 80)]
    [InlineData("65536", false, 0)]
    [InlineData("-1", false, 0)]
    [InlineData("80a", false, 0)]
    [InlineData("  ", false, 0)]
    [InlineData("100000", false, 0)]
    public void TryParsePort_accepts_a_trimmed_port(string text, bool ok, int port)
    {
        Assert.Equal(ok, NullAnnotations.TryParsePort(text, out int parsed));
        Assert.Equal(port, parsed);
    }

    [Fact]
    public void TryParsePort_rejects_null()
    {
        Assert.False(NullAnnotations.TryParsePort(null, out int port));
        Assert.Equal(0, port);
    }

    [Fact]
    public void ParsedLength_uses_the_original_text_after_success()
    {
        Assert.Equal(4, NullAnnotations.ParsedLength(" 80 "));
        Assert.Equal(-1, NullAnnotations.ParsedLength("nope"));
        Assert.Equal(-1, NullAnnotations.ParsedLength(null));
    }

    [Fact]
    public void Trimmed_preserves_null_and_strips_edges()
    {
        Assert.Null(NullAnnotations.Trimmed(null));
        Assert.Equal("a", NullAnnotations.Trimmed(" a "));
        Assert.Equal(2, NullAnnotations.TrimmedLength(" ab "));
    }

    [Fact]
    public void MemberNotNull_load_exposes_the_trimmed_name()
    {
        var loaded = new LoadedName();
        Assert.Null(loaded.Name);
        Assert.Equal(2, loaded.LengthAfterLoad(" ab "));
        Assert.Equal("ab", loaded.Name);
        Assert.Throws<ArgumentNullException>(() => loaded.Load(null));
        Assert.Throws<ArgumentException>(() => loaded.Load("  "));
    }
}
