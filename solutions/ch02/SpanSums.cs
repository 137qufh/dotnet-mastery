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

    public static int CountNegative(ReadOnlySpan<int> values)
    {
        int count = 0;
        for (int i = 0; i < values.Length; i++)
        {
            if (values[i] < 0)
            {
                count++;
            }
        }

        return count;
    }

    public static int IndexOf(ReadOnlySpan<int> values, int needle)
    {
        for (int i = 0; i < values.Length; i++)
        {
            if (values[i] == needle)
            {
                return i;
            }
        }

        return -1;
    }
}
