namespace DotNetMastery.Chapter12;

public static class CiBuild
{
    public static IReadOnlyList<string> RequiredProperties()
    {
        return
        [
            "TreatWarningsAsErrors=true",
            "Deterministic=true",
            "NuGetAudit=true",
            "ManagePackageVersionsCentrally=true",
        ];
    }

    public static bool IsPinnedSdk(string version)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        return version.StartsWith("11.0.1", StringComparison.Ordinal);
    }
}
