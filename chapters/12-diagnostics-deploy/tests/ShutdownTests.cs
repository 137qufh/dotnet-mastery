namespace DotNetMastery.Chapter12.Tests;

public class ShutdownTests
{
    [Fact]
    public void A_new_request_is_rejected_after_drain_begins()
    {
        var drain = new DrainGate();
        Assert.True(drain.TryEnter());
        drain.Exit();
        drain.BeginDrain();
        Assert.False(drain.TryEnter());
        Assert.True(drain.IsDraining);
    }

    [Fact]
    public async Task Drain_waits_until_the_in_flight_request_exits()
    {
        var drain = new DrainGate();
        Assert.True(drain.TryEnter());
        drain.BeginDrain();
        Task idle = drain.WaitForIdleAsync(TestContext.Current.CancellationToken);
        Assert.False(idle.IsCompleted);
        drain.Exit();
        await idle;
        Assert.Equal(0, drain.InFlight);
    }

    [Fact]
    public void Exit_without_enter_throws()
    {
        var drain = new DrainGate();
        Assert.Throws<InvalidOperationException>(() => drain.Exit());
    }

    [Fact]
    public async Task An_idle_gate_completes_immediately()
    {
        var drain = new DrainGate();
        await drain.WaitForIdleAsync(TestContext.Current.CancellationToken);
        Assert.Equal(0, drain.InFlight);
    }

    [Fact]
    public void Two_enters_raise_the_in_flight_count()
    {
        var drain = new DrainGate();
        Assert.True(drain.TryEnter());
        Assert.True(drain.TryEnter());
        Assert.Equal(2, drain.InFlight);
        drain.Exit();
        drain.Exit();
        Assert.Equal(0, drain.InFlight);
    }

    [Fact]
    public void BeginDrain_is_idempotent()
    {
        var drain = new DrainGate();
        drain.BeginDrain();
        drain.BeginDrain();
        Assert.True(drain.IsDraining);
        Assert.False(drain.TryEnter());
    }

    [Fact]
    public async Task Wait_completes_when_drain_starts_on_an_idle_gate()
    {
        var drain = new DrainGate();
        drain.BeginDrain();
        await drain.WaitForIdleAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public void A_fresh_gate_is_not_draining()
    {
        var drain = new DrainGate();
        Assert.False(drain.IsDraining);
        Assert.Equal(0, drain.InFlight);
    }

    [Fact]
    public async Task Wait_stays_open_while_two_requests_remain()
    {
        var drain = new DrainGate();
        Assert.True(drain.TryEnter());
        Assert.True(drain.TryEnter());
        drain.BeginDrain();
        Task idle = drain.WaitForIdleAsync(TestContext.Current.CancellationToken);
        drain.Exit();
        Assert.False(idle.IsCompleted);
        drain.Exit();
        await idle;
    }

    [Fact]
    public void TryEnter_succeeds_before_drain()
    {
        var drain = new DrainGate();
        Assert.True(drain.TryEnter());
        Assert.Equal(1, drain.InFlight);
        drain.Exit();
    }

    [Fact]
    public void Drain_does_not_change_an_already_entered_request()
    {
        var drain = new DrainGate();
        Assert.True(drain.TryEnter());
        drain.BeginDrain();
        Assert.Equal(1, drain.InFlight);
        drain.Exit();
        Assert.Equal(0, drain.InFlight);
    }
}
