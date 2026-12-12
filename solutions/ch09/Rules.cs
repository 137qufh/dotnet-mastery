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
        if (title is null)
        {
            return new TitleCheck(false, string.Empty, "Title is required.");
        }

        string trimmed = title.Trim();
        if (trimmed.Length == 0)
        {
            return new TitleCheck(false, string.Empty, "Title is required.");
        }

        if (trimmed.Length > maxLength)
        {
            return new TitleCheck(false, trimmed, "Title must be 1.." + maxLength.ToString(System.Globalization.CultureInfo.InvariantCulture) + " characters.");
        }

        if (trimmed.Contains('\n') || trimmed.Contains('\r'))
        {
            return new TitleCheck(false, trimmed, "Title must not contain a newline.");
        }

        return new TitleCheck(true, trimmed, string.Empty);
    }
}

public static class EntryGate
{
    public static EntryDecision Decide(string? subject, StoredEntry? entry)
    {
        if (string.IsNullOrEmpty(subject))
        {
            return EntryDecision.Anonymous;
        }

        if (entry is null)
        {
            return EntryDecision.Missing;
        }

        if (!string.Equals(entry.Owner, subject, StringComparison.Ordinal))
        {
            return EntryDecision.Hidden;
        }

        return EntryDecision.Allowed;
    }

    // Hidden and Missing share 404. A 403 would tell a stranger the id exists.
    public static int StatusCode(EntryDecision decision) => decision switch
    {
        EntryDecision.Anonymous => StatusCodes.Status401Unauthorized,
        EntryDecision.Allowed => StatusCodes.Status200OK,
        EntryDecision.Missing => StatusCodes.Status404NotFound,
        EntryDecision.Hidden => StatusCodes.Status404NotFound,
        _ => throw new ArgumentOutOfRangeException(nameof(decision)),
    };
}

public static class Subjects
{
    public static string? Current(ClaimsPrincipal user)
    {
        if (user.Identity is not { IsAuthenticated: true })
        {
            return null;
        }

        return user.FindFirst("sub")?.Value;
    }
}
