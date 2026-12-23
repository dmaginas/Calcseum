namespace Calcseum.CasioMg880;

/// <summary>The 23 keys of the MG-880.</summary>
public enum Mg880Key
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

    /// <summary>AIM in the game.</summary>
    DecimalPoint,

    /// <summary>FIRE in the game.</summary>
    Add,
    Subtract,
    Multiply,
    Divide,
    Percent,
    Equals,
    MemoryRecall,
    MemorySubtract,
    MemoryAdd,

    /// <summary>The blue key MELODY / GAME.</summary>
    Game,
    Clear,
    AllClear,
}
