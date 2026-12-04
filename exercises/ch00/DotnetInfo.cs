namespace DotNetMastery.Chapter00;

public static class DotnetInfoParser
{
    // Section headers are unindented lines. Keys and installed-SDK rows are indented.
    // The first non-empty Version under ".NET SDK" and under "Host" wins. RID comes from
    // "Runtime Environment". Installed SDK versions are the first token of each indented
    // row under ".NET SDKs installed", in order.
    public static ParsedDotnetInfo Parse(string text)
    {
        throw new NotImplementedException();
    }
}

public sealed class ParsedDotnetInfo
{
    public ParsedDotnetInfo(string sdkVersion, string hostVersion, string rid, string[] installedSdks)
    {
        throw new NotImplementedException();
    }

    public string SdkVersion { get; }

    public string HostVersion { get; }

    public string Rid { get; }

    public IReadOnlyList<string> InstalledSdks { get; }
}
