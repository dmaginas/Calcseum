using System.Globalization;
using System.Numerics;

namespace Calcseum.SharpEl531th;

/// <summary>The notations of the menu SET UP, in the order of their digits.</summary>
internal enum Notation
{
    Fix,
    Sci,
    Eng,
    Norm1,
    Norm2,
}

/// <summary>The lower line: up to 10 digits with a sign, a decimal point, and high strokes, and an exponent or "".</summary>
internal readonly record struct NumberText(string Number, string Exponent)
{
    /// <summary>The same number as the upper line writes it: 1.5E05, 2r1r2, or 2°30°0°.</summary>
    public string EquationText
    {
        get
        {
            var number = Number.Replace("'", "", StringComparison.Ordinal).Replace('′', '°').Replace('"', '°').TrimEnd('.');
            return Exponent.Length > 0 ? $"{number}E{Exponent}" : number;
        }
    }
}

/// <summary>Shows a number in a notation (el531th-behaviour.md, Digits of the result).</summary>
/// <param name="Tab">The places after the decimal point with FIX, SCI, and ENG.</param>
internal readonly record struct NumberFormat(Notation Notation, int Tab)
{
    private const int Places = 10;

    /// <summary>The setting after RESET.</summary>
    public static NumberFormat Default { get; } = new(Notation.Norm1, Places - 1);

    public NumberText Format(El531thNumber value) => Notation switch
    {
        Notation.Fix => FormatFixed(value),
        Notation.Sci => FormatExponential(value, 1),
        Notation.Eng => FormatExponential(value, 3),
        Notation.Norm1 => FormatNormal(value, 1 - Places),
        Notation.Norm2 => FormatNormal(value, -2),
        _ => throw new InvalidOperationException($"Unknown notation {Notation}."),
    };

    /// <summary>A fraction and a time look the same in all notations.</summary>
    public NumberText Format(El531thValue value) => value.Form switch
    {
        ValueForm.Decimal => Format(value.Number),
        ValueForm.Time => new(FormatTime(value.Number), ""),
        _ => new(JoinFraction(value.Number.IsNegative, value.FractionText), ""),
    };

    /// <summary>The value that the display shows. A fraction is exact already.</summary>
    public El531thValue Modify(El531thValue value)
    {
        if (value.Form == ValueForm.Time)
        {
            var shown = Sexagesimal.FromNumber(value.Number).Number;
            return value with { Number = value.Number.IsNegative ? -shown : shown };
        }

        return value.IsFraction ? value : new(Modify(value.Number));
    }

    /// <summary>The number that the display shows for a value.</summary>
    public El531thNumber Modify(El531thNumber value)
    {
        var (number, exponent) = Format(value);
        var parts = number.Replace("'", "", StringComparison.Ordinal).TrimStart('-').Split('.');
        var shown = El531thNumber.Create(
            BigInteger.Parse(parts[0] + parts[1], CultureInfo.InvariantCulture),
            (exponent.Length > 0 ? int.Parse(exponent, CultureInfo.InvariantCulture) : 0) - parts[1].Length);
        return value.IsNegative ? -shown : shown;
    }

    /// <summary>Joins the parts of a number: the decimal point is always there, and high strokes set apart three digits.</summary>
    public static string Join(bool isNegative, string whole, string places)
    {
        for (var i = whole.Length - 3; i > 0; i -= 3)
        {
            whole = whole.Insert(i, "'");
        }

        return $"{(isNegative ? "-" : "")}{whole}.{places}";
    }

    /// <summary>A fraction ends with a decimal point.</summary>
    /// <param name="parts">The numbers with <c>r</c> between them.</param>
    public static string JoinFraction(bool isNegative, string parts) => $"{(isNegative ? "-" : "")}{parts}.";

    /// <param name="parts">Degrees, minutes, and seconds. The later ones can be missing or empty; then they have no mark.</param>
    public static string JoinTime(bool isNegative, IEnumerable<string> parts) => (isNegative ? "-" : "")
        + string.Concat(parts.Zip("°′\"", (part, mark) => part.Length > 0 ? $"{part}{mark}" : ""));

    private static string FormatTime(El531thNumber value)
    {
        var time = Sexagesimal.FromNumber(value);
        return JoinTime(
            value.IsNegative,
            [$"{time.Degrees}", $"{time.Minutes}", time.Places.Length > 0 ? $"{time.Seconds}.{time.Places}" : $"{time.Seconds}"]);
    }

    /// <summary>NORM1 and NORM2: rounded to 10 digits, then cut to the places of the display.</summary>
    private static NumberText FormatNormal(El531thNumber value, int minExponent)
    {
        if (value.IsZero)
        {
            return new(Join(false, "0", ""), "");
        }

        var (rounded, exponent) = Round(value, Places);
        var digits = rounded.ToString(CultureInfo.InvariantCulture);
        if (exponent < minExponent || exponent >= Places)
        {
            return new(Join(value.IsNegative, digits[..1], digits[1..].TrimEnd('0')), FormatExponent(exponent));
        }

        var (whole, places) = exponent >= 0
            ? (digits[..(exponent + 1)], digits[(exponent + 1)..])
            : ("0", (new string('0', -exponent - 1) + digits)[..(Places - 1)]);
        return new(Join(value.IsNegative, whole, places.TrimEnd('0')), "");
    }

    private NumberText FormatFixed(El531thNumber value)
    {
        // Rounding can add a digit before the decimal point; then one place less fits behind it.
        for (var wholeDigits = Math.Max(value.Exponent + 1, 1); wholeDigits <= Places; wholeDigits++)
        {
            var places = Math.Min(Tab, Places - wholeDigits);
            var rounded = RoundMantissa(value.Mantissa, value.Exponent + 1 + places);
            var digits = rounded.ToString(CultureInfo.InvariantCulture).PadLeft(places + 1, '0');
            if (digits.Length <= wholeDigits + places)
            {
                return new(Join(value.IsNegative && rounded != 0, digits[..^places], digits[^places..]), "");
            }
        }

        return FormatExponential(value, 1);
    }

    /// <param name="step">The exponent is a multiple of it.</param>
    private NumberText FormatExponential(El531thNumber value, int step)
    {
        if (value.IsZero)
        {
            return new(Join(false, "0", new string('0', Tab)), FormatExponent(0));
        }

        var wholeDigits = CountWholeDigits(value.Exponent);
        var (rounded, exponent) = Round(value, wholeDigits + Math.Min(Tab, Places - wholeDigits));
        var digits = rounded.ToString(CultureInfo.InvariantCulture);
        if (exponent != value.Exponent)
        {
            // Now it is a power of ten, so its places are zeros.
            wholeDigits = CountWholeDigits(exponent);
            digits = "1".PadRight(wholeDigits + Math.Min(Tab, Places - wholeDigits), '0');
        }

        return new(
            Join(value.IsNegative, digits[..wholeDigits], digits[wholeDigits..]),
            FormatExponent(exponent - wholeDigits + 1));

        int CountWholeDigits(int power) => (((power % step) + step) % step) + 1;
    }

    /// <summary>
    /// Rounds a number other than zero to this many digits. The largest numbers are cut, because the display has no
    /// exponent for 10^100.
    /// </summary>
    private static (long Digits, int Exponent) Round(El531thNumber value, int digits)
    {
        var rounded = RoundMantissa(value.Mantissa, digits);
        if (rounded < PowerOfTen(digits))
        {
            return (rounded, value.Exponent);
        }

        return value.Exponent == El531thNumber.MaxExponent
            ? (rounded - 1, value.Exponent)
            : (rounded / 10, value.Exponent + 1);
    }

    /// <summary>The first digits of the mantissa, rounded; with a negative count, the number is too small to be seen.</summary>
    private static long RoundMantissa(long mantissa, int digits)
    {
        if (digits < 0)
        {
            return 0;
        }

        var divisor = PowerOfTen(El531thNumber.Digits - digits);
        return (mantissa + (divisor / 2)) / divisor;
    }

    private static long PowerOfTen(int exponent)
    {
        var power = 1L;
        for (; exponent > 0; exponent--)
        {
            power *= 10;
        }

        return power;
    }

    private static string FormatExponent(int exponent) => exponent.ToString("00", CultureInfo.InvariantCulture);
}
