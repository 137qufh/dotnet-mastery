namespace DotNetMastery.Chapter03;

public readonly struct Tag : IEquatable<Tag>
{
    public Tag(string text)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        string trimmed = text.Trim();
        if (trimmed.Length == 0)
        {
            throw new ArgumentException("Tag is required.", nameof(text));
        }

        Text = trimmed;
    }

    public string Text { get; }

    public bool Equals(Tag other)
    {
        return string.Equals(Text, other.Text, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj)
    {
        return obj is Tag other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Text.GetHashCode(StringComparison.Ordinal);
    }

    public static bool operator ==(Tag left, Tag right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Tag left, Tag right)
    {
        return !left.Equals(right);
    }
}

public readonly struct BucketKey : IEquatable<BucketKey>
{
    public BucketKey(int bucket, int id)
    {
        Bucket = bucket;
        Id = id;
    }

    public int Bucket { get; }

    public int Id { get; }

    public bool Equals(BucketKey other)
    {
        return Bucket == other.Bucket && Id == other.Id;
    }

    public override bool Equals(object? obj)
    {
        return obj is BucketKey other && Equals(other);
    }

    public override int GetHashCode()
    {
        // Same bucket, different id: a collision the dictionary must keep apart.
        return Bucket;
    }

    public static bool operator ==(BucketKey left, BucketKey right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(BucketKey left, BucketKey right)
    {
        return !left.Equals(right);
    }
}

public static class HashTables
{
    public static Dictionary<Tag, int> CountTags(string[] tags)
    {
        if (tags is null)
        {
            throw new ArgumentNullException(nameof(tags));
        }

        var counts = new Dictionary<Tag, int>();
        for (int i = 0; i < tags.Length; i++)
        {
            if (tags[i] is null)
            {
                throw new ArgumentException("Tags cannot contain null.", nameof(tags));
            }

            Tag tag = new(tags[i]);
            counts.TryGetValue(tag, out int count);
            counts[tag] = count + 1;
        }

        return counts;
    }

    public static HashSet<Tag> Distinct(string[] tags)
    {
        if (tags is null)
        {
            throw new ArgumentNullException(nameof(tags));
        }

        var set = new HashSet<Tag>();
        for (int i = 0; i < tags.Length; i++)
        {
            if (tags[i] is null)
            {
                throw new ArgumentException("Tags cannot contain null.", nameof(tags));
            }

            set.Add(new Tag(tags[i]));
        }

        return set;
    }

    public static int StoreCollision(int bucket)
    {
        var map = new Dictionary<BucketKey, string>();
        map[new BucketKey(bucket, 1)] = "a";
        map[new BucketKey(bucket, 2)] = "b";
        return map.Count;
    }
}
