namespace DotNetMastery.Chapter10;

[DbContext(typeof(JournalContext))]
[Migration("20261212000000_InitialJournal")]
public sealed class InitialJournal : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Entries",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Owner = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                Day = table.Column<string>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                Tag = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                Version = table.Column<int>(type: "INTEGER", nullable: false),
                Archived = table.Column<bool>(type: "INTEGER", nullable: false),
                Origin_Source = table.Column<string>(type: "TEXT", nullable: false),
                Origin_WrittenAt = table.Column<string>(type: "TEXT", nullable: false),
                Tone_Name = table.Column<string>(type: "TEXT", nullable: false),
                Tone_Rank = table.Column<int>(type: "INTEGER", nullable: false),
            },
            constraints: table => table.PrimaryKey("PK_Entries", x => x.Id));
        migrationBuilder.CreateIndex(name: "IX_Entries_Owner", table: "Entries", column: "Owner");
        migrationBuilder.CreateTable(
            name: "EntryLabels",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                EntryId = table.Column<int>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EntryLabels", x => x.Id);
                table.ForeignKey(
                    name: "FK_EntryLabels_Entries_EntryId",
                    column: x => x.EntryId,
                    principalTable: "Entries",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });
        migrationBuilder.CreateTable(
            name: "Outbox",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Kind = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                Payload = table.Column<string>(type: "TEXT", nullable: false),
                IdempotencyKey = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                DeliveryCount = table.Column<int>(type: "INTEGER", nullable: false),
            },
            constraints: table => table.PrimaryKey("PK_Outbox", x => x.Id));
        migrationBuilder.CreateTable(
            name: "Deliveries",
            columns: table => new
            {
                IdempotencyKey = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
            },
            constraints: table => table.PrimaryKey("PK_Deliveries", x => x.IdempotencyKey));
        migrationBuilder.Sql(
            """
            INSERT INTO "Entries" ("Id", "Owner", "Day", "Title", "Tag", "Version", "Archived", "Origin_Source", "Origin_WrittenAt", "Tone_Name", "Tone_Rank")
            VALUES (1, 'ada', '2026-12-05', 'ship', 'work', 0, 0, '', '2026-12-05 08:00:00+00:00', 'plain', 1);
            INSERT INTO sqlite_sequence ("name", "seq") VALUES ('Entries', 1);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("Deliveries");
        migrationBuilder.DropTable("Outbox");
        migrationBuilder.DropTable("EntryLabels");
        migrationBuilder.DropTable("Entries");
    }
}

[DbContext(typeof(JournalContext))]
[Migration("20261212000100_BackfillOrigin")]
public sealed class BackfillOrigin : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE \"Entries\" SET \"Origin_Source\" = 'backfill' WHERE \"Origin_Source\" = '';");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE \"Entries\" SET \"Origin_Source\" = '' WHERE \"Origin_Source\" = 'backfill';");
    }
}

public static class JournalMigrator
{
    public static void Migrate(JournalContext db)
    {
        ArgumentNullException.ThrowIfNull(db);
        db.Database.Migrate();
    }

    public static bool HasHistory(SqliteConnection connection)
    {
        ArgumentNullException.ThrowIfNull(connection);
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = '__EFMigrationsHistory'";
        return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture) == 1;
    }

    public static int HistoryRows(SqliteConnection connection)
    {
        ArgumentNullException.ThrowIfNull(connection);
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM \"__EFMigrationsHistory\"";
        return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
    }

    public static string Script(JournalContext db)
    {
        ArgumentNullException.ThrowIfNull(db);
        IMigrator migrator = db.GetService<IMigrator>();
        return migrator.GenerateScript(fromMigration: null, toMigration: null, options: MigrationsSqlGenerationOptions.Script);
    }

    public static string IdempotentScript(JournalContext db)
    {
        ArgumentNullException.ThrowIfNull(db);
        IMigrator migrator = db.GetService<IMigrator>();
        return migrator.GenerateScript(fromMigration: null, toMigration: null, options: MigrationsSqlGenerationOptions.Idempotent);
    }
}
