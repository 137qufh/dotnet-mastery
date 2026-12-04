namespace DotNetMastery.Chapter01;

public sealed class WorkJournal
{
    private JournalEntry[] _entries;

    public WorkJournal()
    {
        _entries = Array.Empty<JournalEntry>();
    }

    public void Add(DateOnly day, string title, string[] tags)
    {
        JournalEntry entry = new(day, title, tags);
        EnsureUnique(entry.Day, entry.Title, exceptIndex: -1);
        var grown = new JournalEntry[_entries.Length + 1];
        for (int i = 0; i < _entries.Length; i++)
        {
            grown[i] = _entries[i];
        }

        // Copy on every add. List<T> hides this; chapter 3 opens it up.
        grown[_entries.Length] = entry;
        _entries = grown;
    }

    public void Rename(DateOnly day, string currentTitle, string newTitle)
    {
        if (currentTitle is null)
        {
            throw new ArgumentNullException(nameof(currentTitle));
        }

        int index = Find(day, currentTitle.Trim());
        if (index < 0)
        {
            throw new ArgumentException("Entry was not found.", nameof(currentTitle));
        }

        JournalEntry updated = new(day, newTitle, CopyTags(_entries[index]));
        if (!string.Equals(updated.Title, _entries[index].Title, StringComparison.Ordinal))
        {
            EnsureUnique(day, updated.Title, index);
        }

        _entries[index] = updated;
    }

    public IReadOnlyList<JournalEntry> Entries
    {
        get
        {
            var copy = new JournalEntry[_entries.Length];
            for (int i = 0; i < _entries.Length; i++)
            {
                copy[i] = _entries[i];
            }

            return copy;
        }
    }

    public IReadOnlyList<JournalEntry> FindByTag(string tag)
    {
        if (tag is null)
        {
            throw new ArgumentNullException(nameof(tag));
        }

        if (tag.Trim().Length == 0)
        {
            throw new ArgumentException("Tag must not be blank.", nameof(tag));
        }

        // The query is not trimmed: " a " does not match a stored tag "a".
        int count = 0;
        for (int i = 0; i < _entries.Length; i++)
        {
            if (HasTag(_entries[i], tag))
            {
                count++;
            }
        }

        var found = new JournalEntry[count];
        int written = 0;
        for (int i = 0; i < _entries.Length; i++)
        {
            if (HasTag(_entries[i], tag))
            {
                found[written] = _entries[i];
                written++;
            }
        }

        return found;
    }

    public JournalSummary Summarize()
    {
        if (_entries.Length == 0)
        {
            return new JournalSummary(0, null, 0);
        }

        DateOnly bestDay = _entries[0].Day;
        int bestCount = CountOn(bestDay);
        for (int i = 1; i < _entries.Length; i++)
        {
            DateOnly day = _entries[i].Day;
            if (SeenEarlier(day, i))
            {
                continue;
            }

            int count = CountOn(day);
            if (count > bestCount || (count == bestCount && day < bestDay))
            {
                bestDay = day;
                bestCount = count;
            }
        }

        return new JournalSummary(_entries.Length, bestDay, CountDistinctTags());
    }

    private void EnsureUnique(DateOnly day, string title, int exceptIndex)
    {
        for (int i = 0; i < _entries.Length; i++)
        {
            if (i == exceptIndex)
            {
                continue;
            }

            if (_entries[i].Day == day && string.Equals(_entries[i].Title, title, StringComparison.Ordinal))
            {
                throw new ArgumentException("An entry with this title already exists on that day.", nameof(title));
            }
        }
    }

    private int Find(DateOnly day, string title)
    {
        for (int i = 0; i < _entries.Length; i++)
        {
            if (_entries[i].Day == day && string.Equals(_entries[i].Title, title, StringComparison.Ordinal))
            {
                return i;
            }
        }

        return -1;
    }

    private int CountOn(DateOnly day)
    {
        int count = 0;
        for (int i = 0; i < _entries.Length; i++)
        {
            if (_entries[i].Day == day)
            {
                count++;
            }
        }

        return count;
    }

    private bool SeenEarlier(DateOnly day, int index)
    {
        for (int i = 0; i < index; i++)
        {
            if (_entries[i].Day == day)
            {
                return true;
            }
        }

        return false;
    }

    private int CountDistinctTags()
    {
        string[] seen = Array.Empty<string>();
        for (int i = 0; i < _entries.Length; i++)
        {
            IReadOnlyList<string> tags = _entries[i].Tags;
            for (int t = 0; t < tags.Count; t++)
            {
                if (!ContainsOrdinal(seen, tags[t]))
                {
                    seen = Append(seen, tags[t]);
                }
            }
        }

        return seen.Length;
    }

    private static bool HasTag(JournalEntry entry, string tag)
    {
        IReadOnlyList<string> tags = entry.Tags;
        for (int i = 0; i < tags.Count; i++)
        {
            if (string.Equals(tags[i], tag, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static string[] CopyTags(JournalEntry entry)
    {
        IReadOnlyList<string> tags = entry.Tags;
        var copy = new string[tags.Count];
        for (int i = 0; i < tags.Count; i++)
        {
            copy[i] = tags[i];
        }

        return copy;
    }

    private static bool ContainsOrdinal(string[] values, string candidate)
    {
        for (int i = 0; i < values.Length; i++)
        {
            if (string.Equals(values[i], candidate, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static string[] Append(string[] values, string value)
    {
        var grown = new string[values.Length + 1];
        for (int i = 0; i < values.Length; i++)
        {
            grown[i] = values[i];
        }

        grown[values.Length] = value;
        return grown;
    }
}
