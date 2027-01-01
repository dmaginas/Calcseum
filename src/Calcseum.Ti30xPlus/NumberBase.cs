using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>The number base of the MODE menu (p. 4, 5).</summary>
public enum NumberBase
{
    Decimal,
    Hexadecimal,
    Binary,
    Octal,
}

/// <summary>
/// Reads and writes whole numbers in HEX, BIN, and OCT, with the range of each base and the two's complement of negative
/// numbers (p. 53, 54; Own choices of story 24: Range). Typed numbers, results, and RECALL VAR all come here.
/// </summary>
internal static class NumberBases
{
    /// <summary>A number in a base has at most so many digits; zeros before it do not count.</summary>
    private const int MostDigits = 10;

    private const string Digits = "0123456789ABCDEF";

    /// <summary>The number lies within the range of the base.</summary>
    /// <param name="base">HEX, BIN, or OCT.</param>
    public static bool Holds(NumberBase @base, BigInteger number)
    {
        var (_, _, smallest, largest) = MeasuresOf(@base);
        return number >= smallest && number <= largest;
    }

    /// <summary>Checks that the base has all of the typed digits, whatever number they give.</summary>
    /// <param name="base">HEX, BIN, or OCT.</param>
    /// <exception cref="Ti30xException">Syntax.</exception>
    public static void CheckDigits(NumberBase @base, string digits)
    {
        var (radix, _, _, _) = MeasuresOf(@base);
        if (digits.Any(digit => Digits.IndexOf(digit, StringComparison.Ordinal) >= radix))
        {
            throw new Ti30xException(Ti30xError.Syntax);
        }
    }

    /// <summary>The value of typed digits; those above the largest number stand for a negative one.</summary>
    /// <param name="base">HEX, BIN, or OCT.</param>
    /// <param name="digits">0 to 9 and A to F.</param>
    /// <exception cref="Ti30xException">Syntax for a digit that the base does not have, or Overflow.</exception>
    public static BigInteger Read(NumberBase @base, string digits)
    {
        CheckDigits(@base, digits);
        var (radix, modulus, _, largest) = MeasuresOf(@base);
        var significant = digits.TrimStart('0');
        if (significant.Length > MostDigits)
        {
            throw new Ti30xException(Ti30xError.Overflow);
        }

        var number = significant.Aggregate(
            BigInteger.Zero, (value, digit) => (value * radix) + Digits.IndexOf(digit, StringComparison.Ordinal));
        number -= number > largest ? modulus : 0;
        return Holds(@base, number) ? number : throw new Ti30xException(Ti30xError.Overflow);
    }

    /// <summary>The digits of a whole number, those of a negative one as its two's complement.</summary>
    /// <param name="base">HEX, BIN, or OCT.</param>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static string Write(NumberBase @base, BigInteger number)
    {
        if (!Holds(@base, number))
        {
            throw new Ti30xException(Ti30xError.Overflow);
        }

        var (radix, modulus, _, _) = MeasuresOf(@base);
        var rest = number.Sign < 0 ? number + modulus : number;
        var digits = "";
        do
        {
            digits = $"{Digits[(int)(rest % radix)]}{digits}";
            rest /= radix;
        }
        while (!rest.IsZero);

        return digits;
    }

    /// <summary>The range of HEX is that of the 10 digits of DEC, so it is narrower than its own 10 digits.</summary>
    private static (int Radix, BigInteger Modulus, BigInteger Smallest, BigInteger Largest) MeasuresOf(NumberBase @base) => @base switch
    {
        NumberBase.Hexadecimal => (16, BigInteger.One << 40, -9_999_999_999, 9_999_999_999),
        NumberBase.Octal => (8, BigInteger.One << 30, -(BigInteger.One << 29), (BigInteger.One << 29) - 1),
        NumberBase.Binary => (2, BigInteger.One << 10, -(BigInteger.One << 9), (BigInteger.One << 9) - 1),
        _ => throw new ArgumentOutOfRangeException(nameof(@base)),
    };
}
