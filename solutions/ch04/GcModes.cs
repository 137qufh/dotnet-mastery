namespace DotNetMastery.Chapter04;

public static class GcModes
{
    public static bool IsServerGc()
    {
        return System.Runtime.GCSettings.IsServerGC;
    }

    public static string LatencyMode()
    {
        return System.Runtime.GCSettings.LatencyMode.ToString();
    }

    public static int GenerationSlotCount()
    {
        // 0, 1, 2, large-object heap, pinned-object heap.
        return GC.GetGCMemoryInfo().GenerationInfo.Length;
    }

    public static long LargeHeapGrowth()
    {
        long before = GC.GetGCMemoryInfo().GenerationInfo[3].SizeAfterBytes;
        var rooted = new byte[200_000];
        GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
        long after = GC.GetGCMemoryInfo().GenerationInfo[3].SizeAfterBytes;
        GC.KeepAlive(rooted);
        return after - before;
    }
}
