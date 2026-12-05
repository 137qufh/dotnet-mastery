namespace DotNetMastery.Chapter06.Tests;

public class CopierTests
{
    [Fact]
    public void Expression_copy_matches_the_reflection_copy()
    {
        var source = new Note { Title = "bug", Count = 4 };
        var byTree = new Note();
        var byReflection = new Note();
        PropertyCopier.Copy(source, byTree);
        PropertyCopier.CopyByReflection(source, byReflection);
        Assert.Equal("bug", byTree.Title);
        Assert.Equal(4, byTree.Count);
        Assert.Equal(byReflection.Title, byTree.Title);
        Assert.Equal(byReflection.Count, byTree.Count);
    }

    [Fact]
    public void Init_only_and_indexers_are_left_alone()
    {
        var source = new Note { Title = "a", Count = 1 };
        var destination = new Note { Label = "keep" };
        PropertyCopier.Copy(source, destination);
        Assert.Equal("keep", destination.Label);
        Assert.Equal("a", destination.Title);
    }

    [Fact]
    public void Null_source_or_destination_is_rejected()
    {
        var note = new Note();
        Assert.Throws<ArgumentNullException>(() => PropertyCopier.Copy<Note>(null!, note));
        Assert.Throws<ArgumentNullException>(() => PropertyCopier.Copy(note, null!));
        Assert.Throws<ArgumentNullException>(() => PropertyCopier.CopyByReflection<Note>(null!, note));
    }

    [Fact]
    public void A_later_change_to_the_source_does_not_rewrite_the_copy()
    {
        var source = new Note { Title = "before", Count = 1 };
        var destination = new Note();
        PropertyCopier.Copy(source, destination);
        source.Title = "after";
        Assert.Equal("before", destination.Title);
    }

    private sealed class Note
    {
        public string Title { get; set; } = "";

        public int Count { get; set; }

        public string Label { get; init; } = "";

        public int this[int index] => index;
    }
}
