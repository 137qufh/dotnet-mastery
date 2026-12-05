using System.Reflection;

namespace DotNetMastery.Chapter06.Tests;

public class MemberTests
{
    [Fact]
    public void Declared_methods_skip_inherited_and_accessors()
    {
        IReadOnlyList<string> names = Members.DeclaredPublicInstanceMethods(typeof(Sample));
        Assert.Equal(["OnlyHere"], names);
    }

    [Fact]
    public void Non_public_lookup_sees_a_private_method_and_not_a_public_one()
    {
        Assert.Equal("Hidden", Members.NonPublicInstance(typeof(Sample), "Hidden")!.Name);
        Assert.Null(Members.NonPublicInstance(typeof(Sample), "OnlyHere"));
    }

    [Fact]
    public void Invoke_calls_the_public_instance_method()
    {
        Assert.Equal(5, Members.Invoke(new Sample(), "OnlyHere", 2, 3));
    }

    [Fact]
    public void Invoke_rejects_a_missing_method_and_a_null_target()
    {
        Assert.Throws<MissingMethodException>(() => Members.Invoke(new Sample(), "Missing"));
        Assert.Throws<ArgumentNullException>(() => Members.Invoke(null!, "OnlyHere"));
        Assert.Throws<ArgumentException>(() => Members.Invoke(new Sample(), ""));
    }

    [Fact]
    public void Two_overloads_with_the_same_arity_are_ambiguous()
    {
        Assert.Throws<AmbiguousMatchException>(() => Members.Invoke(new Twins(), "Pick", 1));
    }

    private sealed class Sample : List<int>
    {
        public int OnlyHere(int left, int right) => left + right;

        private void Hidden()
        {
        }
    }

    private sealed class Twins
    {
        public int Pick(int value) => value;

        public int Pick(string value) => value.Length;
    }
}
