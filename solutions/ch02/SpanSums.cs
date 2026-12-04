namespace DotNetMastery.Chapter02;

public static class SpanSums
{
    public static int Sum(ReadOnlySpan<int> values)
    {
        int sum = 0;
        for (int i = 0; i < values.Length; i++)
        {
            sum += values[i];
        }

        return sum;
    }
}
