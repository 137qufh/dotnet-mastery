namespace DotNetMastery.Chapter04;

public static class Heaps
{
    public const int LargestSmallByteLength = 84_975;

    public const int SmallestLargeByteLength = 84_976;

    public const int LargestSmallStringLength = 42_485;

    public const int SmallestLargeStringLength = 42_486;

    public static int GenerationOfBytes(int length)
    {
        if (length < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length));
        }

        // The LOH threshold is the object's size, header included, not the array length.
        return GC.GetGeneration(new byte[length]);
    }

    public static int GenerationOfString(int length)
    {
        if (length < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length));
        }

        return GC.GetGeneration(new string('x', length));
    }

    public static int GenerationOfPinnedBytes(int length)
    {
        if (length < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(length));
        }

        byte[] pinned = GC.AllocateArray<byte>(length, pinned: true);
        return GC.GetGeneration(pinned);
    }

    public static int GenerationOfOrdinaryBytes(int length)
    {
        if (length < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(length));
        }

        return GC.GetGeneration(new byte[length]);
    }
}
