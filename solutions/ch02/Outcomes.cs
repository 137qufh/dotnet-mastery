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

    public static Outcome<TResult> Map<T, TResult>(Outcome<T> outcome, Func<T, TResult> projector)
    {
        if (projector is null)
        {
            throw new ArgumentNullException(nameof(projector));
        }

        switch (outcome)
        {
            case Success<T> success:
                return new Success<TResult>(projector(success.Value));
            case Failure failure:
                return new Failure(failure.Message);
            default:
                throw new InvalidOperationException("Unknown outcome.");
        }
    }

    public static Outcome<TResult> Bind<T, TResult>(Outcome<T> outcome, Func<T, Outcome<TResult>> next)
    {
        if (next is null)
        {
            throw new ArgumentNullException(nameof(next));
        }

        switch (outcome)
        {
            case Success<T> success:
                return next(success.Value);
            case Failure failure:
                return new Failure(failure.Message);
            default:
                throw new InvalidOperationException("Unknown outcome.");
        }
    }

    public static TResult Match<T, TResult>(
        Outcome<T> outcome,
        Func<T, TResult> onSuccess,
        Func<string, TResult> onFailure)
    {
        if (onSuccess is null)
        {
            throw new ArgumentNullException(nameof(onSuccess));
        }

        if (onFailure is null)
        {
            throw new ArgumentNullException(nameof(onFailure));
        }

        switch (outcome)
        {
            case Success<T> success:
                return onSuccess(success.Value);
            case Failure failure:
                return onFailure(failure.Message);
            default:
                throw new InvalidOperationException("Unknown outcome.");
        }
    }

    public static Outcome<T> Ensure<T>(Outcome<T> outcome, Func<T, bool> predicate, string message)
    {
        if (predicate is null)
        {
            throw new ArgumentNullException(nameof(predicate));
        }

        if (message is null)
        {
            throw new ArgumentNullException(nameof(message));
        }

        if (message.Trim().Length == 0)
        {
            throw new ArgumentException("Failure message is required.", nameof(message));
        }

        switch (outcome)
        {
            case Success<T> success:
                return predicate(success.Value) ? outcome : new Failure(message);
            case Failure:
                return outcome;
            default:
                throw new InvalidOperationException("Unknown outcome.");
        }
    }
}
