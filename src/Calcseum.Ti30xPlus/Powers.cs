using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// Powers and roots (section Order of operations, level 4, and section Errors). They stay exact where the result is
/// rational, a square root of a rational, or a whole power of a sum of roots (section Exact results); else they are
/// calculated with far more than 13 digits on whole numbers and then rounded.
/// </summary>
internal static class Powers
{
    /// <summary>Digits of the fixed point numbers of <see cref="Exp"/> and <see cref="Ln"/>.</summary>
    private const int Places = 45;

    /// <summary>Above this index, a root is calculated as a power with the exponent 1/n.</summary>
    private const int LargestIndex = 50;

    private static readonly BigInteger Scale = BigInteger.Pow(10, Places);

    /// <summary>e^231 is above 1E100, so a larger exponent always overflows, and one below -231 always gives 0.</summary>
    private static readonly Rational LargestNaturalExponent = Rational.FromInteger(231);

    /// <summary>Above this exponent, a power of a root is decimal (own choice), so that no step takes long.</summary>
    private const int LargestExactExponent = 1000;

    /// <exception cref="Ti30xException">Domain, Division by 0, or Overflow.</exception>
    public static Value Power(Value @base, Value exponent)
    {
        if (@base.Form is not null && exponent.IsRational)
        {
            return IrrationalPower(@base, exponent.Number);
        }

        if (@base.Form is not null || exponent.Form is not null)
        {
            return Power(@base.ToDecimal(), exponent.ToDecimal());
        }

        var isDecimal = @base.IsDecimal || exponent.IsDecimal;
        var b = @base.Number;
        var e = exponent.Number;
        if (b.IsZero)
        {
            return e.Sign switch
            {
                0 => throw new Ti30xException(Ti30xError.Domain),
                < 0 => throw new Ti30xException(Ti30xError.DivisionByZero),
                _ => Value.Of(Rational.Zero, isDecimal),
            };
        }

        if (e.IsWhole)
        {
            return WholePower(b, e.Numerator, isDecimal);
        }

        // A negative base needs an exponent p/q with an odd q.
        var isNegative = false;
        if (b.Sign < 0)
        {
            if (e.Denominator.IsEven)
            {
                throw new Ti30xException(Ti30xError.Domain);
            }

            isNegative = !e.Numerator.IsEven;
            b = -b;
        }

        if (!isDecimal && e.Denominator <= LargestIndex && ExactRoot(b, (int)e.Denominator) is { } root)
        {
            var result = WholePower(root, e.Numerator, isDecimal: false);
            return isNegative ? Value.Exact(-result.Number) : result;
        }

        var power = Exp(e * Ln(b));
        return Value.Decimal(isNegative ? -power : power);
    }

    /// <summary>
    /// The square root: of an exact rational it is a simplified root (D20); of an irrational it is decimal (D23).
    /// </summary>
    /// <exception cref="Ti30xException">Domain or Overflow.</exception>
    public static Value SquareRoot(Value radicand)
    {
        var two = Value.Exact(Rational.FromInteger(2));
        if (!radicand.IsRational || radicand.Number.Sign < 0)
        {
            return Root(two, radicand.ToDecimal());
        }

        return Surd.SquareRoot(radicand.Number) is { } root ? Value.Of(root) : Root(two, radicand.ToDecimal());
    }

    /// <summary>The n-th root (section Errors: Domain); exact only where it is rational (D23).</summary>
    /// <exception cref="Ti30xException">Domain, Division by 0, or Overflow.</exception>
    public static Value Root(Value index, Value radicand)
    {
        if (!index.IsRational || !radicand.IsRational)
        {
            (index, radicand) = (index.ToDecimal(), radicand.ToDecimal());
        }

        var n = index.Number;
        var y = radicand.Number;
        if (n.IsZero)
        {
            throw new Ti30xException(Ti30xError.Domain);
        }

        var isOddWhole = n.IsWhole && !n.Numerator.IsEven;
        if (y.Sign < 0 && !isOddWhole)
        {
            throw new Ti30xException(Ti30xError.Domain);
        }

        var isDecimal = index.IsDecimal || radicand.IsDecimal;
        Value root;
        if (!n.IsWhole || BigInteger.Abs(n.Numerator) > LargestIndex)
        {
            root = Power(new Value(y.Abs(), radicand.IsDecimal), Value.Of(Rational.One / n.Abs(), index.IsDecimal));
        }
        else if (y.IsZero)
        {
            root = Value.Of(Rational.Zero, isDecimal);
        }
        else
        {
            var degree = (int)BigInteger.Abs(n.Numerator);
            root = !isDecimal && ExactRoot(y.Abs(), degree) is { } exact
                ? Value.Exact(exact)
                : Value.Decimal(ApproximateRoot(y.Abs(), degree));
        }

        if (y.Sign < 0)
        {
            root = Arithmetic.Negate(root);
        }

        return n.Sign < 0 ? Value.Of(Rational.One / root.Number, root.IsDecimal) : root;
    }

    /// <summary>
    /// A whole power of a sum of roots is multiplied out: (√2)² = 2 (D21). Any other power of an irrational is decimal,
    /// also π² (D22); π¹ stays.
    /// </summary>
    private static Value IrrationalPower(Value @base, Rational exponent)
    {
        if (exponent == Rational.One)
        {
            return @base;
        }

        if (@base.Form is not Surd surd || !exponent.IsWhole || ExactPower(surd, BigInteger.Abs(exponent.Numerator)) is not { } power)
        {
            return Power(@base.ToDecimal(), Value.Exact(exponent));
        }

        var value = Value.Of(power);
        return exponent.Sign < 0 ? Arithmetic.Divide(Value.Exact(Rational.One), value) : value;
    }

    /// <summary>A sum of roots, multiplied out to a whole power of at least 0.</summary>
    /// <returns>Null if the exponent is too large or the power gets too long.</returns>
    internal static Surd? ExactPower(Surd surd, BigInteger exponent)
    {
        if (exponent > LargestExactExponent)
        {
            return null;
        }

        // Squared once for each binary digit, so that also a sum of 50 roots takes only a moment.
        var power = Surd.Of(Rational.One);
        for (var bit = (int)exponent.GetBitLength() - 1; bit >= 0; bit--)
        {
            power = Surd.Multiply(power, power);
            if (!power.IsTooLong && !((exponent >> bit) & 1).IsZero)
            {
                power = Surd.Multiply(power, surd);
            }

            if (power.IsTooLong)
            {
                return null;
            }
        }

        return power;
    }

    private static Value WholePower(Rational b, BigInteger exponent, bool isDecimal)
    {
        if (exponent.Sign < 0)
        {
            b = Rational.One / b;
            exponent = -exponent;
        }

        var lower = BitLength(b.Numerator) - BitLength(b.Denominator) - 1;

        // 2^333 is above 1E100.
        if (lower > 0 && lower * exponent > 333)
        {
            throw new Ti30xException(Ti30xError.Overflow);
        }

        // A long exact power would take long and end below 1E-99 or very near 1 (own choice: then it is decimal).
        if ((BitLength(b.Numerator) + BitLength(b.Denominator)) * exponent > 20_000)
        {
            var power = Exp(Rational.FromInteger(exponent) * Ln(b.Abs()));
            return Value.Decimal(b.Sign < 0 && !exponent.IsEven ? -power : power);
        }

        var e = (int)exponent;
        return Value.Of(Rational.Create(BigInteger.Pow(b.Numerator, e), BigInteger.Pow(b.Denominator, e)), isDecimal);
    }

    /// <summary>The root of a value of at least 0 if it is rational, else null.</summary>
    private static Rational? ExactRoot(Rational value, int degree)
    {
        var numerator = IntegerRoot(value.Numerator, degree);
        var denominator = IntegerRoot(value.Denominator, degree);
        return BigInteger.Pow(numerator, degree) == value.Numerator && BigInteger.Pow(denominator, degree) == value.Denominator
            ? Rational.Create(numerator, denominator)
            : null;
    }

    /// <summary>The root of a value above 0, with far more than 13 correct digits.</summary>
    internal static Rational ApproximateRoot(Rational value, int degree)
    {
        var places = 30 + Math.Max(0, -value.Magnitude() / degree);
        var radicand = value.Numerator * BigInteger.Pow(value.Denominator, degree - 1) * BigInteger.Pow(10, places * degree);
        return Rational.Create(IntegerRoot(radicand, degree), value.Denominator * BigInteger.Pow(10, places));
    }

    /// <summary>The largest whole number whose power does not exceed the value (Newton's method).</summary>
    internal static BigInteger IntegerRoot(BigInteger value, int degree)
    {
        if (value.Sign <= 0 || degree == 1)
        {
            return value;
        }

        var x = BigInteger.One << (int)((BitLength(value) / degree) + 1);
        while (true)
        {
            var next = (((degree - 1) * x) + (value / BigInteger.Pow(x, degree - 1))) / degree;
            if (next >= x)
            {
                break;
            }

            x = next;
        }

        while (BigInteger.Pow(x + 1, degree) <= value)
        {
            x++;
        }

        while (BigInteger.Pow(x, degree) > value)
        {
            x--;
        }

        return x;
    }

    /// <summary>e to the power, with far more than 13 correct digits.</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    internal static Rational Exp(Rational exponent)
    {
        if (exponent > LargestNaturalExponent)
        {
            throw new Ti30xException(Ti30xError.Overflow);
        }

        if (exponent < -LargestNaturalExponent)
        {
            return Rational.Zero;
        }

        // e^x = 2^k × e^r with |r| at most ln 2.
        var ln2 = Ln2();
        var x = ToFixed(exponent);
        var k = BigInteger.DivRem(x, ln2, out var r);
        var sum = Scale;
        var term = Scale;
        for (var i = 1; !term.IsZero; i++)
        {
            term = term * r / Scale / i;
            sum += term;
        }

        var result = Rational.Create(sum, Scale);
        var power = Rational.FromInteger(BigInteger.Pow(2, (int)BigInteger.Abs(k)));
        return k.Sign >= 0 ? result * power : result / power;
    }

    /// <summary>The natural logarithm of a value above 0.</summary>
    internal static Rational Ln(Rational value)
    {
        // value = m × 2^k with m from 1/2 to 2, where the series of atanh is fast.
        var k = BitLength(value.Numerator) - BitLength(value.Denominator);
        var power = Rational.FromInteger(BigInteger.Pow(2, (int)Math.Abs(k)));
        var m = k >= 0 ? value / power : value * power;
        var result = (2 * Atanh(ToFixed((m - Rational.One) / (m + Rational.One)))) + (k * Ln2());
        return Rational.Create(result, Scale);
    }

    private static BigInteger Ln2() => 2 * Atanh(Scale / 3);

    /// <summary>atanh of a fixed point number with an absolute value of at most 1/3.</summary>
    private static BigInteger Atanh(BigInteger z)
    {
        var square = z * z / Scale;
        var power = z;
        var sum = BigInteger.Zero;
        for (var i = 1; !power.IsZero; i += 2)
        {
            sum += power / i;
            power = power * square / Scale;
        }

        return sum;
    }

    private static BigInteger ToFixed(Rational value) => value.Numerator * Scale / value.Denominator;

    internal static long BitLength(BigInteger value) => (long)BigInteger.Abs(value).GetBitLength();
}
