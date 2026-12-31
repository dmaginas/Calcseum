using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The formula of a list (section List formulas): an entry in which L1, L2, and L3 stand for their elements in the row that
/// is calculated.
/// </summary>
internal sealed class ListFormula
{
    /// <param name="entry">The edit line, of which the formula keeps a copy.</param>
    public ListFormula(Row entry)
    {
        Entry = entry.Clone();
        Lists = [.. Entry.Descendants().OfType<Symbol>().Select(symbol => symbol.List).OfType<int>().Distinct().Order()];
    }

    /// <summary>The formula as it was typed.</summary>
    public Row Entry { get; }

    /// <summary>The lists whose names stand in the formula, counted from 0.</summary>
    public ImmutableArray<int> Lists { get; }

    /// <summary>Calculates one value for each row of the lists; empty lists give none.</summary>
    /// <param name="lists">The elements of L1, L2, and L3.</param>
    /// <param name="evaluate">
    /// Evaluates the formula for one row, from the element of each list in it; the count of the terms is that of all rows
    /// together (own choice Long calculations).
    /// </param>
    /// <returns>The values, and the variable or rand behind →, if there is one and at least one value.</returns>
    /// <exception cref="Ti30xException">Dimension mismatch, or what the first row that fails throws.</exception>
    public (IReadOnlyList<Ti30xResult> Values, Symbol? Store) Calculate(
        IReadOnlyList<IReadOnlyList<Ti30xResult>> lists, Func<Func<int, Value>, TermCount, (Ti30xResult Result, Symbol? Store)> evaluate)
    {
        var length = lists[Lists[0]].Count;
        if (Lists.Any(list => lists[list].Count != length))
        {
            throw new Ti30xException(Ti30xError.DimensionMismatch);
        }

        var terms = new TermCount();
        var values = new List<Ti30xResult>(length);
        Symbol? store = null;
        for (var row = 0; row < length; row++)
        {
            var place = row;
            (var value, store) = evaluate(list => lists[list][place].Answer, terms);
            values.Add(value);
        }

        return (values, store);
    }
}
