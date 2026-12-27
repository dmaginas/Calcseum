using Avalonia;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>
/// A key in the drawing with its labels: on it, above it for the left and the right shift key, and beside it for α
/// (hp48gx-behaviour.md, section 1). The labels that open only a menu have no text for the left shift key.
/// </summary>
public sealed record KeyPlace(Hp48gxKey Key, Rect Area, string Label, string LeftShift, string RightShift, string Alpha)
{
    private const double FirstRow = 245;
    private const double RowDistance = 61;
    private const double Height = 31;

    /// <summary>The rows with six keys.</summary>
    private const double NarrowDistance = 54;
    private const double NarrowWidth = 38;

    /// <summary>The rows with five keys.</summary>
    private const double WideDistance = 64.8;
    private const double WideWidth = 48;

    private const double Left = 18;

    /// <summary>The keys from top to bottom, each row from left to right.</summary>
    public static IReadOnlyList<KeyPlace> All { get; } =
    [
        Narrow(Hp48gxKey.A, 0, 0, "", alpha: "A"),
        Narrow(Hp48gxKey.B, 0, 1, "", alpha: "B"),
        Narrow(Hp48gxKey.C, 0, 2, "", alpha: "C"),
        Narrow(Hp48gxKey.D, 0, 3, "", alpha: "D"),
        Narrow(Hp48gxKey.E, 0, 4, "", alpha: "E"),
        Narrow(Hp48gxKey.F, 0, 5, "", alpha: "F"),
        Narrow(Hp48gxKey.Mth, 1, 0, "MTH", "RAD", "POLAR", "G"),
        Narrow(Hp48gxKey.Prg, 1, 1, "PRG", "", "CHARS", "H"),
        Narrow(Hp48gxKey.Cst, 1, 2, "CST", "", "MODES", "I"),
        Narrow(Hp48gxKey.Var, 1, 3, "VAR", "", "MEMORY", "J"),
        Narrow(Hp48gxKey.Up, 1, 4, "▲", "", "STACK", "K"),
        Narrow(Hp48gxKey.Nxt, 1, 5, "NXT", "PREV", "MENU", "L"),
        Narrow(Hp48gxKey.Tick, 2, 0, "'", "UP", "HOME", "M"),
        Narrow(Hp48gxKey.Sto, 2, 1, "STO", "DEF", "RCL", "N"),
        Narrow(Hp48gxKey.Eval, 2, 2, "EVAL", "→NUM", "UNDO", "O"),
        Narrow(Hp48gxKey.Left, 2, 3, "◀", "PICTURE", "", "P"),
        Narrow(Hp48gxKey.Down, 2, 4, "▼", "VIEW", "", "Q"),
        Narrow(Hp48gxKey.Right, 2, 5, "▶", "SWAP", "", "R"),
        Narrow(Hp48gxKey.Sin, 3, 0, "SIN", "ASIN", "∂", "S"),
        Narrow(Hp48gxKey.Cos, 3, 1, "COS", "ACOS", "∫", "T"),
        Narrow(Hp48gxKey.Tan, 3, 2, "TAN", "ATAN", "Σ", "U"),
        Narrow(Hp48gxKey.SquareRoot, 3, 3, "√x", "x²", "ˣ√y", "V"),
        Narrow(Hp48gxKey.Power, 3, 4, "yˣ", "10ˣ", "LOG", "W"),
        Narrow(Hp48gxKey.Reciprocal, 3, 5, "1/x", "eˣ", "LN", "X"),
        Narrow(Hp48gxKey.Enter, 4, 0, "ENTER", "EQUATION", "MATRIX", columns: 2),
        Narrow(Hp48gxKey.ChangeSign, 4, 2, "+/−", "EDIT", "CMD", "Y"),
        Narrow(Hp48gxKey.EnterExponent, 4, 3, "EEX", "PURG", "ARG", "Z"),
        Narrow(Hp48gxKey.Delete, 4, 4, "DEL", "CLEAR"),
        Narrow(Hp48gxKey.Backspace, 4, 5, "⇐", "DROP"),
        Wide(Hp48gxKey.Alpha, 5, 0, "α", "USER", "ENTRY"),
        Wide(Hp48gxKey.Digit7, 5, 1, "7", "", "SOLVE"),
        Wide(Hp48gxKey.Digit8, 5, 2, "8", "", "PLOT"),
        Wide(Hp48gxKey.Digit9, 5, 3, "9", "", "SYMBOLIC"),
        Wide(Hp48gxKey.Divide, 5, 4, "÷", "( )", "#"),
        Wide(Hp48gxKey.LeftShift, 6, 0, "↰"),
        Wide(Hp48gxKey.Digit4, 6, 1, "4", "", "TIME"),
        Wide(Hp48gxKey.Digit5, 6, 2, "5", "", "STAT"),
        Wide(Hp48gxKey.Digit6, 6, 3, "6", "", "UNITS"),
        Wide(Hp48gxKey.Multiply, 6, 4, "×", "[ ]", "_"),
        Wide(Hp48gxKey.RightShift, 7, 0, "↱"),
        Wide(Hp48gxKey.Digit1, 7, 1, "1", "", "I/O"),
        Wide(Hp48gxKey.Digit2, 7, 2, "2", "", "LIBRARY"),
        Wide(Hp48gxKey.Digit3, 7, 3, "3", "", "EQ LIB"),
        Wide(Hp48gxKey.Subtract, 7, 4, "−", "« »", "\" \""),
        Wide(Hp48gxKey.On, 8, 0, "ON", "CONT", "OFF"),
        Wide(Hp48gxKey.Digit0, 8, 1, "0", "=", "→"),
        Wide(Hp48gxKey.Point, 8, 2, ".", ",", "↵"),
        Wide(Hp48gxKey.Space, 8, 3, "SPC", "π", "∠"),
        Wide(Hp48gxKey.Add, 8, 4, "+", "{ }", ":"),
    ];

    /// <summary>The room for the labels above the key.</summary>
    public double LabelWidth => Area.Width + 14;

    private static KeyPlace Narrow(
        Hp48gxKey key, int row, int column, string label, string left = "", string right = "", string alpha = "", int columns = 1) =>
        new(key, FindArea(row, column, NarrowDistance, NarrowWidth, columns), label, left, right, alpha);

    private static KeyPlace Wide(Hp48gxKey key, int row, int column, string label, string left = "", string right = "") =>
        new(key, FindArea(row, column, WideDistance, WideWidth, 1), label, left, right, "");

    private static Rect FindArea(int row, int column, double distance, double width, int columns) =>
        new(
            Left + (column * distance) + ((distance - width) / 2), FirstRow + (row * RowDistance) - (Height / 2),
            width + ((columns - 1) * distance), Height);
}
