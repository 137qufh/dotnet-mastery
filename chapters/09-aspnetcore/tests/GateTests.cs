namespace DotNetMastery.Chapter09.Tests;

public class GateTests
{
    [Theory]
    [InlineData(null, false, EntryDecision.Anonymous)]
    [InlineData("", false, EntryDecision.Anonymous)]
    [InlineData("ada", false, EntryDecision.Missing)]
    [InlineData("ada", true, EntryDecision.Allowed)]
    [InlineData("bea", true, EntryDecision.Hidden)]
    [InlineData("Ada", true, EntryDecision.Hidden)]
    public void Decide_classifies_the_caller(string? subject, bool exists, EntryDecision expected)
    {
        StoredEntry? entry = exists ? new StoredEntry("1", "ada", new DateOnly(2026, 12, 5), "ship", "work") : null;
        Assert.Equal(expected, EntryGate.Decide(subject, entry));
    }

    [Fact]
    public void Hidden_and_missing_share_404()
    {
        Assert.Equal(404, EntryGate.StatusCode(EntryDecision.Hidden));
        Assert.Equal(404, EntryGate.StatusCode(EntryDecision.Missing));
        Assert.Equal(401, EntryGate.StatusCode(EntryDecision.Anonymous));
        Assert.Equal(200, EntryGate.StatusCode(EntryDecision.Allowed));
    }

    [Fact]
    public void Status_rejects_an_undefined_decision()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EntryGate.StatusCode((EntryDecision)99));
    }
}
