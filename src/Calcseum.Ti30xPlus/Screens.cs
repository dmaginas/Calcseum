namespace Calcseum.Ti30xPlus;

/// <summary>
/// Draws the screens: the home screen with the history, the data editor, an error, the menus RESET, RECALL VAR, CLEAR VAR,
/// RANDOM, MODE, math, those of the data editor and of the statistics, the setup screen, StatVars, and MEMORY CLEARED. The calculator adds the signs of the modes.
/// </summary>
internal static class Screens
{
    /// <summary>A menu shows its title and three items (D2, p. 12).</summary>
    public const int MenuItems = 3;

    /// <summary>The digit keys 1 to 9 take an item by its number; the later items have none (p. 40).</summary>
    private const int LargestItemNumber = 9;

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

    /// <summary>The upright lines beside L2 and L3 and the line across above the edit line (section Measures of the data editor).</summary>
    private const int SecondListLine = 63;
    private const int ThirdListLine = 128;
    private const int ListLinesHeight = 50;
    private const int EditLineTop = 52;

    /// <summary>The columns that the highlight of a value covers, and those of the point in a cell.</summary>
    private const int CellWidth = 62;
    private const int CellPointWidth = 4;

    /// <summary>
    /// The inverted column of a formula begins one column behind the edge of its list; the lock with the space behind it, and
    /// a parenthesis in the inverted name of a cell (section Measures of the list formulas).
    /// </summary>
    private const int FormulaColumnWidth = 61;
    private const int LockWidth = 11;
    private const int NameParenthesisWidth = 6;

    /// <summary>The setup screen of the statistics (section Measures of the setup screen): its rows, its labels, and its items of two characters.</summary>
    private const int SetupRowStep = 13;
    private const int SetupVariableLeft = 10;
    private const int SetupLabelLeft = 20;
    private const int SetupItemsLeft = 72;
    private const int SetupItemStep = 24;
    private const int SetupItemLength = 2;

    /// <summary>The setup screen of a regression (section Measures of the regression setup screen).</summary>
    private const int SetupLongLabelLeft = 2;
    private const int SetupColonLeft = 52;
    private const int SetupEquationLeft = 2;
    private const int SetupSecondFunctionLeft = 134;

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
        lines.Add(EntryLine(layout, layout.Row(entry.Top, DotFont.Large), entry.Top.ToText(), DotFont.Large));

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
        // One word stands in line 3, a longer message begins in line 2.
        string[] message = error switch
        {
            Ti30xError.Argument => ["", "Argument", ""],
            Ti30xError.Break => ["", "Break", ""],
            Ti30xError.DimensionMismatch => ["Dimension", "mismatch", ""],
            Ti30xError.DivisionByZero => ["Division", "by 0", ""],
            Ti30xError.Domain => ["", "Domain", ""],
            Ti30xError.ExpressionTooLong => ["Expression", "is too long", ""],
            Ti30xError.Formula => ["", "Formula", ""],
            Ti30xError.Frequency => ["Frequency:", "Enter FREQ≥0", ""],
            Ti30xError.NothingCalculated => ["Calculate", "1-Var,2-Var Stat", "or a regression."],
            Ti30xError.Overflow => ["", "Overflow", ""],
            Ti30xError.Statistics => ["", "Statistics", ""],
            _ => ["", "Syntax", ""],
        };
        string[] lines = ["Error", .. message];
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
    /// The menu math, that of the data editor, or that of the statistics: the tabs in the first line, the open one inverted, then three items as in
    /// RECALL VAR (p. 23, 35).
    /// </summary>
    /// <param name="tab">The open tab, counted from 0.</param>
    /// <param name="namesChoice">For tests, <c>›</c> stands before the chosen item, as in the menus of the data editor and of the statistics.</param>
    /// <returns>For tests, the open tab stands in <c>[ ]</c>.</returns>
    public static Ti30xScreen TabMenu(
        Picture picture, IReadOnlyList<MenuTab> tabs, int tab, ListChoice choice, bool second, bool namesChoice = false)
    {
        var titles = new List<string>();
        var left = 0;
        for (var i = 0; i < tabs.Count; i++)
        {
            var title = tabs[i].Title;
            var width = DotFont.Large.DrawText(picture, DotFont.InPlaces(title), left, 0);
            if (i == tab)
            {
                picture.Invert(left, 0, width, LineHeight);
            }

            titles.Add(i == tab ? $"[{title}]" : title);
            left += width + DotFont.Large.Width;
        }

        return Fixed(picture, [string.Join(' ', titles), .. Items(picture, tabs[tab].Labels, choice, namesChoice)], second);
    }

    /// <summary>
    /// The setup screen of the statistics in the characters of the data editor: the title inverted, a row for each choice
    /// with its set item inverted, and CALC, inverted if it is chosen (section Measures of the setup screen). That of a
    /// regression has no title, so its rows begin at the top, and its equation stands beside CALC (section Measures of the
    /// regression setup screen). A line under an item shows the chosen place (own choice).
    /// </summary>
    /// <returns>For tests, a set item stands in <c>[ ]</c>, and <c>›</c> before the chosen place.</returns>
    public static Ti30xScreen Setup(Picture picture, StatSetup setup, bool second)
    {
        var font = DotFont.Editor;
        var texts = new List<string>();
        if (setup.Title is { } title)
        {
            font.DrawText(picture, title, 0, 0);
            picture.Invert(0, 0, title.Length * font.Width, font.Height);
            texts.Add(title);
        }

        font.Draw(picture, '↑', Width - font.Width, 0);
        var firstTop = texts.Count * SetupRowStep;
        for (var i = 0; i < setup.Rows.Count; i++)
        {
            var row = setup.Rows[i];
            var top = firstTop + (i * SetupRowStep);
            font.DrawText(picture, row.Variable, SetupVariableLeft, top);
            var name = row.Label.TrimEnd(':');
            font.DrawText(picture, name, SetupLabelLeft + (name.Length * font.Width) > SetupColonLeft ? SetupLongLabelLeft : SetupLabelLeft, top);
            font.Draw(picture, ':', SetupColonLeft, top);
            var labels = new List<string> { row.Variable + row.Label };
            for (var item = 0; item < row.Items.Length; item++)
            {
                var label = row.Items[item];
                var (left, start, width) = SetupItemPlace(label, item);
                font.DrawText(picture, label, left, top);
                if (item == row.SetItem)
                {
                    picture.Invert(start, top, width, font.Height);
                    label = $"[{label}]";
                }

                if (setup.Row == i && setup.Item == item)
                {
                    // In an inverted item, a free row sets the line apart.
                    for (var column = start; column < start + width; column++)
                    {
                        picture.Set(column, top + font.Height - 2, isSet: false);
                    }

                    picture.Fill(start, top + font.Height - 1, width, 1);
                    label = $"›{label}";
                }

                labels.Add(label);
            }

            texts.Add(string.Join(' ', labels));
        }

        const string calculate = "CALC";
        var calculateWidth = calculate.Length * font.Width;
        var calculateTop = Ti30xScreen.Height - font.Height;
        font.DrawText(picture, calculate, Width - calculateWidth, calculateTop);
        if (setup.IsOnCalc)
        {
            picture.Invert(Width - calculateWidth, calculateTop, calculateWidth, font.Height);
        }

        var calculateText = setup.IsOnCalc ? $"›{calculate}" : calculate;
        if (setup.Equation is { } equation)
        {
            font.DrawText(picture, equation, SetupEquationLeft, calculateTop);
            calculateText = $"{equation} {calculateText}";
        }

        texts.Add(calculateText);
        texts[0] += " ↑";
        return Fixed(picture, [.. texts], second);
    }

    /// <summary>
    /// Where an item of the setup screen begins, and the columns of its highlight. The lists end below each other, so ONE
    /// begins further left; its highlight and that of NO begin a column before the text. f(x) and g(x) are inverted up to the
    /// last dot of their parenthesis.
    /// </summary>
    private static (int Left, int Start, int Width) SetupItemPlace(string label, int item)
    {
        var width = label.Length * DotFont.Editor.Width;
        var left = SetupItemsLeft + (item * SetupItemStep) - (width - (SetupItemLength * DotFont.Editor.Width));
        return label switch
        {
            "NO" or "ONE" => (left, left - 1, width + 1),
            "f(x)" => (SetupItemsLeft + SetupItemStep, SetupItemsLeft + SetupItemStep, width - 3),
            "g(x)" => (SetupSecondFunctionLeft, SetupSecondFunctionLeft, width - 3),
            _ => (left, left, width),
        };
    }

    /// <summary>
    /// StatVars: the calculation with its lists, inverted, then three of its values <c>n:name=value</c>, cut off at the end
    /// of the line without ▸ (p. 35 to 38).
    /// </summary>
    public static Ti30xScreen StatVars(
        Picture picture, string title, Statistics statistics, NumberFormat format, ListChoice choice, bool second)
    {
        var font = DotFont.Large;
        font.DrawText(picture, title, 0, 0);
        picture.Invert(0, 0, title.Length * font.Width, LineHeight);

        // Before the name stand the number and its colon.
        var items = statistics.Values.Select(value => value.IsFunction
            ? value.Name
            : $"{value.Name}={StatFormat.Of(value, format, (Width / font.Width) - 3 - DotFont.InPlaces(value.Name).Length)}").ToList();
        return Fixed(picture, [title, .. Items(picture, items, choice, namesChoice: true)], second);
    }

    /// <summary>
    /// The data editor: four rows of the three lists, the highlighted cell inverted, and below a line the edit line with the
    /// name of this cell and its value (section Data editor and its measures). In a list with a formula, the name is inverted;
    /// while a formula is typed, the whole column is, and the edit line begins with a lock (section List formulas).
    /// </summary>
    /// <param name="editLine">The entry while the cell or the formula is being changed, with its cursor; null while the cell is highlighted.</param>
    /// <param name="isFormula">The edit line holds the formula of the highlighted column.</param>
    /// <returns>For tests, <c>›</c> stands before each cell of the inverted column, and an inverted name in <c>[ ]</c>.</returns>
    public static Ti30xScreen Data(
        Picture picture, DataEditor data, NumberFormat format, Entry? editLine, bool isFormula, bool second, bool cursorFull, bool multiTap)
    {
        var font = DotFont.Editor;
        var texts = new List<string>();
        for (var row = 0; row < DataEditor.RowsShown; row++)
        {
            var place = data.Top + row;
            var cells = new string[DataEditor.ListCount];
            for (var list = 0; list < cells.Length; list++)
            {
                var values = data.Lists[list];
                var isDashes = place == values.Count && place < DataEditor.LargestLength;
                var cell = place < values.Count ? CellFormat.Of(values[place], format) : isDashes ? new string('-', CellFormat.Characters) : "";
                var left = list switch { 0 => 0, 1 => SecondListLine + 1, _ => ThirdListLine + 1 };
                var width = DrawCell(picture, cell, left, row * font.Height);
                cells[list] = InTestForm(cell);
                if (isFormula && list == data.List)
                {
                    picture.Invert(left + 1, row * font.Height, FormulaColumnWidth, font.Height);
                    cells[list] = $"›{cells[list]}";
                }
                else if (list == data.List && place == data.Place)
                {
                    picture.Invert(left, row * font.Height, isDashes ? width : CellWidth, font.Height);
                    cells[list] = $"›{cells[list]}";
                }
            }

            texts.Add(string.Join('|', cells));
        }

        picture.Fill(SecondListLine, 0, 1, ListLinesHeight);
        picture.Fill(ThirdListLine, 0, 1, ListLinesHeight);
        picture.Fill(0, ListLinesHeight, Width, 1);

        var listName = Symbol.OfList(data.List);
        var name = isFormula ? $"🔒{listName}=" : $"{listName}({data.Place + 1})=";
        Ti30xCursor? cursor = null;
        if (editLine is not null)
        {
            var layout = new Layout(editLine.Row, editLine.Place, editLine.IsInserting, isClassic: true);
            var nameBox = isFormula ? Layout.Join(LockBox(font), Layout.Text($"{listName}=", font)) : Layout.Text(name, font);
            var box = Layout.Join(nameBox, layout.Row(editLine.Top, font));
            var line = EntryLine(layout, box, name + editLine.Top.ToText(), font);
            line.Draw(picture, EditLineTop);
            texts.Add(line.Text);
            cursor = layout.CursorArea is { } area ? CreateCursor(area, layout.CursorForm) : null;
        }
        else
        {
            // As a result on the home screen, in one line (own choice).
            var value = data.Value is { } result ? ClassicForm.Of(result.In(format).Shown) : new Row();
            var nameBox = data.IsProtected ? InvertedName(name, font) : Layout.Text(name, font);
            var box = Layout.Join(nameBox, new Layout(isClassic: true).Row(value, font));
            DrawCut(picture, box, 0, EditLineTop, font.Up, font.Height, font);
            texts.Add((data.IsProtected ? $"[{name}]" : name) + InTestForm(value.ToText()));
        }

        return new Ti30xScreen(
            picture.Dots, texts, cursor, second, MoreAbove: false, MoreBelow: false, cursorFull, multiTap, ListMarks: true);
    }

    private static Box LockBox(DotFont font) =>
        new(LockWidth, font.Up, font.Down, (picture, left, middle) => DotFont.DrawLock(picture, left, middle - font.Up));

    /// <summary>The name of a cell of a list with a formula, inverted; its parentheses are narrower than other characters.</summary>
    private static Box InvertedName(string name, DotFont font)
    {
        var width = name.Sum(WidthOf);
        return new Box(width, font.Up, font.Down, (picture, left, middle) =>
        {
            var x = left;
            foreach (var character in name)
            {
                // The dots of a parenthesis stand in the middle of its character, so both sides lose one column.
                font.Draw(picture, character, x - ((font.Width - WidthOf(character)) / 2), middle - font.Up);
                x += WidthOf(character);
            }

            picture.Invert(left, middle - font.Up, width, font.Height);
        });

        int WidthOf(char character) => character is '(' or ')' ? NameParenthesisWidth : font.Width;
    }

    /// <summary>Draws the characters of a cell; the point takes only four columns (p. 41).</summary>
    /// <returns>The width.</returns>
    private static int DrawCell(Picture picture, string text, int left, int top)
    {
        var font = DotFont.Editor;
        var x = left;
        foreach (var character in text)
        {
            if (character == '.')
            {
                // Its dots are the second and the third column of the character.
                font.Draw(picture, character, x - 1, top);
                x += CellPointWidth;
            }
            else
            {
                font.Draw(picture, character, x, top);
                x += font.Width;
            }
        }

        return x - left;
    }

    /// <summary>The signs of a number as tests write them.</summary>
    private static string InTestForm(string text) => text.Replace('⁻', '-').Replace('ᴇ', 'E');

    /// <summary>
    /// The three items shown of a longer menu, below its title, of which the chosen one has its number inverted (p. 12).
    /// The colon of the last item shown is ↓ while more follow (p. 12, 23, D28), that of the first one ↑ while more lie
    /// above (own choice). From the tenth item on, a blank stands in place of the number (p. 40).
    /// </summary>
    /// <param name="namesChoice">For tests, <c>›</c> stands before the chosen item.</param>
    /// <returns>The lines for tests, an item written whole.</returns>
    private static List<string> Items(Picture picture, IReadOnlyList<string> items, ListChoice choice, bool namesChoice = false)
    {
        var font = DotFont.Large;
        var texts = new List<string>();
        for (var line = 1; line <= MenuItems; line++)
        {
            var item = choice.Top + line - 1;
            var mark = line == 1 && choice.Top > 0 ? '↑' : line == MenuItems && item < items.Count - 1 ? '↓' : ':';
            var shown = $"{(item < LargestItemNumber ? $"{item + 1}" : " ")}{mark}{items[item]}";
            var places = DotFont.InPlaces(shown);
            var lineTop = line * LineHeight;
            if (places.Length > Width / font.Width)
            {
                // The exponent stays visible: without it, 6.666666667ᴇ⁻1 would look like 6.67 (own choice of story 11).
                var exponent = places.IndexOf('ᴇ', StringComparison.Ordinal) is >= 0 and var start ? places[start..] : "";
                font.DrawText(picture, $"{places[..((Width / font.Width) - 1 - exponent.Length)]}▸{exponent}", 0, lineTop);
            }
            else
            {
                font.DrawText(picture, places, 0, lineTop);
            }

            texts.Add((namesChoice && item == choice.Item ? "›" : "") + InTestForm(shown));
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
    /// <param name="slash">The slash of a fraction: the thin one, or the thick one of a cell of the data editor (p. 47).</param>
    internal static string OneLine(Row row, string slash = "/") => string.Concat(row.Items.Select(item => item switch
    {
        FractionTemplate fraction => $"{Part(fraction.Numerator, slash)}{slash}{Part(fraction.Denominator, slash)}",
        MixedTemplate mixed => $"{OneLine(mixed.Whole)}{Symbol.MixedSpace}{Part(mixed.Numerator, slash)}{slash}{Part(mixed.Denominator, slash)}",
        RootTemplate { Index: null } root => $"√{Part(root.Radicand, slash)}",
        PowerTemplate power => $"{Symbol.Power}{OneLine(power.Exponent)}",
        Symbol { Text: Symbol.Multiply } => "*",
        Symbol { Text: Symbol.Subtract } => "-",
        Symbol { Text: Symbol.Exponent } => "ᴇ",
        Symbol symbol => symbol.Text,
        _ => throw new ArgumentOutOfRangeException(nameof(row), "A result has no such template."),
    }));

    /// <summary>A part with a sign between its terms stands in parentheses.</summary>
    private static string Part(Row row, string slash)
    {
        var text = OneLine(row, slash);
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
    /// <param name="placeFont">The font of the line; without it the normal one.</param>
    private static void DrawCut(Picture picture, Box box, int left, int top, int up, int height, DotFont? placeFont = null)
    {
        box.DrawAt(picture, left, top + up);
        if (box.Width <= Width)
        {
            return;
        }

        var font = placeFont ?? DotFont.Large;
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
    /// <param name="box">The line, laid out by <paramref name="layout"/>.</param>
    private static Line EntryLine(Layout layout, Box box, string text, DotFont font)
    {
        var up = Math.Max(font.Up, box.Up);
        var height = up + Math.Max(font.Down, box.Down);
        box.DrawAt(Picture.None, 0, up);
        var offset = layout.CursorArea is { } area ? Math.Max(0, area.Left + area.Width - Width) : 0;
        return new Line(height, text, null, (picture, top) => box.DrawAt(picture, -offset, top + up));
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
