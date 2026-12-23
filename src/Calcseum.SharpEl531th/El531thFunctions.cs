using System.Numerics;

namespace Calcseum.SharpEl531th;

/// <summary>
/// The functions and conversions as exact mathematics, rounded to 14 digits. Each one throws an
/// <see cref="ArithmeticException"/> outside its range (el531th-behaviour.md, table [16]), also where mathematics allows
/// more, and for a result from 10^100 on.
/// </summary>
public static class El531thFunctions
{
    /// <summary>
    /// Decimal places of the fixed-point numbers. The smallest result, 10^-99, still has about 60 correct digits.
    /// </summary>
    private const int Places = 160;

    /// <summary>
    /// Results are first rounded to this many digits. This removes the tiny error of the series, so that exact results
    /// stay exact and ties are recognized as ties.
    /// </summary>
    private const int WorkingDigits = 50;

    /// <summary>e to minus this power is far below the smallest number.</summary>
    private const int ExponentLimit = 1000;

    /// <summary>
    /// So many units of the 14th digit an angle in RAD can differ from a multiple of π/2, because the key π and each step
    /// of the calculation are rounded.
    /// </summary>
    private const int AngleTolerance = 2;

    private const int MaxFactorial = 69;
    private const long MaxSelection = 9_999_999_999;

    private static readonly BigInteger One = BigInteger.Pow(10, Places);
    private static readonly BigInteger Ln10 =
        (6 * InverseHyperbolicTangentSeries(One / 3)) + (2 * InverseHyperbolicTangentSeries(One / 9)); // 3 ln 2 + ln 1.25
    private static readonly BigInteger PiFixed =
        (16 * ArcTangentSeries(One / 5)) - (4 * ArcTangentSeries(One / 239)); // Machin

    private static readonly El531thNumber NumberOne = El531thNumber.Create(1, 0);

    /// <summary>The limit of eˣ, sinh, cosh, and tanh.</summary>
    private static readonly El531thNumber LargestPowerOfE = El531thNumber.Create(2_302_585_092, -7);
    private static readonly El531thNumber CubeLimit = El531thNumber.Create(215_443_469, 25);
    private static readonly El531thNumber InverseHyperbolicLimit = El531thNumber.Create(1, 50);

    /// <summary>The number that the key π enters.</summary>
    public static El531thNumber Pi { get; } = Round(PiFixed);

    public static El531thNumber Sine(El531thNumber x, AngularUnit unit) => Round(SineAndCosine(x, unit).Sine);

    public static El531thNumber Cosine(El531thNumber x, AngularUnit unit) => Round(SineAndCosine(x, unit).Cosine);

    public static El531thNumber Tangent(El531thNumber x, AngularUnit unit)
    {
        var (sine, cosine) = SineAndCosine(x, unit);
        return Round(sine * One / cosine); // At 90° and the like, the division by zero is the error.
    }

    public static El531thNumber ArcSine(El531thNumber x, AngularUnit unit) => Round(FromRadians(ArcSineRadians(x), unit));

    public static El531thNumber ArcCosine(El531thNumber x, AngularUnit unit) =>
        Round(FromRadians((PiFixed / 2) - ArcSineRadians(x), unit));

    public static El531thNumber ArcTangent(El531thNumber x, AngularUnit unit) =>
        Round(FromRadians(Angle(One, ToFixed(x)), unit));

    public static El531thNumber HyperbolicSine(El531thNumber x)
    {
        var (power, inverse) = PowersOfE(x);
        return Round((power - inverse) / 2);
    }

    public static El531thNumber HyperbolicCosine(El531thNumber x)
    {
        var (power, inverse) = PowersOfE(x);
        return Round((power + inverse) / 2);
    }

    public static El531thNumber HyperbolicTangent(El531thNumber x)
    {
        var (power, inverse) = PowersOfE(x);
        return Round((power - inverse) * One / (power + inverse));
    }

    public static El531thNumber ArcHyperbolicSine(El531thNumber x)
    {
        Require(IsBelow(Abs(x), InverseHyperbolicLimit));
        var value = ToFixed(Abs(x));
        var result = Round(Ln(value + SquareRoot((value * value) + (One * One))));
        return x.IsNegative ? -result : result;
    }

    public static El531thNumber ArcHyperbolicCosine(El531thNumber x)
    {
        Require(!IsBelow(x, NumberOne) && IsBelow(x, InverseHyperbolicLimit));
        var value = ToFixed(x);
        return Round(Ln(value + SquareRoot((value * value) - (One * One))));
    }

    public static El531thNumber ArcHyperbolicTangent(El531thNumber x)
    {
        Require(IsBelow(Abs(x), NumberOne));
        var value = ToFixed(x);
        return Round(Ln((One + value) * One / (One - value)) / 2);
    }

    public static El531thNumber NaturalLogarithm(El531thNumber x) => Round(Ln(ToFixed(x)));

    public static El531thNumber CommonLogarithm(El531thNumber x) => Round(Ln(ToFixed(x)) * One / Ln10);

    /// <summary>eˣ</summary>
    public static El531thNumber Exponential(El531thNumber x)
    {
        Require(!IsBelow(LargestPowerOfE, x));
        return Exp(ToFixed(x));
    }

    /// <summary>10ˣ</summary>
    public static El531thNumber PowerOfTen(El531thNumber x) => ExpInRange(ToFixed(x) * Ln10 / One);

    public static El531thNumber Square(El531thNumber x) => x * x;

    public static El531thNumber Cube(El531thNumber x)
    {
        Require(IsBelow(Abs(x), CubeLimit));
        return El531thNumber.Create(BigInteger.Pow(x.SignedMantissa, 3), 3 * (x.Exponent - (El531thNumber.Digits - 1)));
    }

    public static El531thNumber Reciprocal(El531thNumber x) => NumberOne / x;

    public static El531thNumber SquareRoot(El531thNumber x)
    {
        Require(!x.IsNegative);
        return Round(SquareRoot(ToFixed(x) * One));
    }

    public static El531thNumber CubeRoot(El531thNumber x)
    {
        if (x.IsZero)
        {
            return x;
        }

        var root = Exp(Ln(ToFixed(Abs(x))) / 3);
        return x.IsNegative ? -root : root;
    }

    /// <summary>yˣ: a negative base takes an integer or 1/n with an odd n as exponent.</summary>
    public static El531thNumber Power(El531thNumber y, El531thNumber x)
    {
        if (y.IsZero)
        {
            Require(!x.IsNegative && !x.IsZero);
            return y;
        }

        if (!y.IsNegative)
        {
            return ExpInRange(Ln(ToFixed(y)) * ToFixed(x) / One);
        }

        var logarithm = Ln(ToFixed(-y));
        if (FindInteger(x) is { } exponent)
        {
            return WithSign(ExpInRange(logarithm * exponent), !exponent.IsEven);
        }

        var root = FindReciprocalInteger(x);
        Require(!root.IsEven);
        return -ExpInRange(logarithm / root);
    }

    /// <summary>ˣ√y: a negative radicand takes an odd integer or 1/n as index.</summary>
    public static El531thNumber Root(El531thNumber x, El531thNumber y)
    {
        Require(!x.IsZero);
        if (y.IsZero)
        {
            Require(!x.IsNegative);
            return y;
        }

        if (!y.IsNegative)
        {
            return ExpInRange(Ln(ToFixed(y)) * One / ToFixed(x));
        }

        var logarithm = Ln(ToFixed(-y));
        if (FindInteger(x) is { } index)
        {
            Require(!index.IsEven);
            return -ExpInRange(logarithm / index);
        }

        var exponent = FindReciprocalInteger(x);
        return WithSign(ExpInRange(logarithm * exponent), !exponent.IsEven);
    }

    /// <summary>n!</summary>
    public static El531thNumber Factorial(El531thNumber x)
    {
        var n = ReadCount(x, MaxFactorial);
        return El531thNumber.Create(Product(1, n), 0);
    }

    /// <summary>nPr = n! ÷ (n − r)!</summary>
    public static El531thNumber Permutations(El531thNumber n, El531thNumber r) =>
        El531thNumber.Create(CountPermutations(n, r).Permutations, 0);

    /// <summary>nCr = nPr ÷ r!; its range is that of nPr too.</summary>
    public static El531thNumber Combinations(El531thNumber n, El531thNumber r)
    {
        var (permutations, chosen) = CountPermutations(n, r);
        Require(chosen <= MaxFactorial);
        return El531thNumber.Create(permutations / Product(1, chosen), 0);
    }

    /// <summary>DRG▶: from DEG to RAD, from RAD to GRAD, or from GRAD to DEG.</summary>
    public static El531thNumber ConvertToNextUnit(El531thNumber x, AngularUnit unit) => unit switch
    {
        AngularUnit.Deg => Round(ToFixed(x) * PiFixed / (180 * One)),
        AngularUnit.Rad => Round(ToFixed(x) * 200 * One / PiFixed),
        AngularUnit.Grad => x * El531thNumber.Create(9, -1),
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, null),
    };

    /// <summary>→rθ. The angle is above −180° and at most 180°; that of the origin is 0.</summary>
    public static (El531thNumber R, El531thNumber Theta) ToPolar(El531thNumber x, El531thNumber y, AngularUnit unit)
    {
        var (horizontal, vertical) = (ToFixed(x), ToFixed(y));
        return (
            Round(SquareRoot((horizontal * horizontal) + (vertical * vertical))),
            Round(FromRadians(Angle(horizontal, vertical), unit)));
    }

    /// <summary>→xy</summary>
    public static (El531thNumber X, El531thNumber Y) ToRectangular(El531thNumber r, El531thNumber theta, AngularUnit unit)
    {
        Require(!r.IsNegative);
        var (sine, cosine) = SineAndCosine(theta, unit);
        return (Round(ToFixed(r) * cosine / One), Round(ToFixed(r) * sine / One));
    }

    /// <summary>x + p % of x; a negative p takes the percentage away.</summary>
    public static El531thNumber AddPercent(El531thNumber x, El531thNumber p)
    {
        var power = p.Exponent - (El531thNumber.Digits - 1);
        var shift = Math.Min(power, 0);
        var percentage = (100 * BigInteger.Pow(10, -shift)) + (p.SignedMantissa * BigInteger.Pow(10, power - shift));
        return El531thNumber.Create(x.SignedMantissa * percentage, x.Exponent - (El531thNumber.Digits - 1) + shift - 2);
    }

    /// <summary>p % of x</summary>
    public static El531thNumber TakePercent(El531thNumber x, El531thNumber p) =>
        El531thNumber.Create(
            x.SignedMantissa * p.SignedMantissa, x.Exponent + p.Exponent - (2 * (El531thNumber.Digits - 1)) - 2);

    /// <summary>The number of which x is p %.</summary>
    public static El531thNumber DivideByPercent(El531thNumber x, El531thNumber p) =>
        p.IsZero
            ? throw new DivideByZeroException()
            : El531thNumber.FromRatio(x.SignedMantissa, p.SignedMantissa, x.Exponent - p.Exponent + 2);

    /// <summary>ln with all places of the fixed-point numbers, for a calculation that goes on with it.</summary>
    internal static Fraction ExactLogarithm(El531thNumber x) => Fraction.Create(Ln(ToFixed(x)), One);

    /// <summary>eˣ of an exact argument. Only the result has to be below 10^100.</summary>
    internal static El531thNumber Exponential(Fraction x) => ExpInRange(x.Numerator * One / x.Denominator);

    /// <summary>The root with at least as many digits as the fixed-point numbers have places. That of a square is exact.</summary>
    internal static Fraction SquareRoot(Fraction x)
    {
        Require(x.Numerator.Sign >= 0);
        return Fraction.Create(SquareRoot(x.Numerator * x.Denominator * One * One), x.Denominator * One);
    }

    private static void Require(bool isInRange)
    {
        if (!isInRange)
        {
            throw new ArithmeticException("The argument is outside the range of the function.");
        }
    }

    private static El531thNumber Abs(El531thNumber x) => x.IsNegative ? -x : x;

    private static bool IsBelow(El531thNumber x, El531thNumber limit) => ToFixed(x) < ToFixed(limit);

    private static El531thNumber WithSign(El531thNumber x, bool isNegative) => isNegative ? -x : x;

    /// <summary>Exact, because the last digit of the smallest number is at 10^-112.</summary>
    private static BigInteger ToFixed(El531thNumber x) =>
        x.SignedMantissa * BigInteger.Pow(10, Places + x.Exponent - (El531thNumber.Digits - 1));

    /// <summary>Rounds <paramref name="value"/> × 10^<paramref name="powerOfTen"/> to the working digits, then to 14.</summary>
    private static El531thNumber Round(BigInteger value, int powerOfTen = 0)
    {
        var surplus = CountDigits(value) - WorkingDigits;
        if (surplus > 0)
        {
            var unit = BigInteger.Pow(10, surplus);
            value = (value + (value.Sign * unit / 2)) / unit;
            powerOfTen += surplus;
        }

        return El531thNumber.Create(value, powerOfTen - Places);
    }

    private static int CountDigits(BigInteger value) => BigInteger.Abs(value).ToString().Length;

    private static BigInteger? FindInteger(El531thNumber x)
    {
        var integer = BigInteger.DivRem(ToFixed(x), One, out var rest);
        return rest.IsZero ? integer : null;
    }

    /// <summary>The n of an x that equals 1/n, rounded to 14 digits.</summary>
    private static BigInteger FindReciprocalInteger(El531thNumber x)
    {
        var value = ToFixed(Abs(x));
        Require(value < One);
        var n = ((One * One / value) + (One / 2)) / One;
        n = x.IsNegative ? -n : n;
        Require(NumberOne / El531thNumber.Create(n, 0) == x);
        return n;
    }

    private static long ReadCount(El531thNumber x, long limit)
    {
        var count = FindInteger(x);
        Require(count >= 0 && count <= limit);
        return (long)count!.Value;
    }

    private static (BigInteger Permutations, long Chosen) CountPermutations(El531thNumber n, El531thNumber r)
    {
        var all = ReadCount(n, MaxSelection);
        var chosen = ReadCount(r, all);
        return (Product(all - chosen + 1, all), chosen);
    }

    /// <summary>The product of all integers from first to last; it stops with an error at 10^100.</summary>
    private static BigInteger Product(long first, long last)
    {
        var limit = BigInteger.Pow(10, El531thNumber.MaxExponent + 1);
        var product = BigInteger.One;
        for (var factor = last; factor >= first; factor--)
        {
            product *= factor;
            Require(product < limit);
        }

        return product;
    }

    /// <summary>The natural logarithm of a fixed-point number.</summary>
    private static BigInteger Ln(BigInteger x)
    {
        Require(x.Sign > 0);

        // x = mantissa × 10^exponent. The mantissa from 0.3 to 3 keeps the series short, and an x near 1 keeps its digits.
        var exponent = CountDigits(x) - 1 - Places;
        if (Shift(x, -exponent) > 3 * One)
        {
            exponent++;
        }

        var mantissa = Shift(x, -exponent);
        return (2 * InverseHyperbolicTangentSeries((mantissa - One) * One / (mantissa + One))) + (exponent * Ln10);
    }

    private static BigInteger Shift(BigInteger value, int powerOfTen) => powerOfTen >= 0
        ? value * BigInteger.Pow(10, powerOfTen)
        : value / BigInteger.Pow(10, -powerOfTen);

    /// <summary>e to the power of x, if −10^100 &lt; x ÷ ln 10 &lt; 100.</summary>
    private static El531thNumber ExpInRange(BigInteger x)
    {
        Require(x < 100 * Ln10 && x > -BigInteger.Pow(10, 100) * Ln10);
        return Exp(x);
    }

    private static El531thNumber Exp(BigInteger x)
    {
        if (x < -ExponentLimit * One)
        {
            return El531thNumber.Zero;
        }

        var (value, powerOfTen) = ExpSeries(x);
        return Round(value, powerOfTen);
    }

    /// <summary>e^x = value × 10^powerOfTen, so that small results keep their digits.</summary>
    private static (BigInteger Value, int PowerOfTen) ExpSeries(BigInteger x)
    {
        var powerOfTen = (int)(x / Ln10);
        var rest = x - (powerOfTen * Ln10);
        var sum = One;
        var term = One;
        for (var n = 1; !term.IsZero; n++)
        {
            term = term * rest / One / n;
            sum += term;
        }

        return (sum, powerOfTen);
    }

    /// <summary>eˣ and e⁻ˣ in the range of the hyperbolic functions.</summary>
    private static (BigInteger Power, BigInteger Inverse) PowersOfE(El531thNumber x)
    {
        Require(!IsBelow(LargestPowerOfE, Abs(x)));
        var (value, powerOfTen) = ExpSeries(ToFixed(Abs(x)));
        var power = Shift(value, powerOfTen);
        var inverse = One * One / power;
        return x.IsNegative ? (inverse, power) : (power, inverse);
    }

    private static (BigInteger Sine, BigInteger Cosine) SineAndCosine(El531thNumber x, AngularUnit unit)
    {
        var (quadrant, radians) = SplitAngle(Abs(x), unit);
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
    /// The quadrant from 0 to 3 and the rest in it. Multiples of a right angle have no rest, so their sine or cosine is
    /// exactly zero. In RAD, a number that is almost such a multiple counts as this multiple, except for 0.
    /// </summary>
    private static (int Quadrant, BigInteger Radians) SplitAngle(El531thNumber angle, AngularUnit unit)
    {
        var value = ToFixed(angle);
        var tenToTen = BigInteger.Pow(10, 10);
        if (unit == AngularUnit.Rad)
        {
            Require(value < PiFixed * tenToTen / 180);
            var nearest = ((2 * value) + (PiFixed / 2)) / PiFixed;
            if (!nearest.IsZero)
            {
                var multiple = Round(nearest * PiFixed / 2);
                var unitOfLastDigit = BigInteger.Pow(10, Places + multiple.Exponent - (El531thNumber.Digits - 1));
                if (BigInteger.Abs(value - ToFixed(multiple)) <= AngleTolerance * unitOfLastDigit)
                {
                    return ((int)(nearest % 4), BigInteger.Zero);
                }
            }

            var quadrants = BigInteger.DivRem(2 * value, PiFixed, out var doubledRest);
            return ((int)(quadrants % 4), doubledRest / 2);
        }

        var rightAngle = unit == AngularUnit.Deg ? 90 : 100;
        Require(value * 90 < tenToTen * rightAngle * One);
        var count = BigInteger.DivRem(value, rightAngle * One, out var rest);
        return ((int)(count % 4), rest * PiFixed / (2 * rightAngle * One));
    }

    private static BigInteger FromRadians(BigInteger radians, AngularUnit unit) => unit switch
    {
        AngularUnit.Deg => radians * 180 * One / PiFixed,
        AngularUnit.Rad => radians,
        AngularUnit.Grad => radians * 200 * One / PiFixed,
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, null),
    };

    private static BigInteger ArcSineRadians(El531thNumber x)
    {
        Require(!IsBelow(NumberOne, Abs(x)));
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
