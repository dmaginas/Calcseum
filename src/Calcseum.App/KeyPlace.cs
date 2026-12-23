using Avalonia;
using Calcseum.Hp35;

namespace Calcseum.App;

public enum KeyColor
{
    Black,
    Grey,
    Blue,
    Light,
}

/// <summary>A key in the drawing: X and Y are the centre of its opening in the case (hp35-look.md, Keys).</summary>
public sealed record KeyPlace(Hp35Key Key, string Label, double X, double Y, double Width, KeyColor Color)
{
    private const double SmallWidth = 112;
    private const double EnterWidth = 315;
    private const double DigitWidth = 164;
    private const double Height = 100;

    /// <summary>From this row on, the labels are on the keys; ENTER↑ is the only one above it.</summary>
    private const double FirstRowWithLabelsOnKeys = 1506;

    /// <summary>The keys from top to bottom, each row from left to right (manual, cover).</summary>
    public static IReadOnlyList<KeyPlace> All { get; } =
    [
        new(Hp35Key.Power, "x^y", 329, 682, SmallWidth, KeyColor.Black),
        new(Hp35Key.CommonLogarithm, "log", 537, 682, SmallWidth, KeyColor.Black),
        new(Hp35Key.NaturalLogarithm, "ln", 745, 682, SmallWidth, KeyColor.Black),
        new(Hp35Key.Exponential, "e^x", 953, 682, SmallWidth, KeyColor.Black),
        new(Hp35Key.Clear, "CLR", 1161, 682, SmallWidth, KeyColor.Blue),
        new(Hp35Key.SquareRoot, "√x", 329, 888, SmallWidth, KeyColor.Black),
        new(Hp35Key.Arc, "arc", 537, 888, SmallWidth, KeyColor.Grey),
        new(Hp35Key.Sine, "sin", 745, 888, SmallWidth, KeyColor.Grey),
        new(Hp35Key.Cosine, "cos", 953, 888, SmallWidth, KeyColor.Grey),
        new(Hp35Key.Tangent, "tan", 1161, 888, SmallWidth, KeyColor.Grey),
        new(Hp35Key.Reciprocal, "1/x", 329, 1094, SmallWidth, KeyColor.Black),
        new(Hp35Key.ExchangeXY, "x⇄y", 537, 1094, SmallWidth, KeyColor.Black),
        new(Hp35Key.RollDown, "R↓", 745, 1094, SmallWidth, KeyColor.Black),
        new(Hp35Key.Store, "STO", 953, 1094, SmallWidth, KeyColor.Black),
        new(Hp35Key.Recall, "RCL", 1161, 1094, SmallWidth, KeyColor.Black),
        new(Hp35Key.Enter, "ENTER↑", 431, 1300, EnterWidth, KeyColor.Blue),
        new(Hp35Key.ChangeSign, "CH S", 745, 1300, SmallWidth, KeyColor.Blue),
        new(Hp35Key.EnterExponent, "E EX", 953, 1300, SmallWidth, KeyColor.Blue),
        new(Hp35Key.ClearX, "CL x", 1161, 1300, SmallWidth, KeyColor.Blue),
        new(Hp35Key.Subtract, "−", 318, 1506, SmallWidth, KeyColor.Blue),
        new(Hp35Key.Digit7, "7", 555, 1506, DigitWidth, KeyColor.Light),
        new(Hp35Key.Digit8, "8", 846, 1506, DigitWidth, KeyColor.Light),
        new(Hp35Key.Digit9, "9", 1137, 1506, DigitWidth, KeyColor.Light),
        new(Hp35Key.Add, "+", 318, 1712, SmallWidth, KeyColor.Blue),
        new(Hp35Key.Digit4, "4", 555, 1712, DigitWidth, KeyColor.Light),
        new(Hp35Key.Digit5, "5", 846, 1712, DigitWidth, KeyColor.Light),
        new(Hp35Key.Digit6, "6", 1137, 1712, DigitWidth, KeyColor.Light),
        new(Hp35Key.Multiply, "×", 318, 1918, SmallWidth, KeyColor.Blue),
        new(Hp35Key.Digit1, "1", 555, 1918, DigitWidth, KeyColor.Light),
        new(Hp35Key.Digit2, "2", 846, 1918, DigitWidth, KeyColor.Light),
        new(Hp35Key.Digit3, "3", 1137, 1918, DigitWidth, KeyColor.Light),
        new(Hp35Key.Divide, "÷", 318, 2124, SmallWidth, KeyColor.Blue),
        new(Hp35Key.Digit0, "0", 555, 2124, DigitWidth, KeyColor.Light),
        new(Hp35Key.DecimalPoint, ".", 846, 2124, DigitWidth, KeyColor.Light),
        new(Hp35Key.Pi, "π", 1137, 2124, DigitWidth, KeyColor.Light),
    ];

    public Rect Opening => new(X - Width / 2, Y - Height / 2, Width, Height);

    public bool HasLabelOnKey => Key == Hp35Key.Enter || Y >= FirstRowWithLabelsOnKeys;
}
