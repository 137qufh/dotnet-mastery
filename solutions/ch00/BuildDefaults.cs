namespace DotNetMastery.Chapter00;

public static class BuildDefaults
{
    public static bool IsOptimized(string configuration)
    {
        string name = Canonical(configuration);
        // Measured with `dotnet build -getProperty:Optimize` on SDK 11.0.100.
        return name == "Release";
    }

    public static string DefineConstants(string configuration)
    {
        string name = Canonical(configuration);
        // Same measurement: Debug defines TRACE and DEBUG; Release defines TRACE and RELEASE.
        return name == "Debug" ? "TRACE;DEBUG" : "TRACE;RELEASE";
    }

    private static string Canonical(string configuration)
    {
        if (!ConfigurationName.TryNormalize(configuration, out string? name) || name is null)
        {
            throw new ArgumentException("Configuration must be Debug or Release.", nameof(configuration));
        }

        return name;
    }
}
