using System.Runtime.CompilerServices;

namespace DotNetMastery.Chapter05;

public static class Sequences
{
    public static IAsyncEnumerable<int> RangeAsync(int start, int count, CancellationToken cancellationToken = default)
    {
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        return RangeCore(start, count, cancellationToken);
    }

    private static async IAsyncEnumerable<int> RangeCore(
        int start,
        int count,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        int value = start;
        for (int i = 0; i < count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return value;
            checked
            {
                value++;
            }
        }
    }
}
