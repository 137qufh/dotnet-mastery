namespace DotNetMastery.Chapter01;

public static class Sequences
{
    public static int[] RotateLeft(int[] values, int offset)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        var copy = new int[values.Length];
        if (values.Length == 0)
        {
            return copy;
        }

        // `%` truncates toward zero, so a negative offset needs the positive residue.
        int shift = offset % values.Length;
        if (shift < 0)
        {
            shift += values.Length;
        }

        for (int i = 0; i < values.Length; i++)
        {
            copy[i] = values[(i + shift) % values.Length];
        }

        return copy;
    }

    public static int Sum(int[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        int sum = 0;
        for (int i = 0; i < values.Length; i++)
        {
            sum += values[i];
        }

        return sum;
    }
}
