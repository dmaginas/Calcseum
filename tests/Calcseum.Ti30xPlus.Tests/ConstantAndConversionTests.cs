using static Calcseum.Ti30xPlus.Tests.PageDots;

namespace Calcseum.Ti30xPlus.Tests;

/// <summary>
/// REQ-22: the number of constants and conversions, a full entry, and the dots of the screens (sections Measures of the constants and
/// conversions and Own choices of story 22 of ti30x-behaviour.md). The rows here are 8 below those of the display, which has the
/// status line.
/// </summary>
public class ConstantAndConversionTests
{
    /// <summary>p. 55 to 57: 20 constants and 40 conversions, each with a text of its own.</summary>
    [Fact]
    public void MenusOfferAllConstantsAndConversions()
    {
        Assert.Equal(20, Constants.All.Select(constant => constant.Sign).Distinct().Count());
        Assert.All(Constants.All, constant => Assert.InRange(constant.Name.Length, 1, 12));
        Assert.All(Constants.All, constant => Assert.InRange(constant.Unit.Length, 1, 12));
        Assert.Equal(40, UnitConversions.Pages.SelectMany(page => page.Pairs).SelectMany(pair => new[] { pair.Forward.Text, pair.Back.Text }).Distinct().Count());
    }

    /// <summary>p. 63: a constant that makes the entry too long gives an error; a conversion is refused as every other key (own choice).</summary>
    [Fact]
    public void FullEntryTakesNoConstant()
    {
        var digits = string.Concat(Enumerable.Repeat("0", Entry.LargestSize));
        Keys.Check(
            "G p. 63",
            $"{digits} 2nd constants 1 <Error; Expression; is too long; > clear [{digits}] 2nd convert 1 enter {{DEG FULL}} [{digits}] 2nd ◀ 2nd constants 1 [c{digits[1..]}]");
    }

    /// <summary>p. 55: the small signs begin at the column 24 and end in the row of the others, the names and units at 48.</summary>
    [Fact]
    public void MenuOfTheConstantsStandsAsMeasured()
    {
        AssertMenu("", 0, [("1:", "c", "Speed Light"), ("2:", "g", "GravityAccel"), ("3↓", "h", "Planck Const")], chosen: 0);
        AssertMenu("▶", 1, [("1:", "c", "m/s"), ("2:", "g", "m/s²"), ("3↓", "h", "J s")], chosen: 0);

        // Three signs fill the two places up to the name.
        var down = string.Concat(Enumerable.Repeat("▼ ", 17));
        AssertMenu(down, 0, [(" ↑", "u", "Atomic Mass"), (" :", "atm", "Atmosphere"), (" ↓", "ε0", "Permittivity")], chosen: 2);

        static void AssertMenu(string keys, int tab, (string Number, string Sign, string Label)[] items, int chosen)
        {
            var expected = Dots();
            Large(expected, "NAMES UNITS", 0, 0);
            Invert(expected, tab * 72, 0, 60, 16);
            for (var i = 0; i < items.Length; i++)
            {
                var top = 16 * (i + 1);
                Large(expected, items[i].Number, 0, top);
                Narrow(expected, items[i].Sign, 24, top + 6);
                Large(expected, items[i].Label, 48, top);
            }

            Invert(expected, 0, 16 * (chosen + 1), 24, 16);
            Assert.Null(AssertDots(expected, $"2nd constants {keys}").Cursor);
        }
    }

    /// <summary>p. 58: the title in the rows 8 to 19 of the display, the conversions from 20 and 32 on, at the columns 9 and 119, K▸°C at 128.</summary>
    [Fact]
    public void PageOfConversionsStandsAsMeasured()
    {
        const string temperature = "2nd convert 2";
        AssertDots(Temperature(1, 12, 56), temperature);
        AssertDots(Temperature(111, 12, 56), $"{temperature} ▶");
        AssertDots(Temperature(1, 24, 48), $"{temperature} ▼");
        AssertDots(Temperature(120, 24, 48), $"{temperature} ▼ ▶");

        static bool[,] Temperature(int left, int top, int width)
        {
            var expected = Page("Temperature", [("°F▸°C", "°C▸°F"), ("°C▸K", "")]);
            Narrow(expected, "K▸°C", 128, 24);
            Invert(expected, left, top, width, 12);
            return expected;
        }
    }

    /// <summary>Own choice Pages of the conversions: four of nine rows with ↓, into whose place no highlight goes.</summary>
    [Fact]
    public void LongPageShowsFourRows()
    {
        const string page = "2nd convert 1";
        var expected = Page("English-Metric", [("in▸cm", "cm▸in"), ("ft▸m", "m▸ft"), ("yd▸m", "m▸yd"), ("mile▸km", "km▸mile")]);
        Narrow(expected, "↓", 184, 48);
        Invert(expected, 1, 12, 56, 12);
        AssertDots(expected, page);

        expected = Page("English-Metric", [("yd▸m", "m▸yd"), ("mile▸km", "km▸mile"), ("acre▸m²", "m²▸acre"), ("", "")]);
        Places(expected, "gal US▸L", 9, 48);
        Places(expected, "L▸gal US", 119, 48);
        Narrow(expected, "↓", 184, 48);
        Invert(expected, 111, 48, 73, 12);
        AssertDots(expected, $"{page} ▶ ▼ ▼ ▼ ▼ ▼");
    }

    /// <summary>
    /// p. 58, 59: a conversion takes a place for each character and a free one before it. Own choice Constant in an entry: its sign has the small
    /// characters of the menu, and the variable c those of the entry.
    /// </summary>
    [Fact]
    public void EntryShowsConstantsAndConversions()
    {
        var expected = Dots();
        Large(expected, "2", 0, 0);
        Narrow(expected, "atm", 12, 6);
        Large(expected, " in▸cm", 36, 0);
        var keys = $"2 2nd constants {string.Concat(Enumerable.Repeat("▼ ", 16))} enter 2nd convert 1 enter";
        var screen = AssertDots(expected, keys);
        Assert.Equal((108, 12), (screen.Cursor!.Left, screen.Cursor.Pattern.GetLength(1)));

        // The cursor covers each of them whole, and as an underline it is as wide as a place at most.
        Assert.Equal((36, 72), CursorAfter($"{keys} ◀"));
        Assert.Equal((12, 24), CursorAfter($"{keys} ◀ ◀"));
        Assert.Equal((0, 8), CursorAfter("2nd constants 1 ◀"));
        Assert.Equal((0, 8), CursorAfter("2nd constants 1 ◀ 2nd insert"));

        expected = Dots();
        Narrow(expected, "c", 0, 6);
        Large(expected, "c", 8, 0);
        AssertDots(expected, "2nd constants 1 x x x x x x x");

        static (int Left, int Width) CursorAfter(string keys)
        {
            var calculator = new Ti30xCalculator();
            Keys.Press(calculator, keys);
            return (calculator.Screen.Cursor!.Left, calculator.Screen.Cursor.Pattern.GetLength(1));
        }
    }

    /// <summary>The title with ↑ and the rows of a page, without the highlight of the chosen conversion.</summary>
    private static bool[,] Page(string title, (string Forward, string Back)[] rows)
    {
        var expected = Dots();
        Places(expected, title, 0, 0);
        Invert(expected, 0, 0, title.Length * 8, 12);
        Narrow(expected, "↑", 184, 0);
        for (var i = 0; i < rows.Length; i++)
        {
            Narrow(expected, rows[i].Forward, 9, 12 * (i + 1));
            Narrow(expected, rows[i].Back, 119, 12 * (i + 1));
        }

        return expected;
    }

    /// <summary>Characters of the data editor, a blank as wide as each other one.</summary>
    private static void Places(bool[,] dots, string text, int left, int top)
    {
        for (var i = 0; i < text.Length; i++)
        {
            Narrow(dots, $"{text[i]}", left + (8 * i), top);
        }
    }
}
