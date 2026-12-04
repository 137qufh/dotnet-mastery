namespace DotNetMastery.Chapter01;

public static class CheckedOps
{
    public static bool TryMultiplyChecked(int left, int right, out int product)
    {
        try
        {
            checked
            {
                product = left * right;
            }

            return true;
        }
        catch (OverflowException)
        {
            product = 0;
            return false;
        }
    }

    public static bool TrySubtractChecked(int left, int right, out int difference)
    {
        try
        {
            checked
            {
                difference = left - right;
            }

            return true;
        }
        catch (OverflowException)
        {
            difference = 0;
            return false;
        }
    }

    public static bool TryNegateChecked(int value, out int negated)
    {
        try
        {
            checked
            {
                negated = -value;
            }

            return true;
        }
        catch (OverflowException)
        {
            negated = 0;
            return false;
        }
    }
}
