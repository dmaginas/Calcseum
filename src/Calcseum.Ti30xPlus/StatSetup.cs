using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>A row of the setup screen: what is chosen, its items, and the one that is set, counted from 0.</summary>
/// <param name="Variable">x or y before the label, or nothing.</param>
internal sealed record SetupRow(string Variable, string Label, ImmutableArray<string> Items, int SetItem);

/// <summary>
/// The setup screen of 1-VAR STATS or 2-VAR STATS: the lists that are set, and the chosen place (p. 35 to 38). It knows no
/// keys and no dots. Each one opens with the default lists.
/// </summary>
internal sealed class StatSetup
{
    private static readonly ImmutableArray<string> Lists = ["L1", "L2", "L3"];
    private static readonly ImmutableArray<string> Frequencies = ["ONE", .. Lists];

    private readonly bool _hasTwoVariables;
    private readonly SetupRow[] _rows;

    public StatSetup(bool hasTwoVariables)
    {
        _hasTwoVariables = hasTwoVariables;
        var frequencies = new SetupRow("", "FREQ:", Frequencies, 0);
        _rows = hasTwoVariables
            ? [new("x", "DATA:", Lists, 0), new("y", "DATA:", Lists, 1), frequencies]
            : [new("", "DATA:", Lists, 0), frequencies];
        Item = _rows[0].SetItem;
    }

    public string Title => _hasTwoVariables ? "2-VAR STATS" : "1-VAR STATS";

    public IReadOnlyList<SetupRow> Rows => _rows;

    /// <summary>The chosen row, counted from 0; behind the last one stands CALC.</summary>
    public int Row { get; private set; }

    /// <summary>The chosen item of this row; 0 on CALC.</summary>
    public int Item { get; private set; }

    public bool IsOnCalc => Row == _rows.Length;

    /// <summary>The title of StatVars after the calculation: <c>1-Var:L1,1</c>, with 1 for ONE (p. 35, 38).</summary>
    public string ResultTitle =>
        $"{(_hasTwoVariables ? 2 : 1)}-Var:{string.Join(',', _rows.Select(row => row.Items[row.SetItem] is var item && item == "ONE" ? "1" : item))}";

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
        var frequencies = _rows[_hasTwoVariables ? 2 : 1].SetItem is > 0 and var item ? NumbersOf(item - 1) : null;
        return _hasTwoVariables
            ? Statistics.OfTwo(NumbersOf(_rows[0].SetItem), NumbersOf(_rows[1].SetItem), frequencies)
            : Statistics.OfOne(NumbersOf(_rows[0].SetItem), frequencies);

        // A root or a multiple of π counts with its 13 digits.
        List<Rational> NumbersOf(int list) => [.. lists[list].Select(element => element.Answer.Number)];
    }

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
