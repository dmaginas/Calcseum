namespace Calcseum.Ti30xPlus;

/// <summary>
/// The screens of the function table (sections Function table and Measures of the function table), those of the expression evaluation, and those of the stored
/// operation, whose page works as the pages of the functions (section Stored operation).
/// </summary>
internal static partial class Screens
{
    /// <summary>The places of the pages f(x)=, g(x)=, op=, and Expr=: ↑ and ↓ stand at the right of the 15 that a line can use.</summary>
    private const int FunctionLineWidth = 180;
    private const int PageArrowLeft = 184;
    private const int PageUpTop = -1;
    private const int PageDownTop = 54;

    /// <summary>Auto and <c>x = ?</c> in TABLE SETUP: the text of Auto begins a column behind its highlight.</summary>
    private const int AutoLeft = 1;
    private const int AutoWidth = 35;
    private const int AskLeft = 65;

    /// <summary>The heads of the columns, the first row below them, and the highlight of an x, which ends before the line.</summary>
    private const int XHeadLeft = 25;
    private const int FirstFunctionHeadLeft = 80;
    private const int SecondFunctionHeadLeft = 141;
    private const int TableRowsTop = 12;
    private const int XCellWidth = 60;

    /// <summary>The menu FUNCTION TABLE, which works as RECALL VAR (p. 49, 51).</summary>
    public static Ti30xScreen TableMenu(Picture picture, ListChoice choice, bool second) =>
        TitledMenu(picture, "FUNCTION TABLE", ["Add/Edit Func", Symbol.OfFunction(0), Symbol.OfFunction(1)], choice, second);

    /// <summary>
    /// The page of f(x) or g(x), with ↑ and ↓.
    /// </summary>
    /// <param name="isClassic">CLASSIC is set.</param>
    public static Ti30xScreen Function(
        Picture picture, int function, Entry text, bool second, bool cursorFull, bool multiTap, bool isClassic)
    {
        var name = $"{Functions.NameOf(function)}=";
        DotFont.Editor.Draw(picture, '↑', PageArrowLeft, PageUpTop);
        return TextPage(picture, name, text, [$"{name}{text.Top.ToText()} ↑↓"], second, cursorFull, multiTap, isClassic);
    }

    /// <summary>The page of the stored operation, with ↓ alone; while it is empty, its two last lines say what to do (p. 44).</summary>
    /// <param name="isClassic">CLASSIC is set.</param>
    public static Ti30xScreen Operation(Picture picture, Entry text, bool second, bool cursorFull, bool multiTap, bool isClassic)
    {
        const string name = "op=";
        string[] lines = [$"{name}{text.Top.ToText()} ↓"];
        if (text.IsEmpty)
        {
            string[] hint = ["Enter operation.", "Set op:[enter]"];
            for (var i = 0; i < hint.Length; i++)
            {
                DotFont.Large.DrawText(picture, hint[i], 0, (i + 2) * LineHeight);
            }

            lines = [name, "", hint[0], $"{hint[1]} ↓"];
        }

        return TextPage(picture, name, text, lines, second, cursorFull, multiTap, isClassic);
    }

    /// <summary>
    /// The page <c>Expr=</c> with ↓ alone, and while it is empty, the hint in its third line; or the question of a variable with ↑
    /// and ↓ (p. 54, 55).
    /// </summary>
    /// <param name="variable">The variable that is asked for; null for the page.</param>
    /// <param name="isClassic">CLASSIC is set.</param>
    public static Ti30xScreen Expression(
        Picture picture, char? variable, Entry text, bool second, bool cursorFull, bool multiTap, bool isClassic)
    {
        if (variable is { } asked)
        {
            var question = $"{asked}=";
            DotFont.Editor.Draw(picture, '↑', PageArrowLeft, PageUpTop);
            return TextPage(picture, question, text, [$"{question}{text.Top.ToText()} ↑ ↓"], second, cursorFull, multiTap, isClassic);
        }

        const string name = "Expr=";
        string[] lines = [$"{name}{text.Top.ToText()} ↓"];
        if (text.IsEmpty)
        {
            const string hint = "Enter Expression";
            DotFont.Large.DrawText(picture, hint, 0, 2 * LineHeight);
            lines = [name, "", $"{hint} ↓"];
        }

        return TextPage(picture, name, text, lines, second, cursorFull, multiTap, isClassic);
    }

    /// <summary>The message after an operation was stored; half a line stays free below its first line (p. 44).</summary>
    public static Ti30xScreen OperationSet(Picture picture, bool second)
    {
        (string Text, int Top)[] lines = [("Operation set!", 0), ("[2nd][op] pastes", 24), ("to Home Screen.", 40)];
        foreach (var (text, top) in lines)
        {
            DotFont.Large.DrawText(picture, text, (Width - (text.Length * DotFont.Large.Width)) / 2, top);
        }

        return Fixed(picture, [.. lines.Select(line => line.Text)], second);
    }

    /// <summary>
    /// A page with a name and its text in the characters of an entry, in textbook form if it was typed so. While the
    /// text goes on at the right, ▸ stands in the last place (p. 40); the line moves so that the cursor stays before it, and
    /// a text that is higher than the screen moves up (own choice).
    /// </summary>
    /// <param name="lines">The text form of the page.</param>
    /// <param name="isClassic">CLASSIC is set.</param>
    private static Ti30xScreen TextPage(
        Picture picture, string name, Entry text, string[] lines, bool second, bool cursorFull, bool multiTap, bool isClassic)
    {
        var font = DotFont.Large;
        var layout = new Layout(text.Row, text.Place, text.IsInserting, isClassic);
        var box = Layout.Join(Layout.Text(name, font), layout.Row(text.Top, font));

        // Where the cursor stands before anything has moved.
        box.DrawAt(Picture.None, 0, box.Up);
        var measured = layout.CursorArea!.Value;
        var width = Math.Max(box.Width, measured.Left + measured.Width);
        var scroll = Math.Max(0, measured.Left + measured.Width - (FunctionLineWidth - font.Width));
        var isCut = width - scroll > FunctionLineWidth;
        if (!isCut)
        {
            scroll = Math.Max(0, width - FunctionLineWidth);
        }

        var part = new Picture(FunctionLineWidth, Ti30xScreen.Height);
        var top = -Math.Max(0, measured.Top + measured.Height - Ti30xScreen.Height);
        box.DrawAt(part, -scroll, top + box.Up);
        if (isCut)
        {
            for (var row = 0; row < part.Height; row++)
            {
                for (var column = part.Width - font.Width; column < part.Width; column++)
                {
                    part.Set(column, row, isSet: false);
                }
            }

            font.Draw(part, '▸', part.Width - font.Width, top + box.Up - font.Up);
        }

        picture.Draw(part, 0, 0);
        DotFont.Editor.Draw(picture, '↓', PageArrowLeft, PageDownTop);
        return new Ti30xScreen(
            picture.Dots, lines, CreateCursor(layout.CursorArea!.Value, layout.CursorForm), second,
            MoreAbove: false, MoreBelow: false, cursorFull, multiTap);
    }

    /// <summary>
    /// The table: the heads of its columns, three rows with the highlighted cell inverted, and below the line across that
    /// cell with its value or the x that is being typed (p. 50 to 52).
    /// </summary>
    /// <param name="editLine">The x with its cursor while it is typed; else null.</param>
    public static Ti30xScreen Table(
        Picture picture, FunctionTable table, NumberFormat format, Entry? editLine, bool second, bool cursorFull, bool multiTap)
    {
        var font = DotFont.Editor;
        string[] names = [Symbol.RunningVariable, .. table.Columns.Select(Functions.NameOf)];
        int[] headLefts = [XHeadLeft, FirstFunctionHeadLeft, SecondFunctionHeadLeft];
        int[] lefts = [0, SecondListLine + 1, ThirdListLine + 1];
        for (var column = 0; column < names.Length; column++)
        {
            font.DrawText(picture, names[column], headLefts[column], 0);
        }

        // With one function, its values are followed by the empty third column.
        var texts = new List<string> { string.Join('|', names) + (names.Length < lefts.Length ? "|" : "") };
        for (var line = 0; line < FunctionTable.RowsShown; line++)
        {
            var place = table.Top + line;
            var top = TableRowsTop + (line * font.Height);
            var cells = Enumerable.Repeat("", lefts.Length).ToArray();
            for (var column = 0; column < names.Length; column++)
            {
                var result = column == 0 ? table[place].X : table.IsEmpty(place) ? null : table[place].Values[column - 1];
                var cell = result is not null ? CellFormat.Of(result, format) : column > 0 && !table.IsEmpty(place) ? "Error" : "";
                DrawNarrow(picture, cell, lefts[column], top);
                cells[column] = InTestForm(cell);
                if (place == table.Row && column == table.Column)
                {
                    picture.Invert(lefts[column], top, column == 0 ? XCellWidth : CellWidth, font.Height);
                    cells[column] = $"›{cells[column]}";
                }
            }

            texts.Add(string.Join('|', cells));
        }

        DrawColumnLines(picture);
        var name = $"{names[table.Column]}=";
        Ti30xCursor? cursor = null;
        if (editLine is not null)
        {
            var layout = new Layout(editLine.Row, editLine.Place, editLine.IsInserting, isClassic: true);
            var line = EntryLine(
                layout, Layout.Join(Layout.Text(name, font), layout.Row(editLine.Top, font)), name + editLine.Top.ToText(), font);
            line.Draw(picture, EditLineTop);
            texts.Add(line.Text);
            cursor = layout.CursorArea is { } area ? CreateCursor(area, layout.CursorForm) : null;
        }
        else if (table.Column > 0 && !table.IsEmpty(table.Row) && table.Value is null)
        {
            font.DrawText(picture, $"{name}Error", 0, EditLineTop);
            texts.Add($"{name}Error");
        }
        else
        {
            var value = table.Value is { } result ? ClassicForm.Of(result.In(format).Shown) : new Row();
            var box = Layout.Join(Layout.Text(name, font), new Layout(isClassic: true).Row(value, font));
            DrawCut(picture, box, 0, EditLineTop, font.Up, font.Height, font);
            texts.Add(name + InTestForm(value.ToText()));
        }

        return new Ti30xScreen(picture.Dots, texts, cursor, second, MoreAbove: false, MoreBelow: false, cursorFull, multiTap);
    }

    /// <summary>The row of TABLE SETUP with Auto and <c>x = ?</c>, without a label.</summary>
    /// <param name="chosen">The chosen item; null if the row is not chosen.</param>
    private static string DrawTableModes(Picture picture, ChoiceRow choice, int? chosen, int top)
    {
        var (auto, ask) = (choice.Items[0], choice.Items[1]);
        return string.Join(
            ' ',
            DrawSetupItem(picture, auto, AutoLeft, 0, AutoWidth, top, isSet: choice.SetItem == 0, isChosen: chosen == 0),
            DrawSetupItem(picture, ask, AskLeft, AskLeft, NarrowWidth(ask), top, isSet: choice.SetItem == 1, isChosen: chosen == 1));
    }
}
