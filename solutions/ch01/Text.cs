using System.Globalization;
using System.Text;

namespace DotNetMastery.Chapter01;

public static class Text
{
    public static string FormatTenths(int tenths)
    {
        if (tenths < -1_000_000 || tenths > 1_000_000)
        {
            throw new ArgumentOutOfRangeException(nameof(tenths));
        }

        // Stay in integers. Formatting a double would pick up CurrentCulture and print "1,5" under tr-TR.
        int whole = tenths / 10;
        int fraction = tenths % 10;
        if (fraction < 0)
        {
            fraction = -fraction;
        }

        string digits = fraction.ToString(CultureInfo.InvariantCulture);
        if (tenths < 0 && whole == 0)
        {
            return "-0." + digits;
        }

        return whole.ToString(CultureInfo.InvariantCulture) + "." + digits;
    }

    public static int CountScalarValues(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        int count = 0;
        for (int i = 0; i < text.Length; i++)
        {
            if (char.IsHighSurrogate(text[i])
                && i + 1 < text.Length
                && char.IsLowSurrogate(text[i + 1]))
            {
                // A surrogate pair is one scalar value and two chars. Length would have counted two.
                i++;
            }

            count++;
        }

        return count;
    }

    public static string NormalizeNewlines(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        var builder = new StringBuilder(text.Length);
        for (int i = 0; i < text.Length; i++)
        {
            char current = text[i];
            if (current == '\r')
            {
                if (i + 1 < text.Length && text[i + 1] == '\n')
                {
                    i++;
                }

                builder.Append('\n');
                continue;
            }

            builder.Append(current);
        }

        return builder.ToString();
    }
}
