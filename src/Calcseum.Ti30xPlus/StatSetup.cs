using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>A row of the setup screen: what is chosen, its items, and the one that is set, counted from 0.</summary>
/// <param name="Variable">x or y before the label, or nothing.</param>
internal sealed record SetupRow(string Variable, string Label, ImmutableArray<string> Items, int SetItem);

/// <summary>
/// The setup screen of 1-VAR STATS, of 2-VAR STATS, or of a regression: the lists that are set, and the chosen place (p. 35 to 40). It knows no
/// keys and no dots. Each one opens with the default lists.
/// </summary>
internal sealed class StatSetup
{
    private static readonly ImmutableArray<string> Lists = ["L1", "L2", "L3"];
    private static readonly ImmutableArray<string> Frequencies = ["ONE", .. Lists];

    /// <summary>Where the equation of a regression goes (p. 30, 40).</summary>
    private static readonly ImmutableArray<string> Functions = ["NO", "f(x)", "g(x)"];

    private readonly bool _hasTwoVariables;
    private readonly Regression? _regression;

    /// <summary>The rows of the lists, FREQ last; behind them, a regression has RegEQ→.</summary>
    private readonly int _listRows;
    private readonly SetupRow[] _rows;

    /// <summary>The setup screen of a regression (p. 39, 40).</summary>
    public StatSetup(Regression regression)
        : this(hasTwoVariables: true)
    {
        _regression = regression;
        _rows = [.. _rows, new("", "RegEQ→:", Functions, 0)];
    }

    public StatSetup(bool hasTwoVariables)
    {
        _hasTwoVariables = hasTwoVariables;
        var frequencies = new SetupRow("", "FREQ:", Frequencies, 0);
        _rows = hasTwoVariables
            ? [new("x", "DATA:", Lists, 0), new("y", "DATA:", Lists, 1), frequencies]
            : [new("", "DATA:", Lists, 0), frequencies];
        _listRows = _rows.Length;
        Item = _rows[0].SetItem;
    }

    /// <summary>Null for a regression, whose screen has no room for a title.</summary>
    public string? Title => _regression is not null ? null : _hasTwoVariables ? "2-VAR STATS" : "1-VAR STATS";

    /// <summary>The equation of a regression, which stands beside CALC (p. 39, 40); else null.</summary>
    public string? Equation => _regression?.Equation;

    public IReadOnlyList<SetupRow> Rows => _rows;

    /// <summary>The chosen row, counted from 0; behind the last one stands CALC.</summary>
    public int Row { get; private set; }

    /// <summary>The chosen item of this row; 0 on CALC.</summary>
    public int Item { get; private set; }

    public bool IsOnCalc => Row == _rows.Length;

    /// <summary>The function that RegEQ→ names, counted from 0; null for NO and without a regression.</summary>
    public int? Target => _regression is not null && _rows[^1].SetItem is > 0 and var item ? item - 1 : null;

    /// <summary>The title of StatVars after the calculation: <c>1-Var:L1,1</c> or <c>ab^x:L1,L2,1</c>, with 1 for ONE (p. 35, 38, 40).</summary>
    public string ResultTitle =>
        $"{_regression?.Title ?? (_hasTwoVariables ? "2-Var" : "1-Var")}:{string.Join(',', _rows.Take(_listRows).Select(row => row.Items[row.SetItem] is var item && item == "ONE" ? "1" : item))}";

    public void MoveLeft() => Item = Math.Max(Item - 1, 0);

    public void MoveRight() => Item = IsOnCalc ? 0 : Math.Min(Item + 1, _rows[Row].Items.Length - 1);

    public void MoveUp() => MoveTo(Row - 1);

    public void MoveDown() => MoveTo(Row + 1);

    /// <summary>enter on an item sets it and goes to the next row (p. 37).</summary>
    public void Set()
    {
        _rows[Row] = _rows[Row] with { SetItem = Item };
        MoveDown();
    }

    /// <summary>The statistics of the lists that are set.</summary>
    /// <param name="lists">L1, L2, and L3.</param>
    /// <exception cref="Ti30xException">The lists cannot be calculated.</exception>
    public Statistics Calculate(IReadOnlyList<IReadOnlyList<Ti30xResult>> lists)
    {
        var frequencies = _rows[_listRows - 1].SetItem is > 0 and var item ? NumbersOf(item - 1) : null;
        var first = NumbersOf(_rows[0].SetItem);
        return (_regression, _hasTwoVariables) switch
        {
            ({ } regression, _) => Statistics.OfRegression(regression, first, NumbersOf(_rows[1].SetItem), frequencies),
            (null, true) => Statistics.OfTwo(first, NumbersOf(_rows[1].SetItem), frequencies),
            _ => Statistics.OfOne(first, frequencies),
        };

        // A root or a multiple of π counts with its 13 digits.
        List<Rational> NumbersOf(int list) => [.. lists[list].Select(element => element.Answer.Number)];
    }

    /// <summary>The equation of the regression with the coefficients of its values, for the function of RegEQ→.</summary>
    public Row Write(Statistics statistics) =>
        _regression!.Write([.. _regression.Coefficients.Select(name => Statistics.ValueOf(statistics, name).Number)]);

    /// <summary>A row is entered on its set item; a step out of the rows stays where it is (own choice).</summary>
    private void MoveTo(int row)
    {
        if (row >= 0 && row <= _rows.Length)
        {
            Row = row;
            Item = IsOnCalc ? 0 : _rows[row].SetItem;
        }
    }
}
