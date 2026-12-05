namespace DotNetMastery.Chapter04.Tests;

public class StackTests
{
    [Fact]
    public void SumFirst_fills_a_bounded_stack_buffer()
    {
        Assert.Equal(0, StackAlloc.SumFirst(0));
        Assert.Equal(6, StackAlloc.SumFirst(3));
        Assert.Equal(128 * 129 / 2, StackAlloc.SumFirst(128));
    }

    [Fact]
    public void SumFirst_rejects_counts_outside_the_cap()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StackAlloc.SumFirst(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => StackAlloc.SumFirst(129));
    }
}
