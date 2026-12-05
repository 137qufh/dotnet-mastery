namespace DotNetMastery.Chapter03.Tests;

public class ProjectionTests
{
    [Fact]
    public void Evens_keeps_zero_and_negative_evens()
    {
        Assert.Equal([-2, 0], Projections.Evens([-2, -1, 0, 1]));
        Assert.Empty(Projections.Evens([]));
        Assert.Throws<ArgumentNullException>(() => Projections.Evens(null!));
    }

    [Fact]
    public void Labels_use_invariant_decimal_text()
    {
        Assert.Equal(["n:-1", "n:2"], Projections.Labels([-1, 2]));
        Assert.Throws<ArgumentNullException>(() => Projections.Labels(null!));
    }

    [Fact]
    public void Flatten_uses_select_many()
    {
        Assert.Equal([1, 2, 3], Projections.Flatten([[1], [2, 3]]));
        Assert.Throws<ArgumentException>(() => Projections.Flatten([[1], null!]));
        Assert.Throws<ArgumentNullException>(() => Projections.Flatten(null!));
    }

    [Fact]
    public void PlusIndex_adds_the_position_and_checks_overflow()
    {
        Assert.Equal([10, 21], Projections.PlusIndex([10, 20]));
        Assert.Throws<OverflowException>(() => Projections.PlusIndex([0, int.MaxValue]));
        Assert.Throws<ArgumentNullException>(() => Projections.PlusIndex(null!));
    }
}
