using System.Text;

namespace DotNetMastery.Chapter01;

public static class TextMore
{
    public static int CountOrdinal(string text, string needle)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        if (needle is null)
        {
            throw new ArgumentNullException(nameof(needle));
        }

        if (needle.Length == 0)
        {
            throw new ArgumentException("Needle must not be empty.", nameof(needle));
        }

        int count = 0;
        int index = 0;
        while (index <= text.Length - needle.Length)
        {
            if (text.IndexOf(needle, index, StringComparison.Ordinal) == index)
            {
                count++;
                index += needle.Length;
                continue;
            }

            index++;
        }

        return count;
    }

    public static string JoinNonEmpty(string separator, string?[] parts)
    {
        if (separator is null)
        {
            throw new ArgumentNullException(nameof(separator));
        }

        if (parts is null)
        {
            throw new ArgumentNullException(nameof(parts));
        }

        var builder = new StringBuilder();
        bool any = false;
        for (int i = 0; i < parts.Length; i++)
        {
            string? part = parts[i];
            if (part is null || part.Trim().Length == 0)
            {
                continue;
            }

            if (any)
            {
                builder.Append(separator);
            }

            builder.Append(part.Trim());
            any = true;
        }

        return builder.ToString();
    }
}
