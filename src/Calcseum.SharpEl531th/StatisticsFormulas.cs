namespace Calcseum.SharpEl531th;

/// <summary>
/// The formulas [15] of the manual. In EXP, LOG, PWR, and INV, the data are converted first, so that the regression is a
/// line. All values are exact fractions until the end; only roots, ln, and eˣ leave them, with far more than 14 digits.
/// </summary>
internal sealed class StatisticsFormulas
{
    private static readonly Fraction Zero = Fraction.Create(0, 1);
    private static readonly Fraction Two = Fraction.Create(2, 1);

    private readonly StatisticsMode _mode;
    private readonly List<(Fraction X, Fraction Y, Fraction Frequency)> _data;

    public StatisticsFormulas(
        StatisticsMode mode, IEnumerable<(El531thNumber X, El531thNumber Y, El531thNumber Frequency)> data)
    {
        _mode = mode;
        _data = data.Select(set => (
            Fraction.FromNumber(ConvertX(set.X)), Fraction.FromNumber(ConvertY(set.Y)), Fraction.FromNumber(set.Frequency)))
            .ToList();
    }

    public El531thNumber Calculate(StatisticsValue value) => value switch
    {
        StatisticsValue.Count => Sum(0, 0).Number,
        StatisticsValue.MeanX => (Sum(1, 0) / Sum(0, 0)).Number,
        StatisticsValue.SampleDeviationX => CalculateDeviation(Sum(1, 0), Sum(2, 0), isSample: true),
        StatisticsValue.PopulationDeviationX => CalculateDeviation(Sum(1, 0), Sum(2, 0), isSample: false),
        StatisticsValue.SumX => Sum(1, 0).Number,
        StatisticsValue.SumXSquared => Sum(2, 0).Number,
        StatisticsValue.MeanY => (Sum(0, 1) / Sum(0, 0)).Number,
        StatisticsValue.SampleDeviationY => CalculateDeviation(Sum(0, 1), Sum(0, 2), isSample: true),
        StatisticsValue.PopulationDeviationY => CalculateDeviation(Sum(0, 1), Sum(0, 2), isSample: false),
        StatisticsValue.SumY => Sum(0, 1).Number,
        StatisticsValue.SumYSquared => Sum(0, 2).Number,
        StatisticsValue.SumXY => Sum(1, 1).Number,
        StatisticsValue.Correlation => CalculateCorrelation(),
        StatisticsValue.CoefficientA when _mode is StatisticsMode.Exponential or StatisticsMode.Power =>
            El531thFunctions.Exponential(FindCoefficients().A),
        StatisticsValue.CoefficientA => FindCoefficients().A.Number,
        StatisticsValue.CoefficientB => FindCoefficients().B.Number,
        StatisticsValue.CoefficientC => FindCoefficients().C.Number,
        _ => throw new InvalidOperationException($"Unknown value {value}."),
    };

    public El531thNumber EstimateY(El531thNumber x)
    {
        var (a, b, c) = FindCoefficients();
        var exact = Fraction.FromNumber(x);
        var converted = _mode switch
        {
            StatisticsMode.Logarithmic or StatisticsMode.Power => El531thFunctions.ExactLogarithm(x),
            StatisticsMode.Inverse => Fraction.Create(1, 1) / exact,
            _ => exact,
        };
        var y = a + (b * converted) + (c * converted * converted);
        return _mode is StatisticsMode.Exponential or StatisticsMode.Power ? El531thFunctions.Exponential(y) : y.Number;
    }

    public (El531thNumber First, El531thNumber? Second) EstimateX(El531thNumber y)
    {
        var (a, b, c) = FindCoefficients();
        var converted = _mode is StatisticsMode.Exponential or StatisticsMode.Power
            ? El531thFunctions.ExactLogarithm(y)
            : Fraction.FromNumber(y);
        if (!c.Numerator.IsZero)
        {
            return SolveParabola(a - converted, b, c);
        }

        var x = (converted - a) / b;
        return (_mode switch
        {
            StatisticsMode.Logarithmic or StatisticsMode.Power => El531thFunctions.Exponential(x),
            StatisticsMode.Inverse => (Fraction.Create(1, 1) / x).Number,
            _ => x.Number,
        }, null);
    }

    /// <summary>The zeros of a + bx + cx². The first one has the root with a plus sign.</summary>
    private static (El531thNumber First, El531thNumber? Second) SolveParabola(Fraction a, Fraction b, Fraction c)
    {
        var root = El531thFunctions.SquareRoot((b * b) - (Fraction.Create(4, 1) * a * c));
        if (root.Numerator.IsZero)
        {
            return ((-b / (Two * c)).Number, null);
        }

        // In one of the two sums, −b and the root can almost cancel each other. This zero follows from the other one,
        // because their product is a ÷ c.
        var isPlusExact = b.Numerator.Sign <= 0;
        var sum = isPlusExact ? root - b : -b - root;
        var (exact, other) = ((sum / (Two * c)).Number, (Two * a / sum).Number);
        return isPlusExact ? (exact, other) : (other, exact);
    }

    private El531thNumber ConvertX(El531thNumber x) => _mode switch
    {
        StatisticsMode.Logarithmic or StatisticsMode.Power => El531thFunctions.NaturalLogarithm(x),
        StatisticsMode.Inverse => El531thFunctions.Reciprocal(x),
        _ => x,
    };

    private El531thNumber ConvertY(El531thNumber y) => _mode is StatisticsMode.Exponential or StatisticsMode.Power
        ? El531thFunctions.NaturalLogarithm(y)
        : y;

    /// <summary>The sum of x^powerOfX · y^powerOfY over all data; n if both are 0.</summary>
    /// <exception cref="OverflowException">The sum is 10^100 or more.</exception>
    private Fraction Sum(int powerOfX, int powerOfY)
    {
        var sum = Zero;
        foreach (var (x, y, frequency) in _data)
        {
            var product = frequency;
            for (var i = 0; i < powerOfX; i++)
            {
                product *= x;
            }

            for (var i = 0; i < powerOfY; i++)
            {
                product *= y;
            }

            sum += product;
        }

        _ = sum.Number; // Only for its limit.
        return sum;
    }

    /// <summary>√((Σx² − n·x̄²) ÷ (n − 1)) or ÷ n, multiplied by n so that x̄ is not needed.</summary>
    private El531thNumber CalculateDeviation(Fraction sum, Fraction sumOfSquares, bool isSample)
    {
        var n = Sum(0, 0);
        var divisor = isSample ? n - Fraction.Create(1, 1) : n;
        return El531thFunctions.SquareRoot(((n * sumOfSquares) - (sum * sum)) / (n * divisor)).Number;
    }

    private El531thNumber CalculateCorrelation()
    {
        var (n, x, y) = (Sum(0, 0), Sum(1, 0), Sum(0, 1));
        var product = (n * Sum(1, 1)) - (x * y);
        var squares = ((n * Sum(2, 0)) - (x * x)) * ((n * Sum(0, 2)) - (y * y));
        var root = El531thFunctions.SquareRoot(product * product / squares).Number;
        return product.Numerator.Sign < 0 ? -root : root;
    }

    /// <summary>The coefficients for the converted data: in EXP and PWR, A is ln a. C is 0 except in QUAD.</summary>
    private (Fraction A, Fraction B, Fraction C) FindCoefficients()
    {
        var (n, x, xx, y, xy) = (Sum(0, 0), Sum(1, 0), Sum(2, 0), Sum(0, 1), Sum(1, 1));
        if (_mode != StatisticsMode.Quadratic)
        {
            var slope = ((n * xy) - (x * y)) / ((n * xx) - (x * x));
            return ((y - (slope * x)) / n, slope, Zero);
        }

        // Cramer's rule for the normal equations. The determinant is 0 without three different x.
        var (xxx, xxxx, xxy) = (Sum(3, 0), Sum(4, 0), Sum(2, 1));
        var (first, second, third) = ((xx * xxxx) - (xxx * xxx), (x * xxxx) - (xx * xxx), (x * xxx) - (xx * xx));
        var determinant = (n * first) - (x * second) + (xx * third);
        return (
            ((y * first) - (xy * second) + (xxy * third)) / determinant,
            ((xy * ((n * xxxx) - (xx * xx))) - (y * second) - (xxy * ((n * xxx) - (x * xx)))) / determinant,
            ((y * third) - (xy * ((n * xxx) - (x * xx))) + (xxy * ((n * xx) - (x * x)))) / determinant);
    }
}
