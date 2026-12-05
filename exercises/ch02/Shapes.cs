namespace DotNetMastery.Chapter02;

public abstract class Shape
{
    public abstract int Area();
}

public sealed class Rectangle : Shape
{
    public Rectangle(int width, int height)
    {
        throw new NotImplementedException();
    }

    public int Width { get; }

    public int Height { get; }

    public override int Area()
    {
        throw new NotImplementedException();
    }
}
