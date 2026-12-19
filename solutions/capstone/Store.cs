using Dapper;
using Microsoft.Data.Sqlite;

namespace DotNetMastery.Capstone;

public sealed class ForgeStore
{
    private readonly string connectionString;

    public ForgeStore(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        this.connectionString = connectionString;
        ConnectionString = connectionString;
    }

    public string ConnectionString { get; }

    public ForgeContext Open()
    {
        var options = new DbContextOptionsBuilder<ForgeContext>()
            .UseSqlite(connectionString)
            .Options;
        return new ForgeContext(options);
    }

    public void Migrate()
    {
        using ForgeContext db = Open();
        db.Database.Migrate();
    }

    public Task<ForgeEntry?> FindAsync(int id, CancellationToken cancellationToken)
    {
        return FindCoreAsync(id, cancellationToken);
    }

    public Task<IReadOnlyList<ForgeEntry>> ListByTagAsync(string owner, string tag, CancellationToken cancellationToken)
    {
        return ListByTagCoreAsync(owner, tag, cancellationToken);
    }

    public Task<CreateOutcome> CreateAsync(string owner, string day, string title, string tag, string idempotencyKey, CancellationToken cancellationToken)
    {
        return CreateCoreAsync(owner, day, title, tag, idempotencyKey, cancellationToken);
    }

    public Task<RenameOutcome> RenameAsync(string owner, int id, string title, CancellationToken cancellationToken)
    {
        return RenameCoreAsync(owner, id, title, cancellationToken);
    }

    public Task<IReadOnlyList<string>> ReportTitlesAsync(string owner, string day, CancellationToken cancellationToken)
    {
        return ReportTitlesCoreAsync(owner, day, cancellationToken);
    }

    private async Task<ForgeEntry?> FindCoreAsync(int id, CancellationToken cancellationToken)
    {
        await using ForgeContext db = Open();
        return await db.Entries.FindAsync([id], cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<ForgeEntry>> ListByTagCoreAsync(string owner, string tag, CancellationToken cancellationToken)
    {
        await using ForgeContext db = Open();
        return await db.Entries
            .Where(row => row.Owner == owner && row.Tag == tag)
            .OrderBy(row => row.Id)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task<CreateOutcome> CreateCoreAsync(string owner, string day, string title, string tag, string idempotencyKey, CancellationToken cancellationToken)
    {
        string? invalid = TitleRules.Validate(title);
        if (invalid is not null)
        {
            return CreateOutcome.Fail(invalid);
        }

        if (string.IsNullOrWhiteSpace(tag) || string.IsNullOrWhiteSpace(day) || string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return CreateOutcome.Fail("Day, tag, and Idempotency-Key are required.");
        }

        string normalized = TitleRules.Normalize(title);
        await using ForgeContext db = Open();
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        IdempotencyRow? seen = await db.Idempotency.FindAsync([idempotencyKey], cancellationToken).ConfigureAwait(false);
        if (seen is not null)
        {
            ForgeEntry? existing = await db.Entries.FindAsync([seen.EntryId], cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return existing is null ? CreateOutcome.Fail("Idempotency record is incomplete.") : CreateOutcome.Ok(existing, replay: true);
        }

        bool duplicate = await db.Entries.AnyAsync(row => row.Owner == owner && row.Title == normalized, cancellationToken).ConfigureAwait(false);
        if (duplicate)
        {
            return CreateOutcome.Fail("Title already exists.");
        }

        var entry = new ForgeEntry
        {
            Owner = owner,
            Day = day,
            Title = normalized,
            Tag = tag.Trim(),
            Version = 1,
        };
        db.Entries.Add(entry);
        try
        {
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (DbUpdateException)
        {
            return CreateOutcome.Fail("Title already exists.");
        }

        db.Outbox.Add(new OutboxRow { Kind = "entry.added", Payload = normalized, IdempotencyKey = idempotencyKey });
        db.Idempotency.Add(new IdempotencyRow { Key = idempotencyKey, Owner = owner, EntryId = entry.Id });
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        return CreateOutcome.Ok(entry, replay: false);
    }

    private async Task<RenameOutcome> RenameCoreAsync(string owner, int id, string title, CancellationToken cancellationToken)
    {
        string? invalid = TitleRules.Validate(title);
        if (invalid is not null)
        {
            return RenameOutcome.Fail(invalid, forbidden: false);
        }

        string normalized = TitleRules.Normalize(title);
        await using ForgeContext db = Open();
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        ForgeEntry? entry = await db.Entries.FindAsync([id], cancellationToken).ConfigureAwait(false);
        if (entry is null)
        {
            return RenameOutcome.Fail("Entry was not found.", forbidden: false);
        }

        if (!string.Equals(entry.Owner, owner, StringComparison.Ordinal))
        {
            return RenameOutcome.Fail("Only the owner can rename this entry.", forbidden: true);
        }

        bool duplicate = await db.Entries.AnyAsync(row => row.Owner == owner && row.Title == normalized && row.Id != id, cancellationToken).ConfigureAwait(false);
        if (duplicate)
        {
            return RenameOutcome.Fail("Title already exists.", forbidden: false);
        }

        entry.Title = normalized;
        entry.Version++;
        db.Outbox.Add(new OutboxRow { Kind = "entry.renamed", Payload = normalized, IdempotencyKey = "rename-" + id + "-" + entry.Version });
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        return RenameOutcome.Ok(entry);
    }

    private async Task<IReadOnlyList<string>> ReportTitlesCoreAsync(string owner, string day, CancellationToken cancellationToken)
    {
        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        IEnumerable<string> titles = await connection.QueryAsync<string>(
            new CommandDefinition(
                "SELECT Title FROM Entries WHERE Owner = @owner AND Day = @day ORDER BY Title",
                new { owner, day },
                cancellationToken: cancellationToken)).ConfigureAwait(false);
        return titles.ToList();
    }
}

public sealed class CreateOutcome
{
    public bool Success { get; init; }

    public bool Replay { get; init; }

    public string? Error { get; init; }

    public ForgeEntry? Entry { get; init; }

    public static CreateOutcome Ok(ForgeEntry entry, bool replay)
    {
        return new CreateOutcome { Success = true, Entry = entry, Replay = replay };
    }

    public static CreateOutcome Fail(string error)
    {
        return new CreateOutcome { Success = false, Error = error };
    }
}

public sealed class RenameOutcome
{
    public bool Success { get; init; }

    public bool Forbidden { get; init; }

    public string? Error { get; init; }

    public ForgeEntry? Entry { get; init; }

    public static RenameOutcome Ok(ForgeEntry entry)
    {
        return new RenameOutcome { Success = true, Entry = entry };
    }

    public static RenameOutcome Fail(string error, bool forbidden)
    {
        return new RenameOutcome { Success = false, Error = error, Forbidden = forbidden };
    }
}
