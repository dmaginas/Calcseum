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
/// The page that an item of OPS opens over the data editor (section OPS): what is set, what is chosen, and the texts of the
/// fields of a sequence. It knows no keys and no dots. A sort has one page; a sequence and a sum have two.
/// </summary>
internal sealed class ListOperation(ListOperationKind kind)
{
    /// <summary>The fields of the second page of SEQUENCE FILL (p. 48).</summary>
    public const int Expression = 0;
    public const int Start = 1;
    public const int End = 2;
    public const int StepSize = 3;

    public static readonly ImmutableArray<string> FieldNames = ["EXPR IN x", "START x", "END x", "STEP SIZE"];

    /// <summary>EXPR opens empty, the others with 1 (own choice).</summary>
    private readonly Row[] _fields = [new(), .. Enumerable.Range(0, FieldNames.Length - 1).Select(_ => new Row(new Symbol("1")))];

    public ListOperationKind Kind { get; } = kind;

    public string Title => Kind switch
    {
        ListOperationKind.SortUp => "SORT SM-LG",
        ListOperationKind.SortDown => "SORT LG-SM",
        ListOperationKind.Sequence => "SEQUENCE FILL",
        _ => "SUM LIST",
    };

    /// <summary>The second page: the fields of a sequence, or the sum with STORE.</summary>
    public bool IsSecondPage { get; private set; }

    /// <summary>The row with items: the three lists, or STORE below a sum. Each page opens with L1 and No (own choice).</summary>
    public SetupRow Choice { get; private set; } = new(
        "",
        kind switch { ListOperationKind.Sequence => "FILL LIST:", ListOperationKind.Sum => "SUM LIST:", _ => "SORT LIST:" },
        [.. Enumerable.Range(0, DataEditor.ListCount).Select(Symbol.OfList)],
        0);

    /// <summary>The list that is sorted, filled, or summed, counted from 0.</summary>
    public int List { get; private set; }

    /// <summary>The sum, on its second page.</summary>
    public Ti30xResult? Total { get; private set; }

    /// <summary>
    /// The chosen row, counted from 0: on a page with items, 0 is their row and 1 the line below, which calculates or goes on
    /// to the next page; on the second page of a sequence, the fields and then SEQUENCE FILL.
    /// </summary>
    public int Row { get; private set; }

    /// <summary>The chosen item in the row of the items.</summary>
    public int Item { get; private set; }

    public IReadOnlyList<Row> Fields => _fields;

    /// <summary>The second page of a sequence, which has fields and no items.</summary>
    public bool HasFields => IsSecondPage && Kind == ListOperationKind.Sequence;

    /// <summary>The chosen field of a sequence; null if none is chosen.</summary>
    public int? Field => HasFields && Row < _fields.Length ? Row : null;

    /// <summary>The row of the items is chosen.</summary>
    public bool IsOnItems => !HasFields && Row == 0;

    /// <summary>The last row of the first page of a sequence is chosen: the next step goes to the fields (p. 47).</summary>
    public bool IsBeforeFields => Kind == ListOperationKind.Sequence && !IsSecondPage && Row == 1;

    /// <summary>The line that calculates or stores is chosen: SORT, CALC, SEQUENCE FILL, or DONE.</summary>
    public bool IsOnAction => !IsOnItems && !IsBeforeFields && Field is null;

    public void MoveLeft() => Item = IsOnItems ? Math.Max(Item - 1, 0) : 0;

    public void MoveRight() => Item = IsOnItems ? Math.Min(Item + 1, Choice.Items.Length - 1) : 0;

    /// <summary>▲ on the first row stays, but from EXPR it goes back to the first page (own choice).</summary>
    public void MoveUp()
    {
        if (Row > 0)
        {
            MoveTo(Row - 1);
        }
        else if (HasFields)
        {
            IsSecondPage = false;
            MoveTo(1);
        }
    }

    /// <summary>▼ goes on without setting, from the first page of a sequence to EXPR (own choice).</summary>
    public void MoveDown()
    {
        if (IsBeforeFields)
        {
            IsSecondPage = true;
            MoveTo(Expression);
        }
        else if (!IsOnAction)
        {
            MoveTo(Row + 1);
        }
    }

    /// <summary>enter on an item sets it and goes on.</summary>
    public void Set()
    {
        Choice = Choice with { SetItem = Item };
        if (!IsSecondPage)
        {
            List = Item;
        }

        MoveDown();
    }

    public void SetField(int field, Row text) => _fields[field] = text;

    /// <summary>The second page of SUM LIST: the sum, and STORE with No and the eight variables (p. 41, 48).</summary>
    public void ShowTotal(Ti30xResult total)
    {
        Total = total;
        Choice = new SetupRow("", "STORE:", ["No", .. Symbol.Variables.Select(name => $"{name}")], 0);
        IsSecondPage = true;
        MoveTo(0);
    }

    /// <summary>The variable that STORE is set to; null for No.</summary>
    public Symbol? Target => Total is not null && Choice.SetItem > 0 ? new Symbol(Choice.Items[Choice.SetItem]) : null;

    private void MoveTo(int row)
    {
        Row = row;
        Item = IsOnItems ? Choice.SetItem : 0;
    }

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
        foreach (var field in fields)
        {
            if (field.Descendants().Any(item => item is Symbol { Text: Symbol.Store }))
            {
                throw new Ti30xException(Ti30xError.Syntax);
            }

            Evaluator.CheckSyntax(field);
        }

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
