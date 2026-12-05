using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Microsoft.Extensions.Time.Testing;

var failures = new List<string>();

void Expect(string name, bool ok)
{
    if (!ok)
    {
        failures.Add(name);
    }
}

ThreadPool.GetMinThreads(out int minWorkers, out int minIo);
ThreadPool.GetMaxThreads(out int maxWorkers, out int maxIo);
ThreadPool.GetAvailableThreads(out int availableWorkers, out int availableIo);
Console.WriteLine($"min={minWorkers},{minIo} max={maxWorkers},{maxIo} avail={availableWorkers},{availableIo} threads={ThreadPool.ThreadCount}");

bool capped = ThreadPool.SetMinThreads(2, minIo) && ThreadPool.SetMaxThreads(2, maxIo);
Expect("cap", capped);
var entered = new CountdownEvent(2);
var release = new ManualResetEventSlim(false);
for (int i = 0; i < 2; i++)
{
    ThreadPool.QueueUserWorkItem(_ =>
    {
        entered.Signal();
        release.Wait();
    });
}

entered.Wait();
int third = 0;
var thirdDone = new ManualResetEventSlim(false);
ThreadPool.QueueUserWorkItem(_ =>
{
    third = 1;
    thirdDone.Set();
});
bool ranWhileBlocked = thirdDone.Wait(500);
Console.WriteLine($"while-blocked thirdRan={ranWhileBlocked} third={third} threads={ThreadPool.ThreadCount}");
Expect("blocked", !ranWhileBlocked && third == 0);
release.Set();
bool ranAfter = thirdDone.Wait(2000);
Console.WriteLine($"after-release thirdRan={ranAfter} third={third}");
Expect("released", ranAfter && third == 1);
ThreadPool.SetMaxThreads(maxWorkers, maxIo);
ThreadPool.SetMinThreads(minWorkers, minIo);

object item = new object();
long valueTaskBytes = Measure(10_000, () => new ValueTask<object>(item).Result);
long taskBytes = Measure(10_000, () => Task.FromResult(item));
Console.WriteLine($"wrap-vt-10000={valueTaskBytes} wrap-task-10000={taskBytes}");
Expect("vt-free", valueTaskBytes == 0 && taskBytes > valueTaskBytes);

var channel = Channel.CreateBounded<int>(new BoundedChannelOptions(1)
{
    FullMode = BoundedChannelFullMode.Wait,
});
await channel.Writer.WriteAsync(1);
ValueTask<bool> pending = channel.Writer.WaitToWriteAsync();
bool pendingBefore = pending.IsCompleted;
int read = await channel.Reader.ReadAsync();
bool pendingAfter = await pending;
string consumed;
try
{
    _ = pending.IsCompleted;
    consumed = "still-readable";
}
catch (InvalidOperationException ex)
{
    consumed = ex.Message;
}

Console.WriteLine($"pending-before={pendingBefore} read={read} pending-after={pendingAfter}");
Console.WriteLine("channel-again=" + consumed);
Expect("channel", !pendingBefore && read == 1 && pendingAfter && consumed.Contains("already consumed", StringComparison.Ordinal));

Task all = Task.WhenAll(
    Task.FromException(new InvalidOperationException("alpha")),
    Task.FromException(new ArgumentException("beta")));
Exception? awaited = null;
try
{
    await all;
}
catch (Exception ex)
{
    awaited = ex;
}

Console.WriteLine($"await-type={awaited?.GetType().Name} await-msg={awaited?.Message} inners={all.Exception?.InnerExceptions.Count}");
Expect("whenall", awaited is InvalidOperationException && awaited.Message == "alpha" && all.Exception!.InnerExceptions.Count == 2);

var context = new ProbeContext();
SynchronizationContext.SetSynchronizationContext(context);
string onContext = await CaptureAsync(true);
string offContext = await CaptureAsync(false);
SynchronizationContext.SetSynchronizationContext(null);
Console.WriteLine($"configure-true={onContext} configure-false={offContext}");
Expect("context", onContext == "ui" && offContext == "none");

Exception? unobserved = null;
void Remember(object? _, UnobservedTaskExceptionEventArgs args)
{
    unobserved = args.Exception;
    args.SetObserved();
}

TaskScheduler.UnobservedTaskException += Remember;
// The task must be faulted, and the method that held it must have returned,
// before a collection can finalize it. Collecting while Task.Run is still
// queued leaves the task rooted, so the event never fires.
StartUnobserved();
for (int i = 0; i < 8 && unobserved is null; i++)
{
    GC.Collect();
    GC.WaitForPendingFinalizers();
}

TaskScheduler.UnobservedTaskException -= Remember;
Console.WriteLine("unobserved-type=" + (unobserved?.GetType().Name ?? "none"));
if (unobserved is AggregateException aggregate)
{
    Console.WriteLine("unobserved-inner=" + aggregate.InnerExceptions[0].GetType().Name + " " + aggregate.InnerExceptions[0].Message);
}

Expect("unobserved", unobserved is AggregateException);

Type? machine = typeof(Sample).GetMethod(nameof(Sample.SampleAsync))!
    .GetCustomAttribute<AsyncStateMachineAttribute>()?.StateMachineType;
string fields = machine is null
    ? ""
    : string.Join(",", machine.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Select(field => field.Name));
Console.WriteLine("machine=" + machine?.Name);
Console.WriteLine("fields=" + fields);
Expect("machine", machine is not null && fields.Contains("<>1__state", StringComparison.Ordinal) && fields.Contains("<>t__builder", StringComparison.Ordinal));

var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 5, 0, 0, 0, TimeSpan.Zero));
Task delay = Task.Delay(TimeSpan.FromMilliseconds(500), time);
bool delayBefore = delay.IsCompleted;
time.Advance(TimeSpan.FromMilliseconds(500));
await delay;
Console.WriteLine($"delay-before={delayBefore} delay-after={delay.IsCompleted} now={time.GetUtcNow():O}");
Expect("time", !delayBefore && delay.IsCompleted);

if (failures.Count > 0)
{
    foreach (string failure in failures)
    {
        Console.Error.WriteLine(failure);
    }

    return 1;
}

Console.WriteLine("AsyncDemo: ok");
return 0;

static async Task<string> CaptureAsync(bool continueOnCapturedContext)
{
    // Completing the task before this await is registered makes ConfigureAwait(false)
    // continue inline on the current context. The awaiter below reports incomplete,
    // hooks the real configured continuation, and only then completes the task.
    var pause = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    await new ResumeAfterRegistration(pause, continueOnCapturedContext);
    return SynchronizationContext.Current?.ToString() ?? "none";
}

[MethodImpl(MethodImplOptions.NoInlining)]
static void StartUnobserved()
{
    Task task = Task.Run(static () => throw new InvalidOperationException("lost"));
    // IsFaulted does not read Exception, so the failure stays unobserved.
    // Returning drops the only local root. The caller then collects.
    SpinWait spin = default;
    while (!task.IsFaulted)
    {
        spin.SpinOnce();
    }
}

static long Measure(int count, Func<object> body)
{
    object sink = body();
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (int i = 0; i < count; i++)
    {
        sink = body();
    }

    if (sink is null)
    {
        Console.WriteLine("null");
    }

    return GC.GetAllocatedBytesForCurrentThread() - before;
}

sealed class ResumeAfterRegistration : ICriticalNotifyCompletion
{
    private readonly TaskCompletionSource _pause;
    private readonly bool _continueOnCapturedContext;

    public ResumeAfterRegistration(TaskCompletionSource pause, bool continueOnCapturedContext)
    {
        _pause = pause;
        _continueOnCapturedContext = continueOnCapturedContext;
    }

    public ResumeAfterRegistration GetAwaiter() => this;

    public bool IsCompleted => false;

    public void GetResult() => _pause.Task.GetAwaiter().GetResult();

    public void OnCompleted(Action continuation) => UnsafeOnCompleted(continuation);

    public void UnsafeOnCompleted(Action continuation)
    {
        _pause.Task.ConfigureAwait(_continueOnCapturedContext).GetAwaiter().UnsafeOnCompleted(continuation);
        ThreadPool.UnsafeQueueUserWorkItem(static state => ((TaskCompletionSource)state!).SetResult(), _pause);
    }
}

sealed class ProbeContext : SynchronizationContext
{
    public override void Post(SendOrPostCallback callback, object? state)
    {
        SynchronizationContext? previous = Current;
        SetSynchronizationContext(this);
        try
        {
            callback(state);
        }
        finally
        {
            SetSynchronizationContext(previous);
        }
    }

    public override SynchronizationContext CreateCopy() => this;

    public override string ToString() => "ui";
}

static class Sample
{
    public static async Task<int> SampleAsync(int value, Task pause)
    {
        int local = value + 1;
        await pause;
        return local + 2;
    }
}
