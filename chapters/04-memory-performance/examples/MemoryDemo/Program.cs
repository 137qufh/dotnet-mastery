using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

var failures = new List<string>();

void Expect(string name, bool ok)
{
    if (!ok)
    {
        failures.Add(name);
    }
}

Expect("small-bytes", GC.GetGeneration(new byte[84_975]) == 0);
Expect("large-bytes", GC.GetGeneration(new byte[84_976]) == 2);
Expect("small-string", GC.GetGeneration(new string('x', 42_485)) == 0);
Expect("large-string", GC.GetGeneration(new string('x', 42_486)) == 2);
Expect("ordinary", GC.GetGeneration(new byte[64]) == 0);
Expect("pinned", GC.GetGeneration(GC.AllocateArray<byte>(64, pinned: true)) == 2);
Expect("slots", GC.GetGCMemoryInfo().GenerationInfo.Length == 5);

int value = 42;
long beforeInterp = GC.GetAllocatedBytesForCurrentThread();
string interpolated = $"v={value}";
long afterInterp = GC.GetAllocatedBytesForCurrentThread();
Span<char> buffer = stackalloc char[8];
value.TryFormat(buffer, out int written, provider: System.Globalization.CultureInfo.InvariantCulture);
long afterFormat = GC.GetAllocatedBytesForCurrentThread();
Expect("interp-alloc", afterInterp - beforeInterp > 0 && interpolated == "v=42");
Expect("format-no-alloc", afterFormat - afterInterp == 0 && buffer[..written].ToString() == "42");

Expect("split", Marshal.SizeOf<Split>() == 24);
Expect("grouped", Marshal.SizeOf<Grouped>() == 16);
Expect("packed", Marshal.SizeOf<Packed>() == 10);

byte[] il = typeof(Reads).GetMethod(nameof(Reads.Second))!.GetMethodBody()!.GetILAsByteArray()!;
Expect("ldfld", il.Contains((byte)0x7B));

Span<int> numbers = stackalloc int[4] { 1, 2, 3, 4 };
long spanBefore = GC.GetAllocatedBytesForCurrentThread();
int sum = 0;
for (int i = 0; i < numbers.Length; i++)
{
    sum += numbers[i];
}

Expect("span", sum == 10 && GC.GetAllocatedBytesForCurrentThread() == spanBefore);

WeakReference<Holder> weak = MakeWeak();
Expect("weak-before", weak.TryGetTarget(out _));
GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
GC.WaitForPendingFinalizers();
GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
Expect("weak-after", !weak.TryGetTarget(out _));

if (failures.Count > 0)
{
    foreach (string failure in failures)
    {
        Console.Error.WriteLine(failure);
    }

    return 1;
}

Console.WriteLine("server=" + System.Runtime.GCSettings.IsServerGC);
Console.WriteLine("latency=" + System.Runtime.GCSettings.LatencyMode);
Console.WriteLine("MemoryDemo: ok");
return 0;

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference<Holder> MakeWeak()
{
    var holder = new Holder();
    return new WeakReference<Holder>(holder);
}

static class Reads
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static long Second(in Pair value) => value.Second;
}

#pragma warning disable CS0649
struct Pair
{
    public long First;
    public long Second;
}
#pragma warning restore CS0649

[StructLayout(LayoutKind.Sequential)]
struct Split
{
    public byte A;
    public long B;
    public byte C;
}

[StructLayout(LayoutKind.Sequential)]
struct Grouped
{
    public long B;
    public byte A;
    public byte C;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
struct Packed
{
    public byte A;
    public long B;
    public byte C;
}

sealed class Holder;
