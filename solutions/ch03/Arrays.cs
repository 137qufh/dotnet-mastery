namespace DotNetMastery.Chapter03;

public static class Arrays
{
    public static int[] CopyRange(int[] source, int start, int count)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        if (start < 0 || count < 0 || start > source.Length - count)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        var copy = new int[count];
        Array.Copy(source, start, copy, 0, count);
        return copy;
    }

    public static int[] ReverseCopy(int[] source)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        var copy = new int[source.Length];
        for (int i = 0; i < source.Length; i++)
        {
            copy[i] = source[source.Length - 1 - i];
        }

        return copy;
    }

    public static int CountInRange(int[] source, int min, int maxInclusive)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        if (min > maxInclusive)
        {
            throw new ArgumentOutOfRangeException(nameof(maxInclusive));
        }

        int count = 0;
        for (int i = 0; i < source.Length; i++)
        {
            if (source[i] >= min && source[i] <= maxInclusive)
            {
                count++;
            }
        }

        return count;
    }

    public static int[] RotateLeft(int[] source, int offset)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        var copy = new int[source.Length];
        if (source.Length == 0)
        {
            return copy;
        }

        int shift = offset % source.Length;
        if (shift < 0)
        {
            shift += source.Length;
        }

        for (int i = 0; i < source.Length; i++)
        {
            copy[i] = source[(i + shift) % source.Length];
        }

        return copy;
    }

    public static int[] Flatten(int[][] rows)
    {
        if (rows is null)
        {
            throw new ArgumentNullException(nameof(rows));
        }

        int total = 0;
        for (int i = 0; i < rows.Length; i++)
        {
            if (rows[i] is null)
            {
                throw new ArgumentException("Rows cannot contain null.", nameof(rows));
            }

            total += rows[i].Length;
        }

        var flat = new int[total];
        int cursor = 0;
        for (int i = 0; i < rows.Length; i++)
        {
            Array.Copy(rows[i], 0, flat, cursor, rows[i].Length);
            cursor += rows[i].Length;
        }

        return flat;
    }

    public static int LastIndexOf(int[] source, int value)
    {
        if (source is null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        for (int i = source.Length - 1; i >= 0; i--)
        {
            if (source[i] == value)
            {
                return i;
            }
        }

        return -1;
    }
}
