using System.Collections.Immutable;
using System.Numerics;

namespace Calcseum.Ti30xPlus;

/// <summary>The items of the tab DISTR in their order (p. 32).</summary>
internal enum DistributionKind
{
    NormalPdf,
    NormalCdf,
    InverseNormal,
    BinomialPdf,
    BinomialCdf,
    PoissonPdf,
    PoissonCdf,
}

/// <summary>
/// The pages that an item of DISTR opens over the home screen (section Distributions; own choice Pages), and what CALC
/// calculates from them.
/// </summary>
internal sealed class DistributionSetup : SetupPages
{
    /// <summary>The names of the functions, which are the items of the tab and the titles of the pages.</summary>
    public static readonly ImmutableArray<string> Names =
        ["Normalpdf", "Normalcdf", "invNormal", "Binomialpdf", "Binomialcdf", "Poissonpdf", "Poissoncdf"];

    /// <summary>The items of the row x:, counted from 0.</summary>
    private const int List = 1;
    private const int All = 2;

    private readonly DistributionKind _kind;

    /// <summary>x: SINGLE, LIST, and for a binomial distribution ALL (p. 33).</summary>
    private readonly ChoiceRow _range;

    /// <summary>The fields with the default values of p. 32 and 33; the others open empty (own choice).</summary>
    private readonly FieldRow _x = new("x=");
    private readonly FieldRow _mean;
    private readonly FieldRow _deviation = new("sigma=", "1");
    private readonly FieldRow _lower = new("LOWERbnd=", Symbol.Negative, "1", Symbol.Exponent, "9", "9");
    private readonly FieldRow _upper = new("UPPERbnd=", "1", Symbol.Exponent, "9", "9");
    private readonly FieldRow _area = new("area=", "1");
    private readonly FieldRow _trials = new("TRIALS=n=");
    private readonly FieldRow _success = new("p(SUCCESS)=");

    private readonly ChoiceRow _source = ChoiceRow.OfLists("xLIST:");
    private readonly ChoiceRow _target = ChoiceRow.OfLists("SAVE TO:", 1);
    private readonly ActionRow _calculate = new("CALC");

    public DistributionSetup(DistributionKind kind)
    {
        _kind = kind;
        _mean = new("mu=", IsPoisson ? "1" : "0");
        _range = new("x:", IsBinomial ? ["SINGLE", "LIST", "ALL"] : ["SINGLE", "LIST"], setsAtOnce: true);
    }

    /// <summary>From the second page on, the chosen SINGLE, LIST, or ALL stands behind the name (p. 41).</summary>
    public override string Title =>
        IsNormal || IsOnFirstPage ? Names[(int)_kind] : $"{Names[(int)_kind]} {_range.Items[_range.SetItem]}";

    public override string ResultName => "VALUE=";

    /// <summary>The list that LIST and ALL fill, counted from 0; null for a single value.</summary>
    public int? TargetList => _range.SetItem > 0 ? _target.SetItem : null;

    private bool IsBinomial => _kind is DistributionKind.BinomialPdf or DistributionKind.BinomialCdf;

    private bool IsPoisson => _kind is DistributionKind.PoissonPdf or DistributionKind.PoissonCdf;

    private bool IsNormal => !IsBinomial && !IsPoisson;

    private bool IsCumulative => _kind is DistributionKind.BinomialCdf or DistributionKind.PoissonCdf;

    protected override ImmutableArray<ImmutableArray<PageRow>> Pages => _kind switch
    {
        DistributionKind.NormalPdf => [[_x, _mean, _deviation, _calculate]],
        DistributionKind.NormalCdf => [[_mean, _deviation], [_lower, _upper, _calculate]],
        DistributionKind.InverseNormal => [[_area, _mean, _deviation, _calculate]],
        _ =>
        [
            [_range],
            IsBinomial ? [_trials, _success] : [_mean],
            _range.SetItem switch
            {
                List => [_source, _target, _calculate],
                All => [_target, _calculate],
                _ => [_x, _calculate],
            },
        ],
    };

    /// <summary>
    /// The value, or those of a list, in the order of the errors of the own choices: Syntax in any field, other errors of the
    /// fields, their conditions in the order of the pages, Break, List Dimension, and then a wrong x in the list.
    /// </summary>
    /// <param name="lists">L1, L2, and L3.</param>
    /// <param name="evaluate">Evaluates a field.</param>
    /// <exception cref="Ti30xException">One of these errors, or Overflow.</exception>
    public IReadOnlyList<Ti30xResult> Calculate(
        IReadOnlyList<IReadOnlyList<Ti30xResult>> lists, Func<Row, Ti30xResult> evaluate)
    {
        FieldRow[] fields = [.. Pages.SelectMany(page => page).OfType<FieldRow>()];
        CheckFields(fields.Select(field => field.Text));
        var values = fields.ToDictionary(field => field, field => evaluate(field.Text).Answer);
        IReadOnlyList<Rational> results = _kind switch
        {
            DistributionKind.NormalPdf => [Distributions.NormalDensity(Number(_x), Number(_mean), Deviation())],
            DistributionKind.NormalCdf => [NormalProbability()],
            DistributionKind.InverseNormal => [NormalInverse()],
            _ when IsBinomial => Binomial(),
            _ => Poisson(),
        };

        // Rounded only here, once, and always a decimal number.
        return [.. results.Select(result => Ti30xResult.Choose(Value.Decimal(result), mayBeFraction: false, converts: false))];

        // An exact root or multiple of π has far more than 13 digits.
        Rational Number(FieldRow field) => Trigonometry.Approximate(values[field]);

        Rational Deviation() => Number(_deviation) is { Sign: > 0 } deviation ? deviation : throw new Ti30xException(Ti30xError.Deviation);

        Rational NormalProbability()
        {
            var deviation = Deviation();
            var (lower, upper) = (Number(_lower), Number(_upper));
            return lower <= upper
                ? Distributions.NormalProbability(lower, upper, Number(_mean), deviation)
                : throw new Ti30xException(Ti30xError.Bounds);
        }

        Rational NormalInverse()
        {
            var area = Probability(_area, Ti30xError.Area);
            return Distributions.NormalInverse(area, Number(_mean), Deviation());
        }

        Rational Probability(FieldRow field, Ti30xError error) =>
            Number(field) is var value && value.Sign >= 0 && value <= Rational.One ? value : throw new Ti30xException(error);

        IReadOnlyList<Rational> Binomial()
        {
            var trials = Natural(values[_trials]);
            if (_range.SetItem == All && trials >= DataEditor.LargestLength)
            {
                throw new Ti30xException(Ti30xError.Trials);
            }

            var success = Probability(_success, Ti30xError.Probability);
            var single = SingleX();
            CheckCount(trials);
            return Distributions.Binomial(
                IsCumulative, (int)trials, success,
                _range.SetItem == All ? [.. Enumerable.Range(0, (int)trials + 1).Select(x => new BigInteger(x))] : single ?? ListOfX());
        }

        IReadOnlyList<Rational> Poisson()
        {
            var mean = Number(_mean) is { Sign: > 0 } value ? value : throw new Ti30xException(Ti30xError.Mean);
            var events = SingleX() ?? ListOfX();
            CheckCount(events.Max());
            return Distributions.Poisson(IsCumulative, mean, events);
        }

        // Null without a field for x.
        IReadOnlyList<BigInteger>? SingleX() => values.TryGetValue(_x, out var x) ? [Natural(x)] : null;

        IReadOnlyList<BigInteger> ListOfX() => lists[_source.SetItem] is { Count: > 0 } list
            ? [.. list.Select(element => Natural(element.Answer))]
            : throw new Ti30xException(Ti30xError.ListDimension);
    }

    /// <exception cref="Ti30xException">Break: the calculation would take too long (own choice).</exception>
    private static void CheckCount(BigInteger count)
    {
        if (count > Distributions.Most)
        {
            throw new Ti30xException(Ti30xError.Break);
        }
    }

    private static BigInteger Natural(Value value) =>
        NumberFunctions.WholeOf(value) is { Sign: >= 0 } whole ? whole : throw new Ti30xException(Ti30xError.WholeNumber);
}
