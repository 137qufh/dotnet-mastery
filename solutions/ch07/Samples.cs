using System.Runtime.CompilerServices;

namespace DotNetMastery.Chapter07;

public class OpenOp : ICompute
{
    public virtual int Compute(int value) => value + 1;
}

public sealed class SealedOp : OpenOp
{
    public override int Compute(int value) => value + 1;
}

public static class IlSamples
{
    public static int Add(int left, int right) => left + right;

    public static int CheckedAdd(int left, int right) => checked(left + right);

    public static object Box(int value) => value;

    public static int Max(int left, int right) => left > right ? left : right;

    public static int CallStatic(int value) => Add(value, 1);

    public static int CallVirtual(OpenOp op) => op.Compute(1);

    public static int CallSealed(SealedOp op) => op.Compute(1);

    public static string Concat(string left, string right) => string.Concat(left, right);

    public static int ArrayGet(int[] values, int index) => values[index];

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int InlinedAdd(int left, int right) => left + right;

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int NoInlineAdd(int left, int right) => left + right;

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int RepeatInlined(int count)
    {
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        int sum = 0;
        for (int i = 0; i < count; i++)
        {
            sum = InlinedAdd(sum, 1);
        }

        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int RepeatNoInline(int count)
    {
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        int sum = 0;
        for (int i = 0; i < count; i++)
        {
            sum = NoInlineAdd(sum, 1);
        }

        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int RepeatSealed(SealedOp op, int count)
    {
        ArgumentNullException.ThrowIfNull(op);
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        int sum = 0;
        for (int i = 0; i < count; i++)
        {
            sum = op.Compute(sum);
        }

        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int RepeatInterface(ICompute op, int count)
    {
        ArgumentNullException.ThrowIfNull(op);
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        int sum = 0;
        for (int i = 0; i < count; i++)
        {
            sum = op.Compute(sum);
        }

        return sum;
    }
}

public interface ICompute
{
    int Compute(int value);
}
