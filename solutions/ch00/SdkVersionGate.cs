namespace DotNetMastery.Chapter00;

public static class SdkVersionGate
{
    public static int FeatureBand(Version sdk)
    {
        if (sdk is null)
        {
            throw new ArgumentNullException(nameof(sdk));
        }

        RequireBuild(sdk);
        return sdk.Build / 100;
    }

    public static int PatchInBand(Version sdk)
    {
        if (sdk is null)
        {
            throw new ArgumentNullException(nameof(sdk));
        }

        RequireBuild(sdk);
        return sdk.Build % 100;
    }

    public static bool MeetsMinimum(Version installed, Version minimum)
    {
        if (installed is null)
        {
            throw new ArgumentNullException(nameof(installed));
        }

        if (minimum is null)
        {
            throw new ArgumentNullException(nameof(minimum));
        }

        RequireBuild(installed);
        RequireBuild(minimum);
        var left = new Version(installed.Major, installed.Minor, installed.Build);
        var right = new Version(minimum.Major, minimum.Minor, minimum.Build);
        return left.CompareTo(right) >= 0;
    }

    public static bool SatisfiesRollForward(Version installed, Version pinned, string policy)
    {
        if (policy is null)
        {
            throw new ArgumentNullException(nameof(policy));
        }

        if (installed is null)
        {
            throw new ArgumentNullException(nameof(installed));
        }

        if (pinned is null)
        {
            throw new ArgumentNullException(nameof(pinned));
        }

        RequireBuild(installed);
        RequireBuild(pinned);
        if (policy == "disable")
        {
            return installed.Major == pinned.Major
                && installed.Minor == pinned.Minor
                && installed.Build == pinned.Build;
        }

        if (policy == "latestPatch")
        {
            // Same feature band, and not older than the pin. 11.0.200 is a different band from 11.0.100.
            return installed.Major == pinned.Major
                && installed.Minor == pinned.Minor
                && FeatureBand(installed) == FeatureBand(pinned)
                && MeetsMinimum(installed, pinned);
        }

        throw new ArgumentOutOfRangeException(nameof(policy), policy, "Only disable and latestPatch are implemented.");
    }

    private static void RequireBuild(Version version)
    {
        if (version.Build < 0)
        {
            throw new ArgumentException("SDK versions need major.minor.build.");
        }
    }
}
