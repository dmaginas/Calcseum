using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The mathematics of the seven distributions (section Distributions and Own choices of story 19). Everything is calculated
/// with far more than 13 digits, also far out in a tail; the caller rounds once, and checks the conditions of the values.
/// </summary>
internal static class Distributions
{
    /// <summary>The most trials of a binomial distribution and the largest x of a Poisson distribution (own choice).</summary>
    public const int Most = 10_000;

    /// <summary>1E99 stands for infinity (p. 32).</summary>
    public static readonly Rational Infinity = Rational.PowerOfTen(Ti30xNumber.MaxExponent);

    /// <summary>Digits of the fixed point numbers of the normal distribution.</summary>
    private const int Places = 60;

    /// <summary>The steps of the continued fraction of a tail; at <see cref="NearLimit"/> they give about 42 digits, further out more.</summary>
    private const int TailSteps = 300;

    /// <summary>The terms of <see cref="NormalOfNarrow"/>, each at least 1000 times smaller than the one before.</summary>
    private const int NarrowTerms = 24;

    /// <summary>A Poisson distribution with a larger mean has no x up to <see cref="Most"/> above 1E-99.</summary>
    private const int LargestMean = 1_000_000;

    private static readonly BigInteger Scale = BigInteger.Pow(10, Places);
    private static readonly Rational Two = Rational.FromInteger(2);
    private static readonly Rational Half = Rational.Create(1, 2);

    /// <summary>Below this distance from the mean, a series is used, and from it on the continued fraction.</summary>
    private static readonly Rational NearLimit = Rational.FromInteger(3);

    /// <summary>A tail from here on is far below 1E-99.</summary>
    private static readonly Rational FarLimit = Rational.FromInteger(40);

    private static readonly Rational LargestNarrow = Rational.Create(1, 1000);

    private static readonly Rational RootOfTwoPi = Rational.Create(Powers.IntegerRoot(ToFixed(Two * Trigonometry.Pi) * Scale, 2), Scale);

    /// <summary>The density of the normal distribution.</summary>
    /// <param name="deviation">Above 0.</param>
    public static Rational NormalDensity(Rational x, Rational mean, Rational deviation) =>
        Density((x - mean) / deviation) / deviation;

    /// <summary>The probability between two bounds; <see cref="Infinity"/> and more stands for infinity (p. 32; own choice).</summary>
    /// <param name="upper">Not below the lower bound.</param>
    /// <param name="deviation">Above 0.</param>
    public static Rational NormalProbability(Rational lower, Rational upper, Rational mean, Rational deviation)
    {
        if (lower >= Infinity || upper <= -Infinity)
        {
            return Rational.Zero;
        }

        // Null stands for no bound.
        Rational? from = lower <= -Infinity ? null : (lower - mean) / deviation;
        Rational? to = upper >= Infinity ? null : (upper - mean) / deviation;
        if (from is { } start && to is { } end && (end - start) * (((start + end) / Two).Abs() + Rational.One) <= LargestNarrow)
        {
            return NormalOfNarrow(start, end);
        }

        return (from, to) switch
        {
            ({ Sign: >= 0 } left, _) => Tail(left) - TailOrNone(to),
            (_, { Sign: <= 0 } right) => Tail(-right) - TailOrNone(-from),
            _ => FromMean(-from) + FromMean(to),
        };

        static Rational TailOrNone(Rational? distance) => distance is { } value ? Tail(value) : Rational.Zero;

        static Rational FromMean(Rational? distance) => distance is { } value ? Half - Tail(value) : Half;
    }

    /// <summary>The x with this area at its left; −1E99 for 0 and 1E99 for 1, whatever the others are (own choice).</summary>
    /// <param name="area">0 to 1.</param>
    /// <param name="deviation">Above 0.</param>
    public static Rational NormalInverse(Rational area, Rational mean, Rational deviation)
    {
        if (area.IsZero || area == Rational.One)
        {
            return area.IsZero ? -Infinity : Infinity;
        }

        return area.CompareTo(Half) switch
        {
            0 => mean,
            < 0 => mean - (DistanceOfTail(area) * deviation),
            _ => mean + (DistanceOfTail(Rational.One - area) * deviation),
        };
    }

    /// <summary>The probability of exactly or of at most each x, all from one pass over the terms.</summary>
    /// <param name="trials">0 to <see cref="Most"/>.</param>
    /// <param name="success">The probability of a success, 0 to 1.</param>
    /// <param name="successes">Whole numbers of 0 or more, also above the trials.</param>
    public static IReadOnlyList<Rational> Binomial(
        bool isCumulative, int trials, Rational success, IReadOnlyList<BigInteger> successes)
    {
        if (success == Rational.One)
        {
            return [.. successes.Select(x => x == trials || (isCumulative && x > trials) ? Rational.One : Rational.Zero)];
        }

        var failure = Rational.One - success;
        var ratio = Floating.Of(success / failure);
        var inside = successes.Where(x => x <= trials).Select(x => (int)x).DefaultIfEmpty(0).Max();
        var values = Terms(
            isCumulative, inside, Floating.Of(failure).Power(trials), (term, x) => (term * ratio).Times(trials - x, x + 1));
        return [.. successes.Select(x => x <= inside ? values[(int)x].ToRational() : isCumulative ? Rational.One : Rational.Zero)];
    }

    /// <summary>The probability of exactly or of at most each x, all from one pass over the terms.</summary>
    /// <param name="mean">Above 0.</param>
    /// <param name="events">Whole numbers from 0 to <see cref="Most"/>.</param>
    public static IReadOnlyList<Rational> Poisson(bool isCumulative, Rational mean, IReadOnlyList<BigInteger> events)
    {
        if (mean > Rational.FromInteger(LargestMean))
        {
            return [.. events.Select(_ => Rational.Zero)];
        }

        // e^−mean is a whole power of e^(−mean/parts), which Exp can calculate.
        const int parts = LargestMean / 100;
        var none = Floating.Of(Powers.Exp(-mean / Rational.FromInteger(parts))).Power(parts);
        var ratio = Floating.Of(mean);
        var values = Terms(isCumulative, (int)events.Max(), none, (term, x) => (term * ratio).Times(1, x + 1));
        return [.. events.Select(x => values[(int)x].ToRational())];
    }

    /// <summary>
    /// The terms from 0 to the last one, or their sums. All terms are positive, so no sum loses digits; and a term can be as
    /// small as it needs to be, so that also 0.5^10000 leads to the terms in the middle.
    /// </summary>
    /// <param name="next">Gives the term behind the one of x.</param>
    private static Floating[] Terms(bool isCumulative, int last, Floating first, Func<Floating, int, Floating> next)
    {
        var values = new Floating[last + 1];
        var term = first;
        values[0] = first;
        for (var x = 1; x <= last; x++)
        {
            term = next(term, x - 1);
            values[x] = isCumulative ? values[x - 1] + term : term;
        }

        return values;
    }

    /// <summary>e^(−z²/2) / √(2π).</summary>
    private static Rational Density(Rational z) => Exp(-(z * z) / Two) / RootOfTwoPi;

    /// <summary>As <see cref="Powers.Exp"/>, but also far below 1E-99, for a density with a very small deviation.</summary>
    private static Rational Exp(Rational exponent)
    {
        if (exponent < Rational.FromInteger(-1000))
        {
            return Rational.Zero;
        }

        if (exponent > Rational.FromInteger(-200))
        {
            return Powers.Exp(exponent);
        }

        var root = Exp(exponent / Two);
        return root * root;
    }

    /// <summary>The area at the right of a distance of 0 or more from the mean, in deviations.</summary>
    private static Rational Tail(Rational distance)
    {
        if (distance > FarLimit)
        {
            return Rational.Zero;
        }

        var t = ToFixed(distance);
        if (distance < NearLimit)
        {
            // Φ(t) − 1/2 = φ(t) · (t + t³/3 + t⁵/(3·5) + …), all terms positive.
            var square = t * t / Scale;
            var sum = BigInteger.Zero;
            var term = t;
            for (var i = 3; !term.IsZero; i += 2)
            {
                sum += term;
                term = term * square / Scale / i;
            }

            return Half - (Density(distance) * Rational.Create(sum, Scale));
        }

        // φ(t) / (t + 1/(t + 2/(t + 3/(t + …)))): nothing is subtracted.
        var denominator = t;
        for (var i = TailSteps; i > 0; i--)
        {
            denominator = t + (i * Scale * Scale / denominator);
        }

        return Density(distance) / Rational.Create(denominator, Scale);
    }

    /// <summary>
    /// The area between two bounds that are so near each other that the difference of their tails would lose digits: the
    /// series of the density around the middle m, φ(m) · 2h · (1 + He₂(m)·h²/3! + He₄(m)·h⁴/5! + …), with half the width h.
    /// </summary>
    private static Rational NormalOfNarrow(Rational start, Rational end)
    {
        var middle = (start + end) / Two;
        if (middle.Abs() > FarLimit)
        {
            return Rational.Zero;
        }

        var half = (end - start) / Two;
        var step = ToFixed(middle * half);
        var square = ToFixed(half * half);
        var (before, current) = (BigInteger.Zero, Scale);
        var sum = Scale;
        var factorial = BigInteger.One;
        for (var i = 1; i <= NarrowTerms; i++)
        {
            // Heᵢ(m)·hⁱ from the two before it.
            (before, current) = (current, ((step * current) - ((i - 1) * square * before)) / Scale);
            factorial *= i;
            if (i % 2 == 0)
            {
                sum += current / (factorial * (i + 1));
            }
        }

        return Density(middle) * (end - start) * Rational.Create(sum, Scale);
    }

    /// <summary>
    /// The distance from the mean with this tail, by Newton's method on the logarithm of the tail. That bends only to one
    /// side, so the steps come from the right and never pass the solution.
    /// </summary>
    /// <param name="tail">Above 0 and below 1/2.</param>
    private static Rational DistanceOfTail(Rational tail)
    {
        // The tail of t is at most e^(−t²/2) / 2, so the first distance is not too short.
        var distance = Rational.Create(Powers.IntegerRoot(ToFixed(-Two * Powers.Ln(Two * tail)) * Scale, 2), Scale);
        var enough = Rational.PowerOfTen(-30);
        while (true)
        {
            var current = Tail(distance);
            var step = Powers.Ln(current / tail) * current / Density(distance);
            distance = Rational.Create(ToFixed(distance + step), Scale);
            if (step.Abs() < enough)
            {
                return distance;
            }
        }
    }

    private static BigInteger ToFixed(Rational value) => value.Numerator * Scale / value.Denominator;

    /// <summary>A number of 0 or more with about 60 digits and any power of two: it neither overflows nor becomes 0.</summary>
    private readonly record struct Floating(BigInteger Mantissa, long Exponent)
    {
        private const int Bits = 200;

        /// <summary>Below 2^−400, far below 1E-99, a number counts as 0.</summary>
        private const int SmallestExponent = -400;

        public static Floating Of(Rational value)
        {
            var shift = (int)(Bits + Powers.BitLength(value.Denominator) - Powers.BitLength(value.Numerator));
            return Shorten(
                shift >= 0 ? (value.Numerator << shift) / value.Denominator : value.Numerator / (value.Denominator << -shift), -shift);
        }

        public static Floating operator *(Floating left, Floating right) =>
            Shorten(left.Mantissa * right.Mantissa, left.Exponent + right.Exponent);

        public static Floating operator +(Floating left, Floating right)
        {
            if (left.Mantissa.IsZero || right.Mantissa.IsZero)
            {
                return left.Mantissa.IsZero ? right : left;
            }

            var (large, small) = left.Exponent >= right.Exponent ? (left, right) : (right, left);
            var shift = large.Exponent - small.Exponent;
            return shift > 2 * Bits ? large : Shorten((large.Mantissa << (int)shift) + small.Mantissa, small.Exponent);
        }

        public Floating Times(int numerator, int denominator) =>
            Shorten((Mantissa << 32) * numerator / denominator, Exponent - 32);

        public Floating Power(int exponent)
        {
            var power = new Floating(BigInteger.One, 0);
            for (var (rest, square) = (exponent, this); rest > 0; rest >>= 1, square *= square)
            {
                if ((rest & 1) == 1)
                {
                    power *= square;
                }
            }

            return power;
        }

        public Rational ToRational()
        {
            if (Mantissa.IsZero || Powers.BitLength(Mantissa) + Exponent < SmallestExponent)
            {
                return Rational.Zero;
            }

            return Exponent >= 0
                ? Rational.FromInteger(Mantissa << (int)Exponent)
                : Rational.Create(Mantissa, BigInteger.One << (int)-Exponent);
        }

        private static Floating Shorten(BigInteger mantissa, long exponent)
        {
            var excess = (int)Powers.BitLength(mantissa) - Bits;
            return excess > 0 ? new(mantissa >> excess, exponent + excess) : new(mantissa, exponent);
        }
    }
}
