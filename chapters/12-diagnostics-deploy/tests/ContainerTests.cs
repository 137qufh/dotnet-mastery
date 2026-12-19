namespace DotNetMastery.Chapter12.Tests;

public class ContainerTests
{
    [Fact]
    public void The_committed_dockerfile_passes_the_validator()
    {
        DockerfileReport report = DockerfileValidator.Validate(File.ReadAllText(FindDockerfile()));
        Assert.Empty(report.Problems);
        Assert.True(report.MultiStage);
        Assert.True(report.NonRoot);
        Assert.True(report.Chiseled);
        Assert.True(report.HasDotnetSettings);
        Assert.True(report.HasHealthProbe);
    }

    [Fact]
    public void A_root_single_stage_file_reports_each_problem()
    {
        DockerfileReport report = DockerfileValidator.Validate("FROM mcr.microsoft.com/dotnet/aspnet:11.0\nUSER root\n");
        Assert.Contains("multi-stage", report.Problems);
        Assert.Contains("non-root", report.Problems);
        Assert.Contains("chiseled", report.Problems);
        Assert.Contains("dotnet-settings", report.Problems);
        Assert.Contains("health-probe", report.Problems);
    }

    [Fact]
    public void A_committed_password_is_a_problem()
    {
        string text = File.ReadAllText(FindDockerfile()) + "\nENV PASSWORD=hunter2\n";
        DockerfileReport report = DockerfileValidator.Validate(text);
        Assert.Contains("secret", report.Problems);
    }

    [Fact]
    public void Validate_rejects_blank_text()
    {
        Assert.Throws<ArgumentException>(() => DockerfileValidator.Validate(" "));
    }

    [Fact]
    public void The_dockerfile_names_the_resolute_chiseled_base()
    {
        string text = File.ReadAllText(FindDockerfile());
        Assert.Contains("11.0-resolute-chiseled", text, StringComparison.Ordinal);
        Assert.Contains("USER $APP_UID", text, StringComparison.Ordinal);
        Assert.Contains("DOTNET_RUNNING_IN_CONTAINER=true", text, StringComparison.Ordinal);
    }

    [Fact]
    public void User_zero_is_not_non_root()
    {
        DockerfileReport report = DockerfileValidator.Validate("FROM sdk AS build\nFROM aspnet:11.0-resolute-chiseled\nUSER 0\nENV DOTNET_EnableDiagnostics=0\n# /health/live\n");
        Assert.False(report.NonRoot);
        Assert.Contains("non-root", report.Problems);
    }

    [Fact]
    public void A_token_assignment_is_a_secret_problem()
    {
        string text = File.ReadAllText(FindDockerfile()) + "\nENV TOKEN=abc\n";
        Assert.Contains("secret", DockerfileValidator.Validate(text).Problems);
    }

    [Fact]
    public void The_dockerfile_uses_a_multi_stage_sdk_build()
    {
        string text = File.ReadAllText(FindDockerfile());
        Assert.Contains("AS build", text, StringComparison.Ordinal);
        Assert.Contains("AS final", text, StringComparison.Ordinal);
    }

    [Fact]
    public void The_dockerfile_sets_diagnostics_off()
    {
        string text = File.ReadAllText(FindDockerfile());
        Assert.Contains("DOTNET_EnableDiagnostics=0", text, StringComparison.Ordinal);
    }

    [Fact]
    public void The_dockerfile_exposes_8080()
    {
        string text = File.ReadAllText(FindDockerfile());
        Assert.Contains("EXPOSE 8080", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Docker_build_is_skipped_when_linux_docker_is_missing()
    {
        string? docker = FindDocker();
        Assert.SkipWhen(docker is null, "Docker is not available. This agent skips the container build.");
        Assert.SkipWhen(!OperatingSystem.IsLinux(), "The chiseled image needs a Linux daemon.");
        var start = new System.Diagnostics.ProcessStartInfo(docker, "info --format {{.OSType}}")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        using System.Diagnostics.Process process = System.Diagnostics.Process.Start(start)!;
        string osType = (await process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken)).Trim();
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        Assert.SkipWhen(process.ExitCode != 0 || osType != "linux", "Docker daemon OSType is not linux.");
        Assert.Equal("linux", osType);
    }

    private static string FindDockerfile()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            string nested = Path.Combine(directory.FullName, "chapters", "12-diagnostics-deploy", "container", "Dockerfile");
            if (File.Exists(nested))
            {
                return nested;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Dockerfile was not found.");
    }

    private static string? FindDocker()
    {
        string? path = Environment.GetEnvironmentVariable("PATH");
        if (path is null)
        {
            return null;
        }

        foreach (string folder in path.Split(Path.PathSeparator))
        {
            string candidate = Path.Combine(folder, OperatingSystem.IsWindows() ? "docker.exe" : "docker");
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }
}
