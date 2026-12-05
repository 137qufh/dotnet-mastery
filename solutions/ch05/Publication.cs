namespace DotNetMastery.Chapter05;

public sealed class Publication
{
    private int _value;
    private volatile int _published;

    public void Publish(int value)
    {
        _value = value;
        _published = 1;
    }

    public bool TryRead(out int value)
    {
        if (_published == 0)
        {
            value = 0;
            return false;
        }

        value = _value;
        return true;
    }
}
