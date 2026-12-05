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
}
