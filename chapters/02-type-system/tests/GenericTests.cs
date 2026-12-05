namespace DotNetMastery.Chapter02.Tests;

public class GenericTests
{
    [Fact]
    public void Clamp_stays_inside_the_bounds()
    {
        Assert.Equal(1, GenericDrills.Clamp(0, 1, 4));
        Assert.Equal(4, GenericDrills.Clamp(5, 1, 4));
        Assert.Equal(2, GenericDrills.Clamp(2, 1, 4));
        Assert.Equal(1, GenericDrills.Clamp(1, 1, 1));
        Assert.Equal("m", GenericDrills.Clamp("m", "a", "z"));
        Assert.Equal("c", GenericDrills.Clamp("c", "a", "z"));
    }

    [Fact]
    public void Clamp_rejects_an_inverted_range_and_null()
    {
        Assert.Throws<ArgumentException>(() => GenericDrills.Clamp(1, 4, 1));
        Assert.Throws<ArgumentNullException>(() => GenericDrills.Clamp<string>(null!, "a", "z"));
        Assert.Throws<ArgumentNullException>(() => GenericDrills.Clamp("b", null!, "z"));
        Assert.Throws<ArgumentNullException>(() => GenericDrills.Clamp("b", "a", null!));
    }

    [Fact]
    public void AllEqual_uses_the_equatable_implementation()
    {
        Assert.True(GenericDrills.AllEqual(Array.Empty<int>()));
        Assert.True(GenericDrills.AllEqual(new[] { 2 }));
        Assert.True(GenericDrills.AllEqual(new[] { 2, 2, 2 }));
        Assert.False(GenericDrills.AllEqual(new[] { 2, 2, 3 }));
        Assert.True(GenericDrills.AllEqual(new[] { "aa", "aa" }));
        Assert.False(GenericDrills.AllEqual(new[] { "aa", "AA" }));
    }

    [Fact]
    public void AllEqual_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => GenericDrills.AllEqual<int>(null!));
        Assert.Throws<ArgumentException>(() => GenericDrills.AllEqual(new[] { "a", null! }));
    }

    [Fact]
    public void CountGreater_uses_the_comparison()
    {
        Assert.Equal(0, GenericDrills.CountGreater(Array.Empty<int>(), 0));
        Assert.Equal(2, GenericDrills.CountGreater(new[] { 1, 3, 3 }, 2));
        Assert.Equal(1, GenericDrills.CountGreater(new[] { "b", "a" }, "a"));
        Assert.Throws<ArgumentNullException>(() => GenericDrills.CountGreater<int>(null!, 0));
        Assert.Throws<ArgumentNullException>(() => GenericDrills.CountGreater(new[] { "a" }, null!));
        Assert.Throws<ArgumentException>(() => GenericDrills.CountGreater(new[] { "a", null! }, "a"));
    }
}
