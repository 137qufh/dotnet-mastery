using DotNetMastery.Chapter08;

var failures = new List<string>();

void Expect(string name, bool ok)
{
    if (!ok)
    {
        failures.Add(name);
    }
}

Interval[] merged = IntervalMerge.Merge([new Interval(1, 2), new Interval(3, 4)]);
string mergedText = string.Join(",", merged.Select(item => item.Start + ".." + item.End));
Console.WriteLine("merged=" + mergedText);
Expect("merged", mergedText == "1..4");

DateOnly? busy = BusyDay.Earliest([new DateOnly(2026, 12, 6), new DateOnly(2026, 12, 5)]);
Console.WriteLine("busy=" + busy?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
Expect("busy", busy == new DateOnly(2026, 12, 5));

var random = new Random(1);
int first = Dice.Roll(random, 6);
int second = Dice.Roll(random, 6);
var again = new Random(1);
int replayFirst = Dice.Roll(again, 6);
int replaySecond = Dice.Roll(again, 6);
Console.WriteLine($"roll={first},{second}");
Expect("roll", first == replayFirst && second == replaySecond && first is >= 1 and <= 6 && second is >= 1 and <= 6);

var gate = new DueGate(new FixedTime(new DateTimeOffset(2026, 12, 5, 12, 0, 0, TimeSpan.Zero)));
bool due = gate.IsDue(new DateTimeOffset(2026, 12, 5, 11, 0, 0, TimeSpan.Zero));
bool waiting = gate.IsDue(new DateTimeOffset(2026, 12, 5, 13, 0, 0, TimeSpan.Zero));
Console.WriteLine($"due={due} waiting={waiting}");
Expect("due", due && !waiting);

Console.WriteLine("band=" + Grade.Band(90) + "/" + Grade.Band(59));
Expect("band", Grade.Band(90) == "A" && Grade.Band(59) == "F");

if (failures.Count > 0)
{
    foreach (string failure in failures)
    {
        Console.Error.WriteLine(failure);
    }

    return 1;
}

Console.WriteLine("TestDemo: ok");
return 0;

sealed class FixedTime : TimeProvider
{
    private readonly DateTimeOffset _now;

    public FixedTime(DateTimeOffset now) => _now = now;

    public override DateTimeOffset GetUtcNow() => _now;
}
