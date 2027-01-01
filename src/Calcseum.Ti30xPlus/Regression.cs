using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>A point of two lists, and how often it counts.</summary>
internal readonly record struct Point(Rational X, Rational Y, Rational Frequency);

/// <summary>
/// One of the nine equations of STAT-REG (section Regressions and Own choices of story 17): its texts, how it is fitted,
/// and its estimates. It knows no keys and no screen.
/// </summary>
internal sealed class Regression
{
    /// <summary>R² of the curves, beside r² of the lines.</summary>
    private const string SquareOfCurve = "R²";
    private const string SquareOfLine = "r²";
    private const string Correlation = "r";

    private static readonly ImmutableArray<string> CoefficientNames = ["a", "b", "c", "d"];

    private readonly int _coefficients;
    private readonly Func<IReadOnlyList<Point>, IEnumerable<StatValue>> _fit;
    private readonly Func<IReadOnlyList<Rational>, Rational, Rational> _estimateY;
    private readonly Func<IReadOnlyList<Rational>, Rational, Rational>? _estimateX;
    private readonly Func<IReadOnlyList<Rational>, IEnumerable<Item>> _write;

    /// <param name="estimateY">y for the coefficients and an x.</param>
    /// <param name="write">The right side of the equation for f(x) or g(x), in the templates of MathPrint.</param>
    /// <param name="estimateX">x for the coefficients and a y; null if more than one x can belong to a y.</param>
    private Regression(
        string label, string title, string equation, int coefficients, Func<IReadOnlyList<Point>, IEnumerable<StatValue>> fit,
        Func<IReadOnlyList<Rational>, Rational, Rational> estimateY, Func<IReadOnlyList<Rational>, IEnumerable<Item>> write,
        Func<IReadOnlyList<Rational>, Rational, Rational>? estimateX)
    {
        (Label, Title, Equation) = (label, title, equation);
        (_coefficients, _fit, _estimateY, _write, _estimateX) = (coefficients, fit, estimateY, write, estimateX);
    }

    /// <summary>y = ax + b, also the line of 2-VAR STATS.</summary>
    public static Regression Linear { get; } = new(
        "LinReg  ax+b", "ax+b", "y=ax+b", 2, points => FitLine(points),
        (c, x) => (c[0] * x) + c[1],
        c => [.. Number(c[0]), .. TimesX, .. Addend(c[1])],
        (c, y) => (y - c[1]) / c[0]);

    /// <summary>The nine equations in the order of the menu.</summary>
    public static ImmutableArray<Regression> All { get; } =
    [
        Linear,
        new("PropReg ax", "ax", "y=ax", 1, FitProportion,
            (c, x) => c[0] * x,
            c => [.. Number(c[0]), .. TimesX],
            (c, y) => y / c[0]),
        new("RecipReg a/x+b", "a/x+b", "y=a/x+b", 2,
            points => FitLine([.. points.Select(point => point with { X = Rational.One / point.X })]),
            (c, x) => (c[0] / x) + c[1],
            c => [.. Number(c[0]), new Symbol(Symbol.Divide), X, .. Addend(c[1])],
            // Division by 0 also for a = 0, where no x or every x belongs to y.
            (c, y) => Rational.One / ((y - c[1]) / c[0])),
        new("QuadraticReg", "Quad", "y=ax²+bx+c", 3, points => FitCurve(points, 2), Polynomial, WritePolynomial, null),
        new("CubicReg", "Cubic", "y=ax³+bx²+cx+d", 4, points => FitCurve(points, 3), Polynomial, WritePolynomial, null),
        new("LnReg a+blnx", "a+blnx", "y=a+blnx", 2,
            points => FitInSteps(points, Ln, y => y, (intercept, slope) => (intercept, slope), flatSlope: Rational.Zero),
            (c, x) => c[0] + (c[1] * Ln(x)),
            c => [.. Number(c[0]), .. Addend(c[1]), Times, new Symbol(Symbol.NaturalLogarithm), X, new Symbol(Symbol.Close)],
            (c, y) => Powers.Exp((y - c[0]) / c[1])),
        new("PwrReg ax^b", "ax^b", "y=ax^b", 2,
            points => FitInSteps(points, Ln, Ln, (intercept, slope) => (Powers.Exp(intercept), slope), flatSlope: Rational.Zero),
            (c, x) => c[0] * Power(x, c[1]),
            c => [.. Number(c[0]), .. TimesX, new PowerTemplate(new Row(Number(c[1])))],
            BaseOfPower),
        new("ExpReg ab^x", "ab^x", "y=ab^x", 2,
            points => FitInSteps(
                points, x => x, Ln, (intercept, slope) => (Powers.Exp(intercept), Powers.Exp(slope)), flatSlope: Rational.One),
            (c, x) => c[0] * Power(c[1], x),
            c => [.. Number(c[0]), Times, .. Number(c[1]), new PowerTemplate(new Row(X))],
            (c, y) => c[1] == Rational.One ? throw new Ti30xException(Ti30xError.DivisionByZero) : Ln(y / c[0]) / Ln(c[1])),
        new("expReg ae^(bx)", "ae^(bx)", "y=ae^(bx)", 2,
            points => FitInSteps(points, x => x, Ln, (intercept, slope) => (Powers.Exp(intercept), slope), flatSlope: Rational.Zero),
            (c, x) => c[0] * Powers.Exp(c[1] * x),
            c => [.. Number(c[0]), Times, new ExponentialTemplate(isTen: false, new Row([.. Number(c[1]), .. TimesX]))],
            (c, y) => c[1].IsZero ? throw new Ti30xException(Ti30xError.DivisionByZero) : Ln(y / c[0]) / c[1]),
    ];

    /// <summary>The item of the menu STAT-REG (p. 39, 40).</summary>
    public string Label { get; }

    /// <summary>What stands before the lists in the title of StatVars.</summary>
    public string Title { get; }

    /// <summary>What the setup screen shows beside CALC.</summary>
    public string Equation { get; }

    /// <summary>The names of the coefficients, from a on.</summary>
    public IEnumerable<string> Coefficients => CoefficientNames.Take(_coefficients);

    /// <summary>Whether x′( has a value: not for the curves with more than one x for a y.</summary>
    public bool HasEstimateX => _estimateX is not null;

    /// <summary>The coefficients and the correlation in the order of StatVars.</summary>
    /// <param name="points">At least one, each with a frequency above 0.</param>
    /// <exception cref="Ti30xException">Domain, Division by 0, Statistics if the points do not determine the equation, or Overflow.</exception>
    public IEnumerable<StatValue> Fit(IReadOnlyList<Point> points) => _fit(points);

    /// <summary>The same values, all of them Error: 2-VAR STATS shows them if there is no line.</summary>
    public static IEnumerable<StatValue> NoLine =>
        [.. Linear.Coefficients.Concat([SquareOfLine, Correlation]).Select(name => new StatValue(name, null))];

    /// <summary>r², r, or R², which can be Error though the equation has its coefficients.</summary>
    public static bool IsCorrelation(string name) => name is SquareOfLine or Correlation or SquareOfCurve;

    /// <summary>The equation that RegEQ→ stores into f(x) or g(x), as a user would type it in MATHPRINT (own choice).</summary>
    /// <param name="coefficients">From a on; each is written with its 13 digits.</param>
    public Row Write(IReadOnlyList<Rational> coefficients) => new(_write(coefficients));

    /// <exception cref="Ti30xException">What the functions of the equation throw.</exception>
    public Rational EstimateY(IReadOnlyList<Rational> coefficients, Rational x) => _estimateY(coefficients, x);

    /// <exception cref="Ti30xException">Division by 0 if no x or every x belongs to y; Domain where a logarithm has no value; or Overflow.</exception>
    public Rational EstimateX(IReadOnlyList<Rational> coefficients, Rational y) => _estimateX!(coefficients, y);

    private static Item X => new Symbol(Symbol.RunningVariable);

    private static Item Times => new Symbol(Symbol.Multiply);

    private static IEnumerable<Item> TimesX => [Times, X];

    private static IEnumerable<Item> Number(Rational number) => Ti30xResult.DigitRow(StatFormat.AllDigits(number)).Items;

    /// <summary>A further term; a negative one stands behind −.</summary>
    private static IEnumerable<Item> Addend(Rational number) =>
        [new Symbol(number.Sign < 0 ? Symbol.Subtract : Symbol.Add), .. Number(number.Abs())];

    /// <summary>x², typed with its key, and x³ with xⁿ; 0 and 1 are written too.</summary>
    private static IEnumerable<Item> WritePolynomial(IReadOnlyList<Rational> coefficients) =>
        coefficients.SelectMany((coefficient, place) => (IEnumerable<Item>)
        [
            .. place == 0 ? Number(coefficient) : Addend(coefficient),
            .. (coefficients.Count - 1 - place) switch
            {
                0 => (Item[])[],
                1 => [Times, X],
                2 => [Times, X, new Symbol(Symbol.Square)],
                var power => [Times, X, new PowerTemplate(new Row(new Symbol($"{power}")))],
            },
        ]);

    private static IEnumerable<StatValue> FitProportion(IReadOnlyList<Point> points)
    {
        var squares = Statistics.Sum(points.Select(point => point.Frequency * point.X * point.X));
        return squares.IsZero
            ? throw new Ti30xException(Ti30xError.Statistics)
            : Named([Statistics.Sum(points.Select(point => point.Frequency * point.X * point.Y)) / squares]);
    }

    private static IEnumerable<StatValue> FitLine(IReadOnlyList<Point> points)
    {
        var (coefficients, square) = FitPolynomial(points, 1);
        return WithCorrelation(coefficients, square, coefficients[0].Sign);
    }

    private static IEnumerable<StatValue> FitCurve(IReadOnlyList<Point> points, int degree)
    {
        var (coefficients, square) = FitPolynomial(points, degree);
        return [.. Named(coefficients), Statistics.Exact(SquareOfCurve, square)];
    }

    /// <summary>
    /// The polynomial with the least squares, without rounding, by its normal equations. With more different x than the
    /// degree, their matrix is positive definite, so that no divisor is ever 0 and no rows need to change places.
    /// </summary>
    /// <returns>The coefficients from the highest power down, and R²; null if all y are equal.</returns>
    /// <exception cref="Ti30xException">Statistics.</exception>
    private static (Rational[] Coefficients, Rational? Square) FitPolynomial(IReadOnlyList<Point> points, int degree)
    {
        AssertDifferentX(points, degree + 1);
        var size = degree + 1;
        var powers = Enumerable.Range(0, (2 * degree) + 1)
            .Select(power => Statistics.Sum(points.Select(point => point.Frequency * PowerOf(point.X, power)))).ToArray();
        var products = Enumerable.Range(0, size)
            .Select(power => Statistics.Sum(points.Select(point => point.Frequency * PowerOf(point.X, power) * point.Y))).ToArray();

        // Row and column i belong to the power degree − i; behind the last column stands the right side.
        var rows = new Rational[size, size + 1];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                rows[row, column] = powers[(2 * degree) - row - column];
            }

            rows[row, size] = products[degree - row];
        }

        for (var pivot = 0; pivot < size; pivot++)
        {
            for (var row = pivot + 1; row < size; row++)
            {
                var factor = rows[row, pivot] / rows[pivot, pivot];
                for (var column = pivot; column <= size; column++)
                {
                    rows[row, column] -= factor * rows[pivot, column];
                }
            }
        }

        var coefficients = new Rational[size];
        for (var row = size - 1; row >= 0; row--)
        {
            var rest = rows[row, size];
            for (var column = row + 1; column < size; column++)
            {
                rest -= rows[row, column] * coefficients[column];
            }

            coefficients[row] = rest / rows[row, row];
        }

        // For the least squares, the sum of the squares of the distances from the curve is Σy² − Σ c·Σxⁿy.
        var squares = Statistics.Sum(points.Select(point => point.Frequency * point.Y * point.Y));
        var spread = squares - (products[0] * products[0] / powers[0]);
        var distances = squares - Statistics.Sum(coefficients.Select((coefficient, row) => coefficient * products[degree - row]));
        return (coefficients, spread.IsZero ? null : Rational.One - (distances / spread));
    }

    /// <summary>
    /// A line through changed values in steps of 13 digits, in the order of the section Digits of the regressions, which
    /// gives the printed digits of p. 40.
    /// </summary>
    /// <param name="ofX">u of an x, for example its logarithm.</param>
    /// <param name="ofY">v of a y.</param>
    /// <param name="toCoefficients">a and b of the intercept and the slope of the line.</param>
    /// <param name="flatSlope">b if all y are equal; a is then this y (own choice All y equal).</param>
    private static IEnumerable<StatValue> FitInSteps(
        IReadOnlyList<Point> points, Func<Rational, Rational> ofX, Func<Rational, Rational> ofY,
        Func<Rational, Rational, (Rational A, Rational B)> toCoefficients, Rational flatSlope)
    {
        // A value without a logarithm comes before too few points.
        var changed = points.Select(point => (U: Round(ofX(point.X)), V: Round(ofY(point.Y)), F: point.Frequency)).ToList();
        AssertDifferentX(points, 2);
        if (points.All(point => point.Y == points[0].Y))
        {
            return WithCorrelation([points[0].Y, flatSlope], null, 0);
        }

        var n = SumOf(point => point.F);
        var sumU = SumOf(point => Round(point.F * point.U));
        var sumV = SumOf(point => Round(point.F * point.V));
        var common = Distances(SumOf(point => Round(point.F * Round(point.U * point.V))), sumU, sumV);
        var spreadU = Distances(SumOf(point => Round(point.F * Round(point.U * point.U))), sumU, sumU);
        var spreadV = Distances(SumOf(point => Round(point.F * Round(point.V * point.V))), sumV, sumV);
        if (spreadU.Sign <= 0)
        {
            throw new Ti30xException(Ti30xError.Statistics);
        }

        var slope = Round(common / spreadU);
        var intercept = Round(Round(sumV / n) - Round(slope * Round(sumU / n)));
        Rational? square = spreadV.Sign <= 0 ? null : Round(Round(common * common) / Round(spreadU * spreadV));
        var (a, b) = toCoefficients(intercept, slope);
        return WithCorrelation([a, b], square > Rational.One ? Rational.One : square, common.Sign);

        Rational SumOf(Func<(Rational U, Rational V, Rational F), Rational> valueOf) =>
            changed.Aggregate(Rational.Zero, (sum, point) => Round(sum + valueOf(point)));

        Rational Distances(Rational products, Rational left, Rational right) => Round(products - Round(Round(left * right) / n));
    }

    /// <summary>13 digits, as each step has them; a step has no range (own choice Precision).</summary>
    private static Rational Round(Rational value) => Ti30xNumber.RoundTo(value, Ti30xNumber.Digits).ToRational();

    /// <summary>The values of the lists decide, not a changed and rounded one (own choice Not enough points).</summary>
    private static void AssertDifferentX(IReadOnlyList<Point> points, int count)
    {
        if (points.Select(point => point.X).Distinct().Count() < count)
        {
            throw new Ti30xException(Ti30xError.Statistics);
        }
    }

    private static IEnumerable<StatValue> Named(IReadOnlyList<Rational> coefficients) =>
        [.. coefficients.Select((coefficient, i) => Statistics.Exact(CoefficientNames[i], coefficient))];

    /// <summary>The coefficients, then r² and r; both are Error for null.</summary>
    private static IEnumerable<StatValue> WithCorrelation(IReadOnlyList<Rational> coefficients, Rational? square, int sign)
    {
        Rational? correlation = square is { } r2 ? (sign < 0 ? -Statistics.Root(r2) : Statistics.Root(r2)) : null;
        return [.. Named(coefficients), Statistics.Exact(SquareOfLine, square), Statistics.Exact(Correlation, correlation)];
    }

    private static Rational Polynomial(IReadOnlyList<Rational> coefficients, Rational x) =>
        coefficients.Aggregate(Rational.Zero, (sum, coefficient) => (sum * x) + coefficient);

    private static Rational PowerOf(Rational value, int exponent) =>
        Enumerable.Repeat(value, exponent).Aggregate(Rational.One, (power, factor) => power * factor);

    /// <summary>x of y = ax^b.</summary>
    private static Rational BaseOfPower(IReadOnlyList<Rational> coefficients, Rational y)
    {
        var (power, exponent) = (y / coefficients[0], coefficients[1]);
        var inverse = Rational.One / exponent;

        // An x below 0 has a power below 0 only if the denominator of b is odd; (−8)^(2/3) = 4 is no x for b = 3/2.
        return power.Sign < 0 && exponent.Denominator.IsEven
            ? throw new Ti30xException(Ti30xError.Domain)
            : Power(power, inverse);
    }

    /// <exception cref="Ti30xException">Domain for a value of 0 or less.</exception>
    private static Rational Ln(Rational value) => Logarithms.Natural(new Value(value, IsDecimal: true)).Number;

    private static Rational Power(Rational @base, Rational exponent) =>
        Powers.Power(new Value(@base, IsDecimal: true), new Value(exponent, IsDecimal: true)).Number;
}
