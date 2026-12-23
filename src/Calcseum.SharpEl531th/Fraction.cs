using System.Numerics;

namespace Calcseum.SharpEl531th;

/// <summary>An exact fraction in lowest terms. The sign belongs to the numerator, and the denominator is above 0.</summary>
public readonly record struct Fraction
{
    /// <summary>A numerator or a denominator with more digits is lost (own choice).</summary>
    private const long LargestPart = 9_999_999_999;

    /// <summary>From 2 on, a base with a larger exponent, and also its root, needs more than <see cref="LargestPart"/>.</summary>
    private const int LargestExponent = 34;

    private Fraction(BigInteger numerator, BigInteger denominator)
    {
        Numerator = numerator;
        Denominator = denominator;
    }

    public BigInteger Numerator { get; }

    public BigInteger Denominator { get; }

    public bool IsWhole => Denominator.IsOne;

    /// <summary>The value, rounded to 14 digits.</summary>
    /// <exception cref="OverflowException">The value is 10^100 or more.</exception>
    public El531thNumber Number => El531thNumber.FromRatio(Numerator, Denominator, 0);

    /// <exception cref="DivideByZeroException"><paramref name="denominator"/> is zero.</exception>
    public static Fraction Create(BigInteger numerator, BigInteger denominator)
    {
        if (denominator.IsZero)
        {
            throw new DivideByZeroException();
        }

        var divisor = BigInteger.GreatestCommonDivisor(numerator, denominator) * denominator.Sign;
        return new(numerator / divisor, denominator / divisor);
    }

    /// <summary>The exact value of a decimal number.</summary>
    public static Fraction FromNumber(El531thNumber number)
    {
        var power = number.Exponent - (El531thNumber.Digits - 1);
        return power >= 0
            ? new(number.SignedMantissa * BigInteger.Pow(10, power), BigInteger.One)
            : Create(number.SignedMantissa, BigInteger.Pow(10, -power));
    }

    /// <summary>
    /// The simplest fraction that equals a number other than 0, rounded to 14 digits. No other one has a smaller
    /// numerator or denominator, so if this one is too long for the display, all are.
    /// </summary>
    public static Fraction FindSimplest(El531thNumber number)
    {
        // The limits of the rounding are half a unit of the last digit away, below a power of ten only a tenth of it.
        var power = number.Exponent - El531thNumber.Digits;
        var middle = new BigInteger(number.Mantissa) * 20;
        var isPowerOfTen = number.Mantissa == El531thNumber.Create(1, 0).Mantissa;
        var low = middle - (isPowerOfTen ? 1 : 10);
        var high = middle + 10;
        var scale = BigInteger.Pow(10, Math.Abs(power)); // One unit is 10^power ÷ 2.
        var (numerator, denominator) = power >= 0
            ? FindSimplest(low * scale, 2, high * scale, 2)
            : FindSimplest(low, 2 * scale, high, 2 * scale);
        var simplest = new Fraction(number.IsNegative ? -numerator : numerator, denominator);
        return simplest.Number == number ? simplest : FromNumber(number);
    }

    public static Fraction operator -(Fraction value) => new(-value.Numerator, value.Denominator);

    public static Fraction operator +(Fraction left, Fraction right) => Create(
        (left.Numerator * right.Denominator) + (right.Numerator * left.Denominator),
        left.Denominator * right.Denominator);

    public static Fraction operator -(Fraction left, Fraction right) => left + -right;

    public static Fraction operator *(Fraction left, Fraction right) =>
        Create(left.Numerator * right.Numerator, left.Denominator * right.Denominator);

    /// <exception cref="DivideByZeroException"><paramref name="right"/> is zero.</exception>
    public static Fraction operator /(Fraction left, Fraction right) =>
        Create(left.Numerator * right.Denominator, left.Denominator * right.Numerator);

    /// <summary>Null if the numerator or the denominator has more than 10 digits.</summary>
    public Fraction? OrLost() => BigInteger.Abs(Numerator) <= LargestPart && Denominator <= LargestPart ? this : null;

    /// <summary>This fraction to the power of another one; null if the result is not a fraction or gets too long.</summary>
    public Fraction? Power(Fraction exponent)
    {
        if (exponent.Numerator.IsZero)
        {
            return Create(1, 1);
        }

        if (FindRoot(Numerator, exponent.Denominator) is not { } numerator
            || FindRoot(Denominator, exponent.Denominator) is not { } denominator
            || (numerator.IsZero && exponent.Numerator.Sign < 0))
        {
            return null;
        }

        // 0, 1, and −1 take every exponent.
        var power = BigInteger.Abs(exponent.Numerator);
        if (power > LargestExponent)
        {
            if (!denominator.IsOne || BigInteger.Abs(numerator) > 1)
            {
                return null;
            }

            power = power.IsEven ? 2 : 1;
        }

        var result = Create(BigInteger.Pow(numerator, (int)power), BigInteger.Pow(denominator, (int)power));
        return (exponent.Numerator.Sign < 0 ? Create(result.Denominator, result.Numerator) : result).OrLost();
    }

    /// <summary>The whole number whose power <paramref name="index"/> is <paramref name="value"/>, or null.</summary>
    private static BigInteger? FindRoot(BigInteger value, BigInteger index)
    {
        var size = BigInteger.Abs(value);
        if (index.IsOne || size <= 1)
        {
            return value.Sign < 0 && index.IsEven ? null : value;
        }

        if (index > LargestExponent || (value.Sign < 0 && index.IsEven))
        {
            return null;
        }

        // At most 10 digits, so the root as a double is at most a tiny bit away from the whole number.
        var root = new BigInteger(Math.Round(Math.Pow((double)size, 1 / (double)index)));
        return BigInteger.Pow(root, (int)index) == size ? root * value.Sign : null;
    }

    /// <summary>The fraction with the smallest denominator from a/b to c/d, both above 0.</summary>
    private static (BigInteger Numerator, BigInteger Denominator) FindSimplest(
        BigInteger a, BigInteger b, BigInteger c, BigInteger d)
    {
        var whole = BigInteger.DivRem(a, b, out var rest);
        if (rest.IsZero)
        {
            return (whole, 1);
        }

        if ((whole + 1) * d <= c)
        {
            return (whole + 1, 1);
        }

        var (numerator, denominator) = FindSimplest(d, c - (whole * d), b, rest);
        return ((whole * numerator) + denominator, numerator);
    }
}
