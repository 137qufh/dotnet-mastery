namespace DotNetMastery.Chapter01;

public static class Calls
{
    // Empty params sum to 0. A null array throws ArgumentNullException. Overflow wraps.
    public static int Sum(params int[] values)
    {
        throw new NotImplementedException();
    }

    // count 0 is empty. Negative throws ArgumentOutOfRangeException.
    public static string Repeat(char symbol, int count)
    {
        throw new NotImplementedException();
    }

    public static void Swap(ref int left, ref int right)
    {
        throw new NotImplementedException();
    }

    // Invariant digits only, no sign and no whitespace. Value must be > 0. Otherwise false and value 0.
    public static bool TryParsePositive(string text, out int value)
    {
        throw new NotImplementedException();
    }
}
