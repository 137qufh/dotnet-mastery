namespace DotNetMastery.Chapter01;

public static class CheckedOps
{
    // False on overflow, product is then 0.
    public static bool TryMultiplyChecked(int left, int right, out int product)
    {
        throw new NotImplementedException();
    }

    public static bool TrySubtractChecked(int left, int right, out int difference)
    {
        throw new NotImplementedException();
    }

    // int.MinValue cannot be negated.
    public static bool TryNegateChecked(int value, out int negated)
    {
        throw new NotImplementedException();
    }
}
