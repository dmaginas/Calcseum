namespace Calcseum.Ti30xPlus;

/// <summary>
/// Draws the screens: the home screen with the history, an error, the menus RESET, RECALL VAR, CLEAR VAR, RANDOM, MODE, and math, and
/// MEMORY CLEARED. The calculator adds the signs of the modes.
/// </summary>
internal static class Screens
{
    /// <summary>A menu shows its title and three items (D2, p. 12).</summary>
    public const int MenuItems = 3;

    private const int Width = Ti30xScreen.Width;
    private const int LineHeight = Ti30xScreen.LineHeight;

    /// <summary>The MODE menu has characters of the small font in wider places, as p. 4 shows (own choice).</summary>
    private const int ModePlaceWidth = 8;
    private const int ModePlaceHeight = 12;
    private const int ModeItemSpace = 6;

    /// <summary>In a place: a set item is inverted from the top to here, and the line of the chosen one stands below.</summary>
    private const int ModeInvertedHeight = 9;
    private const int ModeLineRow = 10;

    /// <summary>A result stands beside its entry if two places stay free between them (p. 42, section Room for a result).</summary>
    private const int ResultSpace = 24;

    /// <summary>
    /// The history and the entry, from the top; the oldest content moves out at the top, also by a part of a line
    /// (p. 8, 13). In the history, the marked entry or result is shown inverted and kept in view (own choice).
    /// </summary>
    /// <param name="hasHiddenPairs">clear on an empty line hid older pairs, which ▲ still reaches.</param>
    /// <param name="marked">The marked pair, counted from the first one shown, and whether its entry is marked.</param>
    /// <param name="isClassic">CLASSIC is set: the entry line is one of Classic. Each pair knows this for itself.</param>
    public static Ti30xScreen Home(
        Picture picture, IReadOnlyList<HistoryPair> pairs, bool hasHiddenPairs, Entry entry, (int Pair, bool IsEntry)? marked, bool second,
        bool cursorFull, bool multiTap, bool isClassic)
    {
        var lines = new List<Line>();
        for (var i = 0; i < pairs.Count; i++)
        {
            AddPair(lines, pairs[i], marked is { } mark && mark.Pair == i ? mark.IsEntry : null);
        }

        var layout = marked is null ? new Layout(entry.Row, entry.Place, entry.IsInserting, isClassic) : new Layout(isClassic: isClassic);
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
            picture.Dots, texts, cursor, second, MoreAbove: scroll > 0 || hasHiddenPairs, MoreBelow: scroll + Ti30xScreen.Height < total,
            cursorFull, multiTap);
    }

    /// <summary>The message fills the screen, centred; line 1 is Error, inverted (D9).</summary>
    public static Ti30xScreen Error(Picture picture, Ti30xError error, bool second)
    {
        var message = error switch
        {
            Ti30xError.Argument => "Argument",
            Ti30xError.Break => "Break",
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

    /// <summary>The menu RESET (D2).</summary>
    public static Ti30xScreen ResetMenu(Picture picture, int choice, bool second) =>
        Menu(picture, "RESET", ["1:No", "2:Yes"], choice, second);

    /// <summary>
    /// A menu at the left; the title and the number of the chosen item are inverted (D2, D31, p. 43). The fourth line
    /// is empty.
    /// </summary>
    /// <param name="choice">The chosen item, counted from 0.</param>
    public static Ti30xScreen Menu(Picture picture, string title, string[] items, int choice, bool second)
    {
        string[] lines = [title, .. items, ""];
        for (var i = 0; i < lines.Length; i++)
        {
            DotFont.Large.DrawText(picture, lines[i], 0, i * LineHeight);
        }

        picture.Invert(0, 0, title.Length * DotFont.Large.Width, LineHeight);
        InvertNumber(picture, 1 + choice);
        return Fixed(picture, lines, second);
    }

    /// <summary>
    /// RECALL VAR: the title inverted, then three items <c>n:v=value</c> (p. 12). The value stands as it is shown, a fraction in one line (D28); one that is too
    /// wide is cut off with ▸ at the right, as a long entry of the history, or before its exponent (own choice).
    /// </summary>
    /// <param name="variables">The results of the eight variables.</param>
    public static Ti30xScreen RecallMenu(Picture picture, IReadOnlyList<Ti30xResult> variables, ListChoice choice, bool second)
    {
        const string title = "RECALL VAR";
        DotFont.Large.DrawText(picture, title, 0, 0);
        picture.Invert(0, 0, title.Length * DotFont.Large.Width, LineHeight);
        var items = variables.Select((result, item) => $"{Symbol.Variables[item]}={OneLine(result.Shown)}").ToList();
        return Fixed(picture, [title, .. Items(picture, items, choice)], second);
    }

    /// <summary>
    /// The menu math: its four tabs in the first line, the open one inverted, then three items as in RECALL VAR (p. 23).
    /// </summary>
    /// <param name="tab">The open tab, counted from 0.</param>
    /// <returns>For tests, the open tab stands in <c>[ ]</c>.</returns>
    public static Ti30xScreen MathMenu(Picture picture, int tab, ListChoice choice, bool second)
    {
        var titles = new List<string>();
        var left = 0;
        for (var i = 0; i < Ti30xPlus.MathMenu.Tabs.Length; i++)
        {
            var title = Ti30xPlus.MathMenu.Tabs[i].Title;
            var width = DotFont.Large.DrawText(picture, InMenuPlaces(title), left, 0);
            if (i == tab)
            {
                picture.Invert(left, 0, width, LineHeight);
            }

            titles.Add(i == tab ? $"[{title}]" : title);
            left += width + DotFont.Large.Width;
        }

        var items = Ti30xPlus.MathMenu.Tabs[tab].Items.Select(item => item.Label).ToList();
        return Fixed(picture, [string.Join(' ', titles), .. Items(picture, items, choice)], second);
    }

    /// <summary>In the menu math, ◂▸ takes one place, so that the four tabs fit in a line (p. 23).</summary>
    private static string InMenuPlaces(string text) => text.Replace(Symbol.Toggle, $"{DotFont.ToggleInOnePlace}", StringComparison.Ordinal);

    /// <summary>
    /// The three items shown of a longer menu, below its title, of which the chosen one has its number inverted (p. 12).
    /// The colon of the last item shown is ↓ while more follow (p. 12, 23, D28), that of the first one ↑ while more lie
    /// above (own choice).
    /// </summary>
    /// <returns>The lines for tests, an item written whole.</returns>
    private static List<string> Items(Picture picture, IReadOnlyList<string> items, ListChoice choice)
    {
        var font = DotFont.Large;
        var texts = new List<string>();
        for (var line = 1; line <= MenuItems; line++)
        {
            var item = choice.Top + line - 1;
            var mark = line == 1 && choice.Top > 0 ? '↑' : line == MenuItems && item < items.Count - 1 ? '↓' : ':';
            var shown = $"{item + 1}{mark}{items[item]}";
            var lineTop = line * LineHeight;
            if (shown.Length > Width / font.Width)
            {
                // The exponent stays visible: without it, 6.666666667ᴇ⁻1 would look like 6.67 (own choice of story 11).
                var exponent = shown.IndexOf('ᴇ', StringComparison.Ordinal) is >= 0 and var start ? shown[start..] : "";
                font.DrawText(picture, $"{shown[..((Width / font.Width) - 1 - exponent.Length)]}▸{exponent}", 0, lineTop);
            }
            else
            {
                font.DrawText(picture, InMenuPlaces(shown), 0, lineTop);
            }

            texts.Add(shown.Replace('⁻', '-').Replace('ᴇ', 'E'));
            if (item == choice.Item)
            {
                InvertNumber(picture, line);
            }
        }

        return texts;
    }

    /// <summary>
    /// One page of the MODE menu: the set item of each row inverted, the chosen one with a line under it, and at the right
    /// ↓ at the bottom of the first page or ↑ at the top of the second (p. 4; the line is an own choice).
    /// </summary>
    /// <param name="row">The chosen row, counted from 0 over both pages; the page follows from it.</param>
    /// <param name="item">The chosen item of this row.</param>
    /// <returns>For tests, a set item stands in <c>[ ]</c>, <c>›</c> stands before the chosen one, and the arrow at the
    /// end of its row.</returns>
    public static Ti30xScreen Mode(Picture picture, ModeSettings settings, int row, int item, bool second)
    {
        var isFirstPage = row < ModeMenu.FirstPageRows;
        var rows = isFirstPage ? ModeMenu.Rows[..ModeMenu.FirstPageRows] : ModeMenu.Rows[ModeMenu.FirstPageRows..];
        var chosenLine = isFirstPage ? row : row - ModeMenu.FirstPageRows;
        var texts = new string[rows.Length];
        for (var line = 0; line < rows.Length; line++)
        {
            var left = 0;
            var top = line * ModePlaceHeight;
            var labels = new List<string>();
            for (var i = 0; i < rows[line].Length; i++)
            {
                var (label, isSet, _) = rows[line][i];
                var width = label.Length * ModePlaceWidth;
                for (var place = 0; place < label.Length; place++)
                {
                    DrawInModePlace(picture, label[place], left + (place * ModePlaceWidth), top);
                }

                var text = label;
                if (isSet(settings))
                {
                    picture.Invert(left, top, width, ModeInvertedHeight);
                    text = $"[{text}]";
                }

                if (line == chosenLine && i == item)
                {
                    picture.Fill(left, top + ModeLineRow, width, 1);
                    text = $"›{text}";
                }

                labels.Add(text);
                left += width + ModeItemSpace;
            }

            texts[line] = string.Join(' ', labels);
        }

        texts[isFirstPage ? ^1 : 0] += isFirstPage ? " ↓" : " ↑";
        DrawInModePlace(picture, isFirstPage ? '↓' : '↑', Width - ModePlaceWidth, isFirstPage ? Ti30xScreen.Height - ModePlaceHeight : 0);
        return Fixed(picture, texts, second);
    }

    private static void DrawInModePlace(Picture picture, char character, int left, int top) =>
        DotFont.Small.Draw(picture, character, left + 1, top + 1);

    /// <summary>Inverts the number of a menu item with the colon after it (D2).</summary>
    private static void InvertNumber(Picture picture, int line) =>
        picture.Invert(0, line * LineHeight, 2 * DotFont.Large.Width, LineHeight);

    /// <summary>
    /// A shown result in one line of the normal font: <c>{1/3}</c> as <c>1/3</c>, <c>{1+√{2}/2}</c> as
    /// <c>(1+√2)/2</c>, <c>2√{2}</c> as <c>2√2</c>, <c>4{1/2}</c> as <c>4␣1/2</c>, <c>2^{3}</c> as <c>2^3</c>, an angle of ▸DMS as it is (D28; the parentheses are an own choice).
    /// </summary>
    internal static string OneLine(Row row) => string.Concat(row.Items.Select(item => item switch
    {
        FractionTemplate fraction => $"{Part(fraction.Numerator)}/{Part(fraction.Denominator)}",
        MixedTemplate mixed => $"{OneLine(mixed.Whole)}{Symbol.MixedSpace}{Part(mixed.Numerator)}/{Part(mixed.Denominator)}",
        RootTemplate { Index: null } root => $"√{Part(root.Radicand)}",
        PowerTemplate power => $"{Symbol.Power}{OneLine(power.Exponent)}",
        Symbol { Text: Symbol.Multiply } => "*",
        Symbol { Text: Symbol.Subtract } => "-",
        Symbol { Text: Symbol.Exponent } => "ᴇ",
        Symbol symbol => symbol.Text,
        _ => throw new ArgumentOutOfRangeException(nameof(row), "A result has no such template."),
    }));

    /// <summary>A part with a sign between its terms stands in parentheses.</summary>
    private static string Part(Row row)
    {
        var text = OneLine(row);
        return row.Items.Any(item => item is Symbol { Text: Symbol.Add or Symbol.Subtract }) ? $"({text})" : text;
    }

    /// <summary>
    /// After the reset, centred (D2). The fourth line names Calcseum instead of the manufacturer (decision of
    /// 2026-12-29); with 16 characters it fits the normal font.
    /// </summary>
    public static Ti30xScreen MemoryCleared(Picture picture)
    {
        string[] lines = ["MEMORY CLEARED", "TI-30X Plus MP", "v1.0.1.21", "(C)2026 CALCSEUM"];
        for (var i = 0; i < lines.Length; i++)
        {
            DotFont.Large.DrawText(picture, lines[i], (Width - (lines[i].Length * DotFont.Large.Width)) / 2, i * LineHeight);
        }

        return Fixed(picture, lines, second: false);
    }

    private static Ti30xScreen Fixed(Picture picture, string[] lines, bool second) =>
        new(picture.Dots, lines, null, second, MoreAbove: false, MoreBelow: false, CursorFull: false);

    /// <summary>
    /// An entry and its result: in one line if there is room, else the result at the right of the next line. An entry
    /// that is too long is cut off with ▸ at the right (p. 24), and so are prime factors (own choice).
    /// </summary>
    /// <param name="markedEntry">True if the entry is marked, false if the result is, null if neither.</param>
    private static void AddPair(List<Line> lines, HistoryPair pair, bool? markedEntry)
    {
        var entry = new Layout(isClassic: pair.IsClassic).Row(pair.Entry, DotFont.Large);
        var result = Layout.Result(pair.Result);
        var text = pair.Entry.ToText();
        var shownWidth = Math.Min(entry.Width, Width);
        var resultWidth = Math.Min(result.Width, Width);
        var resultArea = new Area(Width - resultWidth, 0, resultWidth, 0);
        if (entry.Width + ResultSpace + result.Width <= Width)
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
            DrawCut(picture, entry, 0, top, entryUp, entryHeight)));

        var resultUp = Math.Max(DotFont.Large.Up, result.Up);
        var resultHeight = resultUp + Math.Max(DotFont.Large.Down, result.Down);
        lines.Add(new Line(resultHeight, $"|{pair.Result.Text}", markedEntry == false ? resultArea : null, (picture, top) =>
            DrawCut(picture, result, Width - resultWidth, top, resultUp, resultHeight)));
    }

    /// <summary>Draws a line; one that is wider than the screen is cut off with ▸ in the last place.</summary>
    /// <param name="up">The rows of the line above its middle.</param>
    private static void DrawCut(Picture picture, Box box, int left, int top, int up, int height)
    {
        box.DrawAt(picture, left, top + up);
        if (box.Width <= Width)
        {
            return;
        }

        var font = DotFont.Large;
        for (var row = top; row < top + height; row++)
        {
            for (var column = Width - font.Width; column < Width; column++)
            {
                picture.Set(column, row, isSet: false);
            }
        }

        font.Draw(picture, '▸', Width - font.Width, top + up - font.Up);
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
