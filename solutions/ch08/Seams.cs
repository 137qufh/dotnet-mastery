namespace DotNetMastery.Chapter08;

public interface INotifier
{
    void Notify(string message);
}

public static class Publisher
{
    public static int Publish(INotifier notifier, string message)
    {
        ArgumentNullException.ThrowIfNull(notifier);
        ArgumentNullException.ThrowIfNull(message);
        string trimmed = message.Trim();
        if (trimmed.Length == 0)
        {
            return 0;
        }

        notifier.Notify(trimmed);
        return 1;
    }
}

public interface ITextStore
{
    string? Read(string name);

    void Write(string name, string text);
}

public sealed class MemoryTextStore : ITextStore
{
    private readonly Dictionary<string, string> _files = new(StringComparer.Ordinal);

    public string? Read(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return _files.TryGetValue(name, out string? text) ? text : null;
    }

    public void Write(string name, string text)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(text);
        _files[name] = text;
    }
}

public static class NoteFile
{
    public static string Save(ITextStore store, string name, string text)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(text);
        string stored = text.Trim();
        store.Write(name, stored);
        return stored;
    }
}

public static class Dice
{
    public static int Roll(Random random, int sides)
    {
        ArgumentNullException.ThrowIfNull(random);
        ArgumentOutOfRangeException.ThrowIfLessThan(sides, 1);

        return random.Next(1, sides + 1);
    }
}

public sealed class DueGate
{
    private readonly TimeProvider _time;

    public DueGate(TimeProvider time)
    {
        ArgumentNullException.ThrowIfNull(time);
        _time = time;
    }

    public bool IsDue(DateTimeOffset due) => _time.GetUtcNow() >= due;
}

