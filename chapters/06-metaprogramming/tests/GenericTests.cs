namespace DotNetMastery.Chapter06.Tests;

public class GenericTests
{
    [Fact]
    public void An_open_list_is_a_definition_and_a_closed_list_is_not()
    {
        Assert.True(Generics.IsDefinition(typeof(List<>)));
        Assert.False(Generics.IsDefinition(typeof(List<int>)));
        Assert.False(Generics.IsDefinition(typeof(string)));
    }

    [Fact]
    public void Close_builds_a_constructed_type()
    {
        Type closed = Generics.Close(typeof(Dictionary<,>), typeof(string), typeof(int));
        Assert.Equal(typeof(Dictionary<string, int>), closed);
        Assert.False(closed.IsGenericTypeDefinition);
    }

    [Fact]
    public void Close_rejects_a_constructed_type_and_the_wrong_arity()
    {
        Assert.Throws<ArgumentException>(() => Generics.Close(typeof(List<int>), typeof(int)));
        Assert.Throws<ArgumentException>(() => Generics.Close(typeof(List<>), typeof(int), typeof(string)));
        Assert.Throws<ArgumentNullException>(() => Generics.Close(null!));
    }
}
