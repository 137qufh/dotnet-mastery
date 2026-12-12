namespace DotNetMastery.Chapter09.Tests;

public class TitleTests
{
    [Theory]
    [InlineData(null, false, "", "Title is required.")]
    [InlineData("", false, "", "Title is required.")]
    [InlineData("   ", false, "", "Title is required.")]
    [InlineData("  ship  ", true, "ship", "")]
    [InlineData("a", true, "a", "")]
    [InlineData("line\nbreak", false, "line\nbreak", "Title must not contain a newline.")]
    [InlineData("line\rbreak", false, "line\rbreak", "Title must not contain a newline.")]
    public void Check_trims_and_rejects_blank_or_newline(string? title, bool ok, string kept, string error)
    {
        TitleCheck check = TitleRules.Check(title, 80);
        Assert.Equal(ok, check.Ok);
        Assert.Equal(kept, check.Title);
        Assert.Equal(error, check.Error);
    }

    [Fact]
    public void Check_uses_the_configured_maximum()
    {
        Assert.True(TitleRules.Check(new string('a', 12), 12).Ok);
        TitleCheck over = TitleRules.Check(new string('a', 13), 12);
        Assert.False(over.Ok);
        Assert.Equal("Title must be 1..12 characters.", over.Error);
    }
}
