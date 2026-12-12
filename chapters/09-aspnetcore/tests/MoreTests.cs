using System.Security.Claims;

namespace DotNetMastery.Chapter09.Tests;

public class MoreTests
{
    [Fact]
    public void Interior_spaces_stay_in_the_title()
    {
        Assert.Equal("a b", TitleRules.Check("a b", 80).Title);
    }

    [Fact]
    public void A_null_subject_is_anonymous_even_when_the_entry_exists()
    {
        var entry = new StoredEntry("1", "ada", new DateOnly(2026, 12, 5), "ship", "work");
        Assert.Equal(EntryDecision.Anonymous, EntryGate.Decide(null, entry));
    }

    [Fact]
    public void Validation_success_has_no_failure_message()
    {
        ValidateOptionsResult result = new LimitValidation().Validate(Options.DefaultName, new JournalLimits { SigningKey = JournalFactory.Key, MaxTitleLength = 80 });
        Assert.True(result.Succeeded);
        Assert.Null(result.FailureMessage);
    }

    [Fact]
    public void Stored_responses_compare_by_value()
    {
        byte[] body = [1, 2];
        var left = new IdempotentResponse(201, "application/json", body, "/entries/1");
        var right = new IdempotentResponse(201, "application/json", body, "/entries/1");
        Assert.Equal(left, right);
    }

    [Fact]
    public void One_permit_blocks_the_second_acquire()
    {
        var clock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(new DateTimeOffset(2026, 12, 5, 8, 0, 0, TimeSpan.Zero));
        var limiter = new ClockWindowLimiter(clock, 1, TimeSpan.FromMinutes(1));
        Assert.True(limiter.AttemptAcquire().IsAcquired);
        Assert.False(limiter.AttemptAcquire().IsAcquired);
    }

    [Fact]
    public void Token_constants_are_the_issuer_and_audience()
    {
        Assert.Equal("dotnet-mastery", JournalTokens.Issuer);
        Assert.Equal("journal", JournalTokens.Audience);
    }

    [Fact]
    public void An_anonymous_principal_has_no_subject()
    {
        Assert.Null(Subjects.Current(new ClaimsPrincipal()));
    }

    [Fact]
    public void A_sub_claim_is_the_subject()
    {
        var identity = new ClaimsIdentity([new Claim("sub", "ada")], authenticationType: "Bearer");
        Assert.Equal("ada", Subjects.Current(new ClaimsPrincipal(identity)));
    }

    [Fact]
    public void An_unauthenticated_identity_is_ignored()
    {
        var identity = new ClaimsIdentity([new Claim("sub", "ada")]);
        Assert.Null(Subjects.Current(new ClaimsPrincipal(identity)));
    }

    [Fact]
    public void Catalog_counter_increments_when_called_directly()
    {
        var counter = new CatalogCounter();
        Assert.Equal("catalog 1", counter.Next());
        Assert.Equal("catalog 2", counter.Next());
        Assert.Equal(2, counter.Read());
    }

    [Fact]
    public void Stats_counter_increments_when_called_directly()
    {
        var counter = new StatsCounter();
        Assert.Equal(1, counter.Next());
        Assert.Equal(1, counter.Read());
    }

    [Fact]
    public async Task The_second_frame_does_not_reset_the_first_signal()
    {
        var probe = new StreamProbe();
        probe.Frame();
        await probe.First();
        probe.Frame();
        Assert.Equal(2, probe.ReadFrames());
        Assert.True(probe.First().IsCompleted);
    }

    [Fact]
    public async Task Releasing_twice_is_still_complete()
    {
        var hold = new HoldGate();
        hold.Release();
        hold.Release();
        await hold.WaitAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public void A_single_character_title_meets_a_maximum_of_one()
    {
        Assert.True(TitleRules.Check("a", 1).Ok);
        Assert.False(TitleRules.Check("ab", 1).Ok);
    }

    [Fact]
    public void An_unmatched_tag_lists_nothing()
    {
        JournalStore store = new(new Fixed(), new IdSource());
        store.Add("ada", new DateOnly(2026, 12, 5), "ship", "work");
        Assert.Empty(store.List("home"));
    }

    [Fact]
    public void A_missing_decision_is_not_a_success_status()
    {
        Assert.NotEqual(200, EntryGate.StatusCode(EntryDecision.Missing));
    }

    [Fact]
    public void Find_returns_the_added_entry()
    {
        JournalStore store = new(new Fixed(), new IdSource());
        store.Add("ada", new DateOnly(2026, 12, 5), "ship", "work");
        Assert.Equal("ship", store.Find("1")!.Title);
    }

    [Fact]
    public void Two_stores_number_independently()
    {
        var first = new JournalStore(new Fixed(), new IdSource());
        var second = new JournalStore(new Fixed(), new IdSource());
        Assert.Equal("1", first.Add("ada", new DateOnly(2026, 12, 5), "ship", "").Id);
        Assert.Equal("1", second.Add("bea", new DateOnly(2026, 12, 5), "rest", "").Id);
    }

    [Fact]
    public void Retitle_rejects_a_blank_title()
    {
        JournalStore store = new(new Fixed(), new IdSource());
        store.Add("ada", new DateOnly(2026, 12, 5), "ship", "work");
        Assert.Throws<ArgumentException>(() => store.TryRetitle("1", " ", out _));
        Assert.Equal("ship", store.Find("1")!.Title);
    }

    [Fact]
    public void The_limiter_idle_duration_is_unset()
    {
        var limiter = new ClockWindowLimiter(TimeProvider.System, 1, TimeSpan.FromMinutes(1));
        Assert.Null(limiter.IdleDuration);
        Assert.Null(limiter.GetStatistics());
    }

    [Fact]
    public void A_failed_lease_exposes_no_metadata()
    {
        var clock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider(new DateTimeOffset(2026, 12, 5, 8, 0, 0, TimeSpan.Zero));
        var limiter = new ClockWindowLimiter(clock, 1, TimeSpan.FromMinutes(1));
        limiter.AttemptAcquire();
        var lease = limiter.AttemptAcquire();
        Assert.False(lease.IsAcquired);
        Assert.Empty(lease.MetadataNames);
        Assert.False(lease.TryGetMetadata("Retry-After", out _));
    }

    private sealed class Fixed : IOptionsMonitor<JournalLimits>
    {
        public JournalLimits CurrentValue => new() { MaxTitleLength = 80, SigningKey = JournalFactory.Key };

        public JournalLimits Get(string? name) => CurrentValue;

        public IDisposable? OnChange(Action<JournalLimits, string?> listener) => null;
    }
}
