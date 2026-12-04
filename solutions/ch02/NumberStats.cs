using System.Numerics;

namespace DotNetMastery.Chapter02;

public static class NumberStats
{
    public static T Sum<T>(T[] values)
        where T : INumber<T>
    {
        Require(values);
        T sum = T.Zero;
        for (int i = 0; i < values.Length; i++)
        {
            sum += values[i];
        }

        return sum;
    }

    public static T Min<T>(T[] values)
        where T : INumber<T>
    {
        Require(values);
        T min = values[0];
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] < min)
            {
                min = values[i];
            }
        }

        return min;
    }

    public static T Max<T>(T[] values)
        where T : INumber<T>
    {
        Require(values);
        T max = values[0];
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] > max)
            {
                max = values[i];
            }
        }

        return max;
    }

    public static T MeanTruncating<T>(T[] values)
        where T : INumber<T>
    {
        T sum = Sum(values);
        return sum / T.CreateChecked(values.Length);
    }

    private static void Require<T>(T[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        if (values.Length == 0)
        {
            throw new ArgumentException("At least one value is required.", nameof(values));
        }
    }
}
