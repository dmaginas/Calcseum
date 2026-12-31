using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The functions of the menus MATH and NUM (sections Menus MATH and NUM and Own choices of story 14). An exact value stays
/// exact in all of them but round; a decimal one makes the result decimal. Signs, whole parts, and comparisons of roots and
/// π use all their digits, not the 13 of <see cref="Value.Number"/>.
/// </summary>
internal static class NumberFunctions
{
    /// <summary>round takes 0 to 9 decimals, as FIX does (own choice).</summary>
    private const int MostDecimals = 9;

    /// <summary>▸Pfactor takes whole numbers of up to 10 digits (own choice).</summary>
    private static readonly Rational LargestToFactor = Rational.FromInteger(9_999_999_999);

    /// <summary>The least common multiple; 0 if one of the values is 0 (own choice).</summary>
    /// <exception cref="Ti30xException">Domain for a value that is no whole number of 0 or more; Overflow.</exception>
    public static Value LeastCommonMultiple(Value left, Value right)
    {
        var (a, b) = (Natural(left), Natural(right));
        var multiple = a.IsZero || b.IsZero ? BigInteger.Zero : a / BigInteger.GreatestCommonDivisor(a, b) * b;
        return Value.Of(Rational.FromInteger(multiple), left.IsDecimal || right.IsDecimal);
    }

    /// <summary>The greatest common divisor; that of 0 and 0 is 0 (own choice).</summary>
    /// <exception cref="Ti30xException">Domain for a value that is no whole number of 0 or more.</exception>
    public static Value GreatestCommonDivisor(Value left, Value right) => Value.Of(
        Rational.FromInteger(BigInteger.GreatestCommonDivisor(Natural(left), Natural(right))), left.IsDecimal || right.IsDecimal);

    /// <summary>The absolute value; that of a complex value is √(a² + b²) (p. 60).</summary>
    public static Value Abs(Value value) => value.IsComplex
        ? ComplexNumbers.Abs(value)
        : Trigonometry.Approximate(value).Sign < 0 ? Arithmetic.Negate(value) : value;

    /// <summary>The value with this number of decimals, as a decimal number; ties go away from zero (own choice).</summary>
    /// <exception cref="Ti30xException">Domain for a number of decimals other than 0 to 9.</exception>
    public static Value Round(Value value, Value decimals) =>
        WholeOf(decimals) is { } places && places >= 0 && places <= MostDecimals
            ? Value.Decimal(Ti30xNumber.RoundToPlaces(Trigonometry.Approximate(value), (int)places).ToRational())
            : throw new Ti30xException(Ti30xError.Domain);

    /// <summary>iPart: the whole part, cut towards zero (own choice).</summary>
    public static Value WholePart(Value value) => Value.Of(Rational.FromInteger(Truncate(value)), value.IsDecimal);

    /// <summary>
    /// fPart: the value minus its whole part, by the rules of −. Where they make a root or a multiple of π decimal, it is
    /// taken with all its digits, so that the part of a large value stays below 1 (own choice).
    /// </summary>
    public static Value FractionalPart(Value value)
    {
        var whole = Rational.FromInteger(Truncate(value));
        var part = Arithmetic.Subtract(value, Value.Exact(whole));
        return value.Form is not null && part.IsDecimal ? Value.Decimal(Trigonometry.Approximate(value) - whole) : part;
    }

    /// <summary>int: the largest whole number that is not above the value (p. 22).</summary>
    public static Value Floor(Value value) => Value.Of(Rational.FromInteger(FloorOf(value)), value.IsDecimal);

    public static Value Minimum(Value left, Value right) => Choose(left, right, Compare(left, right) <= 0);

    public static Value Maximum(Value left, Value right) => Choose(left, right, Compare(left, right) >= 0);

    /// <summary>mod: a − b × int(a ÷ b), which has the sign of b (own choice).</summary>
    /// <exception cref="Ti30xException">Division by 0.</exception>
    public static Value Modulo(Value dividend, Value divisor)
    {
        var isDecimal = dividend.IsDecimal || divisor.IsDecimal;
        switch (dividend.Form, divisor.Form)
        {
            case (null, null):
                return Value.Of(Rest(dividend.Number, divisor.Number), isDecimal);
            case (PiMultiple left, PiMultiple right):
                return Value.OfPi(Rest(left.Factor, right.Factor));
            case (PiMultiple, _) or (_, PiMultiple):
                // Where the quotient is 0, the rest is the dividend, which stays exact.
                var (a, b) = (Trigonometry.Approximate(dividend), Trigonometry.Approximate(divisor));
                return !isDecimal && FloorOf(a / b).IsZero ? dividend : Value.Decimal(Rest(a, b));
            default:
                // A decimal number is a sum of roots too, one without a root.
                var rest = Rest(Arithmetic.SurdOf(dividend), Arithmetic.SurdOf(divisor));
                return isDecimal ? Value.Decimal(DigitsOf(rest)) : Value.Of(rest);
        }
    }

    /// <summary>The prime factors of a whole number from 1 to 9999999999 in rising order; none for 1.</summary>
    /// <exception cref="Ti30xException">Domain for any other value.</exception>
    public static IReadOnlyList<(long Prime, int Count)> PrimeFactors(Value value)
    {
        if (WholeOf(value) is not { } whole || whole < 1 || Rational.FromInteger(whole) > LargestToFactor)
        {
            throw new Ti30xException(Ti30xError.Domain);
        }

        var rest = (long)whole;
        var factors = new List<(long, int)>();
        for (var divisor = 2L; divisor * divisor <= rest; divisor += divisor == 2 ? 1 : 2)
        {
            var count = 0;
            for (; rest % divisor == 0; rest /= divisor)
            {
                count++;
            }

            if (count > 0)
            {
                factors.Add((divisor, count));
            }
        }

        if (rest > 1)
        {
            factors.Add((rest, 1));
        }

        return factors;
    }

    /// <summary>The whole number that the value is, also as a decimal number, or null.</summary>
    internal static BigInteger? WholeOf(Value value) =>
        value.Form is null && value.Number.IsWhole ? value.Number.Numerator : null;

    /// <summary>The whole number of 0 or more that the value is, also as a decimal number.</summary>
    /// <exception cref="Ti30xException">Domain for any other value.</exception>
    internal static BigInteger Natural(Value value) =>
        WholeOf(value) is { Sign: >= 0 } whole ? whole : throw new Ti30xException(Ti30xError.Domain);

    private static BigInteger Truncate(Value value) =>
        Trigonometry.Approximate(value).Sign < 0 ? -FloorOf(Arithmetic.Negate(value)) : FloorOf(value);

    private static BigInteger FloorOf(Value value)
    {
        if (value.Form is not Surd surd)
        {
            return FloorOf(Trigonometry.Approximate(value));
        }

        // The difference from the nearest whole number is exact before its digits are calculated, so that its sign is right.
        var nearest = Trigonometry.Nearest(surd.Approximate());
        return DigitsOf(Surd.Add(surd, Surd.Of(Rational.FromInteger(-nearest)))).Sign < 0 ? nearest - 1 : nearest;
    }

    private static BigInteger FloorOf(Rational value)
    {
        var whole = BigInteger.DivRem(value.Numerator, value.Denominator, out var remainder);
        return remainder.Sign < 0 ? whole - 1 : whole;
    }

    private static int Compare(Value left, Value right) => left.Form is PiMultiple || right.Form is PiMultiple
        ? Trigonometry.Approximate(left).CompareTo(Trigonometry.Approximate(right))
        : DigitsOf(Surd.Add(Arithmetic.SurdOf(left), Surd.Scale(Arithmetic.SurdOf(right), -Rational.One))).Sign;

    /// <summary>One of two values; it is decimal if one of them is.</summary>
    private static Value Choose(Value left, Value right, bool isLeft)
    {
        var chosen = isLeft ? left : right;
        return left.IsDecimal || right.IsDecimal ? chosen.ToDecimal() : chosen;
    }

    /// <exception cref="Ti30xException">Division by 0.</exception>
    private static Rational Rest(Rational dividend, Rational divisor) =>
        dividend - (divisor * Rational.FromInteger(FloorOf(dividend / divisor)));

    /// <exception cref="Ti30xException">Division by 0.</exception>
    private static Surd Rest(Surd dividend, Surd divisor)
    {
        // Each round takes away as many turns as the digits show; the next one corrects it with the exact rest.
        var size = DigitsOf(divisor);
        var rest = dividend;
        while (Trigonometry.Nearest(DigitsOf(rest) / size) is { IsZero: false } count)
        {
            rest = Surd.Add(rest, Surd.Scale(divisor, Rational.FromInteger(-count)));
        }

        return DigitsOf(rest).Sign * size.Sign < 0 ? Surd.Add(rest, divisor) : rest;
    }

    private static Rational DigitsOf(Surd surd) => surd.AsRational ?? surd.Approximate();
}
