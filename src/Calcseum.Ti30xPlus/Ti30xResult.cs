using System.Globalization;
using System.Numerics;
using System.Text;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The result of an entry as the screen shows it: a reduced improper fraction (section Fractions), an exact root or
/// multiple of π (section Exact results), an angle in degrees, minutes, and seconds, a mixed number, prime factors, or a decimal number of at most 10
/// digits (section Digits).
/// </summary>
/// <param name="Value">The whole value with its exact form, which the toggle shows in the other form.</param>
/// <param name="Answer">What <c>ans</c> gets: an exact result stays exact, a decimal one gets 13 digits.</param>
/// <param name="Shown">The result in the notation of the entry, which the screen lays out and enter in the history
/// pastes: <c>{41/9}</c>, <c>2√{2}</c>, <c>{5π/6}</c>, <c>0.625</c>, <c>6.67E⁻11</c>,
/// <c>1°30′0″</c>, <c>4{1/2}</c>, <c>2^{3}×3</c>.</param>
/// <param name="IsExact">A fraction, a root, a multiple of π, an angle of ▸DMS, a mixed number, or prime factors are shown: a form that the modes leave
/// alone and that ◂▸≈ makes decimal. False for a decimal or whole number.</param>
internal sealed record Ti30xResult(Value Value, Value Answer, Row Shown, bool IsExact)
{
    /// <summary>The reduced denominator is at most 1000 (D5d).</summary>
    private const int LargestDenominator = 1000;

    /// <summary>The value is below 1000 (D5f).</summary>
    private static readonly Rational FractionLimit = Rational.FromInteger(1000);

    /// <summary>From 1E10 seconds on, an angle stays decimal (own choice).</summary>
    private static readonly Rational SecondsLimit = Rational.PowerOfTen(10);

    private static readonly Rational LargestWholeAnswer = Rational.PowerOfTen(Ti30xNumber.Digits);

    /// <summary>False for <c>i</c>, which has no other form (own choice until story 5).</summary>
    public bool CanToggle { get; private init; } = true;

    /// <summary>A mixed number is shown, in MathPrint or in Classic.</summary>
    public bool IsMixed => Shown.Items.Any(item => item is MixedTemplate or Symbol { Text: Symbol.MixedSpace });

    /// <summary>The text form, with <c>-</c> for the negative sign: <c>-{2/3}</c>, <c>6.67E-11</c>.</summary>
    public string Text => Shown.ToText().Replace(Symbol.Negative, "-", StringComparison.Ordinal);

    /// <param name="mayBeFraction">The entry has no ÷ or %, or it has a fraction template (D6, D12).</param>
    /// <param name="converts">The entry ends with ▸f◂▸d, which changes between fraction and decimal.</param>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Ti30xResult Choose(Value value, bool mayBeFraction, bool converts)
    {
        if (value.Form is { } form)
        {
            // ▸f◂▸d leaves an exact root or multiple of π as it is (D24, D24b).
            return form.Fits(mayBeFraction) ? Exact(value) : Decimal(value);
        }

        var number = value.Number;
        var isFraction = value.IsRational && !number.IsWhole && mayBeFraction && Fits(number);
        if (converts && !number.IsWhole)
        {
            return !isFraction && FindFraction(value) is { } fraction ? Exact(Value.Exact(fraction)) : Decimal(value);
        }

        return isFraction ? Exact(value) : Decimal(value);
    }

    /// <summary>
    /// ◂▸≈: an exact result, or an angle of ▸DMS, becomes decimal; a decimal one becomes its exact form if it fits, else the fraction that
    /// ▸f◂▸d finds; a whole number stays (p. 8, D18).
    /// </summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Ti30xResult Toggle(Ti30xResult shown)
    {
        var value = shown.Value;
        if (!shown.CanToggle)
        {
            return shown;
        }

        if (shown.IsExact)
        {
            return Decimal(value);
        }

        if (value.Form is { } form)
        {
            return form.Fits(mayBeFraction: true) ? Exact(value) : Decimal(value);
        }

        if (value.Number.IsWhole)
        {
            return Decimal(value);
        }

        return FindFraction(value.IsRational ? value : value.ToDecimal()) is { } fraction
            ? Exact(Value.Exact(fraction))
            : Decimal(value);
    }

    /// <summary>
    /// ▸DMS: the same value and <c>ans</c>, shown in degrees, minutes, and seconds (p. 23, 24). The angle is rounded as a
    /// number of seconds, to at most 10 digits and at most 6 decimals (own choice).
    /// </summary>
    /// <param name="unit">The unit of the value.</param>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public Ti30xResult ToDms(AngleUnit unit)
    {
        const int digits = 10;
        const int mostPlaces = 6;
        Rational degrees;
        try
        {
            degrees = Trigonometry.Convert(Value, unit, AngleUnit.Degree).Number;
        }
        catch (Ti30xException)
        {
            // In degrees the angle leaves the range, so it is far above the limit of the seconds.
            return Decimal(Value) with { Answer = Answer };
        }

        var exact = degrees * Rational.FromInteger(3600);
        var places = Math.Clamp(digits - 1 - (exact.IsZero ? 0 : exact.Magnitude()), 0, mostPlaces);
        var seconds = Ti30xNumber.RoundToPlaces(exact, places).ToRational();
        if (seconds.Abs() >= SecondsLimit)
        {
            return Decimal(Value) with { Answer = Answer };
        }

        var whole = BigInteger.Divide(BigInteger.Abs(seconds.Numerator), seconds.Denominator);
        var rest = seconds.Abs() - Rational.FromInteger(whole - (whole % 60));
        var text = $"{(seconds.Sign < 0 ? "-" : "")}{whole / 3600}{Symbol.Degree}{whole / 60 % 60}{Symbol.Minute}"
            + $"{FormatFixed(Ti30xNumber.RoundToPlaces(rest, places))}{Symbol.Second}";
        return this with { Shown = DigitRow(text), IsExact = true };
    }

    /// <summary>
    /// ▸n/d◂▸Un/d: a fraction above 1 or below −1 as a mixed number, with the sign before its whole number; every other
    /// result stays (own choice). The value and <c>ans</c> are the same.
    /// </summary>
    public Ti30xResult ToMixed()
    {
        var number = Value.Number;
        if (!IsExact || !Value.IsRational || number.Abs() < Rational.One)
        {
            return this;
        }

        var whole = BigInteger.DivRem(BigInteger.Abs(number.Numerator), number.Denominator, out var rest);
        var row = DigitRow(number.Sign < 0 ? "-" : "");
        row.Add(new MixedTemplate(DigitRow($"{whole}"), DigitRow($"{rest}"), DigitRow($"{number.Denominator}")));
        return this with { Shown = row };
    }

    /// <summary>
    /// ▸Pfactor: the prime factors with × between them, equal ones as a power; 1 and a prime number show themselves (own
    /// choice). The value and <c>ans</c> are the same.
    /// </summary>
    /// <exception cref="Ti30xException">Domain for a value that is no whole number from 1 to 9999999999.</exception>
    public Ti30xResult ToFactors()
    {
        var row = new Row();
        foreach (var (prime, count) in NumberFunctions.PrimeFactors(Value))
        {
            if (row.Count > 0)
            {
                row.Add(new Symbol(Symbol.Multiply));
            }

            foreach (var digit in $"{prime}")
            {
                row.Add(new Symbol($"{digit}"));
            }

            if (count > 1)
            {
                row.Add(new PowerTemplate(DigitRow($"{count}")));
            }
        }

        return this with { Shown = row.Count > 0 ? row : DigitRow("1"), IsExact = true };
    }

    /// <summary><c>i</c> alone (D25); <c>ans</c> stays as it was (own choice until story 5).</summary>
    public static Ti30xResult Imaginary(Value answer) =>
        new(answer, answer, new Row(new Symbol(Symbol.Imaginary)), IsExact: false) { CanToggle = false };

    /// <summary>
    /// The result as the modes show it: a decimal or whole number in this form, from its 13 digits; an exact result, prime
    /// factors, an angle of ▸DMS, and <c>i</c> stay (REQ-11, p. 24). The values stay in full.
    /// </summary>
    public Ti30xResult In(NumberFormat format) =>
        IsExact || !CanToggle ? this : this with { Shown = DigitRow(format.Format(Answer.Number)) };

    private static Ti30xResult Exact(Value value)
    {
        if (value.Form is { } form)
        {
            return new(value, value, form.ToRow(), IsExact: true);
        }

        var number = value.Number;
        var row = new Row();
        if (number.Sign < 0)
        {
            row.Add(new Symbol(Symbol.Negative));
        }

        row.Add(new FractionTemplate(DigitRow($"{BigInteger.Abs(number.Numerator)}"), DigitRow($"{number.Denominator}")));
        return new(value, value, row, IsExact: true);
    }

    private static Ti30xResult Decimal(Value value)
    {
        var number = value.Number;
        var answer = value.IsRational && number.IsWhole && number.Abs() < LargestWholeAnswer
            ? value
            : Value.Decimal(number);
        return new(value, answer, DigitRow(FormatDecimal(answer.Number)), IsExact: false);
    }

    /// <summary>The characters of a number as symbols, with ⁻ for its signs.</summary>
    internal static Row DigitRow(string text) =>
        new(text.Select(character => new Symbol(character == '-' ? Symbol.Negative : $"{character}")));

    private static bool Fits(Rational number) =>
        number.Denominator <= LargestDenominator && number.Abs() < FractionLimit;

    /// <summary>A fraction for ▸f◂▸d: the value itself, or the simplest one with the same 13 digits.</summary>
    private static Rational? FindFraction(Value value)
    {
        if (value.IsRational)
        {
            return Fits(value.Number) ? value.Number : null;
        }

        // The convergents of the continued fraction are the simplest fractions near the value.
        var target = Ti30xNumber.FromRational(value.Number);
        var rest = value.Number;
        (BigInteger Numerator, BigInteger Denominator) before = (0, 1), current = (1, 0);
        while (current.Denominator <= LargestDenominator)
        {
            var whole = BigInteger.Divide(rest.Numerator - (rest.Sign < 0 ? rest.Denominator - 1 : 0), rest.Denominator);
            (before, current) = (current, ((whole * current.Numerator) + before.Numerator, (whole * current.Denominator) + before.Denominator));
            if (current.Denominator > LargestDenominator)
            {
                break;
            }

            var candidate = Rational.Create(current.Numerator, current.Denominator);
            if (Ti30xNumber.FromRational(candidate) == target)
            {
                return Fits(candidate) ? candidate : null;
            }

            var remainder = rest - Rational.FromInteger(whole);
            if (remainder.IsZero)
            {
                break;
            }

            rest = Rational.One / remainder;
        }

        return null;
    }

    /// <summary>
    /// At most 10 digits; zeros at the end are left out, and a number below 1 has a 0 before the point. More than 10
    /// digits before the point, or a number that would show only zeros, switch to scientific notation (D7, D8; the
    /// limit for small numbers is an own choice).
    /// </summary>
    internal static string FormatDecimal(Rational number)
    {
        if (number.IsZero)
        {
            return "0";
        }

        const int shown = 10;
        var magnitude = number.Magnitude();
        if (magnitude < shown)
        {
            var places = magnitude >= 0 ? shown - 1 - magnitude : shown - 1;
            var fixedNumber = Ti30xNumber.RoundToPlaces(number, places);
            if (!fixedNumber.IsZero && fixedNumber.FirstExponent < shown)
            {
                return FormatFixed(fixedNumber);
            }
        }

        var scientific = Ti30xNumber.RoundTo(number, shown);
        var exponent = scientific.FirstExponent;
        var mantissa = Ti30xNumber.RoundTo(scientific.ToRational() / Rational.PowerOfTen(exponent), shown);
        return $"{FormatFixed(mantissa)}E{exponent.ToString(CultureInfo.InvariantCulture)}";
    }

    /// <summary>All digits without an exponent.</summary>
    internal static string FormatFixed(Ti30xNumber number)
    {
        var digits = BigInteger.Abs(number.Mantissa).ToString(CultureInfo.InvariantCulture);
        var text = new StringBuilder(number.Mantissa.Sign < 0 ? "-" : "");
        if (number.Exponent >= 0)
        {
            text.Append(digits).Append('0', number.Exponent);
        }
        else if (-number.Exponent >= digits.Length)
        {
            text.Append("0.").Append('0', -number.Exponent - digits.Length).Append(digits);
        }
        else
        {
            text.Append(digits[..(digits.Length + number.Exponent)]).Append('.').Append(digits[(digits.Length + number.Exponent)..]);
        }

        return text.ToString();
    }
}
