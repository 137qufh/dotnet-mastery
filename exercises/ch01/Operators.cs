namespace DotNetMastery.Chapter01;

public static class Operators
{
    // a + b * c, using language precedence. Do not add parentheses that change it.
    public static int ProductSum(int a, int b, int c)
    {
        throw new NotImplementedException();
    }

    // The expression value << shiftBase + added. Addition binds tighter than shift.
    public static int ShiftThen(int value, int shiftBase, int added)
    {
        throw new NotImplementedException();
    }

    // Truncating average of two ints. Must not overflow when both are int.MaxValue or both are int.MinValue.
    public static int AverageTruncating(int a, int b)
    {
        throw new NotImplementedException();
    }

    // C# remainder. divisor 0 throws DivideByZeroException.
    public static int Remainder(int dividend, int divisor)
    {
        throw new NotImplementedException();
    }
}
