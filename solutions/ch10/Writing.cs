namespace DotNetMastery.Chapter10;

public static class EntryFactory
{
    public static JournalEntry Create(string owner, DateOnly day, string title, string tag)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(tag);
        return new JournalEntry
        {
            Owner = owner,
            Day = day,
            Title = title,
            Tag = tag,
            Origin = new JournalOrigin
            {
                Source = "journal",
                WrittenAt = new DateTimeOffset(2026, 12, 5, 8, 0, 0, TimeSpan.Zero),
            },
            Tone = new EntryTone { Rank = 1, Name = "plain" },
            Labels = [new EntryLabel { Name = tag }],
        };
    }
}

public static class EntryWriter
{
    public static Task<string> Merge(JournalContext db, JournalEntry entity, string incoming, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(incoming);
        return MergeCore(db, entity, incoming, cancellationToken);
    }

    private static async Task<string> MergeCore(JournalContext db, JournalEntry entity, string incoming, CancellationToken cancellationToken)
    {
        entity.Title = incoming;
        try
        {
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (DbUpdateConcurrencyException)
        {
            await db.Entry(entity).ReloadAsync(cancellationToken).ConfigureAwait(false);
            if (!string.Equals(entity.Title, incoming, StringComparison.Ordinal))
            {
                entity.Title = entity.Title + "|" + incoming;
                await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        return entity.Title;
    }
}

public static class BulkEdits
{
    public static Task<int> Retag(JournalContext db, string owner, string tag, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(tag);
        return db.Entries.Where(e => e.Owner == owner).ExecuteUpdateAsync(setters => setters.SetProperty(e => e.Tag, tag), cancellationToken);
    }

    public static Task<int> DeleteOwner(JournalContext db, string owner, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(owner);
        return db.Entries.Where(e => e.Owner == owner).ExecuteDeleteAsync(cancellationToken);
    }
}

public readonly record struct PoolObservation(bool SameInstance, int TrackedBeforeRelease, int TrackedAfterReuse);

public static class ContextPoolDemo
{
    public static PoolObservation ObserveReuse(string source)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);
        var services = new ServiceCollection();
        services.AddDbContextPool<JournalContext>(options => options.UseSqlite("Data Source=" + source));
        using ServiceProvider provider = services.BuildServiceProvider();
        JournalContext first;
        int trackedBefore;
        using (IServiceScope scope = provider.CreateScope())
        {
            first = scope.ServiceProvider.GetRequiredService<JournalContext>();
            JournalEntry entry = first.Entries.OrderBy(e => e.Id).First();
            entry.Title = "pooled";
            trackedBefore = first.ChangeTracker.Entries().Count();
        }

        using IServiceScope again = provider.CreateScope();
        JournalContext second = again.ServiceProvider.GetRequiredService<JournalContext>();
        return new PoolObservation(ReferenceEquals(first, second), trackedBefore, second.ChangeTracker.Entries().Count());
    }
}
