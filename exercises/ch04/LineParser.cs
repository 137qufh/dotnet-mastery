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
        throw new NotImplementedException();
    }

    private static bool ConsumeComma(ReadOnlySpan<char> text, ref int index)
    {
        throw new NotImplementedException();
    }

    private static bool TryReadField(
        ReadOnlySpan<char> text,
        ref int index,
        Span<char> destination,
        out int written,
        bool quotedAllowed)
    {
        throw new NotImplementedException();
    }

    private static bool TryReadMinutes(ReadOnlySpan<char> text, ref int index, out int minutes)
    {
        throw new NotImplementedException();
    }

    private static void SkipSpaces(ReadOnlySpan<char> text, ref int index)
    {
        throw new NotImplementedException();
    }
}
