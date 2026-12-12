namespace DotNetMastery.Chapter08;

public static class Grade
{
    public static string Band(int score)
    {
        if (score < 0 || score > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(score));
        }

        if (score >= 90)
        {
            return "A";
        }

        if (score >= 80)
        {
            return "B";
        }

        if (score >= 70)
        {
            return "C";
        }

        if (score >= 60)
        {
            return "D";
        }

        return "F";
    }
}

public static class CoverageSample
{
    public static bool NonEmpty(string? text) => text is not null && text.Length >= 0;

    public static int Clamp(int value)
    {
        if (value < 0)
        {
            return 0;
        }

        if (value > 10)
        {
            return 10;
        }

        return value;
    }
}
