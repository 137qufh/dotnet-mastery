namespace DotNetMastery.Chapter01.Tests;

public class TextGridFormatTests
{
    [Fact]
    public void CountOrdinal_is_non_overlapping()
    {
        Assert.Equal(1, TextMore.CountOrdinal("aaa", "aa"));
        Assert.Equal(2, TextMore.CountOrdinal("aaaa", "aa"));
        Assert.Equal(0, TextMore.CountOrdinal("abc", "aa"));
        Assert.Equal(0, TextMore.CountOrdinal("", "a"));
        Assert.Throws<ArgumentException>(() => TextMore.CountOrdinal("abc", ""));
        Assert.Throws<ArgumentNullException>(() => TextMore.CountOrdinal(null!, "a"));
    }

    [Fact]
    public void JoinNonEmpty_trims_and_skips_blanks()
    {
        Assert.Equal("a, b", TextMore.JoinNonEmpty(", ", [" a ", null, "  ", "b"]));
        Assert.Equal(string.Empty, TextMore.JoinNonEmpty(",", [null, " "]));
        Assert.Throws<ArgumentNullException>(() => TextMore.JoinNonEmpty(null!, []));
        Assert.Throws<ArgumentNullException>(() => TextMore.JoinNonEmpty(",", null!));
    }

    [Fact]
    public void Unicode_counts_runes_and_graphemes_differently()
    {
        string emoji = char.ConvertFromUtf32(0x1F600);
        string acute = "e\u0301";
        string skin = "\U0001F44D\U0001F3FD";
        string family = "\U0001F468\u200D\U0001F469\u200D\U0001F467\u200D\U0001F466";
        Assert.Equal(2, UnicodeText.CountRunes("你好"));
        Assert.Equal(2, UnicodeText.CountGraphemes("你好"));
        Assert.Equal(1, UnicodeText.CountRunes(emoji));
        Assert.Equal(1, UnicodeText.CountGraphemes(emoji));
        Assert.Equal(2, UnicodeText.CountRunes(acute));
        Assert.Equal(1, UnicodeText.CountGraphemes(acute));
        Assert.Equal(2, UnicodeText.CountRunes(skin));
        Assert.Equal(1, UnicodeText.CountGraphemes(skin));
        Assert.Equal(7, UnicodeText.CountRunes(family));
        Assert.Equal(1, UnicodeText.CountGraphemes(family));
        Assert.Equal(string.Empty, UnicodeText.ReverseGraphemes(string.Empty));
        Assert.Throws<ArgumentNullException>(() => UnicodeText.CountRunes(null!));
    }

    [Fact]
    public void ReverseGraphemes_keeps_clusters_intact()
    {
        string skin = "\U0001F44D\U0001F3FD";
        string acute = "e\u0301";
        Assert.Equal("cba", UnicodeText.ReverseGraphemes("abc"));
        Assert.Equal("b" + skin + "a", UnicodeText.ReverseGraphemes("a" + skin + "b"));
        Assert.Equal("好" + acute + "你", UnicodeText.ReverseGraphemes("你" + acute + "好"));
        string family = "\U0001F468\u200D\U0001F469\u200D\U0001F467\u200D\U0001F466";
        Assert.Equal("x" + family, UnicodeText.ReverseGraphemes(family + "x"));
    }

    [Fact]
    public void Grids_sum_and_flatten_in_row_major_order()
    {
        int[,] grid = { { 1, 2, 3 }, { 4, 5, 6 } };
        Assert.Equal(21, Grids.Sum(grid));
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6 }, Grids.FlattenRowMajor(grid));
        int[,] empty = new int[0, 3];
        Assert.Equal(0, Grids.Sum(empty));
        Assert.Empty(Grids.FlattenRowMajor(empty));
        Assert.Throws<ArgumentNullException>(() => Grids.Sum(null!));
    }

    [Fact]
    public void FormatScaled_is_invariant_and_groups_only_the_integer_part()
    {
        Assert.Equal("123.45", InvariantFormat.FormatScaled(12345, 2, false));
        Assert.Equal("12,345.67", InvariantFormat.FormatScaled(1234567, 2, true));
        Assert.Equal("-0.05", InvariantFormat.FormatScaled(-5, 2, false));
        Assert.Equal("0.00", InvariantFormat.FormatScaled(0, 2, true));
        Assert.Equal("-1.00", InvariantFormat.FormatScaled(-100, 2, false));
        Assert.Equal("123456789", InvariantFormat.FormatScaled(123456789, 0, false));
        Assert.Equal("123,456,789", InvariantFormat.FormatScaled(123456789, 0, true));
        Assert.Equal("-9223372036854775808", InvariantFormat.FormatScaled(long.MinValue, 0, false));
        Assert.Equal("-9,223,372,036,854,775,808", InvariantFormat.FormatScaled(long.MinValue, 0, true));
        Assert.Throws<ArgumentOutOfRangeException>(() => InvariantFormat.FormatScaled(1, -1, false));
        Assert.Throws<ArgumentOutOfRangeException>(() => InvariantFormat.FormatScaled(1, 9, false));
    }
}
