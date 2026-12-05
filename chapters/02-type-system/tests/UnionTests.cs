namespace DotNetMastery.Chapter02.Tests;

public class UnionTests
{
    [Fact]
    public void Map_transforms_success_and_skips_failure()
    {
        bool called = false;
        Outcome<string> mapped = Outcomes.Map(Outcomes.Ok(2), n =>
        {
            called = true;
            return new string('a', n);
        });
        Assert.True(called);
        Assert.Equal("ok:aa", Outcomes.Describe(mapped));

        called = false;
        Outcome<string> failed = Outcomes.Map(Outcomes.Fail<int>("nope"), n =>
        {
            called = true;
            return n.ToString(System.Globalization.CultureInfo.InvariantCulture);
        });
        Assert.False(called);
        Assert.Equal("err:nope", Outcomes.Describe(failed));
        Assert.Throws<ArgumentNullException>(() => Outcomes.Map(Outcomes.Ok(1), (Func<int, int>)null!));
    }

    [Fact]
    public void Bind_chains_success_and_keeps_the_original_failure()
    {
        Outcome<string> chained = Outcomes.Bind(Outcomes.Ok(2), n => Outcomes.Ok(new string('b', n)));
        Assert.Equal("ok:bb", Outcomes.Describe(chained));

        Outcome<string> inner = Outcomes.Bind(Outcomes.Ok(1), _ => Outcomes.Fail<string>("later"));
        Assert.Equal("err:later", Outcomes.Describe(inner));

        bool called = false;
        Outcome<string> kept = Outcomes.Bind(Outcomes.Fail<int>("nope"), n =>
        {
            called = true;
            return Outcomes.Ok(n.ToString(System.Globalization.CultureInfo.InvariantCulture));
        });
        Assert.False(called);
        Assert.Equal("err:nope", Outcomes.Describe(kept));
        Assert.Throws<ArgumentNullException>(() => Outcomes.Bind(Outcomes.Ok(1), (Func<int, Outcome<int>>)null!));
    }

    [Fact]
    public void Match_calls_only_the_matching_arm()
    {
        Assert.Equal("n:2", Outcomes.Match(
            Outcomes.Ok(2),
            n => "n:" + n.ToString(System.Globalization.CultureInfo.InvariantCulture),
            message => "e:" + message));
        Assert.Equal("e:nope", Outcomes.Match(Outcomes.Fail<int>("nope"), n => "n:" + n, message => "e:" + message));
        Assert.Throws<ArgumentNullException>(() => Outcomes.Match(Outcomes.Ok(1), null!, message => message));
        Assert.Throws<ArgumentNullException>(() => Outcomes.Match(Outcomes.Ok(1), n => n, null!));
    }

    [Fact]
    public void Ensure_replaces_a_rejected_success_and_keeps_failure()
    {
        Assert.Equal("err:odd", Outcomes.Describe(Outcomes.Ensure(Outcomes.Ok(3), n => n % 2 == 0, "odd")));
        Assert.Equal("ok:4", Outcomes.Describe(Outcomes.Ensure(Outcomes.Ok(4), n => n % 2 == 0, "odd")));
        bool called = false;
        Outcome<int> kept = Outcomes.Ensure(Outcomes.Fail<int>("nope"), _ =>
        {
            called = true;
            return false;
        }, "other");
        Assert.False(called);
        Assert.Equal("err:nope", Outcomes.Describe(kept));
        Assert.Throws<ArgumentNullException>(() => Outcomes.Ensure(Outcomes.Ok(1), null!, "x"));
        Assert.Throws<ArgumentException>(() => Outcomes.Ensure(Outcomes.Ok(1), _ => true, "  "));
        Assert.Throws<ArgumentNullException>(() => Outcomes.Fail<int>(null!));
    }

    [Fact]
    public void Traffic_union_and_closed_switch_cover_every_case()
    {
        Assert.Equal("stop", Signals.Describe(new Halt()));
        Assert.Equal("go:-1", Signals.Describe(new Go(-1)));
        Assert.Equal("go:10", Signals.Describe(new Go(10)));
        Assert.Equal("off", Signals.Describe(new OffState()));
        Assert.Equal("on:3", Signals.Describe(new OnState(3)));
        Assert.Throws<ArgumentNullException>(() => Signals.Describe((SwitchState)null!));
    }
}
