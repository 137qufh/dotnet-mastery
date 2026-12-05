namespace DotNetMastery.Chapter05.Tests;

public class TableTests
{
    [Theory]
    [InlineData("", 0)]
    [InlineData("1", 1)]
    [InlineData("1,2", 3)]
    [InlineData("1,2,3", 6)]
    [InlineData("4,5", 9)]
    [InlineData("-2,5", 3)]
    [InlineData("10", 10)]
    [InlineData("0,0,1", 1)]
    [InlineData("8,1,1", 10)]
    [InlineData("-4,-1", -5)]
    [InlineData("2,2,2,2", 8)]
    [InlineData("100", 100)]
    [InlineData("7,8", 15)]
    [InlineData("1,1,1,1,1", 5)]
    [InlineData("-10,10", 0)]
    [InlineData("6,6", 12)]
    public async Task Sequential_parallel_and_plinq_sums_agree(string text, int sum)
    {
        int[] values = text.Length == 0
            ? []
            : text.Split(',').Select(part => int.Parse(part, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        Assert.Equal(sum, await Cooperative.SumAsync(values, CancellationToken.None));
        Assert.Equal(sum, await ParallelWork.SumAsync(values, 2));
        Assert.Equal(sum, ParallelWork.PlinqSum(values));
    }

    [Theory]
    [InlineData("a", "a", 1)]
    [InlineData("a,a", "a", 2)]
    [InlineData("a,b,a", "b", 1)]
    [InlineData("Bug,bug", "Bug", 1)]
    [InlineData("x,y,x,y", "y", 2)]
    [InlineData("one", "one", 1)]
    [InlineData("aa,aa,aa", "aa", 3)]
    [InlineData("a,b,c", "c", 1)]
    [InlineData("z,z", "z", 2)]
    [InlineData("left,right,left", "left", 2)]
    public async Task Word_counts_match(string text, string word, int count)
    {
        string[] words = text.Split(',');
        IReadOnlyDictionary<string, int> counts = await WordCounts.CountAsync(words, 3);
        Assert.Equal(count, counts[word]);
    }

    [Theory]
    [InlineData(0, 1, 0)]
    [InlineData(2, 1, 2)]
    [InlineData(2, 3, 4)]
    [InlineData(-5, 1, -5)]
    [InlineData(-1, 2, 0)]
    [InlineData(10, 2, 11)]
    [InlineData(4, 4, 7)]
    [InlineData(8, 1, 8)]
    public async Task Range_endpoints_match(int start, int count, int last)
    {
        var values = new List<int>();
        await foreach (int value in Sequences.RangeAsync(start, count))
        {
            values.Add(value);
        }

        Assert.Equal(count, values.Count);
        Assert.Equal(start, values[0]);
        Assert.Equal(last, values[^1]);
    }
}
