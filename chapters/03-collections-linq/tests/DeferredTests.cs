namespace DotNetMastery.Chapter03.Tests;

public class DeferredTests
{
    [Fact]
    public void TimesTen_sees_items_added_after_the_query_is_built()
    {
        var source = new List<int> { 1, 2 };
        IEnumerable<int> query = Deferred.TimesTen(source);
        source.Add(3);
        Assert.Equal([10, 20, 30], query.ToArray());
    }

    [Fact]
    public void TimesTen_runs_again_when_enumerated_again()
    {
        var source = new List<int> { 1 };
        IEnumerable<int> query = Deferred.TimesTen(source);
        Assert.Equal([10], query.ToArray());
        source[0] = 4;
        Assert.Equal([40], query.ToArray());
    }

    [Fact]
    public void CountTwice_enumerates_the_source_twice()
    {
        int pulls = 0;
        IEnumerable<int> source = Pull();
        Assert.Equal(6, Deferred.CountTwice(source));
        Assert.Equal(6, pulls);

        IEnumerable<int> Pull()
        {
            pulls++;
            yield return 1;
            pulls++;
            yield return 2;
            pulls++;
            yield return 3;
        }
    }

    [Fact]
    public void Deferred_helpers_reject_null()
    {
        Assert.Throws<ArgumentNullException>(() => Deferred.TimesTen(null!));
        Assert.Throws<ArgumentNullException>(() => Deferred.CountTwice(null!));
    }
}
