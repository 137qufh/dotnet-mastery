namespace DotNetMastery.Capstone;

public sealed class ForgeStore
{
    public ForgeStore(string connectionString)
    {
        throw new NotImplementedException();
    }

    public string ConnectionString { get; } = "";

    public ForgeContext Open()
    {
        throw new NotImplementedException();
    }

    public void Migrate()
    {
        throw new NotImplementedException();
    }

    public Task<ForgeEntry?> FindAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<ForgeEntry>> ListByTagAsync(string owner, string tag, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<CreateOutcome> CreateAsync(string owner, string day, string title, string tag, string idempotencyKey, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<RenameOutcome> RenameAsync(string owner, int id, string title, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<string>> ReportTitlesAsync(string owner, string day, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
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
        throw new NotImplementedException();
    }

    public static CreateOutcome Fail(string error)
    {
        throw new NotImplementedException();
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
        throw new NotImplementedException();
    }

    public static RenameOutcome Fail(string error, bool forbidden)
    {
        throw new NotImplementedException();
    }
}
