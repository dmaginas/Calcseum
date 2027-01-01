namespace Calcseum.Ti30xPlus;

/// <summary>
/// What the display shows: the dots of the four text lines without the status line, the signs of the status line, and
/// the cursor, which the view draws over the dots.
/// </summary>
/// <param name="Dots">Rows, then columns; true is a dark dot.</param>
/// <param name="Lines">A text form of the visible lines, for tests: a line with a result is <c>entry|result</c>, a
/// result in a line of its own <c>|result</c>, and the entry line holds the entry. In the data editor, the four rows of
/// the lists have <c>|</c> between the columns and <c>›</c> before the highlighted cell, and the edit line follows.</param>
/// <param name="Angle">The set unit of angles: DEG, RAD, or GRAD in the status line.</param>
/// <param name="Notation">SCI or ENG in the status line; nothing for NORMAL.</param>
/// <param name="Fix">FIX in the status line: a number of decimals is set.</param>
/// <param name="MultiTap">The multi-tap of π e i lasts: a small ▸ at the right of the status line (p. 2, 6).</param>
/// <param name="ListMarks">The data editor is shown: L1, L2, and L3 stand in the status line above their columns (p. 2, 35).</param>
/// <param name="Base">H, B, or O in the status line; nothing for DEC (p. 2).</param>
/// <param name="IsOff">The calculator is off: no dot is dark, and the status line is empty too. The text form is <c>off</c>.</param>
public sealed record Ti30xScreen(
    bool[,] Dots, IReadOnlyList<string> Lines, Ti30xCursor? Cursor, bool Second, bool MoreAbove, bool MoreBelow,
    bool CursorFull, bool MultiTap = false, AngleUnit Angle = AngleUnit.Degree, Notation Notation = Notation.Normal, bool Fix = false,
    bool ListMarks = false, NumberBase Base = NumberBase.Decimal, bool IsOff = false)
{
    /// <summary>Dots of a row.</summary>
    public const int Width = 192;

    /// <summary>Rows of the four text lines.</summary>
    public const int Height = 64;

    /// <summary>Rows of the status line above them.</summary>
    public const int StatusHeight = 8;

    /// <summary>Rows of a text line in the normal font.</summary>
    public const int LineHeight = 16;

    /// <summary>The same dots, lines, cursor, and signs.</summary>
    public bool Shows(Ti30xScreen other) =>
        Lines.SequenceEqual(other.Lines) && Equals(Cursor?.Text, other.Cursor?.Text)
        && this with { Dots = other.Dots, Lines = other.Lines, Cursor = other.Cursor } == other
        && Dots.Cast<bool>().SequenceEqual(other.Dots.Cast<bool>());
}

/// <summary>The cursor: its dots are turned over where the pattern is true.</summary>
/// <param name="Left">The column of the first column of the pattern.</param>
/// <param name="Top">The row of the first row of the pattern.</param>
/// <param name="Pattern">Rows, then columns.</param>
public sealed record Ti30xCursor(int Left, int Top, bool[,] Pattern)
{
    /// <summary>The cursor as text, to compare it.</summary>
    public string Text => $"{Left},{Top}:" + string.Concat(Pattern.Cast<bool>().Select(isSet => isSet ? '#' : '.'))
        + $"/{Pattern.GetLength(1)}";
}
