using System.Numerics;

namespace Calcseum.SharpEl531th;

/// <summary>
/// A number of the EL-531TH: a sign, a mantissa of 14 digits, and an exponent from -99 to 99. Results are exact, then
/// rounded to 14 digits with ties away from zero. The default value is zero.
/// </summary>
public readonly record struct El531thNumber
{
    /// <summary>The number of digits in the mantissa.</summary>
    public const int Digits = 14;

    internal const int MaxExponent = 99;
    private const long MinMantissa = 10_000_000_000_000;
    private const long MaxMantissa = 99_999_999_999_999;

    private El531thNumber(bool isNegative, long mantissa, int exponent)
    {
        IsNegative = isNegative;
        Mantissa = mantissa;
        Exponent = exponent;
    }

    public static El531thNumber Zero => default;

    /// <summary>False for zero.</summary>
    public bool IsNegative { get; }

    /// <summary>Fourteen digits with the decimal point after the first one; 0 only for zero.</summary>
    public long Mantissa { get; }

    /// <summary>The power of ten of the first digit of the mantissa.</summary>
    public int Exponent { get; }

    public bool IsZero => Mantissa == 0;

    internal BigInteger SignedMantissa => IsNegative ? -Mantissa : Mantissa;

    /// <summary>
    /// Creates <paramref name="significand"/> × 10^<paramref name="powerOfTen"/>, rounded. Below 10^-99 it is zero.
    /// </summary>
    /// <exception cref="OverflowException">The number is 10^100 or more.</exception>
    public static El531thNumber Create(BigInteger significand, int powerOfTen) =>
        FromRatio(significand, BigInteger.One, powerOfTen);

    public static El531thNumber operator -(El531thNumber value) =>
        value.IsZero ? value : new(!value.IsNegative, value.Mantissa, value.Exponent);

    /// <exception cref="OverflowException">The result is 10^100 or more.</exception>
    public static El531thNumber operator +(El531thNumber left, El531thNumber right)
    {
        // Zero has the exponent 0, so the difference is at most 198 and the exact sum stays small.
        var exponent = Math.Min(left.Exponent, right.Exponent);
        var sum = (left.SignedMantissa * BigInteger.Pow(10, left.Exponent - exponent))
            + (right.SignedMantissa * BigInteger.Pow(10, right.Exponent - exponent));
        return Create(sum, exponent - (Digits - 1));
    }

    /// <exception cref="OverflowException">The result is 10^100 or more.</exception>
    public static El531thNumber operator -(El531thNumber left, El531thNumber right) => left + -right;

    /// <exception cref="OverflowException">The result is 10^100 or more.</exception>
    public static El531thNumber operator *(El531thNumber left, El531thNumber right) =>
        Create(left.SignedMantissa * right.SignedMantissa, left.Exponent + right.Exponent - (2 * (Digits - 1)));

    /// <exception cref="DivideByZeroException"><paramref name="right"/> is zero.</exception>
    /// <exception cref="OverflowException">The result is 10^100 or more.</exception>
    public static El531thNumber operator /(El531thNumber left, El531thNumber right) =>
        right.IsZero
            ? throw new DivideByZeroException()
            : FromRatio(left.SignedMantissa, right.SignedMantissa, left.Exponent - right.Exponent);

    /// <summary>The quotient × 10^<paramref name="powerOfTen"/>, rounded.</summary>
    internal static El531thNumber FromRatio(BigInteger numerator, BigInteger denominator, int powerOfTen)
    {
        if (numerator.IsZero)
        {
            return Zero;
        }

        var isNegative = numerator.Sign != denominator.Sign;
        numerator = BigInteger.Abs(numerator);
        denominator = BigInteger.Abs(denominator);

        // The quotient gets 14 or 15 digits before the decimal point; with 15, one step less is right.
        var shift = Digits - (CountDigits(numerator) - CountDigits(denominator));
        var (quotient, doubledRemainder, divisor) = DivideShifted(numerator, denominator, shift);
        if (quotient > MaxMantissa)
        {
            shift--;
            (quotient, doubledRemainder, divisor) = DivideShifted(numerator, denominator, shift);
        }

        var mantissa = (long)quotient;
        var exponent = powerOfTen - shift + (Digits - 1);
        if (doubledRemainder >= divisor)
        {
            mantissa++;
            if (mantissa > MaxMantissa)
            {
                mantissa = MinMantissa;
                exponent++;
            }
        }

        return exponent switch
        {
            > MaxExponent => throw new OverflowException(),
            < -MaxExponent => Zero,
            _ => new(isNegative, mantissa, exponent),
        };
    }

    private static (BigInteger Quotient, BigInteger DoubledRemainder, BigInteger Divisor) DivideShifted(
        BigInteger numerator, BigInteger denominator, int shift)
    {
        if (shift >= 0)
        {
            numerator *= BigInteger.Pow(10, shift);
        }
        else
        {
            denominator *= BigInteger.Pow(10, -shift);
        }

        var quotient = BigInteger.DivRem(numerator, denominator, out var remainder);
        return (quotient, 2 * remainder, denominator);
    }

    private static int CountDigits(BigInteger value) => value.ToString().Length;
}
