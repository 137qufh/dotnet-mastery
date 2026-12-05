namespace DotNetMastery.Chapter02.Tests;

public class RecordTests
{
    [Fact]
    public void Point_equality_is_by_value_and_with_copies()
    {
        var left = new Point2(1, 2);
        var right = new Point2(1, 2);
        Assert.Equal(left, right);
        Assert.False(ReferenceEquals(left, right));
        Point2 moved = RecordDrills.WithY(left, 9);
        Assert.Equal(new Point2(1, 9), moved);
        Assert.Equal(2, left.Y);
        Assert.Equal((1, 9), RecordDrills.Parts(moved));
    }

    [Fact]
    public void Point_helpers_reject_null()
    {
        Assert.Throws<ArgumentNullException>(() => RecordDrills.WithY(null!, 1));
        Assert.Throws<ArgumentNullException>(() => RecordDrills.Parts(null!));
    }

    [Fact]
    public void Money_currency_is_ordinal()
    {
        var lower = new Money(1, "cny");
        var upper = new Money(1, "CNY");
        Assert.NotEqual(lower, upper);
        Assert.Throws<ArgumentException>(() => lower.Add(upper));
    }

    [Fact]
    public void Money_rejects_blank_currency()
    {
        Assert.Throws<ArgumentException>(() => new Money(1, " "));
        Assert.Throws<ArgumentNullException>(() => new Money(1, null!).Add(new Money(1, "CNY")));
    }
}
