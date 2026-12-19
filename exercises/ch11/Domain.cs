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
        throw new NotImplementedException();
    }

    public static Result<T> Failure<T>(string error)
    {
        throw new NotImplementedException();
    }
}

public readonly record struct EntryTitle
{
    public string Text { get; init; }

    public static Result<EntryTitle> Parse(string text)
    {
        throw new NotImplementedException();
    }
}

public readonly record struct EntryAdded(int Id, string Owner, string Title);

public sealed class JournalEntry
{
    private JournalEntry(int id, string owner, string title)
    {
        throw new NotImplementedException();
    }

    public int Id { get; }

    public string Owner { get; }

    public string Title { get; private set; }

    public List<EntryAdded> DomainEvents { get; } = [];

    public static Result<JournalEntry> Create(int id, string owner, string title)
    {
        throw new NotImplementedException();
    }

    public Result<string> Rename(string title)
    {
        throw new NotImplementedException();
    }
}
