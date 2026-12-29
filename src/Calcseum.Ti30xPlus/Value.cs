namespace Calcseum.Ti30xPlus;

/// <summary>
/// A value while an entry is evaluated: exact, or a decimal number of 13 digits. A decimal number in the entry, or a
/// step that does not stay rational, makes it decimal, and it stays so.
/// </summary>
internal readonly record struct Value(Rational Number, bool IsDecimal)
{
    /// <summary>1E100.</summary>
    private static readonly Rational Limit = Rational.PowerOfTen(Ti30xNumber.MaxExponent + 1);

    public static Value Exact(Rational number) => Check(new(number, false));

    /// <summary>Rounded to 13 digits.</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Value Decimal(Rational number) => new(Ti30xNumber.FromRational(number).ToRational(), true);

    /// <summary>The result of a step: decimal if one of the values was, else exact.</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Value Of(Rational number, bool isDecimal) => isDecimal ? Decimal(number) : Exact(number);

    /// <summary>
    /// An exact value outside the range is an overflow. One with very long parts goes on as a decimal number (own
    /// choice), so that no step takes long.
    /// </summary>
    private static Value Check(Value value)
    {
        if (value.Number.Abs() >= Limit)
        {
            throw new Ti30xException(Ti30xError.Overflow);
        }

        return Rational.CountDigits(value.Number.Denominator) > 300 ? Decimal(value.Number) : value;
    }
}
