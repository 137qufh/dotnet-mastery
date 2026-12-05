namespace DotNetMastery.Chapter04.Tests;

public class GcModeTests
{
    [Fact]
    public void Memory_info_exposes_five_generation_slots()
    {
        Assert.Equal(5, GcModes.GenerationSlotCount());
    }

    [Fact]
    public void Latency_mode_has_a_name()
    {
        string mode = GcModes.LatencyMode();
        Assert.False(string.IsNullOrWhiteSpace(mode));
        _ = GcModes.IsServerGc();
    }
}
