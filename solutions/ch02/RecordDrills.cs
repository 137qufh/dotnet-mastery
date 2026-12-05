namespace DotNetMastery.Chapter02;

public sealed record Point2(int X, int Y);

public static class RecordDrills
{
    public static Point2 WithY(Point2 point, int y)
    {
        if (point is null)
        {
            throw new ArgumentNullException(nameof(point));
        }

        return point with { Y = y };
    }

    public static (int X, int Y) Parts(Point2 point)
    {
        if (point is null)
        {
            throw new ArgumentNullException(nameof(point));
        }

        var (x, y) = point;
        return (x, y);
    }
}
