namespace DotNetMastery.Chapter03.Tests;

public class IteratorTests
{
    [Fact]
    public void Range_yields_a_checked_span()
    {
        Assert.Equal([3, 4, 5], Iterators.Range(3, 3).ToArray());
        Assert.Empty(Iterators.Range(5, 0));
        Assert.Equal([-1, 0], Iterators.Range(-1, 2).ToArray());
    }

    [Fact]
    public void Range_rejects_a_negative_count_before_enumeration()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Iterators.Range(0, -1));
    }

    [Fact]
    public void Range_overflows_while_enumerating()
    {
        IEnumerable<int> range = Iterators.Range(int.MaxValue, 2);
        using IEnumerator<int> enumerator = range.GetEnumerator();
        Assert.True(enumerator.MoveNext());
        Assert.Equal(int.MaxValue, enumerator.Current);
        Assert.Throws<OverflowException>(() => enumerator.MoveNext());
    }

    [Fact]
    public void FailAfter_throws_on_a_later_move_not_at_construction()
    {
        IEnumerable<int> sequence = Iterators.FailAfter(2);
        using IEnumerator<int> enumerator = sequence.GetEnumerator();
        Assert.True(enumerator.MoveNext());
        Assert.Equal(0, enumerator.Current);
        Assert.True(enumerator.MoveNext());
        Assert.Equal(1, enumerator.Current);
        Assert.Throws<InvalidOperationException>(() => enumerator.MoveNext());
    }

    [Fact]
    public void FailAfter_rejects_a_negative_prefix_immediately()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Iterators.FailAfter(-1));
    }

    [Fact]
    public void Iterator_finally_runs_when_foreach_throws()
    {
        var log = new List<string>();
        IEnumerable<int> Sequence()
        {
            try
            {
                log.Add("start");
                yield return 1;
            }
            finally
            {
                log.Add("finally");
            }
        }

        Assert.Throws<InvalidOperationException>(() =>
        {
            foreach (int value in Sequence())
            {
                Assert.Equal(1, value);
                throw new InvalidOperationException("stop");
            }
        });
        Assert.Equal(["start", "finally"], log);
    }
}
