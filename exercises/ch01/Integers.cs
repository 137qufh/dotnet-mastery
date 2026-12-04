namespace DotNetMastery.Chapter01;

public static class Integers
{
    // The C# integer operator. A variable divisor of 0 throws DivideByZeroException.
    // int.MinValue / -1 throws OverflowException.
    public static int DivideTruncating(int dividend, int divisor)
    {
        throw new NotImplementedException();
    }

    // Toward negative infinity. Returns false for divisor 0 and for int.MinValue / -1.
    // On false, quotient is 0.
    public static bool TryDivideFloor(int dividend, int divisor, out int quotient)
    {
        throw new NotImplementedException();
    }

    // False on overflow. On false, sum is 0.
    public static bool TryAddChecked(int left, int right, out int sum)
    {
        throw new NotImplementedException();
    }

    // At least one value. A null array and an empty array both throw ArgumentException.
    public static int Min(params int[] values)
    {
        throw new NotImplementedException();
    }
}
