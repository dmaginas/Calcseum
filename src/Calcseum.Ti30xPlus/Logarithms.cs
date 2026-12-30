using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// Logarithms and the powers of e and 10 (sections Logarithms and powers of e and 10 and Own choices of story 13). A
/// logarithm is exact if it is a whole number and its value and base are exact; all others are calculated with far more
/// than 13 digits and then rounded.
/// </summary>
internal static class Logarithms
{
    /// <summary>
    /// Nearer to 1 than this, ln(value) is value − 1 to more than 13 digits, while <see cref="Powers.Ln"/>, with its fixed
    /// places, would lose them.
    /// </summary>
    private static readonly Rational NearOne = Rational.PowerOfTen(-20);

    /// <summary>
    /// A base with more roots than this has only itself and its reciprocal as exact powers (own choice): each root can
    /// double the terms of a power, so that the check would take long.
    /// </summary>
    private const int MostTermsOfBase = 4;

    private static readonly Value Ten = Value.Exact(Rational.FromInteger(10));

    /// <summary>ln(value); only ln(1) is exact.</summary>
    /// <exception cref="Ti30xException">Domain for a value of 0 or less.</exception>
    public static Value Natural(Value value) =>
        IsOne(value) ? Value.Exact(Rational.Zero) : Value.Decimal(Ln(value));

    /// <summary>log(value), to the base 10.</summary>
    /// <exception cref="Ti30xException">Domain for a value of 0 or less.</exception>
    public static Value Common(Value value) => ToBase(value, Ten);

    /// <exception cref="Ti30xException">
    /// Domain for a value or a base of 0 or less and for the base 1; Overflow for a base very near 1.
    /// </exception>
    public static Value ToBase(Value value, Value @base)
    {
        var dividend = Ln(value);
        var divisor = Ln(@base);
        if (divisor.IsZero)
        {
            throw new Ti30xException(Ti30xError.Domain);
        }

        var logarithm = dividend / divisor;
        if (!value.IsDecimal && !@base.IsDecimal)
        {
            var whole = Trigonometry.Nearest(logarithm);
            if (IsPower(value, @base, whole))
            {
                return Value.Exact(Rational.FromInteger(whole));
            }
        }

        return Value.Decimal(logarithm);
    }

    /// <summary>e to the power; only e to 0 is exact, as e never is (D25).</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Value PowerOfE(Value exponent) => exponent.IsRational && exponent.Number.IsZero
        ? Value.Exact(Rational.One)
        : Value.Decimal(Powers.Exp(Trigonometry.Approximate(exponent)));

    /// <summary>The value of 10 xⁿ with the same exponent (own choice).</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Value PowerOfTen(Value exponent) => Powers.Power(Ten, exponent);

    private static bool IsOne(Value value) => value.IsRational && value.Number == Rational.One;

    /// <summary>The natural logarithm; 0 only for 1.</summary>
    /// <exception cref="Ti30xException">Domain for a value of 0 or less.</exception>
    private static Rational Ln(Value value)
    {
        var number = Trigonometry.Approximate(value);
        if (number.Sign <= 0)
        {
            throw new Ti30xException(Ti30xError.Domain);
        }

        // For a sum of roots, the difference is exact before its digits are calculated, so that it never vanishes.
        var difference = value.Form is Surd surd
            ? Surd.Add(surd, Surd.Of(-Rational.One)).Approximate()
            : number - Rational.One;
        return difference.Abs() < NearOne ? difference : Powers.Ln(number);
    }

    /// <summary>Whether an exact value is the power of an exact base, both above 0, without rounding.</summary>
    private static bool IsPower(Value value, Value @base, BigInteger exponent)
    {
        if (exponent.IsZero)
        {
            return IsOne(value);
        }

        if (value.Form is PiMultiple || @base.Form is PiMultiple)
        {
            // Every power of π but π¹ is decimal (D22).
            return exponent.IsOne && value.Form is PiMultiple left && @base.Form is PiMultiple right && left.Factor == right.Factor;
        }

        var count = BigInteger.Abs(exponent);
        if (@base.Form is Surd surd)
        {
            if (surd.Terms.Count > MostTermsOfBase && !count.IsOne)
            {
                return false;
            }

            return Powers.ExactPower(surd, count) is { } power && (exponent.Sign > 0
                ? Trigonometry.AreEqual(power, Arithmetic.SurdOf(value))
                : Surd.Multiply(power, Arithmetic.SurdOf(value)).AsRational == Rational.One);
        }

        if (!value.IsRational)
        {
            return false;
        }

        var number = exponent.Sign > 0 ? value.Number : Rational.One / value.Number;

        // A power with more digits than the value is no candidate, so that none takes long.
        if ((Length(@base.Number) - 1) * count > Length(number))
        {
            return false;
        }

        return BigInteger.Pow(@base.Number.Numerator, (int)count) == number.Numerator
            && BigInteger.Pow(@base.Number.Denominator, (int)count) == number.Denominator;

        static long Length(Rational rational) => Math.Max(Powers.BitLength(rational.Numerator), Powers.BitLength(rational.Denominator));
    }
}
