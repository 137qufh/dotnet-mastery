namespace DotNetMastery.Chapter00;

public static class ProbeReport
{
    // Lines use '\n' on every OS and the string ends with '\n'.
    // Invalid configuration or SDK text throws. An unparsable TFM is a BLOCKED verdict.
    // When several checks fail, the verdict is the first of: unrecognized TFM, SDK below
    // minimum, TFM other than net11.0.
    public static string Build(string sdkVersion, string minimumSdk, string tfm, string configuration)
    {
        throw new NotImplementedException();
    }
}
