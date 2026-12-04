namespace DotNetMastery.Chapter00;

public static class ConfigurationName
{
    public static bool TryNormalize(string value, out string? normalized)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        string trimmed = value.Trim();
        if (trimmed.Equals("Debug", StringComparison.OrdinalIgnoreCase))
        {
            normalized = "Debug";
            return true;
        }

        if (trimmed.Equals("Release", StringComparison.OrdinalIgnoreCase))
        {
            normalized = "Release";
            return true;
        }

        // OrdinalIgnoreCase, not CurrentCulture: a Turkish locale must not change "Debug".
        normalized = null;
        return false;
    }
}
