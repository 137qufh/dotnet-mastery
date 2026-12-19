namespace DotNetMastery.Chapter12;

public sealed class DrainGate
{
    private readonly object gate = new();

    private TaskCompletionSource idle = NewIdle();

    private int inFlight;

    public bool IsDraining { get; private set; }

    public int InFlight { get; private set; }

    public void BeginDrain()
    {
        lock (gate)
        {
            IsDraining = true;
            if (inFlight == 0)
            {
                idle.TrySetResult();
            }
        }
    }

    public bool TryEnter()
    {
        lock (gate)
        {
            if (IsDraining)
            {
                return false;
            }

            inFlight++;
            InFlight = inFlight;
            return true;
        }
    }

    public void Exit()
    {
        lock (gate)
        {
            if (inFlight == 0)
            {
                throw new InvalidOperationException("No request is in flight.");
            }

            inFlight--;
            InFlight = inFlight;
            if (IsDraining && inFlight == 0)
            {
                idle.TrySetResult();
            }
        }
    }

    public Task WaitForIdleAsync(CancellationToken cancellationToken)
    {
        Task wait;
        lock (gate)
        {
            if (inFlight == 0)
            {
                return Task.CompletedTask;
            }

            wait = idle.Task;
        }

        return wait.WaitAsync(cancellationToken);
    }

    private static TaskCompletionSource NewIdle()
    {
        return new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
