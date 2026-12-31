using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>A row of the table: its x, and the value of each column; null where a function has no value there, which is drawn as Error.</summary>
/// <param name="X">Null for an empty row of <c>x = ?</c>, which has no values.</param>
internal sealed record TableRow(Ti30xResult? X, ImmutableArray<Ti30xResult?> Values);

/// <summary>
/// The open table (section Function table): its rows, and the highlighted cell. It knows no keys and no dots. A row that was
/// calculated keeps its values and their forms while the table is open, so that a random number does not change either.
/// </summary>
internal sealed class FunctionTable
{
    /// <summary>The rows on the screen, and all rows of <c>x = ?</c> (p. 50).</summary>
    public const int RowsShown = 3;

    private static readonly TableRow Empty = new(null, []);

    private readonly Func<int, Value, TermCount, Ti30xResult?> _valueOf;

    /// <summary>The first x and the distance to the next one; null for <c>x = ?</c>.</summary>
    private readonly (Value Start, Value Step)? _auto;

    /// <summary>The calculated rows by their number k, which is below 0 above Start. An x outside of the range of the calculator gives null.</summary>
    private readonly Dictionary<int, TableRow?> _rows = [];

    /// <param name="columns">The functions of the columns, counted from 0.</param>
    /// <param name="valueOf">The value of a function at an x; null if it has none there. All cells of one key press get the same count of the terms.</param>
    /// <param name="auto">Start and Step of Auto; null for <c>x = ?</c>, whose rows are empty at first.</param>
    /// <exception cref="Ti30xException">Break.</exception>
    public FunctionTable(ImmutableArray<int> columns, Func<int, Value, TermCount, Ti30xResult?> valueOf, (Value Start, Value Step)? auto = null)
    {
        (Columns, _valueOf, _auto) = (columns, valueOf, auto);
        if (auto is not null)
        {
            CalculateShown(Top);
        }
    }

    public ImmutableArray<int> Columns { get; }

    /// <summary>The number of the first row shown.</summary>
    public int Top { get; private set; }

    /// <summary>The number of the highlighted row.</summary>
    public int Row { get; private set; }

    /// <summary>The highlighted column: 0 for x, then the functions.</summary>
    public int Column { get; private set; }

    /// <summary>An x is highlighted that the user can type.</summary>
    public bool CanType => _auto is null && Column == 0;

    /// <summary>The highlighted value or x; null for an empty cell and for Error.</summary>
    public Ti30xResult? Value => Column == 0 ? this[Row].X : IsEmpty(Row) ? null : this[Row].Values[Column - 1];

    /// <summary>A row on the screen; one whose x lies outside of the range is empty.</summary>
    public TableRow this[int row] => _rows.GetValueOrDefault(row) ?? Empty;

    /// <summary>The row has no x, and so no values.</summary>
    public bool IsEmpty(int row) => this[row].X is null;

    /// <exception cref="Ti30xException">Break, and then nothing has moved.</exception>
    public void MoveUp() => MoveTo(Row - 1);

    /// <exception cref="Ti30xException">Break, and then nothing has moved.</exception>
    public void MoveDown() => MoveTo(Row + 1);

    public void MoveLeft() => Column = Math.Max(Column - 1, 0);

    public void MoveRight() => Column = Math.Min(Column + 1, Columns.Length);

    /// <summary>Gives the highlighted row of <c>x = ?</c> an x and calculates its values.</summary>
    /// <exception cref="Ti30xException">Break, and then the row stays.</exception>
    public void Put(Ti30xResult x) => _rows[Row] = Calculate(x, new TermCount());

    /// <summary>Empties the highlighted row of <c>x = ?</c>.</summary>
    public void Delete() => _rows.Remove(Row);

    /// <summary>◂▸≈ changes the form of the highlighted value or x (p. 49); an empty cell and Error stay.</summary>
    /// <exception cref="Ti30xException">The value has no other form in the range of the calculator.</exception>
    public void Toggle()
    {
        if (Value is not { } value)
        {
            return;
        }

        var toggled = Ti30xResult.Toggle(value);
        var row = this[Row];
        _rows[Row] = Column == 0 ? row with { X = toggled } : row with { Values = row.Values.SetItem(Column - 1, toggled) };
    }

    /// <summary>With Auto, the rows have no end, except where x leaves the range (own choice).</summary>
    private void MoveTo(int row)
    {
        if (_auto is null)
        {
            Row = Math.Clamp(row, 0, RowsShown - 1);
            return;
        }

        var top = Math.Clamp(Top, row - RowsShown + 1, row);
        CalculateShown(top);
        if (!IsEmpty(row))
        {
            (Row, Top) = (row, top);
        }
    }

    /// <summary>Calculates the rows of Auto from this one on that are not known yet; after Break, none of them is kept.</summary>
    private void CalculateShown(int top)
    {
        var terms = new TermCount();
        var added = Enumerable.Range(top, RowsShown).Where(row => !_rows.ContainsKey(row))
            .Select(row => (Row: row, Values: XOf(row) is { } x ? Calculate(x, terms) : null)).ToList();
        foreach (var (row, values) in added)
        {
            _rows[row] = values;
        }
    }

    /// <summary>Start + k × Step by the rules of + and ×, so that an exact x stays exact (own choice).</summary>
    private Ti30xResult? XOf(int row)
    {
        var (start, step) = _auto!.Value;
        try
        {
            var x = Arithmetic.Add(start, Arithmetic.Multiply(Calcseum.Ti30xPlus.Value.Exact(Rational.FromInteger(row)), step));
            return Ti30xResult.Choose(x, mayBeFraction: true, converts: false);
        }
        catch (Ti30xException)
        {
            return null;
        }
    }

    private TableRow Calculate(Ti30xResult x, TermCount terms) => new(x, [.. Columns.Select(function => _valueOf(function, x.Answer, terms))]);
}
