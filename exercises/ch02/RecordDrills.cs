namespace DotNetMastery.Chapter02;

public sealed record Point2(int X, int Y);

public static class RecordDrills
{
    public static Point2 WithY(Point2 point, int y)
    {
        throw new NotImplementedException();
    }

    public static (int X, int Y) Parts(Point2 point)
    {
        throw new NotImplementedException();
    }
}
