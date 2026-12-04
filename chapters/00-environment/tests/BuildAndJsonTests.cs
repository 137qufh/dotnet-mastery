namespace DotNetMastery.Chapter00.Tests;

public class BuildAndJsonTests
{
    [Theory]
    [InlineData("Debug", false, "TRACE;DEBUG")]
    [InlineData(" debug ", false, "TRACE;DEBUG")]
    [InlineData("Release", true, "TRACE;RELEASE")]
    [InlineData("RELEASE", true, "TRACE;RELEASE")]
    public void BuildDefaults_match_the_sdk_measurements(string configuration, bool optimized, string symbols)
    {
        Assert.Equal(optimized, BuildDefaults.IsOptimized(configuration));
        Assert.Equal(symbols, BuildDefaults.DefineConstants(configuration));
    }

    [Fact]
    public void BuildDefaults_reject_unknown_configurations()
    {
        Assert.Throws<ArgumentException>(() => BuildDefaults.IsOptimized("Fast"));
        Assert.Throws<ArgumentNullException>(() => BuildDefaults.DefineConstants(null!));
    }

    [Theory]
    [InlineData(".NETCoreApp,Version=v11.0", true, 11, 0)]
    [InlineData(".NETCoreApp,Version=v10.0", true, 10, 0)]
    [InlineData("net11.0", false, 0, 0)]
    [InlineData(".NETCoreApp,Version=v11", false, 0, 0)]
    [InlineData(".NETCoreApp,Version=v01.0", false, 0, 0)]
    public void FrameworkName_reads_the_runtime_display_name(string text, bool ok, int major, int minor)
    {
        Assert.Equal(ok, FrameworkName.TryParseCoreApp(text, out int parsedMajor, out int parsedMinor));
        Assert.Equal(major, parsedMajor);
        Assert.Equal(minor, parsedMinor);
    }

    [Fact]
    public void GlobalJson_reads_the_first_sdk_strings()
    {
        const string json = """
            {
              "sdk": {
                "version": "11.0.100",
                "rollForward": "latestPatch"
              }
            }
            """;
        Assert.True(GlobalJsonSdk.TryRead(json, out string version, out string rollForward));
        Assert.Equal("11.0.100", version);
        Assert.Equal("latestPatch", rollForward);
    }

    [Fact]
    public void GlobalJson_keeps_the_first_version_when_the_key_repeats()
    {
        const string json = """
            { "version": "11.0.100", "version": "9.0.100", "rollForward": "disable" }
            """;
        Assert.True(GlobalJsonSdk.TryRead(json, out string version, out string rollForward));
        Assert.Equal("11.0.100", version);
        Assert.Equal("disable", rollForward);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{ "version": "11.0.100" }""")]
    [InlineData("""{ "rollForward": "latestPatch" }""")]
    [InlineData("""{ "version": "11.0.1\00", "rollForward": "disable" }""")]
    public void GlobalJson_rejects_an_incomplete_or_escaped_subset(string json)
    {
        Assert.False(GlobalJsonSdk.TryRead(json, out _, out _));
    }

    [Fact]
    public void GlobalJson_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => GlobalJsonSdk.TryRead(null!, out _, out _));
    }
}
