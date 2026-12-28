namespace Calcseum.CasioCfx400;

/// <summary>The angle unit in the top row of the display.</summary>
public enum Cfx400AngleUnit
{
    Deg,
    Rad,
    Gra,
}

/// <summary>The lit quarter of the key function indicator.</summary>
public enum Cfx400KeyPosition
{
    /// <summary>The main labels; the lower left quarter.</summary>
    Home,

    /// <summary>The labels at the upper left of the keys; the upper left quarter.</summary>
    F1,

    /// <summary>The labels at the upper right of the keys; the upper right quarter.</summary>
    F2,

    /// <summary>Base-n only: the labels at the lower right of the keys; the lower right quarter (p. 11).</summary>
    Inv,
}

/// <summary>The number base of the base-n mode, shown below the number (p. 11).</summary>
public enum Cfx400Base
{
    Dec,
    Bin,
    Oct,
    Hex,
}

/// <summary>What the display of the calculator shows (cfx400-behaviour.md, Display).</summary>
/// <param name="Digits">
/// The lower row: up to 8 digits, always with a point, and a minus sign before them, for example <c>-0.3333333</c>. After
/// °′″ ←, degrees, minutes, and seconds with two small marks: <c>27°17′17</c>. With an error it is <c>0.</c>.
/// </param>
/// <param name="Exponent">The exponent at the right of the upper row: <c>""</c>, <c>"08"</c>, or <c>"-03"</c>.</param>
/// <param name="IsError">The sign <c>E</c> at the left of the lower row.</param>
/// <param name="HasMemory">The sign <c>M</c>: the memory is not 0.</param>
/// <param name="HasConstant">The sign <c>K</c>: an operation has a constant.</param>
/// <param name="Unit">The angle unit; not shown in the base-n mode.</param>
/// <param name="Base">
/// The base below the number in the base-n mode, or null in the scientific mode. In base-n, the digits are those of the
/// base, with the hex digits <c>A b C d E F</c>, and no exponent, angle unit, or <c>M</c> is shown.
/// </param>
/// <param name="ModeName">
/// <c>C1</c> or <c>C2</c> on entering a mode, or <c>""</c>. While it is shown, the display shows only the name and the
/// key function indicator.
/// </param>
public sealed record Cfx400Display(
    string Digits,
    string Exponent,
    bool IsError,
    bool HasMemory,
    bool HasConstant,
    Cfx400AngleUnit Unit,
    Cfx400KeyPosition Position,
    Cfx400Base? Base = null,
    string ModeName = "");
