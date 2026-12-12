namespace DotNetMastery.Chapter10;

public readonly record struct EntryId(int Value);

public sealed class JournalOrigin
{
    public string Source { get; set; } = "";

    public DateTimeOffset WrittenAt { get; set; }
}

public sealed class EntryTone
{
    public int Rank { get; set; }

    public string Name { get; set; } = "";
}

public sealed class EntryLabel
{
    public int Id { get; set; }

    public EntryId EntryId { get; set; }

    public string Name { get; set; } = "";

    public JournalEntry? Entry { get; set; }
}

public sealed class JournalEntry
{
    public EntryId Id { get; set; }

    public string Owner { get; set; } = "";

    public DateOnly Day { get; set; }

    public string Title { get; set; } = "";

    public string Tag { get; set; } = "";

    public int Version { get; set; }

    public bool Archived { get; set; }

    public JournalOrigin Origin { get; set; } = new();

    public EntryTone Tone { get; set; } = new();

    public List<EntryLabel> Labels { get; set; } = [];
}

public sealed class OutboxMessage
{
    public int Id { get; set; }

    public string Kind { get; set; } = "";

    public string Payload { get; set; } = "";

    public string IdempotencyKey { get; set; } = "";

    public int DeliveryCount { get; set; }
}

public sealed class AppliedDelivery
{
    public string IdempotencyKey { get; set; } = "";
}

public static class JournalModel
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        throw new NotImplementedException();
    }
}

public sealed class JournalContext : DbContext
{
    public JournalContext(DbContextOptions<JournalContext> options)
        : base(options)
    {
        throw new NotImplementedException();
    }

    public DbSet<JournalEntry> Entries { get; set; } = null!;

    public DbSet<EntryLabel> Labels { get; set; } = null!;

    public DbSet<OutboxMessage> Outbox { get; set; } = null!;

    public DbSet<AppliedDelivery> Deliveries { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        throw new NotImplementedException();
    }

    public override int SaveChanges()
    {
        throw new NotImplementedException();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    private void BumpVersions()
    {
        throw new NotImplementedException();
    }
}
