namespace Calcseum.CasioCfx400;

/// <summary>What a calculator key does in the home position, in F1, or in F2 (cfx400-behaviour.md, Calculator keys).</summary>
internal enum KeyFunction
{
    Digit,
    Point,
    Add,
    Subtract,
    Multiply,
    Divide,
    Equals,
    ChangeSign,
    Reciprocal,
    Factorial,
    SquareRoot,
    Square,
    MemoryRecall,
    Degrees,
    CommonLogarithm,
    PowerOfTen,
    NaturalLogarithm,
    Exponential,
    Power,
    Root,
    MemoryIn,
    Radians,
    Sine,
    ArcSine,
    Cosine,
    ArcCosine,
    Tangent,
    ArcTangent,
    MemorySubtract,
    Grads,
    ToDecimal,
    ToSexagesimal,
    Exponent,
    Pi,
    OpenBracket,
    CloseBracket,
    MemoryAdd,
    Percent,
}

internal static class KeyFunctions
{
    /// <summary>The function of a calculator key, not of a button, in a position (p. 8).</summary>
    public static KeyFunction Find(Cfx400Key key, Cfx400KeyPosition position) => (key, position) switch
    {
        (<= Cfx400Key.Digit9, Cfx400KeyPosition.Home) => KeyFunction.Digit,
        (Cfx400Key.Point, Cfx400KeyPosition.Home) => KeyFunction.Point,
        (Cfx400Key.Add, Cfx400KeyPosition.Home) => KeyFunction.Add,
        (Cfx400Key.Subtract, Cfx400KeyPosition.Home) => KeyFunction.Subtract,
        (Cfx400Key.Multiply, Cfx400KeyPosition.Home) => KeyFunction.Multiply,
        (Cfx400Key.Divide, Cfx400KeyPosition.Home) => KeyFunction.Divide,
        (Cfx400Key.Equals, Cfx400KeyPosition.Home) => KeyFunction.Equals,

        (Cfx400Key.Digit7, _) => KeyFunction.ChangeSign, // One label above the key: F1 and F2.
        (Cfx400Key.Digit8, Cfx400KeyPosition.F1) => KeyFunction.Reciprocal,
        (Cfx400Key.Digit8, _) => KeyFunction.Factorial,
        (Cfx400Key.Digit9, Cfx400KeyPosition.F1) => KeyFunction.SquareRoot,
        (Cfx400Key.Digit9, _) => KeyFunction.Square,
        (Cfx400Key.Divide, Cfx400KeyPosition.F1) => KeyFunction.MemoryRecall,
        (Cfx400Key.Divide, _) => KeyFunction.Degrees,
        (Cfx400Key.Digit4, Cfx400KeyPosition.F1) => KeyFunction.CommonLogarithm,
        (Cfx400Key.Digit4, _) => KeyFunction.PowerOfTen,
        (Cfx400Key.Digit5, Cfx400KeyPosition.F1) => KeyFunction.NaturalLogarithm,
        (Cfx400Key.Digit5, _) => KeyFunction.Exponential,
        (Cfx400Key.Digit6, Cfx400KeyPosition.F1) => KeyFunction.Power,
        (Cfx400Key.Digit6, _) => KeyFunction.Root,
        (Cfx400Key.Multiply, Cfx400KeyPosition.F1) => KeyFunction.MemoryIn,
        (Cfx400Key.Multiply, _) => KeyFunction.Radians,
        (Cfx400Key.Digit1, Cfx400KeyPosition.F1) => KeyFunction.Sine,
        (Cfx400Key.Digit1, _) => KeyFunction.ArcSine,
        (Cfx400Key.Digit2, Cfx400KeyPosition.F1) => KeyFunction.Cosine,
        (Cfx400Key.Digit2, _) => KeyFunction.ArcCosine,
        (Cfx400Key.Digit3, Cfx400KeyPosition.F1) => KeyFunction.Tangent,
        (Cfx400Key.Digit3, _) => KeyFunction.ArcTangent,
        (Cfx400Key.Subtract, Cfx400KeyPosition.F1) => KeyFunction.MemorySubtract,
        (Cfx400Key.Subtract, _) => KeyFunction.Grads,
        (Cfx400Key.Digit0, Cfx400KeyPosition.F1) => KeyFunction.ToDecimal,
        (Cfx400Key.Digit0, _) => KeyFunction.ToSexagesimal,
        (Cfx400Key.Point, Cfx400KeyPosition.F1) => KeyFunction.Exponent,
        (Cfx400Key.Point, _) => KeyFunction.Pi,
        (Cfx400Key.Equals, Cfx400KeyPosition.F1) => KeyFunction.OpenBracket,
        (Cfx400Key.Equals, _) => KeyFunction.CloseBracket,
        (Cfx400Key.Add, Cfx400KeyPosition.F1) => KeyFunction.MemoryAdd,
        (Cfx400Key.Add, _) => KeyFunction.Percent,
        _ => throw new ArgumentOutOfRangeException(nameof(key), key, "A button has no function of a key."),
    };
}

/// <summary>What a calculator key does in the base-n mode, at home or in INV (p. 11).</summary>
internal enum BaseNFunction
{
    /// <summary>The point, EXP in INV, and the digits of no base do nothing (own choice).</summary>
    None,
    Digit,
    Add,
    Subtract,
    Multiply,
    Divide,
    Equals,
    And,
    Or,
    Xor,
    Negate,
    ToDecimal,
    ToBinary,
    ToOctal,
    ToHexadecimal,
}

internal static class BaseNFunctions
{
    /// <summary>The function of a calculator key, and the value of a digit (cfx400-behaviour.md, Calculator keys).</summary>
    public static (BaseNFunction Function, int Digit) Find(Cfx400Key key, Cfx400KeyPosition position) =>
        position == Cfx400KeyPosition.Inv ? FindInv(key) : FindHome(key);

    private static (BaseNFunction, int) FindHome(Cfx400Key key) => key switch
    {
        <= Cfx400Key.Digit9 => (BaseNFunction.Digit, key - Cfx400Key.Digit0),
        Cfx400Key.Point => (BaseNFunction.None, 0),
        Cfx400Key.Add => (BaseNFunction.Add, 0),
        Cfx400Key.Subtract => (BaseNFunction.Subtract, 0),
        Cfx400Key.Multiply => (BaseNFunction.Multiply, 0),
        Cfx400Key.Divide => (BaseNFunction.Divide, 0),
        Cfx400Key.Equals => (BaseNFunction.Equals, 0),
        _ => throw new ArgumentOutOfRangeException(nameof(key), key, "A button has no function of a key."),
    };

    private static (BaseNFunction, int) FindInv(Cfx400Key key) => key switch
    {
        Cfx400Key.Digit7 => (BaseNFunction.ToDecimal, 0),
        Cfx400Key.Digit8 => (BaseNFunction.ToBinary, 0),
        Cfx400Key.Digit9 => (BaseNFunction.ToOctal, 0),
        Cfx400Key.Divide => (BaseNFunction.ToHexadecimal, 0),
        Cfx400Key.Digit4 => (BaseNFunction.Digit, 0xE),
        Cfx400Key.Digit5 => (BaseNFunction.Digit, 0xF),
        Cfx400Key.Digit6 => (BaseNFunction.Xor, 0),
        Cfx400Key.Multiply => (BaseNFunction.And, 0),
        Cfx400Key.Digit1 => (BaseNFunction.Digit, 0xB),
        Cfx400Key.Digit2 => (BaseNFunction.Digit, 0xC),
        Cfx400Key.Digit3 => (BaseNFunction.Digit, 0xD),
        Cfx400Key.Subtract => (BaseNFunction.Negate, 0),
        Cfx400Key.Digit0 => (BaseNFunction.Digit, 0xA),
        Cfx400Key.Point => (BaseNFunction.None, 0), // EXP
        Cfx400Key.Equals => (BaseNFunction.Equals, 0),
        Cfx400Key.Add => (BaseNFunction.Or, 0),
        _ => throw new ArgumentOutOfRangeException(nameof(key), key, "A button has no function of a key."),
    };
}
