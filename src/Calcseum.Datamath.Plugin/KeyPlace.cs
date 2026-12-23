using Avalonia;

namespace Calcseum.Datamath.Plugin;

/// <summary>A key in the drawing: X is its left edge, Y its top edge.</summary>
public sealed record KeyPlace(DatamathKey Key, string Label, double X, double Y, double Width)
{
    private const double Height = 110;
    private const double SmallWidth = 130;
    private const double WideWidth = 222;

    /// <summary>The keys from top to bottom, each row from left to right (datamath-behaviour.md, Keys).</summary>
    public static IReadOnlyList<KeyPlace> All { get; } =
    [
        new(DatamathKey.Clear, "C", 75, 505, SmallWidth),
        new(DatamathKey.ClearEntry, "CE", 258, 505, SmallWidth),
        new(DatamathKey.Percent, "%", 442, 505, SmallWidth),
        new(DatamathKey.Divide, "÷", 625, 505, SmallWidth),
        new(DatamathKey.Digit7, "7", 75, 680, SmallWidth),
        new(DatamathKey.Digit8, "8", 258, 680, SmallWidth),
        new(DatamathKey.Digit9, "9", 442, 680, SmallWidth),
        new(DatamathKey.Multiply, "×", 625, 680, SmallWidth),
        new(DatamathKey.Digit4, "4", 75, 855, SmallWidth),
        new(DatamathKey.Digit5, "5", 258, 855, SmallWidth),
        new(DatamathKey.Digit6, "6", 442, 855, SmallWidth),
        new(DatamathKey.Subtract, "−", 625, 855, SmallWidth),
        new(DatamathKey.Digit1, "1", 75, 1030, SmallWidth),
        new(DatamathKey.Digit2, "2", 258, 1030, SmallWidth),
        new(DatamathKey.Digit3, "3", 442, 1030, SmallWidth),
        new(DatamathKey.Add, "+", 625, 1030, SmallWidth),
        new(DatamathKey.Digit0, "0", 75, 1205, WideWidth),
        new(DatamathKey.DecimalPoint, ".", 350, 1205, SmallWidth),
        new(DatamathKey.Equals, "=", 533, 1205, WideWidth),
    ];

    public Rect Area => new(X, Y, Width, Height);
}
