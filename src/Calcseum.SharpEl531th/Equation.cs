using System.Collections.Immutable;

namespace Calcseum.SharpEl531th;

/// <summary>The symbols of an equation without its =, and the cursor on one of them or behind the last one.</summary>
internal sealed record Equation(ImmutableList<Symbol> Symbols, int Cursor)
{
    /// <summary>The most characters of an equation, with its =; also of all stored equations together.</summary>
    public const int MaxLength = 142;

    public static Equation Empty { get; } = new([], 0);

    public bool IsEmpty => Symbols.IsEmpty;

    public bool IsCursorAtEnd => Cursor == Symbols.Count;

    /// <summary>The number of characters: ANS and sin have three.</summary>
    public int Length => Symbols.Sum(symbol => symbol.Text.Length);

    public string Text => string.Concat(Symbols.Select(symbol => symbol.Text));

    /// <summary>The number of characters before the cursor.</summary>
    public int CursorColumn => Symbols.Take(Cursor).Sum(symbol => symbol.Text.Length);

    /// <summary>The characters at the cursor; at the end, the cursor needs a place of its own.</summary>
    public int CursorWidth => IsCursorAtEnd ? 1 : Symbols[Cursor].Text.Length;

    public bool ContainsMemory => Symbols.Any(symbol => symbol.Kind == SymbolKind.Memory);

    public bool IsOnlyAFunctionBeforeArgument => Symbols.Count == 1 && Symbols[0].IsFunctionBeforeArgument;

    public bool IsOnlyANumber => !IsEmpty && Symbols.All(symbol => symbol.IsPartOfNumber);

    public Symbol? BeforeCursor => Cursor > 0 ? Symbols[Cursor - 1] : null;

    public Equation MoveTo(int cursor) => this with { Cursor = Math.Clamp(cursor, 0, Symbols.Count) };

    public Equation MoveToEnd() => MoveTo(Symbols.Count);

    public Equation Append(IEnumerable<Symbol> symbols) => new Equation(Symbols.AddRange(symbols), 0).MoveToEnd();

    /// <summary>
    /// Enters a symbol at the cursor. Of two operations in a row, the later one replaces the earlier one, except when it
    /// overwrites the symbol at the cursor.
    /// </summary>
    public Equation Enter(Symbol symbol, bool isOverwriting)
    {
        var isReplacing = isOverwriting && !IsCursorAtEnd;
        if (!isReplacing && symbol.IsOperation && BeforeCursor is { IsOperation: true })
        {
            return this with { Symbols = Symbols.SetItem(Cursor - 1, symbol) };
        }

        return new(
            isReplacing ? Symbols.SetItem(Cursor, symbol) : Symbols.Insert(Cursor, symbol),
            Cursor + 1);
    }

    /// <summary>Deletes the symbol at the cursor, or the one before it if the cursor is at the end.</summary>
    public Equation Delete()
    {
        if (IsEmpty)
        {
            return this;
        }

        var place = IsCursorAtEnd ? Cursor - 1 : Cursor;
        return new(Symbols.RemoveAt(place), place);
    }
}
