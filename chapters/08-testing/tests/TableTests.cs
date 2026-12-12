namespace DotNetMastery.Chapter08.Tests;

public class TableTests
{
    [Theory]
    [InlineData(0, "F")]
    [InlineData(59, "F")]
    [InlineData(60, "D")]
    [InlineData(69, "D")]
    [InlineData(70, "C")]
    [InlineData(79, "C")]
    [InlineData(80, "B")]
    [InlineData(89, "B")]
    [InlineData(90, "A")]
    [InlineData(100, "A")]
    public void Band_boundaries(int score, string expected) =>
        Assert.Equal(expected, Grade.Band(score));

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void Band_rejects_out_of_range(int score) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Grade.Band(score));

    [Theory]
    [InlineData(-5, 0)]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(10, 10)]
    [InlineData(11, 10)]
    [InlineData(100, 10)]
    public void Clamp_boundaries(int value, int expected) =>
        Assert.Equal(expected, CoverageSample.Clamp(value));

    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(1, 3, true)]
    [InlineData(3, 3, true)]
    [InlineData(0, 3, false)]
    [InlineData(4, 3, false)]
    public void Contains_boundaries(int point, int end, bool expected) =>
        Assert.Equal(expected, new Interval(1, end).Contains(point));

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(6)]
    [InlineData(20)]
    public void Roll_stays_inside_the_closed_range(int sides)
    {
        var random = new Random(7);
        for (int i = 0; i < 20; i++)
        {
            Assert.InRange(Dice.Roll(random, sides), 1, sides);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Roll_rejects_non_positive_sides(int sides) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Dice.Roll(new Random(1), sides));

    [Theory]
    [InlineData("hello", 1, "hello")]
    [InlineData("  hello", 1, "hello")]
    [InlineData("hello  ", 1, "hello")]
    [InlineData("   ", 0, "")]
    public void Publish_trims_or_skips(string message, int sent, string recorded)
    {
        var notifier = new RecordingNotifier();
        Assert.Equal(sent, Publisher.Publish(notifier, message));
        if (sent == 0)
        {
            Assert.Empty(notifier.Messages);
        }
        else
        {
            Assert.Equal(recorded, notifier.Messages[0]);
        }
    }

    [Theory]
    [InlineData("  a  ", "a")]
    [InlineData("a", "a")]
    [InlineData("  a b  ", "a b")]
    public void Save_stores_the_trimmed_text(string text, string expected)
    {
        var store = new MemoryTextStore();
        Assert.Equal(expected, NoteFile.Save(store, "n", text));
        Assert.Equal(expected, store.Read("n"));
    }
}
