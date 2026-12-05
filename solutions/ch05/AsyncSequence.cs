namespace DotNetMastery.Chapter05;

public static class AsyncSequence
{
    public static Task RunAsync(IList<string> log, Task firstPause, Task secondPause)
    {
        ArgumentNullException.ThrowIfNull(log);
        ArgumentNullException.ThrowIfNull(firstPause);
        ArgumentNullException.ThrowIfNull(secondPause);
        return RunCoreAsync(log, firstPause, secondPause);
    }

    private static async Task RunCoreAsync(IList<string> log, Task firstPause, Task secondPause)
    {
        log.Add("start");
        await firstPause.ConfigureAwait(false);
        log.Add("middle");
        await secondPause.ConfigureAwait(false);
        log.Add("end");
    }
}
