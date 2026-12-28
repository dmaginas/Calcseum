using System.Numerics;

namespace Calcseum.CasioCfx400;

/// <summary>
/// The scientific functions as exact mathematics with fixed-point numbers of many places, rounded to 12 digits
/// (cfx400-behaviour.md, Scientific functions). Each throws an <see cref="ArithmeticException"/> outside the range that
/// the table gives, also where mathematics allows more, and for a result from 10^100 on.
/// </summary>
internal static class Cfx400Functions
{
    /// <summary>Places of the fixed-point numbers. The last digit of 10^-99 with 12 digits is at 10^-110.</summary>
    private const int Places = 160;

    /// <summary>
    /// Results are first rounded to this many digits. This removes the tiny error of the series, so that exact results
    /// stay exact and ties are recognized as ties.
    /// </summary>
    private const int WorkingDigits = 40;

    /// <summary>e to minus this power is far below the smallest number.</summary>
    private const int ExponentLimit = 1000;

    private const int MaxFactorial = 69;

    private static readonly BigInteger One = BigInteger.Pow(10, Places);

    private static readonly BigInteger Ln10 =
        (6 * InverseHyperbolicTangentSeries(One / 3)) + (2 * InverseHyperbolicTangentSeries(One / 9)); // 3 ln 2 + ln 1.25

    private static readonly BigInteger PiFixed =
        (16 * ArcTangentSeries(One / 5)) - (4 * ArcTangentSeries(One / 239)); // Machin

    /// <summary>The limit of eˣ (p. 17).</summary>
    private static readonly Cfx400Number LargestPowerOfE = Cfx400Number.Create(2_302_585, -4);

    private static readonly Cfx400Number SquareLimit = Cfx400Number.Create(1, 50);

    private static readonly Cfx400Number SexagesimalLimit = Cfx400Number.Create(1, 96);

    /// <summary>The number that π enters: 3.14159265359.</summary>
    public static Cfx400Number Pi { get; } = Round(PiFixed);

    public static Cfx400Number Sine(Cfx400Number x, Cfx400AngleUnit unit) => Round(SineAndCosine(x, unit).Sine);

    public static Cfx400Number Cosine(Cfx400Number x, Cfx400AngleUnit unit) => Round(SineAndCosine(x, unit).Cosine);

    public static Cfx400Number Tangent(Cfx400Number x, Cfx400AngleUnit unit)
    {
        var (sine, cosine) = SineAndCosine(x, unit);
        Require(!cosine.IsZero); // 90° and the like.
        return Round(sine * One / cosine);
    }

    public static Cfx400Number ArcSine(Cfx400Number x, Cfx400AngleUnit unit) =>
        Round(FromRadians(ArcSineRadians(x), unit));

    public static Cfx400Number ArcCosine(Cfx400Number x, Cfx400AngleUnit unit) =>
        Round(FromRadians((PiFixed / 2) - ArcSineRadians(x), unit));

    public static Cfx400Number ArcTangent(Cfx400Number x, Cfx400AngleUnit unit) =>
        Round(FromRadians(Angle(One, ToFixed(x)), unit));

    public static Cfx400Number NaturalLogarithm(Cfx400Number x) => Round(Ln(ToFixed(x)));

    public static Cfx400Number CommonLogarithm(Cfx400Number x) => Round(Ln(ToFixed(x)) * One / Ln10);

    /// <summary>10ˣ for x below 100.</summary>
    public static Cfx400Number PowerOfTen(Cfx400Number x) => ExpInRange(ToFixed(x) * Ln10 / One);

    /// <summary>eˣ for x up to 230.2585.</summary>
    public static Cfx400Number Exponential(Cfx400Number x)
    {
        Require(x.CompareTo(LargestPowerOfE) <= 0);
        return Exp(ToFixed(x));
    }

    /// <summary>
    /// xʸ. x &gt; 0: any y; x = 0: y &gt; 0; x &lt; 0: y an integer, or ±1/(2n+1) with an integer n.
    /// </summary>
    public static Cfx400Number Power(Cfx400Number x, Cfx400Number y)
    {
        if (x.IsZero)
        {
            Require(!y.IsNegative && !y.IsZero);
            return x;
        }

        if (!x.IsNegative)
        {
            return ExpInRange(Ln(ToFixed(x)) * ToFixed(y) / One);
        }

        var logarithm = Ln(ToFixed(-x));
        if (y.ToInteger() is { } exponent)
        {
            return WithSign(ExpInRange(logarithm * exponent), !exponent.IsEven);
        }

        var root = FindReciprocalInteger(y);
        Require(!root.IsEven);
        return -ExpInRange(logarithm / root);
    }

    /// <summary>
    /// x^(1/y). x &gt; 0: any y but 0; x = 0: y &gt; 0; x &lt; 0: y an odd integer, or ±1/n with a natural number n.
    /// </summary>
    public static Cfx400Number Root(Cfx400Number x, Cfx400Number y)
    {
        Require(!y.IsZero);
        if (x.IsZero)
        {
            Require(!y.IsNegative);
            return x;
        }

        if (!x.IsNegative)
        {
            return ExpInRange(Ln(ToFixed(x)) * One / ToFixed(y));
        }

        var logarithm = Ln(ToFixed(-x));
        if (y.ToInteger() is { } index)
        {
            Require(!index.IsEven);
            return -ExpInRange(logarithm / index);
        }

        var exponent = FindReciprocalInteger(y);
        return WithSign(ExpInRange(logarithm * exponent), !exponent.IsEven);
    }

    public static Cfx400Number SquareRoot(Cfx400Number x)
    {
        Require(!x.IsNegative);
        return Round(SquareRoot(ToFixed(x) * One));
    }

    /// <summary>x² for |x| below 10^50.</summary>
    public static Cfx400Number Square(Cfx400Number x)
    {
        Require(x.Abs().CompareTo(SquareLimit) < 0);
        return x * x;
    }

    public static Cfx400Number Reciprocal(Cfx400Number x) => Cfx400Number.One / x;

    /// <summary>x! for an integer from 0 to 69.</summary>
    public static Cfx400Number Factorial(Cfx400Number x)
    {
        var n = x.ToInteger();
        Require(n >= 0 && n <= MaxFactorial);
        var product = BigInteger.One;
        for (var factor = 2; factor <= (int)n!.Value; factor++)
        {
            product *= factor;
        }

        return Cfx400Number.FromInteger(product);
    }

    /// <summary>°′″ ← for |x| below 10^96: only its range; <see cref="Sexagesimal"/> writes the text.</summary>
    public static void RequireSexagesimalRange(Cfx400Number x) => Require(x.Abs().CompareTo(SexagesimalLimit) < 0);

    private static void Require(bool isInRange)
    {
        if (!isInRange)
        {
            throw new ArithmeticException("The argument is outside the range of the function.");
        }
    }

    private static Cfx400Number WithSign(Cfx400Number x, bool isNegative) => isNegative ? -x : x;

    /// <summary>Exact, because the last digit of the smallest number is at 10^-110.</summary>
    private static BigInteger ToFixed(Cfx400Number x) => x.ToFixed(Places);

    /// <summary>Rounds <paramref name="value"/> × 10^<paramref name="powerOfTen"/> to the working digits, then to 12.</summary>
    private static Cfx400Number Round(BigInteger value, int powerOfTen = 0)
    {
        var surplus = Cfx400Number.CountDigits(value) - WorkingDigits;
        if (surplus > 0)
        {
            var unit = BigInteger.Pow(10, surplus);
            value = (value + (value.Sign * unit / 2)) / unit;
            powerOfTen += surplus;
        }

        return Cfx400Number.Round(value, 1, powerOfTen - Places);
    }

    /// <summary>The n of a y that equals 1/n, rounded to 12 digits.</summary>
    private static BigInteger FindReciprocalInteger(Cfx400Number y)
    {
        var value = ToFixed(y.Abs());
        Require(value < One);
        var n = ((One * One / value) + (One / 2)) / One;
        n = y.IsNegative ? -n : n;
        Require(Cfx400Number.One / Cfx400Number.FromInteger(n) == y);
        return n;
    }

    /// <summary>The natural logarithm of a fixed-point number.</summary>
    private static BigInteger Ln(BigInteger x)
    {
        Require(x.Sign > 0);

        // x = mantissa × 10^exponent. The mantissa from 0.3 to 3 keeps the series short, and an x near 1 keeps its digits.
        var exponent = Cfx400Number.CountDigits(x) - 1 - Places;
        if (Cfx400Number.Shift(x, -exponent) > 3 * One)
        {
            exponent++;
        }

        var mantissa = Cfx400Number.Shift(x, -exponent);
        return (2 * InverseHyperbolicTangentSeries((mantissa - One) * One / (mantissa + One))) + (exponent * Ln10);
    }

    /// <summary>e to the power of x, if x ÷ ln 10 &lt; 100.</summary>
    private static Cfx400Number ExpInRange(BigInteger x)
    {
        Require(x < 100 * Ln10);
        return Exp(x);
    }

    private static Cfx400Number Exp(BigInteger x)
    {
        if (x < -ExponentLimit * One)
        {
            return Cfx400Number.Zero;
        }

        // e^x = sum × 10^powerOfTen, so that small results keep their digits.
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

    private static (BigInteger Sine, BigInteger Cosine) SineAndCosine(Cfx400Number x, Cfx400AngleUnit unit)
    {
        var (quadrant, radians) = SplitAngle(x.Abs(), unit);
        var sine = AlternatingSeries(radians, radians, 1);
        var cosine = AlternatingSeries(One, radians, 0);
        (sine, cosine) = quadrant switch
        {
            0 => (sine, cosine),
            1 => (cosine, -sine),
            2 => (-sine, -cosine),
            _ => (-cosine, sine),
        };
        return (x.IsNegative ? -sine : sine, cosine);
    }

    /// <summary>
    /// The quadrant from 0 to 3 and the rest in it, in radians. In DEG and GRA, multiples of a right angle have no rest,
    /// so their sine or cosine is exactly zero. The ranges: DEG |x| &lt; 1440°, RAD |x| ≤ 8π, GRA |x| &lt; 1600.
    /// </summary>
    private static (int Quadrant, BigInteger Radians) SplitAngle(Cfx400Number angle, Cfx400AngleUnit unit)
    {
        var value = ToFixed(angle);
        if (unit == Cfx400AngleUnit.Rad)
        {
            Require(value <= 8 * PiFixed);
            var quadrants = BigInteger.DivRem(2 * value, PiFixed, out var doubledRest);
            return ((int)(quadrants % 4), doubledRest / 2);
        }

        var (rightAngle, limit) = unit == Cfx400AngleUnit.Deg ? (90, 1440) : (100, 1600);
        Require(value < limit * One);
        var count = BigInteger.DivRem(value, rightAngle * One, out var rest);
        return ((int)(count % 4), rest * PiFixed / (2 * rightAngle * One));
    }

    private static BigInteger FromRadians(BigInteger radians, Cfx400AngleUnit unit) => unit switch
    {
        Cfx400AngleUnit.Deg => radians * 180 * One / PiFixed,
        Cfx400AngleUnit.Rad => radians,
        Cfx400AngleUnit.Gra => radians * 200 * One / PiFixed,
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, null),
    };

    private static BigInteger ArcSineRadians(Cfx400Number x)
    {
        Require(x.Abs().CompareTo(Cfx400Number.One) <= 0);
        var sine = ToFixed(x);
        return Angle(SquareRoot((One * One) - (sine * sine)), sine);
    }

    /// <summary>The angle of a point in radians, above −π and at most π.</summary>
    private static BigInteger Angle(BigInteger horizontal, BigInteger vertical)
    {
        if (vertical.Sign < 0)
        {
            return -Angle(horizontal, -vertical);
        }

        if (horizontal.Sign < 0)
        {
            return PiFixed - Angle(-horizontal, vertical);
        }

        if (vertical > horizontal)
        {
            return (PiFixed / 2) - Angle(vertical, horizontal);
        }

        if (vertical.IsZero)
        {
            return vertical;
        }

        // Halving the angle three times shortens the series.
        const int Halvings = 3;
        var tangent = vertical * One / horizontal;
        for (var i = 0; i < Halvings; i++)
        {
            tangent = tangent * One / (One + SquareRoot((One * One) + (tangent * tangent)));
        }

        return ArcTangentSeries(tangent) << Halvings;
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

    private static BigInteger ArcTangentSeries(BigInteger x) => OddPowerSeries(x, -(x * x / One));

    private static BigInteger InverseHyperbolicTangentSeries(BigInteger x) => OddPowerSeries(x, x * x / One);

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
