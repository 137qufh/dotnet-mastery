namespace DotNetMastery.Chapter08.Tests;

public class ClassOriginTests : IClassFixture<OriginFixture>
{
    private readonly OriginFixture _origin;

    public ClassOriginTests(OriginFixture origin) => _origin = origin;

    [Fact]
    public void The_class_fixture_is_the_injected_instance()
    {
        Assert.Equal(new DateTimeOffset(2026, 12, 5, 0, 0, 0, TimeSpan.Zero), _origin.Start);
    }
}

[Collection(nameof(OriginCollection))]
public class CollectionOriginTests
{
    private readonly OriginFixture _origin;

    public CollectionOriginTests(OriginFixture origin) => _origin = origin;

    [Fact]
    public void The_collection_fixture_has_the_same_fixed_start()
    {
        Assert.Equal(new DateOnly(2026, 12, 5), DateOnly.FromDateTime(_origin.Start.UtcDateTime));
    }
}

[Collection(nameof(OriginCollection))]
public class SecondCollectionOriginTests
{
    private readonly OriginFixture _origin;

    public SecondCollectionOriginTests(OriginFixture origin) => _origin = origin;

    [Fact]
    public void A_second_class_in_the_collection_sees_that_start()
    {
        Assert.Equal(TimeSpan.Zero, _origin.Start.Offset);
    }
}
