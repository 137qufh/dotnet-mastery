namespace DotNetMastery.Chapter09.Tests;

public class TableTests
{
    [Theory]
    [InlineData("ada", "ada", true)]
    [InlineData("ada", "Ada", false)]
    [InlineData("ada", "bea", false)]
    [InlineData("ada", "", false)]
    public void Owner_match_is_ordinal(string owner, string subject, bool allowed)
    {
        var entry = new StoredEntry("1", owner, new DateOnly(2026, 12, 5), "ship", "work");
        EntryDecision decision = EntryGate.Decide(subject, entry);
        Assert.Equal(allowed, decision == EntryDecision.Allowed);
    }

    [Theory]
    [InlineData(EntryDecision.Anonymous, 401)]
    [InlineData(EntryDecision.Missing, 404)]
    [InlineData(EntryDecision.Hidden, 404)]
    [InlineData(EntryDecision.Allowed, 200)]
    public void Status_codes_do_not_use_403(EntryDecision decision, int status)
    {
        Assert.Equal(status, EntryGate.StatusCode(decision));
    }

    [Theory]
    [InlineData("ship", true)]
    [InlineData("  ship", true)]
    [InlineData("ship  ", true)]
    [InlineData("sh ip", true)]
    [InlineData("", false)]
    [InlineData(" ", false)]
    [InlineData("\n", false)]
    [InlineData("a\rb", false)]
    public void Titles_the_endpoint_will_see(string title, bool ok)
    {
        Assert.Equal(ok, TitleRules.Check(title, 80).Ok);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    [InlineData(14)]
    [InlineData(15)]
    [InlineData(16)]
    [InlineData(20)]
    [InlineData(24)]
    [InlineData(32)]
    [InlineData(40)]
    [InlineData(48)]
    [InlineData(64)]
    [InlineData(79)]
    [InlineData(80)]
    public void Lengths_up_to_eighty_are_titles(int length)
    {
        TitleCheck check = TitleRules.Check(new string('n', length), 80);
        Assert.True(check.Ok);
        Assert.Equal(length, check.Title.Length);
    }

    [Theory]
    [InlineData(31, false)]
    [InlineData(32, true)]
    [InlineData(64, true)]
    public void Signing_key_bytes(int length, bool ok)
    {
        ValidateOptionsResult result = new LimitValidation().Validate(null, new JournalLimits
        {
            SigningKey = new string('k', length),
            MaxTitleLength = 80,
        });
        Assert.Equal(ok, result.Succeeded);
    }
}
