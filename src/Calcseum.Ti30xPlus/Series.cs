using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// sum and prod: the terms of one evaluation, added or multiplied by the rules of + and × (Own choices of story 14). An
/// exact total stays exact; a decimal one is rounded to 13 digits only once, at the end.
/// </summary>
internal static class Series
{
    /// <summary>The digits that a total keeps while the terms are added.</summary>
    private const int KeptDigits = 60;

    /// <param name="isProduct">Multiplies the terms, else adds them.</param>
    /// <param name="lower">The first number of the running variable.</param>
    /// <param name="upper">Its last number.</param>
    /// <param name="start">Is told the number of terms before the first one is evaluated.</param>
    /// <param name="term">Evaluates the expression for a number of the running variable.</param>
    /// <exception cref="Ti30xException">
    /// Domain for a bound that is no whole number, Argument for a lower bound above the upper one, Overflow, or what the
    /// expression throws.
    /// </exception>
    public static Value Evaluate(bool isProduct, Value lower, Value upper, Action<BigInteger> start, Func<Value, Value> term)
    {
        if (NumberFunctions.WholeOf(lower) is not { } first || NumberFunctions.WholeOf(upper) is not { } last)
        {
            throw new Ti30xException(Ti30xError.Domain);
        }

        if (first > last)
        {
            throw new Ti30xException(Ti30xError.Argument);
        }

        start(last - first + 1);
        var total = TermAt(first) with { Unconverted = null };
        var digits = Trigonometry.Approximate(total);
        for (var number = first + 1; number <= last; number++)
        {
            (total, digits) = Step(isProduct, total, digits, TermAt(number));
        }

        // The digits of a sum of roots are those of the exact form, also if the terms nearly cancel.
        total = total.IsDecimal ? Value.Decimal(digits) : total.Form is Surd surd ? Value.Of(surd) : total;
        return lower.IsDecimal || upper.IsDecimal ? total.ToDecimal() : total;

        Value TermAt(BigInteger number) => term(Value.Exact(Rational.FromInteger(number)));
    }

    /// <summary>One step with its range, as every step of an entry has it.</summary>
    /// <param name="digits">The total with far more than 13 digits.</param>
    private static (Value Total, Rational Digits) Step(bool isProduct, Value total, Rational digits, Value term)
    {
        var addend = Trigonometry.Approximate(term);
        var next = isProduct ? digits * addend : digits + addend;
        if (!total.IsDecimal && !term.IsDecimal && ExactStep(isProduct, total, term, next) is { } exact)
        {
            return (exact, exact.IsRational ? exact.Number : Shorten(next));
        }

        var number = Ti30xNumber.FromRational(next);
        return (new Value(number.ToRational(), IsDecimal: true), number.IsZero ? Rational.Zero : Shorten(next));
    }

    /// <returns>Null if the step does not stay exact.</returns>
    private static Value? ExactStep(bool isProduct, Value total, Value term, Rational digits)
    {
        if ((total.Form is not Surd && term.Form is not Surd) || total.Form is PiMultiple || term.Form is PiMultiple)
        {
            var value = isProduct ? Arithmetic.Multiply(total, term) : Arithmetic.Add(total, term);
            return value.IsDecimal ? null : value;
        }

        var (left, right) = (Arithmetic.SurdOf(total), Arithmetic.SurdOf(term));
        var surd = isProduct ? Surd.Multiply(left, right) : Surd.Add(left, right);
        if (surd.AsRational is { } rational)
        {
            return Value.Exact(rational) is { IsDecimal: false } value ? value : null;
        }

        return surd.IsTooLong
            ? null
            : new Value(Ti30xNumber.FromRational(digits).ToRational(), IsDecimal: false, surd);
    }

    private static Rational Shorten(Rational value) => Ti30xNumber.RoundTo(value, KeptDigits).ToRational();
}

/// <summary>
/// What one evaluation has spent on sums and products. The calculator has no clock, so an entry that needs more than 10000
/// terms ends with Break, and so does one whose terms take too much work (own choices).
/// </summary>
internal sealed class TermCount
{
    public const int Most = 10_000;

    /// <summary>
    /// The most work of all terms, in units of about a microsecond of a computer of 2026: a term with one function or root
    /// can be evaluated 10000 times, and an entry ends after about 2 seconds.
    /// </summary>
    private const long MostWork = 2_500_000;

    private int _count;
    private long _work;

    /// <summary>Counts the terms of a loop before it starts, so that Break comes at once.</summary>
    /// <param name="enclosing">
    /// The term of an outer loop that holds this one: its terms take its place, so that 100 times 100 are 10000.
    /// </param>
    /// <exception cref="Ti30xException">Break.</exception>
    public void Take(BigInteger terms, Term? enclosing)
    {
        if (enclosing is { HoldsLoop: false })
        {
            enclosing.HoldsLoop = true;
            _count--;
        }

        if (_count + terms > Most)
        {
            throw new Ti30xException(Ti30xError.Break);
        }

        _count += (int)terms;
    }

    /// <summary>Counts the work of a step in a term.</summary>
    /// <exception cref="Ti30xException">Break.</exception>
    public void Spend(long work)
    {
        _work += work;
        if (_work > MostWork)
        {
            throw new Ti30xException(Ti30xError.Break);
        }
    }

    /// <summary>One term while it is evaluated.</summary>
    internal sealed class Term
    {
        public bool HoldsLoop { get; set; }
    }
}
