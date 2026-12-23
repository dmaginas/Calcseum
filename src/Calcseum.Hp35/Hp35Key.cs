namespace Calcseum.Hp35;

/// <summary>The keys of the HP-35 that the engine supports so far.</summary>
public enum Hp35Key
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
    DecimalPoint,
    ChangeSign,
    EnterExponent,
    Enter,
    ClearX,
    Clear,
    RollDown,
    ExchangeXY,
    Add,
    Subtract,
    Multiply,
    Divide,
}
