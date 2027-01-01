using Avalonia;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>The colours of the keys (ti30x-look.md, Colours).</summary>
internal enum KeyColor
{
    Dark,
    Light,
    Grey,
    White,
}

/// <summary>A key in the drawing (ti30x-look.md, Keys).</summary>
/// <param name="Label">The text form of the label on the key.</param>
/// <param name="Second">The text form of the second function, printed above the key; empty if there is none.</param>
/// <param name="Cap">The cap with its round corners; of an arrow key, the bounds of its quarter of the pad.</param>
internal sealed record KeyPlace(Ti30xKey Key, string Label, string Second, RoundedRect Cap, KeyColor Color)
{
    private const double KeyWidth = 93;
    private const double KeyHeight = 69;
    private const double KeyRadius = 9;
    private const double WhiteKeyHeight = 77;
    private const double WhiteKeyRadius = 8;

    /// <summary>The radius at the four outer corners of the block of white keys.</summary>
    private const double BlockRadius = 20;

    private static readonly double[] ColumnEdges = [102.5, 228.7, 355, 481.3, 607];
    private static readonly double[] RowEdges = [690, 791, 892, 992, 1093, 1194, 1295, 1396, 1496];

    /// <summary>The upper edges of the white keys, from the sixth row on.</summary>
    private static readonly double[] WhiteRowEdges = [1193, 1304.5, 1415.5, 1526.5];

    public Rect Area => Cap.Rect;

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
                all.Add(new KeyPlace(key, label, second, Place(key, row, column, color), color));
            }

            if (row == 0)
            {
                all.AddRange(CreateArrows());
            }
        }

        return all;
    }

    private static RoundedRect Place(Ti30xKey key, int row, int column, KeyColor color)
    {
        var x = ColumnEdges[column];
        if (color != KeyColor.White)
        {
            return new RoundedRect(new Rect(x, RowEdges[row], KeyWidth, KeyHeight), KeyRadius);
        }

        double Radius(Ti30xKey corner) => key == corner ? BlockRadius : WhiteKeyRadius;
        return new RoundedRect(
            new Rect(x, WhiteRowEdges[row - 5], KeyWidth, WhiteKeyHeight), Radius(Ti30xKey.Digit7), Radius(Ti30xKey.Digit9),
            Radius(Ti30xKey.Negative), Radius(Ti30xKey.Digit0));
    }

    private static IEnumerable<KeyPlace> CreateArrows()
    {
        (Ti30xKey Key, string Label)[] arrows =
            [(Ti30xKey.Left, "◀"), (Ti30xKey.Right, "▶"), (Ti30xKey.Up, "▲"), (Ti30xKey.Down, "▼")];
        return arrows.Select(arrow =>
            new KeyPlace(arrow.Key, arrow.Label, "", new RoundedRect(ArrowPad.FindArea(arrow.Key)), KeyColor.Grey));
    }
}
