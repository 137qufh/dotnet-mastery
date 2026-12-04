namespace DotNetMastery.Chapter02;

public readonly record struct Success<T>(T Value);

public readonly record struct Failure(string Message);

public union Outcome<T>(Success<T>, Failure);

public static class Outcomes
{
    public static Outcome<T> Ok<T>(T value)
    {
        return new Success<T>(value);
    }

    public static Outcome<T> Fail<T>(string message)
    {
        if (message is null)
        {
            throw new ArgumentNullException(nameof(message));
        }

        if (message.Trim().Length == 0)
        {
            throw new ArgumentException("Failure message is required.", nameof(message));
        }

        return new Failure(message);
    }

    public static bool TryGet<T>(Outcome<T> outcome, out T? value)
    {
        switch (outcome)
        {
            case Success<T> success:
                value = success.Value;
                return true;
            case Failure:
                value = default;
                return false;
            default:
                value = default;
                return false;
        }
    }

    public static string Describe<T>(Outcome<T> outcome)
    {
        return outcome switch
        {
            Success<T> success => "ok:" + success.Value,
            Failure failure => "err:" + failure.Message,
        };
    }
}
