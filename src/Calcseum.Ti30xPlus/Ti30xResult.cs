using System.Globalization;
using System.Numerics;
using System.Text;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The result of an entry as the screen shows it: a reduced improper fraction (section Fractions), an exact root or
/// multiple of π (section Exact results), an angle in degrees, minutes, and seconds, a mixed number, prime factors, or a decimal number of at most 10
/// digits (section Digits). A complex result is a+bi or r∠θ, each part in one of these forms (Own choices of story 5). In HEX, BIN, and OCT, it is a whole number with its sign (section Number bases).
/// </summary>
/// <param name="Value">The whole value with its exact form, which the toggle shows in the other form.</param>
/// <param name="Answer">What <c>ans</c> gets: an exact result stays exact, a decimal one gets 13 digits.</param>
/// <param name="Shown">The result in the notation of the entry, which the screen lays out and enter in the history
/// pastes: <c>{41/9}</c>, <c>2√{2}</c>, <c>{5π/6}</c>, <c>0.625</c>, <c>6.67E⁻11</c>,
/// <c>1°30′0″</c>, <c>4{1/2}</c>, <c>2^{3}×3</c>.</param>
/// <param name="IsExact">A fraction, a root, a multiple of π, an angle of ▸DMS, a mixed number, prime factors, or a number with a sign of TYPE are shown: a form that the modes leave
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

    /// <summary>The parts of a result in the form a+bi or r∠θ; null for every other result.</summary>
    public ComplexParts? Parts { get; private init; }

    /// <summary>
    /// Where a result in the form a+bi or r∠θ that is wider than the line breaks (Own choices of story 5: Wide result): the
    /// place of the sign of its imaginary part, or of ∠, outside of parentheses; null if it has no such place.
    /// </summary>
    public int? BreakPlace
    {
        get
        {
            if (Parts is null)
            {
                return null;
            }

            int? place = null;
            var depth = 0;
            for (var i = 1; i < Shown.Count; i++)
            {
                depth += Shown[i - 1] is Symbol { IsOpen: true } ? 1 : Shown[i - 1] is Symbol { Text: Symbol.Close } ? -1 : 0;
                if (depth == 0 && Shown[i] is Symbol { Text: Symbol.Add or Symbol.Subtract or Symbol.Angle })
                {
                    place = i;
                }
            }

            return place;
        }
    }

    /// <summary>The base whose sign the shown number has; null for a result of DEC.</summary>
    public NumberBase? Base { get; private init; }

    /// <summary>0, as each variable has it after a reset.</summary>
    public static Ti30xResult Zero => Choose(Value.Exact(Rational.Zero), mayBeFraction: true, converts: false);

    /// <summary>A kept result with all its members, as it was shown.</summary>
    public static Ti30xResult Restore(Value value, Value answer, Row shown, bool isExact, ComplexParts? parts, NumberBase? @base) =>
        new(value, answer, shown, isExact) { Parts = parts, Base = @base };

    /// <summary>A mixed number is shown, in MathPrint or in Classic.</summary>
    public bool IsMixed => Shown.Items.Any(item => item is MixedTemplate or Symbol { Text: Symbol.MixedSpace });

    /// <summary>The text form, with <c>-</c> for the negative sign: <c>-{2/3}</c>, <c>6.67E-11</c>.</summary>
    public string Text => Shown.ToText().Replace(Symbol.Negative, "-", StringComparison.Ordinal);

    /// <param name="mayBeFraction">The entry has no ÷ or %, or it has a fraction template (D6, D12).</param>
    /// <param name="converts">The entry ends with ▸f◂▸d, which changes between fraction and decimal.</param>
    /// <param name="format">The format of a complex result; a real one stays real (Own choices of story 5: r∠θ).</param>
    /// <param name="unit">The unit of the angle of r∠θ.</param>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Ti30xResult Choose(
        Value value, bool mayBeFraction, bool converts, ComplexFormat format = ComplexFormat.Real, AngleUnit unit = AngleUnit.Degree)
    {
        if (format == ComplexFormat.Polar && value.IsComplex)
        {
            return Polar(value, unit);
        }

        if (value.IsComplex)
        {
            return Rectangular(value);
        }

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
        if (shown.Parts is { } parts)
        {
            // Both parts at once (Own choices of story 5: Digits).
            var (first, second) = shown.IsExact
                ? (Decimal(parts.First.Value), Decimal(parts.Second.Value))
                : (Toggle(parts.First), Toggle(parts.Second));
            // Parts that become exact give their exact value to ans, as a real result does (REQ-13).
            var toggled = shown.IsExact || parts.IsPolar
                ? value
                : Value.Complex(first.Value, parts.IsNegative ? Arithmetic.Negate(second.Value) : second.Value);
            return Combine(toggled, parts with { First = first, Second = second });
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
    /// The result with the sign of a base: in HEX, BIN, and OCT its whole part, which <c>ans</c> gets too; with d, as ▸Dec
    /// shows it while another base is set, the decimal number (Own choices of story 24).
    /// </summary>
    /// <exception cref="Ti30xException">Invalid data type for a complex value, or Overflow.</exception>
    public static Ti30xResult InBase(Value value, NumberBase @base)
    {
        value = ComplexNumbers.RealOnly(value);
        Ti30xResult result;
        if (@base == NumberBase.Decimal)
        {
            result = Decimal(value);
        }
        else
        {
            var whole = NumberFunctions.WholePart(value).Number.Numerator;
            value = Value.Exact(Rational.FromInteger(whole));
            result = new(value, value, new Row(NumberBases.Write(@base, whole).Select(Symbol.OfDigit)), IsExact: true);
        }

        result.Shown.Add(new Symbol(Symbol.SignOf(@base)));
        return result with { IsExact = true, Base = @base };
    }

    /// <summary>The same value without the sign of a base, as a variable keeps it.</summary>
    public Ti30xResult WithoutBase() => Base is null ? this : Decimal(Value);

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

    /// <summary>
    /// The result as the modes show it: a decimal or whole number in this form, from its 13 digits; an exact result, prime
    /// factors, and an angle of ▸DMS stay (REQ-11, p. 24). The parts of a complex result each take the form on their own
    /// (Own choices of story 5: Digits). The values stay in full.
    /// </summary>
    public Ti30xResult In(NumberFormat format)
    {
        if (Parts is { } parts)
        {
            parts = parts with { First = parts.First.In(format), Second = parts.Second.In(format) };
            return this with { Shown = parts.ToRow(), Parts = parts };
        }

        return IsExact ? this : this with { Shown = DigitRow(format.Format(Answer.Number)) };
    }

    /// <summary>
    /// A complex result in the set format and unit, as RECALL VAR shows and pastes it (Own choices of story 5: Variables and
    /// ans); a real result stays as it is.
    /// </summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public Ti30xResult In(ComplexFormat format, AngleUnit unit) => Parts is null
        ? this
        : Choose(Value, mayBeFraction: true, converts: false, format, unit) with { Answer = Answer };

    /// <summary>a+bi, each part chosen as a real result, its fractions stacked also after ÷ (own choice of story 5).</summary>
    private static Ti30xResult Rectangular(Value value)
    {
        var imaginary = value.ImaginaryValue;
        var isNegative = Trigonometry.Approximate(imaginary).Sign < 0;
        var parts = new ComplexParts(
            ChoosePart(value.Real), ChoosePart(isNegative ? Arithmetic.Negate(imaginary) : imaginary), isNegative, IsPolar: false);
        return Combine(value, parts);
    }

    /// <summary>
    /// r∠θ: the absolute value and the argument in the set unit (p. 60), each chosen as a real result; ▸r∠θ shows a real
    /// value so too, 5∠0 (own choice).
    /// </summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Ti30xResult Polar(Value value, AngleUnit unit) => Combine(
        value,
        new ComplexParts(ChoosePart(ComplexNumbers.Abs(value)), ChoosePart(ComplexNumbers.Angle(value, unit)), IsNegative: false, IsPolar: true));

    private static Ti30xResult ChoosePart(Value part) => Choose(part, mayBeFraction: true, converts: false);

    /// <summary>
    /// The parts as one result. If one part cannot be exact, both are decimal (Own choices of story 5: Exact parts); <c>ans</c>
    /// keeps the exact value of an exact result, else 13 digits of each part.
    /// </summary>
    private static Ti30xResult Combine(Value value, ComplexParts parts)
    {
        if (!CanBeExact(parts.First) || !CanBeExact(parts.Second))
        {
            parts = parts with { First = Decimal(parts.First.Value), Second = Decimal(parts.Second.Value) };
        }

        var isExact = parts.First.IsExact || parts.Second.IsExact;
        var answer = isExact ? value : Value.Complex(Decimal(value.Real).Answer, Decimal(value.ImaginaryValue).Answer);
        return new Ti30xResult(value, answer, parts.ToRow(), isExact) { Parts = parts };

        static bool CanBeExact(Ti30xResult part) => part.IsExact || (part.Value.IsRational && part.Value.Number.IsWhole);
    }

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

/// <summary>The shown parts of a complex result (Own choices of story 5: Form of a+bi).</summary>
/// <param name="First">The real part, or the absolute value of r∠θ.</param>
/// <param name="Second">The imaginary part without its sign, or the angle of r∠θ.</param>
/// <param name="IsNegative">The imaginary part is negative.</param>
internal sealed record ComplexParts(Ti30xResult First, Ti30xResult Second, bool IsNegative, bool IsPolar)
{
    /// <summary>
    /// <c>5∠{π/2}</c>; <c>3+4i</c>, <c>5+i</c>, <c>-i</c>, <c>5i</c>: the imaginary part follows with its sign, 1 before i
    /// and a real part 0 are left out, in every mode (own choice). An imaginary part with a sign between its terms stands in
    /// parentheses (own choice).
    /// </summary>
    public Row ToRow()
    {
        var row = new Row(First.Shown.Clone().Items);
        if (IsPolar)
        {
            row.Add(new Symbol(Symbol.Angle));
            foreach (var item in Second.Shown.Clone().Items)
            {
                row.Add(item);
            }

            return row;
        }

        var hasReal = !First.Value.Number.IsZero;
        if (!hasReal)
        {
            row = new Row();
        }

        if (IsNegative || hasReal)
        {
            row.Add(new Symbol(!hasReal ? Symbol.Negative : IsNegative ? Symbol.Subtract : Symbol.Add));
        }

        var factor = Second.Shown.Clone();
        var isSum = factor.Items.Any(item => item is Symbol { Text: Symbol.Add or Symbol.Subtract });
        if (isSum)
        {
            row.Add(new Symbol(Symbol.Open));
        }

        if (Second.Value.Form is not null || Second.Value.Number != Rational.One)
        {
            foreach (var item in factor.Items)
            {
                row.Add(item);
            }
        }

        if (isSum)
        {
            row.Add(new Symbol(Symbol.Close));
        }

        row.Add(new Symbol(Symbol.Imaginary));
        return row;
    }
}
