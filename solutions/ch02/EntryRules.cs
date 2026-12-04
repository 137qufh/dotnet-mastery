namespace DotNetMastery.Chapter02;

public readonly record struct AcceptedEntry(string Title, int TagCount);

public readonly record struct RejectedEntry(string Code);

public union EntryDecision(AcceptedEntry, RejectedEntry);

public static class EntryRules
{
    public static EntryDecision Decide(string? title, string?[]? tags)
    {
        if (title is null)
        {
            throw new ArgumentNullException(nameof(title));
        }

        if (tags is null)
        {
            throw new ArgumentNullException(nameof(tags));
        }

        string trimmed = title.Trim();
        if (trimmed.Length == 0)
        {
            return new RejectedEntry("blank-title");
        }

        if (trimmed.Length > 80)
        {
            return new RejectedEntry("title-length");
        }

        if (ContainsNewline(trimmed))
        {
            return new RejectedEntry("title-newline");
        }

        if (tags.Length == 0)
        {
            return new RejectedEntry("missing-tag");
        }

        var seen = new string[tags.Length];
        for (int i = 0; i < tags.Length; i++)
        {
            if (tags[i] is null)
            {
                return new RejectedEntry("bad-tag");
            }

            string tag = tags[i]!.Trim();
            if (tag.Length == 0 || tag.Length > 20 || !IsTag(tag))
            {
                return new RejectedEntry("bad-tag");
            }

            for (int earlier = 0; earlier < i; earlier++)
            {
                if (string.Equals(seen[earlier], tag, StringComparison.Ordinal))
                {
                    return new RejectedEntry("duplicate-tag");
                }
            }

            seen[i] = tag;
        }

        return new AcceptedEntry(trimmed, tags.Length);
    }

    public static string Describe(EntryDecision decision)
    {
        return decision switch
        {
            AcceptedEntry accepted => "accepted:" + accepted.Title + ":" + accepted.TagCount.ToString(System.Globalization.CultureInfo.InvariantCulture),
            RejectedEntry rejected => "rejected:" + rejected.Code,
        };
    }

    private static bool ContainsNewline(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == '\n' || text[i] == '\r')
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsTag(string tag)
    {
        for (int i = 0; i < tag.Length; i++)
        {
            char c = tag[i];
            if (char.IsLetter(c) || char.IsDigit(c) || c == '_' || c == '-')
            {
                continue;
            }

            return false;
        }

        return true;
    }
}
