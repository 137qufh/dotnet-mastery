namespace DotNetMastery.Chapter01;

public sealed class JournalEntry
{
    private readonly string[] _tags;

    public JournalEntry(DateOnly day, string title, string[] tags)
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
        if (trimmed.Length == 0 || trimmed.Length > 80 || ContainsNewline(trimmed))
        {
            throw new ArgumentException("Title must be 1..80 characters and must not contain a newline.", nameof(title));
        }

        _tags = NormalizeTags(tags);
        Day = day;
        Title = trimmed;
    }

    public DateOnly Day { get; }

    public string Title { get; }

    public IReadOnlyList<string> Tags
    {
        get
        {
            // A fresh array: the caller can cast and write without editing this entry.
            var copy = new string[_tags.Length];
            for (int i = 0; i < _tags.Length; i++)
            {
                copy[i] = _tags[i];
            }

            return copy;
        }
    }

    private static string[] NormalizeTags(string[] tags)
    {
        var normalized = new string[tags.Length];
        for (int i = 0; i < tags.Length; i++)
        {
            if (tags[i] is null)
            {
                throw new ArgumentException("A tag is null.", nameof(tags));
            }

            string tag = tags[i].Trim();
            if (tag.Length == 0 || tag.Length > 20 || !IsAllowedTag(tag))
            {
                throw new ArgumentException("A tag must be 1..20 letters, digits, '_' or '-'.", nameof(tags));
            }

            for (int earlier = 0; earlier < i; earlier++)
            {
                if (string.Equals(normalized[earlier], tag, StringComparison.Ordinal))
                {
                    throw new ArgumentException("Tags must be unique.", nameof(tags));
                }
            }

            normalized[i] = tag;
        }

        return normalized;
    }

    private static bool IsAllowedTag(string tag)
    {
        for (int i = 0; i < tag.Length; i++)
        {
            char c = tag[i];
            // Unicode categories, not ASCII: '你' is a letter and '５' is a digit.
            if (char.IsLetter(c) || char.IsDigit(c) || c == '_' || c == '-')
            {
                continue;
            }

            return false;
        }

        return true;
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
}
