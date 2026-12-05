namespace DotNetMastery.Chapter02;

public abstract class Shape
{
    public abstract int Area();
}

public sealed class Rectangle : Shape
{
    public Rectangle(int width, int height)
    {
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width));
        }

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height));
        }

        Width = width;
        Height = height;
    }

    public int Width { get; }

    public int Height { get; }

    public override int Area()
    {
        checked
        {
            return Width * Height;
        }
    }
}
