namespace DotNetMastery.Chapter05.Tests;

public class PublicationTests
{
    [Fact]
    public void A_reader_sees_nothing_before_publication()
    {
        var publication = new Publication();
        Assert.False(publication.TryRead(out int value));
        Assert.Equal(0, value);
    }

    [Fact]
    public void Publication_makes_the_value_visible()
    {
        var publication = new Publication();
        publication.Publish(11);
        Assert.True(publication.TryRead(out int value));
        Assert.Equal(11, value);
    }

    [Fact]
    public async Task Readers_never_observe_a_successful_read_of_another_value()
    {
        var publication = new Publication();
        using var started = new CancellationTokenSource();
        Task[] readers = new Task[4];
        for (int i = 0; i < readers.Length; i++)
        {
            readers[i] = Task.Run(() =>
            {
                int value;
                while (!publication.TryRead(out value))
                {
                }

                Assert.Equal(8, value);
            });
        }

        publication.Publish(8);
        await Task.WhenAll(readers);
    }
}
