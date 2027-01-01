using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The three lists of the data editor with the highlighted cell and the rows shown (section Data editor). It knows no keys
/// and no screen. The cell behind the last element of a list can be highlighted too; it has no value. A list can have a
/// formula of other lists (section List formulas): every change of a list goes through <see cref="Follow"/>, which calculates
/// the lists that depend on it again.
/// </summary>
/// <param name="calculate">
/// Calculates all values of a formula from <see cref="Lists"/> and stores the last one into the variable behind →, or throws
/// a <see cref="Ti30xException"/> before anything has changed.
/// </param>
internal sealed class DataEditor(Func<ListFormula, IReadOnlyList<Ti30xResult>> calculate)
{
    /// <summary>L1, L2, and L3 (p. 45).</summary>
    public const int ListCount = 3;

    /// <summary>The elements that a list holds at most (p. 45).</summary>
    public const int LargestLength = 50;

    /// <summary>The rows of the lists that are visible at once (p. 35).</summary>
    public const int RowsShown = 4;

    private readonly List<Ti30xResult>[] _lists = [.. Enumerable.Range(0, ListCount).Select(_ => new List<Ti30xResult>())];

    private readonly ListFormula?[] _formulas = new ListFormula?[ListCount];

    /// <summary>The elements of L1, L2, and L3, each with its exact form; the modes come in when they are shown.</summary>
    public IReadOnlyList<IReadOnlyList<Ti30xResult>> Lists => _lists;

    /// <summary>The list of the highlighted cell, counted from 0.</summary>
    public int List { get; private set; }

    /// <summary>The place of the highlighted cell in its list, counted from 0.</summary>
    public int Place { get; private set; }

    /// <summary>The first row shown, counted from 0; it moves only as far as the highlighted cell needs (own choice).</summary>
    public int Top { get; private set; }

    /// <summary>The value of the highlighted cell; null on the dashes.</summary>
    public Ti30xResult? Value => Place < _lists[List].Count ? _lists[List][Place] : null;

    /// <summary>The formula of the list of the highlighted cell; null without one.</summary>
    public ListFormula? Formula => FormulaOf(List);

    /// <summary>The formula of a list, counted from 0; null without one.</summary>
    public ListFormula? FormulaOf(int list) => _formulas[list];

    /// <summary>The list of the highlighted cell has a formula, so that its elements can be neither typed nor deleted (p. 46).</summary>
    public bool IsProtected => Formula is not null;

    /// <summary>The cell behind the last element, or the last element of a full list.</summary>
    private int LastPlace => Math.Min(_lists[List].Count, LargestLength - 1);

    public void MoveUp() => MoveTo(List, Place - 1);

    public void MoveDown() => MoveTo(List, Place + 1);

    /// <summary>To the same row of the list at the left, at most to its dashes (p. 36; own choice).</summary>
    public void MoveLeft() => MoveTo(List - 1, Place);

    public void MoveRight() => MoveTo(List + 1, Place);

    public void MoveToStart() => MoveTo(List, 0);

    public void MoveToEnd() => MoveTo(List, LastPlace);

    /// <summary>Highlights L1(1), as data does (p. 37).</summary>
    public void MoveToFirstCell() => MoveTo(0, 0);

    /// <summary>
    /// Puts a value into the highlighted cell; on the dashes, the list gets longer. In a list with a formula, it stays until
    /// the next calculation: only ◂▸≈ does this (own choice).
    /// </summary>
    public void Put(Ti30xResult value)
    {
        if (Value is null)
        {
            _lists[List].Add(value);
        }
        else
        {
            _lists[List][Place] = value;
        }

        Follow(List);
    }

    /// <summary>
    /// Removes the highlighted element, and the elements below move up; on the dashes and in a list with a formula it does
    /// nothing.
    /// </summary>
    public void Delete()
    {
        if (Value is not null && !IsProtected)
        {
            _lists[List].RemoveAt(Place);
            Follow(List);
        }
    }

    /// <summary>Clears one list; the highlighted cell stays in its column, at most on the dashes. A list with a formula stays.</summary>
    public void Clear(int list)
    {
        if (_formulas[list] is null)
        {
            _lists[list].Clear();
            Follow(list);
        }
    }

    /// <summary>
    /// Clears all lists without a formula and highlights L1(1) (p. 35, 40); the others are calculated again, and are empty
    /// then too.
    /// </summary>
    public void ClearAll()
    {
        int[] cleared = [.. Enumerable.Range(0, ListCount).Where(list => _formulas[list] is null)];
        foreach (var list in cleared)
        {
            _lists[list].Clear();
        }

        Follow(cleared);
        MoveToFirstCell();
    }

    /// <summary>
    /// Puts new elements in the place of a whole list, for a sort or a sequence, as one change, and highlights the first one.
    /// After an error, the list stays (own choice of story 20).
    /// </summary>
    /// <param name="create">Creates all new elements from those of before.</param>
    /// <exception cref="Ti30xException">First Formula for a list with a formula, then what the creation throws.</exception>
    public void Replace(int list, Func<IReadOnlyList<Ti30xResult>, IReadOnlyList<Ti30xResult>> create)
    {
        if (_formulas[list] is not null)
        {
            throw new Ti30xException(Ti30xError.Formula);
        }

        _lists[list] = [.. create(_lists[list])];
        Follow(list);
        MoveTo(list, 0);
    }

    /// <summary>
    /// Gives the list of the highlighted cell a formula, fills the list with it, and highlights its first element (p. 47).
    /// After an error, the formula and the list of before stay (own choice).
    /// </summary>
    /// <exception cref="Ti30xException">
    /// In this order: Syntax, Formula without a name of a list or for a circle, Dimension mismatch, or what the calculation
    /// throws.
    /// </exception>
    public void SetFormula(ListFormula formula)
    {
        Evaluator.CheckSyntax(formula.Entry);
        if (formula.Lists.IsEmpty || LeadsTo(formula, List))
        {
            throw new Ti30xException(Ti30xError.Formula);
        }

        _lists[List] = [.. calculate(formula)];
        _formulas[List] = formula;
        Follow(List);
        MoveToStart();
    }

    public void ClearFormulas() => Array.Clear(_formulas);

    /// <summary>
    /// Puts kept lists with their formulas in the place of all lists and highlights L1(1). Nothing is calculated again: the
    /// kept values count.
    /// </summary>
    /// <param name="lists">One for each list, with formulas that pass <see cref="CheckFormulas"/>.</param>
    public void Restore(ImmutableArray<KeptList> lists)
    {
        for (var list = 0; list < ListCount; list++)
        {
            _lists[list] = [.. lists[list].Elements];
            _formulas[list] = lists[list].Formula;
        }

        MoveToFirstCell();
    }

    /// <summary>Checks kept formulas as <see cref="SetFormula"/> does each new one.</summary>
    /// <param name="formulas">One for each list; null for a list without one.</param>
    /// <exception cref="Ti30xException">Syntax, Expression is too long, or Formula without a name of a list or for a circle.</exception>
    public static void CheckFormulas(ImmutableArray<ListFormula?> formulas)
    {
        var open = Enumerable.Range(0, ListCount).Where(list => formulas[list] is not null).ToList();
        foreach (var list in open)
        {
            Evaluator.CheckSyntax(formulas[list]!.Entry);
        }

        while (open.Count > 0)
        {
            // Without a circle, there is always a formula that needs none of the other lists with an open one.
            var next = open.FindIndex(list => !formulas[list]!.Lists.Any(open.Contains));
            if (next < 0 || formulas[open[next]]!.Lists.IsEmpty)
            {
                throw new Ti30xException(Ti30xError.Formula);
            }

            open.RemoveAt(next);
        }
    }

    /// <summary>Deletes the formula of one list; its values stay (p. 46; own choice).</summary>
    public void ClearFormula(int list) => _formulas[list] = null;

    /// <summary>
    /// Calculates every list again that depends on the changed ones, also over another formula, each once and after those
    /// that it needs. One that cannot be calculated is empty, without a message, and keeps its formula (own choice).
    /// </summary>
    private void Follow(params int[] changed)
    {
        var pending = Enumerable.Range(0, ListCount)
            .Where(list => _formulas[list] is { } formula && changed.Any(source => LeadsTo(formula, source))).ToList();
        while (pending.Count > 0)
        {
            // No formula leads back to its own list, so there is always one that needs none of the others.
            var next = pending.First(list => !_formulas[list]!.Lists.Any(pending.Contains));
            try
            {
                _lists[next] = [.. calculate(_formulas[next]!)];
            }
            catch (Ti30xException)
            {
                _lists[next] = [];
            }

            pending.Remove(next);
        }

        // The list of the highlighted cell may have become shorter.
        MoveTo(List, Place);
    }

    /// <summary>Whether the formula needs this list, itself or over the formula of another list.</summary>
    private bool LeadsTo(ListFormula formula, int list) =>
        formula.Lists.Any(source => source == list || (_formulas[source] is { } next && LeadsTo(next, list)));

    /// <summary>A step out of the lists stays where it is.</summary>
    private void MoveTo(int list, int place)
    {
        List = Math.Clamp(list, 0, ListCount - 1);
        Place = Math.Clamp(place, 0, LastPlace);
        Top = Math.Clamp(Top, Math.Max(0, Place - RowsShown + 1), Place);
    }
}
