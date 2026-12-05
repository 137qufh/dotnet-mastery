namespace DotNetMastery.Chapter02.Tests;

public class PatternTests
{
    [Theory]
    [InlineData(5, 1, "inverted")]
    [InlineData(101, 50, "inverted")]
    [InlineData(0, 0, "zero")]
    [InlineData(10, 20, "inside")]
    [InlineData(0, 100, "inside")]
    [InlineData(100, 100, "inside")]
    [InlineData(-5, -1, "negative")]
    [InlineData(-1, -1, "negative")]
    [InlineData(-5, 10, "other")]
    [InlineData(0, 101, "other")]
    public void DescribeBound_uses_property_patterns(int low, int high, string expected)
    {
        Assert.Equal(expected, PatternDrills.DescribeBound(new Bound(low, high)));
    }

    [Theory]
    [InlineData(0, "fail")]
    [InlineData(59, "fail")]
    [InlineData(60, "pass")]
    [InlineData(89, "pass")]
    [InlineData(90, "top")]
    [InlineData(100, "top")]
    public void Band_uses_relational_patterns(int score, string expected)
    {
        Assert.Equal(expected, PatternDrills.Band(score));
    }

    [Fact]
    public void Band_rejects_scores_outside_0_to_100()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PatternDrills.Band(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => PatternDrills.Band(101));
    }

    [Fact]
    public void Middle_reads_the_center_of_a_three_element_list()
    {
        Assert.Equal(2, PatternDrills.Middle([1, 2, 3]));
        Assert.Equal(9, PatternDrills.Middle([8, 9, 8]));
        Assert.Throws<ArgumentException>(() => PatternDrills.Middle([1]));
        Assert.Throws<ArgumentException>(() => PatternDrills.Middle([1, 2]));
        Assert.Throws<ArgumentException>(() => PatternDrills.Middle([1, 2, 3, 4]));
        Assert.Throws<ArgumentNullException>(() => PatternDrills.Middle(null!));
    }

    [Fact]
    public void SameEnds_matches_a_list_of_at_least_two()
    {
        Assert.True(PatternDrills.SameEnds([1, 1]));
        Assert.True(PatternDrills.SameEnds([1, 2, 1]));
        Assert.False(PatternDrills.SameEnds([1, 2]));
        Assert.False(PatternDrills.SameEnds([1]));
        Assert.False(PatternDrills.SameEnds([]));
        Assert.Throws<ArgumentNullException>(() => PatternDrills.SameEnds(null!));
    }
}
