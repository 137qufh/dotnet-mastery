namespace DotNetMastery.Chapter00.Tests;

public class SdkAndTfmTests
{
    [Theory]
    [InlineData("11.0.100", 1, 0)]
    [InlineData("11.0.107", 1, 7)]
    [InlineData("11.0.199", 1, 99)]
    [InlineData("11.0.200", 2, 0)]
    [InlineData("10.0.404", 4, 4)]
    public void FeatureBand_and_patch_split_the_build_number(string text, int band, int patch)
    {
        Version version = Version.Parse(text);
        Assert.Equal(band, SdkVersionGate.FeatureBand(version));
        Assert.Equal(patch, SdkVersionGate.PatchInBand(version));
    }

    [Fact]
    public void FeatureBand_rejects_a_version_without_a_build()
    {
        Assert.Throws<ArgumentException>(() => SdkVersionGate.FeatureBand(new Version(11, 0)));
    }

    [Fact]
    public void FeatureBand_rejects_null()
    {
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() => SdkVersionGate.FeatureBand(null!));
        Assert.Equal("sdk", ex.ParamName);
    }

    [Theory]
    [InlineData("11.0.100", "11.0.100", true)]
    [InlineData("11.0.101", "11.0.100", true)]
    [InlineData("11.0.99", "11.0.100", false)]
    [InlineData("11.1.0", "11.0.500", true)]
    [InlineData("10.0.999", "11.0.100", false)]
    public void MeetsMinimum_compares_major_minor_build(string installed, string minimum, bool expected)
    {
        Assert.Equal(expected, SdkVersionGate.MeetsMinimum(Version.Parse(installed), Version.Parse(minimum)));
    }

    [Theory]
    [InlineData("11.0.100", "11.0.100", "disable", true)]
    [InlineData("11.0.101", "11.0.100", "disable", false)]
    [InlineData("11.0.100", "11.0.100", "latestPatch", true)]
    [InlineData("11.0.101", "11.0.100", "latestPatch", true)]
    [InlineData("11.0.199", "11.0.100", "latestPatch", true)]
    [InlineData("11.0.200", "11.0.100", "latestPatch", false)]
    [InlineData("11.0.100", "11.0.101", "latestPatch", false)]
    [InlineData("12.0.100", "11.0.100", "latestPatch", false)]
    public void SatisfiesRollForward_implements_disable_and_latestPatch(string installed, string pinned, string policy, bool expected)
    {
        Assert.Equal(
            expected,
            SdkVersionGate.SatisfiesRollForward(Version.Parse(installed), Version.Parse(pinned), policy));
    }

    [Fact]
    public void SatisfiesRollForward_rejects_null_policy()
    {
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            SdkVersionGate.SatisfiesRollForward(Version.Parse("11.0.100"), Version.Parse("11.0.100"), null!));
        Assert.Equal("policy", ex.ParamName);
    }

    [Fact]
    public void SatisfiesRollForward_rejects_policies_this_chapter_does_not_implement()
    {
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() =>
            SdkVersionGate.SatisfiesRollForward(Version.Parse("11.0.100"), Version.Parse("11.0.100"), "latestFeature"));
        Assert.Equal("policy", ex.ParamName);
    }

    [Theory]
    [InlineData("net11.0", true, 11, 0)]
    [InlineData("net10.0", true, 10, 0)]
    [InlineData("net0.0", true, 0, 0)]
    [InlineData("net11.0.0", false, 0, 0)]
    [InlineData("net11", false, 0, 0)]
    [InlineData("net01.0", false, 0, 0)]
    [InlineData("net11.01", false, 0, 0)]
    [InlineData("NET11.0", false, 0, 0)]
    [InlineData("netstandard2.1", false, 0, 0)]
    [InlineData(" net11.0", false, 0, 0)]
    [InlineData("", false, 0, 0)]
    public void TryParseNetCoreApp_accepts_only_a_canonical_moniker(string moniker, bool ok, int major, int minor)
    {
        Assert.Equal(ok, Tfm.TryParseNetCoreApp(moniker, out int parsedMajor, out int parsedMinor));
        Assert.Equal(major, parsedMajor);
        Assert.Equal(minor, parsedMinor);
    }

    [Fact]
    public void TryParseNetCoreApp_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => Tfm.TryParseNetCoreApp(null!, out _, out _));
    }

    [Theory]
    [InlineData("Debug", "Debug")]
    [InlineData(" debug ", "Debug")]
    [InlineData("Debug ", "Debug")]
    [InlineData("RELEASE", "Release")]
    [InlineData("release", "Release")]
    public void TryNormalize_canonicalizes_the_two_configurations(string input, string expected)
    {
        Assert.True(ConfigurationName.TryNormalize(input, out string? normalized));
        Assert.Equal(expected, normalized);
    }

    [Theory]
    [InlineData("")]
    [InlineData("RelWithDebInfo")]
    [InlineData("Dbg")]
    public void TryNormalize_rejects_anything_else(string input)
    {
        Assert.False(ConfigurationName.TryNormalize(input, out string? normalized));
        Assert.Null(normalized);
    }

    [Fact]
    public void TryNormalize_rejects_null()
    {
        Assert.Throws<ArgumentNullException>(() => ConfigurationName.TryNormalize(null!, out _));
    }
}
