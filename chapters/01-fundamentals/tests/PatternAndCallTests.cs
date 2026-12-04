namespace DotNetMastery.Chapter01.Tests;

public class PatternAndCallTests
{
    [Theory]
    [InlineData(0, "zero")]
    [InlineData(1, "positive")]
    [InlineData(-1, "negative")]
    [InlineData(int.MinValue, "negative")]
    public void Sign_names_the_three_regions(int value, string expected)
    {
        Assert.Equal(expected, Patterns.Sign(value));
    }

    [Theory]
    [InlineData(100, "informational")]
    [InlineData(199, "informational")]
    [InlineData(200, "success")]
    [InlineData(204, "success")]
    [InlineData(301, "redirect")]
    [InlineData(404, "client")]
    [InlineData(500, "server")]
    [InlineData(599, "server")]
    public void StatusClass_uses_the_http_bands(int code, string expected)
    {
        Assert.Equal(expected, Patterns.StatusClass(code));
    }

    [Theory]
    [InlineData(99)]
    [InlineData(600)]
    public void StatusClass_rejects_codes_outside_100_to_599(int code)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Patterns.StatusClass(code));
    }

    [Fact]
    public void Sum_accepts_a_parameter_array_and_wraps()
    {
        Assert.Equal(0, Calls.Sum());
        Assert.Equal(6, Calls.Sum(1, 2, 3));
        Assert.Equal(int.MinValue, Calls.Sum(int.MaxValue, 1));
        Assert.Throws<ArgumentNullException>(() => Calls.Sum(null!));
    }

    [Fact]
    public void Repeat_builds_the_string_and_rejects_a_negative_count()
    {
        Assert.Equal(string.Empty, Calls.Repeat('a', 0));
        Assert.Equal("xxx", Calls.Repeat('x', 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => Calls.Repeat('x', -1));
    }

    [Fact]
    public void Swap_exchanges_the_caller_variables()
    {
        int left = 1;
        int right = 2;
        Calls.Swap(ref left, ref right);
        Assert.Equal(2, left);
        Assert.Equal(1, right);
    }

    [Theory]
    [InlineData("1", true, 1)]
    [InlineData("42", true, 42)]
    [InlineData("0", false, 0)]
    [InlineData("-1", false, 0)]
    [InlineData("+1", false, 0)]
    [InlineData(" 1", false, 0)]
    [InlineData("1 ", false, 0)]
    [InlineData("1.0", false, 0)]
    [InlineData("", false, 0)]
    public void TryParsePositive_accepts_only_unsigned_digits(string text, bool ok, int expected)
    {
        Assert.Equal(ok, Calls.TryParsePositive(text, out int value));
        Assert.Equal(expected, value);
    }

    [Fact]
    public void TryParsePositive_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => Calls.TryParsePositive(null!, out _));
    }

    [Fact]
    public void Interval_is_inclusive_and_counts_in_long()
    {
        var span = new Interval(-1, 1);
        Assert.Equal(-1, span.Start);
        Assert.Equal(1, span.End);
        Assert.Equal(3, span.Count);
        Assert.True(span.Contains(-1));
        Assert.True(span.Contains(1));
        Assert.False(span.Contains(2));
        Assert.Throws<ArgumentException>(() => new Interval(2, 1));
        var everything = new Interval(int.MinValue, int.MaxValue);
        Assert.Equal(4294967296L, everything.Count);
    }
}
