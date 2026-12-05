namespace DotNetMastery.Chapter02;

#pragma warning disable CA1815 // These structs exist to show storage, not value equality.
public struct Cell
{
#pragma warning disable CA1051
    public int Value;
#pragma warning restore CA1051

    public void Set(int value)
    {
        throw new NotImplementedException();
    }
}
#pragma warning restore CA1815

public sealed class SharedCell
{
    public SharedCell(int value)
    {
        throw new NotImplementedException();
    }

    public int Value { get; private set; }

    public void Set(int value)
    {
        throw new NotImplementedException();
    }
}

public sealed class CellHolder
{
    public CellHolder(int start)
    {
        throw new NotImplementedException();
    }

    public Cell Item { get; private set; }

    public int SetAndRead(int next)
    {
        throw new NotImplementedException();
    }
}

public static class Copies
{
    public static int StructOriginalAfterCopySet(int start, int next)
    {
        throw new NotImplementedException();
    }

    public static int ClassOriginalAfterCopySet(int start, int next)
    {
        throw new NotImplementedException();
    }

    public static int CallerAfterReplace(int start)
    {
        throw new NotImplementedException();
    }

    public static int CallerAfterMutate(int start, int next)
    {
        throw new NotImplementedException();
    }

    public static int ValueSeenThroughIn(int start)
    {
        throw new NotImplementedException();
    }

    public static int CopiedStructArrayElement(int start, int next)
    {
        throw new NotImplementedException();
    }

    public static int StoredStructArrayElement(int start, int next)
    {
        throw new NotImplementedException();
    }

    public static int ClassArrayElement(int start, int next)
    {
        throw new NotImplementedException();
    }

    public static int RefLocalWritesStructArray(int start, int next)
    {
        throw new NotImplementedException();
    }

    public static int PropertySetIsLost(int start, int next)
    {
        throw new NotImplementedException();
    }

    private static int Observe(in Cell cell)
    {
        throw new NotImplementedException();
    }
}
