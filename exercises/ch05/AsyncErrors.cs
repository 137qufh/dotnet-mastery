namespace DotNetMastery.Chapter05;

public static class AsyncErrors
{
    public static Task<IReadOnlyList<string>> MessagesAsync(IReadOnlyList<Task> tasks)
    {
        throw new NotImplementedException();
    }
}
