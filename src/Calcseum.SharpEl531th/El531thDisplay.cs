namespace Calcseum.SharpEl531th;

/// <summary>What the display shows. The drawing needs no rules of the calculator.</summary>
/// <param name="Equation">
/// The visible part of the upper line, up to 12 characters. <c>-</c> is the sign of a number, <c>−</c> the operation, and
/// <c>⁻</c> is ⁻¹ and <c>ẋ</c> is x̄ in one place.
/// </param>
/// <param name="CursorPlace">The place of the cursor in the upper line, from 0; null without a cursor.</param>
/// <param name="Number">
/// The lower line, right-justified in 11 places: a sign and 10 digits. In a fraction, <c>r</c> stands between the
/// numbers. The <see cref="Marks"/> belong to the digit before them. In a number base, the digits above 9 are
/// <c>A</c>, <c>b</c>, <c>C</c>, <c>d</c>, <c>E</c>, and <c>F</c>, and there are no marks.
/// </param>
/// <param name="Exponent">Two digits with a sign before them if it is negative, or empty.</param>
public sealed record El531thDisplay(
    string Equation, int? CursorPlace, CursorForm CursorForm, string Number, string Exponent, DisplaySigns Signs)
{
    public const int EquationPlaces = 12;
    public const int NumberPlaces = 11;

    /// <summary>
    /// The characters of the lower line without a place of their own: a decimal point, the high stroke <c>'</c> between
    /// thousands, and the marks for degrees, minutes, and seconds. The mark for minutes is not the high stroke.
    /// </summary>
    public const string Marks = ".'°′\"";
}

/// <summary>
/// The form of the cursor shows what a key does with the symbol at the cursor. It covers one place: of <c>ANS</c> and of
/// a menu item, the first character.
/// </summary>
public enum CursorForm
{
    /// <summary>A triangle.</summary>
    Insert,

    /// <summary>A rectangle; also on the selected item of a menu.</summary>
    Overwrite,
}

/// <summary>The signs around the two lines.</summary>
[Flags]
public enum DisplaySigns
{
    None = 0,

    /// <summary>← : a part of the equation is hidden on the left.</summary>
    MoreLeft = 1,

    /// <summary>→ : a part of the equation is hidden on the right.</summary>
    MoreRight = 2,

    /// <summary>▲</summary>
    MoreAbove = 4,

    /// <summary>▼</summary>
    MoreBelow = 8,

    /// <summary>2ndF</summary>
    SecondFunction = 16,
    Fix = 32,
    Sci = 64,
    Eng = 128,
    Deg = 256,
    Rad = 512,
    Grad = 1024,

    /// <summary>HYP: the next key is a hyperbolic function.</summary>
    Hyperbolic = 2048,

    /// <summary>ALPHA: the next key is a memory.</summary>
    Alpha = 4096,

    /// <summary>M: the memory M is not 0.</summary>
    Memory = 8192,

    /// <summary>b: the numbers are binary.</summary>
    Binary = 16384,

    /// <summary>P</summary>
    Pental = 32768,

    /// <summary>o</summary>
    Octal = 65536,

    /// <summary>H</summary>
    Hexadecimal = 131072,

    /// <summary>STAT: the statistics mode is on.</summary>
    Statistics = 262144,
}
