using System.Diagnostics;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace DotNetMastery.Chapter08.Tests;

public class ContainerTests
{
    [Fact]
    public async Task Alpine_echoes_when_docker_is_available()
    {
        Assert.SkipWhen(!await DockerIsAvailable(), "Docker is not available. This agent and Windows CI skip the container.");
        await using var container = new ContainerBuilder("alpine:3.20")
            .WithCommand("sleep", "infinity")
            .Build();
        await container.StartAsync(TestContext.Current.CancellationToken);
        ExecResult result = await container.ExecAsync(["echo", "container-ok"], TestContext.Current.CancellationToken);
        Assert.Equal(0, result.ExitCode);
        Assert.Contains("container-ok", result.Stdout, StringComparison.Ordinal);
    }

    private static async Task<bool> DockerIsAvailable()
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo("docker", "info")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            });
            if (process is null)
            {
                return false;
            }

            await process.WaitForExitAsync(TestContext.Current.CancellationToken);
            return process.ExitCode == 0;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
