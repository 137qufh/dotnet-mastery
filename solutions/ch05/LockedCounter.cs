namespace DotNetMastery.Chapter05;

public sealed class LockedCounter
{
    private readonly Lock _lock = new();
    private int _value;

    public void Add(int amount)
    {
        lock (_lock)
        {
            checked
            {
                _value += amount;
            }
        }
    }

    public int Read()
    {
        lock (_lock)
        {
            return _value;
        }
    }
}
