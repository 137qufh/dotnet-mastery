namespace DotNetMastery.Chapter02;

public readonly record struct AcceptedEntry(string Title, int TagCount);

public readonly record struct RejectedEntry(string Code);

public union EntryDecision(AcceptedEntry, RejectedEntry);

public static class EntryRules
{
    public static EntryDecision Decide(string? title, string?[]? tags)
    {
        throw new NotImplementedException();
    }

    public static string Describe(EntryDecision decision)
    {
        throw new NotImplementedException();
    }
}
