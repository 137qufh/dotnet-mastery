namespace DotNetMastery.Chapter01.Tests;

public class EvaluatorTests
{
    [Theory]
    [InlineData("2+3*4", 14)]
    [InlineData("(2+3)*4", 20)]
    [InlineData("  8 / 3 ", 2)]
    [InlineData("-7/2", -3)]
    [InlineData("-2*-3", 6)]
    [InlineData("1+-2", -1)]
    [InlineData("1++2", 3)]
    [InlineData("- - 2", 2)]
    [InlineData("2147483647", 2147483647)]
    [InlineData("-2147483648", int.MinValue)]
    [InlineData("(1+2)*(3+4)", 21)]
    [InlineData("2*3*4*5*6*7*8*9*10", 3628800)]
    public void TryEvaluate_honors_precedence_and_the_int_literal_range(string expression, int expected)
    {
        Assert.True(ExpressionEvaluator.TryEvaluate(expression, out int value));
        Assert.Equal(expected, value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1+")]
    [InlineData("*2")]
    [InlineData("(1+2")]
    [InlineData("1 2")]
    [InlineData("2147483648")]
    [InlineData("1-2147483648")]
    [InlineData("2147483647+1")]
    [InlineData("2147483647+1-1")]
    [InlineData("1/0")]
    [InlineData("-2147483648/-1")]
    [InlineData("--2147483648")]
    [InlineData("46341*46341")]
    public void TryEvaluate_fails_closed_on_syntax_and_overflow(string expression)
    {
        Assert.False(ExpressionEvaluator.TryEvaluate(expression, out int value));
        Assert.Equal(0, value);
    }

    [Fact]
    public void TryEvaluate_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => ExpressionEvaluator.TryEvaluate(null!, out _));
    }
}
