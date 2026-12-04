namespace DotNetMastery.Chapter02;

public static class Generics
{
    public static T MaxOf<T>(T left, T right)
        where T : IComparable<T>
    {
        throw new NotImplementedException();
    }

    public static IEnumerable<object> AsObjects(IEnumerable<string> values)
    {
        throw new NotImplementedException();
    }

    public static IComparer<string> AsStringComparer(IComparer<object> comparer)
    {
        throw new NotImplementedException();
    }
}
