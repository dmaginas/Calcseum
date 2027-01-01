namespace Calcseum.Ti30xPlus;

/// <summary>
/// Something to draw with its measures: the width, the rows above its middle line, and the rows from it down. Fraction
/// bars stand on the middle line, so that the parts of a row line up there.
/// </summary>
internal sealed record Box(int Width, int Up, int Down, Action<Picture, int, int> Draw)
{
    public int Height => Up + Down;

    /// <summary>Draws with the left end and the middle line given.</summary>
    public void DrawAt(Picture picture, int left, int middle) => Draw(picture, left, middle);
}

/// <summary>The forms of the cursor of the section Display.</summary>
internal enum CursorForm
{
    /// <summary>The filled block: the next key replaces the character under it, or it stands at the end.</summary>
    Block,

    /// <summary>The underline: the next key is put before the character above it.</summary>
    Insert,

    /// <summary>The block with ▸ at the end of a field of a template.</summary>
    FieldEnd,
}

/// <summary>A place on the screen.</summary>
internal readonly record struct Area(int Left, int Top, int Width, int Height);

/// <summary>
/// Lays out rows of the entry and results in the dot font (section Display): fractions, roots, powers, logarithms, absolute
/// values, sums, and products in textbook form, their fields in the small font. The measures are own choices.
/// </summary>
/// <param name="isClassic">A line of Classic: x² is a character of the normal font, so that the line keeps 16 rows.</param>
internal sealed class Layout(Row? cursorRow = null, int cursorPlace = 0, bool isInserting = false, bool isClassic = false)
{
    /// <summary>The empty columns at each side of a fraction bar.</summary>
    private const int BarMargin = 1;

    /// <summary>The space between the whole number and the fraction of a mixed number.</summary>
    private const int MixedSpace = 2;

    /// <summary>The columns of a parenthesis in a character: its ends, the steps beside them, and its long stroke.</summary>
    private const int ParenthesisEnd = 3;
    private const int ParenthesisStroke = 1;

    /// <summary>The column of a bar of abs in a character.</summary>
    private const int BarColumn = 2;

    /// <summary>Where the cursor was drawn, once a box with it was drawn.</summary>
    public Area? CursorArea { get; private set; }

    public CursorForm CursorForm { get; private set; }

    public Box Row(Row row, DotFont font)
    {
        var boxes = row.Items.Select(item => Item(item, font)).ToList();
        GrowParentheses(row, boxes, font);
        var hasCursor = row == cursorRow;
        if (row.Count == 0)
        {
            // An empty field is a dotted box; the empty entry has only room for the cursor.
            return row.Owner is null
                ? new Box(hasCursor ? font.Width : 0, font.Up, font.Down, (picture, left, middle) => MarkEnd(left, middle))
                : new Box(font.Width, font.Up, font.Down, (picture, left, middle) =>
                {
                    DrawEmptyField(picture, font, left, middle - font.Up);
                    if (hasCursor)
                    {
                        SetCursor(new Area(left, middle - font.Up, font.Width, font.Height), CursorForm.FieldEnd);
                    }
                });
        }

        var atEnd = hasCursor && cursorPlace == row.Count;
        var width = boxes.Sum(box => box.Width) + (atEnd ? font.Width : 0);
        var up = Math.Max(font.Up, boxes.Max(box => box.Up));
        var down = Math.Max(font.Down, boxes.Max(box => box.Down));
        return new Box(width, up, down, (picture, left, middle) =>
        {
            var x = left;
            for (var i = 0; i < boxes.Count; i++)
            {
                if (hasCursor && cursorPlace == i)
                {
                    MarkItem(row[i], boxes[i], x, middle);
                }

                boxes[i].DrawAt(picture, x, middle);
                x += boxes[i].Width;
            }

            if (atEnd)
            {
                MarkEnd(x, middle);
            }
        });

        void MarkItem(Item item, Box box, int x, int middle)
        {
            if (item is Symbol symbol && !isInserting)
            {
                // The block covers the whole symbol, also a parenthesis that has grown.
                var isParenthesis = symbol.IsOpen || symbol.Text == Symbol.Close;
                var up = isParenthesis ? Math.Max(font.Up, box.Up) : font.Up;
                var down = isParenthesis ? Math.Max(font.Down, box.Down) : font.Down;
                SetCursor(new Area(x, middle - up, box.Width, up + down), CursorForm.Block);
            }
            else
            {
                // The sign of a constant can be narrower than a place of the line.
                var width = item is Symbol { PhysicalConstant: not null } ? Math.Min(font.Width, box.Width) : font.Width;
                SetCursor(new Area(x, middle + font.Down - font.Scale, width, font.Scale), CursorForm.Insert);
            }
        }

        void MarkEnd(int x, int middle)
        {
            if (hasCursor)
            {
                SetCursor(new Area(x, middle - font.Up, font.Width, font.Height), row.Owner is null ? CursorForm.Block : CursorForm.FieldEnd);
            }
        }
    }

    /// <summary>A text in one font, for example a result or a message.</summary>
    public static Box Text(string text, DotFont font) => new(
        text.Length * font.Width, font.Up, font.Down,
        (picture, left, middle) => font.DrawText(picture, text, left, middle - font.Up));

    /// <summary>
    /// A text in the characters of the data editor in a line of the normal font, whose characters end in the same row: the counter of 2nd [op], and the sign of a
    /// constant.
    /// </summary>
    public static Box SmallText(string text)
    {
        var (font, line) = (DotFont.Editor, DotFont.Large);
        var top = line.GlyphTop + (DotFont.GlyphRows * line.Scale) - font.GlyphTop - (DotFont.GlyphRows * font.Scale);
        return new Box(text.Length * font.Width, line.Up, line.Down, (picture, left, middle) =>
            font.DrawText(picture, text, left, middle - line.Up + top));
    }

    /// <summary>A result, laid out as a row of the entry: a decimal number, or a fraction, a root, or π in textbook form.</summary>
    public static Box Result(Ti30xResult result) => new Layout().Row(result.Shown, DotFont.Large);

    /// <summary>Boxes beside each other, on one middle line.</summary>
    public static Box Join(params Box[] boxes) => new(
        boxes.Sum(box => box.Width), boxes.Max(box => box.Up), boxes.Max(box => box.Down),
        (picture, left, middle) =>
        {
            foreach (var box in boxes)
            {
                box.DrawAt(picture, left, middle);
                left += box.Width;
            }
        });

    private static Box Fraction(Box numerator, Box denominator)
    {
        var width = Math.Max(numerator.Width, denominator.Width) + (2 * BarMargin);

        // The numerator ends a row above the bar, and the denominator begins a row below it.
        return new Box(width, numerator.Height + 1, denominator.Height + 2, (picture, left, middle) =>
        {
            picture.Fill(left, middle, width, 1);
            numerator.DrawAt(picture, left + ((width - numerator.Width + 1) / 2), middle - 1 - numerator.Down);
            denominator.DrawAt(picture, left + ((width - denominator.Width + 1) / 2), middle + 2 + denominator.Up);
        });
    }

    private static void DrawEmptyField(Picture picture, DotFont font, int left, int top)
    {
        var width = DotFont.GlyphColumns * font.Scale;
        var height = DotFont.GlyphRows * font.Scale;
        var x0 = left + font.GlyphLeft;
        var y0 = top + font.GlyphTop;
        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                var isBorder = x == 0 || y == 0 || x == width - 1 || y == height - 1;
                if (isBorder && (x + y) % 2 == 0)
                {
                    picture.Set(x0 + x, y0 + y);
                }
            }
        }
    }

    /// <summary>
    /// A parenthesis that encloses a template is as high as its contents, if they are higher than a line (p. 24, 25, 27,
    /// 28). It ends at its closing sign or, without one, at the end of its row.
    /// </summary>
    private static void GrowParentheses(Row row, List<Box> boxes, DotFont font)
    {
        var open = new Stack<int>();
        for (var i = 0; i < row.Count; i++)
        {
            if (row[i] is Symbol { IsOpen: true })
            {
                open.Push(i);
            }
            else if (row[i] is Symbol { Text: Symbol.Close } && open.TryPop(out var start))
            {
                Grow(start, i);
            }
        }

        while (open.TryPop(out var start))
        {
            Grow(start, row.Count);
        }

        void Grow(int start, int end)
        {
            var contents = Enumerable.Range(start + 1, end - start - 1).ToList();
            if (!contents.Exists(place => row[place] is Template))
            {
                return;
            }

            var up = Math.Max(font.Up, contents.Max(place => boxes[place].Up));
            var down = Math.Max(font.Down, contents.Max(place => boxes[place].Down));
            if (up == font.Up && down == font.Down)
            {
                return;
            }

            var name = Shown((Symbol)row[start])[..^1];
            boxes[start] = Join(Text(name, font), Parenthesis(isOpen: true, up, down, font));
            if (end < row.Count)
            {
                boxes[end] = Parenthesis(isOpen: false, up, down, font);
            }
        }
    }

    /// <summary>A parenthesis of this height, in the strokes of the character: two steps at each end.</summary>
    private static Box Parenthesis(bool isOpen, int up, int down, DotFont font) => new(font.Width, up, down, (picture, left, middle) =>
    {
        var top = middle - up;
        var height = up + down;
        for (var y = 0; y < height; y++)
        {
            var step = Math.Min(y, height - 1 - y) / font.Scale;
            var column = Math.Max(ParenthesisEnd - step, ParenthesisStroke);
            column = isOpen ? column : DotFont.GlyphColumns - 1 - column;
            picture.Fill(left + font.GlyphLeft + (column * font.Scale), top + y, font.Scale, 1);
        }
    });

    private void SetCursor(Area area, CursorForm form)
    {
        CursorArea = area;
        CursorForm = form;
    }

    private Box Item(Item item, DotFont font) => item switch
    {
        Symbol { Text: Symbol.Square } when !isClassic => Raised(Text("2", DotFont.Small), font),
        Symbol { PhysicalConstant: { } constant } when font == DotFont.Large => SmallText(constant.Sign),
        Symbol symbol => Text(Shown(symbol), font),
        FractionTemplate fraction => Fraction(Row(fraction.Numerator, DotFont.Small), Row(fraction.Denominator, DotFont.Small)),
        MixedTemplate mixed => Join(
            Row(mixed.Whole, font), Space(MixedSpace),
            Fraction(Row(mixed.Numerator, DotFont.Small), Row(mixed.Denominator, DotFont.Small))),
        ReciprocalTemplate reciprocal => Fraction(Text("1", DotFont.Small), Row(reciprocal.Denominator, DotFont.Small)),
        PowerTemplate power => Raised(Row(power.Exponent, DotFont.Small), font),
        ExponentialTemplate power => Join(Text(power.Base, font), Raised(Row(power.Exponent, DotFont.Small), font)),
        LogarithmTemplate logarithm => Logarithm(logarithm, font),
        AbsoluteTemplate absolute => Absolute(Row(absolute.Value, font), font),
        SeriesTemplate series => Series(series, font),
        RootTemplate root => Root(root.Index is null ? null : Row(root.Index, DotFont.Small), Row(root.Radicand, font), font),
        _ => throw new ArgumentOutOfRangeException(nameof(item)),
    };

    /// <summary>
    /// logBASE: the base in the small font from the middle line down, so that it fills the lower half of the line, then the
    /// value in parentheses, which grow as those of the entry do (own choice).
    /// </summary>
    private Box Logarithm(LogarithmTemplate logarithm, DotFont font)
    {
        var @base = Row(logarithm.Base, DotFont.Small);
        return Join(
            Text("log", font),
            new Box(@base.Width, 0, @base.Height, (picture, left, middle) => @base.DrawAt(picture, left, middle + @base.Up)),
            InParentheses(logarithm.Value, font));
    }

    /// <summary>
    /// sum and prod: Σ or Π in one place of the font, the bounds in the small font centred above and below it, <c>x=</c>
    /// before the lower one (p. 21), then the expression in the parentheses of the template (own choice).
    /// </summary>
    private Box Series(SeriesTemplate series, DotFont font)
    {
        var upper = Row(series.Upper, DotFont.Small);
        var lower = Join(Text($"{Ti30xPlus.Symbol.RunningVariable}=", DotFont.Small), Row(series.Lower, DotFont.Small));
        var width = Math.Max(font.Width, Math.Max(upper.Width, lower.Width));
        var sign = new Box(width, font.Up + upper.Height, font.Down + lower.Height, (picture, left, middle) =>
        {
            upper.DrawAt(picture, left + ((width - upper.Width) / 2), middle - font.Up - upper.Down);
            font.DrawText(picture, series.Sign, left + ((width - font.Width) / 2), middle - font.Up);
            lower.DrawAt(picture, left + ((width - lower.Width) / 2), middle + font.Down + lower.Up);
        });
        return Join(sign, InParentheses(series.Expression, font));
    }

    /// <summary>A field in the parentheses of its template, which grow as those of the entry do.</summary>
    private Box InParentheses(Row field, DotFont font)
    {
        var contents = Row(field, font);
        var isHigh = field.Items.Any(item => item is Template) && (contents.Up > font.Up || contents.Down > font.Down);
        return Join(
            isHigh ? Parenthesis(isOpen: true, contents.Up, contents.Down, font) : Text("(", font),
            contents,
            isHigh ? Parenthesis(isOpen: false, contents.Up, contents.Down, font) : Text(")", font));
    }

    /// <summary>abs: a bar in one place at each side, as high as the value (own choice).</summary>
    private static Box Absolute(Box value, DotFont font)
    {
        var bar = new Box(font.Width, value.Up, value.Down, (picture, left, middle) =>
            picture.Fill(left + font.GlyphLeft + (BarColumn * font.Scale), middle - value.Up, font.Scale, value.Height));
        return Join(bar, value, bar);
    }

    /// <summary>
    /// The characters of a symbol: ◂▸ takes one place (p. 20), and so do ⁻¹ in the name of a function (p. 27) and x with a bar
    /// (p. 35). A name of the statistics and a constant are shown without their mark, and a conversion of units with a free place before it (p. 58). A to F are the bold letters of the font.
    /// </summary>
    private static string Shown(Symbol symbol) => symbol.Text switch
    {
        Ti30xPlus.Symbol.Multiply => "*",
        Ti30xPlus.Symbol.Divide => "/",
        Ti30xPlus.Symbol.Subtract => "-",
        Ti30xPlus.Symbol.Exponent => "ᴇ",
        Ti30xPlus.Symbol.Reciprocal => symbol.Text,
        _ when symbol.HexDigit is not null => symbol.Text,
        _ => DotFont.InPlaces(symbol.ToText())
            .Replace(Ti30xPlus.Symbol.Reciprocal, $"{DotFont.InverseInOnePlace}", StringComparison.Ordinal),
    };

    private static Box Space(int width) => new(width, 0, 0, (_, _, _) => { });

    /// <summary>An exponent: it ends above the middle line of its base.</summary>
    private static Box Raised(Box exponent, DotFont font)
    {
        var raise = font == DotFont.Large ? 3 : 1;
        return new Box(exponent.Width, raise + exponent.Height, 0, (picture, left, middle) =>
            exponent.DrawAt(picture, left, middle - raise - exponent.Down));
    }

    /// <summary>The root sign, with the bar over the radicand and the index in the small font at its left.</summary>
    private static Box Root(Box? index, Box radicand, DotFont font)
    {
        var sign = font == DotFont.Large ? 7 : 5;
        var indexWidth = index is null ? 0 : Math.Max(0, index.Width - (sign / 2));
        var width = indexWidth + sign + radicand.Width + BarMargin;
        var up = radicand.Up + 2;
        if (index is not null)
        {
            // The index ends just above the short stroke of the sign.
            up = Math.Max(up, sign - 1 - radicand.Down + index.Height + 1);
        }

        return new Box(width, up, radicand.Down, (picture, left, middle) =>
        {
            var x = left + indexWidth;
            var top = middle - radicand.Up - 2;
            var bottom = middle + radicand.Down - 1;

            // The long stroke, the bar, and the short stroke that falls to the bottom.
            picture.Fill(x + sign - 1, top, 1, bottom - top + 1);
            picture.Fill(x + sign - 1, top, radicand.Width + BarMargin + 1, 1);
            for (var i = 0; i < sign - 1; i++)
            {
                picture.Set(x + i, bottom - (sign - 2) + i);
            }

            index?.DrawAt(picture, left, bottom - (sign - 1) - index.Down);
            radicand.DrawAt(picture, x + sign, middle);
        });
    }
}
