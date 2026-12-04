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
}
