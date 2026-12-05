namespace DotNetMastery.Chapter02;

public static class Matchers
{
    public static string DescribePoint(int x, int y)
    {
        return (x, y) switch
        {
            (0, 0) => "origin",
            (0, _) => "y-axis",
            (_, 0) => "x-axis",
            (> 0, > 0) => "q1",
            (< 0, > 0) => "q2",
            (< 0, < 0) => "q3",
            (> 0, < 0) => "q4",
        };
    }

    public static string ShapeOf(int[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values switch
        {
            [] => "empty",
            [var only] => "one:" + only.ToString(System.Globalization.CultureInfo.InvariantCulture),
            [var first, var second] => "two:" + (first + second).ToString(System.Globalization.CultureInfo.InvariantCulture),
            [var first, .., var last] => "ends:" + first.ToString(System.Globalization.CultureInfo.InvariantCulture) + "," + last.ToString(System.Globalization.CultureInfo.InvariantCulture),
        };
    }
}
