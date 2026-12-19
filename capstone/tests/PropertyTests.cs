using CsCheck;

namespace DotNetMastery.Capstone.Tests;

public class PropertyTests
{
    [Fact]
    public void A_duplicate_title_is_rejected_and_the_first_row_stays()
    {
        Gen.Int[1, 8].Sample(count =>
        {
            string path = Path.Combine(Path.GetTempPath(), "forge-prop-" + Guid.NewGuid().ToString("N") + ".db");
            try
            {
                var store = new ForgeStore("Data Source=" + path + ";Pooling=false");
                store.Migrate();
                for (int i = 0; i < count; i++)
                {
                    CreateOutcome created = store.CreateAsync("ada", "2026-12-05", "title-" + i, "work", "k-" + i, CancellationToken.None).GetAwaiter().GetResult();
                    if (!created.Success)
                    {
                        return false;
                    }
                }

                CreateOutcome duplicate = store.CreateAsync("ada", "2026-12-06", "title-0", "other", "dup", CancellationToken.None).GetAwaiter().GetResult();
                IReadOnlyList<ForgeEntry> rows = store.ListByTagAsync("ada", "work", CancellationToken.None).GetAwaiter().GetResult();
                return !duplicate.Success && rows.Count == count;
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        });
    }

    [Fact]
    public void Two_entries_on_the_same_day_both_appear_in_the_report()
    {
        Gen.Const("2026-12-05").Sample(day =>
        {
            string path = Path.Combine(Path.GetTempPath(), "forge-tie-" + Guid.NewGuid().ToString("N") + ".db");
            try
            {
                var store = new ForgeStore("Data Source=" + path + ";Pooling=false");
                store.Migrate();
                store.CreateAsync("ada", day, "beta", "work", "tie-b", CancellationToken.None).GetAwaiter().GetResult();
                store.CreateAsync("ada", day, "alpha", "work", "tie-a", CancellationToken.None).GetAwaiter().GetResult();
                IReadOnlyList<string> titles = store.ReportTitlesAsync("ada", day, CancellationToken.None).GetAwaiter().GetResult();
                return titles.SequenceEqual(["alpha", "beta"]);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        });
    }
}
