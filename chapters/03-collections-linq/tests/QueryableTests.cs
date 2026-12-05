namespace DotNetMastery.Chapter03.Tests;

public class QueryableTests
{
    [Fact]
    public void GreaterThan_is_a_queryable_and_reads_the_live_array()
    {
        int[] values = [1, 2, 3];
        IQueryable<int> query = Queryables.GreaterThan(values, 1);
        Assert.IsAssignableFrom<IQueryable<int>>(query);
        values[1] = 0;
        Assert.Equal([3], query.ToArray());
    }

    [Fact]
    public void NodeKind_is_a_call_expression()
    {
        Assert.Equal("Call", Queryables.NodeKind([1, 2, 3]));
    }

    [Fact]
    public void ExecutesLocally_matches_linq_to_objects()
    {
        Assert.True(Queryables.ExecutesLocally([1, 2, 3, 4], 2));
        Assert.Throws<ArgumentNullException>(() => Queryables.GreaterThan(null!, 0));
    }
}
