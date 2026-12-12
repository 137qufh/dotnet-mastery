namespace DotNetMastery.Chapter08.Tests;

public class SeamTests
{
    [Fact]
    public void Save_trims_and_reads_back_from_the_memory_store()
    {
        var store = new MemoryTextStore();
        string stored = NoteFile.Save(store, "note", "  body  ");
        Assert.Equal("body", stored);
        Assert.Equal("body", store.Read("note"));
    }

    [Fact]
    public void A_missing_note_reads_as_null()
    {
        var store = new MemoryTextStore();
        Assert.Null(store.Read("missing"));
    }

    [Fact]
    public void Save_rejects_a_blank_name()
    {
        Assert.Throws<ArgumentException>(() => NoteFile.Save(new MemoryTextStore(), "  ", "body"));
    }

    [Fact]
    public void Save_rejects_a_null_store()
    {
        Assert.Throws<ArgumentNullException>(() => NoteFile.Save(null!, "note", "body"));
    }

    [Fact]
    public void The_same_seed_replays_the_same_dice()
    {
        int[] first = Rolls(seed: 1);
        int[] second = Rolls(seed: 1);
        Assert.Equal(first, second);
        Assert.All(first, roll => Assert.InRange(roll, 1, 6));
    }

    [Fact]
    public void A_different_seed_is_not_required_to_match()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Dice.Roll(new Random(1), 0));
    }

    [Fact]
    public void A_null_random_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => Dice.Roll(null!, 6));
    }

    private static int[] Rolls(int seed)
    {
        var random = new Random(seed);
        return [Dice.Roll(random, 6), Dice.Roll(random, 6), Dice.Roll(random, 6)];
    }
}
