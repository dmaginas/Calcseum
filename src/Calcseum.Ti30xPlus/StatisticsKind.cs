using System.Collections.Immutable;
using System.Text.RegularExpressions;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// One of the calculations of STAT-REG with a sample of it: its values have the names and the order of every other one, so that kept
/// numbers find their places again.
/// </summary>
internal sealed class StatisticsKind
{
    private readonly Regex _title;
    private readonly bool _canMissLine;

    private StatisticsKind(string title, int lists, Statistics sample, bool canMissLine = false)
    {
        // The lists and then the frequencies, 1 for ONE, as the setup screen writes them.
        _title = new Regex($@"\A{Regex.Escape(title)}:{string.Concat(Enumerable.Repeat("L[1-3],", lists))}(1|L[1-3])\z", RegexOptions.CultureInvariant);
        (Sample, _canMissLine) = (sample, canMissLine);
    }

    public static ImmutableArray<StatisticsKind> All { get; } = CreateAll();

    public Statistics Sample { get; }

    public bool HasTitle(string title) => _title.IsMatch(title);

    /// <summary>
    /// The value may have no number: the functions never have one, S has none for a single value, and a correlation none for
    /// equal values. Only 2-VAR STATS can have no line.
    /// </summary>
    public bool CanMiss(StatValue value) =>
        value.IsFunction || value.Name is "Sx" or "Sy" || Regression.IsCorrelation(value.Name)
        || (_canMissLine && Regression.Linear.Coefficients.Contains(value.Name));

    private static ImmutableArray<StatisticsKind> CreateAll()
    {
        // Points that determine every equation.
        Rational[] x = [.. Enumerable.Range(1, 5).Select(number => Rational.FromInteger(number))];
        Rational[] y = [.. new[] { 2, 3, 7, 5, 11 }.Select(number => Rational.FromInteger(number))];
        return
        [
            new("1-Var", 1, Statistics.OfOne(x)),
            new("2-Var", 2, Statistics.OfTwo(x, y), canMissLine: true),
            .. Regression.All.Select(regression => new StatisticsKind(regression.Title, 2, Statistics.OfRegression(regression, x, y))),
        ];
    }
}
