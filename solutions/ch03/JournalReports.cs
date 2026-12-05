namespace DotNetMastery.Chapter03;

public readonly record struct LogLine(string Title, string Tag, int Minutes);

public static class JournalReports
{
    public static IEnumerable<LogLine> WithTag(IEnumerable<LogLine> lines, string tag)
    {
        if (lines is null)
        {
            throw new ArgumentNullException(nameof(lines));
        }

        if (tag is null)
        {
            throw new ArgumentNullException(nameof(tag));
        }

        // Where does not walk lines until the caller enumerates.
        return lines.Where(line => string.Equals(line.Tag, tag, StringComparison.Ordinal));
    }

    public static long TotalMinutes(IEnumerable<LogLine> lines)
    {
        if (lines is null)
        {
            throw new ArgumentNullException(nameof(lines));
        }

        long total = 0;
        foreach (LogLine line in lines)
        {
            if (line.Minutes < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(lines));
            }

            total = checked(total + line.Minutes);
        }

        return total;
    }

    public static LogLine[] Page(IEnumerable<LogLine> lines, int page, int size)
    {
        if (lines is null)
        {
            throw new ArgumentNullException(nameof(lines));
        }

        if (page < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(page));
        }

        if (size < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(size));
        }

        long skip = (long)page * size;
        if (skip > int.MaxValue)
        {
            throw new OverflowException();
        }

        return lines.Skip((int)skip).Take(size).ToArray();
    }

    public static (string Tag, long Minutes)[] MinutesByTag(IEnumerable<LogLine> lines)
    {
        if (lines is null)
        {
            throw new ArgumentNullException(nameof(lines));
        }

        return lines
            .GroupBy(line => line.Tag, StringComparer.Ordinal)
            .Select(group =>
            {
                long minutes = 0;
                foreach (LogLine line in group)
                {
                    if (line.Minutes < 0)
                    {
                        throw new ArgumentOutOfRangeException(nameof(lines));
                    }

                    minutes = checked(minutes + line.Minutes);
                }

                return (group.Key, minutes);
            })
            .ToArray();
    }
}
