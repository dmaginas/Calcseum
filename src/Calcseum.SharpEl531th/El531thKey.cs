namespace Calcseum.SharpEl531th;

/// <summary>The 48 keys of the EL-531TH and its RESET switch, named after their first label.</summary>
public enum El531thKey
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
    Exponent,
    Add,
    Subtract,
    Multiply,
    Divide,
    OpenParenthesis,
    CloseParenthesis,
    Equals,
    OnClear,
    SecondFunction,
    Left,
    Right,
    Up,
    Down,
    Delete,
    SetUp,
    Mode,
    Home,
    Reset,

    Alpha,
    Hyperbolic,
    Sine,
    Cosine,
    Tangent,
    Pi,
    AngularUnit,
    Power,
    SquareRoot,
    Square,
    Cube,
    Logarithm,
    NaturalLogarithm,
    Recall,
    Store,
    MemoryAdd,

    /// <summary>a b/c</summary>
    Fraction,

    /// <summary>D°M'S</summary>
    Sexagesimal,
}
