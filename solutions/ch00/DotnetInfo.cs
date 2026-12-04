namespace DotNetMastery.Chapter00;

public static class DotnetInfoParser
{
    public static ParsedDotnetInfo Parse(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        text = text.TrimStart('\uFEFF');
        string? section = null;
        string? sdkVersion = null;
        string? hostVersion = null;
        string? rid = null;
        string[] installed = Array.Empty<string>();
        string[] lines = text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace("\r", "\n", StringComparison.Ordinal).Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.Length == 0)
            {
                continue;
            }

            if (!char.IsWhiteSpace(line[0]))
            {
                string header = line.Trim();
                if (header.EndsWith(':'))
                {
                    header = header.Substring(0, header.Length - 1);
                }

                section = header.Trim();
                continue;
            }

            string content = line.Trim();
            if (content.Length == 0)
            {
                continue;
            }

            if (section == ".NET SDKs installed")
            {
                string token = FirstToken(content);
                if (token.Length > 0 && char.IsAsciiDigit(token[0]) && token.Contains('.'))
                {
                    installed = Append(installed, token);
                }

                continue;
            }

            int colon = content.IndexOf(':');
            if (colon <= 0)
            {
                continue;
            }

            string key = content.Substring(0, colon).Trim();
            string value = content.Substring(colon + 1).Trim();
            if (value.Length == 0)
            {
                continue;
            }

            // First non-empty value wins, so a later repeated key cannot overwrite the SDK version.
            if (section == ".NET SDK" && key == "Version" && sdkVersion is null)
            {
                sdkVersion = value;
            }
            else if (section == "Host" && key == "Version" && hostVersion is null)
            {
                hostVersion = value;
            }
            else if (section == "Runtime Environment" && key == "RID" && rid is null)
            {
                rid = value;
            }
        }

        if (sdkVersion is null)
        {
            throw new FormatException("Missing SDK Version.");
        }

        if (hostVersion is null)
        {
            throw new FormatException("Missing Host Version.");
        }

        if (rid is null)
        {
            throw new FormatException("Missing RID.");
        }

        return new ParsedDotnetInfo(sdkVersion, hostVersion, rid, installed);
    }

    private static string FirstToken(string text)
    {
        int space = text.IndexOf(' ');
        return space < 0 ? text : text.Substring(0, space);
    }

    private static string[] Append(string[] values, string value)
    {
        var grown = new string[values.Length + 1];
        for (int i = 0; i < values.Length; i++)
        {
            grown[i] = values[i];
        }

        grown[values.Length] = value;
        return grown;
    }
}

public sealed class ParsedDotnetInfo
{
    private readonly string[] _installedSdks;

    public ParsedDotnetInfo(string sdkVersion, string hostVersion, string rid, string[] installedSdks)
    {
        if (sdkVersion is null)
        {
            throw new ArgumentNullException(nameof(sdkVersion));
        }

        if (hostVersion is null)
        {
            throw new ArgumentNullException(nameof(hostVersion));
        }

        if (rid is null)
        {
            throw new ArgumentNullException(nameof(rid));
        }

        if (installedSdks is null)
        {
            throw new ArgumentNullException(nameof(installedSdks));
        }

        if (sdkVersion.Length == 0)
        {
            throw new ArgumentException("SDK version is required.", nameof(sdkVersion));
        }

        if (hostVersion.Length == 0)
        {
            throw new ArgumentException("Host version is required.", nameof(hostVersion));
        }

        if (rid.Length == 0)
        {
            throw new ArgumentException("RID is required.", nameof(rid));
        }

        var copy = new string[installedSdks.Length];
        for (int i = 0; i < installedSdks.Length; i++)
        {
            if (installedSdks[i] is null)
            {
                throw new ArgumentException("An installed SDK version is null.", nameof(installedSdks));
            }

            copy[i] = installedSdks[i];
        }

        SdkVersion = sdkVersion;
        HostVersion = hostVersion;
        Rid = rid;
        _installedSdks = copy;
    }

    public string SdkVersion { get; }

    public string HostVersion { get; }

    public string Rid { get; }

    public IReadOnlyList<string> InstalledSdks
    {
        get
        {
            var copy = new string[_installedSdks.Length];
            for (int i = 0; i < _installedSdks.Length; i++)
            {
                copy[i] = _installedSdks[i];
            }

            return copy;
        }
    }
}
