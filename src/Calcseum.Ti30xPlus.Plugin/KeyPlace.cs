using Avalonia;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>The colours of the keys (D1); their exact shades are the matter of story 7.</summary>
internal enum KeyColor
{
    Dark,
    Light,
    Grey,
    White,
}

/// <summary>A key in the plain drawing, after the photo of the device (D1 of ti30x-behaviour.md).</summary>
/// <param name="Label">The label on the key face.</param>
/// <param name="Second">The second function, printed above the key; empty if there is none.</param>
internal sealed record KeyPlace(Ti30xKey Key, string Label, string Second, Rect Area, KeyColor Color)
{
    private const double Left = 40;
    private const double ColumnWidth = (CaseDrawing.DrawingWidth - (2 * Left)) / 5;
    private const double FirstCenterY = 455;
    private const double RowDistance = 112;
    private const double KeyWidth = 96;
    private const double KeyHeight = 58;

    /// <summary>The keys from top to bottom, each row from left to right; the arrow pad takes the columns 4 and 5 of the
    /// rows 1 and 2.</summary>
    public static IReadOnlyList<KeyPlace> All { get; } = CreateAll();

    private static List<KeyPlace> CreateAll()
    {
        (Ti30xKey Key, string Label, string Second, KeyColor Color)[][] rows =
        [
            [(Ti30xKey.Second, "2nd", "", KeyColor.Light), (Ti30xKey.Mode, "mode", "quit", KeyColor.Dark),
                (Ti30xKey.Delete, "delete", "insert", KeyColor.Dark)],
            [(Ti30xKey.Logarithm, "ln log", "", KeyColor.Dark), (Ti30xKey.Math, "math", "", KeyColor.Dark),
                (Ti30xKey.Data, "data", "stat-reg/distr", KeyColor.Dark)],
            [(Ti30xKey.PowerOfE, "e□ 10□", "", KeyColor.Dark), (Ti30xKey.Exponent, "EE", "", KeyColor.Dark),
                (Ti30xKey.Probability, "! nCr nPr", "random", KeyColor.Dark),
                (Ti30xKey.Table, "table", "expr-eval", KeyColor.Dark), (Ti30xKey.Clear, "clear", "", KeyColor.Dark)],
            [(Ti30xKey.Pi, "π e i", "complex", KeyColor.Dark), (Ti30xKey.Sine, "sin sin⁻¹", "", KeyColor.Dark),
                (Ti30xKey.Cosine, "cos cos⁻¹", "", KeyColor.Dark), (Ti30xKey.Tangent, "tan tan⁻¹", "", KeyColor.Dark),
                (Ti30xKey.Divide, "÷", "%", KeyColor.Grey)],
            [(Ti30xKey.Power, "x□", "ⁿ√", KeyColor.Dark), (Ti30xKey.Fraction, "□/□", "1/□", KeyColor.Dark),
                (Ti30xKey.OpenParenthesis, "(", "constants", KeyColor.Dark),
                (Ti30xKey.CloseParenthesis, ")", "op", KeyColor.Dark), (Ti30xKey.Multiply, "×", "set op", KeyColor.Grey)],
            [(Ti30xKey.Square, "x²", "√", KeyColor.Dark), (Ti30xKey.Digit7, "7", "U □/□", KeyColor.White),
                (Ti30xKey.Digit8, "8", "convert", KeyColor.White), (Ti30xKey.Digit9, "9", "base n", KeyColor.White),
                (Ti30xKey.Subtract, "−", "◂◐", KeyColor.Grey)],
            [(Ti30xKey.Variable, "x abcd yzt", "clear var", KeyColor.Dark), (Ti30xKey.Digit4, "4", "D", KeyColor.White),
                (Ti30xKey.Digit5, "5", "E", KeyColor.White), (Ti30xKey.Digit6, "6", "F", KeyColor.White),
                (Ti30xKey.Add, "+", "◑▸", KeyColor.Grey)],
            [(Ti30xKey.Store, "sto→", "recall", KeyColor.Dark), (Ti30xKey.Digit1, "1", "A", KeyColor.White),
                (Ti30xKey.Digit2, "2", "B", KeyColor.White), (Ti30xKey.Digit3, "3", "C", KeyColor.White),
                (Ti30xKey.Toggle, "◂▸≈", "f◂▸d", KeyColor.Grey)],
            [(Ti30xKey.On, "on", "off", KeyColor.Dark), (Ti30xKey.Digit0, "0", "reset", KeyColor.White),
                (Ti30xKey.DecimalPoint, ".", ",", KeyColor.White), (Ti30xKey.Negative, "(−)", "answer", KeyColor.White),
                (Ti30xKey.Enter, "enter", "", KeyColor.Grey)],
        ];

        var all = new List<KeyPlace>();
        for (var row = 0; row < rows.Length; row++)
        {
            for (var column = 0; column < rows[row].Length; column++)
            {
                var (key, label, second, color) = rows[row][column];
                all.Add(new KeyPlace(key, label, second, Place(row, column), color));
            }

            if (row == 0)
            {
                all.AddRange(ArrowPad());
            }
        }

        return all;
    }

    private static Rect Place(int row, int column) => new(
        Left + ((column + 0.5) * ColumnWidth) - (KeyWidth / 2), FirstCenterY + (row * RowDistance) - (KeyHeight / 2),
        KeyWidth, KeyHeight);

    /// <summary>The four arrows around the middle of the columns 4 and 5 of the first two rows.</summary>
    private static IEnumerable<KeyPlace> ArrowPad()
    {
        const double width = 84;
        const double height = 50;
        var center = new Point(Left + (4 * ColumnWidth), FirstCenterY + (RowDistance / 2));
        Rect At(double dx, double dy) => new(center.X + dx - (width / 2), center.Y + dy - (height / 2), width, height);

        yield return new KeyPlace(Ti30xKey.Left, "◀", "", At(-width, 0), KeyColor.Dark);
        yield return new KeyPlace(Ti30xKey.Right, "▶", "", At(width, 0), KeyColor.Dark);
        yield return new KeyPlace(Ti30xKey.Up, "▲", "", At(0, -RowDistance / 2), KeyColor.Dark);
        yield return new KeyPlace(Ti30xKey.Down, "▼", "", At(0, RowDistance / 2), KeyColor.Dark);
    }
}
