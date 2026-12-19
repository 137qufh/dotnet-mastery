namespace DotNetMastery.Chapter11.Tests;

public class CqrsTests
{
    [Fact]
    public void Add_then_list_returns_the_title()
    {
        var store = new MemoryEntryStore();
        Result<int> id = EntryCommands.Add(store, "ada", "ship");
        Assert.Equal(1, id.Value);
        Assert.Equal(["ship"], EntryQueries.ListTitles(store));
    }

    [Fact]
    public void A_failed_add_does_not_store_a_row()
    {
        var store = new MemoryEntryStore();
        Result<int> id = EntryCommands.Add(store, "ada", " ");
        Assert.False(id.IsSuccess);
        Assert.Empty(EntryQueries.ListTitles(store));
    }

    [Fact]
    public void Rename_updates_the_stored_instance()
    {
        var store = new MemoryEntryStore();
        int id = EntryCommands.Add(store, "ada", "ship").Value;
        Result<string> renamed = EntryCommands.Rename(store, id, "shipped");
        Assert.Equal("shipped", renamed.Value);
        Assert.Equal(["shipped"], EntryQueries.ListTitles(store));
    }

    [Fact]
    public void Rename_of_a_missing_id_is_a_result()
    {
        var store = new MemoryEntryStore();
        Result<string> renamed = EntryCommands.Rename(store, 9, "ship");
        Assert.Equal("Entry was not found.", renamed.Error);
    }

    [Fact]
    public void Commands_and_queries_share_one_store()
    {
        var store = new MemoryEntryStore();
        EntryCommands.Add(store, "ada", "ship");
        EntryCommands.Add(store, "bea", "note");
        Assert.Equal(["ship", "note"], EntryQueries.ListTitles(store));
    }

    [Fact]
    public void Add_rejects_a_null_store()
    {
        Assert.Throws<ArgumentNullException>(() => EntryCommands.Add(null!, "ada", "ship"));
    }

    [Fact]
    public void List_rejects_a_null_store()
    {
        Assert.Throws<ArgumentNullException>(() => EntryQueries.ListTitles(null!));
    }
}
