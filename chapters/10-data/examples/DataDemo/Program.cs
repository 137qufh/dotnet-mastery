using DotNetMastery.Chapter10;
using Microsoft.EntityFrameworkCore;

var failures = new List<string>();
string source = JournalDatabase.MemorySource();
await using var keep = JournalDatabase.Open(source);
var counter = new CommandCounter();
await using var db = JournalDatabase.Create(source, counter);
await db.Database.EnsureCreatedAsync();
counter.Reset();

string filter = JournalQueries.FilterSql(db, "ada", new DateOnly(2026, 12, 5));
Console.WriteLine("FILTER:");
Console.WriteLine(filter);
Expect("filter-day", filter.Contains("'2026-12-05'", StringComparison.Ordinal));
Expect("filter-archived", filter.Contains("NOT (\"e\".\"Archived\")", StringComparison.Ordinal));

for (int i = 0; i < 3; i++)
{
    db.Entries.Add(EntryFactory.Create("ada", new DateOnly(2026, 12, 5), "t" + i, "work"));
}

await db.SaveChangesAsync();
Expect("inserts", counter.Commands == 6);
counter.Reset();
await EntryReader.LoadWithNPlusOne(db, CancellationToken.None);
Console.WriteLine("NPLUS1 commands=" + counter.Commands);
Console.WriteLine(counter.Texts[0].Trim());
Console.WriteLine(counter.Texts[1].Trim());
Expect("nplus1", counter.Commands == 4);
counter.Reset();
await EntryReader.LoadWithInclude(db, CancellationToken.None);
Console.WriteLine("INCLUDE commands=" + counter.Commands);
Console.WriteLine(counter.Texts[0].Trim());
Expect("include", counter.Commands == 1 && counter.Texts[0].Contains("LEFT JOIN", StringComparison.Ordinal));
counter.Reset();
await EntryReader.LoadSplit(db, CancellationToken.None);
Console.WriteLine("SPLIT commands=" + counter.Commands);
Expect("split", counter.Commands == 2);
counter.Reset();
await JournalQueries.TitlesLongerThan(db, 1, CancellationToken.None);
Console.WriteLine("LENGTH:");
Console.WriteLine(counter.Texts[^1].Trim());
Expect("length", counter.Texts[^1].Contains("length(\"e\".\"Title\")", StringComparison.Ordinal));

try
{
    await JournalQueries.CountOddTitles(db, CancellationToken.None);
    Expect("client", false);
}
catch (InvalidOperationException ex)
{
    string line = ex.Message.Split('\n').First(text => text.Contains("could not be translated", StringComparison.Ordinal)).Trim();
    Console.WriteLine("CLIENT:");
    Console.WriteLine(line);
    Expect("client", line.Contains("TitleRules.OddLength", StringComparison.Ordinal));
}

await using var winner = JournalDatabase.Create(source);
await using var loser = JournalDatabase.Create(source);
JournalEntry left = await winner.Entries.OrderBy(e => e.Id).FirstAsync();
JournalEntry right = await loser.Entries.OrderBy(e => e.Id).FirstAsync();
left.Title = "alpha";
await winner.SaveChangesAsync();
right.Title = "beta";
try
{
    await loser.SaveChangesAsync();
    Expect("conflict", false);
}
catch (DbUpdateConcurrencyException ex)
{
    Console.WriteLine("CONFLICT:");
    Console.WriteLine(ex.Message.Split('\n')[0]);
    Expect("conflict", ex.Message.Contains("affected 0 row(s)", StringComparison.Ordinal));
}

string merged = await EntryWriter.Merge(loser, right, "beta", CancellationToken.None);
Console.WriteLine("MERGED " + merged);
Expect("merged", merged == "alpha|beta");

SnapshotRead read = IsolationLab.ReadAcrossACommittedWrite(Path.Combine(Path.GetTempPath(), "datademo-" + Guid.NewGuid().ToString("N") + ".db"));
Console.WriteLine($"SNAPSHOT first={read.First} during={read.DuringUncommitted} inside={read.AfterCommitInsideReader} after={read.AfterReaderCommits}");
Expect("snapshot", read.First == "ship" && read.DuringUncommitted == "ship" && read.AfterCommitInsideReader == "ship" && read.AfterReaderCommits == "changed");

IReadOnlyList<string> safe = DapperReport.Titles(keep, "x' OR '1'='1");
IReadOnlyList<string> unsafeTitles = DapperReport.ConcatenatedTitles(keep, "x' OR '1'='1");
Console.WriteLine("DAPPER safe=" + safe.Count + " unsafe=" + unsafeTitles.Count);
Expect("dapper", safe.Count == 0 && unsafeTitles.Count >= 3);

IReadOnlyList<string> plan = PlanReader.Explain(keep, PlanQuery.Owner);
IReadOnlyList<string> scan = PlanReader.Explain(keep, PlanQuery.Title);
Console.WriteLine("PLAN " + plan[0]);
Console.WriteLine("TITLE-PLAN " + scan[0]);
Expect("plan", plan[0].Contains("SEARCH Entries USING INDEX IX_Entries_Owner", StringComparison.Ordinal));
Expect("scan", scan[0].Contains("SCAN Entries", StringComparison.Ordinal));

try
{
    _ = JournalMigrator.IdempotentScript(db);
    Expect("idempotent", false);
}
catch (NotSupportedException ex)
{
    Console.WriteLine("IDEMPOTENT:");
    Console.WriteLine(ex.Message.Split('\n')[0]);
    Expect("idempotent", ex.Message.Contains("not currently supported for SQLite", StringComparison.Ordinal));
}

if (failures.Count > 0)
{
    foreach (string failure in failures)
    {
        Console.Error.WriteLine(failure);
    }

    return 1;
}

Console.WriteLine("DataDemo: ok");
return 0;

void Expect(string name, bool ok)
{
    if (!ok)
    {
        failures.Add(name);
    }
}
