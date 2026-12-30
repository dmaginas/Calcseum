using System.Collections.Immutable;
using System.Globalization;
using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>The functions of the keys sin, cos, and tan, and those of the tab R◂▸P.</summary>
internal enum AngleFunction
{
    Sin,
    ArcSin,
    Sinh,
    ArSinh,
    Cos,
    ArcCos,
    Cosh,
    ArCosh,
    Tan,
    ArcTan,
    Tanh,
    ArTanh,
    PolarToX,
    PolarToY,
    RectangularToR,
    RectangularToTheta,
}

/// <summary>
/// The mathematics of angles (sections Angles and trigonometry and Own choices of story 9). Values are exact for exact
/// angles that are multiples of 30° or 45°; all others are calculated with far more than 13 digits on whole numbers and
/// then rounded.
/// </summary>
internal static class Trigonometry
{
    /// <summary>Digits of the fixed point numbers of the series, counted from the first digit of the argument.</summary>
    private const int Places = 45;

    private const int PlacesOfPi = 250;

    /// <summary>The digits of a sum of squares up to which its square factors are searched.</summary>
    private const int LongestRadicand = 40;

    /// <summary>
    /// π with 250 places. An angle up to 1E100 loses 100 of them in its whole turns, and may then lie very near a
    /// quarter turn.
    /// </summary>
    internal static readonly Rational Pi = Rational.Create(
        BigInteger.Parse(
            "314159265358979323846264338327950288419716939937510582097494459230781640628620899862"
            + "803482534211706798214808651328230664709384460955058223172535940812848111745028410270"
            + "19385211055596446229489549303819644288109756659334461284756482337867831652712019091",
            CultureInfo.InvariantCulture),
        BigInteger.Pow(10, PlacesOfPi));

    private static readonly Rational Two = Rational.FromInteger(2);

    private static readonly Rational HalfPi = Pi / Two;

    /// <summary>The series of atan and atanh are fast up to this argument.</summary>
    private static readonly Rational LargestSeriesArgument = Rational.Create(1, 3);

    /// <summary>From here on, tanh is 1 to far more than 13 digits.</summary>
    private static readonly Rational LargestTanhArgument = Rational.FromInteger(50);

    /// <summary>Below this, a decimal angle in RAD can count as a multiple of π/2.</summary>
    private static readonly Rational LargestQuarterAngle = Rational.FromInteger(1000);

    /// <summary>The sines of 0°, 15°, … 90°; null where the value is not exact on the calculator.</summary>
    private static readonly ImmutableArray<Surd?> Sines =
    [
        Surd.Of(Rational.Zero), null, Surd.Of(Rational.Create(1, 2)), Root(2, 2), Root(3, 2), null, Surd.Of(Rational.One),
    ];

    /// <summary>The tangents of 0°, 15°, … 75°; null as for <see cref="Sines"/>.</summary>
    private static readonly ImmutableArray<Surd?> Tangents =
    [
        Surd.Of(Rational.Zero), null, Root(3, 3), Surd.Of(Rational.One), Root(3, 1), null,
    ];

    /// <param name="function">The function.</param>
    /// <param name="arguments">
    /// One argument for the functions of the keys, (r,θ) or (x,y) for those of R◂▸P. The caller checks their number.
    /// </param>
    /// <param name="unit">The unit of the angles that go in or come out; hyperbolic functions ignore it.</param>
    /// <exception cref="Ti30xException">Domain or Overflow.</exception>
    public static Value Evaluate(AngleFunction function, IReadOnlyList<Value> arguments, AngleUnit unit)
    {
        var first = arguments[0];
        var (angle, angleUnit) = Unconverted(arguments[^1], unit);
        return function switch
        {
            AngleFunction.Sin => ExactSine(angle, angleUnit, 0) ?? Value.Decimal(Sine(angle, angleUnit, 0)),
            AngleFunction.Cos => ExactSine(angle, angleUnit, 1) ?? Value.Decimal(Sine(angle, angleUnit, 1)),
            AngleFunction.Tan => Tangent(angle, angleUnit),
            AngleFunction.ArcSin => ArcSine(first, unit),
            AngleFunction.ArcCos => ArcCosine(first, unit),
            AngleFunction.ArcTan => Theta(Value.Exact(Rational.One), first, unit),
            AngleFunction.Sinh => Value.Decimal(Sinh(Approximate(first))),
            AngleFunction.Cosh => Value.Decimal(Cosh(Approximate(first))),
            AngleFunction.Tanh => Value.Decimal(Tanh(Approximate(first))),
            AngleFunction.ArSinh => Value.Decimal(ArSinh(Approximate(first))),
            AngleFunction.ArCosh => Value.Decimal(ArCosh(Approximate(first))),
            AngleFunction.ArTanh => Value.Decimal(ArTanh(Approximate(first))),
            AngleFunction.PolarToX => Coordinate(first, angle, angleUnit, 1),
            AngleFunction.PolarToY => Coordinate(first, angle, angleUnit, 0),
            AngleFunction.RectangularToR => Radius(first, arguments[1]),
            AngleFunction.RectangularToTheta => Theta(first, arguments[1], unit),
            _ => throw new ArgumentOutOfRangeException(nameof(function)),
        };
    }

    /// <summary>The angle in another unit, exact where the values are: 30° is π/6 in RAD.</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    public static Value Convert(Value angle, AngleUnit from, AngleUnit to)
    {
        if (from == to)
        {
            return angle;
        }

        var converted = InUnit(angle, from, to);
        return converted.IsDecimal ? converted with { Unconverted = new(Approximate(angle), from) } : converted;
    }

    /// <summary>The angle that goes into a function: before the rounding of a unit sign, if there is one behind it.</summary>
    private static (Value Angle, AngleUnit Unit) Unconverted(Value angle, AngleUnit unit) =>
        angle.Unconverted is { } before ? (new Value(before.Number, IsDecimal: true), before.Unit) : (angle, unit);

    private static Value InUnit(Value angle, AngleUnit from, AngleUnit to)
    {
        if (from != AngleUnit.Radian && to != AngleUnit.Radian)
        {
            return Arithmetic.Multiply(angle, Value.Exact(Rational.FromInteger(QuarterTurn(to)) / Rational.FromInteger(QuarterTurn(from))));
        }

        if (ExactQuarters(angle, from) is { } quarters)
        {
            return angle.IsDecimal ? AngleOf(quarters * HalfPi, to) : AngleOfQuarters(quarters, to);
        }

        if (from == AngleUnit.Radian)
        {
            return QuarterTurnsOf(angle) is { } count
                ? Value.Decimal(Rational.FromInteger(count * QuarterTurn(to)))
                : AngleOf(Approximate(angle), to);
        }

        return Value.Decimal(Approximate(angle) / Rational.FromInteger(QuarterTurn(from)) * HalfPi);
    }

    // ---- Angles ----

    /// <summary>A quarter turn in degrees or grads.</summary>
    private static int QuarterTurn(AngleUnit unit) => unit == AngleUnit.Degree ? 90 : 100;

    /// <summary>The angle in quarter turns if that is a rational number, else null.</summary>
    private static Rational? ExactQuarters(Value angle, AngleUnit unit) => (unit, angle.Form) switch
    {
        (AngleUnit.Radian, PiMultiple pi) => pi.Factor * Two,
        (AngleUnit.Radian, null) when angle.Number.IsZero => Rational.Zero,
        (AngleUnit.Radian, _) => null,
        (_, null) => angle.Number / Rational.FromInteger(QuarterTurn(unit)),
        _ => null,
    };

    /// <summary>
    /// Own choice: a decimal angle in RAD below 1000 with the same 13 digits as a multiple of π/2 counts as this multiple.
    /// </summary>
    /// <returns>The number of quarter turns, or null for any other angle.</returns>
    private static BigInteger? QuarterTurnsOf(Value radians)
    {
        if (!radians.IsDecimal || radians.Number.Abs() >= LargestQuarterAngle)
        {
            return null;
        }

        var count = Nearest(radians.Number / HalfPi);
        var multiple = Rational.FromInteger(count) * HalfPi;
        return Ti30xNumber.RoundTo(multiple, Ti30xNumber.Digits).ToRational() == radians.Number ? count : null;
    }

    /// <summary>The exact value of an angle in quarter turns.</summary>
    private static Value AngleOfQuarters(Rational quarters, AngleUnit unit) => unit == AngleUnit.Radian
        ? Value.OfPi(quarters / Two)
        : Value.Exact(quarters * Rational.FromInteger(QuarterTurn(unit)));

    /// <summary>The decimal value of an angle in radians.</summary>
    private static Value AngleOf(Rational radians, AngleUnit unit) => Value.Decimal(
        unit == AngleUnit.Radian ? radians : radians / HalfPi * Rational.FromInteger(QuarterTurn(unit)));

    /// <summary>
    /// The angle as a number of quarter turns and a rest in radians of at most an eighth turn. The rest keeps its digits
    /// also beside a multiple of a quarter turn, so that cos near 90° is as good as sin near 0°.
    /// </summary>
    private static (int Quadrant, Rational Remainder) Reduce(Value angle, AngleUnit unit)
    {
        BigInteger count;
        Rational rest;
        if (unit != AngleUnit.Radian || ExactQuarters(angle, unit) is not null)
        {
            var quarters = ExactQuarters(angle, unit) ?? (Approximate(angle) / Rational.FromInteger(QuarterTurn(unit)));
            count = Nearest(quarters);
            rest = (quarters - Rational.FromInteger(count)) * HalfPi;
        }
        else if (QuarterTurnsOf(angle) is { } multiple)
        {
            count = multiple;
            rest = Rational.Zero;
        }
        else
        {
            var radians = Approximate(angle);
            count = Nearest(radians / HalfPi);
            rest = radians - (Rational.FromInteger(count) * HalfPi);
        }

        return (Modulo(count, 4), rest);
    }

    /// <summary>An exact angle as a multiple of 15°, from 0 to 23, if it is a multiple of 30° or 45°, else null.</summary>
    private static int? TableAngle(Value angle, AngleUnit unit)
    {
        if (angle.IsDecimal || ExactQuarters(angle, unit) is not { } quarters)
        {
            return null;
        }

        var steps = quarters * Rational.FromInteger(6);
        if (!steps.IsWhole)
        {
            return null;
        }

        var step = Modulo(steps.Numerator, 24);
        return step % 2 == 0 || step % 3 == 0 ? step : null;
    }

    // ---- sin, cos, tan ----

    /// <param name="angle">The angle.</param>
    /// <param name="unit">Its unit.</param>
    /// <param name="quarters">The quarter turns to add: 0 for the sine, 1 for the cosine.</param>
    private static Value? ExactSine(Value angle, AngleUnit unit, int quarters)
    {
        if (TableAngle(angle, unit) is not { } step)
        {
            return null;
        }

        step = (step + (6 * quarters)) % 24;
        var half = step % 12;
        var value = Value.Of(Sines[half > 6 ? 12 - half : half]!);
        return step >= 12 ? Arithmetic.Negate(value) : value;
    }

    /// <inheritdoc cref="ExactSine"/>
    private static Rational Sine(Value angle, AngleUnit unit, int quarters)
    {
        var (quadrant, rest) = Reduce(angle, unit);
        var (sine, cosine) = SineAndCosine(rest, isHyperbolic: false);
        return ((quadrant + quarters) % 4) switch
        {
            0 => sine,
            1 => cosine,
            2 => -sine,
            _ => -cosine,
        };
    }

    /// <exception cref="Ti30xException">Domain at the odd quarter turns; Overflow very near them.</exception>
    private static Value Tangent(Value angle, AngleUnit unit)
    {
        if (TableAngle(angle, unit) is { } step && step % 12 != 6)
        {
            var half = step % 12;
            return half > 6 ? Arithmetic.Negate(Value.Of(Tangents[12 - half]!)) : Value.Of(Tangents[half]!);
        }

        var (quadrant, rest) = Reduce(angle, unit);
        var (sine, cosine) = SineAndCosine(rest, isHyperbolic: false);
        if (quadrant % 2 == 0)
        {
            return Value.Decimal(sine / cosine);
        }

        return sine.IsZero ? throw new Ti30xException(Ti30xError.Domain) : Value.Decimal(-cosine / sine);
    }

    // ---- Inverse functions ----

    private static Value ArcSine(Value value, AngleUnit unit)
    {
        var sine = InDomain(value);
        return TableStep(value, Sines) is { } step
            ? AngleOfQuarters(Rational.Create(step, 6), unit)
            : AngleOf(ArcTangent(OtherLeg(sine), sine), unit);
    }

    private static Value ArcCosine(Value value, AngleUnit unit)
    {
        var cosine = InDomain(value);
        return TableStep(value, Sines) is { } step
            ? AngleOfQuarters(Rational.Create(6 - step, 6), unit)
            : AngleOf(ArcTangent(cosine, OtherLeg(cosine)), unit);
    }

    /// <exception cref="Ti30xException">Domain for a value above 1 or below −1.</exception>
    private static Rational InDomain(Value value)
    {
        var number = Approximate(value);
        return number.Abs() > Rational.One ? throw new Ti30xException(Ti30xError.Domain) : number;
    }

    /// <summary>√(1 − x²), with all digits also for x near 1.</summary>
    private static Rational OtherLeg(Rational value) => SquareRoot((Rational.One - value) * (Rational.One + value));

    /// <summary>The place of an exact value in a table, below 0 for a negative value; null if it is not there.</summary>
    private static int? TableStep(Value value, ImmutableArray<Surd?> table)
    {
        if (value.IsDecimal || value.Form is PiMultiple)
        {
            return null;
        }

        var surd = Arithmetic.SurdOf(value);
        var opposite = Surd.Scale(surd, -Rational.One);
        for (var step = 0; step < table.Length; step++)
        {
            if (table[step] is not { } entry)
            {
                continue;
            }

            if (AreEqual(entry, surd))
            {
                return step;
            }

            if (AreEqual(entry, opposite))
            {
                return -step;
            }
        }

        return null;
    }

    // ---- Coordinates ----

    /// <summary>r·cos θ or r·sin θ, rounded only once.</summary>
    /// <param name="radius">r, which may be negative.</param>
    /// <param name="angle">θ.</param>
    /// <param name="unit">The unit of θ.</param>
    /// <param name="quarters">1 for x, 0 for y.</param>
    private static Value Coordinate(Value radius, Value angle, AngleUnit unit, int quarters)
    {
        if (!radius.IsDecimal && ExactSine(angle, unit, quarters) is { } factor
            && Arithmetic.Multiply(radius, factor) is { IsDecimal: false } exact)
        {
            return exact;
        }

        return Value.Decimal(Approximate(radius) * Sine(angle, unit, quarters));
    }

    /// <summary>√(x² + y²), exact where the root is. The squares have no limit, so they cannot overflow.</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    private static Value Radius(Value x, Value y)
    {
        var isDecimal = x.IsDecimal || y.IsDecimal;
        if (!isDecimal && ExactRadius(x, y) is { } exact)
        {
            return exact;
        }

        var (a, b) = (Approximate(x), Approximate(y));
        return Value.Decimal(SquareRoot((a * a) + (b * b)));
    }

    /// <returns>Null if the radius is not exact.</returns>
    private static Value? ExactRadius(Value x, Value y)
    {
        if (IsExactZero(x) || IsExactZero(y))
        {
            var other = IsExactZero(x) ? y : x;
            return Approximate(other).Sign < 0 ? Arithmetic.Negate(other) : other;
        }

        if (CommonSurds(x, y) is not { } legs)
        {
            return null;
        }

        var sum = Surd.Add(Surd.Multiply(legs.X, legs.X), Surd.Multiply(legs.Y, legs.Y));
        if (sum.AsRational is not { } square || ExactRoot(square) is not { } root)
        {
            return null;
        }

        if (x.Form is not PiMultiple)
        {
            return Value.Of(root) is { IsDecimal: false } value ? value : null;
        }

        return root.AsRational is { } factor ? Value.OfPi(factor) : null;
    }

    /// <summary>
    /// The root of a sum of squares, simplified. With many digits, only a rational root stays exact (own choice): the
    /// search for square factors would take long, and such a root is shown as a decimal number anyway.
    /// </summary>
    /// <returns>Null if the root is not exact.</returns>
    private static Surd? ExactRoot(Rational square)
    {
        var radicand = square.Numerator * square.Denominator;
        if (Rational.CountDigits(radicand) <= LongestRadicand)
        {
            return Surd.SquareRoot(square);
        }

        var root = Powers.IntegerRoot(radicand, 2);
        return root * root == radicand ? Surd.Of(Rational.Create(root, square.Denominator)) : null;
    }

    /// <summary>The angle of the point (x,y), above −180° to 180°; 0 for (0,0).</summary>
    private static Value Theta(Value x, Value y, AngleUnit unit)
    {
        var (a, b) = (Approximate(x), Approximate(y));
        if (!x.IsDecimal && !y.IsDecimal && ThetaStep(x, y) is { } step)
        {
            // The table gives the angle to the x-axis.
            step = a.Sign < 0 ? 12 - step : step;
            return AngleOfQuarters(Rational.Create(b.Sign < 0 ? -step : step, 6), unit);
        }

        return AngleOf(ArcTangent(a, b), unit);
    }

    /// <summary>The angle between the x-axis and the line to an exact point as a multiple of 15°, from 0 to 6.</summary>
    /// <returns>Null if the angle is not exact.</returns>
    private static int? ThetaStep(Value x, Value y)
    {
        if (IsExactZero(y))
        {
            return 0;
        }

        if (IsExactZero(x))
        {
            return 6;
        }

        if (CommonSurds(x, y) is not { } legs)
        {
            return null;
        }

        // y = x·tan θ needs no division, so it also works for a sum of roots.
        var opposite = Surd.Scale(legs.Y, -Rational.One);
        for (var step = 1; step < Tangents.Length; step++)
        {
            if (Tangents[step] is { } tangent && Surd.Multiply(legs.X, tangent) is var product
                && (AreEqual(product, legs.Y) || AreEqual(product, opposite)))
            {
                return step;
            }
        }

        return null;
    }

    /// <summary>Two exact values as sums of roots, or their factors if both are multiples of π.</summary>
    /// <returns>Null if only one is a multiple of π.</returns>
    private static (Surd X, Surd Y)? CommonSurds(Value x, Value y) => (x.Form, y.Form) switch
    {
        (PiMultiple a, PiMultiple b) => (Surd.Of(a.Factor), Surd.Of(b.Factor)),
        (PiMultiple, _) or (_, PiMultiple) => null,
        _ => (Arithmetic.SurdOf(x), Arithmetic.SurdOf(y)),
    };

    // ---- Hyperbolic functions ----

    /// <exception cref="Ti30xException">Overflow.</exception>
    private static Rational Sinh(Rational x)
    {
        // For a small x, the two powers of e nearly cancel.
        if (x.Abs() < Rational.One)
        {
            return SineAndCosine(x, isHyperbolic: true).Sine;
        }

        var power = Powers.Exp(x.Abs());
        var result = (power - (Rational.One / power)) / Two;
        return x.Sign < 0 ? -result : result;
    }

    /// <exception cref="Ti30xException">Overflow.</exception>
    private static Rational Cosh(Rational x)
    {
        var power = Powers.Exp(x.Abs());
        return (power + (Rational.One / power)) / Two;
    }

    private static Rational Tanh(Rational x)
    {
        if (x.Abs() > LargestTanhArgument)
        {
            return Rational.FromInteger(x.Sign);
        }

        if (x.Abs() < Rational.One)
        {
            var (sine, cosine) = SineAndCosine(x, isHyperbolic: true);
            return sine / cosine;
        }

        return Sinh(x) / Cosh(x);
    }

    private static Rational ArSinh(Rational x)
    {
        var size = x.Abs();
        var root = SquareRoot((x * x) + Rational.One);
        if (size < Rational.Create(1, 4))
        {
            return InverseSeries(x / root, isHyperbolic: true);
        }

        var result = Powers.Ln(size + root);
        return x.Sign < 0 ? -result : result;
    }

    /// <summary>cosh⁻¹(x) = 2·sinh⁻¹(√((x − 1)/2)) keeps all digits also near 1.</summary>
    /// <exception cref="Ti30xException">Domain below 1.</exception>
    private static Rational ArCosh(Rational x) => x < Rational.One
        ? throw new Ti30xException(Ti30xError.Domain)
        : Two * ArSinh(SquareRoot((x - Rational.One) / Two));

    /// <exception cref="Ti30xException">Domain from 1 on and from −1 down.</exception>
    private static Rational ArTanh(Rational x)
    {
        if (x.Abs() >= Rational.One)
        {
            throw new Ti30xException(Ti30xError.Domain);
        }

        return x.Abs() <= LargestSeriesArgument
            ? InverseSeries(x, isHyperbolic: true)
            : Powers.Ln((Rational.One + x) / (Rational.One - x)) / Two;
    }

    // ---- Series ----

    /// <summary>sin and cos, or sinh and cosh, of an argument of at most 1. A small sine keeps its digits.</summary>
    private static (Rational Sine, Rational Cosine) SineAndCosine(Rational x, bool isHyperbolic)
    {
        var scale = ScaleFor(x);
        var argument = ToFixed(x, scale);
        var sign = isHyperbolic ? 1 : -1;
        BigInteger sine = BigInteger.Zero, cosine = BigInteger.Zero;
        var term = scale;
        for (var i = 1; !term.IsZero; i += 2)
        {
            cosine += term;
            term = term * argument / scale / i;
            sine += term;
            term = sign * term * argument / scale / (i + 1);
        }

        return (Rational.Create(sine, scale), Rational.Create(cosine, scale));
    }

    /// <summary>atan or atanh of an argument of at most 1/3. A small result keeps its digits.</summary>
    private static Rational InverseSeries(Rational x, bool isHyperbolic)
    {
        var scale = ScaleFor(x);
        var power = ToFixed(x, scale);
        var square = power * power / scale * (isHyperbolic ? 1 : -1);
        var sum = BigInteger.Zero;
        for (var i = 1; !power.IsZero; i += 2)
        {
            sum += power / i;
            power = power * square / scale;
        }

        return Rational.Create(sum, scale);
    }

    /// <summary>The angle of the point (x,y) in radians, from −π to π; 0 for (0,0).</summary>
    private static Rational ArcTangent(Rational x, Rational y)
    {
        Rational angle;
        if (y.IsZero)
        {
            angle = Rational.Zero;
        }
        else if (y.Abs() > x.Abs())
        {
            angle = HalfPi - ArcTangent(x.Abs() / y.Abs());
        }
        else
        {
            angle = ArcTangent(y.Abs() / x.Abs());
        }

        angle = x.Sign < 0 ? Pi - angle : angle;
        return y.Sign < 0 ? -angle : angle;
    }

    /// <summary>atan of an argument from 0 to 1, halved until the series is fast.</summary>
    private static Rational ArcTangent(Rational tangent)
    {
        var factor = Rational.One;
        while (tangent > LargestSeriesArgument)
        {
            tangent /= Rational.One + SquareRoot(Rational.One + (tangent * tangent));
            factor *= Two;
        }

        return factor * InverseSeries(tangent, isHyperbolic: false);
    }

    // ---- Numbers ----

    /// <summary>The value with far more than 13 digits, also after the reduction of a large angle.</summary>
    internal static Rational Approximate(Value value) => value.Form switch
    {
        null => value.Number,
        PiMultiple pi => pi.Factor * Pi,
        var form => form.Approximate(),
    };

    private static bool IsExactZero(Value value) => value.IsRational && value.Number.IsZero;

    internal static bool AreEqual(Surd left, Surd right) => left.Terms.SequenceEqual(right.Terms);

    /// <summary>√radicand / denominator.</summary>
    private static Surd Root(int radicand, int denominator) => Surd.Create([(radicand, Rational.Create(1, denominator))]);

    private static Rational SquareRoot(Rational value) => value.IsZero ? value : Powers.ApproximateRoot(value, 2);

    /// <summary>The scale of a fixed point number that keeps the digits of a small value.</summary>
    private static BigInteger ScaleFor(Rational value) =>
        BigInteger.Pow(10, Places + (value.IsZero ? 0 : Math.Max(0, -value.Magnitude())));

    private static BigInteger ToFixed(Rational value, BigInteger scale) => value.Numerator * scale / value.Denominator;

    /// <summary>The nearest whole number.</summary>
    internal static BigInteger Nearest(Rational value)
    {
        var numerator = (2 * value.Numerator) + value.Denominator;
        var denominator = 2 * value.Denominator;
        var quotient = BigInteger.DivRem(numerator, denominator, out var remainder);
        return remainder.Sign < 0 ? quotient - 1 : quotient;
    }

    /// <summary>The remainder from 0 to below the divisor.</summary>
    private static int Modulo(BigInteger value, int divisor) => (int)(((value % divisor) + divisor) % divisor);
}
