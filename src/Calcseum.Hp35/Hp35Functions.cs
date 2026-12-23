using System.Numerics;

namespace Calcseum.Hp35;

/// <summary>
/// The function keys as exact mathematics, rounded to 10 digits. Angles are in degrees.
/// A function returns null when its argument is improper. A negative zero is improper wherever a negative number is.
/// </summary>
public static class Hp35Functions
{
    /// <summary>
    /// Decimal places of the fixed-point numbers. The smallest result, 10^-99, still has about 60 correct digits.
    /// </summary>
    private const int Places = 160;

    /// <summary>
    /// Results are first rounded to this many digits. This removes the tiny error of the series,
    /// so that exact results stay exact and ties are recognized as ties.
    /// </summary>
    private const int WorkingDigits = 50;

    /// <summary>e to this power is far outside the range of the calculator, in both directions.</summary>
    private const int ExponentLimit = 1000;

    /// <summary>A power of ten that <see cref="Hp35Number.Create"/> limits to the largest number.</summary>
    private const int OverflowPower = 100;

    private static readonly BigInteger One = BigInteger.Pow(10, Places);
    private static readonly BigInteger Ln10 =
        (6 * InverseHyperbolicTangent(One / 3)) + (2 * InverseHyperbolicTangent(One / 9)); // 3 ln 2 + ln 1.25
    private static readonly BigInteger PiFixed =
        (16 * ArcTangentSeries(One / 5)) - (4 * ArcTangentSeries(One / 239)); // Machin

    /// <summary>The number that the key π enters.</summary>
    public static Hp35Number Pi { get; } = Round(PiFixed);

    public static Hp35Number? Reciprocal(Hp35Number x) => x.IsZero ? null : Hp35Number.Create(1, 0) / x;

    public static Hp35Number? SquareRoot(Hp35Number x) =>
        x.IsNegative ? null : Round(SquareRoot(ToFixed(x) * One));

    public static Hp35Number? NaturalLogarithm(Hp35Number x) => IsPositive(x) ? Round(Ln(x)) : null;

    public static Hp35Number? CommonLogarithm(Hp35Number x) => IsPositive(x) ? Round(Ln(x) * One / Ln10) : null;

    public static Hp35Number Exponential(Hp35Number x) => Exp(ToFixed(x));

    /// <summary>x to the power of y.</summary>
    public static Hp35Number? Power(Hp35Number x, Hp35Number y) =>
        IsPositive(x) ? Exp(Ln(x) * ToFixed(y) / One) : null;

    public static Hp35Number Sine(Hp35Number x) => Round(SineAndCosine(x).Sine);

    public static Hp35Number Cosine(Hp35Number x) => Round(SineAndCosine(x).Cosine);

    /// <summary>At 90° and the like the tangent overflows with the sign of the sine.</summary>
    public static Hp35Number Tangent(Hp35Number x)
    {
        var (sine, cosine) = SineAndCosine(x);
        return cosine.IsZero ? Hp35Number.Create(sine.Sign, OverflowPower) : Round(sine * One / cosine);
    }

    public static Hp35Number? ArcSine(Hp35Number x) =>
        ToFixed(x) is var sine && BigInteger.Abs(sine) <= One ? Round(ArcSineDegrees(sine)) : null;

    public static Hp35Number? ArcCosine(Hp35Number x) =>
        ToFixed(x) is var cosine && BigInteger.Abs(cosine) <= One
            ? Round((90 * One) - ArcSineDegrees(cosine))
            : null;

    public static Hp35Number ArcTangent(Hp35Number x) => Round(ArcTangentDegrees(ToFixed(x), One));

    private static bool IsPositive(Hp35Number x) => !x.IsNegative && !x.IsZero;

    /// <summary>Exact, because the last digit of the smallest number is at 10^-108.</summary>
    private static BigInteger ToFixed(Hp35Number x) =>
        x.SignedMantissa * BigInteger.Pow(10, Places + x.Exponent - (Hp35Number.Digits - 1));

    /// <summary>Rounds <paramref name="value"/> × 10^<paramref name="powerOfTen"/> to the working digits, then to 10.</summary>
    private static Hp35Number Round(BigInteger value, int powerOfTen = 0)
    {
        var surplus = BigInteger.Abs(value).ToString().Length - WorkingDigits;
        if (surplus > 0)
        {
            var unit = BigInteger.Pow(10, surplus);
            value = (value + (value.Sign * unit / 2)) / unit;
            powerOfTen += surplus;
        }

        return Hp35Number.Create(value, powerOfTen - Places);
    }

    private static BigInteger Ln(Hp35Number x)
    {
        // x = mantissa × 10^exponent. The mantissa from 0.3 to 3 keeps the series short,
        // and an x just below 1 keeps its digits.
        BigInteger mantissa = x.Mantissa;
        var unit = BigInteger.Pow(10, Hp35Number.Digits - 1);
        var exponent = x.Exponent;
        if (mantissa > 3 * unit)
        {
            unit *= 10;
            exponent++;
        }

        return (2 * InverseHyperbolicTangent((mantissa - unit) * One / (mantissa + unit))) + (exponent * Ln10);
    }

    private static Hp35Number Exp(BigInteger x)
    {
        // Without this limit an exponent such as 10^99 would need as many digits.
        if (BigInteger.Abs(x) > ExponentLimit * One)
        {
            return x.Sign > 0 ? Hp35Number.Create(1, OverflowPower) : Hp35Number.Zero;
        }

        // e^x = e^rest × 10^powerOfTen, so that small results keep their digits.
        var powerOfTen = (int)(x / Ln10);
        var rest = x - (powerOfTen * Ln10);
        var sum = One;
        var term = One;
        for (var n = 1; !term.IsZero; n++)
        {
            term = term * rest / One / n;
            sum += term;
        }

        return Round(sum, powerOfTen);
    }

    private static (BigInteger Sine, BigInteger Cosine) SineAndCosine(Hp35Number x)
    {
        // Exact in degrees, so that the sine of 180° and the cosine of 90° are exactly zero.
        var angle = BigInteger.Abs(ToFixed(x)) % (360 * One);
        var quadrant = (int)BigInteger.DivRem(angle, 90 * One, out var rest);

        var isAbove45 = rest > 45 * One;
        var radians = (isAbove45 ? (90 * One) - rest : rest) * PiFixed / (180 * One);
        var sine = AlternatingSeries(radians, radians, 1);
        var cosine = AlternatingSeries(One, radians, 0);
        if (isAbove45)
        {
            (sine, cosine) = (cosine, sine);
        }

        (sine, cosine) = quadrant switch
        {
            0 => (sine, cosine),
            1 => (cosine, -sine),
            2 => (-sine, -cosine),
            _ => (-cosine, sine),
        };
        return (x.IsNegative ? -sine : sine, cosine);
    }

    /// <summary>The series of the sine (from x, degree 1) or of the cosine (from 1, degree 0).</summary>
    private static BigInteger AlternatingSeries(BigInteger firstTerm, BigInteger x, int firstDegree)
    {
        var square = x * x / One;
        var sum = firstTerm;
        var term = firstTerm;
        for (var n = firstDegree + 2; !term.IsZero; n += 2)
        {
            term = -term * square / One / (n * (n - 1));
            sum += term;
        }

        return sum;
    }

    private static BigInteger ArcSineDegrees(BigInteger sine) =>
        ArcTangentDegrees(sine, SquareRoot((One * One) - (sine * sine)));

    /// <summary>The angle whose tangent is opposite / adjacent; adjacent is not negative.</summary>
    private static BigInteger ArcTangentDegrees(BigInteger opposite, BigInteger adjacent)
    {
        if (opposite.Sign < 0)
        {
            return -ArcTangentDegrees(-opposite, adjacent);
        }

        if (opposite > adjacent)
        {
            return (90 * One) - ArcTangentDegrees(adjacent, opposite);
        }

        // Halving the angle three times shortens the series.
        const int Halvings = 3;
        var tangent = opposite * One / adjacent;
        for (var i = 0; i < Halvings; i++)
        {
            tangent = tangent * One / (One + SquareRoot((One * One) + (tangent * tangent)));
        }

        return (ArcTangentSeries(tangent) << Halvings) * 180 * One / PiFixed;
    }

    private static BigInteger ArcTangentSeries(BigInteger x) => OddPowerSeries(x, -(x * x / One));

    private static BigInteger InverseHyperbolicTangent(BigInteger x) => OddPowerSeries(x, x * x / One);

    /// <summary>x + x·factor/3 + x·factor²/5 + …</summary>
    private static BigInteger OddPowerSeries(BigInteger x, BigInteger factor)
    {
        var sum = x;
        var power = x;
        for (var n = 3; !power.IsZero; n += 2)
        {
            power = power * factor / One;
            sum += power / n;
        }

        return sum;
    }

    /// <summary>The integer square root, rounded down.</summary>
    private static BigInteger SquareRoot(BigInteger value)
    {
        if (value.IsZero)
        {
            return value;
        }

        // Newton's method falls from a start above the root until it reaches it.
        var root = BigInteger.One << (int)((value.GetBitLength() + 1) / 2);
        while (true)
        {
            var next = (root + (value / root)) >> 1;
            if (next >= root)
            {
                return root;
            }

            root = next;
        }
    }
}
