namespace Calcseum.SharpEl531th;

/// <summary>A number that the user is typing. It stands only in the lower line until the next operation.</summary>
/// <param name="Mantissa">The digits and the decimal point as typed; empty after +/− alone.</param>
/// <param name="ExponentDigits">Null before Exp, then up to two digits.</param>
internal sealed record NumberEntry(
    bool IsNegative = false, string Mantissa = "", string? ExponentDigits = null, bool IsExponentNegative = false)
{
    private const int MaxDigits = 10;
    private const int MaxExponentDigits = 2;

    /// <summary>The exponent has two digits in both lines.</summary>
    private string Exponent => (ExponentDigits ?? "").PadLeft(MaxExponentDigits, '0');

    public NumberText Text
    {
        get
        {
            var parts = Mantissa.Split('.');
            return new(
                NumberFormat.Join(IsNegative, parts[0].Length > 0 ? parts[0] : "0", parts.Length > 1 ? parts[1] : ""),
                ExponentDigits is null ? "" : (IsExponentNegative ? "-" : "") + Exponent);
        }
    }

    public IEnumerable<Symbol> Symbols
    {
        get
        {
            var text = (IsNegative ? "-" : "") + Mantissa;
            if (ExponentDigits is not null)
            {
                text += "E" + (IsExponentNegative ? "-" : "") + Exponent;
            }

            return text.Select(character => character switch
            {
                '-' => new Symbol(SymbolKind.Sign),
                '.' => new Symbol(SymbolKind.Point),
                'E' => new Symbol(SymbolKind.Exponent),
                _ => new Symbol(SymbolKind.Digit, character - '0'),
            });
        }
    }

    /// <summary>In the exponent, a third digit pushes the first one out.</summary>
    public NumberEntry AppendDigit(int digit)
    {
        if (ExponentDigits is not null)
        {
            var digits = ExponentDigits + digit;
            return this with { ExponentDigits = digits[Math.Max(digits.Length - MaxExponentDigits, 0)..] };
        }

        if (Mantissa.Count(char.IsAsciiDigit) == MaxDigits)
        {
            return this;
        }

        return this with { Mantissa = Mantissa == "0" ? $"{digit}" : Mantissa + digit };
    }

    public NumberEntry AppendPoint()
    {
        if (ExponentDigits is not null || Mantissa.Contains('.'))
        {
            return this;
        }

        return this with { Mantissa = (Mantissa.Length > 0 ? Mantissa : "0") + "." };
    }

    public NumberEntry StartExponent() => ExponentDigits is not null
        ? this
        : this with { Mantissa = Mantissa.Length > 0 ? Mantissa : "1", ExponentDigits = "" };

    /// <summary>Null if nothing is left.</summary>
    public NumberEntry? ChangeSign()
    {
        if (ExponentDigits is not null)
        {
            return this with { IsExponentNegative = !IsExponentNegative };
        }

        return (this with { IsNegative = !IsNegative }).OrNull();
    }

    /// <summary>Deletes the last character. Null if nothing is left.</summary>
    public NumberEntry? DeleteLast() => (this switch
    {
        { ExponentDigits.Length: > 0 } => this with { ExponentDigits = ExponentDigits[..^1] },
        { IsExponentNegative: true } => this with { IsExponentNegative = false },
        { ExponentDigits: not null } => this with { ExponentDigits = null },
        { Mantissa.Length: > 0 } => this with { Mantissa = Mantissa[..^1] },
        _ => this with { IsNegative = false },
    }).OrNull();

    private NumberEntry? OrNull() => IsNegative || Mantissa.Length > 0 ? this : null;
}
