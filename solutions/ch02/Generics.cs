namespace DotNetMastery.Chapter02;

public static class Generics
{
    public static T MaxOf<T>(T left, T right)
        where T : IComparable<T>
    {
        if (left is null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right is null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        return left.CompareTo(right) >= 0 ? left : right;
    }

    public static IEnumerable<object> AsObjects(IEnumerable<string> values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        // string is a reference type, so this conversion does not copy the sequence.
        return values;
    }

    public static IComparer<string> AsStringComparer(IComparer<object> comparer)
    {
        if (comparer is null)
        {
            throw new ArgumentNullException(nameof(comparer));
        }

        return Comparer<string>.Create((left, right) => comparer.Compare(left, right));
    }
}
