using System.Globalization;

namespace DotNetMastery.Chapter00;

public static class Tfm
{
    public static bool TryParseNetCoreApp(string moniker, out int major, out int minor)
    {
        if (moniker is null)
        {
            throw new ArgumentNullException(nameof(moniker));
        }

        major = 0;
        minor = 0;
        if (!moniker.StartsWith("net", StringComparison.Ordinal))
        {
            return false;
        }

        string rest = moniker.Substring(3);
        int dot = rest.IndexOf('.');
        if (dot <= 0 || dot != rest.LastIndexOf('.'))
        {
            return false;
        }

        string majorText = rest.Substring(0, dot);
        string minorText = rest.Substring(dot + 1);
        if (!IsCanonicalNonNegative(majorText) || !IsCanonicalNonNegative(minorText))
        {
            return false;
        }

        major = int.Parse(majorText, CultureInfo.InvariantCulture);
        minor = int.Parse(minorText, CultureInfo.InvariantCulture);
        return true;
    }

    private static bool IsCanonicalNonNegative(string text)
    {
        if (text.Length == 0 || text.Length > 9)
        {
            return false;
        }

        if (text.Length > 1 && text[0] == '0')
        {
            return false;
        }

        for (int i = 0; i < text.Length; i++)
        {
            if (!char.IsAsciiDigit(text[i]))
            {
                return false;
            }
        }

        return true;
    }
}
