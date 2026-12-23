using Avalonia;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>A key in the plain drawing, given by its column and its row from the top left, both from 0.</summary>
/// <param name="GameLabel">The second label, above the key.</param>
public sealed record KeyPlace(Mg880Key Key, string Label, int Column, int Row, string GameLabel = "")
{
    private const double Width = 100;
    private const double Height = 76;
    private const double FirstCenterX = 100;
    private const double ColumnDistance = 120;
    private const double FirstCenterY = 530;
    private const double RowDistance = 125;

    /// <summary>The keys from top to bottom, each row from left to right (mg880-behaviour.md, Keys and switch).</summary>
    public static IReadOnlyList<KeyPlace> All { get; } =
    [
        // The first two places of this row belong to the switch, see ModeSwitch.
        new(Mg880Key.MemoryRecall, "MR", 2, 0),
        new(Mg880Key.MemorySubtract, "M−", 3, 0),
        new(Mg880Key.MemoryAdd, "M+", 4, 0),
        new(Mg880Key.Game, "MELODY", 0, 1, "GAME"),
        new(Mg880Key.Digit7, "7", 1, 1),
        new(Mg880Key.Digit8, "8", 2, 1),
        new(Mg880Key.Digit9, "9", 3, 1),
        new(Mg880Key.Divide, "÷", 4, 1),
        new(Mg880Key.Percent, "%", 0, 2),
        new(Mg880Key.Digit4, "4", 1, 2),
        new(Mg880Key.Digit5, "5", 2, 2),
        new(Mg880Key.Digit6, "6", 3, 2),
        new(Mg880Key.Multiply, "×", 4, 2),
        new(Mg880Key.Clear, "C", 0, 3),
        new(Mg880Key.Digit1, "1", 1, 3),
        new(Mg880Key.Digit2, "2", 2, 3),
        new(Mg880Key.Digit3, "3", 3, 3),
        new(Mg880Key.Subtract, "−", 4, 3),
        new(Mg880Key.AllClear, "AC", 0, 4, "ON"),
        new(Mg880Key.Digit0, "0", 1, 4),
        new(Mg880Key.DecimalPoint, ".", 2, 4, "AIM"),
        new(Mg880Key.Equals, "=", 3, 4),
        new(Mg880Key.Add, "+", 4, 4, "FIRE"),
    ];

    public Rect Area => new(
        FirstCenterX + Column * ColumnDistance - Width / 2, FirstCenterY + Row * RowDistance - Height / 2, Width, Height);
}
