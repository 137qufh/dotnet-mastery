using System.Runtime.CompilerServices;

namespace DotNetMastery.Chapter07;

public class OpenOp : ICompute
{
    public virtual int Compute(int value)
    {
        throw new NotImplementedException();
    }
}

public sealed class SealedOp : OpenOp
{
    public override int Compute(int value)
    {
        throw new NotImplementedException();
    }
}

public static class IlSamples
{
    public static int Add(int left, int right)
    {
        throw new NotImplementedException();
    }

    public static int CheckedAdd(int left, int right)
    {
        throw new NotImplementedException();
    }

    public static object Box(int value)
    {
        throw new NotImplementedException();
    }

    public static int Max(int left, int right)
    {
        throw new NotImplementedException();
    }

    public static int CallStatic(int value)
    {
        throw new NotImplementedException();
    }

    public static int CallVirtual(OpenOp op)
    {
        throw new NotImplementedException();
    }

    public static int CallSealed(SealedOp op)
    {
        throw new NotImplementedException();
    }

    public static string Concat(string left, string right)
    {
        throw new NotImplementedException();
    }

    public static int ArrayGet(int[] values, int index)
    {
        throw new NotImplementedException();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int InlinedAdd(int left, int right)
    {
        throw new NotImplementedException();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int NoInlineAdd(int left, int right)
    {
        throw new NotImplementedException();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int RepeatInlined(int count)
    {
        throw new NotImplementedException();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int RepeatNoInline(int count)
    {
        throw new NotImplementedException();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int RepeatSealed(SealedOp op, int count)
    {
        throw new NotImplementedException();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int RepeatInterface(ICompute op, int count)
    {
        throw new NotImplementedException();
    }
}

public interface ICompute
{
    int Compute(int value);
}
