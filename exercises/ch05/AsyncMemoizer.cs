namespace DotNetMastery.Chapter05;

public sealed class AsyncMemoizer<TKey, TValue> where TKey : notnull
{
    public AsyncMemoizer(int capacity, Func<TKey, CancellationToken, Task<TValue>> factory)
    {
        throw new NotImplementedException();
    }

    public Task<TValue> GetAsync(TKey key, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
