namespace DotNetMastery.Chapter00;

public static class SdkVersionGate
{
    // Hundreds digit of the SDK build: 11.0.107 is band 1, 11.0.200 is band 2.
    public static int FeatureBand(Version sdk)
    {
        throw new NotImplementedException();
    }

    // Patch within that band: 11.0.107 is patch 7.
    public static int PatchInBand(Version sdk)
    {
        throw new NotImplementedException();
    }

    // True when installed is the same major.minor.build as minimum, or newer.
    public static bool MeetsMinimum(Version installed, Version minimum)
    {
        throw new NotImplementedException();
    }

    // policy is "disable" or "latestPatch". Any other value is out of range.
    public static bool SatisfiesRollForward(Version installed, Version pinned, string policy)
    {
        throw new NotImplementedException();
    }
}
