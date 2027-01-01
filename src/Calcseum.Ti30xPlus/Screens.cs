using System.Collections.Immutable;

namespace Calcseum.Ti30xPlus;

/// <summary>
/// Draws the screens: the home screen with the history, the data editor, an error, the menus RESET, RECALL VAR, CLEAR VAR,
/// RANDOM, MODE, math, those of the data editor and of the statistics, the setup screen, StatVars, the pages of OPS and of DISTR, and MEMORY CLEARED. The function table has a file of its own, with the page of the stored operation, and so do the constants and conversions. The calculator adds the signs of the modes.
/// </summary>
internal static partial class Screens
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

    /// <summary>The free place between the counter of 2nd [op] and the result (section Measures of the stored operation).</summary>
    private const int CounterSpace = 12;

    /// <summary>The upright lines beside L2 and L3 and the line across above the edit line (section Measures of the data editor).</summary>
    private const int SecondListLine = 63;
    private const int ThirdListLine = 128;
    private const int ListLinesHeight = 50;
    private const int EditLineTop = 52;

    /// <summary>The columns that the highlight of a value covers, and those of the point in a cell.</summary>
    private const int CellWidth = 62;
    private const int NarrowPointWidth = 4;

    /// <summary>The columns of a blank in a page of OPS or of DISTR (sections Measures of the list formulas and of OPS).</summary>
    private const int NarrowBlankWidth = 5;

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
    /// The pages of OPS, with the rows of the setup screen (section Measures of OPS): the first list on them, the fields of a
    /// sequence with their colons, and the sum.
    /// </summary>
    private const int FillListsLeft = 82;
    private const int ChoiceLabelGap = 4;
    private const int ListsLeft = 77;
    private const int FieldColonLeft = 67;
    private const int FieldLeft = 72;
    private const int FieldEnd = 184;
    private const int TotalLeft = 91;
    private const int EllipsisLeft = 183;

    /// <summary>Where No and the eight variables of STORE begin.</summary>
    private static readonly ImmutableArray<int> StoreLefts = [52, 76, 92, 106, 120, 135, 149, 164, 178];

    /// <summary>
    /// The pages of DISTR (section Measures of the distributions): the narrow characters of a title, which make its measured
    /// width, the labels of the lists with the first list, and where SINGLE, LIST, and ALL begin.
    /// </summary>
    private const int TitleIWidth = 7;
    private const int TitleLWidth = 6;
    private const int SourceLabelLeft = 17;
    private const int TargetLabelLeft = 1;
    private const int DistributionListsLeft = 70;
    private static readonly ImmutableArray<int> RangeLefts = [23, 79, 119];

    /// <summary>
    /// The history and the entry, from the top; the oldest content moves out at the top, also by a part of a line
    /// (p. 8, 13). Directly after 2nd [op], no empty line stands below its result (p. 45). In the history, the marked entry or result is shown inverted and kept in view (own choice).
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
        if (!entry.IsEmpty || marked is not null || pairs is not [.., { Count: not null }])
        {
            lines.Add(EntryLine(layout, layout.Row(entry.Top, DotFont.Large), entry.Top.ToText(), DotFont.Large));
        }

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
        // A message of one line stands in line 3, a longer one begins in line 2.
        string[] message = error switch
        {
            Ti30xError.Area => ["", "Enter 0≤area≤1", ""],
            Ti30xError.Argument => ["", "Argument", ""],
            Ti30xError.Bounds => ["Bounds:", "Enter", "LOWER≤UPPER"],
            Ti30xError.Break => ["", "Break", ""],
            Ti30xError.ChangeMode => ["Change mode", "to DEC.", ""],
            Ti30xError.Deviation => ["", "Enter sigma>0", ""],
            Ti30xError.DimensionMismatch => ["Dimension", "mismatch", ""],
            Ti30xError.DivisionByZero => ["Division", "by 0", ""],
            Ti30xError.Domain => ["", "Domain", ""],
            Ti30xError.ExpressionTooLong => ["Expression", "is too long", ""],
            Ti30xError.Formula => ["", "Formula", ""],
            Ti30xError.Frequency => ["Frequency:", "Enter FREQ≥0", ""],
            Ti30xError.InputMustBeReal => ["Input", "must be Real", ""],
            Ti30xError.InvalidDataType => ["Invalid", "data type", ""],
            Ti30xError.InvalidFunction => ["Invalid", "function", ""],
            Ti30xError.ListDimension => ["List Dimension", ListOperation.ListLengths, ""],
            Ti30xError.Mean => ["Mean:", "Enter mu>0", ""],
            Ti30xError.MemoryLimit => ["Memory limit", "reached", ""],
            Ti30xError.NothingCalculated => ["Calculate", "1-Var,2-Var Stat", "or a regression."],
            Ti30xError.OperationNotDefined => ["[2nd][set op]:", "Operation", "is not defined."],
            Ti30xError.Overflow => ["", "Overflow", ""],
            Ti30xError.Probability => ["Probability:", "Enter 0≤p≤1", ""],
            Ti30xError.Statistics => ["", "Statistics", ""],
            Ti30xError.StepSize => ["Step size must", "not be 0.", ""],
            Ti30xError.Trials => ["TRIALS:", "Enter 0≤n≤49", ""],
            Ti30xError.WholeNumber => ["Input must be", "non-negative", "Integer"],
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
        var items = variables.Select((result, item) => $"{Symbol.Variables[item]}={OneLine(result.Shown)}").ToList();
        return TitledMenu(picture, "RECALL VAR", items, choice, second);
    }

    /// <summary>COMPLEX: the title inverted, then three of its eight items as in RECALL VAR (Own choices of story 5: Menu).</summary>
    /// <returns>For tests, <c>›</c> stands before the chosen item.</returns>
    public static Ti30xScreen ComplexMenu(Picture picture, ListChoice choice, bool second) =>
        TitledMenu(picture, "COMPLEX", Ti30xPlus.ComplexMenu.Labels, choice, second, namesChoice: true);

    /// <summary>A menu with one inverted title and three of its items, as RECALL VAR, FUNCTION TABLE, and CONVERSIONS.</summary>
    /// <param name="namesChoice">For tests, <c>›</c> stands before the chosen item.</param>
    private static Ti30xScreen TitledMenu(
        Picture picture, string title, IReadOnlyList<string> items, ListChoice choice, bool second, bool namesChoice = false)
    {
        DotFont.Large.DrawText(picture, title, 0, 0);
        picture.Invert(0, 0, title.Length * DotFont.Large.Width, LineHeight);
        return Fixed(picture, [title, .. Items(picture, items, choice, namesChoice)], second);
    }

    /// <summary>
    /// The menu math, that of the data editor, that of the statistics, or that of the constants: the tabs in the first line, the open one inverted, then three items as in
    /// RECALL VAR (p. 23, 35).
    /// </summary>
    /// <param name="tab">The open tab, counted from 0.</param>
    /// <param name="namesChoice">For tests, <c>›</c> stands before the chosen item, as in the menus of the data editor and of the statistics.</param>
    /// <param name="signs">The signs before the items of the constants, the same in each tab.</param>
    /// <returns>For tests, the open tab stands in <c>[ ]</c>.</returns>
    public static Ti30xScreen TabMenu(
        Picture picture, IReadOnlyList<MenuTab> tabs, int tab, ListChoice choice, bool second, bool namesChoice = false,
        IReadOnlyList<string>? signs = null)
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

        return Fixed(picture, [string.Join(' ', titles), .. Items(picture, tabs[tab].Labels, choice, namesChoice, signs)], second);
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
                labels.Add(DrawSetupItem(
                    picture, label, left, start, width, top, isSet: item == row.SetItem, isChosen: setup.Row == i && setup.Item == item));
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

    /// <summary>An item of a setup screen, of a page of OPS or of DISTR, or of TABLE SETUP, inverted if it is set, with a line under it if it is chosen.</summary>
    /// <param name="left">Where the text begins.</param>
    /// <param name="start">The first column of the highlight and of the line, whose width is given.</param>
    /// <returns>The item for tests, with <c>[ ]</c> and <c>›</c>.</returns>
    private static string DrawSetupItem(
        Picture picture, string label, int left, int start, int width, int top, bool isSet, bool isChosen)
    {
        var font = DotFont.Editor;
        DrawNarrow(picture, label, left, top);
        var text = label;
        if (isSet)
        {
            picture.Invert(start, top, width, font.Height);
            text = $"[{text}]";
        }

        if (isChosen)
        {
            // In an inverted item, a free row sets the line apart.
            for (var column = start; column < start + width; column++)
            {
                picture.Set(column, top + font.Height - 2, isSet: false);
            }

            picture.Fill(start, top + font.Height - 1, width, 1);
            text = $"›{text}";
        }

        return text;
    }

    /// <summary>
    /// A page of OPS or of DISTR, or TABLE SETUP, in the characters of the data editor (sections OPS, Distributions, and Function table with their measures): the
    /// title inverted, if there is one, then rows of items or fields, and a last line. The line that calculates or stores is
    /// inverted if it is chosen. ↓ shows that a page follows.
    /// </summary>
    /// <param name="editLine">The opened field with its cursor; null while no field is opened.</param>
    /// <returns>For tests, a set item stands in <c>[ ]</c>, and <c>›</c> before the chosen item, field, or line.</returns>
    public static Ti30xScreen Page(
        Picture picture, SetupPages pages, NumberFormat format, Entry? editLine, bool second, bool cursorFull, bool multiTap)
    {
        var font = DotFont.Editor;
        var texts = new List<string>();
        var top = 0;
        if (pages.Title is { } title)
        {
            picture.Invert(0, 0, DrawTitle(picture, title, pages), font.Height);
            texts.Add(title);
            top += SetupRowStep;
        }

        if (pages.Result is { } result)
        {
            var width = DrawNarrow(picture, pages.ResultName, 0, top);
            texts.Add(pages.ResultName + (pages is ListOperation
                ? DrawTotal(picture, result, format, top)
                : DrawValue(picture, result, format, width, top)));
            top += SetupRowStep;
        }

        Ti30xCursor? cursor = null;
        for (var row = 0; row < pages.Rows.Length; row++, top += SetupRowStep)
        {
            var isChosen = pages.Row == row;
            switch (pages.Rows[row])
            {
                case ChoiceRow choice:
                    texts.Add(DrawChoice(picture, choice, isChosen ? pages.Item : null, top));
                    break;
                case FieldRow field:
                    var (text, place) = DrawField(picture, field, isChosen, editLine, top);
                    texts.Add(text);
                    cursor ??= place;
                    break;
                case NextPageRow next:
                    texts.Add(DrawNextPageRow(picture, next, isChosen));
                    break;
                case ActionRow action:
                    texts.Add(DrawAction(picture, action, isChosen));
                    break;
            }
        }

        font.Draw(picture, '↑', Width - font.Width, 0);
        texts[0] += " ↑";
        if (pages.HasNextPage)
        {
            font.Draw(picture, '↓', Width - font.Width, Ti30xScreen.Height - font.Height);
            texts[^1] += " ↓";
        }

        return new Ti30xScreen(picture.Dots, texts, cursor, second, MoreAbove: false, MoreBelow: false, cursorFull, multiTap);
    }

    /// <summary>
    /// The title of a page. In that of a distribution, i and l are narrower and a blank is as wide as a character: Binomialpdf
    /// has 84 dots and Binomialpdf LIST 124 (section Measures of the distributions). That of TABLE SETUP has such a blank too, and one more
    /// column (section Measures of the function table).
    /// </summary>
    /// <returns>The width of the highlight.</returns>
    private static int DrawTitle(Picture picture, string title, SetupPages pages)
    {
        if (pages is TableSetup)
        {
            return DotFont.Editor.DrawText(picture, title, 0, 0) + 1;
        }

        if (pages is not DistributionSetup)
        {
            return DrawNarrow(picture, title, 0, 0);
        }

        var left = 0;
        foreach (var character in title)
        {
            DotFont.Editor.Draw(picture, character, left, 0);
            left += character switch { 'i' => TitleIWidth, 'l' => TitleLWidth, _ => DotFont.Editor.Width };
        }

        return left;
    }

    /// <summary>A row of items: three lists, STORE with No and the variables, or SINGLE, LIST, and ALL.</summary>
    /// <param name="chosen">The chosen item; null in a row that is not chosen.</param>
    private static string DrawChoice(Picture picture, ChoiceRow choice, int? chosen, int top)
    {
        if (choice.Label.Length == 0)
        {
            return DrawTableModes(picture, choice, chosen, top);
        }

        // A label without a measured place ends before the first item.
        var (lefts, labelLeft) = choice.Label switch
        {
            "STORE:" => (StoreLefts, null),
            "x:" => (RangeLefts, 0),
            "xLIST:" => (ListsFrom(DistributionListsLeft), SourceLabelLeft),
            "SAVE TO:" => (ListsFrom(DistributionListsLeft), TargetLabelLeft),
            "FILL LIST:" => (ListsFrom(FillListsLeft), null),
            _ => (ListsFrom(ListsLeft), (int?)null),
        };
        DrawNarrow(picture, choice.Label, labelLeft ?? lefts[0] - ChoiceLabelGap - NarrowWidth(choice.Label), top);
        var labels = new List<string> { choice.Label };
        for (var item = 0; item < choice.Items.Length; item++)
        {
            var label = choice.Items[item];

            // Where the arrow keys set the item at once, the highlight shows it alone, as on p. 41.
            var isLined = chosen == item && !choice.SetsAtOnce;
            var text = DrawSetupItem(
                picture, label, lefts[item], lefts[item], label.Length * DotFont.Editor.Width, top, isSet: item == choice.SetItem, isLined);
            labels.Add(chosen == item && !isLined ? $"›{text}" : text);
        }

        return string.Join(' ', labels);

        static ImmutableArray<int> ListsFrom(int left) => [left, left + SetupItemStep, left + (2 * SetupItemStep)];
    }

    /// <summary>
    /// The last row of the first page of a sequence, at the left of the last line, with a line under it if it is chosen (own
    /// choice).
    /// </summary>
    private static string DrawNextPageRow(Picture picture, NextPageRow row, bool isChosen)
    {
        var top = Ti30xScreen.Height - DotFont.Editor.Height;
        var width = DrawNarrow(picture, row.Text, 0, top);
        if (isChosen)
        {
            picture.Fill(0, top + DotFont.Editor.Height - 1, width, 1);
        }

        return isChosen ? $"›{row.Text}" : row.Text;
    }

    /// <summary>SORT, CALC, SEQUENCE FILL, or DONE at the right of the last line, inverted if it is chosen.</summary>
    private static string DrawAction(Picture picture, ActionRow action, bool isChosen)
    {
        var height = DotFont.Editor.Height;
        var top = Ti30xScreen.Height - height;
        var width = NarrowWidth(action.Label);
        DrawNarrow(picture, action.Label, Width - width, top);
        if (isChosen)
        {
            // The highlights of DONE and SEQUENCE FILL begin a column before the text, as that of ONE does.
            var margin = action.Label is "DONE" or "SEQUENCE FILL" ? 1 : 0;
            picture.Invert(Width - width - margin, top, width + margin, height);
        }

        return isChosen ? $"›{action.Label}" : action.Label;
    }

    /// <summary>
    /// A field with its name. In a sequence, the colons stand below each other, and EXPR and STEP SIZE begin at the first
    /// column; in a distribution, each name does, and the text follows its equals sign. The chosen field shows its cursor, at
    /// the start of its text until it is opened, and scrolls; every other one is cut off with ▸ (own choice).
    /// </summary>
    private static (string Text, Ti30xCursor? Cursor) DrawField(
        Picture picture, FieldRow field, bool isChosen, Entry? editLine, int top)
    {
        var font = DotFont.Editor;
        int left;
        if (field.Name[^1] == ':')
        {
            var name = field.Name[..^1];
            var isWide = name is "EXPR IN x" or "STEP SIZE";
            DrawNarrow(picture, name, isWide ? 0 : FieldColonLeft - NarrowWidth(name), top);
            DrawNarrow(picture, ":", FieldColonLeft, top);
            left = FieldLeft;
        }
        else
        {
            left = DrawNarrow(picture, field.Name, 0, top);
        }

        // Its own picture cuts the text off at both ends.
        var text = isChosen && editLine is not null ? editLine.Top : field.Text;
        var part = new Picture(FieldEnd - left, font.Height);
        Ti30xCursor? cursor = null;
        if (isChosen)
        {
            var layout = editLine is null
                ? new Layout(text, isClassic: true)
                : new Layout(editLine.Row, editLine.Place, editLine.IsInserting, isClassic: true);
            EntryLine(layout, layout.Row(text, font), "", font).Draw(part, 0);
            cursor = layout.CursorArea is { } area
                ? CreateCursor(area with { Left = left + area.Left, Top = top + area.Top }, layout.CursorForm)
                : null;
        }
        else
        {
            DrawCut(part, new Layout(isClassic: true).Row(text, font), 0, 0, font.Up, font.Height, font);
        }

        picture.Draw(part, left, top);
        return ($"{(isChosen ? "›" : "")}{field.Name}{text.ToText()}", cursor);
    }

    /// <summary>
    /// The value of a distribution with all of its 13 digits in NORMAL and FLOAT: a small one, whose zeros behind the point
    /// leave no room, with an exponent (own choice).
    /// </summary>
    /// <param name="left">Where the value begins, right behind the equals sign.</param>
    /// <returns>What is shown, for tests.</returns>
    private static string DrawValue(Picture picture, Ti30xResult result, NumberFormat format, int left, int top)
    {
        var number = result.Answer.Number;
        var text = InDotFont(format == default ? StatFormat.AllDigits(number) : format.Format(number));
        if (format == default && NarrowWidth(text) > Width - left)
        {
            text = InDotFont(StatFormat.WithExponent(number));
        }

        // 13 digits with two signs are 4 dots too wide: the free side of the short first sign moves under the equals sign.
        DrawNarrow(picture, text, Math.Min(left, Width - NarrowWidth(text)), top);
        return InTestForm(text);
    }

    /// <summary>
    /// The sum in one line: a decimal one with all of its 13 digits in NORMAL and FLOAT, else as in the edit line. … stands
    /// for what does not fit, before the exponent if there is one (p. 41; own choice).
    /// </summary>
    /// <returns>What is shown, for tests.</returns>
    private static string DrawTotal(Picture picture, Ti30xResult total, NumberFormat format, int top)
    {
        var isWhole = !total.IsExact && format == default;
        var text = isWhole
            ? InDotFont(StatFormat.AllDigits(total.Answer.Number))
            : OneLine(ClassicForm.Of(total.In(format).Shown));
        if (isWhole && !Fits(text) && Cut(text).Digits.AsSpan().IndexOfAnyInRange('1', '9') < 0)
        {
            // As in StatVars, a value is not shown as 0 if it is none.
            text = InDotFont(StatFormat.WithExponent(total.Answer.Number));
        }

        if (Fits(text))
        {
            DrawNarrow(picture, text, TotalLeft, top);
            return InTestForm(text);
        }

        var (cut, exponent, ellipsisLeft) = Cut(text);
        DrawNarrow(picture, cut, TotalLeft, top);
        DotFont.Editor.Draw(picture, '…', ellipsisLeft, top);
        DrawNarrow(picture, exponent, ellipsisLeft + DotFont.Editor.Width, top);
        return InTestForm($"{cut}…{exponent}");

        static bool Fits(string text) => NarrowWidth(text) <= Width - TotalLeft;

        static (string Digits, string Exponent, int EllipsisLeft) Cut(string text)
        {
            var exponent = text.IndexOf('ᴇ', StringComparison.Ordinal) is >= 0 and var start ? text[start..] : "";
            var ellipsisLeft = EllipsisLeft - NarrowWidth(exponent);
            var cut = text[..^exponent.Length];
            while (TotalLeft + NarrowWidth(cut) > ellipsisLeft)
            {
                cut = cut[..^1];
            }

            return (cut, exponent, ellipsisLeft);
        }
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
                var width = DrawNarrow(picture, cell, left, row * font.Height);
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

        DrawColumnLines(picture);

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

    /// <summary>The two upright lines and the one above the edit line, which the function table has too.</summary>
    private static void DrawColumnLines(Picture picture)
    {
        picture.Fill(SecondListLine, 0, 1, ListLinesHeight);
        picture.Fill(ThirdListLine, 0, 1, ListLinesHeight);
        picture.Fill(0, ListLinesHeight, Width, 1);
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

    /// <summary>
    /// Draws a text in which the point and the colon take only four columns and a blank five, as in a cell and in the pages of
    /// OPS (p. 41, 48).
    /// </summary>
    /// <returns>The width.</returns>
    private static int DrawNarrow(Picture picture, string text, int left, int top)
    {
        var font = DotFont.Editor;
        var x = left;
        foreach (var character in text)
        {
            // The dots of a point and of a colon are the second and the third column of the character.
            font.Draw(picture, character, character is '.' or ':' ? x - 1 : x, top);
            x += NarrowWidth(character);
        }

        return x - left;
    }

    private static int NarrowWidth(string text) => text.Sum(NarrowWidth);

    private static int NarrowWidth(char character) => character switch
    {
        '.' or ':' => NarrowPointWidth,
        ' ' => NarrowBlankWidth,
        _ => DotFont.Editor.Width,
    };

    /// <summary>A number with the signs of the dot font.</summary>
    private static string InDotFont(string number) => number.Replace('-', '⁻').Replace('E', 'ᴇ');

    /// <summary>The signs of a number as tests write them.</summary>
    private static string InTestForm(string text) => string.Concat(text.Select(character => character switch
    {
        '⁻' => "-",
        'ᴇ' => "E",
        _ => $"{new Symbol($"{character}").HexDigit ?? character}",
    }));

    /// <summary>
    /// The three items shown of a longer menu, below its title, of which the chosen one has its number inverted (p. 12).
    /// The colon of the last item shown is ↓ while more follow (p. 12, 23, D28), that of the first one ↑ while more lie
    /// above (own choice). From the tenth item on, a blank stands in place of the number (p. 40).
    /// </summary>
    /// <param name="namesChoice">For tests, <c>›</c> stands before the chosen item.</param>
    /// <param name="signs">The small signs that stand before the items of the constants.</param>
    /// <returns>The lines for tests, an item written whole.</returns>
    private static List<string> Items(
        Picture picture, IReadOnlyList<string> items, ListChoice choice, bool namesChoice = false, IReadOnlyList<string>? signs = null)
    {
        var font = DotFont.Large;
        var texts = new List<string>();
        for (var line = 1; line <= MenuItems; line++)
        {
            var item = choice.Top + line - 1;
            var mark = line == 1 && choice.Top > 0 ? '↑' : line == MenuItems && item < items.Count - 1 ? '↓' : ':';
            var number = $"{(item < LargestItemNumber ? $"{item + 1}" : " ")}{mark}";
            var shown = $"{number}{(signs is null ? "" : $"{signs[item]} ")}{items[item]}";
            var places = DotFont.InPlaces(shown);
            var lineTop = line * LineHeight;
            if (signs is not null)
            {
                font.DrawText(picture, number, 0, lineTop);
                Layout.SmallText(signs[item]).DrawAt(picture, ConstantSignLeft, lineTop + font.Up);
                font.DrawText(picture, items[item], ConstantLabelLeft, lineTop);
            }
            else if (places.Length > Width / font.Width)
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

    /// <summary>The empty display of the calculator that is off (Own choices of story 6).</summary>
    public static Ti30xScreen Off(Picture picture) => Fixed(picture, ["off"], second: false) with { IsOff = true };

    private static Ti30xScreen Fixed(Picture picture, string[] lines, bool second) =>
        new(picture.Dots, lines, null, second, MoreAbove: false, MoreBelow: false, CursorFull: false);

    /// <summary>
    /// An entry and its result: in one line if there is room, else the result at the right of the next line. An entry
    /// that is too long is cut off with ▸ at the right (p. 24), and so are prime factors (own choice). The counter of 2nd [op]
    /// takes room as a part of the result; if both are wider than a line, only the result is shown (own choice).
    /// </summary>
    /// <param name="markedEntry">True if the entry is marked, false if the result is, null if neither.</param>
    private static void AddPair(List<Line> lines, HistoryPair pair, bool? markedEntry)
    {
        var entry = new Layout(isClassic: pair.IsClassic).Row(pair.Entry, DotFont.Large);
        var result = Layout.Result(pair.Result);
        var text = pair.Entry.ToText();
        var resultText = pair.Result.Text;
        var resultWidth = Math.Min(result.Width, Width);
        if (pair.Count is { } count)
        {
            var counter = $"n={count}";
            var counted = Layout.Join(Counter(counter), result);
            if (counted.Width <= Width)
            {
                (result, resultText) = (counted, $"{counter} {resultText}");
            }
        }

        var shownWidth = Math.Min(entry.Width, Width);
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
            lines.Add(new Line(up + down, $"{text}|{resultText}", marked, (picture, top) =>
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

        if (result.Width > Width && pair.Count is null && pair.Result.BreakPlace is { } place)
        {
            // Before the sign of the imaginary part or before ∠, both lines at the right (Own choices of story 5: Wide result).
            var shown = pair.Result.Shown;
            AddResultLine(new Row(shown.Items.Take(place).Select(item => item.Clone())));
            AddResultLine(new Row(shown.Items.Skip(place).Select(item => item.Clone())));
            return;
        }

        var resultUp = Math.Max(DotFont.Large.Up, result.Up);
        var resultHeight = resultUp + Math.Max(DotFont.Large.Down, result.Down);
        lines.Add(new Line(resultHeight, $"|{resultText}", markedEntry == false ? resultArea : null, (picture, top) =>
            DrawCut(picture, result, Width - Math.Min(result.Width, Width), top, resultUp, resultHeight)));

        void AddResultLine(Row part)
        {
            var box = new Layout().Row(part, DotFont.Large);
            var up = Math.Max(DotFont.Large.Up, box.Up);
            var height = up + Math.Max(DotFont.Large.Down, box.Down);
            var width = Math.Min(box.Width, Width);
            var text = part.ToText().Replace(Symbol.Negative, "-", StringComparison.Ordinal);
            lines.Add(new Line(height, $"|{text}", markedEntry == false ? new Area(Width - width, 0, width, 0) : null, (picture, top) =>
                DrawCut(picture, box, Width - width, top, up, height)));
        }
    }

    /// <summary>The counter with the free place behind it; its characters end in the same row as those of the result.</summary>
    private static Box Counter(string text)
    {
        var counter = Layout.SmallText(text);
        return counter with { Width = counter.Width + CounterSpace };
    }

    /// <summary>Draws a line; one that is wider than the picture is cut off with ▸ in the last place.</summary>
    /// <param name="up">The rows of the line above its middle.</param>
    /// <param name="placeFont">The font of the line; without it the normal one.</param>
    private static void DrawCut(Picture picture, Box box, int left, int top, int up, int height, DotFont? placeFont = null)
    {
        box.DrawAt(picture, left, top + up);
        if (box.Width <= picture.Width)
        {
            return;
        }

        var font = placeFont ?? DotFont.Large;
        for (var row = top; row < top + height; row++)
        {
            for (var column = picture.Width - font.Width; column < picture.Width; column++)
            {
                picture.Set(column, row, isSet: false);
            }
        }

        font.Draw(picture, '▸', picture.Width - font.Width, top + up - font.Up);
    }

    /// <summary>The entry line; while typing, the entry moves to the left so that the cursor stays visible.</summary>
    /// <param name="box">The line, laid out by <paramref name="layout"/>.</param>
    private static Line EntryLine(Layout layout, Box box, string text, DotFont font)
    {
        var up = Math.Max(font.Up, box.Up);
        var height = up + Math.Max(font.Down, box.Down);
        box.DrawAt(Picture.None, 0, up);
        var end = layout.CursorArea is { } area ? area.Left + area.Width : 0;
        return new Line(height, text, null, (picture, top) => box.DrawAt(picture, -Math.Max(0, end - picture.Width), top + up));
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
