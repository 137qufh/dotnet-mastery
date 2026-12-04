namespace DotNetMastery.Chapter01;

public static class Integers
{
    public static int DivideTruncating(int dividend, int divisor)
    {
        // Parameters, not constants: a constant 1/0 is CS0020 and never reaches this method.
        // The two traps below are raised by the division instruction itself.
        return dividend / divisor;
    }

    public static bool TryDivideFloor(int dividend, int divisor, out int quotient)
    {
        if (divisor == 0 || (dividend == int.MinValue && divisor == -1))
        {
            quotient = 0;
            return false;
        }

        // C# integer division truncates toward zero. Floor is toward negative infinity,
        // so a non-zero remainder whose operands have different signs must step one further down.
        int truncated = dividend / divisor;
        int remainder = dividend % divisor;
        if (remainder != 0 && (dividend < 0) != (divisor < 0))
        {
            truncated--;
        }

        quotient = truncated;
        return true;
    }

    public static bool TryAddChecked(int left, int right, out int sum)
    {
        try
        {
            checked
            {
                sum = left + right;
            }

            return true;
        }
        catch (OverflowException)
        {
            sum = 0;
            return false;
        }
    }

    public static int Min(params int[] values)
    {
        if (values is null || values.Length == 0)
        {
            throw new ArgumentException("At least one value is required.", nameof(values));
        }

        int min = values[0];
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] < min)
            {
                min = values[i];
            }
        }

        return min;
    }
}
