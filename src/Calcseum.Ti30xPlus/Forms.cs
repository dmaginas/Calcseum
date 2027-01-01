using System.Collections.Immutable;
using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>An exact irrational value (section Exact results): a sum of roots, or a rational multiple of π.</summary>
internal abstract class Form
{
    /// <summary>Above this, a step goes on as a decimal number (own choice, like the denominator of a fraction).</summary>
    protected const int LongestPart = 300;

    /// <summary>The factor of π and the rational part of a sum have at most 10 digits (D22b; own choice above).</summary>
    protected static readonly BigInteger LargestFactor = BigInteger.Pow(10, 10) - 1;

    /// <summary>The common denominator is at most 1000 (D22; own choice for roots, like fractions).</summary>
    protected const int LargestDenominator = 1000;

    /// <summary>A part has more than 300 digits.</summary>
    public abstract bool IsTooLong { get; }

    /// <summary>The value with far more than 13 correct digits.</summary>
    public abstract Rational Approximate();

    /// <summary>The limits of the section Exact results that a result must keep to be shown exactly.</summary>
    /// <param name="mayBeFraction">False for an entry with ÷ and without a fraction template: then a coefficient that
    /// is no whole number makes the result decimal, as for a fraction (section Fractions).</param>
    public abstract bool Fits(bool mayBeFraction);

    /// <summary>The result as the screen shows it, in the notation of the entry: <c>2√{2}</c>, <c>{5π/6}</c>.</summary>
    public abstract Row ToRow();

    protected static int CountDigits(Rational value) =>
        Math.Max(Rational.CountDigits(value.Numerator), Rational.CountDigits(value.Denominator));

    protected static IEnumerable<Item> Digits(BigInteger value) =>
        BigInteger.Abs(value).ToString(System.Globalization.CultureInfo.InvariantCulture).Select(digit => new Symbol($"{digit}"));
}

/// <summary>
/// A sum of rational multiples of square roots with squarefree radicands; the radicand 1 is the rational part. The
/// terms stand in the order of the screen: the rational part first, then the roots by falling radicand (D21).
/// </summary>
internal sealed class Surd : Form
{
    /// <summary>Square factors are searched up to this prime (own choice); a larger one is found only as a square.</summary>
    private const int LargestTrialDivisor = 10_000;

    private static readonly BigInteger KnownSquarefree = BigInteger.Pow(LargestTrialDivisor + 1, 3);

    /// <summary>The primes to search: a sum of roots does this for each of its terms.</summary>
    private static readonly ImmutableArray<int> TrialDivisors =
        [.. Enumerable.Range(2, LargestTrialDivisor - 1).Where(number => !Enumerable.Range(2, number).TakeWhile(divisor => divisor * divisor <= number).Any(divisor => number % divisor == 0))];

    /// <summary>More different roots make a step decimal (own choice of story 14), so that no power or product takes long.</summary>
    internal const int MostRoots = 50;

    /// <summary>The digits that a sum may lose by terms that nearly cancel; more are calculated anew.</summary>
    private const int LargestLoss = 10;

    /// <summary>The value, once it was calculated: each step needs it more than once.</summary>
    private Rational? _digits;

    private Surd(IReadOnlyList<(BigInteger Radicand, Rational Coefficient)> terms) => Terms = terms;

    /// <summary>The terms without zeros, in the order of the screen.</summary>
    public IReadOnlyList<(BigInteger Radicand, Rational Coefficient)> Terms { get; }

    /// <summary>The value if it has no root, else null.</summary>
    public Rational? AsRational => Terms.Count switch
    {
        0 => Rational.Zero,
        1 when Terms[0].Radicand.IsOne => Terms[0].Coefficient,
        _ => null,
    };

    /// <summary>A part has more than 300 digits, or the sum has more than 50 different roots.</summary>
    public override bool IsTooLong => Terms.Count(term => !term.Radicand.IsOne) > MostRoots || Terms.Any(term =>
        Rational.CountDigits(term.Radicand) > LongestPart || CountDigits(term.Coefficient) > LongestPart);

    public static Surd Of(Rational value) => Create([(BigInteger.One, value)]);

    /// <summary>Adds up equal radicands and leaves out zeros.</summary>
    public static Surd Create(IEnumerable<(BigInteger Radicand, Rational Coefficient)> terms)
    {
        var sums = new Dictionary<BigInteger, Rational>();
        foreach (var (radicand, coefficient) in terms)
        {
            sums[radicand] = sums.TryGetValue(radicand, out var sum) ? sum + coefficient : coefficient;
        }

        return new(sums.Where(term => !term.Value.IsZero)
            .OrderBy(term => term.Key.IsOne ? 0 : 1).ThenByDescending(term => term.Key)
            .Select(term => (term.Key, term.Value)).ToList());
    }

    /// <summary>The sum with exactly these terms, as it was kept.</summary>
    /// <returns>
    /// Null if no calculation gives it: terms in another order or twice, a radicand with a square factor, no root at all, or too
    /// long parts.
    /// </returns>
    public static Surd? Restore(IReadOnlyList<(BigInteger Radicand, Rational Coefficient)> terms)
    {
        // A radicand whose factors cannot be found was never simplified by a root, but by a product of two roots.
        if (terms.Any(term => term.Radicand.Sign <= 0
            || Rational.CountDigits(term.Radicand) > LongestPart || SplitSquare(term.Radicand) is { Root.IsOne: false }))
        {
            return null;
        }

        var surd = Create(terms);
        return surd.Terms.SequenceEqual(terms) && surd.AsRational is null && !surd.IsTooLong ? surd : null;
    }

    /// <summary>The square root of a rational of at least 0, simplified: √(p/q) = √(pq)/q (D20).</summary>
    /// <returns>Null if the radicand is too long or its square factors cannot be found (own choice).</returns>
    public static Surd? SquareRoot(Rational value)
    {
        var radicand = value.Numerator * value.Denominator;
        if (Rational.CountDigits(radicand) > LongestPart || SplitSquare(radicand) is not { } split)
        {
            return null;
        }

        return Create([(split.Free, Rational.Create(split.Root, value.Denominator))]);
    }

    /// <summary>n = Root² × Free with a squarefree Free; null if a large factor stays unknown.</summary>
    internal static (BigInteger Root, BigInteger Free)? SplitSquare(BigInteger value)
    {
        if (value.IsZero)
        {
            return (BigInteger.Zero, BigInteger.One);
        }

        BigInteger root = BigInteger.One, free = BigInteger.One;
        var isPrime = false;
        foreach (var divisor in TrialDivisors)
        {
            if (divisor * divisor > value)
            {
                // Without a factor up to its root, the rest is 1 or a prime.
                isPrime = true;
                break;
            }

            // Numbers of 64 bits are divided much faster.
            var count = 0;
            while (value <= ulong.MaxValue ? (ulong)value % (ulong)divisor == 0 : (value % divisor).IsZero)
            {
                value /= divisor;
                count++;
            }

            root *= BigInteger.Pow(divisor, count / 2);
            free *= count % 2 == 1 ? divisor : 1;
        }

        if (value.IsOne)
        {
            return (root, free);
        }

        var square = Powers.IntegerRoot(value, 2);
        if (square * square == value)
        {
            return (root * square, free);
        }

        // All prime factors left are above the largest divisor: below its cube, the rest is a prime or a product of two.
        return isPrime || value < KnownSquarefree ? (root, free * value) : null;
    }

    public static Surd Add(Surd left, Surd right) => Create(left.Terms.Concat(right.Terms));

    public static Surd Scale(Surd surd, Rational factor) =>
        Create(surd.Terms.Select(term => (term.Radicand, term.Coefficient * factor)));

    /// <summary>√a × √b = g√(ab/g²) with g = gcd(a, b), which is squarefree again.</summary>
    public static Surd Multiply(Surd left, Surd right) => Create(
        from a in left.Terms
        from b in right.Terms
        let common = BigInteger.GreatestCommonDivisor(a.Radicand, b.Radicand)
        select ((a.Radicand / common) * (b.Radicand / common), a.Coefficient * b.Coefficient * Rational.FromInteger(common)));

    /// <summary>Divides by a surd of one term, so that the root moves into the numerator: 1/√2 = √2/2 (D20).</summary>
    /// <returns>Null for a divisor of two or more terms (own choice: then the step is decimal).</returns>
    /// <exception cref="Ti30xException">Division by 0.</exception>
    public static Surd? Divide(Surd dividend, Surd divisor)
    {
        if (divisor.Terms.Count == 0)
        {
            throw new Ti30xException(Ti30xError.DivisionByZero);
        }

        if (divisor.Terms.Count > 1)
        {
            return null;
        }

        var (radicand, coefficient) = divisor.Terms[0];
        var inverse = Rational.One / (coefficient * Rational.FromInteger(radicand));
        return Multiply(dividend, Create([(radicand, inverse)]));
    }

    public override Rational Approximate() => _digits ??= Calculate();

    private Rational Calculate()
    {
        // Terms that nearly cancel lose as many digits as the sum lies below the coefficients: then once more with them.
        var digits = Terms.Max(term => CountDigits(term.Coefficient));
        var sum = Approximate(60 + digits);
        var lost = sum.IsZero ? 60 + (2 * digits) : digits - sum.Magnitude();
        return lost > LargestLoss ? Approximate(60 + digits + lost) : sum;
    }

    private Rational Approximate(int places)
    {
        var scale = BigInteger.Pow(10, places);
        var sum = Rational.Zero;
        foreach (var (radicand, coefficient) in Terms)
        {
            var root = radicand.IsOne ? scale : Powers.IntegerRoot(radicand * scale * scale, 2);
            sum += coefficient * Rational.Create(root, scale);
        }

        return sum;
    }

    /// <summary>
    /// The simplified radicand is at most 1000 and the numerator of a coefficient at most 99 (D20c, D20d, D21); at
    /// most two terms, the rational part counted, with a common denominator of at most 1000 (own choices).
    /// </summary>
    public override bool Fits(bool mayBeFraction)
    {
        var denominator = CommonDenominator();
        return Terms.Count <= 2
            && denominator <= LargestDenominator
            && (mayBeFraction || denominator.IsOne)
            && Terms.All(term => term.Radicand.IsOne
                ? BigInteger.Abs(term.Coefficient.Numerator) <= LargestFactor
                : term.Radicand <= 1000 && BigInteger.Abs(term.Coefficient.Numerator) <= 99);
    }

    /// <summary>
    /// <c>2√{2}</c>, <c>1+√{2}</c>, <c>√{3}+√{2}</c>; with a denominator one fraction over it, <c>{√{2}/2}</c> or
    /// <c>{1+√{2}/2}</c>. The sign of a single term stands before the fraction, as for a fraction (own choice).
    /// </summary>
    public override Row ToRow()
    {
        var denominator = CommonDenominator();
        var whole = Terms.Select(term =>
            (term.Radicand, Numerator: term.Coefficient.Numerator * denominator / term.Coefficient.Denominator)).ToList();
        var row = new Row();
        if (denominator.IsOne)
        {
            AddTerms(row, whole);
            return row;
        }

        var numerator = new Row();
        if (whole.Count == 1 && whole[0].Numerator.Sign < 0)
        {
            row.Add(new Symbol(Symbol.Negative));
            whole[0] = (whole[0].Radicand, -whole[0].Numerator);
        }

        AddTerms(numerator, whole);
        row.Add(new FractionTemplate(numerator, new Row(Digits(denominator))));
        return row;
    }

    private static void AddTerms(Row row, List<(BigInteger Radicand, BigInteger Numerator)> terms)
    {
        for (var i = 0; i < terms.Count; i++)
        {
            var (radicand, numerator) = terms[i];
            if (i > 0 || numerator.Sign < 0)
            {
                row.Add(new Symbol(i == 0 ? Symbol.Negative : numerator.Sign < 0 ? Symbol.Subtract : Symbol.Add));
            }

            if (!radicand.IsOne && BigInteger.Abs(numerator).IsOne)
            {
                row.Add(new RootTemplate(null, new Row(Digits(radicand))));
                continue;
            }

            foreach (var digit in Digits(numerator))
            {
                row.Add(digit);
            }

            if (!radicand.IsOne)
            {
                row.Add(new RootTemplate(null, new Row(Digits(radicand))));
            }
        }
    }

    private BigInteger CommonDenominator() => Terms.Aggregate(
        BigInteger.One, (lcm, term) => lcm / BigInteger.GreatestCommonDivisor(lcm, term.Coefficient.Denominator) * term.Coefficient.Denominator);
}

/// <summary>A rational multiple of π other than 0 (section Exact results).</summary>
internal sealed class PiMultiple(Rational factor) : Form
{
    /// <summary>π with 50 places; 13 digits give 3.141592653590 (p. 20).</summary>
    public static readonly Rational Pi = Rational.Create(
        BigInteger.Parse("314159265358979323846264338327950288419716939937510", System.Globalization.CultureInfo.InvariantCulture),
        BigInteger.Pow(10, 50));

    public Rational Factor { get; } = factor;

    public override bool IsTooLong => CountDigits(Factor) > LongestPart;

    public override Rational Approximate() => Factor * Pi;

    /// <summary>The factor has a numerator of at most 10 digits (D22b) and a denominator of at most 1000 (D22).</summary>
    public override bool Fits(bool mayBeFraction) =>
        BigInteger.Abs(Factor.Numerator) <= LargestFactor
        && Factor.Denominator <= LargestDenominator
        && (mayBeFraction || Factor.IsWhole);

    /// <summary><c>2π</c> without a sign between (p. 20), <c>π</c>, <c>{5π/6}</c>, <c>⁻{π/2}</c>.</summary>
    public override Row ToRow()
    {
        var row = new Row();
        if (Factor.Sign < 0)
        {
            row.Add(new Symbol(Symbol.Negative));
        }

        var multiple = Factor.IsWhole ? row : new Row();
        if (!BigInteger.Abs(Factor.Numerator).IsOne)
        {
            foreach (var digit in Digits(Factor.Numerator))
            {
                multiple.Add(digit);
            }
        }

        multiple.Add(new Symbol(Symbol.Pi));
        if (!Factor.IsWhole)
        {
            row.Add(new FractionTemplate(multiple, new Row(Digits(Factor.Denominator))));
        }

        return row;
    }
}
