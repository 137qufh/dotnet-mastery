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

    [Fact]
    public void Split_fields_are_larger_than_grouped_fields()
    {
        Assert.True(Layouts.SizeOfSplit() > Layouts.SizeOfGrouped());
        Assert.True(Layouts.SizeOfGrouped() > Layouts.SizeOfPacked());
    }

    [Fact]
    public void ReadSecond_does_not_return_the_first_field()
    {
        var pair = new Pair(4, 9);
        Assert.NotEqual(pair.First, Layouts.ReadSecond(in pair));
    }
}
