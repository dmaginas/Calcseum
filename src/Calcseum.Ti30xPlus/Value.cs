namespace Calcseum.Ti30xPlus;

/// <summary>An angle as it stood before a unit sign converted it.</summary>
internal sealed record UnconvertedAngle(Rational Number, AngleUnit Unit);

/// <summary>
/// A value while an entry is evaluated: an exact rational, an exact irrational (<see cref="Form"/>, section Exact
/// results), or a decimal number of 13 digits. A decimal number in the entry, or a step that does not stay exact, makes
/// it decimal, and it stays so.
/// </summary>
/// <param name="Number">The exact rational, or the 13 digits of an irrational or a decimal number.</param>
/// <param name="Form">The exact irrational form, or null for a rational or a decimal number.</param>
internal readonly record struct Value(Rational Number, bool IsDecimal, Form? Form = null)
{
    /// <summary>
    /// For an angle that a unit sign converted into a decimal number: the angle before, so that a function loses no digits
    /// by the rounding. Every step but the negative sign drops it.
    /// </summary>
    public UnconvertedAngle? Unconverted { get; init; }

    /// <summary>1E100.</summary>
    private static readonly Rational Limit = Rational.PowerOfTen(Ti30xNumber.MaxExponent + 1);

    /// <summary>An exact rational: neither decimal nor irrational.</summary>
    public bool IsRational => !IsDecimal && Form is null;

    public static Value Exact(Rational number) => Check(new(number, false));

    /// <summary>Rounded to 13 digits.</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Value Decimal(Rational number) => new(Ti30xNumber.FromRational(number).ToRational(), true);

    /// <summary>The result of a step: decimal if one of the values was, else exact.</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Value Of(Rational number, bool isDecimal) => isDecimal ? Decimal(number) : Exact(number);

    /// <summary>An exact irrational, or a rational if the form is one; with very long parts a decimal number.</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Value Of(Surd surd)
    {
        if (surd.AsRational is { } rational)
        {
            return Exact(rational);
        }

        var number = Ti30xNumber.FromRational(surd.Approximate()).ToRational();
        return surd.IsTooLong ? new(number, true) : new(number, false, surd);
    }

    /// <summary>q·π, exact (section Exact results); 0 for q = 0.</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Value OfPi(Rational factor)
    {
        if (factor.IsZero)
        {
            return Exact(Rational.Zero);
        }

        var pi = new PiMultiple(factor);
        var number = Ti30xNumber.FromRational(pi.Approximate()).ToRational();
        return pi.IsTooLong ? new(number, true) : new(number, false, pi);
    }

    /// <summary>The same value as a decimal number of 13 digits.</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public Value ToDecimal() => IsDecimal ? this : Decimal(Number);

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
