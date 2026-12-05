namespace DotNetMastery.Chapter02;

public readonly record struct Bound(int Low, int High);

public static class PatternDrills
{
    public static string DescribeBound(Bound bound)
    {
        return bound switch
        {
            { Low: var low, High: var high } when low > high => "inverted",
            { Low: 0, High: 0 } => "zero",
            { Low: >= 0, High: <= 100 } => "inside",
            { High: < 0 } => "negative",
            _ => "other",
        };
    }

    public static string Band(int score)
    {
        return score switch
        {
            < 0 or > 100 => throw new ArgumentOutOfRangeException(nameof(score)),
            < 60 => "fail",
            < 90 => "pass",
            _ => "top",
        };
    }

    public static int Middle(int[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values switch
        {
            [_, int mid, _] => mid,
            _ => throw new ArgumentException("Exactly three values are required.", nameof(values)),
        };
    }

    public static bool SameEnds(int[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values switch
        {
            [int first, .., int last] => first == last,
            _ => false,
        };
    }
}
