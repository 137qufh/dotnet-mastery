using System.Globalization;
using DotNetMastery.Chapter12;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;

var failures = new List<string>();
var logger = new ListLogger(LogLevel.Information);
JournalLog.WriteAdded(logger, 1, "ada");
Console.WriteLine("log=" + logger.Lines[^1]);
Expect("log", logger.Lines[^1].Contains("ada", StringComparison.Ordinal));

int holes = 0;
string quiet = JournalLog.FormatInterpolated("ship", () =>
{
    holes++;
    return "x";
});
Console.WriteLine("interpolated=" + quiet + " holes=" + holes.ToString(CultureInfo.InvariantCulture));
Expect("holes", holes == 1);

using (var metrics = new JournalMetrics())
{
    MetricSnapshot snapshot = MetricCapture.Read(metrics, () =>
    {
        metrics.Add();
        metrics.Add();
        metrics.RecordDuration(12);
        metrics.SetQueue(3);
    });
    Console.WriteLine("adds=" + snapshot.Adds.ToString(CultureInfo.InvariantCulture));
    Console.WriteLine("duration-sum=" + snapshot.DurationSum.ToString(CultureInfo.InvariantCulture));
    Console.WriteLine("queue=" + snapshot.Queue.ToString(CultureInfo.InvariantCulture));
    Expect("metrics", snapshot.Adds == 2 && snapshot.DurationSum == 12 && snapshot.Queue == 3);
}

var state = new ProbeState { Started = true, DatabaseReady = false };
HealthCheckResult ready = await new ReadyCheck(state).CheckHealthAsync(new HealthCheckContext());
HealthCheckResult live = await new LiveCheck().CheckHealthAsync(new HealthCheckContext());
Console.WriteLine("ready-db-down=" + ready.Status);
Console.WriteLine("live-db-down=" + live.Status);
Expect("health", ready.Status == HealthStatus.Unhealthy && live.Status == HealthStatus.Healthy);

SignalKind leak = DiagnosticCollector.Classify(
[
    new DiagnosticSample(10, 1, 20),
    new DiagnosticSample(20, 2, 20),
    new DiagnosticSample(30, 3, 20),
]);
Console.WriteLine("signal=" + leak);
Expect("signal", leak == SignalKind.MemoryLeak);

string dockerfile = await File.ReadAllTextAsync(FindDockerfile());
DockerfileReport report = DockerfileValidator.Validate(dockerfile);
Console.WriteLine("dockerfile-problems=" + report.Problems.Count.ToString(CultureInfo.InvariantCulture));
Expect("dockerfile", report.Problems.Count == 0 && report.NonRoot && report.Chiseled);

if (failures.Count > 0)
{
    foreach (string failure in failures)
    {
        Console.Error.WriteLine(failure);
    }

    return 1;
}

Console.WriteLine("DiagnosticsDemo: ok");
return 0;

void Expect(string name, bool ok)
{
    if (!ok)
    {
        failures.Add(name);
    }
}

static string FindDockerfile()
{
    DirectoryInfo? directory = new(AppContext.BaseDirectory);
    while (directory is not null)
    {
        string local = Path.Combine(directory.FullName, "container", "Dockerfile");
        if (File.Exists(local))
        {
            return local;
        }

        string nested = Path.Combine(directory.FullName, "chapters", "12-diagnostics-deploy", "container", "Dockerfile");
        if (File.Exists(nested))
        {
            return nested;
        }

        directory = directory.Parent;
    }

    throw new InvalidOperationException("Dockerfile was not found.");
}
