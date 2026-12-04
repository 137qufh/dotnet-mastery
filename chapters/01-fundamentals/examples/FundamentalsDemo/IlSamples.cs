namespace DotNetMastery.Examples.Fundamentals;

internal static class IlSamples
{
    public static int AddUnchecked(int left, int right)
    {
        return left + right;
    }

    public static int AddChecked(int left, int right)
    {
        checked
        {
            return left + right;
        }
    }

    public static void Rethrow()
    {
        try
        {
            throw new InvalidOperationException("boom");
        }
        catch (InvalidOperationException)
        {
            throw;
        }
    }

    public static void ThrowEx()
    {
        try
        {
            throw new InvalidOperationException("boom");
        }
        catch (InvalidOperationException ex)
        {
#pragma warning disable CA2200
            throw ex;
#pragma warning restore CA2200
        }
    }
}
