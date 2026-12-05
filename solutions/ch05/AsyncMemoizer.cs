namespace DotNetMastery.Chapter05;

public sealed class AsyncMemoizer<TKey, TValue> where TKey : notnull
{
    private readonly int _capacity;
    private readonly Func<TKey, CancellationToken, Task<TValue>> _factory;
    private readonly Dictionary<TKey, Entry> _entries;
    private readonly LinkedList<TKey> _recent = new();
    private readonly object _gate = new();

    public AsyncMemoizer(int capacity, Func<TKey, CancellationToken, Task<TValue>> factory)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity));
        }

        ArgumentNullException.ThrowIfNull(factory);
        _capacity = capacity;
        _factory = factory;
        _entries = new Dictionary<TKey, Entry>(capacity);
    }

    public Task<TValue> GetAsync(TKey key, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(key!);
        lock (_gate)
        {
            if (_entries.TryGetValue(key, out Entry? existing))
            {
                if (existing.Succeeded)
                {
                    Touch(existing);
                    return existing.Shared!;
                }

                if (!existing.Finished)
                {
                    existing.Waiters++;
                    return Attach(existing, cancellationToken);
                }

                Remove(key, existing);
            }

            if (_entries.Count >= _capacity && !TryEvict())
            {
                throw new InvalidOperationException("The memoizer is full of in-flight calls.");
            }

            var created = new Entry();
            created.Cancellation = new CancellationTokenSource();
            created.Waiters = 1;
            _entries.Add(key, created);
            created.Shared = RunAsync(key, created);
            return Attach(created, cancellationToken);
        }
    }

    private async Task<TValue> RunAsync(TKey key, Entry entry)
    {
        try
        {
            TValue value = await _factory(key, entry.Cancellation!.Token).ConfigureAwait(false);
            lock (_gate)
            {
                entry.Finished = true;
                entry.Succeeded = true;
                entry.Node = _recent.AddFirst(key);
                entry.Cancellation.Dispose();
                entry.Cancellation = null;
            }

            return value;
        }
        catch
        {
            lock (_gate)
            {
                entry.Finished = true;
                entry.Succeeded = false;
                Remove(key, entry);
            }

            throw;
        }
    }

    private Task<TValue> Attach(Entry entry, CancellationToken cancellationToken)
    {
        Task<TValue> shared = entry.Shared!;
        if (!cancellationToken.CanBeCanceled)
        {
            return shared;
        }

        if (cancellationToken.IsCancellationRequested)
        {
            Detach(entry);
            return Task.FromCanceled<TValue>(cancellationToken);
        }

        var result = new TaskCompletionSource<TValue>(TaskCreationOptions.RunContinuationsAsynchronously);
        CancellationTokenRegistration registration = cancellationToken.Register(() =>
        {
            lock (_gate)
            {
                Detach(entry);
            }

            result.TrySetCanceled(cancellationToken);
        });
        _ = shared.ContinueWith(
            completed =>
            {
                registration.Dispose();
                if (completed.IsCompletedSuccessfully)
                {
                    result.TrySetResult(completed.Result);
                }
                else if (completed.IsCanceled)
                {
                    result.TrySetCanceled();
                }
                else
                {
                    result.TrySetException(completed.Exception!.InnerExceptions);
                }
            },
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);
        return result.Task;
    }

    private static void Detach(Entry entry)
    {
        entry.Waiters--;
        if (entry.Waiters <= 0 && !entry.Finished)
        {
            entry.Cancellation?.Cancel();
        }
    }

    private void Touch(Entry entry)
    {
        if (entry.Node is null)
        {
            return;
        }

        _recent.Remove(entry.Node);
        _recent.AddFirst(entry.Node);
    }

    private bool TryEvict()
    {
        LinkedListNode<TKey>? node = _recent.Last;
        if (node is null)
        {
            return false;
        }

        if (_entries.TryGetValue(node.Value, out Entry? entry))
        {
            Remove(node.Value, entry);
        }
        else
        {
            _recent.Remove(node);
        }

        return true;
    }

    private void Remove(TKey key, Entry entry)
    {
        _entries.Remove(key);
        if (entry.Node is not null)
        {
            _recent.Remove(entry.Node);
            entry.Node = null;
        }

        entry.Cancellation?.Dispose();
        entry.Cancellation = null;
    }

    private sealed class Entry
    {
        public Task<TValue>? Shared;
        public CancellationTokenSource? Cancellation;
        public LinkedListNode<TKey>? Node;
        public int Waiters;
        public bool Finished;
        public bool Succeeded;
    }
}
