using System.Globalization;

namespace DotNetMastery.Chapter01.Tests;

public class FundamentalsTests
{
    [Theory]
    [InlineData(7, 2, 3)]
    [InlineData(-7, 2, -3)]
    [InlineData(7, -2, -3)]
    [InlineData(-7, -2, 3)]
    public void DivideTruncating_matches_the_language_operator(int dividend, int divisor, int expected)
    {
        Assert.Equal(expected, Integers.DivideTruncating(dividend, divisor));
    }

    [Fact]
    public void DivideTruncating_throws_the_runtime_failures()
    {
        Assert.Throws<DivideByZeroException>(() => Integers.DivideTruncating(1, 0));
        Assert.Throws<OverflowException>(() => Integers.DivideTruncating(int.MinValue, -1));
    }

    [Theory]
    [InlineData(-7, 2, -4)]
    [InlineData(7, -2, -4)]
    [InlineData(-7, -2, 3)]
    [InlineData(7, 2, 3)]
    [InlineData(-8, 3, -3)]
    [InlineData(8, 3, 2)]
    [InlineData(-8, 2, -4)]
    public void TryDivideFloor_moves_toward_negative_infinity(int dividend, int divisor, int expected)
    {
        Assert.True(Integers.TryDivideFloor(dividend, divisor, out int quotient));
        Assert.Equal(expected, quotient);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(int.MinValue, -1)]
    public void TryDivideFloor_returns_false_when_the_result_is_not_an_int(int dividend, int divisor)
    {
        Assert.False(Integers.TryDivideFloor(dividend, divisor, out int quotient));
        Assert.Equal(0, quotient);
    }

    [Fact]
    public void TryAddChecked_reports_overflow_without_wrapping()
    {
        Assert.True(Integers.TryAddChecked(1, 2, out int sum));
        Assert.Equal(3, sum);
        Assert.True(Integers.TryAddChecked(-1, 1, out sum));
        Assert.Equal(0, sum);
        Assert.False(Integers.TryAddChecked(int.MaxValue, 1, out sum));
        Assert.Equal(0, sum);
        Assert.False(Integers.TryAddChecked(int.MinValue, -1, out sum));
        Assert.Equal(0, sum);
    }

    [Fact]
    public void Min_uses_the_values_and_rejects_an_empty_call()
    {
        Assert.Equal(1, Integers.Min(3, 1, 2));
        Assert.Equal(-5, Integers.Min(-5));
        Assert.Throws<ArgumentException>(() => Integers.Min());
        Assert.Throws<ArgumentException>(() => Integers.Min(null!));
    }

    [Fact]
    public void FormatTenths_keeps_a_dot_under_a_comma_culture()
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
        try
        {
            Assert.Equal("1.5", Text.FormatTenths(15));
            Assert.Equal("-0.5", Text.FormatTenths(-5));
            Assert.Equal("-1.5", Text.FormatTenths(-15));
            Assert.Equal("0.0", Text.FormatTenths(0));
            Assert.Equal("1.0", Text.FormatTenths(10));
            Assert.Equal("-1.0", Text.FormatTenths(-10));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void FormatTenths_rejects_values_outside_the_contract()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Text.FormatTenths(1_000_001));
        Assert.Throws<ArgumentOutOfRangeException>(() => Text.FormatTenths(-1_000_001));
    }

    [Theory]
    [InlineData("", 0)]
    [InlineData("你好", 2)]
    [InlineData("e\u0301", 2)]
    public void CountScalarValues_collapses_surrogate_pairs_only(string text, int expected)
    {
        Assert.Equal(expected, Text.CountScalarValues(text));
    }

    [Fact]
    public void CountScalarValues_counts_an_emoji_built_from_its_code_point()
    {
        // Built in code rather than InlineData: a supplementary-plane character is one
        // scalar and two UTF-16 chars, and attribute serialization has mangled that pair.
        string emoji = char.ConvertFromUtf32(0x1F600);
        Assert.Equal(2, emoji.Length);
        Assert.Equal(1, Text.CountScalarValues(emoji));
        Assert.Equal(3, Text.CountScalarValues("a" + emoji + "b"));
        // An unpaired surrogate is not a pair, so it stays one value. Kept out of InlineData
        // because the test host re-encodes theory arguments and unpaired surrogates do not survive that.
        string lone = "\uD83D";
        Assert.Equal(1, lone.Length);
        Assert.Equal(1, Text.CountScalarValues(lone));
    }

    [Fact]
    public void NormalizeNewlines_collapses_crlf_before_lone_cr()
    {
        Assert.Equal("a\nb\nc\n", Text.NormalizeNewlines("a\r\nb\rc\n"));
        Assert.Equal("\n", Text.NormalizeNewlines("\r\n"));
        Assert.Equal("", Text.NormalizeNewlines(""));
        Assert.Throws<ArgumentNullException>(() => Text.NormalizeNewlines(null!));
        Assert.Throws<ArgumentNullException>(() => Text.CountScalarValues(null!));
    }

    [Fact]
    public void RotateLeft_returns_a_copy_and_normalizes_the_offset()
    {
        int[] input = [1, 2, 3];
        int[] once = Sequences.RotateLeft(input, 1);
        Assert.NotSame(input, once);
        Assert.Equal(new[] { 1, 2, 3 }, input);
        Assert.Equal(new[] { 2, 3, 1 }, once);
        Assert.Equal(new[] { 1, 2, 3 }, Sequences.RotateLeft(input, 0));
        Assert.NotSame(input, Sequences.RotateLeft(input, 0));
        Assert.Equal(new[] { 1, 2, 3 }, Sequences.RotateLeft(input, 3));
        Assert.Equal(new[] { 2, 3, 1 }, Sequences.RotateLeft(input, 4));
        Assert.Equal(new[] { 2, 3, 1 }, Sequences.RotateLeft(input, 100));
        Assert.Equal(new[] { 3, 1, 2 }, Sequences.RotateLeft(input, -1));
        Assert.Equal(new[] { 3, 1, 2 }, Sequences.RotateLeft(input, -4));
        Assert.Empty(Sequences.RotateLeft([], 3));
        Assert.Throws<ArgumentNullException>(() => Sequences.RotateLeft(null!, 1));
    }

    [Fact]
    public void Sum_wraps_the_way_unchecked_addition_does()
    {
        Assert.Equal(0, Sequences.Sum([]));
        Assert.Equal(6, Sequences.Sum([1, 2, 3]));
        Assert.Equal(int.MinValue, Sequences.Sum([int.MaxValue, 1]));
        Assert.Throws<ArgumentNullException>(() => Sequences.Sum(null!));
    }

    [Theory]
    [InlineData(100, "A")]
    [InlineData(90, "A")]
    [InlineData(89, "B")]
    [InlineData(80, "B")]
    [InlineData(79, "C")]
    [InlineData(70, "C")]
    [InlineData(69, "D")]
    [InlineData(60, "D")]
    [InlineData(59, "F")]
    [InlineData(0, "F")]
    public void Grade_uses_the_stated_boundaries(int score, string expected)
    {
        Assert.Equal(expected, Decisions.Grade(score));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Grade_rejects_scores_outside_0_to_100(int score)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Decisions.Grade(score));
    }

    [Theory]
    [InlineData(1, "1")]
    [InlineData(3, "Fizz")]
    [InlineData(5, "Buzz")]
    [InlineData(15, "FizzBuzz")]
    [InlineData(100, "Buzz")]
    public void FizzBuzz_prefers_the_multiple_of_15(int value, string expected)
    {
        Assert.Equal(expected, Decisions.FizzBuzz(value));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void FizzBuzz_rejects_values_outside_1_to_100(int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Decisions.FizzBuzz(value));
    }

    [Fact]
    public void RequireText_trims_and_names_the_parameter()
    {
        Assert.Equal("ok", Guards.RequireText("  ok  ", "title"));
        ArgumentNullException missing = Assert.Throws<ArgumentNullException>(() => Guards.RequireText(null, "title"));
        Assert.Equal("title", missing.ParamName);
        ArgumentException blank = Assert.Throws<ArgumentException>(() => Guards.RequireText("   ", "title"));
        Assert.Equal(typeof(ArgumentException), blank.GetType());
        Assert.Equal("title", blank.ParamName);
        Assert.Throws<ArgumentNullException>(() => Guards.RequireText("ok", null!));
        Assert.Throws<ArgumentException>(() => Guards.RequireText("ok", ""));
    }
}
