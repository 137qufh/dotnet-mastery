using System.Globalization;

namespace DotNetMastery.Chapter01;

public static class Decisions
{
    public static string Grade(int score)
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

    public static string FizzBuzz(int value)
    {
        if (value < 1 || value > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }

        if (value % 15 == 0)
        {
            return "FizzBuzz";
        }

        if (value % 3 == 0)
        {
            return "Fizz";
        }

        if (value % 5 == 0)
        {
            return "Buzz";
        }

        return value.ToString(CultureInfo.InvariantCulture);
    }
}
