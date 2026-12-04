using System.Reflection;

var failures = new List<string>();

void Expect(string name, bool ok)
{
    if (!ok)
    {
        failures.Add(name);
    }
}

var counter = new MutableCounter { Value = 1 };
var copy = counter;
copy.Value = 2;
Expect("struct-copy", counter.Value == 1 && copy.Value == 2);

var box = new ReadonlyProbe(1);
Expect("defensive-copy", box.ValueAfterCallingIncrement() == 1);

object boxed = 42;
Expect("box-unbox", boxed is int n && n == 42);

var left = new DemoPoint(1, 2);
var right = new DemoPoint(1, 2);
Expect("record-value", left == right && !ReferenceEquals(left, right));
Expect("record-with", left with { Y = 9 } == new DemoPoint(1, 9) && left.Y == 2);

Gate gate = new OpenGate(1);
string gateText = gate switch
{
    ShutGate => "shut",
    OpenGate open => "open:" + open.Percent.ToString(System.Globalization.CultureInfo.InvariantCulture),
};
Expect("closed", gateText == "open:1");

DemoResult result = new DemoOk("go");
string resultText = result switch
{
    DemoOk ok => ok.Text,
    DemoErr err => err.Message,
};
Expect("union", resultText == "go");

Expect("il-box", Contains(typeof(IlOps).GetMethod(nameof(IlOps.Box))!, 0x8C));
Expect("il-unbox", Contains(typeof(IlOps).GetMethod(nameof(IlOps.Unbox))!, 0xA5));
Expect("il-plain-callvirt", Contains(typeof(IlOps).GetMethod(nameof(IlOps.Plain))!, 0x6F));
Expect("il-plain-not-call", !Contains(typeof(IlOps).GetMethod(nameof(IlOps.Plain))!, 0x28));
Expect("il-sealed-callvirt", Contains(typeof(IlOps).GetMethod(nameof(IlOps.SealedVoice))!, 0x6F));
Expect("il-constrained", ContainsPair(typeof(IlOps).GetMethod(nameof(IlOps.Same))!, 0xFE, 0x16));

if (failures.Count > 0)
{
    foreach (string failure in failures)
    {
        Console.Error.WriteLine(failure);
    }

    return 1;
}

Console.WriteLine("TypeSystemDemo: ok");
return 0;

static bool Contains(MethodInfo? method, byte opcode)
{
    byte[]? bytes = method?.GetMethodBody()?.GetILAsByteArray();
    if (bytes is null)
    {
        return false;
    }

    foreach (byte item in bytes)
    {
        if (item == opcode)
        {
            return true;
        }
    }

    return false;
}

static bool ContainsPair(MethodInfo? method, byte first, byte second)
{
    byte[]? bytes = method?.GetMethodBody()?.GetILAsByteArray();
    if (bytes is null)
    {
        return false;
    }

    for (int i = 0; i < bytes.Length - 1; i++)
    {
        if (bytes[i] == first && bytes[i + 1] == second)
        {
            return true;
        }
    }

    return false;
}

struct MutableCounter
{
    public int Value;
    public void Increment() => Value++;
}

readonly struct ReadonlyProbe
{
    private readonly MutableCounter _counter;
    public ReadonlyProbe(int start) => _counter = new MutableCounter { Value = start };
    public int ValueAfterCallingIncrement()
    {
        _counter.Increment();
        return _counter.Value;
    }
}

sealed record DemoPoint(int X, int Y);
closed record class Gate;
sealed record ShutGate : Gate;
sealed record OpenGate(int Percent) : Gate;
readonly record struct DemoOk(string Text);
readonly record struct DemoErr(string Message);
union DemoResult(DemoOk, DemoErr);

static class IlOps
{
    public static object Box(int value) => value;
    public static int Unbox(object value) => (int)value;
    public static int Plain(SealedCounter counter) => counter.Read();
    public static string SealedVoice(Dog dog) => dog.Voice();
    public static bool Same<T>(T left, T right)
        where T : IEquatable<T> => left.Equals(right);
}

sealed class SealedCounter
{
    public int Value { get; init; } = 1;
    public int Read() => Value;
}

class Animal
{
    public virtual string Voice() => "animal";
}

sealed class Dog : Animal
{
    public override string Voice() => "dog";
}
