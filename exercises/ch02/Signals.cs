namespace DotNetMastery.Chapter02;

public readonly record struct Halt;

public readonly record struct Go(int Speed);

public union Traffic(Halt, Go);

public closed record class SwitchState;

public sealed record OffState : SwitchState;

public sealed record OnState(int Level) : SwitchState;

public static class Signals
{
    public static string Describe(Traffic traffic)
    {
        throw new NotImplementedException();
    }

    public static string Describe(SwitchState state)
    {
        throw new NotImplementedException();
    }
}
