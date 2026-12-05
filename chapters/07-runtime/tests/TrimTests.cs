namespace DotNetMastery.Chapter07.Tests;

public class TrimTests
{
    private static readonly object SwitchGate = new();

    [Fact]
    public void ProbeTarget_methods_are_Add_then_Negate()
    {
        Assert.Equal(["Add", "Negate"], ProbeCatalog.PublicMethodNames(typeof(ProbeTarget)));
    }

    [Fact]
    public void KnownCount_matches_the_annotated_target()
    {
        Assert.Equal(2, ProbeCatalog.KnownCount());
        Assert.Equal(ProbeCatalog.PublicMethodNames(typeof(ProbeTarget)).Length, ProbeCatalog.KnownCount());
    }

    [Fact]
    public void A_null_type_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => ProbeCatalog.PublicMethodNames(null!));
        Assert.Throws<ArgumentNullException>(() => ProbeCatalog.EnabledNames(null!));
    }

    [Fact]
    public void The_feature_switch_defaults_to_enabled()
    {
        lock (SwitchGate)
        {
            AppContext.SetSwitch(ProbeCatalog.SwitchName, true);
            Assert.Equal("DotNetMastery.Chapter07.ProbeReflection", ProbeCatalog.SwitchName);
            Assert.True(ProbeCatalog.IsReflectionEnabled);
            Assert.Equal(["Add", "Negate"], ProbeCatalog.EnabledNames(typeof(ProbeTarget)));
        }
    }

    [Fact]
    public void Turning_the_switch_off_hides_the_names_at_runtime()
    {
        lock (SwitchGate)
        {
            AppContext.SetSwitch(ProbeCatalog.SwitchName, false);
            try
            {
                Assert.False(ProbeCatalog.IsReflectionEnabled);
                Assert.Empty(ProbeCatalog.EnabledNames(typeof(ProbeTarget)));
            }
            finally
            {
                AppContext.SetSwitch(ProbeCatalog.SwitchName, true);
            }
        }
    }

    [Fact]
    public void KnownCount_ignores_the_feature_switch()
    {
        lock (SwitchGate)
        {
            AppContext.SetSwitch(ProbeCatalog.SwitchName, false);
            try
            {
                Assert.Equal(2, ProbeCatalog.KnownCount());
                Assert.Empty(ProbeCatalog.EnabledNames(typeof(ProbeTarget)));
            }
            finally
            {
                AppContext.SetSwitch(ProbeCatalog.SwitchName, true);
            }
        }
    }

    [Fact]
    public void The_trim_library_builds_with_zero_warnings()
    {
        string project = Path.Combine(Repo.Root(), "solutions", "ch07-trim", "Ch07.Trim.csproj");
        (int code, string output) = Dotnet.Run(Repo.Root(), "build", project, "-c", "Release", "--nologo");
        Assert.Equal(0, code);
        Assert.Contains("0 Warning(s)", output, StringComparison.Ordinal);
        Assert.DoesNotContain("warning IL", output, StringComparison.Ordinal);
    }

    [Fact]
    public void An_unannotated_GetMethod_is_IL2070()
    {
        string dir = Path.Combine(Path.GetTempPath(), "ch07-dirty-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "dirty.csproj"), """
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <TargetFramework>net11.0</TargetFramework>
                <ImplicitUsings>enable</ImplicitUsings>
                <Nullable>enable</Nullable>
                <IsAotCompatible>true</IsAotCompatible>
                <TreatWarningsAsErrors>false</TreatWarningsAsErrors>
              </PropertyGroup>
            </Project>
            """);
        File.WriteAllText(Path.Combine(dir, "Probe.cs"), """
            using System.Reflection;
            public static class Catalog
            {
                public static MethodInfo? Find(Type type, string name) => type.GetMethod(name);
            }
            """);
        try
        {
            (int code, string output) = Dotnet.Run(dir, "build", "-c", "Release", "--nologo");
            Assert.Equal(0, code);
            Assert.Contains("warning IL2070", output, StringComparison.Ordinal);
            Assert.Contains("DynamicallyAccessedMemberTypes.PublicMethods", output, StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }
}
