namespace DotNetMastery.Chapter01;

public sealed class Interval
{
    public Interval(int start, int end)
    {
        throw new NotImplementedException();
    }

    public int Start { get; }

    public int End { get; }

    // Inclusive count of integers from Start through End. Fits in long even at the full int range.
    public long Count { get; }

    public bool Contains(int value)
    {
        throw new NotImplementedException();
    }
}
