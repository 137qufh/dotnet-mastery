namespace DotNetMastery.Chapter00;

public static class BuildDefaults
{
    // Debug is not optimized. Release is. configuration is normalized like ConfigurationName.
    public static bool IsOptimized(string configuration)
    {
        throw new NotImplementedException();
    }

    // The SDK's default DefineConstants for that configuration, joined by ';'.
    public static string DefineConstants(string configuration)
    {
        throw new NotImplementedException();
    }
}
