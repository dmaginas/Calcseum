namespace Calcseum.Ti30xPlus;

/// <summary>
/// The steps +, −, ×, ÷, and negation on exact and decimal values (section Exact results, D21, D22). Sums and products
/// of roots stay exact, and so do rational multiples of π among themselves; π beside a rational or a root, π × π, and a
/// rational ÷ π are decimal. A decimal number makes every step decimal.
/// </summary>
internal static class Arithmetic
{
    public static Value Add(Value left, Value right)
    {
        if (left.IsRational && right.IsRational)
        {
            return Value.Exact(left.Number + right.Number);
        }

        if (left.IsDecimal || right.IsDecimal)
        {
            return Value.Decimal(left.Number + right.Number);
        }

        if (left.Form is PiMultiple || right.Form is PiMultiple)
        {
            return (left.Form, right.Form) switch
            {
                (PiMultiple a, PiMultiple b) => Value.OfPi(a.Factor + b.Factor),
                (PiMultiple, _) when right.IsRational && right.Number.IsZero => left,
                (_, PiMultiple) when left.IsRational && left.Number.IsZero => right,
                _ => Value.Decimal(left.Number + right.Number),
            };
        }

        return Value.Of(Surd.Add(SurdOf(left), SurdOf(right)));
    }

    public static Value Subtract(Value left, Value right) => Add(left, Negate(right));

    public static Value Multiply(Value left, Value right)
    {
        if (left.IsRational && right.IsRational)
        {
            return Value.Exact(left.Number * right.Number);
        }

        if (left.IsDecimal || right.IsDecimal)
        {
            return Value.Decimal(left.Number * right.Number);
        }

        return (left.Form, right.Form) switch
        {
            (PiMultiple pi, null) => Value.OfPi(pi.Factor * right.Number),
            (null, PiMultiple pi) => Value.OfPi(pi.Factor * left.Number),
            (PiMultiple, _) or (_, PiMultiple) => Value.Decimal(left.Number * right.Number),
            _ => Value.Of(Surd.Multiply(SurdOf(left), SurdOf(right))),
        };
    }

    /// <exception cref="Ti30xException">Division by 0.</exception>
    public static Value Divide(Value left, Value right)
    {
        if (left.IsRational && right.IsRational)
        {
            return Value.Exact(left.Number / right.Number);
        }

        if (left.IsDecimal || right.IsDecimal)
        {
            return Value.Decimal(left.Number / right.Number);
        }

        switch (left.Form, right.Form)
        {
            case (PiMultiple pi, null):
                return Value.OfPi(pi.Factor / right.Number);
            case (PiMultiple a, PiMultiple b):
                return Value.Exact(a.Factor / b.Factor);
            case (PiMultiple, _) or (_, PiMultiple):
                return Value.Decimal(left.Number / right.Number);
        }

        return Surd.Divide(SurdOf(left), SurdOf(right)) is { } quotient
            ? Value.Of(quotient)
            : Value.Decimal(left.Number / right.Number);
    }

    public static Value Negate(Value value) => value.Form switch
    {
        PiMultiple pi => Value.OfPi(-pi.Factor),
        Surd surd => Value.Of(Surd.Scale(surd, -Rational.One)),
        _ => Value.Of(-value.Number, value.IsDecimal) with
        {
            Unconverted = value.Unconverted is { } angle ? angle with { Number = -angle.Number } : null,
        },
    };

    /// <summary>A rational or a sum of roots as a sum of roots.</summary>
    public static Surd SurdOf(Value value) => value.Form as Surd ?? Surd.Of(value.Number);
}
