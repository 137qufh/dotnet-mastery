using System.Runtime.InteropServices;

namespace DotNetMastery.Chapter07.Tests;

public class AotTests
{
    [Fact]
    public void The_probe_publishes_with_Native_AOT_and_zero_warnings()
    {
        string project = Path.Combine(Repo.Root(), "chapters", "07-runtime", "examples", "AotProbe", "AotProbe.csproj");
        string output = Path.Combine(Path.GetTempPath(), "ch07-aot-" + Guid.NewGuid().ToString("N"));
        string rid = RuntimeInformation.RuntimeIdentifier;
        try
        {
            (int code, string log) = Dotnet.Run(
                Repo.Root(),
                "publish",
                project,
                "-c",
                "Release",
                "-r",
                rid,
                "-p:PublishAot=true",
                "-p:InvariantGlobalization=true",
                "--nologo",
                "-o",
                output);
            Assert.True(code == 0, log);
            Assert.DoesNotContain(": warning", log, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(": error", log, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("warning IL", log, StringComparison.Ordinal);

            string exe = Path.Combine(output, OperatingSystem.IsWindows() ? "AotProbe.exe" : "AotProbe");
            Assert.True(File.Exists(exe), exe);
            (int run, string stdout) = RunNative(exe);
            Assert.Equal(0, run);
            Assert.Contains("dynamic=False", stdout, StringComparison.Ordinal);
            Assert.Contains("known=2", stdout, StringComparison.Ordinal);
            Assert.Contains("AotProbe: ok", stdout, StringComparison.Ordinal);
        }
        finally
        {
            if (Directory.Exists(output))
            {
                Directory.Delete(output, recursive: true);
            }
        }
    }

    private static (int Code, string Output) RunNative(string exe)
    {
        var start = new System.Diagnostics.ProcessStartInfo(exe)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        using var process = System.Diagnostics.Process.Start(start)!;
        string stdout = process.StandardOutput.ReadToEnd();
        string stderr = process.StandardError.ReadToEnd();
        process.WaitForExit();
        return (process.ExitCode, stdout + stderr);
    }
}
