using System.Numerics;

namespace DotNetMastery.Chapter02;

public static class NumberStats
{
    public static T Sum<T>(T[] values)
        where T : INumber<T>
    {
        Require(values);
        T sum = T.Zero;
        checked
        {
            for (int i = 0; i < values.Length; i++)
            {
                // INumber<T> uses the checked operator inside checked.
                sum += values[i];
            }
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

    public static T Median<T>(T[] values)
        where T : INumber<T>
    {
        Require(values);
        T[] ordered = new T[values.Length];
        Array.Copy(values, ordered, values.Length);
        Array.Sort(ordered);
        int middle = ordered.Length / 2;
        if (ordered.Length % 2 == 1)
        {
            return ordered[middle];
        }

        checked
        {
            // Even counts average the two central values with T's own division.
            return (ordered[middle - 1] + ordered[middle]) / T.CreateChecked(2);
        }
    }

    public static T PopulationVariance<T>(T[] values)
        where T : INumber<T>
    {
        T mean = MeanTruncating(values);
        T squares = T.Zero;
        checked
        {
            for (int i = 0; i < values.Length; i++)
            {
                T diff = values[i] - mean;
                squares += diff * diff;
            }

            // Population variance divides by n, not n - 1. Integral T truncates.
            return squares / T.CreateChecked(values.Length);
        }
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
