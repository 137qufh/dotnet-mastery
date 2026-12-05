namespace DotNetMastery.Chapter05;

public sealed class TokenBucket
{
    private readonly int _capacity;
    private readonly TimeSpan _interval;
    private readonly TimeProvider _time;
    private readonly object _gate = new();
    private readonly Queue<Waiter> _waiters = new();
    private int _tokens;
    private DateTimeOffset _lastRefill;
    private bool _pumping;

    public TokenBucket(int capacity, TimeSpan refillInterval, TimeProvider timeProvider)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity));
        }

        if (refillInterval <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(refillInterval));
        }

        ArgumentNullException.ThrowIfNull(timeProvider);
        _capacity = capacity;
        _interval = refillInterval;
        _time = timeProvider;
        _tokens = capacity;
        _lastRefill = timeProvider.GetUtcNow();
    }

    public int ReadAvailable()
    {
        lock (_gate)
        {
            Refill();
            return _tokens;
        }
    }

    public ValueTask AcquireAsync(CancellationToken cancellationToken = default)
    {
        lock (_gate)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Refill();
            if (_tokens > 0 && _waiters.Count == 0)
            {
                _tokens--;
                return ValueTask.CompletedTask;
            }

            var waiter = new Waiter(this);
            if (cancellationToken.CanBeCanceled)
            {
                waiter.Registration = cancellationToken.Register(static state => ((Waiter)state!).Cancel(), waiter);
            }

            _waiters.Enqueue(waiter);
            Arm();
            return new ValueTask(waiter.Task);
        }
    }

    private void Refill()
    {
        DateTimeOffset now = _time.GetUtcNow();
        long elapsed = (now - _lastRefill).Ticks;
        long interval = _interval.Ticks;
        if (elapsed < interval)
        {
            return;
        }

        long gained = elapsed / interval;
        _tokens = (int)Math.Min(_capacity, _tokens + gained);
        _lastRefill = _lastRefill.AddTicks(gained * interval);
    }

    private void Arm()
    {
        Drain();
        if (_pumping || _waiters.Count == 0)
        {
            return;
        }

        TimeSpan delay = _interval - (_time.GetUtcNow() - _lastRefill);
        if (delay <= TimeSpan.Zero)
        {
            delay = _interval;
        }

        _pumping = true;
        _ = PumpAsync(delay);
    }

    private async Task PumpAsync(TimeSpan delay)
    {
        await Task.Delay(delay, _time).ConfigureAwait(false);
        lock (_gate)
        {
            _pumping = false;
            Refill();
            Arm();
        }
    }

    private void Drain()
    {
        while (_tokens > 0 && _waiters.Count > 0)
        {
            Waiter waiter = _waiters.Dequeue();
            if (waiter.TrySucceed())
            {
                _tokens--;
            }
        }
    }

    private void CancelWaiter(Waiter waiter)
    {
        lock (_gate)
        {
            int count = _waiters.Count;
            for (int i = 0; i < count; i++)
            {
                Waiter current = _waiters.Dequeue();
                if (!ReferenceEquals(current, waiter))
                {
                    _waiters.Enqueue(current);
                }
            }
        }

        waiter.TryCancel();
    }

    private sealed class Waiter
    {
        private readonly TokenBucket _owner;
        private readonly TaskCompletionSource _done = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Waiter(TokenBucket owner) => _owner = owner;

        public Task Task => _done.Task;

        public CancellationTokenRegistration Registration;

        public void Cancel() => _owner.CancelWaiter(this);

        public bool TrySucceed()
        {
            Registration.Dispose();
            return _done.TrySetResult();
        }

        public void TryCancel()
        {
            Registration.Dispose();
            _done.TrySetCanceled();
        }
    }
}
