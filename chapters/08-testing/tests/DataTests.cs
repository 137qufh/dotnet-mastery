namespace DotNetMastery.Chapter08.Tests;

public class DataTests
{
    public static IEnumerable<object[]> ClampCases()
    {
        yield return new object[] { -3, 0 };
        yield return new object[] { 0, 0 };
        yield return new object[] { 4, 4 };
        yield return new object[] { 10, 10 };
        yield return new object[] { 11, 10 };
    }

    [Theory]
    [MemberData(nameof(ClampCases))]
    public void Clamp_cases_come_from_member_data(int value, int expected) =>
        Assert.Equal(expected, CoverageSample.Clamp(value));

    [Theory]
    [ClassData(typeof(BandCases))]
    public void Band_cases_come_from_class_data(int score, string expected) =>
        Assert.Equal(expected, Grade.Band(score));

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Band_rejects_scores_outside_0_to_100(int score) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Grade.Band(score));

    [Fact]
    public void NonEmpty_is_false_only_for_null()
    {
        Assert.False(CoverageSample.NonEmpty(null));
        Assert.True(CoverageSample.NonEmpty(""));
        Assert.True(CoverageSample.NonEmpty("a"));
    }
}
