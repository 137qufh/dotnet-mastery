namespace DotNetMastery.Chapter01;

public static class Grids
{
    public static int Sum(int[,] grid)
    {
        if (grid is null)
        {
            throw new ArgumentNullException(nameof(grid));
        }

        int sum = 0;
        int rows = grid.GetLength(0);
        int columns = grid.GetLength(1);
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                sum += grid[row, column];
            }
        }

        return sum;
    }

    public static int[] FlattenRowMajor(int[,] grid)
    {
        if (grid is null)
        {
            throw new ArgumentNullException(nameof(grid));
        }

        int rows = grid.GetLength(0);
        int columns = grid.GetLength(1);
        var flat = new int[rows * columns];
        int index = 0;
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                flat[index] = grid[row, column];
                index++;
            }
        }

        return flat;
    }
}
