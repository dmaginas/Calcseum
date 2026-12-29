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
/// Lays out rows of the entry and results in the dot font (section Display): fractions, roots, and powers in textbook
/// form, their fields in the small font. The measures are own choices.
/// </summary>
internal sealed class Layout(Row? cursorRow = null, int cursorPlace = 0, bool isInserting = false)
{
    /// <summary>The empty columns at each side of a fraction bar.</summary>
    private const int BarMargin = 1;

    /// <summary>The space between the whole number and the fraction of a mixed number.</summary>
    private const int MixedSpace = 2;

    /// <summary>Where the cursor was drawn, once a box with it was drawn.</summary>
    public Area? CursorArea { get; private set; }

    public CursorForm CursorForm { get; private set; }

    public Box Row(Row row, DotFont font)
    {
        var boxes = row.Items.Select(item => Item(item, font)).ToList();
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
            if (item is Symbol && !isInserting)
            {
                SetCursor(new Area(x, middle - font.Up, box.Width, font.Height), CursorForm.Block);
            }
            else
            {
                SetCursor(new Area(x, middle + font.Down - font.Scale, font.Width, font.Scale), CursorForm.Insert);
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

    /// <summary>A result: a decimal number, or a fraction in textbook form.</summary>
    public static Box Result(Ti30xResult result)
    {
        if (result.Fraction is not { } fraction)
        {
            return Text(result.Text.Replace('-', '⁻').Replace('E', 'ᴇ'), DotFont.Large);
        }

        var bar = Fraction(
            Text($"{System.Numerics.BigInteger.Abs(fraction.Numerator)}", DotFont.Small),
            Text($"{fraction.Denominator}", DotFont.Small));
        return fraction.Sign < 0 ? Join(Text("⁻", DotFont.Large), bar) : bar;
    }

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

    private void SetCursor(Area area, CursorForm form)
    {
        CursorArea = area;
        CursorForm = form;
    }

    private Box Item(Item item, DotFont font) => item switch
    {
        Symbol { Text: Symbol.Square } => Raised(Text("2", DotFont.Small), font),
        Symbol symbol => Text(Shown(symbol.Text), font),
        FractionTemplate fraction => Fraction(Row(fraction.Numerator, DotFont.Small), Row(fraction.Denominator, DotFont.Small)),
        MixedTemplate mixed => Join(
            Row(mixed.Whole, font), Space(MixedSpace),
            Fraction(Row(mixed.Numerator, DotFont.Small), Row(mixed.Denominator, DotFont.Small))),
        ReciprocalTemplate reciprocal => Fraction(Text("1", DotFont.Small), Row(reciprocal.Denominator, DotFont.Small)),
        PowerTemplate power => Raised(Row(power.Exponent, DotFont.Small), font),
        RootTemplate root => Root(root.Index is null ? null : Row(root.Index, DotFont.Small), Row(root.Radicand, font), font),
        _ => throw new ArgumentOutOfRangeException(nameof(item)),
    };

    private static string Shown(string symbol) => symbol switch
    {
        Ti30xPlus.Symbol.Multiply => "*",
        Ti30xPlus.Symbol.Divide => "/",
        Ti30xPlus.Symbol.Subtract => "-",
        Ti30xPlus.Symbol.Exponent => "ᴇ",
        _ => symbol,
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
