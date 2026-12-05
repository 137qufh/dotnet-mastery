namespace DotNetMastery.Chapter04.Tests;

public class DisposeTests
{
    [Fact]
    public void Dispose_is_idempotent_and_blocks_later_use()
    {
        var resource = new CounterResource();
        resource.Use();
        resource.Dispose();
        resource.Dispose();
        Assert.Equal(1, resource.DisposeCalls);
        Assert.True(resource.IsDisposed);
        Assert.Throws<ObjectDisposedException>(() => resource.Use());
    }

    [Fact]
    public void Using_disposes_even_when_the_body_throws()
    {
        var resource = new CounterResource();
        void Body()
        {
            using (resource)
            {
                throw new InvalidOperationException("stop");
            }
        }

        Assert.Throws<InvalidOperationException>(Body);
        Assert.Equal(1, resource.DisposeCalls);
    }

    [Fact]
    public void Gate_releases_managed_state_once()
    {
        var gate = new Gate();
        gate.Dispose();
        gate.Dispose();
        Assert.Equal(1, gate.ManagedReleases);
        Assert.True(gate.IsDisposed);
    }

    [Fact]
    public async Task Await_using_disposes_once()
    {
        var counter = new AsyncCounter();
        await using (counter)
        {
            Assert.Equal(0, counter.DisposeCalls);
        }

        await counter.DisposeAsync();
        Assert.Equal(1, counter.DisposeCalls);
    }

    [Fact]
    public void A_fresh_resource_has_not_been_disposed()
    {
        var resource = new CounterResource();
        Assert.False(resource.IsDisposed);
        Assert.Equal(0, resource.DisposeCalls);
    }

    [Fact]
    public void A_fresh_gate_has_released_nothing()
    {
        var gate = new Gate();
        Assert.False(gate.IsDisposed);
        Assert.Equal(0, gate.ManagedReleases);
    }

    [Fact]
    public void Gate_dispose_is_idempotent()
    {
        var gate = new Gate();
        gate.Dispose();
        gate.Dispose();
        Assert.Equal(1, gate.ManagedReleases);
    }
}
