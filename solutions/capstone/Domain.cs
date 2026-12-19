namespace DotNetMastery.Capstone;

public static class TitleRules
{
    public static string? Validate(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return "Title is required.";
        }

        string trimmed = title.Trim();
        if (trimmed.Length > 80)
        {
            return "Title must be 1..80 characters.";
        }

        if (trimmed.Contains('\n') || trimmed.Contains('\r'))
        {
            return "Title must not contain a newline.";
        }

        return null;
    }

    public static string Normalize(string title)
    {
        return title.Trim();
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
        Entries = Set<ForgeEntry>();
        Outbox = Set<OutboxRow>();
        Idempotency = Set<IdempotencyRow>();
    }

    public DbSet<ForgeEntry> Entries { get; }

    public DbSet<OutboxRow> Outbox { get; }

    public DbSet<IdempotencyRow> Idempotency { get; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ForgeEntry>(entity =>
        {
            entity.HasKey(row => row.Id);
            entity.HasIndex(row => new { row.Owner, row.Title }).IsUnique();
            entity.Property(row => row.Owner).HasMaxLength(40);
            entity.Property(row => row.Title).HasMaxLength(80);
            entity.Property(row => row.Tag).HasMaxLength(40);
        });
        modelBuilder.Entity<OutboxRow>(entity => entity.HasKey(row => row.Id));
        modelBuilder.Entity<IdempotencyRow>(entity => entity.HasKey(row => row.Key));
    }
}
