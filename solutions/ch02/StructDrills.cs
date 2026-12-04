namespace DotNetMastery.Chapter02;

public struct Counter
{
    // A public field is the point: property getters on readonly receivers also copy.
#pragma warning disable CA1051
    public int Value;
#pragma warning restore CA1051

    public void Increment()
    {
        Value++;
    }
}

public readonly struct ReadonlyCounterBox
{
    private readonly Counter _counter;

    public ReadonlyCounterBox(int start)
    {
        _counter = new Counter { Value = start };
    }

    public int ValueAfterCallingIncrement()
    {
        // Counter is a mutable struct and this field is readonly, so the call
        // increments a defensive copy. The field stays at start.
        _counter.Increment();
        return _counter.Value;
    }
}
