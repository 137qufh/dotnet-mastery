namespace DotNetMastery.Chapter11.Tests;

public class DomainTests
{
    [Fact]
    public void A_blank_title_is_a_result_not_an_exception()
    {
        Result<EntryTitle> result = EntryTitle.Parse("  ");
        Assert.False(result.IsSuccess);
        Assert.Equal("Title is required.", result.Error);
    }

    [Fact]
    public void A_newline_title_is_rejected()
    {
        Result<EntryTitle> result = EntryTitle.Parse("a\nb");
        Assert.Equal("Title must not contain a newline.", result.Error);
    }

    [Fact]
    public void An_eighty_character_title_is_kept_and_trimmed()
    {
        Result<EntryTitle> result = EntryTitle.Parse(" " + new string('a', 80) + " ");
        Assert.True(result.IsSuccess);
        Assert.Equal(80, result.Value.Text.Length);
    }

    [Fact]
    public void Eighty_one_characters_fail()
    {
        Result<EntryTitle> result = EntryTitle.Parse(new string('a', 81));
        Assert.Equal("Title must be 1..80 characters.", result.Error);
    }

    [Fact]
    public void Creating_an_entry_emits_one_domain_event()
    {
        Result<JournalEntry> created = JournalEntry.Create(1, " ada ", "ship");
        Assert.True(created.IsSuccess);
        JournalEntry entry = created.Value!;
        Assert.Equal("ada", entry.Owner);
        EntryAdded added = Assert.Single(entry.DomainEvents);
        Assert.Equal(1, added.Id);
        Assert.Equal("ship", added.Title);
    }

    [Fact]
    public void A_missing_owner_does_not_throw()
    {
        Result<JournalEntry> created = JournalEntry.Create(1, " ", "ship");
        Assert.Equal("Owner is required.", created.Error);
    }

    [Fact]
    public void A_non_positive_id_is_a_failed_result()
    {
        Assert.Equal("Id must be positive.", JournalEntry.Create(0, "ada", "ship").Error);
    }

    [Fact]
    public void Rename_appends_another_event()
    {
        JournalEntry entry = JournalEntry.Create(4, "ada", "ship").Value!;
        Result<string> renamed = entry.Rename("shipped");
        Assert.Equal("shipped", renamed.Value);
        Assert.Equal(2, entry.DomainEvents.Count);
        Assert.Equal("shipped", entry.Title);
    }

    [Fact]
    public void Rename_keeps_the_old_title_when_the_new_one_is_blank()
    {
        JournalEntry entry = JournalEntry.Create(4, "ada", "ship").Value!;
        Result<string> renamed = entry.Rename(" ");
        Assert.False(renamed.IsSuccess);
        Assert.Equal("ship", entry.Title);
        Assert.Single(entry.DomainEvents);
    }

    [Fact]
    public void Failure_rejects_a_blank_error()
    {
        Assert.Throws<ArgumentException>(() => Results.Failure<int>(" "));
    }
}
