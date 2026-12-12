namespace DotNetMastery.Chapter09;

public enum EntryDecision
{
    Anonymous,
    Missing,
    Hidden,
    Allowed,
}

public sealed record StoredEntry(string Id, string Owner, DateOnly Day, string Title, string Tag);

public readonly record struct TitleCheck(bool Ok, string Title, string Error);

public static class TitleRules
{
    public static TitleCheck Check(string? title, int maxLength)
    {
        throw new NotImplementedException();
    }
}

public static class EntryGate
{
    public static EntryDecision Decide(string? subject, StoredEntry? entry)
    {
        throw new NotImplementedException();
    }

    public static int StatusCode(EntryDecision decision)
    {
        throw new NotImplementedException();
    }
}

public static class Subjects
{
    public static string? Current(ClaimsPrincipal user)
    {
        throw new NotImplementedException();
    }
}
