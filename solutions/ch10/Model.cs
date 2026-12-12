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
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.Entity<JournalEntry>(entry =>
        {
            entry.ToTable("Entries");
            entry.HasKey(e => e.Id);
            entry.Property(e => e.Id)
                .HasConversion(id => id.Value, value => new EntryId(value))
                .ValueGeneratedOnAdd()
                .HasSentinel(default(EntryId));
            entry.Property(e => e.Owner).HasMaxLength(40).IsRequired();
            entry.Property(e => e.Title).HasMaxLength(80).IsRequired();
            entry.Property(e => e.Tag).HasMaxLength(40).IsRequired();
            entry.Property(e => e.Version).IsConcurrencyToken();
            entry.HasIndex(e => e.Owner).HasDatabaseName("IX_Entries_Owner");
            entry.OwnsOne(e => e.Origin);
            entry.ComplexProperty(e => e.Tone);
            entry.HasQueryFilter(e => !e.Archived);
            entry.HasMany(e => e.Labels)
                .WithOne(label => label.Entry!)
                .HasForeignKey(label => label.EntryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EntryLabel>(label =>
        {
            label.ToTable("EntryLabels");
            label.Property(l => l.Name).HasMaxLength(40).IsRequired();
            label.Property(l => l.EntryId).HasConversion(id => id.Value, value => new EntryId(value));
        });

        modelBuilder.Entity<OutboxMessage>(message =>
        {
            message.ToTable("Outbox");
            message.Property(m => m.Kind).HasMaxLength(40).IsRequired();
            message.Property(m => m.Payload).IsRequired();
            message.Property(m => m.IdempotencyKey).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<AppliedDelivery>(delivery =>
        {
            delivery.ToTable("Deliveries");
            delivery.HasKey(d => d.IdempotencyKey);
            delivery.Property(d => d.IdempotencyKey).HasMaxLength(200);
        });
    }
}

public sealed class JournalContext : DbContext
{
    public JournalContext(DbContextOptions<JournalContext> options)
        : base(options)
    {
    }

    public DbSet<JournalEntry> Entries { get; set; } = null!;

    public DbSet<EntryLabel> Labels { get; set; } = null!;

    public DbSet<OutboxMessage> Outbox { get; set; } = null!;

    public DbSet<AppliedDelivery> Deliveries { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        JournalModel.Configure(modelBuilder);
    }

    public override int SaveChanges()
    {
        BumpVersions();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        BumpVersions();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void BumpVersions()
    {
        foreach (EntityEntry<JournalEntry> entry in ChangeTracker.Entries<JournalEntry>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.Version++;
            }
        }
    }
}
