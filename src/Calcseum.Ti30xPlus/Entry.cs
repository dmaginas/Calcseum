namespace Calcseum.Ti30xPlus;

/// <summary>
/// The entry with its cursor (section Entry of ti30x-behaviour.md): the cursor stands in a row before the item at its
/// place, or at the end of the row.
/// </summary>
internal sealed class Entry
{
    /// <summary>Above 300 digits the entry is full (decision of 2026-12-29; D3); a template counts as one.</summary>
    public const int LargestSize = 300;

    /// <summary>Templates nest up to four levels (p. 1, D14).</summary>
    public const int LargestLevel = 4;

    public Entry() => Row = Top;

    public Row Top { get; private set; } = new();

    /// <summary>The row of the cursor.</summary>
    public Row Row { get; private set; }

    /// <summary>The place of the cursor in its row.</summary>
    public int Place { get; private set; }

    /// <summary>After 2nd [insert], a character is put before the one under the cursor.</summary>
    public bool IsInserting { get; set; }

    public bool IsEmpty => Top.Count == 0;

    public void Clear() => Set(new Row());

    /// <summary>Takes this row as the entry, with the cursor at its end.</summary>
    public void Set(Row top)
    {
        Top = top;
        MoveToEnd();
        IsInserting = false;
    }

    public void MoveToEnd()
    {
        Row = Top;
        Place = Top.Count;
    }

    public void MoveToStart()
    {
        Row = Top;
        Place = 0;
    }

    /// <summary>A character typed in the middle replaces the one under the cursor (D15), unless it is inserted.</summary>
    /// <returns>False if the entry is full.</returns>
    public bool Type(string text)
    {
        var symbol = new Symbol(text);
        if (!IsInserting && Place < Row.Count && Row[Place] is Symbol)
        {
            Row.Replace(Place++, symbol);
            return true;
        }

        if (Top.Size >= LargestSize)
        {
            return false;
        }

        Row.Insert(Place++, symbol);
        return true;
    }

    /// <summary>
    /// What a multi-tap key has just typed: the template whose empty field holds the cursor, or the symbol before the
    /// cursor; null at the start of a row.
    /// </summary>
    public Item? JustTyped => Row is { Count: 0, Owner: { } owner } ? owner : Place > 0 ? Row[Place - 1] : null;

    /// <summary>Types a symbol, or inserts an empty template with the cursor in its first field.</summary>
    /// <returns>False if the entry is full, or for a fifth level.</returns>
    public bool Put(Item item) => item is Template template ? InsertEmpty(template) : Type(((Symbol)item).Text);

    /// <summary>Puts another symbol or empty template in the place of <see cref="JustTyped"/> (the multi-taps).</summary>
    /// <returns>False if a template has no room for a symbol; then the symbol stays (own choice).</returns>
    public bool ReplaceJustTyped(Item item)
    {
        // A template in the place of another one needs no new room and no new level.
        var typed = JustTyped ?? throw new InvalidOperationException("Nothing was typed before the cursor.");
        if (item is Template && typed is not Template && !CanInsert(0))
        {
            return false;
        }

        var row = typed.Container!;
        var place = row.IndexOf(typed);
        row.Replace(place, item);
        (Row, Place) = item is Template template ? (template.Fields[0], 0) : (row, place + 1);
        return true;
    }

    /// <summary>n/d: a number before the cursor becomes the numerator (p. 16, D13).</summary>
    public bool InsertFraction() => InsertTaking(
        taken => new FractionTemplate(taken, new Row()), template => template.Fields[1]);

    /// <summary>2nd [U n/d]: a number before the cursor becomes the whole number (p. 5).</summary>
    public bool InsertMixed() => InsertTaking(
        taken => new MixedTemplate(taken, new Row(), new Row()), template => template.Fields[1]);

    /// <summary>2nd [ⁿ√]: a number before the cursor becomes the index (p. 6).</summary>
    public bool InsertRoot() => InsertTaking(
        taken => new RootTemplate(taken, new Row()), template => template.Fields[1]);

    /// <summary>2nd [1/x]: the number before the cursor goes below the 1 (p. 20).</summary>
    public bool InsertReciprocal() => InsertTaking(taken => new ReciprocalTemplate(taken), _ => null);

    /// <summary>2nd [√]: the cursor goes into the radicand.</summary>
    public bool InsertSquareRoot() => InsertEmpty(new RootTemplate(null, new Row()));

    /// <summary>xⁿ: the cursor goes into the exponent.</summary>
    public bool InsertPower() => InsertEmpty(new PowerTemplate(new Row()));

    /// <summary>Puts a copy of an entry or a result at the cursor (enter in the history).</summary>
    /// <returns>False if it would need a fifth level.</returns>
    /// <exception cref="Ti30xException">Expression is too long.</exception>
    public bool Paste(Row content)
    {
        if (Top.Size + content.Size > LargestSize)
        {
            throw new Ti30xException(Ti30xError.ExpressionTooLong);
        }

        if (Row.Level + content.Depth > LargestLevel)
        {
            return false;
        }

        foreach (var item in content.Clone().Items)
        {
            Row.Insert(Place++, item);
        }

        return true;
    }

    /// <summary>delete removes the item under the cursor, at the end of a row the one before it.</summary>
    public void Delete()
    {
        if (Place < Row.Count)
        {
            Row.RemoveAt(Place);
        }
        else if (Place > 0)
        {
            Row.RemoveAt(--Place);
        }
    }

    /// <summary>▶ goes into a template, through its fields, and leaves it after the last one (own choice).</summary>
    public void MoveRight()
    {
        if (Place < Row.Count)
        {
            if (Row[Place] is Template template)
            {
                (Row, Place) = (template.Fields[0], 0);
            }
            else
            {
                Place++;
            }
        }
        else if (Row.Owner is { Container: { } container } owner)
        {
            var field = IndexOf(owner, Row);
            (Row, Place) = field + 1 < owner.Fields.Count
                ? (owner.Fields[field + 1], 0)
                : (container, container.IndexOf(owner) + 1);
        }
    }

    /// <summary>◀ goes the same way back.</summary>
    public void MoveLeft()
    {
        if (Place > 0)
        {
            if (Row[Place - 1] is Template template)
            {
                (Row, Place) = (template.Fields[^1], template.Fields[^1].Count);
            }
            else
            {
                Place--;
            }
        }
        else if (Row.Owner is { Container: { } container } owner)
        {
            var field = IndexOf(owner, Row);
            (Row, Place) = field > 0
                ? (owner.Fields[field - 1], owner.Fields[field - 1].Count)
                : (container, container.IndexOf(owner));
        }
    }

    /// <summary>▼ in a numerator, also deeper in it, goes to the end of the denominator.</summary>
    /// <returns>False if the cursor is in no numerator.</returns>
    public bool MoveDown() => MoveBetween(isDown: true);

    /// <summary>▲ in a denominator goes to the end of the numerator.</summary>
    /// <returns>False if the cursor is in no denominator; then ▲ goes to the history.</returns>
    public bool MoveUp() => MoveBetween(isDown: false);

    private bool MoveBetween(bool isDown)
    {
        for (var row = Row; row.Owner is { } owner; row = owner.Container ?? Top)
        {
            var (numerator, denominator) = owner switch
            {
                FractionTemplate fraction => (fraction.Numerator, fraction.Denominator),
                MixedTemplate mixed => (mixed.Numerator, mixed.Denominator),
                _ => (null, null),
            };
            var target = isDown ? (row == numerator ? denominator : null) : (row == denominator ? numerator : null);
            if (target is not null)
            {
                (Row, Place) = (target, target.Count);
                return true;
            }

            if (owner.Container is null)
            {
                break;
            }
        }

        return false;
    }

    private static int IndexOf(Template template, Row field)
    {
        for (var i = 0; i < template.Fields.Count; i++)
        {
            if (template.Fields[i] == field)
            {
                return i;
            }
        }

        throw new InvalidOperationException("The row is no field of its template.");
    }

    private bool InsertEmpty(Template template)
    {
        if (!CanInsert(0))
        {
            return false;
        }

        Row.Insert(Place, template);
        (Row, Place) = (template.Fields[0], 0);
        return true;
    }

    /// <param name="create">Creates the template with the taken items as its first field.</param>
    /// <param name="next">The field for the cursor if the items were taken, or null for the place after the template.</param>
    private bool InsertTaking(Func<Row, Template> create, Func<Template, Row?> next)
    {
        var count = CountOperand(Row, Place);
        var taken = Row.Items.Skip(Place - count).Take(count).ToList();
        var depth = new Row(taken.Select(item => item.Clone())).Depth;
        if (!CanInsert(depth))
        {
            return false;
        }

        var start = Place - count;
        var template = create(new Row(Row.Cut(start, count)));
        Row.Insert(start, template);
        if (count == 0)
        {
            (Row, Place) = (template.Fields[0], 0);
        }
        else if (next(template) is { } field)
        {
            (Row, Place) = (field, field.Count);
        }
        else
        {
            Place = start + 1;
        }

        return true;
    }

    /// <summary>A fifth level, or a template in a full entry, is refused (D14).</summary>
    private bool CanInsert(int depthOfTaken) =>
        Top.Size < LargestSize && Row.Level + 1 + depthOfTaken <= LargestLevel;

    /// <summary>
    /// The items before the place that a template takes: a number, <c>ans</c> or a constant such as π, a parenthesis
    /// with its contents and the function that opens it, or a template, each with the powers, reciprocals, percent signs,
    /// factorials, and unit signs after it (D13; the rest is an own choice). Degrees, minutes, and seconds behind each other are one
    /// angle and are taken as a whole. After <c>^</c> or <c>ˣ√</c> of Classic, it is only the operand behind them.
    /// </summary>
    internal static int CountOperand(Row row, int place)
    {
        if (place == 0)
        {
            return 0;
        }

        var item = row[place - 1];
        switch (item)
        {
            case PowerTemplate or Symbol { Text: Symbol.Square or Symbol.Percent or Symbol.Reciprocal or Symbol.Factorial }:
                var before = CountOperand(row, place - 1);
                return before == 0 ? 0 : before + 1;
            case Symbol { IsUnit: true } unit:
                var angle = CountOperand(row, place - 1);
                if (angle == 0)
                {
                    return 0;
                }

                // A number with ′ or ″ goes on with the angle before it.
                var start = place - 1 - angle;
                var isPart = row[place - 2] is Symbol { IsNumberPart: true } && start > 0
                    && row[start - 1] is Symbol sign && ContinuesAngle(sign.Text, unit.Text);
                return 1 + angle + (isPart ? CountOperand(row, start) : 0);
            case Symbol { Text: Symbol.Close }:
                var depth = 0;
                for (var i = place - 1; i >= 0; i--)
                {
                    depth += row[i] is Symbol { Text: Symbol.Close } ? 1 : row[i] is Symbol { IsOpen: true } ? -1 : 0;
                    if (depth == 0)
                    {
                        return place - i;
                    }
                }

                return 0;
            case Symbol symbol when symbol.IsNumberPart:
                var count = 0;
                while (count < place && row[place - 1 - count] is Symbol part
                    && (part.IsNumberPart || (part.Text == Symbol.Negative && place - count >= 2
                        && row[place - 2 - count] is Symbol { Text: Symbol.Exponent })))
                {
                    count++;
                }

                return count;
            case Symbol { IsConstant: true }:
            case Template:
                return 1;
            default:
                return 0;
        }
    }

    /// <summary>A number with the sign <paramref name="next"/> behind the sign before it is a part of the same angle (own choice).</summary>
    internal static bool ContinuesAngle(string sign, string next) => (sign, next) is
        (Symbol.Degree, Symbol.Minute) or (Symbol.Degree, Symbol.Second) or (Symbol.Minute, Symbol.Second);
}
