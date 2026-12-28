using Avalonia;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// A calculator key in the grid of 4 × 4 below the display, with its four labels (cfx400-behaviour.md, Calculator keys),
/// or a button at a side of the case. Column and row count from the top left, both from 0.
/// </summary>
/// <param name="Label">The main label; it also names the key for tests and screen readers.</param>
/// <param name="F1">The label at the upper left, or the one label above the key in the middle if it equals F2.</param>
/// <param name="F2">The label at the upper right.</param>
/// <param name="BaseN">The label at the lower right, for the base-n mode.</param>
/// <param name="Area">Where a press counts, in the units of the drawing.</param>
public sealed record KeyPlace(Cfx400Key Key, string Label, string F1, string F2, string BaseN, Rect Area)
{
    /// <summary>The radius of the outer corners of C, L, and A (cfx400-look.md, Buttons).</summary>
    public const double ButtonRadius = 4;

    /// <summary>The round pusher of B: diameter 10, centre y 60, standing out from x −8 to 0 (cfx400-look.md, Buttons).</summary>
    public const double PusherRadius = 5;

    public static readonly Point PusherCenter = new(-3, 60);

    /// <summary>The keys from top to bottom, each row from left to right (p. 4, p. 8; the brackets: cfx400-look.md, Keys).</summary>
    public static IReadOnlyList<KeyPlace> Keys { get; } =
    [
        Create(Cfx400Key.Digit7, "7", "+/−", "+/−", "DEC", 0, 0),
        Create(Cfx400Key.Digit8, "8", "1/x", "x!", "BIN", 1, 0),
        Create(Cfx400Key.Digit9, "9", "√", "x²", "OCT", 2, 0),
        Create(Cfx400Key.Divide, "÷", "MR", "DEG", "HEX", 3, 0),
        Create(Cfx400Key.Digit4, "4", "log", "10ˣ", "E", 0, 1),
        Create(Cfx400Key.Digit5, "5", "ln", "eˣ", "F", 1, 1),
        Create(Cfx400Key.Digit6, "6", "xʸ", "x^(1/y)", "XOR", 2, 1),
        Create(Cfx400Key.Multiply, "×", "Min", "RAD", "AND", 3, 1),
        Create(Cfx400Key.Digit1, "1", "sin", "sin⁻¹", "B", 0, 2),
        Create(Cfx400Key.Digit2, "2", "cos", "cos⁻¹", "C", 1, 2),
        Create(Cfx400Key.Digit3, "3", "tan", "tan⁻¹", "D", 2, 2),
        Create(Cfx400Key.Subtract, "−", "M−", "GRA", "NEG", 3, 2),
        Create(Cfx400Key.Digit0, "0", "°′″", "←", "A", 0, 3),
        Create(Cfx400Key.Point, ".", "EXP", "π", "EXP", 1, 3),
        Create(Cfx400Key.Equals, "=", "[", "]", "", 2, 3), // = has no base-n label.
        Create(Cfx400Key.Add, "+", "M+", "%", "OR", 3, 3),
    ];

    /// <summary>
    /// B and C at the left, L and A at the right, each the upper one first (p. 2). A press counts also on the case
    /// beside a button, up to 20 inside it, so that the small buttons are easy to hit: own choice.
    /// </summary>
    public static IReadOnlyList<KeyPlace> Buttons { get; } =
    [
        CreateButton(Cfx400Key.B, new Rect(-10, 48, 30, 24)),
        CreateButton(Cfx400Key.C, new Rect(-20, 126, 42, 38)),
        CreateButton(Cfx400Key.L, new Rect(318, 43, 42, 38)),
        CreateButton(Cfx400Key.A, new Rect(318, 131, 42, 38)),
    ];

    public bool IsButton => Key >= Cfx400Key.B;

    /// <summary>The key or the button in the units of cfx400-look.md.</summary>
    public Rect LookPlace => Area.Translate(new Vector(-CaseDrawing.Origin, 0));

    /// <summary>
    /// The visible part of a button that stands out of the case, in the units of cfx400-look.md (Buttons). C, L, and A
    /// are 20 × 38, L centred at y 62: own choice. For B, the box round its pusher.
    /// </summary>
    public static Rect LookArea(Cfx400Key button) => button switch
    {
        Cfx400Key.B => new Rect(PusherCenter.X - PusherRadius, PusherCenter.Y - PusherRadius, 2 * PusherRadius, 2 * PusherRadius),
        Cfx400Key.C => new Rect(-20, 126, 20, 38),
        Cfx400Key.L => new Rect(340, 43, 20, 38),
        Cfx400Key.A => new Rect(340, 131, 20, 38),
        _ => throw new ArgumentOutOfRangeException(nameof(button), button, "Not a button of the case."),
    };

    /// <summary>A cell of the grid, between its lines (cfx400-look.md, Keys).</summary>
    private static KeyPlace Create(Cfx400Key key, string label, string f1, string f2, string baseN, int column, int row)
    {
        var (columns, rows) = (CaseDrawing.GridColumns, CaseDrawing.GridRows);
        var cell = new Rect(new Point(columns[column], rows[row]), new Point(columns[column + 1], rows[row + 1]));
        return new(key, label, f1, f2, baseN, cell.Translate(new Vector(CaseDrawing.Origin, 0)));
    }

    private static KeyPlace CreateButton(Cfx400Key key, Rect area) =>
        new(key, key.ToString(), "", "", "", area.Translate(new Vector(CaseDrawing.Origin, 0)));
}
