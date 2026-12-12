namespace DotNetMastery.Chapter07.Tests;

public class ReportTests
{
    [Fact]
    public void The_chapter_assembly_report_names_the_file_and_its_reflection()
    {
        string[] lines = ProbeReport.Describe(typeof(IlSamples).Assembly.Location);
        Assert.Equal(5, lines.Length);
        Assert.Equal("name=DotNetMastery.Chapter07", lines[0]);
        Assert.Equal("token=", lines[1]);
        Assert.Equal("readytorun=false", lines[2]);
        Assert.StartsWith("types=", lines[3], StringComparison.Ordinal);
        Assert.Contains("GetMethod", lines[4], StringComparison.Ordinal);
        Assert.Contains("LoadFromStream", lines[4], StringComparison.Ordinal);
    }

    [Fact]
    public void CoreLib_reports_ReadyToRun_and_its_token()
    {
        string[] lines = ProbeReport.Describe(typeof(object).Assembly.Location);
        Assert.Equal("name=System.Private.CoreLib", lines[0]);
        Assert.Equal("token=7CEC85D7BEA7798E", lines[1]);
        Assert.Equal("readytorun=true", lines[2]);
    }

    [Fact]
    public void The_trim_library_reports_GetMethod_and_no_ReadyToRun_header()
    {
        string[] lines = ProbeReport.Describe(typeof(ProbeCatalog).Assembly.Location);
        Assert.Equal("name=DotNetMastery.Chapter07.Trim", lines[0]);
        Assert.Equal("token=", lines[1]);
        Assert.Equal("readytorun=false", lines[2]);
        Assert.Contains("GetMethods", lines[4], StringComparison.Ordinal);
    }

    [Fact]
    public void A_null_report_path_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => ProbeReport.Describe(null!));
    }

    [Fact]
    public void Reflection_member_names_are_sorted()
    {
        string[] members = AssemblyFacts.ReflectionMembers(typeof(PluginHost).Assembly.Location);
        string[] sorted = members.Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(sorted, members);
    }

    [Fact]
    public void An_empty_report_path_is_rejected()
    {
        Assert.ThrowsAny<ArgumentException>(() => ProbeReport.Describe(""));
    }
}
