namespace DotNetMastery.Chapter04;

public static class ReportText
{
    public static long SumForTag(ReadOnlySpan<char> document, ReadOnlySpan<char> tag)
    {
        if (tag.Length == 0)
        {
            throw new ArgumentException("Tag is required.", nameof(tag));
        }

        long total = 0;
        int index = 0;
        Span<char> title = stackalloc char[128];
        Span<char> lineTag = stackalloc char[64];
        while (index < document.Length)
        {
            int end = index;
            while (end < document.Length && document[end] != '\n' && document[end] != '\r')
            {
                end++;
            }

            ReadOnlySpan<char> line = document[index..end];
            if (line.Length != 0)
            {
                if (!LineParser.TryParse(line, title, lineTag, out _, out int tagWritten, out int minutes))
                {
                    throw new FormatException("A report line could not be parsed.");
                }

                if (lineTag[..tagWritten].Equals(tag, StringComparison.Ordinal))
                {
                    total = checked(total + minutes);
                }
            }

            index = end;
            if (index < document.Length && document[index] == '\r')
            {
                index++;
            }

            if (index < document.Length && document[index] == '\n')
            {
                index++;
            }
        }

        return total;
    }
}
