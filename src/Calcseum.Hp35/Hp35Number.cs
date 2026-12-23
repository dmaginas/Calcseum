using System.Numerics;

namespace Calcseum.Hp35;

/// <summary>
/// A register value of the HP-35: a sign, a mantissa of 10 digits, and an exponent from -99 to 99.
/// Results are exact, then rounded to 10 digits with ties away from zero. The default value is zero.
/// </summary>
public readonly record struct Hp35Number
{
    /// <summary>The number of digits in the mantissa.</summary>
    public const int Digits = 10;

    private const int MaxExponent = 99;
    private const long MinMantissa = 1_000_000_000;
    private const long MaxMantissa = 9_999_999_999;

    private Hp35Number(bool isNegative, long mantissa, int exponent)
    {
        IsNegative = isNegative;
        Mantissa = mantissa;
        Exponent = exponent;
    }

    public static Hp35Number Zero => default;

    /// <summary>The sign. A zero can be negative too: the display then shows <c>-0.</c></summary>
    public bool IsNegative { get; }

    /// <summary>Ten digits with the decimal point after the first one; 0 only for zero.</summary>
    public long Mantissa { get; }

    /// <summary>The power of ten of the first digit of the mantissa.</summary>
    public int Exponent { get; }

    public bool IsZero => Mantissa == 0;

    /// <summary>
    /// Creates <paramref name="significand"/> × 10^<paramref name="powerOfTen"/>, rounded and limited to the range.
    /// </summary>
    public static Hp35Number Create(BigInteger significand, int powerOfTen) =>
        FromRatio(significand, BigInteger.One, powerOfTen);

    public static Hp35Number operator -(Hp35Number value) =>
        new(!value.IsNegative, value.Mantissa, value.Exponent);

    public static Hp35Number operator +(Hp35Number left, Hp35Number right)
    {
        // Zero has the exponent 0, so the difference is at most 198 and the exact sum stays small.
        var exponent = Math.Min(left.Exponent, right.Exponent);
        var sum = (left.SignedMantissa * BigInteger.Pow(10, left.Exponent - exponent))
            + (right.SignedMantissa * BigInteger.Pow(10, right.Exponent - exponent));
        return Create(sum, exponent - (Digits - 1));
    }

    public static Hp35Number operator -(Hp35Number left, Hp35Number right) => left + -right;

    public static Hp35Number operator *(Hp35Number left, Hp35Number right) =>
        Create(left.SignedMantissa * right.SignedMantissa, left.Exponent + right.Exponent - (2 * (Digits - 1)));

    /// <exception cref="DivideByZeroException"><paramref name="right"/> is zero.</exception>
    public static Hp35Number operator /(Hp35Number left, Hp35Number right) =>
        right.IsZero
            ? throw new DivideByZeroException()
            : FromRatio(left.SignedMantissa, right.SignedMantissa, left.Exponent - right.Exponent);

    internal BigInteger SignedMantissa => IsNegative ? -Mantissa : Mantissa;

    private static Hp35Number FromRatio(BigInteger numerator, BigInteger denominator, int powerOfTen)
    {
        if (numerator.IsZero)
        {
            return Zero;
        }

        var isNegative = numerator.Sign != denominator.Sign;
        numerator = BigInteger.Abs(numerator);
        denominator = BigInteger.Abs(denominator);

        // The quotient gets 10 or 11 digits before the decimal point; with 11, one step less is right.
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
            > MaxExponent => new(isNegative, MaxMantissa, MaxExponent),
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
