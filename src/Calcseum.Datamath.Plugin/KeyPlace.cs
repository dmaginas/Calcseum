using Avalonia;

namespace Calcseum.Datamath.Plugin;

public enum KeyColor
{
    Beige,
    White,
    Orange,
}

/// <summary>A key in the drawing, given by its centre (datamath-look.md, Keys).</summary>
public sealed record KeyPlace(DatamathKey Key, string Label, KeyColor Color, double CenterX, double CenterY, double Width)
{
    private const double Height = 110;
    private const double SmallWidth = 110;
    private const double WideWidth = 182;

    private const double Column1 = 200.5;
    private const double Column2 = 343.5;
    private const double Column3 = 486.5;
    private const double Column4 = 629.5;

    private const double Row1 = 653;
    private const double Row2 = 796.5;
    private const double Row3 = 940;
    private const double Row4 = 1083.5;
    private const double Row5 = 1227;

    /// <summary>The keys from top to bottom, each row from left to right (datamath-behaviour.md, Keys).</summary>
    public static IReadOnlyList<KeyPlace> All { get; } =
    [
        new(DatamathKey.Clear, "C", KeyColor.Beige, Column1, Row1, SmallWidth),
        new(DatamathKey.ClearEntry, "CE", KeyColor.Beige, Column2, Row1, SmallWidth),
        new(DatamathKey.Percent, "%", KeyColor.Beige, Column3, Row1, SmallWidth),
        new(DatamathKey.Divide, "÷", KeyColor.Beige, Column4, Row1, SmallWidth),
        new(DatamathKey.Digit7, "7", KeyColor.White, Column1, Row2, SmallWidth),
        new(DatamathKey.Digit8, "8", KeyColor.White, Column2, Row2, SmallWidth),
        new(DatamathKey.Digit9, "9", KeyColor.White, Column3, Row2, SmallWidth),
        new(DatamathKey.Multiply, "×", KeyColor.Beige, Column4, Row2, SmallWidth),
        new(DatamathKey.Digit4, "4", KeyColor.White, Column1, Row3, SmallWidth),
        new(DatamathKey.Digit5, "5", KeyColor.White, Column2, Row3, SmallWidth),
        new(DatamathKey.Digit6, "6", KeyColor.White, Column3, Row3, SmallWidth),
        new(DatamathKey.Subtract, "−", KeyColor.Beige, Column4, Row3, SmallWidth),
        new(DatamathKey.Digit1, "1", KeyColor.White, Column1, Row4, SmallWidth),
        new(DatamathKey.Digit2, "2", KeyColor.White, Column2, Row4, SmallWidth),
        new(DatamathKey.Digit3, "3", KeyColor.White, Column3, Row4, SmallWidth),
        new(DatamathKey.Add, "+", KeyColor.Beige, Column4, Row4, SmallWidth),
        new(DatamathKey.Digit0, "0", KeyColor.White, 236.5, Row5, WideWidth),
        new(DatamathKey.DecimalPoint, ".", KeyColor.White, 415, Row5, SmallWidth),
        new(DatamathKey.Equals, "=", KeyColor.Orange, 593.5, Row5, WideWidth),
    ];

    public Rect Area => new(CenterX - Width / 2, CenterY - Height / 2, Width, Height);
}
