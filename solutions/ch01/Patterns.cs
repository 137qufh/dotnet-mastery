namespace DotNetMastery.Chapter01;

public static class Patterns
{
    public static string Sign(int value)
    {
        // Relational arms are checked in order. The discard is what remains.
        return value switch
        {
            0 => "zero",
            > 0 => "positive",
            _ => "negative",
        };
    }

    public static string StatusClass(int code)
    {
        return code switch
        {
            >= 100 and <= 199 => "informational",
            >= 200 and <= 299 => "success",
            >= 300 and <= 399 => "redirect",
            >= 400 and <= 499 => "client",
            >= 500 and <= 599 => "server",
            _ => throw new ArgumentOutOfRangeException(nameof(code)),
        };
    }
}
