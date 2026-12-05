namespace DotNetMastery.Chapter02.Tests;

public class OperatorTests
{
    [Fact]
    public void Percent_stays_inside_0_to_100()
    {
        Assert.Equal(0, new Percent(0).Value);
        Assert.Equal(100, (int)new Percent(100));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Percent(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Percent(101));
    }

    [Fact]
    public void Percent_addition_rejects_a_sum_past_100()
    {
        Assert.Equal(100, (new Percent(60) + new Percent(40)).Value);
        Assert.Equal(0, (new Percent(0) + new Percent(0)).Value);
        Assert.Throws<OverflowException>(() => _ = new Percent(60) + new Percent(50));
    }

    [Fact]
    public void ApplyTo_truncates_toward_zero()
    {
        Assert.Equal(30, new Percent(15).ApplyTo(200));
        Assert.Equal(1, new Percent(15).ApplyTo(10));
        Assert.Equal(0, new Percent(15).ApplyTo(1));
        Assert.Equal(-25, new Percent(50).ApplyTo(-50));
        Assert.Equal(0, new Percent(0).ApplyTo(40));
        Assert.Throws<OverflowException>(() => new Percent(100).ApplyTo(int.MaxValue));
    }
}
