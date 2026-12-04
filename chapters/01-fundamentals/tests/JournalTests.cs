namespace DotNetMastery.Chapter01.Tests;

public class JournalTests
{
    private static readonly DateOnly Day = new(2026, 12, 4);
    private static readonly DateOnly Earlier = new(2026, 11, 30);

    [Fact]
    public void Add_stores_trimmed_fields_and_ignores_later_edits_of_the_input_array()
    {
        var journal = new WorkJournal();
        string[] tags = ["  bug  ", "parser"];
        journal.Add(Day, "  fix parser  ", tags);
        tags[0] = "changed";
        JournalEntry entry = journal.Entries[0];
        Assert.Equal(Day, entry.Day);
        Assert.Equal("fix parser", entry.Title);
        Assert.Equal(new[] { "bug", "parser" }, entry.Tags);
        Assert.NotSame(entry.Tags, entry.Tags);
    }

    [Fact]
    public void Entries_is_a_snapshot()
    {
        var journal = new WorkJournal();
        journal.Add(Day, "one", ["a"]);
        IReadOnlyList<JournalEntry> first = journal.Entries;
        journal.Add(Day, "two", ["b"]);
        Assert.Single(first);
        Assert.Equal(2, journal.Entries.Count);
        Assert.NotSame(first, journal.Entries);
    }

    [Fact]
    public void Add_rejects_bad_titles_and_tags_without_keeping_them()
    {
        var journal = new WorkJournal();
        Assert.Throws<ArgumentNullException>(() => journal.Add(Day, null!, ["a"]));
        ArgumentException blank = Assert.Throws<ArgumentException>(() => journal.Add(Day, "   ", ["a"]));
        Assert.Equal(typeof(ArgumentException), blank.GetType());
        Assert.Equal("title", blank.ParamName);
        Assert.Throws<ArgumentException>(() => journal.Add(Day, new string('a', 81), ["a"]));
        journal.Add(Day, new string('a', 80), ["a"]);
        Assert.Throws<ArgumentException>(() => journal.Add(Day, "has\nnewline", ["a"]));
        Assert.Throws<ArgumentNullException>(() => journal.Add(Day, "t", null!));
        ArgumentException nullTag = Assert.Throws<ArgumentException>(() => journal.Add(Day, "t2", [null!]));
        Assert.Equal("tags", nullTag.ParamName);
        Assert.Throws<ArgumentException>(() => journal.Add(Day, "t3", ["a", "a"]));
        Assert.Throws<ArgumentException>(() => journal.Add(Day, "t4", ["   "]));
        Assert.Throws<ArgumentException>(() => journal.Add(Day, "t5", [new string('a', 21)]));
        Assert.Throws<ArgumentException>(() => journal.Add(Day, "t6", ["has space"]));
        Assert.Throws<ArgumentException>(() => journal.Add(Day, "t7", ["😀"]));
        journal.Add(Earlier, "pipe|ok", ["修复", "a-b_c", "５"]);
        Assert.Equal(2, journal.Entries.Count);
    }

    [Fact]
    public void Add_allows_the_same_title_on_another_day_only()
    {
        var journal = new WorkJournal();
        journal.Add(Day, "same", ["a"]);
        ArgumentException duplicate = Assert.Throws<ArgumentException>(() => journal.Add(Day, " same ", ["b"]));
        Assert.Contains("already exists", duplicate.Message, StringComparison.Ordinal);
        Assert.Single(journal.Entries);
        journal.Add(Earlier, "same", ["a"]);
        Assert.Equal(2, journal.Entries.Count);
    }

    [Fact]
    public void FindByTag_is_ordinal_and_does_not_trim_the_query()
    {
        var journal = new WorkJournal();
        journal.Add(Day, "one", ["Bug"]);
        journal.Add(Earlier, "two", ["bug"]);
        journal.Add(Day, "three", ["bug", "other"]);
        Assert.Equal(new[] { "two", "three" }, Titles(journal.FindByTag("bug")));
        Assert.Equal(new[] { "one" }, Titles(journal.FindByTag("Bug")));
        Assert.Empty(journal.FindByTag("nope"));
        Assert.Empty(journal.FindByTag(" bug "));
        Assert.Throws<ArgumentNullException>(() => journal.FindByTag(null!));
        Assert.Throws<ArgumentException>(() => journal.FindByTag("   "));
    }

    [Fact]
    public void Summarize_picks_the_earlier_day_when_counts_tie()
    {
        var journal = new WorkJournal();
        JournalSummary empty = journal.Summarize();
        Assert.Equal(0, empty.EntryCount);
        Assert.Null(empty.BusiestDay);
        Assert.Equal(0, empty.DistinctTagCount);

        journal.Add(Day, "later-1", ["a", "b"]);
        journal.Add(Day, "later-2", ["b"]);
        journal.Add(Earlier, "early-1", ["c"]);
        journal.Add(Earlier, "early-2", ["a"]);
        JournalSummary tied = journal.Summarize();
        Assert.Equal(4, tied.EntryCount);
        Assert.Equal(Earlier, tied.BusiestDay);
        Assert.Equal(3, tied.DistinctTagCount);

        journal.Add(Day, "later-3", ["d"]);
        Assert.Equal(Day, journal.Summarize().BusiestDay);
        Assert.Equal(4, journal.Summarize().DistinctTagCount);
    }

    [Fact]
    public void Summarize_counts_tag_case_as_distinct()
    {
        var journal = new WorkJournal();
        journal.Add(Day, "one", ["A"]);
        journal.Add(Day, "two", ["a"]);
        Assert.Equal(2, journal.Summarize().DistinctTagCount);
    }

    [Fact]
    public void Rename_keeps_position_and_tags_and_rejects_collisions()
    {
        var journal = new WorkJournal();
        journal.Add(Day, "a", ["t"]);
        journal.Add(Day, "b", ["u"]);
        journal.Add(Earlier, "c", ["v"]);
        journal.Rename(Day, " b ", "b");
        Assert.Equal(new[] { "a", "b", "c" }, Titles(journal.Entries));
        journal.Rename(Day, "b", "  bee  ");
        Assert.Equal("bee", journal.Entries[1].Title);
        Assert.Equal(new[] { "u" }, journal.Entries[1].Tags);
        Assert.Throws<ArgumentException>(() => journal.Rename(Day, "bee", "a"));
        Assert.Equal("bee", journal.Entries[1].Title);
        Assert.Throws<ArgumentException>(() => journal.Rename(Day, "missing", "z"));
        Assert.Throws<ArgumentNullException>(() => journal.Rename(Day, null!, "z"));
    }

    [Theory]
    [InlineData("2026-12-04|fix parser|bug, parser", "fix parser", "bug|parser")]
    [InlineData(" 2026-12-04 | title |", "title", "")]
    [InlineData("2026-12-04|title|   ", "title", "")]
    public void Parse_accepts_the_line_shape(string line, string title, string tagText)
    {
        string[] tags = tagText.Length == 0 ? [] : tagText.Split('|');
        JournalEntry entry = LineParser.Parse(line);
        Assert.Equal(Day, entry.Day);
        Assert.Equal(title, entry.Title);
        Assert.Equal(tags, entry.Tags);
    }

    [Theory]
    [InlineData("2026-12-04|title")]
    [InlineData("2026-12-04|title|a|b")]
    [InlineData("2026-13-01|title|a")]
    [InlineData("2026-02-31|title|a")]
    [InlineData("not-a-date|title|a")]
    public void Parse_rejects_a_bad_shape_or_date(string line)
    {
        Assert.Throws<FormatException>(() => LineParser.Parse(line));
    }

    [Fact]
    public void Parse_uses_argument_exceptions_for_field_rules()
    {
        Assert.Throws<ArgumentNullException>(() => LineParser.Parse(null!));
        Assert.Throws<ArgumentException>(() => LineParser.Parse("2026-12-04|   |a"));
        Assert.Throws<ArgumentException>(() => LineParser.Parse("2026-12-04|title|a,a"));
        Assert.Throws<ArgumentException>(() => LineParser.Parse("2026-12-04|title|a,"));
    }

    [Fact]
    public void Summary_constructor_rejects_an_empty_journal_that_still_names_a_day()
    {
        Assert.Throws<ArgumentException>(() => new JournalSummary(0, Day, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new JournalSummary(-1, null, 0));
        JournalSummary ok = new(0, null, 0);
        Assert.Null(ok.BusiestDay);
    }

    private static string[] Titles(IReadOnlyList<JournalEntry> entries)
    {
        var titles = new string[entries.Count];
        for (int i = 0; i < entries.Count; i++)
        {
            titles[i] = entries[i].Title;
        }

        return titles;
    }
}
