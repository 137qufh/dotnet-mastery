namespace DotNetMastery.Chapter05.Tests;

public class AtomicTests
{
    [Fact]
    public void Add_returns_the_updated_value()
    {
        int location = 3;
        Assert.Equal(5, Atomics.Add(ref location, 2));
        Assert.Equal(5, location);
    }

    [Fact]
    public void Compare_then_swap_replaces_the_expected_value()
    {
        int location = 4;
        Assert.Equal(4, Atomics.CompareThenSwap(ref location, 4, 9));
        Assert.Equal(9, location);
    }

    [Fact]
    public void Compare_then_swap_leaves_an_unexpected_value()
    {
        int location = 4;
        Assert.Equal(4, Atomics.CompareThenSwap(ref location, 1, 9));
        Assert.Equal(4, location);
    }

    [Fact]
    public async Task Concurrent_adds_reach_the_exact_total()
    {
        int location = 0;
        Task[] tasks = new Task[8];
        for (int i = 0; i < tasks.Length; i++)
        {
            tasks[i] = Task.Run(() =>
            {
                for (int n = 0; n < 250; n++)
                {
                    Atomics.Add(ref location, 1);
                }
            });
        }

        await Task.WhenAll(tasks);
        Assert.Equal(2000, location);
    }
}
