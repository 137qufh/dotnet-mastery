using System.Globalization;

namespace DotNetMastery.Chapter01;

public static class LineParser
{
    public static JournalEntry Parse(string line)
    {
        if (line is null)
        {
            throw new ArgumentNullException(nameof(line));
        }

        string[] fields = line.Split('|');
        if (fields.Length != 3)
        {
            throw new FormatException("A journal line must have exactly three '|' fields.");
        }

        string dateText = fields[0].Trim();
        string title = fields[1].Trim();
        DateOnly day = DateOnly.ParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        return new JournalEntry(day, title, SplitTags(fields[2]));
    }

    private static string[] SplitTags(string field)
    {
        string trimmed = field.Trim();
        if (trimmed.Length == 0)
        {
            // "|" and "|   " both mean no tags. A comma makes an empty piece, which the entry rejects.
            return Array.Empty<string>();
        }

        return trimmed.Split(',');
    }
}
