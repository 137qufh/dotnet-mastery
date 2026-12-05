namespace DotNetMastery.Chapter04;

public static class StackAlloc
{
    public const int MaxCount = 128;

    public static int SumFirst(int count)
    {
        if ((uint)count > MaxCount)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        Span<int> buffer = stackalloc int[MaxCount];
        int sum = 0;
        for (int i = 0; i < count; i++)
        {
            buffer[i] = i + 1;
            sum += buffer[i];
        }

        return sum;
    }
}
