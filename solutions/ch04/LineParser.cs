namespace DotNetMastery.Chapter04;

public static class LineParser
{
    public static bool TryParse(
        ReadOnlySpan<char> text,
        Span<char> titleDestination,
        Span<char> tagDestination,
        out int titleWritten,
        out int tagWritten,
        out int minutes)
    {
        titleWritten = 0;
        tagWritten = 0;
        minutes = 0;
        int index = 0;
        if (!TryReadField(text, ref index, titleDestination, out titleWritten, quotedAllowed: true))
        {
            return false;
        }

        if (!ConsumeComma(text, ref index))
        {
            return false;
        }

        if (!TryReadField(text, ref index, tagDestination, out tagWritten, quotedAllowed: true))
        {
            return false;
        }

        if (!ConsumeComma(text, ref index))
        {
            return false;
        }

        if (!TryReadMinutes(text, ref index, out minutes) || index != text.Length)
        {
            titleWritten = 0;
            tagWritten = 0;
            minutes = 0;
            return false;
        }

        return true;
    }

    private static bool ConsumeComma(ReadOnlySpan<char> text, ref int index)
    {
        SkipSpaces(text, ref index);
        if (index >= text.Length || text[index] != ',')
        {
            return false;
        }

        index++;
        return true;
    }

    private static bool TryReadField(
        ReadOnlySpan<char> text,
        ref int index,
        Span<char> destination,
        out int written,
        bool quotedAllowed)
    {
        written = 0;
        SkipSpaces(text, ref index);
        if (index >= text.Length)
        {
            return false;
        }

        if (quotedAllowed && text[index] == '"')
        {
            index++;
            while (index < text.Length)
            {
                char current = text[index++];
                if (current == '"')
                {
                    if (index < text.Length && text[index] == '"')
                    {
                        if (written >= destination.Length)
                        {
                            return false;
                        }

                        destination[written++] = '"';
                        index++;
                        continue;
                    }

                    SkipSpaces(text, ref index);
                    return written > 0;
                }

                if (written >= destination.Length)
                {
                    return false;
                }

                destination[written++] = current;
            }

            return false;
        }

        int start = index;
        while (index < text.Length && text[index] != ',')
        {
            index++;
        }

        int end = index;
        while (end > start && text[end - 1] is ' ' or '\t')
        {
            end--;
        }

        int length = end - start;
        if (length == 0 || length > destination.Length)
        {
            return false;
        }

        text.Slice(start, length).CopyTo(destination);
        written = length;
        return true;
    }

    private static bool TryReadMinutes(ReadOnlySpan<char> text, ref int index, out int minutes)
    {
        minutes = 0;
        SkipSpaces(text, ref index);
        if (index >= text.Length || text[index] == ',')
        {
            return false;
        }

        int value = 0;
        int digits = 0;
        while (index < text.Length && text[index] != ' ' && text[index] != '\t')
        {
            char current = text[index];
            if (current is < '0' or > '9')
            {
                return false;
            }

            int digit = current - '0';
            if (value > (int.MaxValue - digit) / 10)
            {
                return false;
            }

            value = value * 10 + digit;
            digits++;
            index++;
        }

        SkipSpaces(text, ref index);
        if (digits == 0)
        {
            return false;
        }

        minutes = value;
        return true;
    }

    private static void SkipSpaces(ReadOnlySpan<char> text, ref int index)
    {
        while (index < text.Length && text[index] is ' ' or '\t')
        {
            index++;
        }
    }
}
