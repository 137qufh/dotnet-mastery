namespace DotNetMastery.Chapter04;

public static class Spans
{
    public static int Sum(ReadOnlySpan<int> values)
    {
        int sum = 0;
        for (int i = 0; i < values.Length; i++)
        {
            sum = checked(sum + values[i]);
        }

        return sum;
    }

    public static ReadOnlySpan<char> TrimAscii(ReadOnlySpan<char> text)
    {
        int start = 0;
        int end = text.Length;
        while (start < end && text[start] is ' ' or '\t')
        {
            start++;
        }

        while (end > start && text[end - 1] is ' ' or '\t')
        {
            end--;
        }

        return text[start..end];
    }

    public static bool EqualsOrdinal(ReadOnlySpan<char> left, ReadOnlySpan<char> right)
    {
        return left.Equals(right, StringComparison.Ordinal);
    }

    public static int IndexOf(ReadOnlySpan<char> text, char value)
    {
        return text.IndexOf(value);
    }
}
