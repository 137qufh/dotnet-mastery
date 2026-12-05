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
        throw new NotImplementedException();
    }

    public static int SizeOfGrouped()
    {
        throw new NotImplementedException();
    }

    public static int SizeOfPacked()
    {
        throw new NotImplementedException();
    }

    public static long ReadSecond(in Pair pair)
    {
        throw new NotImplementedException();
    }
}

public struct Pair
{
    public Pair(long first, long second)
    {
        throw new NotImplementedException();
    }

    public long First { get; }

    public long Second { get; }
}
