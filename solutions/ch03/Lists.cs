namespace DotNetMastery.Chapter03;

public static class Lists
{
    public static List<int> Create(int capacity)
    {
        if (capacity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity));
        }

        return new List<int>(capacity);
    }

    public static int CapacityAfterAdds(int adds)
    {
        if (adds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(adds));
        }

        var list = new List<int>();
        for (int i = 0; i < adds; i++)
        {
            list.Add(i);
        }

        return list.Capacity;
    }

    public static List<int> InsertAt(List<int> items, int index, int value)
    {
        if (items is null)
        {
            throw new ArgumentNullException(nameof(items));
        }

        items.Insert(index, value);
        return items;
    }

    public static int RemoveFirst(List<int> items, int value)
    {
        if (items is null)
        {
            throw new ArgumentNullException(nameof(items));
        }

        int index = items.IndexOf(value);
        if (index < 0)
        {
            return 0;
        }

        items.RemoveAt(index);
        return 1;
    }

    public static int[] Snapshot(List<int> items)
    {
        if (items is null)
        {
            throw new ArgumentNullException(nameof(items));
        }

        // ToArray copies. Later Add calls must not show up in the snapshot.
        return items.ToArray();
    }
}
