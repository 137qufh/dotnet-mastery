namespace DotNetMastery.Chapter05;

public sealed class CompletedCache<T>
{
    private readonly T _value;

    public CompletedCache(T value) => _value = value;

    public ValueTask<T> ReadAsync() => new(_value);
}
