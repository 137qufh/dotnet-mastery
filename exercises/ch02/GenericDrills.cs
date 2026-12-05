namespace DotNetMastery.Chapter02;

public static class GenericDrills
{
    public static T Clamp<T>(T value, T low, T high)
        where T : IComparable<T>
    {
        throw new NotImplementedException();
    }

    public static bool AllEqual<T>(T[] values)
        where T : IEquatable<T>
    {
        throw new NotImplementedException();
    }

    public static int CountGreater<T>(T[] values, T threshold)
        where T : IComparable<T>
    {
        throw new NotImplementedException();
    }
}
