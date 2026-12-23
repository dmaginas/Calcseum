namespace Calcseum.SharpEl531th;

/// <summary>A number that the user is typing. It stands only in the lower line until the next operation.</summary>
/// <param name="Mantissa">
/// The digits and the decimal point as typed; empty after +/− alone. A fraction of whole numbers contains <c>r</c>, a
/// time <c>°</c> after its degrees and minutes.
/// </param>
/// <param name="ExponentDigits">Null before Exp, then up to two digits.</param>
internal sealed record NumberEntry(
    bool IsNegative = false, string Mantissa = "", string? ExponentDigits = null, bool IsExponentNegative = false)
{
    private const int MaxDigits = 10;
    private const int MaxExponentDigits = 2;
    private const int MaxTimeParts = 3;

    /// <summary>The exponent has two digits in both lines.</summary>
    private string Exponent => (ExponentDigits ?? "").PadLeft(MaxExponentDigits, '0');

    private bool IsFraction => Mantissa.Contains('r');

    private bool IsTime => Mantissa.Contains('°');

    /// <summary>The part of a fraction or a time that is being typed.</summary>
    private string LastPart => Mantissa[(Mantissa.LastIndexOfAny(['r', '°']) + 1)..];

    private int DigitCount => Mantissa.Count(char.IsAsciiDigit);

    /// <summary>False if there is no room for a digit.</summary>
    private bool TakesDigit => IsTime ? DigitCount < Sexagesimal.MaxDigits
        : IsFraction ? Mantissa.Length < El531thValue.FractionPlaces
        : DigitCount < MaxDigits;

    public NumberText Text
    {
        get
        {
            if (IsFraction)
            {
                return new(NumberFormat.JoinFraction(IsNegative, Mantissa), "");
            }

            if (IsTime)
            {
                return new(NumberFormat.JoinTime(IsNegative, Mantissa.Split('°')), "");
            }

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
            // In the equation, each part of a time has its °, but not minutes with a decimal point: there it is not valid.
            var parts = Mantissa.Split('°');
            var isOpen = IsTime && LastPart.Length > 0 && (parts.Length == MaxTimeParts || !LastPart.Contains('.'));
            var text = (IsNegative ? "-" : "") + Mantissa + (isOpen ? "°" : "");
            if (ExponentDigits is not null)
            {
                text += "E" + (IsExponentNegative ? "-" : "") + Exponent;
            }

            return text.Select(character => character switch
            {
                '-' => new Symbol(SymbolKind.Sign),
                '.' => new Symbol(SymbolKind.Point),
                'E' => new Symbol(SymbolKind.Exponent),
                'r' => new Symbol(SymbolKind.Fraction),
                '°' => new Symbol(SymbolKind.Sexagesimal),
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

        if (LastPart == "0")
        {
            return this with { Mantissa = $"{Mantissa[..^1]}{digit}" };
        }

        return TakesDigit ? this with { Mantissa = Mantissa + digit } : this;
    }

    public NumberEntry AppendPoint()
    {
        if (ExponentDigits is not null || Mantissa.Contains('.') || (LastPart.Length == 0 && !TakesDigit))
        {
            return this;
        }

        return this with { Mantissa = Mantissa + (LastPart.Length > 0 ? "." : "0.") };
    }

    /// <summary>
    /// ab/c continues a whole number or a fraction. Null for a number that stands in the equation then: one with a
    /// decimal point or an exponent, or a time.
    /// </summary>
    public NumberEntry? AppendFractionSign()
    {
        if (ExponentDigits is not null || IsTime || Mantissa.Contains('.'))
        {
            return null;
        }

        var isPossible = LastPart.Length > 0 && Mantissa.Length < El531thValue.FractionPlaces
            && Mantissa.Count(character => character == 'r') < 2;
        return isPossible ? this with { Mantissa = Mantissa + "r" } : this;
    }

    /// <summary>D°M'S ends the degrees or the minutes.</summary>
    public NumberEntry AppendSexagesimalSign()
    {
        var isPossible = ExponentDigits is null && !IsFraction && !Mantissa.Contains('.') && LastPart.Length > 0
            && DigitCount <= Sexagesimal.MaxDigits && Mantissa.Count(character => character == '°') < MaxTimeParts - 1;
        return isPossible ? this with { Mantissa = Mantissa + "°" } : this;
    }

    /// <summary>The last part of a fraction and what stands before it, with its <c>r</c>. Null without a fraction.</summary>
    public (NumberEntry Before, NumberEntry Last)? SplitFraction() => IsFraction
        ? (this with { Mantissa = Mantissa[..^LastPart.Length] }, new NumberEntry(Mantissa: LastPart))
        : null;

    /// <summary>A time takes no exponent.</summary>
    public NumberEntry StartExponent() => ExponentDigits is not null || IsTime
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
