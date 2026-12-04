using System.Globalization;

namespace DotNetMastery.Chapter01;

public static class InvariantFormat
{
    public static string FormatScaled(long scaled, int fractionDigits, bool groupThousands)
    {
        if (fractionDigits < 0 || fractionDigits > 8)
        {
            throw new ArgumentOutOfRangeException(nameof(fractionDigits));
        }

        bool negative = scaled < 0;
        ulong magnitude = Magnitude(scaled);
        ulong scale = 1;
        for (int i = 0; i < fractionDigits; i++)
        {
            scale *= 10;
        }

        ulong integer = magnitude / scale;
        ulong fraction = magnitude % scale;
        string integerText = groupThousands ? Group(integer) : integer.ToString(CultureInfo.InvariantCulture);
        if (fractionDigits == 0)
        {
            return negative ? "-" + integerText : integerText;
        }

        string fractionText = fraction.ToString(CultureInfo.InvariantCulture).PadLeft(fractionDigits, '0');
        string body = integerText + "." + fractionText;
        return negative ? "-" + body : body;
    }

    private static ulong Magnitude(long scaled)
    {
        if (scaled == long.MinValue)
        {
            // Negating long.MinValue does not fit in long. The magnitude fits in ulong.
            return 1UL << 63;
        }

        return scaled < 0 ? (ulong)(-scaled) : (ulong)scaled;
    }

    private static string Group(ulong value)
    {
        string digits = value.ToString(CultureInfo.InvariantCulture);
        if (digits.Length <= 3)
        {
            return digits;
        }

        int groups = (digits.Length - 1) / 3;
        var chars = new char[digits.Length + groups];
        int source = digits.Length - 1;
        int dest = chars.Length - 1;
        int untilComma = 0;
        while (source >= 0)
        {
            chars[dest] = digits[source];
            dest--;
            source--;
            untilComma++;
            if (untilComma == 3 && source >= 0)
            {
                chars[dest] = ',';
                dest--;
                untilComma = 0;
            }
        }

        return new string(chars);
    }
}
