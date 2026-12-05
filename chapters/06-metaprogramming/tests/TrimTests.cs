namespace DotNetMastery.Chapter06.Tests;

public class TrimTests
{
    [Fact]
    public void An_annotated_lookup_finds_a_public_method()
    {
        Assert.Equal("ToUpperInvariant", TrimSafe.PublicMethod(typeof(string), "ToUpperInvariant")!.Name);
    }

    [Fact]
    public void A_missing_method_is_null()
    {
        Assert.Null(TrimSafe.PublicMethod(typeof(string), "NotARealMethod"));
    }

    [Fact]
    public void Null_type_and_empty_name_are_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => TrimSafe.PublicMethod(null!, "Substring"));
        Assert.Throws<ArgumentException>(() => TrimSafe.PublicMethod(typeof(string), ""));
    }
}
