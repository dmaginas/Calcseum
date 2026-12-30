namespace Calcseum.Ti30xPlus;

/// <summary>
/// The three lists of the data editor with the highlighted cell and the rows shown (section Data editor). It knows no keys
/// and no screen. The cell behind the last element of a list can be highlighted too; it has no value.
/// </summary>
internal sealed class DataEditor
{
    /// <summary>L1, L2, and L3 (p. 45).</summary>
    public const int ListCount = 3;

    /// <summary>The elements that a list holds at most (p. 45).</summary>
    public const int LargestLength = 50;

    /// <summary>The rows of the lists that are visible at once (p. 35).</summary>
    public const int RowsShown = 4;

    private readonly List<Ti30xResult>[] _lists = [.. Enumerable.Range(0, ListCount).Select(_ => new List<Ti30xResult>())];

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

    /// <summary>Puts a value into the highlighted cell; on the dashes, the list gets longer.</summary>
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
    }

    /// <summary>Removes the highlighted element, and the elements below move up; on the dashes it does nothing.</summary>
    public void Delete()
    {
        if (Value is not null)
        {
            _lists[List].RemoveAt(Place);
        }
    }

    /// <summary>Clears one list; the highlighted cell stays in its column, at most on the dashes.</summary>
    public void Clear(int list)
    {
        _lists[list].Clear();
        MoveTo(List, Place);
    }

    /// <summary>Clears all lists and highlights L1(1) (p. 35, 40).</summary>
    public void ClearAll()
    {
        foreach (var list in _lists)
        {
            list.Clear();
        }

        MoveToFirstCell();
    }

    /// <summary>A step out of the lists stays where it is.</summary>
    private void MoveTo(int list, int place)
    {
        List = Math.Clamp(list, 0, ListCount - 1);
        Place = Math.Clamp(place, 0, LastPlace);
        Top = Math.Clamp(Top, Math.Max(0, Place - RowsShown + 1), Place);
    }
}
