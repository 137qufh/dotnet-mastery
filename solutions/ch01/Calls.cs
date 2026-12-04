using System.Globalization;
using System.Text;

namespace DotNetMastery.Chapter01;

public static class Calls
{
    public static int Sum(params int[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        int sum = 0;
        for (int i = 0; i < values.Length; i++)
        {
            sum += values[i];
        }

        return sum;
    }

    public static string Repeat(char symbol, int count)
    {
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        var builder = new StringBuilder(count);
        for (int i = 0; i < count; i++)
        {
            builder.Append(symbol);
        }

        return builder.ToString();
    }

    public static void Swap(ref int left, ref int right)
    {
        int held = left;
        left = right;
        right = held;
    }

    public static bool TryParsePositive(string text, out int value)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        // NumberStyles.None rejects signs and whitespace, so "+1" and " 1" fail closed.
        if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value) || value <= 0)
        {
            value = 0;
            return false;
        }

        return true;
    }
}
