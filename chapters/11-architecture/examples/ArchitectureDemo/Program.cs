using System.Globalization;
using DotNetMastery.Chapter11.Domain;
using DotNetMastery.Chapter11.Flags;
using DotNetMastery.Chapter11.Resilience;
using DotNetMastery.Chapter11.Telemetry;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Time.Testing;

var failures = new List<string>();
var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 12, 8, 0, 0, TimeSpan.Zero));
var gate = new JournalBreaker(time, new BreakerSettings());

async Task<string> Once(bool fail)
{
    try
    {
        await gate.ExecuteAsync<int>(_ => fail ? throw new InvalidOperationException("down") : Task.FromResult(1), CancellationToken.None);
        return "ok";
    }
    catch (Exception ex)
    {
        return ex.GetType().Name;
    }
}

for (int i = 1; i <= 4; i++)
{
    string label = await Once(true);
    Console.WriteLine($"fail{i}={label}");
    Expect("fail" + i, label == "InvalidOperationException");
}

string open = await Once(false);
Console.WriteLine("open=" + open);
Expect("open", open == "CircuitOpenException");
time.Advance(TimeSpan.FromSeconds(4));
string early = await Once(false);
Console.WriteLine("after-4s=" + early);
Expect("after-4s", early == "CircuitOpenException");
time.Advance(TimeSpan.FromSeconds(1));
string half = await Once(false);
Console.WriteLine("half-open=" + half);
Expect("half-open", half == "ok");

string retry = string.Create(CultureInfo.InvariantCulture, $"{RetrySchedule.Exponential(TimeSpan.FromMilliseconds(200), 0).TotalMilliseconds:0},{RetrySchedule.Exponential(TimeSpan.FromMilliseconds(200), 1).TotalMilliseconds:0},{RetrySchedule.Exponential(TimeSpan.FromMilliseconds(200), 2).TotalMilliseconds:0}");
Console.WriteLine("retry-ms=" + retry);
Expect("retry", RetrySchedule.Exponential(TimeSpan.FromMilliseconds(200), 2) == TimeSpan.FromMilliseconds(800));

IReadOnlyList<SpanLink> links = TraceHop.Hop();
SpanLink server = links.Single(link => link.Name == "http.server");
SpanLink client = links.Single(link => link.Name == "http.client");
SpanLink message = links.Single(link => link.Name == "message.handle");
bool linked = server.Parent == client.Id && message.Parent == server.Id && server.Trace == message.Trace;
Console.WriteLine("trace-parent-ok=" + linked.ToString().ToLowerInvariant());
Expect("trace", linked);

IConfiguration configuration = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?> { ["Features:Cache"] = "true" })
    .Build();
bool cache = FeatureGate.Enabled(configuration, "Cache");
bool missing = FeatureGate.Enabled(configuration, "Imports");
Console.WriteLine("flag-cache=" + cache.ToString().ToLowerInvariant());
Console.WriteLine("flag-missing=" + missing.ToString().ToLowerInvariant());
Expect("flags", cache && !missing);

Result<JournalEntry> created = JournalEntry.Create(1, "ada", "ship");
Console.WriteLine("entry=" + created.Value!.Title + " events=" + created.Value.DomainEvents.Count);
Expect("entry", created.IsSuccess && created.Value.DomainEvents.Count == 1);

if (failures.Count > 0)
{
    foreach (string failure in failures)
    {
        Console.Error.WriteLine(failure);
    }

    return 1;
}

Console.WriteLine("ArchitectureDemo: ok");
return 0;

void Expect(string name, bool ok)
{
    if (!ok)
    {
        failures.Add(name);
    }
}
