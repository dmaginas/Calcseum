using Avalonia;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>A key with the place of its opening in the drawing (hp48gx-look.md, Keys).</summary>
/// <param name="Label">The label on the key, or the letter beside a menu key: the name for tests and screen readers.</param>
public sealed record KeyPlace(Hp48gxKey Key, Rect Area, string Label)
{
    /// <summary>What the cap leaves free of its opening.</summary>
    private static readonly Thickness Gap = new(7, 10, 3, 3);

    /// <summary>The upper edges of the rows.</summary>
    private static readonly double[] Rows = [690, 806.5, 923, 1036, 1151.5, 1266.5, 1382, 1496.5, 1612];

    /// <summary>The left edges in the rows with six keys.</summary>
    private static readonly double[] NarrowPlaces = [72, 189, 306.5, 424, 541, 658.5];

    /// <summary>The left edges in the rows with five keys.</summary>
    private static readonly double[] WidePlaces = [72, 205.5, 348, 490.5, 632.5];

    /// <summary>The keys from top to bottom, each row from left to right.</summary>
    public static IReadOnlyList<KeyPlace> All { get; } =
    [
        Narrow(Hp48gxKey.A, 0, 0, "A"),
        Narrow(Hp48gxKey.B, 0, 1, "B"),
        Narrow(Hp48gxKey.C, 0, 2, "C"),
        Narrow(Hp48gxKey.D, 0, 3, "D"),
        Narrow(Hp48gxKey.E, 0, 4, "E"),
        Narrow(Hp48gxKey.F, 0, 5, "F"),
        Narrow(Hp48gxKey.Mth, 1, 0, "MTH"),
        Narrow(Hp48gxKey.Prg, 1, 1, "PRG"),
        Narrow(Hp48gxKey.Cst, 1, 2, "CST"),
        Narrow(Hp48gxKey.Var, 1, 3, "VAR"),
        Narrow(Hp48gxKey.Up, 1, 4, "▲"),
        Narrow(Hp48gxKey.Nxt, 1, 5, "NXT"),
        Narrow(Hp48gxKey.Tick, 2, 0, "'"),
        Narrow(Hp48gxKey.Sto, 2, 1, "STO"),
        Narrow(Hp48gxKey.Eval, 2, 2, "EVAL"),
        Narrow(Hp48gxKey.Left, 2, 3, "◀"),
        Narrow(Hp48gxKey.Down, 2, 4, "▼"),
        Narrow(Hp48gxKey.Right, 2, 5, "▶"),
        Narrow(Hp48gxKey.Sin, 3, 0, "SIN"),
        Narrow(Hp48gxKey.Cos, 3, 1, "COS"),
        Narrow(Hp48gxKey.Tan, 3, 2, "TAN"),
        Narrow(Hp48gxKey.SquareRoot, 3, 3, "√x"),
        Narrow(Hp48gxKey.Power, 3, 4, "yˣ"),
        Narrow(Hp48gxKey.Reciprocal, 3, 5, "1/x"),
        new(Hp48gxKey.Enter, new Rect(FindCorner(NarrowPlaces, 4, 0), new Size(204, 67)), "ENTER"),
        Narrow(Hp48gxKey.ChangeSign, 4, 2, "+/−"),
        Narrow(Hp48gxKey.EnterExponent, 4, 3, "EEX"),
        Narrow(Hp48gxKey.Delete, 4, 4, "DEL"),
        Narrow(Hp48gxKey.Backspace, 4, 5, "⇐"),
        Wide(Hp48gxKey.Alpha, 5, 0, "α"),
        Wide(Hp48gxKey.Digit7, 5, 1, "7"),
        Wide(Hp48gxKey.Digit8, 5, 2, "8"),
        Wide(Hp48gxKey.Digit9, 5, 3, "9"),
        Wide(Hp48gxKey.Divide, 5, 4, "÷"),
        Wide(Hp48gxKey.LeftShift, 6, 0, "↰"),
        Wide(Hp48gxKey.Digit4, 6, 1, "4"),
        Wide(Hp48gxKey.Digit5, 6, 2, "5"),
        Wide(Hp48gxKey.Digit6, 6, 3, "6"),
        Wide(Hp48gxKey.Multiply, 6, 4, "×"),
        Wide(Hp48gxKey.RightShift, 7, 0, "↱"),
        Wide(Hp48gxKey.Digit1, 7, 1, "1"),
        Wide(Hp48gxKey.Digit2, 7, 2, "2"),
        Wide(Hp48gxKey.Digit3, 7, 3, "3"),
        Wide(Hp48gxKey.Subtract, 7, 4, "−"),
        Wide(Hp48gxKey.On, 8, 0, "ON"),
        Wide(Hp48gxKey.Digit0, 8, 1, "0"),
        Wide(Hp48gxKey.Point, 8, 2, "."),
        Wide(Hp48gxKey.Space, 8, 3, "SPC"),
        Wide(Hp48gxKey.Add, 8, 4, "+"),
    ];

    /// <summary>The place of the cap while nothing presses the key.</summary>
    public Rect Cap => Area.Deflate(Gap);

    private static KeyPlace Narrow(Hp48gxKey key, int row, int column, string label) =>
        new(key, new Rect(FindCorner(NarrowPlaces, row, column), new Size(86, row == 0 ? 58 : 67)), label);

    /// <summary>The first key in the rows with five keys is as narrow as those above.</summary>
    private static KeyPlace Wide(Hp48gxKey key, int row, int column, string label) =>
        new(key, new Rect(FindCorner(WidePlaces, row, column), new Size(column == 0 ? 86 : 111, 67)), label);

    private static Point FindCorner(double[] places, int row, int column) => new(places[column], Rows[row]);
}
