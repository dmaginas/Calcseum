namespace Calcseum.Ti30xPlus;

/// <summary>Draws the screens: the home screen with the history, an error, the menu RESET, and MEMORY CLEARED.</summary>
internal static class Screens
{
    private const int Width = Ti30xScreen.Width;
    private const int LineHeight = Ti30xScreen.LineHeight;

    /// <summary>A result stands beside its entry if one place stays free between them (own choice).</summary>
    private const int ResultSpace = 12;

    /// <summary>
    /// The history and the entry, from the top; the oldest content moves out at the top, also by a part of a line
    /// (p. 8, 13). In the history, the marked entry or result is shown inverted and kept in view (own choice).
    /// </summary>
    /// <param name="hasHiddenPairs">clear on an empty line hid older pairs, which ▲ still reaches.</param>
    /// <param name="marked">The marked pair, counted from the first one shown, and whether its entry is marked.</param>
    public static Ti30xScreen Home(
        Picture picture, IReadOnlyList<HistoryPair> pairs, bool hasHiddenPairs, Entry entry, (int Pair, bool IsEntry)? marked, bool second,
        bool cursorFull)
    {
        var lines = new List<Line>();
        for (var i = 0; i < pairs.Count; i++)
        {
            AddPair(lines, pairs[i], marked is { } mark && mark.Pair == i ? mark.IsEntry : null);
        }

        var layout = marked is null ? new Layout(entry.Row, entry.Place, entry.IsInserting) : new Layout();
        lines.Add(EntryLine(layout, entry));

        var total = lines.Sum(line => line.Height);
        var scroll = Math.Max(0, total - Ti30xScreen.Height);
        var top = 0;
        foreach (var line in lines)
        {
            if (line.Marked is not null && top < scroll)
            {
                scroll = top;
            }

            top += line.Height;
        }

        top = -scroll;
        var texts = new List<string>();
        foreach (var line in lines)
        {
            line.Draw(picture, top);
            if (line.Marked is { } area)
            {
                picture.Invert(area.Left, top, area.Width, line.Height);
            }

            if (top < Ti30xScreen.Height && top + line.Height > 0)
            {
                texts.Add(line.Text);
            }

            top += line.Height;
        }

        var cursor = marked is null && layout.CursorArea is { } cursorArea ? CreateCursor(cursorArea, layout.CursorForm) : null;
        return new Ti30xScreen(
            picture.Dots, texts, cursor, second, Deg: true, MoreAbove: scroll > 0 || hasHiddenPairs, MoreBelow: scroll + Ti30xScreen.Height < total,
            cursorFull);
    }

    /// <summary>The message fills the screen, centred; line 1 is Error, inverted (D9).</summary>
    public static Ti30xScreen Error(Picture picture, Ti30xError error, bool second)
    {
        var message = error switch
        {
            Ti30xError.DivisionByZero => "Division by 0",
            Ti30xError.Domain => "Domain",
            Ti30xError.ExpressionTooLong => "Expression is too long",
            Ti30xError.Overflow => "Overflow",
            _ => "Syntax",
        };

        // Two words take the lines 2 and 3, one word stands in line 3.
        var space = message.IndexOf(' ', StringComparison.Ordinal);
        string[] lines = space < 0 ? ["Error", "", message, ""] : ["Error", message[..space], message[(space + 1)..], ""];
        for (var i = 0; i < lines.Length; i++)
        {
            var left = (Width - (lines[i].Length * DotFont.Large.Width)) / 2;
            DotFont.Large.DrawText(picture, lines[i], left, i * LineHeight);
        }

        var title = lines[0].Length * DotFont.Large.Width;
        picture.Invert(((Width - title) / 2) - 1, 0, title + 2, LineHeight);
        return Fixed(picture, lines, second);
    }

    /// <summary>The menu at the left; the title and the number of the chosen item are inverted (D2).</summary>
    public static Ti30xScreen ResetMenu(Picture picture, int choice, bool second)
    {
        string[] lines = ["RESET", "1:No", "2:Yes", ""];
        for (var i = 0; i < lines.Length; i++)
        {
            DotFont.Large.DrawText(picture, lines[i], 0, i * LineHeight);
        }

        picture.Invert(0, 0, lines[0].Length * DotFont.Large.Width, LineHeight);
        picture.Invert(0, (1 + choice) * LineHeight, 2 * DotFont.Large.Width, LineHeight);
        return Fixed(picture, lines, second);
    }

    /// <summary>After the reset, centred; the fourth line has 25 characters and so the small font (D2).</summary>
    public static Ti30xScreen MemoryCleared(Picture picture)
    {
        string[] lines = ["MEMORY CLEARED", "TI-30X Plus MP", "v1.0.1.21", "(C)2018 TEXAS INSTRUMENTS"];
        for (var i = 0; i < 3; i++)
        {
            DotFont.Large.DrawText(picture, lines[i], (Width - (lines[i].Length * DotFont.Large.Width)) / 2, i * LineHeight);
        }

        var small = DotFont.Small;
        small.DrawText(picture, lines[3], (Width - (lines[3].Length * small.Width)) / 2, (3 * LineHeight) + ((LineHeight - small.Height) / 2));
        return Fixed(picture, lines, second: false);
    }

    private static Ti30xScreen Fixed(Picture picture, string[] lines, bool second) =>
        new(picture.Dots, lines, null, second, Deg: true, MoreAbove: false, MoreBelow: false, CursorFull: false);

    /// <summary>
    /// An entry and its result: in one line if there is room, else the result at the right of the next line. An entry
    /// that is too long is cut off with ▸ at the right (p. 24).
    /// </summary>
    /// <param name="markedEntry">True if the entry is marked, false if the result is, null if neither.</param>
    private static void AddPair(List<Line> lines, HistoryPair pair, bool? markedEntry)
    {
        var entry = new Layout().Row(pair.Entry, DotFont.Large);
        var result = Layout.Result(pair.Result);
        var text = pair.Entry.ToText();
        var isCut = entry.Width > Width;
        var shownWidth = isCut ? Width : entry.Width;
        var resultArea = new Area(Width - result.Width, 0, result.Width, 0);
        if (!isCut && entry.Width + ResultSpace + result.Width <= Width)
        {
            var up = Math.Max(DotFont.Large.Up, Math.Max(entry.Up, result.Up));
            var down = Math.Max(DotFont.Large.Down, Math.Max(entry.Down, result.Down));
            var marked = markedEntry switch
            {
                true => new Area(0, 0, shownWidth, 0),
                false => resultArea,
                null => (Area?)null,
            };
            lines.Add(new Line(up + down, $"{text}|{pair.Result.Text}", marked, (picture, top) =>
            {
                entry.DrawAt(picture, 0, top + up);
                result.DrawAt(picture, Width - result.Width, top + up);
            }));
            return;
        }

        var entryUp = Math.Max(DotFont.Large.Up, entry.Up);
        var entryHeight = entryUp + Math.Max(DotFont.Large.Down, entry.Down);
        lines.Add(new Line(entryHeight, text, markedEntry == true ? new Area(0, 0, shownWidth, 0) : null, (picture, top) =>
        {
            entry.DrawAt(picture, 0, top + entryUp);
            if (isCut)
            {
                var font = DotFont.Large;
                for (var row = top; row < top + entryHeight; row++)
                {
                    for (var column = Width - font.Width; column < Width; column++)
                    {
                        picture.Set(column, row, isSet: false);
                    }
                }

                font.Draw(picture, '▸', Width - font.Width, top + entryUp - font.Up);
            }
        }));

        var resultUp = Math.Max(DotFont.Large.Up, result.Up);
        var resultHeight = resultUp + Math.Max(DotFont.Large.Down, result.Down);
        lines.Add(new Line(resultHeight, $"|{pair.Result.Text}", markedEntry == false ? resultArea : null, (picture, top) =>
            result.DrawAt(picture, Width - result.Width, top + resultUp)));
    }

    /// <summary>The entry line; while typing, the entry moves to the left so that the cursor stays visible.</summary>
    private static Line EntryLine(Layout layout, Entry entry)
    {
        var box = layout.Row(entry.Top, DotFont.Large);
        var up = Math.Max(DotFont.Large.Up, box.Up);
        var height = up + Math.Max(DotFont.Large.Down, box.Down);
        box.DrawAt(Picture.None, 0, up);
        var offset = layout.CursorArea is { } area ? Math.Max(0, area.Left + area.Width - Width) : 0;
        return new Line(height, entry.Top.ToText(), null, (picture, top) => box.DrawAt(picture, -offset, top + up));
    }

    private static Ti30xCursor CreateCursor(Area area, CursorForm form)
    {
        var pattern = new bool[area.Height, area.Width];
        var font = area.Height >= DotFont.Large.Height ? DotFont.Large : DotFont.Small;
        for (var row = 0; row < area.Height; row++)
        {
            for (var column = 0; column < area.Width; column++)
            {
                // At the end of a field, the block shows ▸: ▶ leaves the template.
                var isArrow = form == CursorForm.FieldEnd && IsArrowDot(font, column, row);
                pattern[row, column] = !isArrow;
            }
        }

        return new Ti30xCursor(area.Left, area.Top, pattern);
    }

    private static bool IsArrowDot(DotFont font, int column, int row)
    {
        var x = (column - font.GlyphLeft) / font.Scale;
        var y = (row - font.GlyphTop) / font.Scale;
        return column >= font.GlyphLeft && row >= font.GlyphTop && x < DotFont.GlyphColumns && y < DotFont.GlyphRows
            && DotFont.IsSet('▸', x, y);
    }

    /// <param name="Marked">The columns that are inverted, if the line holds the marked entry or result.</param>
    private sealed record Line(int Height, string Text, Area? Marked, Action<Picture, int> Draw);
}
