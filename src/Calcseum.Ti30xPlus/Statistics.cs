using System.Collections.Immutable;
using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>A value of StatVars, or one of the functions x′( and y′( among them.</summary>
/// <param name="Name">The name as the guidebook writes it; it stands in an entry as <see cref="Symbol.OfStatistics"/>.</param>
/// <param name="Number">The value with its 13 digits; null for Error, and for a function.</param>
/// <param name="IsDeviation">S or σ, which is shown with 10 digits, as a result (section Digits of the values in StatVars).</param>
internal sealed record StatValue(string Name, Rational? Number, bool IsDeviation = false)
{
    public bool IsFunction => Name is Statistics.EstimateX or Statistics.EstimateY;
}

/// <summary>
/// The statistics of one or two lists, also with frequencies, and the values of a regression (sections Statistics and
/// Regressions, Own choices of story 16). It knows no keys and no screen. All sums are exact fractions; only S, σ, and r
/// take a root, and each value is rounded once. The equations are in <see cref="Regression"/>.
/// </summary>
internal sealed class Statistics
{
    public const string Count = "n";

    /// <summary>The mean of x, x with a combining bar: two characters that take one place on the screen.</summary>
    public const string MeanX = "x\u0304";

    /// <summary>The mean of y, one character.</summary>
    public const string MeanY = "\u0233";

    /// <summary><c>x′(</c>: x for a y of the equation of the regression.</summary>
    public const string EstimateX = "x′(";

    /// <summary><c>y′(</c>: y for an x of this equation.</summary>
    public const string EstimateY = "y′(";

    /// <summary>The equation of x′( and y′(; null after 1-VAR STATS.</summary>
    private readonly Regression? _regression;

    private Statistics(ImmutableArray<StatValue> values, Regression? regression = null) => (Values, _regression) = (values, regression);

    /// <summary>The values in the order of StatVars.</summary>
    public ImmutableArray<StatValue> Values { get; }

    /// <summary>The numbers of <see cref="Values"/>, from which <see cref="Restore"/> makes the same statistics again.</summary>
    public IEnumerable<Rational?> Numbers => Values.Select(value => value.Number);

    /// <summary>A value of StatVars, or x′( or y′(, has this name.</summary>
    public static bool IsName(string name) => StatisticsKind.All.Any(kind => kind.Sample.Values.Any(value => value.Name == name));

    /// <summary>The statistics that were kept, without the lists they come from.</summary>
    /// <param name="title">The title of StatVars, which names the calculation, <c>2-Var:L1,L2,1</c>.</param>
    /// <param name="numbers">Those of <see cref="Numbers"/>, each of at most 13 digits.</param>
    /// <returns>Null if no calculation has this title, or it has other numbers: more, fewer, or Error where none can be.</returns>
    public static Statistics? Restore(string title, IReadOnlyList<Rational?> numbers)
    {
        if (StatisticsKind.All.FirstOrDefault(kind => kind.HasTitle(title)) is not { Sample: var sample } kind
            || sample.Values.Length != numbers.Count
            || sample.Values.Zip(numbers).Any(pair => pair.Second is null ? !kind.CanMiss(pair.First) : pair.First.IsFunction))
        {
            return null;
        }

        return new([.. sample.Values.Zip(numbers, (value, number) => value with { Number = number })], sample._regression);
    }

    /// <summary>1-VAR STATS.</summary>
    /// <param name="frequencies">How often each element counts; null for ONE.</param>
    /// <exception cref="Ti30xException">Dimension mismatch, Frequency, Statistics, or Overflow.</exception>
    public static Statistics OfOne(IReadOnlyList<Rational> x, IReadOnlyList<Rational>? frequencies = null)
    {
        var points = Points(x, x, frequencies);
        var sums = new Sums(points, point => point.X);
        var (first, median, third) = Quartiles([.. points.OrderBy(point => point.X, Comparer<Rational>.Create((left, right) => left.CompareTo(right)))]);
        return new(
        [
            Exact(Count, sums.Count), Exact(MeanX, sums.Mean), .. Deviations("x", sums, points), .. SumsOf("x", sums),
            Exact("minX", sums.Least), Exact("Q1", first), Exact("Med", median), Exact("Q3", third), Exact("maxX", sums.Largest),
        ]);
    }

    /// <summary>2-VAR STATS, with the linear regression y = ax + b behind Σxy; without a line, its values are Error.</summary>
    /// <param name="frequencies">How often each point counts; null for ONE.</param>
    /// <exception cref="Ti30xException">Dimension mismatch, Frequency, Statistics, or Overflow.</exception>
    public static Statistics OfTwo(IReadOnlyList<Rational> x, IReadOnlyList<Rational> y, IReadOnlyList<Rational>? frequencies = null)
    {
        var points = Points(x, y, frequencies);
        var hasLine = points.Exists(point => point.X != points[0].X);
        return OfPoints(points, [], hasLine ? Regression.Linear.Fit(points) : Regression.NoLine, Regression.Linear);
    }

    /// <summary>A regression: its values, then those of 2-VAR STATS without their line (section Regressions).</summary>
    /// <param name="frequencies">How often each point counts; null for ONE.</param>
    /// <exception cref="Ti30xException">Dimension mismatch, Frequency, Statistics, Domain, Division by 0, or Overflow.</exception>
    public static Statistics OfRegression(
        Regression regression, IReadOnlyList<Rational> x, IReadOnlyList<Rational> y, IReadOnlyList<Rational>? frequencies = null)
    {
        var points = Points(x, y, frequencies);
        return OfPoints(points, regression.Fit(points), [], regression);
    }

    /// <summary>The values of two lists, with those of the regression before n or behind Σxy.</summary>
    private static Statistics OfPoints(
        List<Point> points, IEnumerable<StatValue> first, IEnumerable<StatValue> behindProducts, Regression regression)
    {
        var sumsX = new Sums(points, point => point.X);
        var sumsY = new Sums(points, point => point.Y);
        StatValue[] estimates = regression.HasEstimateX ? [new(EstimateX, null), new(EstimateY, null)] : [new(EstimateY, null)];
        return new(
        [
            .. first,
            Exact(Count, sumsX.Count),
            Exact(MeanX, sumsX.Mean), .. Deviations("x", sumsX, points),
            Exact(MeanY, sumsY.Mean), .. Deviations("y", sumsY, points),
            .. SumsOf("x", sumsX), .. SumsOf("y", sumsY), Exact("Σxy", Sum(points.Select(point => point.Frequency * point.X * point.Y))),
            .. behindProducts,
            .. estimates,
            Exact("minX", sumsX.Least), Exact("maxX", sumsX.Largest), Exact("minY", sumsY.Least), Exact("maxY", sumsY.Largest),
        ], regression);
    }

    /// <summary>The value of a name in an entry, a decimal number.</summary>
    /// <param name="statistics">The last calculation; null if there is none.</param>
    /// <exception cref="Ti30xException">
    /// The message of <see cref="Ti30xError.NothingCalculated"/> if the last calculation has no such value, Statistics if it is Error.
    /// </exception>
    public static Value ValueOf(Statistics? statistics, string name) =>
        Find(statistics, name).Number is { } number ? Value.Decimal(number) : throw new Ti30xException(Ti30xError.Statistics);

    /// <summary>x′( or y′( with the 13 digits of the coefficients (own choice).</summary>
    /// <exception cref="Ti30xException">What <see cref="ValueOf"/> and the equation throw, or Overflow.</exception>
    public static Value Estimate(Statistics? statistics, string name, Value argument)
    {
        Find(statistics, name);
        var regression = statistics!._regression!;
        var coefficients = regression.Coefficients.Select(coefficient => ValueOf(statistics, coefficient).Number).ToList();
        return Value.Decimal(name == EstimateX
            ? regression.EstimateX(coefficients, argument.Number)
            : regression.EstimateY(coefficients, argument.Number));
    }

    private static StatValue Find(Statistics? statistics, string name) =>
        statistics?.Values.FirstOrDefault(value => value.Name == name) ?? throw new Ti30xException(Ti30xError.NothingCalculated);

    /// <summary>The elements that count: one with the frequency 0 is left out, also for min and max (own choice).</summary>
    private static List<Point> Points(IReadOnlyList<Rational> x, IReadOnlyList<Rational> y, IReadOnlyList<Rational>? frequencies)
    {
        if (x.Count != y.Count || (frequencies is not null && frequencies.Count != x.Count))
        {
            throw new Ti30xException(Ti30xError.DimensionMismatch);
        }

        if (frequencies?.Any(frequency => frequency.Sign < 0) == true)
        {
            throw new Ti30xException(Ti30xError.Frequency);
        }

        var points = x.Select((value, i) => new Point(value, y[i], frequencies?[i] ?? Rational.One))
            .Where(point => !point.Frequency.IsZero).ToList();
        return points.Count > 0 ? points : throw new Ti30xException(Ti30xError.Statistics);
    }

    /// <summary>A value rounded to its 13 digits; Error for null.</summary>
    /// <exception cref="Ti30xException">Overflow.</exception>
    internal static StatValue Exact(string name, Rational? number, bool isDeviation = false) =>
        new(name, number is { } value ? Value.Decimal(value).Number : null, isDeviation);

    /// <summary>S and σ. S needs whole frequencies (p. 34) and more than one value (own choice).</summary>
    private static StatValue[] Deviations(string name, Sums sums, List<Point> points)
    {
        var hasSample = points.TrueForAll(point => point.Frequency.IsWhole) && sums.Count > Rational.One;
        return
        [
            Exact($"S{name}", hasSample ? Root(sums.Spread / (sums.Count - Rational.One)) : null, isDeviation: true),
            Exact($"σ{name}", Root(sums.Spread / sums.Count), isDeviation: true),
        ];
    }

    private static StatValue[] SumsOf(string name, Sums sums) => [Exact($"Σ{name}", sums.Sum), Exact($"Σ{name}²", sums.Squares)];

    /// <summary>
    /// Q1, Med, and Q3 (own choice Quartiles). A frequency can be very large, so the elements are found through the sums of
    /// the frequencies and not written out.
    /// </summary>
    private static (Rational First, Rational Median, Rational Third) Quartiles(List<Point> sorted)
    {
        var count = Sum(sorted.Select(point => point.Frequency));
        if (!sorted.TrueForAll(point => point.Frequency.IsWhole))
        {
            return (AtPart(1), AtPart(2), AtPart(3));
        }

        // The two halves; the median itself belongs to neither of them.
        var n = count.Numerator;
        var half = n / 2;
        return n.IsOne ? (At(0), At(0), At(0)) : (MedianOf(0, half), MedianOf(0, n), MedianOf(n - half, half));

        Rational MedianOf(BigInteger start, BigInteger length)
        {
            var middle = At(start + (length / 2));
            return length.IsEven ? Middle(At(start + (length / 2) - 1), middle) : middle;
        }

        // The element at this place, counted from 0, if each one stood there as often as its frequency says.
        Rational At(BigInteger place)
        {
            var passed = BigInteger.Zero;
            foreach (var point in sorted)
            {
                passed += point.Frequency.Numerator;
                if (passed > place)
                {
                    return point.X;
                }
            }

            throw new ArgumentOutOfRangeException(nameof(place));
        }

        // The element that passes this many quarters of the count; if one meets them exactly, the mean of it and the next.
        Rational AtPart(int quarters)
        {
            var target = count * Rational.Create(quarters, 4);
            var passed = Rational.Zero;
            for (var i = 0; ; i++)
            {
                passed += sorted[i].Frequency;
                var comparison = passed.CompareTo(target);
                if (comparison >= 0)
                {
                    return comparison > 0 ? sorted[i].X : Middle(sorted[i].X, sorted[i + 1].X);
                }
            }
        }

        static Rational Middle(Rational left, Rational right) => (left + right) / Rational.FromInteger(2);
    }

    /// <summary>The square root of a value of at least 0.</summary>
    internal static Rational Root(Rational value) => value.IsZero ? value : Powers.ApproximateRoot(value, 2);

    internal static Rational Sum(IEnumerable<Rational> values) => values.Aggregate(Rational.Zero, (sum, value) => sum + value);

    /// <summary>The exact sums of one of the variables.</summary>
    private sealed class Sums
    {
        public Sums(List<Point> points, Func<Point, Rational> valueOf)
        {
            Count = Statistics.Sum(points.Select(point => point.Frequency));
            Sum = Statistics.Sum(points.Select(point => point.Frequency * valueOf(point)));
            Squares = Statistics.Sum(points.Select(point => point.Frequency * valueOf(point) * valueOf(point)));
            Mean = Sum / Count;
            Spread = Squares - (Sum * Mean);
            Least = points.Select(valueOf).Aggregate((left, right) => right < left ? right : left);
            Largest = points.Select(valueOf).Aggregate((left, right) => right > left ? right : left);
        }

        /// <summary>The sum of the frequencies.</summary>
        public Rational Count { get; }

        public Rational Sum { get; }

        public Rational Squares { get; }

        public Rational Mean { get; }

        /// <summary>The sum of the squares of the distances from the mean; 0 if all values are equal.</summary>
        public Rational Spread { get; }

        public Rational Least { get; }

        public Rational Largest { get; }
    }
}
