using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// The texts of f(x) and g(x) (section Function table), and what is wrong with them. It knows no keys and no screen, and it
/// evaluates nothing: <see cref="Evaluator"/> does, for <c>f(</c> and <c>g(</c> in an entry.
/// </summary>
internal sealed class Functions
{
    /// <summary>f and g, counted from 0.</summary>
    public const int Count = 2;

    private readonly Row[] _texts = [new(), new()];

    /// <summary>The text of a function as it was typed; an empty row if it has none.</summary>
    public Row this[int function]
    {
        get => _texts[function];
        set => _texts[function] = value.Clone();
    }

    /// <summary>The functions that have a text, in their order: only these have a column in the table (p. 50).</summary>
    public ImmutableArray<int> WithText => [.. Enumerable.Range(0, Count).Where(function => _texts[function].Count > 0)];

    /// <summary>The name with its variable, <c>f(x)</c> or <c>g(x)</c>.</summary>
    public static string NameOf(int function) => $"{Symbol.OfFunction(function)}{Symbol.RunningVariable}{Symbol.Close}";

    /// <summary>The entry <c>f(x)</c> or <c>g(x)</c>, which a cell of the table evaluates.</summary>
    public static Row CallOf(int function) => new(new Symbol(Symbol.OfFunction(function)), new Symbol(Symbol.RunningVariable));

    public void Clear() => Array.Fill(_texts, new Row());

    /// <summary>The functions that an entry uses, also through each other, in their order.</summary>
    public ImmutableArray<int> UsedBy(IEnumerable<Item> items)
    {
        var used = new SortedSet<int>();
        Add(items);
        return [.. used];

        void Add(IEnumerable<Item> items)
        {
            foreach (var function in items.OfType<Symbol>().Select(symbol => symbol.TableFunction).OfType<int>())
            {
                if (used.Add(function))
                {
                    Add(_texts[function].Descendants());
                }
            }
        }
    }

    /// <summary>Checks everything about the functions before one of them is evaluated, in the order of the own choices.</summary>
    /// <exception cref="Ti30xException">Syntax, Invalid function, or Memory limit.</exception>
    public void Check(ImmutableArray<int> functions)
    {
        CheckSyntax(functions);
        CheckUse(functions);
    }

    /// <summary>A text with → or a conversion is wrong too, because it stands for a value (own choice).</summary>
    /// <exception cref="Ti30xException">Syntax, or Expression is too long.</exception>
    public void CheckSyntax(ImmutableArray<int> functions)
    {
        foreach (var text in functions.Select(function => _texts[function]).Where(text => text.Count > 0))
        {
            if (text.Descendants().Any(item => item is Symbol { Text: Symbol.Store } or Symbol { IsConversion: true }))
            {
                throw new Ti30xException(Ti30xError.Syntax);
            }

            Evaluator.CheckSyntax(text);
        }
    }

    /// <summary>Checks which functions the given ones use: an empty one comes before a circle (own choice).</summary>
    /// <exception cref="Ti30xException">Invalid function, or Memory limit.</exception>
    public void CheckUse(ImmutableArray<int> functions)
    {
        var used = functions.ToDictionary(function => function, function => UsedBy(_texts[function].Descendants()));
        if (used.Any(pair => pair.Value.Add(pair.Key).Any(function => _texts[function].Count == 0)))
        {
            throw new Ti30xException(Ti30xError.InvalidFunction);
        }

        // f uses itself, or f and g use each other (p. 64).
        if (functions.Any(function => used[function].Any(inner => UsedBy(_texts[inner].Descendants()).Contains(inner))))
        {
            throw new Ti30xException(Ti30xError.MemoryLimit);
        }
    }
}
