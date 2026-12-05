namespace DotNetMastery.Chapter02;

#pragma warning disable CA1815 // These structs exist to show storage, not value equality.
public struct Cell
{
#pragma warning disable CA1051
    public int Value;
#pragma warning restore CA1051

    public void Set(int value)
    {
        Value = value;
    }
}
#pragma warning restore CA1815

public sealed class SharedCell
{
    public SharedCell(int value)
    {
        Value = value;
    }

    public int Value { get; private set; }

    public void Set(int value)
    {
        Value = value;
    }
}

public sealed class CellHolder
{
    public CellHolder(int start)
    {
        Item = new Cell { Value = start };
    }

    public Cell Item { get; private set; }

    public int SetAndRead(int next)
    {
        // The getter returns a copy. Set mutates that copy, then it is discarded.
        Item.Set(next);
        return Item.Value;
    }
}

public static class Copies
{
    public static int StructOriginalAfterCopySet(int start, int next)
    {
        var cell = new Cell { Value = start };
        Cell copy = cell;
        copy.Set(next);
        return cell.Value;
    }

    public static int ClassOriginalAfterCopySet(int start, int next)
    {
        var cell = new SharedCell(start);
        SharedCell copy = cell;
        copy.Set(next);
        return cell.Value;
    }

    public static int CallerAfterReplace(int start)
    {
        var cell = new SharedCell(start);
        SharedCell local = cell;
        local = new SharedCell(0);
        return cell.Value;
    }

    public static int CallerAfterMutate(int start, int next)
    {
        var cell = new SharedCell(start);
        cell.Set(next);
        return cell.Value;
    }

    public static int ValueSeenThroughIn(int start)
    {
        var cell = new Cell { Value = start };
        return Observe(in cell);
    }

    public static int CopiedStructArrayElement(int start, int next)
    {
        Cell[] items = [new Cell { Value = start }];
        Cell local = items[0];
        local.Set(next);
        return items[0].Value;
    }

    public static int StoredStructArrayElement(int start, int next)
    {
        Cell[] items = [new Cell { Value = start }];
        items[0].Set(next);
        return items[0].Value;
    }

    public static int ClassArrayElement(int start, int next)
    {
        var cell = new SharedCell(start);
        SharedCell[] items = [cell];
        items[0].Set(next);
        return cell.Value;
    }

    public static int RefLocalWritesStructArray(int start, int next)
    {
        Cell[] items = [new Cell { Value = start }];
        ref Cell slot = ref items[0];
        slot.Set(next);
        return items[0].Value;
    }

    public static int PropertySetIsLost(int start, int next)
    {
        return new CellHolder(start).SetAndRead(next);
    }

    private static int Observe(in Cell cell)
    {
        // `in` is readonly. Set is not a readonly method, so it runs on a copy.
        cell.Set(cell.Value + 1);
        return cell.Value;
    }
}
