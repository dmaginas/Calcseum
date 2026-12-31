using System.Globalization;
using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>An exact fraction in lowest terms. The sign belongs to the numerator, and the denominator is above 0.</summary>
internal readonly record struct Rational
{
    // The default value is 0, so a denominator of 0 stands for 1.
    private readonly BigInteger _denominator;

    private Rational(BigInteger numerator, BigInteger denominator)
    {
        Numerator = numerator;
        _denominator = denominator;
    }

    public static Rational Zero { get; } = new(BigInteger.Zero, BigInteger.One);

    public static Rational One { get; } = new(BigInteger.One, BigInteger.One);

    public BigInteger Numerator { get; }

    public BigInteger Denominator => _denominator.IsZero ? BigInteger.One : _denominator;

    public bool IsZero => Numerator.IsZero;

    public bool IsWhole => Denominator.IsOne;

    public int Sign => Numerator.Sign;

    /// <exception cref="Ti30xException">Division by 0.</exception>
    public static Rational Create(BigInteger numerator, BigInteger denominator)
    {
        if (denominator.IsZero)
        {
            throw new Ti30xException(Ti30xError.DivisionByZero);
        }

        var divisor = BigInteger.GreatestCommonDivisor(numerator, denominator) * denominator.Sign;
        return new(numerator / divisor, denominator / divisor);
    }

    /// <summary>A decimal number as the tables of the constants and conversions write it, for example <c>6.626070040E-34</c>.</summary>
    public static Rational Parse(string text)
    {
        var parts = text.Split('E');
        var point = parts[0].IndexOf('.', StringComparison.Ordinal);
        var places = point < 0 ? 0 : parts[0].Length - 1 - point;
        var exponent = parts.Length > 1 ? int.Parse(parts[1], CultureInfo.InvariantCulture) : 0;
        var digits = BigInteger.Parse(parts[0].Replace(".", "", StringComparison.Ordinal), CultureInfo.InvariantCulture);
        return FromInteger(digits) * PowerOfTen(exponent - places);
    }

    public static Rational FromInteger(BigInteger value) => Create(value, BigInteger.One);

    /// <summary>10 to the power, also below 0.</summary>
    public static Rational PowerOfTen(int exponent) => exponent >= 0
        ? FromInteger(BigInteger.Pow(10, exponent))
        : Create(BigInteger.One, BigInteger.Pow(10, -exponent));

    public static Rational operator -(Rational value) => Create(-value.Numerator, value.Denominator);

    public static Rational operator +(Rational left, Rational right) => Create(
        (left.Numerator * right.Denominator) + (right.Numerator * left.Denominator), left.Denominator * right.Denominator);

    public static Rational operator -(Rational left, Rational right) => left + -right;

    public static Rational operator *(Rational left, Rational right) =>
        Create(left.Numerator * right.Numerator, left.Denominator * right.Denominator);

    /// <exception cref="Ti30xException">Division by 0.</exception>
    public static Rational operator /(Rational left, Rational right) =>
        Create(left.Numerator * right.Denominator, left.Denominator * right.Numerator);

    public static bool operator <(Rational left, Rational right) => left.CompareTo(right) < 0;

    public static bool operator >(Rational left, Rational right) => left.CompareTo(right) > 0;

    public static bool operator <=(Rational left, Rational right) => left.CompareTo(right) <= 0;

    public static bool operator >=(Rational left, Rational right) => left.CompareTo(right) >= 0;

    public Rational Abs() => Sign < 0 ? -this : this;

    public int CompareTo(Rational other) =>
        (Numerator * other.Denominator).CompareTo(other.Numerator * Denominator);

    /// <summary>The power of ten of the first digit, for a value other than 0: 0 for 1 to 9.99…, -1 for 0.1 to 0.99….</summary>
    public int Magnitude()
    {
        var value = Abs();
        var guess = CountDigits(value.Numerator) - CountDigits(value.Denominator);
        // The guess is the magnitude or one more.
        return value < PowerOfTen(guess) ? guess - 1 : guess;
    }

    public override string ToString() => IsWhole ? $"{Numerator}" : $"{Numerator}/{Denominator}";

    internal static int CountDigits(BigInteger value) => BigInteger.Abs(value).ToString().Length;
}
