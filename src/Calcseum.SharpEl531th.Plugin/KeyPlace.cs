using Avalonia;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>A key in the plain drawing, given by its row and its place there, both from 0.</summary>
/// <param name="RowLength">The number of keys in this row, which share its width.</param>
/// <param name="Second">The orange label for 2ndF, above the key: on the left, or in the middle without a label for ALPHA.</param>
/// <param name="Alpha">The green label for ALPHA and the statistics, above the key: on the right, or in the middle without a label for 2ndF.</param>
/// <param name="Below">A second name of the key itself, below it.</param>
public sealed record KeyPlace(
    El531thKey Key, string Label, int Row, int Column, int RowLength, string Second, string Alpha, string Below)
{
    private const double Left = 40;
    private const double RowWidth = CaseDrawing.DrawingWidth - (2 * Left);
    private const double FirstCenterY = 465;
    private const double RowDistance = 121;
    private const double Height = 62;
    private const double LargestWidth = 116;
    private const double WidthShare = 0.82;

    /// <summary>The keys from top to bottom, each row from left to right (el531th-behaviour.md, Keys).</summary>
    public static IReadOnlyList<KeyPlace> All { get; } = CreateAll(
        [
            new(El531thKey.Home, "HOME"),
            new(El531thKey.OnClear, "ON/C", "OFF"),
            new(El531thKey.Left, "◀"),
            new(El531thKey.Right, "▶"),
            new(El531thKey.Up, "▲"),
            new(El531thKey.Down, "▼"),
            new(El531thKey.SecondFunction, "2ndF"),
            new(El531thKey.Mode, "MODE", "CA"),
        ],
        [
            new(El531thKey.Alpha, "ALPHA", "STAT VAR"),
            new(El531thKey.SetUp, "SET UP"),
            new(El531thKey.Delete, "DEL", "INS"),
            new(El531thKey.Reset, "RESET"),
        ],
        [
            new(El531thKey.Hyperbolic, "hyp", "arc hyp", "NOT"),
            new(El531thKey.Sine, "sin", "sin⁻¹", "AND"),
            new(El531thKey.Cosine, "cos", "cos⁻¹", "OR"),
            new(El531thKey.Tangent, "tan", "tan⁻¹", "XOR"),
            new(El531thKey.Pi, "π", "DRG▶", "XNOR"),
            new(El531thKey.AngularUnit, "DRG"),
        ],
        [
            new(El531thKey.Power, "yˣ", "ˣ√", "A"),
            new(El531thKey.SquareRoot, "√", "", "B"),
            new(El531thKey.Square, "x²", "x⁻¹", "C"),
            new(El531thKey.Cube, "x³", "³√", "D"),
            new(El531thKey.Logarithm, "log", "10ˣ", "E"),
            new(El531thKey.NaturalLogarithm, "ln", "eˣ", "F"),
        ],
        [
            new(El531thKey.Exponent, "Exp", "←,→"),
            new(El531thKey.Fraction, "a b/c", "d/c"),
            new(El531thKey.Sexagesimal, "D°M'S", "↔DEG"),
            new(El531thKey.Recall, "RCL", "", "X"),
            new(El531thKey.Store, "STO", ",", "Y", "(x,y)"),
            new(El531thKey.MemoryAdd, "M+", "M−", "M", "DATA  CD"),
        ],
        [
            new(El531thKey.Digit7, "7", "RANDOM", "ȳ"),
            new(El531thKey.Digit8, "8", "→rθ", "sy"),
            new(El531thKey.Digit9, "9", "→xy", "σy"),
            new(El531thKey.OpenParenthesis, "(", "x'", "a"),
            new(El531thKey.CloseParenthesis, ")", "y'", "b"),
        ],
        [
            new(El531thKey.Digit4, "4", "n!", "x̄"),
            new(El531thKey.Digit5, "5", "nCr", "sx"),
            new(El531thKey.Digit6, "6", "nPr", "σx"),
            new(El531thKey.Multiply, "×", "▶HEX", "c"),
            new(El531thKey.Divide, "÷", "▶BIN", "r"),
        ],
        [
            new(El531thKey.Digit1, "1", "%", "Σxy"),
            new(El531thKey.Digit2, "2", "", "Σy"),
            new(El531thKey.Digit3, "3", "", "Σy²"),
            new(El531thKey.Add, "+", "▶PEN"),
            new(El531thKey.Subtract, "−", "▶OCT"),
        ],
        [
            new(El531thKey.Digit0, "0", "MDF", "n"),
            new(El531thKey.DecimalPoint, ".", "", "Σx"),
            new(El531thKey.ChangeSign, "+/−", "M-CLR", "Σx²", "NEG"),
            new(El531thKey.Equals, "=", "▶DEC", "ANS", "ENT"),
        ]);

    public Rect Area
    {
        get
        {
            var distance = RowWidth / RowLength;
            var width = Math.Min(distance * WidthShare, LargestWidth);
            return new(
                Left + ((Column + 0.5) * distance) - (width / 2), FirstCenterY + (Row * RowDistance) - (Height / 2),
                width, Height);
        }
    }

    private static List<KeyPlace> CreateAll(params KeyLabels[][] rows) =>
        rows.SelectMany((keys, row) => keys.Select((key, column) => new KeyPlace(
            key.Key, key.Label, row, column, keys.Length, key.Second, key.Alpha, key.Below))).ToList();

    private sealed record KeyLabels(
        El531thKey Key, string Label, string Second = "", string Alpha = "", string Below = "");
}
