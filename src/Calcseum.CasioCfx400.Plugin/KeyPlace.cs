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
public sealed record KeyPlace(Cfx400Key Key, string Label, string F1, string F2, string BaseN, Rect Area)
{
    private const double KeyWidth = 92;
    private const double KeyHeight = 80;
    private static readonly double[] ColumnCenters = [117, 213, 309, 405];
    private static readonly double[] RowCenters = [292, 380, 468, 556];

    /// <summary>The keys from top to bottom, each row from left to right (p. 4, p. 8).</summary>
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
        Create(Cfx400Key.Equals, "=", "(", ")", "", 2, 3), // = has no base-n label.
        Create(Cfx400Key.Add, "+", "M+", "%", "OR", 3, 3),
    ];

    /// <summary>B and C at the left, L and A at the right, each the upper one first (p. 2).</summary>
    public static IReadOnlyList<KeyPlace> Buttons { get; } =
    [
        new(Cfx400Key.B, "B", "", "", "", new Rect(0, 105, 30, 70)),
        new(Cfx400Key.C, "C", "", "", "", new Rect(0, 465, 30, 70)),
        new(Cfx400Key.L, "L", "", "", "", new Rect(490, 105, 30, 70)),
        new(Cfx400Key.A, "A", "", "", "", new Rect(490, 465, 30, 70)),
    ];

    public bool IsButton => Key >= Cfx400Key.B;

    private static KeyPlace Create(Cfx400Key key, string label, string f1, string f2, string baseN, int column, int row) =>
        new(key, label, f1, f2, baseN, new Rect(
            ColumnCenters[column] - KeyWidth / 2, RowCenters[row] - KeyHeight / 2, KeyWidth, KeyHeight));
}
