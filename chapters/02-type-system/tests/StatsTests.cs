namespace DotNetMastery.Chapter02.Tests;

public class StatsTests
{
    [Fact]
    public void Mean_truncates_integers_toward_zero()
    {
        Assert.Equal(2, NumberStats.MeanTruncating([1, 2, 4]));
        Assert.Equal(-3, NumberStats.MeanTruncating([-5, -2]));
        Assert.Equal(1, NumberStats.MeanTruncating([1, 1, 1, 1, 1, 1, 1, 1, 1, 2]));
        Assert.Equal(2L, NumberStats.MeanTruncating([1L, 2L, 4L]));
        Assert.Equal(-3L, NumberStats.MeanTruncating([-5L, -2L]));
    }

    [Fact]
    public void Mean_keeps_decimal_fractions_and_shows_binary_double()
    {
        Assert.Equal(1.5m, NumberStats.MeanTruncating([1m, 2m]));
        Assert.Equal(1.1m, NumberStats.MeanTruncating([1m, 1m, 1m, 1m, 1m, 1m, 1m, 1m, 1m, 2m]));
        Assert.Equal(-3.5m, NumberStats.MeanTruncating([-5m, -2m]));
        Assert.Equal(2d, NumberStats.MeanTruncating([1d, 2d, 3d]));
        double binary = NumberStats.MeanTruncating([0.1d, 0.2d]);
        Assert.NotEqual(0.15d, binary);
        Assert.Equal((0.1d + 0.2d) / 2d, binary);
    }

    [Fact]
    public void Population_variance_divides_by_n_and_truncates()
    {
        Assert.Equal(0, NumberStats.PopulationVariance([1, 2, 3]));
        Assert.Equal(0, NumberStats.PopulationVariance([4]));
        Assert.Equal(0L, NumberStats.PopulationVariance([1L, 2L, 3L]));
        Assert.Equal(2_500_000_000L, NumberStats.PopulationVariance([0L, 100_000L]));
        Assert.Equal(2m / 3m, NumberStats.PopulationVariance([1m, 2m, 3m]));
        Assert.Equal(0m, NumberStats.PopulationVariance([4m]));
        double variance = NumberStats.PopulationVariance([1d, 2d, 3d]);
        Assert.Equal(2d / 3d, variance);
        double binary = NumberStats.PopulationVariance([0.1d, 0.2d]);
        double mean = (0.1d + 0.2d) / 2d;
        double expected = (((0.1d - mean) * (0.1d - mean)) + ((0.2d - mean) * (0.2d - mean))) / 2d;
        Assert.Equal(expected, binary);
    }

    [Fact]
    public void Sum_and_variance_overflow_checked()
    {
        Assert.Throws<OverflowException>(() => NumberStats.Sum([int.MaxValue, 1]));
        Assert.Throws<OverflowException>(() => NumberStats.Sum([int.MinValue, -1]));
        Assert.Throws<OverflowException>(() => NumberStats.Sum([long.MaxValue, 1L]));
        Assert.Throws<OverflowException>(() => NumberStats.Sum([decimal.MaxValue, 1m]));
        Assert.Throws<OverflowException>(() => NumberStats.PopulationVariance([0, 100_000]));
        Assert.Throws<OverflowException>(() => NumberStats.PopulationVariance([0L, 6_074_001_000L]));
    }

    [Fact]
    public void Median_picks_the_middle_without_reordering_the_input()
    {
        int[] values = [3, 1, 2];
        Assert.Equal(2, NumberStats.Median(values));
        Assert.Equal(3, values[0]);
        Assert.Equal(1, values[1]);
        Assert.Equal(2, values[2]);
        Assert.Equal(2, NumberStats.Median([1, 2, 3, 4]));
        Assert.Equal(-2, NumberStats.Median([-4, -1]));
        Assert.Equal(4, NumberStats.Median([4]));
        Assert.Equal(4L, NumberStats.Median([4L, 1L, 9L]));
        Assert.Equal(-2L, NumberStats.Median([-1L, -4L]));
        Assert.Equal(2.5m, NumberStats.Median([1m, 4m, 2m, 3m]));
        Assert.Equal(-2.5m, NumberStats.Median([-4m, -1m]));
        Assert.Equal(2.5d, NumberStats.Median([1d, 2d, 3d, 4d]));
        Assert.Equal(-2.5d, NumberStats.Median([-1d, -4d]));
    }

    [Fact]
    public void Stats_reject_null_and_empty()
    {
        Assert.Throws<ArgumentNullException>(() => NumberStats.Sum<int>(null!));
        Assert.Throws<ArgumentNullException>(() => NumberStats.Median<long>(null!));
        Assert.Throws<ArgumentNullException>(() => NumberStats.PopulationVariance<decimal>(null!));
        Assert.Throws<ArgumentException>(() => NumberStats.MeanTruncating(Array.Empty<double>()));
        Assert.Throws<ArgumentException>(() => NumberStats.Median(Array.Empty<int>()));
        Assert.Throws<ArgumentException>(() => NumberStats.PopulationVariance(Array.Empty<int>()));
        Assert.Throws<ArgumentException>(() => NumberStats.Min(Array.Empty<decimal>()));
        Assert.Throws<ArgumentException>(() => NumberStats.Max(Array.Empty<long>()));
    }

    [Fact]
    public void Min_and_max_cover_negatives_for_each_numeric_type()
    {
        Assert.Equal(-4, NumberStats.Min([3, -4, 2]));
        Assert.Equal(3, NumberStats.Max([3, -4, 2]));
        Assert.Equal(-4L, NumberStats.Min([3L, -4L, 2L]));
        Assert.Equal(3L, NumberStats.Max([3L, -4L, 2L]));
        Assert.Equal(-4m, NumberStats.Min([3m, -4m, 2m]));
        Assert.Equal(3m, NumberStats.Max([3m, -4m, 2m]));
        Assert.Equal(-4d, NumberStats.Min([3d, -4d, 2d]));
        Assert.Equal(3d, NumberStats.Max([3d, -4d, 2d]));
    }
}
