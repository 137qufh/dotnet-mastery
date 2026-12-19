namespace DotNetMastery.Capstone;

public static class TitleRules
{
    public static string? Validate(string? title)
    {
        throw new NotImplementedException();
    }

    public static string Normalize(string title)
    {
        throw new NotImplementedException();
    }
}

public sealed class ForgeEntry
{
    public int Id { get; set; }

    public string Owner { get; set; } = "";

    public string Day { get; set; } = "";

    public string Title { get; set; } = "";

    public string Tag { get; set; } = "";

    public int Version { get; set; }
}

public sealed class OutboxRow
{
    public int Id { get; set; }

    public string Kind { get; set; } = "";

    public string Payload { get; set; } = "";

    public string IdempotencyKey { get; set; } = "";
}

public sealed class IdempotencyRow
{
    public string Key { get; set; } = "";

    public string Owner { get; set; } = "";

    public int EntryId { get; set; }
}

public sealed class ForgeContext : DbContext
{
    public ForgeContext(DbContextOptions<ForgeContext> options)
        : base(options)
    {
        throw new NotImplementedException();
    }

    public DbSet<ForgeEntry> Entries { get; } = null!;

    public DbSet<OutboxRow> Outbox { get; } = null!;

    public DbSet<IdempotencyRow> Idempotency { get; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        throw new NotImplementedException();
    }
}
