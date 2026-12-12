namespace DotNetMastery.Chapter08;

public static class BusyDay
{
    public static DateOnly? Earliest(IReadOnlyList<DateOnly> days)
    {
        ArgumentNullException.ThrowIfNull(days);
        if (days.Count == 0)
        {
            return null;
        }

        DateOnly best = days[0];
        int bestCount = Count(days, best);
        for (int i = 1; i < days.Count; i++)
        {
            DateOnly day = days[i];
            if (day == best || Seen(days, day, i))
            {
                continue;
            }

            int count = Count(days, day);
            if (count > bestCount || (count == bestCount && day < best))
            {
                best = day;
                bestCount = count;
            }
        }

        return best;
    }

    private static bool Seen(IReadOnlyList<DateOnly> days, DateOnly day, int before)
    {
        for (int i = 0; i < before; i++)
        {
            if (days[i] == day)
            {
                return true;
            }
        }

        return false;
    }

    private static int Count(IReadOnlyList<DateOnly> days, DateOnly day)
    {
        int count = 0;
        for (int i = 0; i < days.Count; i++)
        {
            if (days[i] == day)
            {
                count++;
            }
        }

        return count;
    }
}

public static class JournalText
{
    public static string Render(DateOnly day, IReadOnlyList<string> titles)
    {
        ArgumentNullException.ThrowIfNull(titles);
        var builder = new System.Text.StringBuilder();
        builder.Append("day=");
        builder.Append(day.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
        for (int i = 0; i < titles.Count; i++)
        {
            builder.Append('\n');
            builder.Append("- ");
            builder.Append(titles[i]);
        }

        return builder.ToString();
    }

    public static string RenderStamp(TimeProvider time, DateOnly day, IReadOnlyList<string> titles)
    {
        ArgumentNullException.ThrowIfNull(time);
        string body = Render(day, titles);
        string stamp = time.GetUtcNow().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", System.Globalization.CultureInfo.InvariantCulture);
        return body + "\ngenerated=" + stamp;
    }
}
