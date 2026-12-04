using System.Text;

namespace DotNetMastery.Chapter00;

public static class ProbeReport
{
    public static string Build(string sdkVersion, string minimumSdk, string tfm, string configuration)
    {
        if (sdkVersion is null)
        {
            throw new ArgumentNullException(nameof(sdkVersion));
        }

        if (minimumSdk is null)
        {
            throw new ArgumentNullException(nameof(minimumSdk));
        }

        if (tfm is null)
        {
            throw new ArgumentNullException(nameof(tfm));
        }

        if (configuration is null)
        {
            throw new ArgumentNullException(nameof(configuration));
        }

        if (!ConfigurationName.TryNormalize(configuration, out string? normalized))
        {
            throw new ArgumentException("Configuration must be Debug or Release.", nameof(configuration));
        }

        Version sdk = ParseSdk(sdkVersion, nameof(sdkVersion));
        Version minimum = ParseSdk(minimumSdk, nameof(minimumSdk));
        string verdict;
        if (!Tfm.TryParseNetCoreApp(tfm, out int major, out int minor))
        {
            verdict = "BLOCKED: unrecognized tfm '" + tfm + "'";
        }
        else if (!SdkVersionGate.MeetsMinimum(sdk, minimum))
        {
            verdict = "BLOCKED: sdk " + sdk.ToString(3) + " is older than minimum " + minimum.ToString(3);
        }
        else if (major != 11 || minor != 0)
        {
            verdict = "BLOCKED: tfm net" + major.ToString(System.Globalization.CultureInfo.InvariantCulture)
                + "." + minor.ToString(System.Globalization.CultureInfo.InvariantCulture) + " is not net11.0";
        }
        else
        {
            verdict = "READY";
        }

        var report = new StringBuilder();
        report.Append("sdk: ").Append(sdk.ToString(3)).Append('\n');
        report.Append("minimum: ").Append(minimum.ToString(3)).Append('\n');
        report.Append("tfm: ").Append(tfm).Append('\n');
        report.Append("configuration: ").Append(normalized).Append('\n');
        report.Append("verdict: ").Append(verdict).Append('\n');
        return report.ToString();
    }

    private static Version ParseSdk(string text, string paramName)
    {
        if (!Version.TryParse(text, out Version? version) || version.Build < 0 || version.ToString(3) != text)
        {
            throw new ArgumentException("SDK version must be major.minor.build.", paramName);
        }

        return version;
    }
}
