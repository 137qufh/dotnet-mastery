namespace DotNetMastery.Chapter01;

public static class Text
{
    // tenths is in [-1000000, 1000000]. 15 prints "1.5", -5 prints "-0.5", always with '.'.
    public static string FormatTenths(int tenths)
    {
        throw new NotImplementedException();
    }

    // UTF-16 code units, except a high surrogate followed by a low surrogate counts as one.
    // This is not a grapheme count: "e" + combining acute is 2.
    public static int CountScalarValues(string text)
    {
        throw new NotImplementedException();
    }

    // "\r\n" and a lone "\r" both become "\n". "\n" stays.
    public static string NormalizeNewlines(string text)
    {
        throw new NotImplementedException();
    }
}
