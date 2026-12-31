namespace Calcseum.Ti30xPlus;

/// <summary>
/// The screens of 2nd [constants] and 2nd [convert] (section Measures of the constants and conversions of ti30x-behaviour.md).
/// </summary>
internal static partial class Screens
{
    /// <summary>In the menu of the constants: where the sign begins, and the name or the unit.</summary>
    private const int ConstantSignLeft = 24;
    private const int ConstantLabelLeft = 48;

    /// <summary>The columns of a page; <c>K▸°C</c> stands further right than the others.</summary>
    private const int ForwardLeft = 9;
    private const int BackLeft = 119;
    private const int BackToCelsiusLeft = 128;

    /// <summary>The menu of the constants, which works as the menu math (p. 55).</summary>
    public static Ti30xScreen ConstantsMenu(Picture picture, int tab, ListChoice choice, bool second) =>
        TabMenu(picture, Constants.Tabs, tab, choice, second, namesChoice: true, Constants.Signs);

    /// <summary>The menu CONVERSIONS, which works as RECALL VAR (p. 56).</summary>
    public static Ti30xScreen ConversionsMenu(Picture picture, ListChoice choice, bool second) =>
        TitledMenu(picture, "CONVERSIONS", [.. UnitConversions.Pages.Select(page => page.Title)], choice, second, namesChoice: true);

    /// <summary>
    /// A page of conversions in the characters of the data editor: the title inverted, then up to four rows with a conversion
    /// and the one back, of which the chosen one is inverted (p. 58, 59). ↓ shows that more rows follow (own choice).
    /// </summary>
    /// <returns>For tests, <c>›</c> stands before the chosen conversion, and a comma between the columns.</returns>
    public static Ti30xScreen Conversions(Picture picture, ConversionPage page, ConversionChoice choice, bool second)
    {
        var font = DotFont.Editor;
        picture.Invert(0, 0, font.DrawText(picture, page.Title, 0, 0), font.Height);
        font.Draw(picture, '↑', PageArrowLeft, 0);
        var texts = new List<string> { $"{page.Title} ↑" };
        var end = Math.Min(page.Pairs.Length, choice.Top + ConversionChoice.RowsShown);
        for (var row = choice.Top; row < end; row++)
        {
            var top = (1 + row - choice.Top) * font.Height;
            texts.Add($"{DrawConversion(row, 0, top)}, {DrawConversion(row, 1, top)}");
        }

        if (end < page.Pairs.Length)
        {
            font.Draw(picture, '↓', PageArrowLeft, ConversionChoice.RowsShown * font.Height);
            texts[^1] += " ↓";
        }

        return Fixed(picture, [.. texts], second);

        string DrawConversion(int row, int column, int top)
        {
            var text = page[row, column].Text;
            var left = column == 0 ? ForwardLeft : text == "K▸°C" ? BackToCelsiusLeft : BackLeft;
            var width = font.DrawText(picture, text, left, top);
            if ((row, column) != (choice.Row, choice.Column))
            {
                return text;
            }

            // One place more at each side, but not into the place of the arrows (own choice).
            var start = left - font.Width;
            picture.Invert(start, top, Math.Min(left + width + font.Width, PageArrowLeft) - start, font.Height);
            return $"›{text}";
        }
    }
}
