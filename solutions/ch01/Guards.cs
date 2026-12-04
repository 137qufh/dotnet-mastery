namespace DotNetMastery.Chapter01;

public static class Guards
{
    public static string RequireText(string? value, string paramName)
    {
        if (paramName is null)
        {
            throw new ArgumentNullException(nameof(paramName));
        }

        if (paramName.Length == 0)
        {
            throw new ArgumentException("Parameter name must not be empty.", nameof(paramName));
        }

        if (value is null)
        {
            throw new ArgumentNullException(paramName);
        }

        string trimmed = value.Trim();
        if (trimmed.Length == 0)
        {
            throw new ArgumentException("Value must not be blank.", paramName);
        }

        return trimmed;
    }
}
