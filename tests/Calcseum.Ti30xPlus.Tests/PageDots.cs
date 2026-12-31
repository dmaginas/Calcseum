namespace Calcseum.Ti30xPlus.Tests;

/// <summary>Draws the dots that a page of OPS or of DISTR, or a screen of the function table, must have, from the measures of ti30x-behaviour.md.</summary>
internal static class PageDots
{
    /// <summary>Presses the keys on a new calculator and compares all dots.</summary>
    public static Ti30xScreen AssertDots(bool[,] expected, string keys)
    {
        var calculator = new Ti30xCalculator();
        Keys.Press(calculator, keys);
        Assert.Equal(Text(expected), Text(calculator.Screen.Dots));
        return calculator.Screen;
    }

    public static bool[,] Dots() => new bool[Ti30xScreen.Height, Ti30xScreen.Width];

    /// <summary>STORE with No and the eight variables (Measures of OPS).</summary>
    public static void Store(bool[,] dots)
    {
        Narrow(dots, "STORE:", 4, 26);
        (string Name, int Left)[] items =
            [("No", 52), ("x", 76), ("y", 92), ("z", 106), ("t", 120), ("a", 135), ("b", 149), ("c", 164), ("d", 178)];
        foreach (var (name, left) in items)
        {
            Narrow(dots, name, left, 26);
        }
    }

    /// <summary>Characters of the normal font, each dot as 2 × 2 in a place of 12 × 16.</summary>
    public static void Large(bool[,] dots, string text, int left, int top)
    {
        for (var i = 0; i < text.Length; i++)
        {
            for (var row = 0; row < 2 * DotFont.GlyphRows; row++)
            {
                for (var column = 0; column < 2 * DotFont.GlyphColumns; column++)
                {
                    dots[top + 1 + row, left + (i * 12) + 1 + column] = DotFont.IsSet(text[i], column / 2, row / 2);
                }
            }
        }
    }

    /// <summary>Characters in places of 8 × 12; a blank takes 5 dots, a colon and a point 4.</summary>
    public static void Narrow(bool[,] dots, string text, int left, int top)
    {
        foreach (var character in text)
        {
            var isPoint = character is '.' or ':';
            for (var row = 0; row < DotFont.GlyphRows; row++)
            {
                for (var column = 0; column < DotFont.GlyphColumns; column++)
                {
                    if (character != ' ' && DotFont.IsSet(character, column, row))
                    {
                        dots[top + 2 + row, left + (isPoint ? 0 : 1) + column] = true;
                    }
                }
            }

            left += isPoint ? 4 : character == ' ' ? 5 : 8;
        }
    }

    public static void Invert(bool[,] dots, int left, int top, int width, int height)
    {
        for (var y = top; y < top + height; y++)
        {
            for (var x = left; x < left + width; x++)
            {
                dots[y, x] ^= true;
            }
        }
    }

    public static void Underline(bool[,] dots, int left, int top, int width)
    {
        for (var x = left; x < left + width; x++)
        {
            dots[top, x] = true;
        }
    }

    private static string Text(bool[,] dots) => string.Join('\n', Enumerable.Range(0, dots.GetLength(0))
        .Select(row => string.Concat(Enumerable.Range(0, dots.GetLength(1)).Select(column => dots[row, column] ? '#' : '.'))));
}
