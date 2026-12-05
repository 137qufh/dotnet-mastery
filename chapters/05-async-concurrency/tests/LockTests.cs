namespace DotNetMastery.Chapter05.Tests;

public class LockTests
{
    [Fact]
    public void A_new_counter_reads_zero()
    {
        Assert.Equal(0, new LockedCounter().Read());
    }

    [Fact]
    public void Adds_are_visible_to_the_next_read()
    {
        var counter = new LockedCounter();
        counter.Add(2);
        counter.Add(3);
        Assert.Equal(5, counter.Read());
    }

    [Fact]
    public async Task Concurrent_adds_do_not_lose_updates()
    {
        var counter = new LockedCounter();
        Task[] tasks = new Task[8];
        for (int i = 0; i < tasks.Length; i++)
        {
            tasks[i] = Task.Run(() =>
            {
                for (int n = 0; n < 200; n++)
                {
                    counter.Add(1);
                }
            });
        }

        await Task.WhenAll(tasks);
        Assert.Equal(1600, counter.Read());
    }

    [Fact]
    public void Checked_add_rejects_overflow()
    {
        var counter = new LockedCounter();
        counter.Add(int.MaxValue);
        Assert.Throws<OverflowException>(() => counter.Add(1));
    }
}
