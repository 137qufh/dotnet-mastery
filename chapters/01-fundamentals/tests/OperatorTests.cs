namespace DotNetMastery.Chapter01.Tests;

public class OperatorTests
{
    [Fact]
    public void ProductSum_multiplies_before_it_adds()
    {
        Assert.Equal(14, Operators.ProductSum(2, 3, 4));
        Assert.Equal(-10, Operators.ProductSum(2, -3, 4));
    }

    [Fact]
    public void ShiftThen_adds_the_shift_count_first_and_masks_it()
    {
        Assert.Equal(8, Operators.ShiftThen(1, 2, 1));
        Assert.Equal(1, Operators.ShiftThen(1, 32, 0));
    }

    [Fact]
    public void AverageTruncating_survives_both_ends_of_int()
    {
        Assert.Equal(int.MaxValue, Operators.AverageTruncating(int.MaxValue, int.MaxValue));
        Assert.Equal(int.MinValue, Operators.AverageTruncating(int.MinValue, int.MinValue));
        Assert.Equal(0, Operators.AverageTruncating(int.MinValue, int.MaxValue));
        Assert.Equal(-2, Operators.AverageTruncating(-3, -2));
        Assert.Equal(2, Operators.AverageTruncating(3, 2));
    }

    [Fact]
    public void Remainder_keeps_the_dividend_sign()
    {
        Assert.Equal(-1, Operators.Remainder(-7, 2));
        Assert.Equal(1, Operators.Remainder(7, -2));
        Assert.Throws<DivideByZeroException>(() => Operators.Remainder(1, 0));
    }

    [Fact]
    public void Checked_operations_report_overflow_without_wrapping()
    {
        Assert.True(CheckedOps.TryMultiplyChecked(6, 7, out int product));
        Assert.Equal(42, product);
        Assert.False(CheckedOps.TryMultiplyChecked(int.MaxValue, 2, out product));
        Assert.Equal(0, product);
        Assert.False(CheckedOps.TrySubtractChecked(int.MinValue, 1, out int difference));
        Assert.Equal(0, difference);
        Assert.True(CheckedOps.TrySubtractChecked(1, -1, out difference));
        Assert.Equal(2, difference);
        Assert.False(CheckedOps.TryNegateChecked(int.MinValue, out int negated));
        Assert.Equal(0, negated);
        Assert.True(CheckedOps.TryNegateChecked(-3, out negated));
        Assert.Equal(3, negated);
    }
}
