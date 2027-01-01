namespace Calcseum.Ti30xPlus;

/// <summary>
/// Writes the templates of MathPrint in one line of the symbols of Classic with the same value (Own choices of story 12:
/// "From MathPrint into one line"): <c>{1/2}</c> as <c>1⁄2</c>, <c>4{5/9}</c> as <c>4␣5⁄9</c>, <c>√{2}</c> as
/// <c>√(2)</c>, <c>{3}√{64}</c> as <c>3ˣ√64</c>, <c>2^{5}</c> as <c>2^5</c>, <c>e^{2}</c> as <c>e^(2)</c>,
/// <c>log_{2}(8)</c> as <c>logBASE(8,2)</c>, <c>|x|</c> as <c>abs(x)</c>, and <c>Σ_{1}^{4}(x*2)</c> as <c>sum(x*2,x,1,4)</c>. A field with more than one operand gets
/// parentheses, and so does a part that its neighbours would tear apart.
/// </summary>
internal static class ClassicForm
{
    /// <summary>A copy of the row in one line; a row without templates stays as it is.</summary>
    public static Row Of(Row row) => Of(row, new Row(), 0);

    /// <summary>The same for a row that is put into another one: the items beside its place count as neighbours.</summary>
    public static Row Of(Row row, Row target, int place)
    {
        Item[] all = [.. target.Items.Take(place), .. row.Items, .. target.Items.Skip(place)];
        var line = new Row();

        // Where each item of the row starts in the line, to put parentheses around a power with its base.
        var starts = new int[row.Count];
        for (var i = 0; i < row.Count; i++)
        {
            starts[i] = line.Count;
            switch (row[i])
            {
                case RootTemplate { Index: null } root:
                    Append(line, [new Symbol(Symbol.SquareRoot), .. Balanced(root.Radicand).Items, new Symbol(Symbol.Close)]);
                    break;
                case ExponentialTemplate power:
                    Append(line, [new Symbol(power.IsTen ? Symbol.PowerOfTen : Symbol.PowerOfE), .. Balanced(power.Exponent).Items, new Symbol(Symbol.Close)]);
                    break;
                case LogarithmTemplate logarithm:
                    Append(line,
                    [
                        new Symbol(Symbol.LogarithmToBase), .. Balanced(logarithm.Value).Items, new Symbol(Symbol.Comma),
                        .. Balanced(logarithm.Base).Items, new Symbol(Symbol.Close),
                    ]);
                    break;
                case AbsoluteTemplate absolute:
                    Append(line, [new Symbol(Symbol.Absolute), .. Balanced(absolute.Value).Items, new Symbol(Symbol.Close)]);
                    break;
                case SeriesTemplate series:
                    Append(line,
                    [
                        new Symbol(series.IsProduct ? Symbol.Product : Symbol.Sum), .. Balanced(series.Expression).Items,
                        new Symbol(Symbol.Comma), new Symbol(Symbol.RunningVariable), new Symbol(Symbol.Comma),
                        .. Balanced(series.Lower).Items, new Symbol(Symbol.Comma), .. Balanced(series.Upper).Items, new Symbol(Symbol.Close),
                    ]);
                    break;
                case PowerTemplate power:
                    Append(line, [new Symbol(Symbol.Power), .. Operand(power.Exponent, mayBeNegative: true)]);
                    var start = i - Entry.CountOperand(row, i);
                    if (!CanPowerStandFree(all, place + start, place + i))
                    {
                        Enclose(line, starts[start]);
                    }

                    break;
                case Template template:
                    Append(line, InOneLine(template));
                    if (!CanStandFree(all, place + i))
                    {
                        Enclose(line, starts[i]);
                    }

                    break;
                default:
                    line.Add(row[i].Clone());
                    break;
            }
        }

        return line;
    }

    /// <summary>A fraction, a mixed number, 1/x, or an n-th root, without parentheses around it.</summary>
    private static IEnumerable<Item> InOneLine(Template template) => template switch
    {
        FractionTemplate fraction => Fraction(Operand(fraction.Numerator, mayBeNegative: true), fraction.Denominator),
        ReciprocalTemplate reciprocal => Fraction([new Symbol("1")], reciprocal.Denominator),

        // A sign before the whole number would count for the whole line, also with 0 as the whole number.
        MixedTemplate mixed =>
        [
            .. Operand(mixed.Whole, mayBeNegative: false), new Symbol(Symbol.MixedSpace),
            .. Fraction(Operand(mixed.Numerator, mayBeNegative: true), mixed.Denominator),
        ],
        RootTemplate { Index: { } index } root =>
        [
            .. Operand(index, mayBeNegative: false), new Symbol(Symbol.Root), .. Operand(root.Radicand, mayBeNegative: true),
        ],
        _ => throw new ArgumentOutOfRangeException(nameof(template)),
    };

    private static IEnumerable<Item> Fraction(IEnumerable<Item> numerator, Row denominator) =>
        [.. numerator, new Symbol(Symbol.FractionSlash), .. Operand(denominator, mayBeNegative: true)];

    /// <summary>A field as one operand, in parentheses if it is more; an empty one becomes nothing.</summary>
    /// <param name="mayBeNegative">A negative sign may stand before the operand without parentheses.</param>
    private static IReadOnlyList<Item> Operand(Row field, bool mayBeNegative)
    {
        var line = Balanced(field);
        var sign = mayBeNegative && line.Count > 1 && line[0] is Symbol { Text: Symbol.Negative } ? 1 : 0;
        if (Entry.CountOperand(line, line.Count) + sign < line.Count)
        {
            Enclose(line, 0);
        }

        return line.Items;
    }

    /// <summary>A field in one line. Its end closes open parentheses, as enter does (D11), so here they are closed.</summary>
    private static Row Balanced(Row field)
    {
        var line = Of(field);
        var open = line.Items.OfType<Symbol>().Sum(symbol => symbol.IsOpen ? 1 : symbol.Text == Symbol.Close ? -1 : 0);
        for (; open > 0; open--)
        {
            line.Add(new Symbol(Symbol.Close));
        }

        return line;
    }

    /// <summary>
    /// A fraction, a mixed number, 1/x, or an n-th root needs no parentheses alone or beside + − × ÷ nCr nPr, an operator of LOGIC, → a comma, a
    /// parenthesis, a negative sign before it, or a conversion after it. The sign of an exponent after E is no such sign.
    /// </summary>
    private static bool CanStandFree(Item[] items, int place)
    {
        var start = SkipSigns(items, place);
        var isFreeBefore = start == 0
            || items[start - 1] is Symbol { IsOpen: true } or Symbol { IsChoice: true } or Symbol { IsLogic: true } or Symbol { Text: Symbol.Add or Symbol.Subtract or Symbol.Multiply or Symbol.Divide or Symbol.Comma }
            || (start < place && items[start - 1] is not Symbol { Text: Symbol.Power or Symbol.Root or Symbol.FractionSlash or Symbol.MixedSpace or Symbol.Exponent });
        return isFreeBefore && (place + 1 == items.Length || items[place + 1] is Symbol { IsConversion: true } or Symbol { IsChoice: true } or Symbol { IsLogic: true } or Symbol
        {
            Text: Symbol.Add or Symbol.Subtract or Symbol.Multiply or Symbol.Divide or Symbol.Comma or Symbol.Store or Symbol.Close,
        });
    }

    /// <summary>
    /// A power needs parentheses, with its base, before x², x⁻¹, %, !, or a unit sign, which would work on the exponent
    /// alone, and before a number, whose digits would join it; also after <c>^</c> or <c>ˣ√</c>, which would take only the base.
    /// </summary>
    private static bool CanPowerStandFree(Item[] items, int start, int place)
    {
        var before = SkipSigns(items, start);
        return !(before > 0 && items[before - 1] is Symbol { Text: Symbol.Power or Symbol.Root })
            && !(place + 1 < items.Length && items[place + 1] is Symbol { IsNumberPart: true } or Symbol { IsUnit: true }
                or Symbol { Text: Symbol.Square or Symbol.Percent or Symbol.Reciprocal or Symbol.Factorial });
    }

    /// <summary>The place of the first of the negative signs just before the place.</summary>
    private static int SkipSigns(Item[] items, int place)
    {
        while (place > 0 && items[place - 1] is Symbol { Text: Symbol.Negative })
        {
            place--;
        }

        return place;
    }

    private static void Append(Row line, IEnumerable<Item> items)
    {
        foreach (var item in items.ToList())
        {
            line.Add(item);
        }
    }

    private static void Enclose(Row line, int start)
    {
        line.Insert(start, new Symbol(Symbol.Open));
        line.Add(new Symbol(Symbol.Close));
    }
}
