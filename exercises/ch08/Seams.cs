namespace DotNetMastery.Chapter08;

public interface INotifier
{
    void Notify(string message);
}

public static class Publisher
{
    public static int Publish(INotifier notifier, string message)
    {
        throw new NotImplementedException();
    }
}

public interface ITextStore
{
    string? Read(string name);

    void Write(string name, string text);
}

public sealed class MemoryTextStore : ITextStore
{
    public string? Read(string name)
    {
        throw new NotImplementedException();
    }

    public void Write(string name, string text)
    {
        throw new NotImplementedException();
    }
}

public static class NoteFile
{
    public static string Save(ITextStore store, string name, string text)
    {
        throw new NotImplementedException();
    }
}

public static class Dice
{
    public static int Roll(Random random, int sides)
    {
        throw new NotImplementedException();
    }
}

public sealed class DueGate
{
    public DueGate(TimeProvider time)
    {
        throw new NotImplementedException();
    }

    public bool IsDue(DateTimeOffset due)
    {
        throw new NotImplementedException();
    }
}

