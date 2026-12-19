namespace DotNetMastery.Capstone;

public static class ForgeSelfCheck
{
    public static int Run(string? signingKey, TextWriter error)
    {
        ArgumentNullException.ThrowIfNull(error);
        string? framework = AppContext.TargetFrameworkName;
        if (framework is null || !framework.Contains("Version=v11.0", StringComparison.Ordinal))
        {
            error.WriteLine("unexpected target framework: " + framework);
            return 1;
        }

        if (Environment.Version.Major != 11)
        {
            error.WriteLine("unexpected runtime: " + Environment.Version);
            return 1;
        }

        if (string.IsNullOrWhiteSpace(signingKey) || System.Text.Encoding.UTF8.GetByteCount(signingKey) < 32)
        {
            error.WriteLine("Forge:SigningKey must be at least 32 bytes.");
            return 1;
        }

        return 0;
    }
}
