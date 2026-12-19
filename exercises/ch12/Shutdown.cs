namespace DotNetMastery.Chapter12;

public sealed class DrainGate
{
    public bool IsDraining { get; private set; }

    public int InFlight { get; private set; }

    public void BeginDrain()
    {
        throw new NotImplementedException();
    }

    public bool TryEnter()
    {
        throw new NotImplementedException();
    }

    public void Exit()
    {
        throw new NotImplementedException();
    }

    public Task WaitForIdleAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private static TaskCompletionSource NewIdle()
    {
        throw new NotImplementedException();
    }
}
