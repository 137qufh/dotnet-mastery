namespace DotNetMastery.Chapter10;

[DbContext(typeof(JournalContext))]
[Migration("20261212000000_InitialJournal")]
public sealed class InitialJournal : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        throw new NotImplementedException();
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        throw new NotImplementedException();
    }
}

[DbContext(typeof(JournalContext))]
[Migration("20261212000100_BackfillOrigin")]
public sealed class BackfillOrigin : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        throw new NotImplementedException();
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        throw new NotImplementedException();
    }
}

public static class JournalMigrator
{
    public static void Migrate(JournalContext db)
    {
        throw new NotImplementedException();
    }

    public static bool HasHistory(SqliteConnection connection)
    {
        throw new NotImplementedException();
    }

    public static int HistoryRows(SqliteConnection connection)
    {
        throw new NotImplementedException();
    }

    public static string Script(JournalContext db)
    {
        throw new NotImplementedException();
    }

    public static string IdempotentScript(JournalContext db)
    {
        throw new NotImplementedException();
    }
}
