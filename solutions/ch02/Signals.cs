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
        return traffic switch
        {
            Halt => "stop",
            Go go => "go:" + go.Speed.ToString(System.Globalization.CultureInfo.InvariantCulture),
        };
    }

    public static string Describe(SwitchState state)
    {
        if (state is null)
        {
            throw new ArgumentNullException(nameof(state));
        }

        return state switch
        {
            OffState => "off",
            OnState on => "on:" + on.Level.ToString(System.Globalization.CultureInfo.InvariantCulture),
        };
    }
}
