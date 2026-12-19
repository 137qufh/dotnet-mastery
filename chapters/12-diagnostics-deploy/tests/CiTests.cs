namespace DotNetMastery.Chapter12.Tests;

public class CiTests
{
    [Fact]
    public void The_required_properties_include_warnings_as_errors_and_central_packages()
    {
        IReadOnlyList<string> properties = CiBuild.RequiredProperties();
        Assert.Contains("TreatWarningsAsErrors=true", properties);
        Assert.Contains("Deterministic=true", properties);
        Assert.Contains("NuGetAudit=true", properties);
        Assert.Contains("ManagePackageVersionsCentrally=true", properties);
    }

    [Theory]
    [InlineData("11.0.100", true)]
    [InlineData("11.0.101", true)]
    [InlineData("11.0.200", false)]
    [InlineData("10.0.100", false)]
    public void Only_the_pinned_sdk_band_is_accepted(string version, bool pinned)
    {
        Assert.Equal(pinned, CiBuild.IsPinnedSdk(version));
    }

    [Fact]
    public void The_repository_build_props_match_the_required_flags()
    {
        string props = File.ReadAllText(FindRepoFile("Directory.Build.props"));
        Assert.Contains("<TreatWarningsAsErrors>true</TreatWarningsAsErrors>", props, StringComparison.Ordinal);
        Assert.Contains("<Deterministic>true</Deterministic>", props, StringComparison.Ordinal);
        Assert.Contains("<NuGetAudit>true</NuGetAudit>", props, StringComparison.Ordinal);
    }

    [Fact]
    public void Central_package_management_is_on()
    {
        string props = File.ReadAllText(FindRepoFile("Directory.Packages.props"));
        Assert.Contains("<ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>", props, StringComparison.Ordinal);
    }

    [Fact]
    public void Required_properties_has_four_entries()
    {
        Assert.Equal(4, CiBuild.RequiredProperties().Count);
    }

    [Fact]
    public void Pinned_sdk_rejects_blank()
    {
        Assert.Throws<ArgumentException>(() => CiBuild.IsPinnedSdk(" "));
    }

    [Fact]
    public void Global_json_pins_the_sdk_band()
    {
        string json = File.ReadAllText(FindRepoFile("global.json"));
        Assert.Contains("11.0.100", json, StringComparison.Ordinal);
        Assert.Contains("latestPatch", json, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("11.0.199", true)]
    [InlineData("11.0.150", true)]
    [InlineData("11.1.100", false)]
    [InlineData("9.0.100", false)]
    public void Sdk_band_checks_the_feature_prefix(string version, bool pinned)
    {
        Assert.Equal(pinned, CiBuild.IsPinnedSdk(version));
    }

    [Fact]
    public void Ci_workflow_runs_solution_tests_on_two_operating_systems()
    {
        string workflow = File.ReadAllText(FindRepoFile(".github/workflows/ci.yml"));
        Assert.Contains("ubuntu-latest", workflow, StringComparison.Ordinal);
        Assert.Contains("windows-latest", workflow, StringComparison.Ordinal);
        Assert.Contains("CourseMode=Solution", workflow, StringComparison.Ordinal);
    }

    [Fact]
    public void Ci_workflow_also_checks_exercise_stubs()
    {
        string workflow = File.ReadAllText(FindRepoFile(".github/workflows/ci.yml"));
        Assert.Contains("expect-exercise-failure.sh", workflow, StringComparison.Ordinal);
    }

    private static string FindRepoFile(string name)
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            string candidate = Path.Combine(directory.FullName, name);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException(name + " was not found.");
    }
}
