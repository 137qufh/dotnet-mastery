namespace DotNetMastery.Chapter00.Tests;

public class DotnetInfoAndProbeTests
{
    private const string Synthetic = """
        .NET SDK:
         Version: 11.0.100
         Version: 9.9.9

        Runtime Environment:
         RID: win-x64

        Host:
          Version: 11.0.0

        .NET SDKs installed:
          10.0.404 [C:\sdk]
          11.0.100 [C:\sdk]
        """;

    [Fact]
    public void Parse_reads_the_contract_fixture()
    {
        ParsedDotnetInfo info = DotnetInfoParser.Parse(Synthetic);
        Assert.Equal("11.0.100", info.SdkVersion);
        Assert.Equal("11.0.0", info.HostVersion);
        Assert.Equal("win-x64", info.Rid);
        Assert.Equal(new[] { "10.0.404", "11.0.100" }, info.InstalledSdks);
    }

    [Fact]
    public void Parse_accepts_a_bom_and_crlf()
    {
        string text = "\uFEFF" + Synthetic.Replace("\n", "\r\n", StringComparison.Ordinal);
        ParsedDotnetInfo info = DotnetInfoParser.Parse(text);
        Assert.Equal("11.0.100", info.SdkVersion);
        Assert.Equal("win-x64", info.Rid);
    }

    [Fact]
    public void Parse_reads_the_captured_sdk_11_0_100_info()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "fixtures", "dotnet-info.captured.txt");
        string text = File.ReadAllText(path);
        ParsedDotnetInfo info = DotnetInfoParser.Parse(text);
        Assert.Equal("11.0.100", info.SdkVersion);
        Assert.Equal("11.0.0", info.HostVersion);
        Assert.Equal("linux-x64", info.Rid);
        Assert.Contains("11.0.100", info.InstalledSdks);
    }

    [Fact]
    public void InstalledSdks_returns_a_fresh_copy()
    {
        ParsedDotnetInfo info = DotnetInfoParser.Parse(Synthetic);
        IReadOnlyList<string> first = info.InstalledSdks;
        IReadOnlyList<string> second = info.InstalledSdks;
        Assert.NotSame(first, second);
        ((string[])first)[0] = "changed";
        Assert.Equal("10.0.404", info.InstalledSdks[0]);
    }

    [Fact]
    public void Parse_names_the_missing_field()
    {
        FormatException sdk = Assert.Throws<FormatException>(() => DotnetInfoParser.Parse("Host:\n  Version: 1\n"));
        Assert.Contains("SDK Version", sdk.Message, StringComparison.Ordinal);
        FormatException host = Assert.Throws<FormatException>(() => DotnetInfoParser.Parse(".NET SDK:\n Version: 1\nRuntime Environment:\n RID: linux-x64\n"));
        Assert.Contains("Host Version", host.Message, StringComparison.Ordinal);
        FormatException rid = Assert.Throws<FormatException>(() => DotnetInfoParser.Parse(".NET SDK:\n Version: 1\nHost:\n  Version: 1\n"));
        Assert.Contains("RID", rid.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => DotnetInfoParser.Parse(null!));
    }

    [Fact]
    public void Build_ready_report_uses_lf_and_a_trailing_newline()
    {
        Assert.Equal(
            "sdk: 11.0.100\nminimum: 11.0.100\ntfm: net11.0\nconfiguration: Debug\nverdict: READY\n",
            ProbeReport.Build("11.0.100", "11.0.100", "net11.0", " debug "));
    }

    [Fact]
    public void Build_reports_an_older_sdk_before_a_wrong_tfm()
    {
        string report = ProbeReport.Build("10.0.404", "11.0.100", "net10.0", "Release");
        Assert.Contains("verdict: BLOCKED: sdk 10.0.404 is older than minimum 11.0.100\n", report, StringComparison.Ordinal);
        Assert.Contains("tfm: net10.0\n", report, StringComparison.Ordinal);
    }

    [Fact]
    public void Build_reports_a_parsed_tfm_that_is_not_net11()
    {
        string report = ProbeReport.Build("11.0.100", "11.0.100", "net10.0", "Release");
        Assert.Contains("verdict: BLOCKED: tfm net10.0 is not net11.0\n", report, StringComparison.Ordinal);
    }

    [Fact]
    public void Build_reports_an_unrecognized_tfm_before_the_sdk_check()
    {
        string report = ProbeReport.Build("10.0.100", "11.0.100", "net11", "Debug");
        Assert.Contains("verdict: BLOCKED: unrecognized tfm 'net11'\n", report, StringComparison.Ordinal);
    }

    [Fact]
    public void Build_rejects_a_bad_configuration_or_sdk_text()
    {
        Assert.Throws<ArgumentException>(() => ProbeReport.Build("11.0.100", "11.0.100", "net11.0", "Fast"));
        Assert.Throws<ArgumentException>(() => ProbeReport.Build("11.0", "11.0.100", "net11.0", "Debug"));
        Assert.Throws<ArgumentNullException>(() => ProbeReport.Build(null!, "11.0.100", "net11.0", "Debug"));
    }
}
