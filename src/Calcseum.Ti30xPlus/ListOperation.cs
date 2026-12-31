using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>The items of the menu OPS in their order (p. 47).</summary>
internal enum ListOperationKind
{
    SortUp,
    SortDown,
    Sequence,
    Sum,
}

/// <summary>
/// The pages that an item of OPS opens over the data editor (section OPS), and what they do with a list. A sort has one page;
/// a sequence has two, and a sum one before its result.
/// </summary>
internal sealed class ListOperation : SetupPages
{
    /// <summary>The fields of the second page of SEQUENCE FILL (p. 48).</summary>
    public const int Expression = 0;
    public const int Start = 1;
    public const int End = 2;
    public const int StepSize = 3;

    /// <summary>The length that a list can have, on the first page of SEQUENCE FILL and in the message List Dimension (p. 47, 64).</summary>
    public const string ListLengths = "1≤dim(list)≤50";

    private readonly ChoiceRow _list;

    /// <summary>EXPR opens empty, the others with 1 (own choice).</summary>
    private readonly ImmutableArray<FieldRow> _fields =
        [new("EXPR IN x:"), new("START x:", "1"), new("END x:", "1"), new("STEP SIZE:", "1")];

    public ListOperation(ListOperationKind kind)
    {
        Kind = kind;
        _list = ChoiceRow.OfLists(
            kind switch { ListOperationKind.Sequence => "FILL LIST:", ListOperationKind.Sum => "SUM LIST:", _ => "SORT LIST:" });
        Pages = kind switch
        {
            ListOperationKind.Sequence =>
                [[_list, new NextPageRow(ListLengths)], [.. _fields, new ActionRow("SEQUENCE FILL")]],
            ListOperationKind.Sum => [[_list, new ActionRow("CALC")]],
            _ => [[_list, new ActionRow("SORT")]],
        };
    }

    public ListOperationKind Kind { get; }

    public override string? Title => Kind switch
    {
        ListOperationKind.SortUp => "SORT SM-LG",
        ListOperationKind.SortDown => "SORT LG-SM",
        ListOperationKind.Sequence => IsOnFirstPage ? "SEQUENCE FILL" : null,
        _ => "SUM LIST",
    };

    public override string ResultName => "SUM OF LIST=";

    /// <summary>The list that is sorted, filled, or summed, counted from 0.</summary>
    public int List => _list.SetItem;

    /// <summary>The texts of the fields of a sequence.</summary>
    public IReadOnlyList<Row> Fields => [.. _fields.Select(row => row.Text)];

    protected override ImmutableArray<ImmutableArray<PageRow>> Pages { get; }

    /// <summary>
    /// The elements by their size, each in its exact form. Elements with the same 13 digits keep their order, also from large
    /// to small (own choice).
    /// </summary>
    public static IReadOnlyList<Ti30xResult> Sort(IReadOnlyList<Ti30xResult> list, bool isDescending)
    {
        var bySize = Comparer<Rational>.Create((left, right) => left.CompareTo(right));
        return [.. isDescending ? list.OrderByDescending(Digits, bySize) : list.OrderBy(Digits, bySize)];

        static Rational Digits(Ti30xResult element) => Ti30xNumber.FromRational(element.Answer.Number).ToRational();
    }

    /// <summary>The sum of a list by the rules of +, so that it stays exact where they allow it (own choice).</summary>
    /// <exception cref="Ti30xException">List Dimension for an empty list (p. 62 to 65), or Overflow.</exception>
    public static Ti30xResult Sum(IReadOnlyList<Ti30xResult> list)
    {
        if (list.Count == 0)
        {
            throw new Ti30xException(Ti30xError.ListDimension);
        }

        var total = Series.Evaluate(
            isProduct: false, Value.Exact(Rational.One), Value.Exact(Rational.FromInteger(list.Count)), _ => { },
            place => list[(int)place.Number.Numerator - 1].Answer);
        return Ti30xResult.Choose(total, mayBeFraction: true, converts: false);
    }

    /// <summary>
    /// The values of a sequence: EXPR for x = START + k × STEP up to END, in the order of the errors of the own choices. The
    /// terms of all elements count together.
    /// </summary>
    /// <param name="fields">EXPR, START, END, and STEP SIZE.</param>
    /// <param name="evaluate">Evaluates a field, for an element with the value of x and the count of the terms.</param>
    /// <exception cref="Ti30xException">
    /// Syntax in any field, what START, END, or STEP SIZE throws, Step size, List Dimension, or what the first element that
    /// fails throws.
    /// </exception>
    public static IReadOnlyList<Ti30xResult> Sequence(IReadOnlyList<Row> fields, Func<Row, Value?, TermCount?, Ti30xResult> evaluate)
    {
        CheckFields(fields);
        var start = evaluate(fields[Start], null, null).Answer;
        var end = evaluate(fields[End], null, null).Answer;
        var step = evaluate(fields[StepSize], null, null).Answer;
        if (step.Number.IsZero)
        {
            throw new Ti30xException(Ti30xError.StepSize);
        }

        var count = Count(start, end, step);
        var terms = new TermCount();
        var values = new List<Ti30xResult>(count);
        for (var k = 0; k < count; k++)
        {
            var x = Arithmetic.Add(start, Arithmetic.Multiply(Value.Exact(Rational.FromInteger(k)), step));
            values.Add(evaluate(fields[Expression], x, terms));
        }

        return values;
    }

    /// <summary>
    /// The number of elements, by the rules of − and ÷: multiples of π and roots are divided exactly, and a decimal step such
    /// as 0.3333333333333 reaches 1 (own choice).
    /// </summary>
    /// <exception cref="Ti30xException">List Dimension for none or more than 50.</exception>
    private static int Count(Value start, Value end, Value step)
    {
        Rational steps;
        try
        {
            steps = NumberFunctions.Floor(Arithmetic.Divide(Arithmetic.Subtract(end, start), step)).Number;
        }
        catch (Ti30xException exception) when (exception.Error == Ti30xError.Overflow)
        {
            throw new Ti30xException(Ti30xError.ListDimension);
        }

        return steps.Sign >= 0 && steps < Rational.FromInteger(DataEditor.LargestLength)
            ? (int)steps.Numerator + 1
            : throw new Ti30xException(Ti30xError.ListDimension);
    }
}
