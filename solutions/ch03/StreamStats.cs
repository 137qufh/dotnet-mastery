namespace DotNetMastery.Chapter03;

public static class StreamStats
{
    public static int[] TopLargest(IEnumerable<int> values, int k)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        if (k < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(k));
        }

        // Min-heap of the current k largest. Equal newcomers do not replace an earlier value.
        var heap = new int[k];
        int count = 0;
        foreach (int value in values)
        {
            if (count < k)
            {
                heap[count] = value;
                SiftUp(heap, count);
                count++;
            }
            else if (value > heap[0])
            {
                heap[0] = value;
                SiftDown(heap, count, 0);
            }
        }

        Array.Sort(heap, 0, count);
        Array.Reverse(heap, 0, count);
        if (count == k)
        {
            return heap;
        }

        var result = new int[count];
        Array.Copy(heap, result, count);
        return result;
    }

    public static long Sum(IEnumerable<int> values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        long sum = 0;
        foreach (int value in values)
        {
            sum = checked(sum + value);
        }

        return sum;
    }

    public static (int Min, int Max, int Count) Summarize(IEnumerable<int> values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        bool any = false;
        int min = 0;
        int max = 0;
        int count = 0;
        foreach (int value in values)
        {
            if (!any)
            {
                min = value;
                max = value;
                any = true;
            }
            else if (value < min)
            {
                min = value;
            }
            else if (value > max)
            {
                max = value;
            }

            count++;
        }

        if (!any)
        {
            throw new ArgumentException("At least one value is required.", nameof(values));
        }

        return (min, max, count);
    }

    private static void SiftUp(int[] heap, int index)
    {
        while (index > 0)
        {
            int parent = (index - 1) / 2;
            if (heap[parent] <= heap[index])
            {
                break;
            }

            (heap[parent], heap[index]) = (heap[index], heap[parent]);
            index = parent;
        }
    }

    private static void SiftDown(int[] heap, int count, int index)
    {
        while (true)
        {
            int left = index * 2 + 1;
            if (left >= count)
            {
                break;
            }

            int right = left + 1;
            int smallest = right < count && heap[right] < heap[left] ? right : left;
            if (heap[index] <= heap[smallest])
            {
                break;
            }

            (heap[index], heap[smallest]) = (heap[smallest], heap[index]);
            index = smallest;
        }
    }
}
