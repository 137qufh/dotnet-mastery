namespace DotNetMastery.Chapter03;

public readonly struct Tag : IEquatable<Tag>
{
    public Tag(string text)
    {
        throw new NotImplementedException();
    }

    public string Text { get; }

    public bool Equals(Tag other)
    {
        throw new NotImplementedException();
    }

    public override bool Equals(object? obj)
    {
        throw new NotImplementedException();
    }

    public override int GetHashCode()
    {
        throw new NotImplementedException();
    }

    public static bool operator ==(Tag left, Tag right)
    {
        throw new NotImplementedException();
    }

    public static bool operator !=(Tag left, Tag right)
    {
        throw new NotImplementedException();
    }
}

public readonly struct BucketKey : IEquatable<BucketKey>
{
    public BucketKey(int bucket, int id)
    {
        throw new NotImplementedException();
    }

    public int Bucket { get; }

    public int Id { get; }

    public bool Equals(BucketKey other)
    {
        throw new NotImplementedException();
    }

    public override bool Equals(object? obj)
    {
        throw new NotImplementedException();
    }

    public override int GetHashCode()
    {
        throw new NotImplementedException();
    }

    public static bool operator ==(BucketKey left, BucketKey right)
    {
        throw new NotImplementedException();
    }

    public static bool operator !=(BucketKey left, BucketKey right)
    {
        throw new NotImplementedException();
    }
}

public static class HashTables
{
    public static Dictionary<Tag, int> CountTags(string[] tags)
    {
        throw new NotImplementedException();
    }

    public static HashSet<Tag> Distinct(string[] tags)
    {
        throw new NotImplementedException();
    }

    public static int StoreCollision(int bucket)
    {
        throw new NotImplementedException();
    }
}
