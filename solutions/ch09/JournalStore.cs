namespace DotNetMastery.Chapter09;

public sealed class IdSource
{
    private int _next;

    public string Next()
    {
        int value = Interlocked.Increment(ref _next);
        return value.ToString(CultureInfo.InvariantCulture);
    }
}

public sealed class JournalStore
{
    private readonly object _gate = new();
    private readonly Dictionary<string, StoredEntry> _entries = new(StringComparer.Ordinal);
    private readonly IOptionsMonitor<JournalLimits> _limits;
    private readonly IdSource _ids;

    public JournalStore(IOptionsMonitor<JournalLimits> limits, IdSource ids)
    {
        _limits = limits;
        _ids = ids;
    }

    public StoredEntry Add(string owner, DateOnly day, string title, string tag)
    {
        TitleCheck check = TitleRules.Check(title, _limits.CurrentValue.MaxTitleLength);
        if (!check.Ok)
        {
            throw new ArgumentException(check.Error, nameof(title));
        }

        string cleanTag = CleanTag(tag);
        var entry = new StoredEntry(_ids.Next(), owner, day, check.Title, cleanTag);
        lock (_gate)
        {
            _entries.Add(entry.Id, entry);
        }

        return entry;
    }

    public StoredEntry? Find(string id)
    {
        lock (_gate)
        {
            return _entries.TryGetValue(id, out StoredEntry? entry) ? entry : null;
        }
    }

    public bool TryRetitle(string id, string title, out StoredEntry updated)
    {
        TitleCheck check = TitleRules.Check(title, _limits.CurrentValue.MaxTitleLength);
        if (!check.Ok)
        {
            throw new ArgumentException(check.Error, nameof(title));
        }

        lock (_gate)
        {
            if (!_entries.TryGetValue(id, out StoredEntry? existing))
            {
                updated = null!;
                return false;
            }

            updated = existing with { Title = check.Title };
            _entries[id] = updated;
            return true;
        }
    }

    public IReadOnlyList<StoredEntry> List(string? tag)
    {
        lock (_gate)
        {
            var found = new List<StoredEntry>();
            foreach (StoredEntry entry in _entries.Values)
            {
                if (tag is null || tag.Length == 0 || string.Equals(entry.Tag, tag, StringComparison.Ordinal))
                {
                    found.Add(entry);
                }
            }

            found.Sort(static (left, right) => string.CompareOrdinal(left.Id, right.Id));
            return found;
        }
    }

    private static string CleanTag(string? tag)
    {
        if (string.IsNullOrWhiteSpace(tag))
        {
            return string.Empty;
        }

        string trimmed = tag.Trim();
        if (trimmed.Contains('\n') || trimmed.Contains('\r'))
        {
            throw new ArgumentException("Tag must not contain a newline.", nameof(tag));
        }

        return trimmed;
    }
}
