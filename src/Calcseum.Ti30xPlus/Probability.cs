using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// Factorials, combinations, permutations, and random numbers (sections Probability and Own choices of story 15). A decimal
/// number with a whole value is taken as one and makes the result decimal; only rand is always decimal.
/// </summary>
internal static class Probability
{
    /// <summary>70! is above the range (p. 42, 63).</summary>
    private const int LargestFactorial = 69;

    private static readonly BigInteger Limit = BigInteger.Pow(10, Ti30xNumber.MaxExponent + 1);

    /// <exception cref="Ti30xException">Domain for anything but a whole number from 0 to 69.</exception>
    public static Value Factorial(Value value)
    {
        if (NumberFunctions.Natural(value) is var number && number > LargestFactorial)
        {
            throw new Ti30xException(Ti30xError.Domain);
        }

        var product = BigInteger.One;
        for (var factor = 2; factor <= number; factor++)
        {
            product *= factor;
        }

        return Value.Of(Rational.FromInteger(product), value.IsDecimal);
    }

    /// <summary>nCr; 0 if more are chosen than there are (own choice).</summary>
    /// <exception cref="Ti30xException">Domain for a value that is no whole number of 0 or more; Overflow.</exception>
    public static Value Combinations(Value all, Value chosen)
    {
        var (n, r) = (NumberFunctions.Natural(all), NumberFunctions.Natural(chosen));
        var count = r > n ? BigInteger.Zero : BigInteger.One;
        if (r <= n)
        {
            // Each step gives the combinations of a smaller number, so the division leaves no rest. The number
            // at least doubles with each step, and the limit ends the loop after fewer than 170.
            var steps = BigInteger.Min(r, n - r);
            var first = n - steps;
            for (var step = 1; step <= steps; step++)
            {
                count = Check(count * (first + step) / step);
            }
        }

        return Value.Of(Rational.FromInteger(count), all.IsDecimal || chosen.IsDecimal);
    }

    /// <summary>nPr; 0 if more are chosen than there are (own choice).</summary>
    /// <exception cref="Ti30xException">Domain for a value that is no whole number of 0 or more; Overflow.</exception>
    public static Value Permutations(Value all, Value chosen)
    {
        var (n, r) = (NumberFunctions.Natural(all), NumberFunctions.Natural(chosen));
        var count = r > n ? BigInteger.Zero : BigInteger.One;
        if (r <= n)
        {
            // After r steps the number is at least r!, so the limit ends the loop after at most 70.
            for (var step = 0; step < r; step++)
            {
                count = Check(count * (n - step));
            }
        }

        return Value.Of(Rational.FromInteger(count), all.IsDecimal || chosen.IsDecimal);
    }

    /// <summary>The steps that nCr or nPr has taken for two values that gave a result, to count its work.</summary>
    public static int StepsOf(string sign, Value all, Value chosen)
    {
        var (n, r) = (all.Number.Numerator, chosen.Number.Numerator);
        return r > n ? 0 : (int)(sign == Symbol.Combinations ? BigInteger.Min(r, n - r) : r);
    }

    /// <summary>rand: the next number of the sequence, between 0 and 1.</summary>
    public static Value Random(RandomSequence sequence) =>
        Value.Decimal(Rational.Create(sequence.Next(), RandomSequence.Modulus));

    /// <summary>randint: a whole number from one bound to the other, both included.</summary>
    /// <exception cref="Ti30xException">
    /// Domain for a bound that is no whole number, or a lower bound above the upper one (own choice).
    /// </exception>
    public static Value RandomInteger(Value lower, Value upper, RandomSequence sequence)
    {
        if (NumberFunctions.WholeOf(lower) is not { } first || NumberFunctions.WholeOf(upper) is not { } last || first > last)
        {
            throw new Ti30xException(Ti30xError.Domain);
        }

        var number = first + ((last - first + 1) * sequence.Next() / RandomSequence.Modulus);
        return Value.Of(Rational.FromInteger(number), lower.IsDecimal || upper.IsDecimal);
    }

    /// <exception cref="Ti30xException">Overflow from 1E100 on.</exception>
    private static BigInteger Check(BigInteger count) => count < Limit ? count : throw new Ti30xException(Ti30xError.Overflow);
}
