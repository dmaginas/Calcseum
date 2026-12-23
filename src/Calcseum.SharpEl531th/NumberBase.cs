using System.Globalization;
using System.Numerics;
using System.Text;

namespace Calcseum.SharpEl531th;

/// <summary>
/// A base for whole numbers with up to 10 digits; the upper half of them stands for the negative numbers. The rules are
/// in el531th-behaviour.md, Own choices for story 6. Decimal numbers have no <see cref="NumberBase"/>.
/// </summary>
public sealed class NumberBase
{
    public const int MaxDigits = 10;

    /// <summary>
    /// So many units of the 14th digit a number can differ from a whole one and still count as this one, because each
    /// step of a calculation rounds.
    /// </summary>
    private const int Tolerance = 2;

    /// <summary>The number of different texts with 10 digits.</summary>
    private readonly long _modulus;

    private NumberBase(string name, int radix, DisplaySigns sign, long smallest, long largest)
    {
        Name = name;
        Radix = radix;
        Sign = sign;
        Smallest = smallest;
        Largest = largest;
        _modulus = (long)BigInteger.Pow(radix, MaxDigits);
    }

    // The limits are those of the table [16].
    public static NumberBase Binary { get; } = new("BIN", 2, DisplaySigns.Binary, -512, 511);

    public static NumberBase Pental { get; } = new("PEN", 5, DisplaySigns.Pental, -4_882_812, 4_882_812);

    public static NumberBase Octal { get; } = new("OCT", 8, DisplaySigns.Octal, -536_870_912, 536_870_911);

    public static NumberBase Hexadecimal { get; } =
        new("HEX", 16, DisplaySigns.Hexadecimal, -9_999_999_999, 9_999_999_999);

    /// <summary>As in the upper line after ▶.</summary>
    public string Name { get; }

    public int Radix { get; }

    public DisplaySigns Sign { get; }

    public long Smallest { get; }

    public long Largest { get; }

    /// <summary>The character of a digit from 0 to 15 in the upper line.</summary>
    public static char ToCharacter(int digit) => "0123456789ABCDEF"[digit];

    /// <summary>The lower line shows some letters small.</summary>
    public static string ToLowerLine(string digits) => digits.Replace('B', 'b').Replace('D', 'd');

    /// <summary>Cuts off the places after the decimal point. A number that is almost whole counts as this whole one.</summary>
    public static BigInteger Cut(El531thNumber value)
    {
        const int lastPlace = El531thNumber.Digits - 1;
        if (value.Exponent >= lastPlace)
        {
            return value.SignedMantissa * BigInteger.Pow(10, value.Exponent - lastPlace);
        }

        if (value.Exponent < -1)
        {
            return BigInteger.Zero;
        }

        var divisor = BigInteger.Pow(10, lastPlace - value.Exponent);
        var whole = BigInteger.DivRem(value.Mantissa, divisor, out var rest);

        // The next whole number can have a digit more; then a unit of its 14th digit is ten times as large.
        var next = El531thNumber.Create(whole + 1, 0);
        if (divisor - rest <= Tolerance * BigInteger.Pow(10, next.Exponent - value.Exponent))
        {
            whole++;
        }

        return value.IsNegative ? -whole : whole;
    }

    /// <summary>The whole number that a number equals or almost equals; null if there is none.</summary>
    public static BigInteger? FindWhole(El531thNumber value)
    {
        var whole = Cut(value);
        var unit = BigInteger.Pow(10, Math.Max(El531thNumber.Digits - 1 - El531thNumber.Create(whole, 0).Exponent, 0));
        var difference = Fraction.FromNumber(value) - Fraction.Create(whole, 1);
        return BigInteger.Abs(difference.Numerator) * unit <= Tolerance * difference.Denominator ? whole : null;
    }

    /// <summary>The value of a number as it is typed. Zeros at its beginning do not count.</summary>
    /// <exception cref="OverflowException">It has too many digits, or it lies between the positive and the negative numbers.</exception>
    public El531thNumber Read(string digits)
    {
        var significant = digits.TrimStart('0');
        if (significant.Length > MaxDigits)
        {
            throw new OverflowException();
        }

        var value = significant.Aggregate(
            0L, (sum, digit) => (sum * Radix) + int.Parse(digit.ToString(), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
        return CheckRange(value > Largest ? value - _modulus : value);
    }

    /// <summary>The digits of a whole number inside the range; a negative one is a complement.</summary>
    public string Format(El531thNumber value)
    {
        var rest = (long)Cut(value);
        rest = rest < 0 ? rest + _modulus : rest;
        var digits = new StringBuilder();
        do
        {
            digits.Insert(0, ToCharacter((int)(rest % Radix)));
            rest /= Radix;
        }
        while (rest > 0);

        return digits.ToString();
    }

    /// <summary>The value as a number of this base.</summary>
    /// <exception cref="OverflowException">It is outside the range.</exception>
    public El531thNumber Convert(El531thNumber value) => CheckRange(Cut(value));

    /// <summary>Changes the sign of a number that is being typed. The digits stay if there is no such number, and with 0.</summary>
    public string Negate(string digits)
    {
        try
        {
            return Format(Convert(-Read(digits)));
        }
        catch (OverflowException)
        {
            return digits;
        }
    }

    /// <summary>NEG: only the range looks at the whole number, the value keeps its places.</summary>
    /// <exception cref="OverflowException">The value or the result is outside the range.</exception>
    public El531thNumber Negate(El531thNumber value)
    {
        Convert(value);
        Convert(-value);
        return -value;
    }

    /// <summary>NOT: all bits of the two's complement change, so it is −x − 1.</summary>
    /// <exception cref="OverflowException">The value or the result is outside the range.</exception>
    public El531thNumber Not(El531thNumber value) => CheckRange(~ToBits(value));

    /// <summary>AND, OR, XOR, or XNOR of the bits of the two's complement.</summary>
    /// <exception cref="OverflowException">A value or the result is outside the range.</exception>
    internal El531thNumber Combine(SymbolKind operation, El531thNumber left, El531thNumber right)
    {
        var (x, y) = (ToBits(left), ToBits(right));
        return CheckRange(operation switch
        {
            SymbolKind.And => x & y,
            SymbolKind.Or => x | y,
            SymbolKind.Xor => x ^ y,
            SymbolKind.Xnor => ~(x ^ y),
            _ => throw new InvalidOperationException($"{operation} is not a logical operation."),
        });
    }

    private long ToBits(El531thNumber value) => (long)Cut(Convert(value));

    private El531thNumber CheckRange(BigInteger value) => value >= Smallest && value <= Largest
        ? El531thNumber.Create(value, 0)
        : throw new OverflowException();
}
