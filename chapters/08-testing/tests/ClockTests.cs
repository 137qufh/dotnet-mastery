using Microsoft.Extensions.Time.Testing;

namespace DotNetMastery.Chapter08.Tests;

public class ClockTests
{
    [Fact]
    public void A_fake_clock_makes_a_due_check_deterministic()
    {
        var time = new FakeTimeProvider(new DateTimeOffset(2026, 12, 5, 9, 0, 0, TimeSpan.Zero));
        var gate = new DueGate(time);
        Assert.False(gate.IsDue(new DateTimeOffset(2026, 12, 5, 10, 0, 0, TimeSpan.Zero)));
        time.Advance(TimeSpan.FromHours(2));
        Assert.True(gate.IsDue(new DateTimeOffset(2026, 12, 5, 10, 0, 0, TimeSpan.Zero)));
    }

    [Fact]
    public void The_due_instant_itself_counts_as_due()
    {
        var due = new DateTimeOffset(2026, 12, 5, 10, 0, 0, TimeSpan.Zero);
        var gate = new DueGate(new FakeTimeProvider(due));
        Assert.True(gate.IsDue(due));
    }

    [Fact]
    public void A_null_clock_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => new DueGate(null!));
    }
}
