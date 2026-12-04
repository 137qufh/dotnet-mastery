namespace DotNetMastery.Chapter01;

public static class Guards
{
    // Null value throws ArgumentNullException(paramName). Blank or whitespace throws ArgumentException(paramName).
    // Returns the trimmed text. paramName itself must be non-null and non-empty.
    public static string RequireText(string? value, string paramName)
    {
        throw new NotImplementedException();
    }
}
