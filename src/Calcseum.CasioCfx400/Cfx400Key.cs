namespace Calcseum.CasioCfx400;

/// <summary>
/// The 16 calculator keys by their main label, and the 4 buttons of the case (cfx400-behaviour.md, Buttons and keys).
/// What a key does depends on the key function indicator: L and A choose F1 and F2.
/// </summary>
public enum Cfx400Key
{
    // The ten digits come first, so that the value of the key is the digit.
    Digit0,
    Digit1,
    Digit2,
    Digit3,
    Digit4,
    Digit5,
    Digit6,
    Digit7,
    Digit8,
    Digit9,

    /// <summary>F1 EXP, F2 π.</summary>
    Point,

    /// <summary>F1 M+, F2 %.</summary>
    Add,

    /// <summary>F1 M−, F2 GRA.</summary>
    Subtract,

    /// <summary>F1 Min, F2 RAD.</summary>
    Multiply,

    /// <summary>F1 MR, F2 DEG.</summary>
    Divide,

    /// <summary>F1 (, F2 ).</summary>
    Equals,

    /// <summary>The button at the upper left: clears the entry.</summary>
    B,

    /// <summary>The button at the lower left: clears all but the memory, and ends an error.</summary>
    C,

    /// <summary>The button at the upper right: F1.</summary>
    L,

    /// <summary>The button at the lower right: F2.</summary>
    A,
}
