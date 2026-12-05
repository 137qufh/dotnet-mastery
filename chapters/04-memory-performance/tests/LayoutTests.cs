namespace DotNetMastery.Chapter04.Tests;

public class LayoutTests
{
    [Fact]
    public void Field_order_and_packing_change_the_marshaled_size()
    {
        Assert.Equal(24, Layouts.SizeOfSplit());
        Assert.Equal(16, Layouts.SizeOfGrouped());
        Assert.Equal(10, Layouts.SizeOfPacked());
    }

    [Fact]
    public void In_parameter_reads_the_second_field()
    {
        var pair = new Pair(10, 20);
        Assert.Equal(20, Layouts.ReadSecond(pair));
        Assert.Equal(20, Layouts.ReadSecond(in pair));
    }
}
