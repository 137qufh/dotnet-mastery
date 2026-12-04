namespace DotNetMastery.Chapter01;

public static class Operators
{
    public static int ProductSum(int a, int b, int c)
    {
        // Multiplication binds tighter than addition, so this is a + (b * c).
        return a + b * c;
    }

    public static int ShiftThen(int value, int shiftBase, int added)
    {
        // Addition binds tighter than <<. The shift count is then masked to 5 bits for int.
        return value << shiftBase + added;
    }

    public static int AverageTruncating(int a, int b)
    {
        // Promoting first keeps int.MaxValue + int.MaxValue from wrapping before the division.
        long sum = (long)a + b;
        return (int)(sum / 2);
    }

    public static int Remainder(int dividend, int divisor)
    {
        return dividend % divisor;
    }
}
