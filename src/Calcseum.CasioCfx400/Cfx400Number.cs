using System.Globalization;
using System.Numerics;

namespace Calcseum.CasioCfx400;

/// <summary>
/// An exact decimal number with at most 12 significant digits: <see cref="Mantissa"/> × 10^<see cref="Exponent"/>. The
/// mantissa has no zeros at its end, so that each value has one form. Its size is 0, or from 10^-99 up to below 10^100.
/// </summary>
internal readonly record struct Cfx400Number
{
    /// <summary>The digits inside (decided 2026-12-28).</summary>
    public const int Digits = 12;

    /// <summary>The digits of the display.</summary>
    public const int ShownDigits = 8;

    public const int MaxExponent = 99;

    private static readonly BigInteger Ten = 10;

    private Cfx400Number(BigInteger mantissa, int exponent)
    {
        Mantissa = mantissa;
        Exponent = exponent;
    }

    public static Cfx400Number Zero => default;

    public static Cfx400Number One { get; } = new(1, 0);

    /// <summary>The signed digits, without zeros at the end.</summary>
    public BigInteger Mantissa { get; }

    /// <summary>The power of ten of the last digit of <see cref="Mantissa"/>.</summary>
    public int Exponent { get; }

    public bool IsZero => Mantissa.IsZero;

    public bool IsNegative => Mantissa.Sign < 0;

    /// <summary>The power of ten of the first digit: 0 for 5, 2 for 123, −3 for 0.001.</summary>
    public int Magnitude => IsZero ? 0 : CountDigits(Mantissa) - 1 + Exponent;

    public static Cfx400Number operator -(Cfx400Number number) => new(-number.Mantissa, number.Exponent);

    public Cfx400Number Abs() => IsNegative ? -this : this;

    /// <summary>
    /// Rounds numerator ÷ denominator × 10^powerOfTen to 12 digits, a tie away from zero (decided 2026-12-28). A size from
    /// 10^100 on is an error; one below 10^-99 becomes 0.
    /// </summary>
    /// <exception cref="ArithmeticException">The result is too large, or the denominator is 0.</exception>
    public static Cfx400Number Round(BigInteger numerator, BigInteger denominator, int powerOfTen = 0)
    {
        if (denominator.IsZero)
        {
            throw new DivideByZeroException();
        }

        if (numerator.IsZero)
        {
            return Zero;
        }

        var isNegative = numerator.Sign != denominator.Sign;
        numerator = BigInteger.Abs(numerator);
        denominator = BigInteger.Abs(denominator);

        // The quotient gets 13 digits: 12 and the one that decides the rounding.
        var shift = Digits + 1 - (CountDigits(numerator) - CountDigits(denominator));
        BigInteger quotient;
        while (true)
        {
            quotient = shift >= 0
                ? numerator * BigInteger.Pow(Ten, shift) / denominator
                : numerator / (denominator * BigInteger.Pow(Ten, -shift));
            var digits = CountDigits(quotient);
            if (digits == Digits + 1)
            {
                break;
            }

            shift += Digits + 1 - digits;
        }

        var mantissa = (quotient + 5) / 10;
        return Create(isNegative ? -mantissa : mantissa, powerOfTen - shift + 1);
    }

    /// <summary>The number with these digits, which must not be more than 12 after the zeros at the end are gone.</summary>
    /// <exception cref="ArithmeticException">The number is too large.</exception>
    public static Cfx400Number Create(BigInteger mantissa, int exponent)
    {
        if (mantissa.IsZero)
        {
            return Zero;
        }

        while (mantissa % 10 == 0)
        {
            mantissa /= 10;
            exponent++;
        }

        if (CountDigits(mantissa) > Digits)
        {
            return Round(mantissa, 1, exponent);
        }

        var number = new Cfx400Number(mantissa, exponent);
        if (number.Magnitude > MaxExponent)
        {
            throw new OverflowException("The result is 10^100 or larger.");
        }

        return number.Magnitude < -MaxExponent ? Zero : number;
    }

    public static Cfx400Number FromInteger(BigInteger value) => Create(value, 0);

    public static Cfx400Number operator +(Cfx400Number left, Cfx400Number right)
    {
        if (left.IsZero)
        {
            return right;
        }

        if (right.IsZero)
        {
            return left;
        }

        var exponent = Math.Min(left.Exponent, right.Exponent);
        return Round(left.Scale(exponent) + right.Scale(exponent), 1, exponent);
    }

    public static Cfx400Number operator -(Cfx400Number left, Cfx400Number right) => left + -right;

    public static Cfx400Number operator *(Cfx400Number left, Cfx400Number right) =>
        Round(left.Mantissa * right.Mantissa, 1, left.Exponent + right.Exponent);

    /// <exception cref="DivideByZeroException">The right number is 0.</exception>
    public static Cfx400Number operator /(Cfx400Number left, Cfx400Number right) =>
        Round(left.Mantissa, right.Mantissa, left.Exponent - right.Exponent);

    public int CompareTo(Cfx400Number other)
    {
        if (Mantissa.Sign != other.Mantissa.Sign)
        {
            return Mantissa.Sign.CompareTo(other.Mantissa.Sign);
        }

        var exponent = Math.Min(Exponent, other.Exponent);
        return Scale(exponent).CompareTo(other.Scale(exponent));
    }

    /// <summary>The integer value, if the number is an integer.</summary>
    public BigInteger? ToInteger() => Exponent >= 0
        ? Mantissa * BigInteger.Pow(Ten, Exponent)
        : null; // Without zeros at the end, a negative exponent means a fraction.

    /// <summary>The number × 10^places, cut towards zero.</summary>
    public BigInteger ToFixed(int places) => Shift(Mantissa, Exponent + places);

    /// <summary>
    /// The text of the display: a number from 0.01 up to below 10^8 in size as it is, any other in scientific notation.
    /// Both are cut to 8 digits, not rounded, and lose the zeros at the end of the decimals.
    /// </summary>
    public (string Digits, string Exponent) Format()
    {
        if (IsZero)
        {
            return ("0.", "");
        }

        var magnitude = Magnitude;
        var sign = IsNegative ? "-" : "";
        if (magnitude is >= -2 and < ShownDigits)
        {
            var places = ShownDigits - Math.Max(magnitude + 1, 1);
            return (sign + WithPoint(BigInteger.Abs(ToFixed(places)), places), "");
        }

        var mantissa = BigInteger.Abs(Shift(Mantissa, ShownDigits - CountDigits(Mantissa)));
        var exponent = magnitude.ToString("00", CultureInfo.InvariantCulture);
        return (sign + WithPoint(mantissa, ShownDigits - 1), exponent);
    }

    public override string ToString() =>
        Mantissa.ToString(CultureInfo.InvariantCulture) + "E" + Exponent.ToString(CultureInfo.InvariantCulture);

    internal static int CountDigits(BigInteger value) =>
        value.IsZero ? 1 : BigInteger.Abs(value).ToString(CultureInfo.InvariantCulture).Length;

    /// <summary>value × 10^powerOfTen, cut towards zero.</summary>
    internal static BigInteger Shift(BigInteger value, int powerOfTen) => powerOfTen >= 0
        ? value * BigInteger.Pow(Ten, powerOfTen)
        : value / BigInteger.Pow(Ten, -powerOfTen);

    /// <summary>The mantissa for the exponent given, which is not above <see cref="Exponent"/>.</summary>
    private BigInteger Scale(int exponent) => Mantissa * BigInteger.Pow(Ten, Exponent - exponent);

    /// <summary>The digits with a point before the last places, without zeros at the end of the decimals.</summary>
    private static string WithPoint(BigInteger digits, int places)
    {
        var text = digits.ToString(CultureInfo.InvariantCulture).PadLeft(places + 1, '0');
        return text[..^places] + "." + text[^places..].TrimEnd('0');
    }
}
