using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// A decimal number of the TI-30X Plus: at most 13 digits, rounded with ties away from zero (section Digits; the rounding of ties is an own choice). Below
/// 1E-99 it is 0 (D10); from 1E100 on it is an overflow (own choice beside D9 and D10). The default value is 0.
/// </summary>
internal readonly record struct Ti30xNumber
{
    /// <summary>The digits the calculator keeps, also in <c>ans</c>.</summary>
    public const int Digits = 13;

    public const int MaxExponent = 99;

    private Ti30xNumber(BigInteger mantissa, int exponent)
    {
        Mantissa = mantissa;
        Exponent = exponent;
    }

    /// <summary>The digits with their sign, without the zeros at the end; 0 only for zero.</summary>
    public BigInteger Mantissa { get; }

    /// <summary>The power of ten of the last digit of <see cref="Mantissa"/>.</summary>
    public int Exponent { get; }

    public bool IsZero => Mantissa.IsZero;

    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Ti30xNumber FromRational(Rational value) => Round(value, Digits);

    /// <summary>The value rounded to this number of significant digits, without the limits of the range.</summary>
    public static Ti30xNumber RoundTo(Rational value, int digits)
    {
        if (value.IsZero)
        {
            return default;
        }

        var last = value.Magnitude() - digits + 1;
        var scaled = value / Rational.PowerOfTen(last);
        var mantissa = RoundHalfAwayFromZero(scaled);
        return Normalize(mantissa, last);
    }

    /// <summary>The value rounded to this number of digits after the point; it may be 0.</summary>
    public static Ti30xNumber RoundToPlaces(Rational value, int places) =>
        Normalize(RoundHalfAwayFromZero(value * Rational.PowerOfTen(places)), -places);

    public Rational ToRational() => Rational.FromInteger(Mantissa) * Rational.PowerOfTen(Exponent);

    /// <summary>The power of ten of the first digit; 0 for zero.</summary>
    public int FirstExponent => IsZero ? 0 : Exponent + Rational.CountDigits(Mantissa) - 1;

    private static Ti30xNumber Round(Rational value, int digits)
    {
        var number = RoundTo(value, digits);
        return number.FirstExponent switch
        {
            > MaxExponent => throw new Ti30xException(Ti30xError.Overflow),
            < -MaxExponent => default,
            _ => number,
        };
    }

    private static BigInteger RoundHalfAwayFromZero(Rational value)
    {
        var whole = BigInteger.DivRem(BigInteger.Abs(value.Numerator), value.Denominator, out var remainder);
        if (2 * remainder >= value.Denominator)
        {
            whole++;
        }

        return value.Sign < 0 ? -whole : whole;
    }

    private static Ti30xNumber Normalize(BigInteger mantissa, int exponent)
    {
        if (mantissa.IsZero)
        {
            return default;
        }

        while ((mantissa % 10).IsZero)
        {
            mantissa /= 10;
            exponent++;
        }

        return new(mantissa, exponent);
    }
}
