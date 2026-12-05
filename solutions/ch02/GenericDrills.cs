namespace DotNetMastery.Chapter02;

public static class GenericDrills
{
    public static T Clamp<T>(T value, T low, T high)
        where T : IComparable<T>
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        if (low is null)
        {
            throw new ArgumentNullException(nameof(low));
        }

        if (high is null)
        {
            throw new ArgumentNullException(nameof(high));
        }

        if (low.CompareTo(high) > 0)
        {
            throw new ArgumentException("The low bound is above the high bound.", nameof(low));
        }

        if (value.CompareTo(low) < 0)
        {
            return low;
        }

        if (value.CompareTo(high) > 0)
        {
            return high;
        }

        return value;
    }

    public static bool AllEqual<T>(T[] values)
        where T : IEquatable<T>
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        if (values.Length == 0)
        {
            return true;
        }

        T first = values[0];
        if (first is null)
        {
            throw new ArgumentException("Null elements are not supported.", nameof(values));
        }

        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] is null)
            {
                throw new ArgumentException("Null elements are not supported.", nameof(values));
            }

            if (!first.Equals(values[i]))
            {
                return false;
            }
        }

        return true;
    }

    public static int CountGreater<T>(T[] values, T threshold)
        where T : IComparable<T>
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        if (threshold is null)
        {
            throw new ArgumentNullException(nameof(threshold));
        }

        int count = 0;
        for (int i = 0; i < values.Length; i++)
        {
            if (values[i] is null)
            {
                throw new ArgumentException("Null elements are not supported.", nameof(values));
            }

            if (values[i].CompareTo(threshold) > 0)
            {
                count++;
            }
        }

        return count;
    }
}
