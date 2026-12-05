using System.Runtime.InteropServices;

namespace DotNetMastery.Chapter04;

[StructLayout(LayoutKind.Sequential)]
public struct SplitFields
{
#pragma warning disable CA1051 // Field order is the measurement.
    public byte A;
    public long B;
    public byte C;
#pragma warning restore CA1051
}

[StructLayout(LayoutKind.Sequential)]
public struct GroupedFields
{
#pragma warning disable CA1051
    public long B;
    public byte A;
    public byte C;
#pragma warning restore CA1051
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct PackedFields
{
#pragma warning disable CA1051
    public byte A;
    public long B;
    public byte C;
#pragma warning restore CA1051
}

public static class Layouts
{
    public static int SizeOfSplit()
    {
        return Marshal.SizeOf<SplitFields>();
    }

    public static int SizeOfGrouped()
    {
        return Marshal.SizeOf<GroupedFields>();
    }

    public static int SizeOfPacked()
    {
        return Marshal.SizeOf<PackedFields>();
    }

    public static long ReadSecond(in Pair pair)
    {
        return pair.Second;
    }
}

public struct Pair
{
    public Pair(long first, long second)
    {
        First = first;
        Second = second;
    }

    public long First { get; }

    public long Second { get; }
}
