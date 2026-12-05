namespace DotNetMastery.Chapter04;

public static class TextFormat
{
    public static string Pair(int left, int right)
    {
        return string.Create(
            System.Globalization.CultureInfo.InvariantCulture,
            $"{left}:{right}");
    }

    public static bool TryWritePair(Span<char> destination, int left, int right, out int written)
    {
        written = 0;
        if (!left.TryFormat(destination, out int leftWritten, provider: System.Globalization.CultureInfo.InvariantCulture))
        {
            return false;
        }

        if (leftWritten >= destination.Length)
        {
            return false;
        }

        destination[leftWritten] = ':';
        if (!right.TryFormat(destination[(leftWritten + 1)..], out int rightWritten, provider: System.Globalization.CultureInfo.InvariantCulture))
        {
            return false;
        }

        written = leftWritten + 1 + rightWritten;
        return true;
    }
}
