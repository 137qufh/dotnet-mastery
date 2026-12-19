namespace DotNetMastery.Chapter11.Domain;

public readonly record struct Result<T>
{
    public bool IsSuccess { get; init; }

    public T? Value { get; init; }

    public string? Error { get; init; }

}

public static class Results
{
    public static Result<T> Success<T>(T value)
    {
        return new Result<T> { IsSuccess = true, Value = value };
    }

    public static Result<T> Failure<T>(string error)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(error);
        return new Result<T> { IsSuccess = false, Error = error };
    }
}

public readonly record struct EntryTitle
{
    public string Text { get; init; }

    public static Result<EntryTitle> Parse(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Results.Failure<EntryTitle>("Title is required.");
        }

        string trimmed = text.Trim();
        if (trimmed.Length > 80)
        {
            return Results.Failure<EntryTitle>("Title must be 1..80 characters.");
        }

        if (trimmed.Contains('\n') || trimmed.Contains('\r'))
        {
            return Results.Failure<EntryTitle>("Title must not contain a newline.");
        }

        return Results.Success(new EntryTitle { Text = trimmed });
    }
}

public readonly record struct EntryAdded(int Id, string Owner, string Title);

public sealed class JournalEntry
{
    private JournalEntry(int id, string owner, string title)
    {
        Id = id;
        Owner = owner;
        Title = title;
    }

    public int Id { get; }

    public string Owner { get; }

    public string Title { get; private set; }

    public List<EntryAdded> DomainEvents { get; } = [];

    public static Result<JournalEntry> Create(int id, string owner, string title)
    {
        if (id <= 0)
        {
            return Results.Failure<JournalEntry>("Id must be positive.");
        }

        if (string.IsNullOrWhiteSpace(owner))
        {
            return Results.Failure<JournalEntry>("Owner is required.");
        }

        Result<EntryTitle> parsed = EntryTitle.Parse(title);
        if (!parsed.IsSuccess)
        {
            return Results.Failure<JournalEntry>(parsed.Error ?? "Title is required.");
        }

        var entry = new JournalEntry(id, owner.Trim(), parsed.Value.Text);
        entry.DomainEvents.Add(new EntryAdded(entry.Id, entry.Owner, entry.Title));
        return Results.Success(entry);
    }

    public Result<string> Rename(string title)
    {
        Result<EntryTitle> parsed = EntryTitle.Parse(title);
        if (!parsed.IsSuccess)
        {
            return Results.Failure<string>(parsed.Error ?? "Title is required.");
        }

        Title = parsed.Value.Text;
        DomainEvents.Add(new EntryAdded(Id, Owner, Title));
        return Results.Success(Title);
    }
}
