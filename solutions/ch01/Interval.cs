namespace DotNetMastery.Chapter01;

public sealed class Interval
{
    public Interval(int start, int end)
    {
        if (end < start)
        {
            throw new ArgumentException("End is before start.", nameof(end));
        }

        Start = start;
        End = end;
        // Inclusive. The full int domain is 2^32 values, which still fits in long.
        Count = (long)end - start + 1;
    }

    public int Start { get; }

    public int End { get; }

    public long Count { get; }

    public bool Contains(int value)
    {
        return value >= Start && value <= End;
    }
}
