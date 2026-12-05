namespace DotNetMastery.Chapter05;

public static class Atomics
{
    public static int Add(ref int location, int amount) => Interlocked.Add(ref location, amount);

    public static int CompareThenSwap(ref int location, int expected, int next) =>
        Interlocked.CompareExchange(ref location, next, expected);
}
