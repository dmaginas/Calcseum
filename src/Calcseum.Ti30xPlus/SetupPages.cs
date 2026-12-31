using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>A row of a page of OPS or of DISTR, or of TABLE SETUP.</summary>
internal abstract class PageRow;

/// <summary>A row in which one of the items is set, for example that of the three lists.</summary>
/// <param name="setsAtOnce">◀ and ▶ set the item, as in <c>x: SINGLE LIST ALL</c> (p. 41); elsewhere, only enter does.</param>
internal sealed class ChoiceRow(string label, ImmutableArray<string> items, int setItem = 0, bool setsAtOnce = false) : PageRow
{
    public string Label { get; } = label;

    public ImmutableArray<string> Items { get; } = items;

    /// <summary>The item that is set, counted from 0.</summary>
    public int SetItem { get; set; } = setItem;

    public bool SetsAtOnce { get; } = setsAtOnce;

    /// <summary>The choice of L1, L2, or L3.</summary>
    public static ChoiceRow OfLists(string label, int setItem = 0) =>
        new(label, [.. Enumerable.Range(0, DataEditor.ListCount).Select(Symbol.OfList)], setItem);
}

/// <summary>A field for an expression, which is evaluated only when the pages calculate.</summary>
/// <param name="name">What stands before the text, with its colon or its equals sign.</param>
/// <param name="text">The default value, in symbols.</param>
internal sealed class FieldRow(string name, params string[] text) : PageRow
{
    public string Name { get; } = name;

    public Row Text { get; set; } = new([.. text.Select(symbol => new Symbol(symbol))]);
}

/// <summary>The last row of the first page of a sequence, which only goes on to the next page (p. 47).</summary>
internal sealed class NextPageRow(string text) : PageRow
{
    public string Text { get; } = text;
}

/// <summary>The line at the bottom that calculates or stores, for example CALC or DONE.</summary>
internal sealed class ActionRow(string label) : PageRow
{
    public string Label { get; } = label;
}

/// <summary>
/// What the pages of OPS and of DISTR and TABLE SETUP have in common (sections OPS, Distributions, and Function table): their rows, the chosen place, and the
/// page that shows a single result with STORE. It knows no keys and no dots. What the pages hold stays when another page is
/// shown.
/// </summary>
internal abstract class SetupPages
{
    private readonly ChoiceRow _store = new("STORE:", ["No", .. Symbol.Variables.Select(name => $"{name}")]);
    private readonly ImmutableArray<PageRow> _resultRows;
    private int _page;

    protected SetupPages()
    {
        _resultRows = [_store, new ActionRow("DONE")];
    }

    /// <summary>The inverted title of the shown page; null for a page without one.</summary>
    public abstract string? Title { get; }

    /// <summary>What stands before a single result.</summary>
    public abstract string ResultName { get; }

    /// <summary>The rows of all pages before a result is shown; which ones there are can depend on what is set.</summary>
    protected abstract ImmutableArray<ImmutableArray<PageRow>> Pages { get; }

    /// <summary>The first page is shown, and no result.</summary>
    protected bool IsOnFirstPage => _page == 0 && Result is null;

    /// <summary>The single result, once it was calculated: the page with STORE is shown then.</summary>
    public Ti30xResult? Result { get; private set; }

    /// <summary>The rows of the shown page.</summary>
    public ImmutableArray<PageRow> Rows => Result is null ? Pages[_page] : _resultRows;

    public bool HasNextPage => Result is null && _page < Pages.Length - 1;

    /// <summary>The chosen row of the shown page, counted from 0.</summary>
    public int Row { get; private set; }

    /// <summary>The chosen item, in a row of items; else 0.</summary>
    public int Item { get; private set; }

    /// <summary>The chosen field; null if none is chosen.</summary>
    public FieldRow? Field => Rows[Row] as FieldRow;

    private ChoiceRow? Choice => Rows[Row] as ChoiceRow;

    public bool IsOnItems => Choice is not null;

    /// <summary>The row that only goes on to the next page is chosen.</summary>
    public bool IsBeforeFields => Rows[Row] is NextPageRow;

    /// <summary>The line that calculates or stores is chosen.</summary>
    public bool IsOnAction => Rows[Row] is ActionRow;

    /// <summary>The variable that STORE is set to; null for No.</summary>
    public Symbol? Target => _store.SetItem > 0 ? new Symbol(_store.Items[_store.SetItem]) : null;

    /// <summary>Chooses the first row, as when the page was opened first.</summary>
    public void MoveToStart() => MoveTo(0);

    public void MoveLeft() => MoveToItem(Item - 1);

    public void MoveRight() => MoveToItem(Item + 1);

    /// <summary>▲ goes from the first row to the last one of the page before; on the first page it stays (own choice).</summary>
    public void MoveUp()
    {
        if (Row > 0)
        {
            MoveTo(Row - 1);
        }
        else if (_page > 0 && Result is null)
        {
            _page--;
            MoveTo(Rows.Length - 1);
        }
    }

    /// <summary>▼ goes on without setting, from the last row to the next page (own choice).</summary>
    public void MoveDown()
    {
        if (Row < Rows.Length - 1)
        {
            MoveTo(Row + 1);
        }
        else if (HasNextPage)
        {
            _page++;
            MoveTo(0);
        }
    }

    /// <summary>enter on an item sets it and goes on.</summary>
    public void Set()
    {
        Choice?.SetItem = Item;
        MoveDown();
    }

    /// <summary>Shows a single result with STORE on No (p. 41, 48).</summary>
    public void ShowResult(Ti30xResult result)
    {
        Result = result;
        MoveTo(0);
    }

    /// <summary>Checks all fields before one is evaluated: an empty one, one with →, or a wrong one gives Syntax (own choice).</summary>
    /// <exception cref="Ti30xException">Syntax.</exception>
    protected static void CheckFields(IEnumerable<Row> fields)
    {
        foreach (var field in fields)
        {
            if (field.Descendants().Any(item => item is Symbol { Text: Symbol.Store }))
            {
                throw new Ti30xException(Ti30xError.Syntax);
            }

            Evaluator.CheckSyntax(field);
        }
    }

    private void MoveToItem(int item)
    {
        if (Choice is { } choice)
        {
            Item = Math.Clamp(item, 0, choice.Items.Length - 1);
            if (choice.SetsAtOnce)
            {
                choice.SetItem = Item;
            }
        }
    }

    /// <summary>A row of items is entered on its set item.</summary>
    private void MoveTo(int row)
    {
        Row = row;
        Item = Choice?.SetItem ?? 0;
    }
}
