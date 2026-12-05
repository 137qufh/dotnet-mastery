namespace DotNetMastery.Chapter02;

public readonly record struct Success<T>(T Value);

public readonly record struct Failure(string Message);

public union Outcome<T>(Success<T>, Failure);

public static class Outcomes
{
    public static Outcome<T> Ok<T>(T value)
    {
        throw new NotImplementedException();
    }

    public static Outcome<T> Fail<T>(string message)
    {
        throw new NotImplementedException();
    }

    public static bool TryGet<T>(Outcome<T> outcome, out T? value)
    {
        throw new NotImplementedException();
    }

    public static string Describe<T>(Outcome<T> outcome)
    {
        throw new NotImplementedException();
    }

    public static Outcome<TResult> Map<T, TResult>(Outcome<T> outcome, Func<T, TResult> projector)
    {
        throw new NotImplementedException();
    }

    public static Outcome<TResult> Bind<T, TResult>(Outcome<T> outcome, Func<T, Outcome<TResult>> next)
    {
        throw new NotImplementedException();
    }

    public static TResult Match<T, TResult>(
        Outcome<T> outcome,
        Func<T, TResult> onSuccess,
        Func<string, TResult> onFailure)
    {
        throw new NotImplementedException();
    }

    public static Outcome<T> Ensure<T>(Outcome<T> outcome, Func<T, bool> predicate, string message)
    {
        throw new NotImplementedException();
    }
}
