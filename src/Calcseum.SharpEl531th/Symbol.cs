using System.Globalization;

namespace Calcseum.SharpEl531th;

internal enum SymbolKind
{
    Digit,
    Point,
    Exponent,

    /// <summary>The minus sign from +/−; the operation − is another symbol.</summary>
    Sign,
    Add,
    Subtract,
    Multiply,
    Divide,
    Open,
    Close,
    Answer,

    /// <summary>The number of a constant calculation.</summary>
    Constant,
}

/// <summary>What the cursor steps over in the equation.</summary>
/// <param name="Digit">Only for a digit.</param>
/// <param name="Value">Only for K: it carries its number, so that a recalled equation gives the same answer.</param>
internal readonly record struct Symbol(SymbolKind Kind, int Digit = 0, El531thNumber Value = default)
{
    public bool IsOperation =>
        Kind is SymbolKind.Add or SymbolKind.Subtract or SymbolKind.Multiply or SymbolKind.Divide;

    public bool IsPartOfNumber =>
        Kind is SymbolKind.Digit or SymbolKind.Point or SymbolKind.Exponent or SymbolKind.Sign;

    public string Text => Kind switch
    {
        SymbolKind.Digit => Digit.ToString(CultureInfo.InvariantCulture),
        SymbolKind.Point => ".",
        SymbolKind.Exponent => "E",
        SymbolKind.Sign => "-",
        SymbolKind.Add => "+",
        SymbolKind.Subtract => "−",
        SymbolKind.Multiply => "×",
        SymbolKind.Divide => "÷",
        SymbolKind.Open => "(",
        SymbolKind.Close => ")",
        SymbolKind.Answer => "ANS",
        SymbolKind.Constant => "K",
        _ => throw new InvalidOperationException($"Unknown symbol {Kind}."),
    };
}
