namespace Calcseum.Ti30xPlus;

/// <summary>Dots that are drawn into; everything outside is cut off.</summary>
internal sealed class Picture(int width, int height)
{
    /// <summary>A picture without dots, for measuring.</summary>
    public static Picture None => new(0, 0);

    public int Width { get; } = width;

    public int Height { get; } = height;

    /// <summary>Rows, then columns.</summary>
    public bool[,] Dots { get; } = new bool[height, width];

    public bool this[int column, int row] => IsInside(column, row) && Dots[row, column];

    public void Set(int column, int row, bool isSet = true)
    {
        if (IsInside(column, row))
        {
            Dots[row, column] = isSet;
        }
    }

    public void Fill(int left, int top, int width, int height)
    {
        for (var row = top; row < top + height; row++)
        {
            for (var column = left; column < left + width; column++)
            {
                Set(column, row);
            }
        }
    }

    public void Invert(int left, int top, int width, int height)
    {
        for (var row = top; row < top + height; row++)
        {
            for (var column = left; column < left + width; column++)
            {
                Set(column, row, !this[column, row]);
            }
        }
    }

    /// <summary>Draws the dots of another picture into this one.</summary>
    public void Draw(Picture part, int left, int top)
    {
        for (var row = 0; row < part.Height; row++)
        {
            for (var column = 0; column < part.Width; column++)
            {
                if (part[column, row])
                {
                    Set(left + column, top + row);
                }
            }
        }
    }

    private bool IsInside(int column, int row) => column >= 0 && row >= 0 && column < Width && row < Height;
}
