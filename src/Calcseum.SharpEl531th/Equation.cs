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

    /// <summary>A fraction or a time counts too.</summary>
    public bool IsOnlyANumber =>
        !IsEmpty && Symbols.All(symbol => symbol.IsPartOfNumber || symbol.Kind == SymbolKind.Fraction);

    public Symbol? BeforeCursor => Cursor > 0 ? Symbols[Cursor - 1] : null;

    /// <summary>A sign <c>r</c> needs a value before it, and a number has at most two of them.</summary>
    public bool TakesFractionSign
    {
        get
        {
            var end = Cursor;
            for (var signs = 0; signs < 2; signs++)
            {
                if (FindValueStart(end) is not { } start)
                {
                    return false;
                }

                if (start == 0 || Symbols[start - 1].Kind != SymbolKind.Fraction)
                {
                    return true;
                }

                end = start - 1;
            }

            return false;
        }
    }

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

    /// <summary>The first symbol of the number, π, memory, statistics value, K, or parenthesis that ends before a place; null without one.</summary>
    private int? FindValueStart(int end)
    {
        var place = end - 1;
        switch (place < 0 ? null : (SymbolKind?)Symbols[place].Kind)
        {
            case SymbolKind.Memory or SymbolKind.Statistics or SymbolKind.Pi or SymbolKind.Constant:
                return place;
            case SymbolKind.Digit or SymbolKind.Point or SymbolKind.Sexagesimal:
                while (place > 0 && Symbols[place - 1].IsPartOfNumber && !IsSignOfNumber(place - 1))
                {
                    place--;
                }

                return place;
            case SymbolKind.Close:
                for (var open = 0; place >= 0; place--)
                {
                    open += Symbols[place].Kind switch { SymbolKind.Close => 1, SymbolKind.Open => -1, _ => 0 };
                    if (open == 0)
                    {
                        return place;
                    }
                }

                return null;
            default:
                return null;
        }

        // The sign of an exponent is a part of the number.
        bool IsSignOfNumber(int sign) => Symbols[sign].Kind == SymbolKind.Sign
            && (sign == 0 || Symbols[sign - 1].Kind != SymbolKind.Exponent);
    }
}
