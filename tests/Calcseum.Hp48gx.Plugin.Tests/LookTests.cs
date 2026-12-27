using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.App;
using Calcseum.Plugins;
using static Calcseum.Hp48gx.Plugin.Tests.WindowDriver;

namespace Calcseum.Hp48gx.Plugin.Tests;

/// <summary>
/// REQ-15 and REQ-17 without the display. Compares the drawing with the measurements in hp48gx-look.md; each test names its
/// section.
/// </summary>
public class LookTests
{
    private const string Purple = "#C0B3DD";
    private const string Turquoise = "#8FD5D7";
    private const string White = "#D8CEC2";
    private const string KeyWhite = "#DDD6CD";
    private const string Cap = "#3A3A3E";

    private const string AssetFolder = "avares://Calcseum.Hp48gx.Plugin/Assets/Fonts";

    /// <summary>REQ-01.</summary>
    [Fact]
    public void ModelHasItsName() => Assert.Equal("HP 48GX", new Hp48gxModel().Name);

    /// <summary>hp48gx-look.md, Drawing area.</summary>
    [AvaloniaFact]
    public void ModelHasItsSize()
    {
        var model = new Hp48gxModel();
        Assert.Equal(new Size(808, 1797), model.DrawingSize);
        Assert.Equal(775, model.StartHeight);
        Assert.True(IsNear(new Rect(0, 0, 808, 1797), model.Outline.Bounds, 0.1), $"{model.Outline.Bounds}");
    }

    /// <summary>hp48gx-look.md, Keys. The enumeration has the order of the table in hp48gx-behaviour.md, section 1.</summary>
    [AvaloniaFact]
    public void KeysAreWhereTheMeasurementsSay()
    {
        double[] narrow = [72, 189, 306.5, 424, 541, 658.5];
        var expected = narrow.Select(x => new Rect(x, 690, 86, 58)).ToList();
        foreach (var y in new[] { 806.5, 923, 1036 })
        {
            expected.AddRange(narrow.Select(x => new Rect(x, y, 86, 67)));
        }

        expected.Add(new Rect(72, 1151.5, 204, 67));
        expected.AddRange(narrow[2..].Select(x => new Rect(x, 1151.5, 86, 67)));
        foreach (var y in new[] { 1266.5, 1382, 1496.5, 1612 })
        {
            expected.Add(new Rect(72, y, 86, 67));
            expected.AddRange(new[] { 205.5, 348, 490.5, 632.5 }.Select(x => new Rect(x, y, 111, 67)));
        }

        var keys = FindKeys(OpenAtDrawingSize());

        Assert.Equal(49, keys.Count);
        Assert.Equal(Enum.GetNames<Hp48gxKey>(), keys.Select(key => key.Name));
        Assert.All(expected.Zip(keys), pair =>
            Assert.True(IsNear(pair.First, pair.Second.Bounds, 0.6), $"{pair.Second.Name}: {pair.Second.Bounds}"));
    }

    /// <summary>hp48gx-look.md, Drawing area and Keys.</summary>
    [AvaloniaFact]
    public void PartsAreInsideTheCaseWithoutOverlap()
    {
        var outline = new Hp48gxModel().Outline;
        var window = OpenAtDrawingSize();
        Assert.Equal(new Rect(87, 175, 638, 357), FindDisplay(window).Bounds);

        var places = FindKeys(window).Select(key => key.Bounds).Append(FindDisplay(window).Bounds).ToList();
        for (var i = 0; i < places.Count; i++)
        {
            Assert.All(
                [places[i].TopLeft, places[i].TopRight, places[i].BottomLeft, places[i].BottomRight],
                corner => Assert.True(outline.FillContains(corner)));
            Assert.All(places.Skip(i + 1), other => Assert.False(places[i].Intersects(other)));
        }
    }

    /// <summary>hp48gx-look.md, Drawing area, Keys, and Colours, at a free spot of each part and beside its edges.</summary>
    [AvaloniaTheory]
    [InlineData(20, 900, "#4C4E51")] // Case
    [InlineData(790, 900, "#4C4E51")]
    [InlineData(400, 10, "#4C4E51")]
    [InlineData(400, 1760, "#4C4E51")]
    [InlineData(304, 27, "#3B3D42")] // Notch at the top
    [InlineData(42, 900, "#393636")] // Groove around the front
    [InlineData(776, 900, "#393636")]
    [InlineData(400, 1731, "#6A6866")]
    [InlineData(47, 300, "#707978")] // Light upper part
    [InlineData(769, 300, "#707978")]
    [InlineData(400, 39, "#707978")]
    [InlineData(400, 640, "#707978")]
    [InlineData(400, 645, "#545B5D")] // Steps
    [InlineData(400, 660, "#707978")]
    [InlineData(400, 762, "#707978")]
    [InlineData(300, 767, "#4C5354")]
    [InlineData(47, 900, "#4F5555")] // Dark lower part
    [InlineData(400, 1722, "#4F5555")]
    [InlineData(400, 168, "#42484B")] // Recess
    [InlineData(400, 548, "#B1A493")]
    [InlineData(66, 560, "#707978")]
    [InlineData(195, 1300, "#6D7474")] // Light fields
    [InlineData(195, 1235, "#6D7474", 14)]
    [InlineData(400, 1338, "#6D7474")]
    [InlineData(613, 1400, "#6D7474")]
    [InlineData(400, 1571, "#6D7474")]
    [InlineData(100, 1480, "#717877")]
    [InlineData(62, 1530, "#717877")]
    [InlineData(333, 1300, "#4F5555")] // Between them
    [InlineData(475, 1300, "#4F5555")]
    [InlineData(400, 1344, "#4F5555")]
    [InlineData(400, 1462, "#4F5555")]
    [InlineData(188, 1530, "#4F5555")]
    [InlineData(400, 1228, "#4F5555")]
    [InlineData(400, 1578, "#4F5555")]
    [InlineData(192, 1233, "#4F5555", 14)] // Only the outer corners are round
    [InlineData(59, 1465, "#4F5555", 14)]
    [InlineData(192, 1572, "#6D7474")]
    [InlineData(328, 1234, "#6D7474")]
    public void PartHasItsColour(double x, double y, string colour, int tolerance = 3) =>
        AssertColour(colour, Capture(OpenAtDrawingSize())(new Point(x, y)), tolerance);

    /// <summary>hp48gx-look.md, Keys and Colours: the opening, the notch, the cap, and the light line at its upper edge.</summary>
    [AvaloniaFact]
    public void EachKeyHasItsParts()
    {
        var window = OpenAtDrawingSize();
        var color = Capture(window);
        foreach (var key in FindKeys(window))
        {
            var area = key.Bounds;
            var middle = area.Center.X;
            AssertColour("#2C2926", color(new Point(area.X + 3.5, area.Center.Y)));
            AssertColour("#5C5D5C", color(new Point(middle, area.Y + 4)));
            AssertColour("#2C2926", color(new Point(middle - 12, area.Y + 4)));
            AssertColour("#C5BEB0", color(new Point(middle, area.Y + 11.7)), 6);
            AssertColour(Cap, color(new Point(area.X + 10, area.Center.Y)));
            AssertColour(Cap, color(new Point(middle, area.Bottom - 5)));
        }
    }

    /// <summary>hp48gx-look.md, Keys: a light field in the middle of the cap of each menu key.</summary>
    [AvaloniaTheory]
    [InlineData(Hp48gxKey.A)]
    [InlineData(Hp48gxKey.B)]
    [InlineData(Hp48gxKey.C)]
    [InlineData(Hp48gxKey.D)]
    [InlineData(Hp48gxKey.E)]
    [InlineData(Hp48gxKey.F)]
    public void MenuKeyHasALightField(Hp48gxKey key)
    {
        var window = OpenAtDrawingSize();
        var cap = FindKey(window, key).Bounds.Deflate(new Thickness(7, 10, 3, 3));
        var color = Capture(window);
        var expected = cap.CenterRect(new Rect(0, 0, 60, 30));

        // Above it, the light line of the cap is near.
        var actual = FindLabel(color, expected.Inflate(new Thickness(3, 0, 3, 3)), "#E9E1D6", Cap);

        Assert.True(IsNear(expected, actual, 1.1), $"{actual}");
        AssertColour(Cap, color(new Point(expected.Center.X, expected.Y - 2)));
    }

    /// <summary>
    /// hp48gx-look.md, Front and Beside the keys, with the colours: the edges, the top, and the baseline. The capitals above
    /// the keys are 18 high and the letters for α 17.5.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("Calcseum", "#E6EAEB", 87, 279, 66, 97)]
    [InlineData("48GX", "#E6EAEB", 301, 380, 69.5, 97.5)]
    [InlineData("128K RAM", "#E2D7CB", 635, 733, 124, 141.5)]
    [InlineData("A", White, 165.5, 177.5, 732, 749.5)]
    [InlineData("B", White, 283.5, 294, 732, 749.5)]
    [InlineData("C", White, 401.5, 412, 732, 749.5)]
    [InlineData("D", White, 519, 530, 732, 749.5)]
    [InlineData("E", White, 636, 645, 732, 749.5)]
    [InlineData("F", White, 752.5, 762, 732, 749.5)]
    [InlineData("G", White, 164.5, 175.5, 857, 874.5)]
    [InlineData("H", White, 283, 294, 857, 874.5)]
    [InlineData("I", White, 402, 405, 857, 874.5)]
    [InlineData("J", White, 517.5, 526, 857, 874.5)]
    [InlineData("K", White, 634, 644.5, 857, 874.5)]
    [InlineData("L", White, 750.5, 760, 857, 874.5)]
    [InlineData("M", White, 164, 179, 972, 989.5)]
    [InlineData("N", White, 283, 294, 972, 989.5)]
    [InlineData("O", White, 400.5, 412, 972, 989.5)]
    [InlineData("P", White, 518, 528.5, 972, 989.5)]
    [InlineData("Q", White, 634, 646, 972, 989.5, true)]
    [InlineData("R", White, 750.5, 762, 972, 989.5)]
    [InlineData("S", White, 165, 175.5, 1087, 1104.5)]
    [InlineData("T", White, 282.5, 293, 1087, 1104.5)]
    [InlineData("U", White, 400.5, 411.5, 1087, 1104.5)]
    [InlineData("V", White, 518, 529, 1087, 1104.5)]
    [InlineData("W", White, 634.5, 652, 1087, 1104.5)]
    [InlineData("X", White, 751.5, 762.5, 1087, 1104.5)]
    [InlineData("Y", White, 401, 412, 1203, 1220.5)]
    [InlineData("Z", White, 518, 528, 1203, 1220.5)]
    [InlineData("CANCEL", White, 78, 155, 1683, 1701.5)]
    [InlineData("RAD", Purple, 59.5, 98.5, 778.5, 796.5)]
    [InlineData("PREV", Purple, 646.5, 696, 778.5, 796.5)]
    [InlineData("POLAR", Turquoise, 110, 174, 778.5, 796.5)]
    [InlineData("CHARS", Turquoise, 201.5, 267.5, 778.5, 796.5)]
    [InlineData("MODES", Turquoise, 317, 387, 778.5, 796.5)]
    [InlineData("MEMORY", Turquoise, 426.5, 513, 778.5, 796.5)]
    [InlineData("STACK", Turquoise, 556, 617, 778.5, 796.5)]
    [InlineData("MENU", Turquoise, 707, 760, 778.5, 796.5)]
    [InlineData("UP", Purple, 70.5, 94.5, 894, 912)]
    [InlineData("DEF", Purple, 192.5, 229, 894, 912)]
    [InlineData("→NUM", Purple, 289.5, 347.5, 894, 912)]
    [InlineData("PICTURE", Purple, 428, 512, 894, 912)]
    [InlineData("VIEW", Purple, 563.5, 610.5, 894, 912)]
    [InlineData("SWAP", Purple, 676.5, 730.5, 894, 912)]
    [InlineData("HOME", Turquoise, 107, 163.5, 894, 912)]
    [InlineData("RCL", Turquoise, 239.5, 277.5, 894, 912)]
    [InlineData("UNDO", Turquoise, 358, 413.5, 894, 912)]
    [InlineData("ASIN", Purple, 80, 124.5, 1008.5, 1026.5)]
    [InlineData("ACOS", Purple, 196, 248, 1008.5, 1026.5)]
    [InlineData("ATAN", Purple, 313.5, 362.5, 1008.5, 1026.5)]
    [InlineData("x²", Purple, 426.5, 454.5, 998, 1026.5)]
    [InlineData("10ˣ", Purple, 542, 580.5, 998, 1026.5)]
    [InlineData("eˣ", Purple, 674, 702, 998, 1026.5)]
    [InlineData("∂", Turquoise, 143, 153.5, 1007, 1026.5)]
    [InlineData("∫", Turquoise, 259.5, 273, 1006, 1026.5)]
    [InlineData("Σ", Turquoise, 374.5, 391, 1008.5, 1026.5)]
    [InlineData("ˣ√y", Turquoise, 468, 512, 998, 1026.5, true)]
    [InlineData("LOG", Turquoise, 591.5, 628.5, 1008.5, 1026.5)]
    [InlineData("LN", Turquoise, 712, 735, 1008.5, 1026.5)]
    [InlineData("EQUATION", Purple, 82, 181.5, 1124, 1142, true)]
    [InlineData("EDIT", Purple, 304.5, 347, 1124, 1142)]
    [InlineData("PURG", Purple, 418.5, 472, 1124, 1142)]
    [InlineData("CLEAR", Purple, 555, 620, 1124, 1142)]
    [InlineData("DROP", Purple, 678.5, 730, 1124, 1142)]
    [InlineData("MATRIX", Turquoise, 197.5, 271, 1124, 1142)]
    [InlineData("CMD", Turquoise, 356.5, 400.5, 1124, 1142)]
    [InlineData("ARG", Turquoise, 480.5, 520.5, 1124, 1142)]
    [InlineData("USER", Purple, 61, 110, 1239.5, 1257.5)]
    [InlineData("(", Purple, 654, 661.5, 1235, 1258)]
    [InlineData(")", Purple, 689.5, 697.5, 1235, 1258)]
    [InlineData("ENTRY", Turquoise, 122, 185.5, 1239.5, 1257.5)]
    [InlineData("SOLVE", Turquoise, 232.5, 293, 1239.5, 1257.5)]
    [InlineData("PLOT", Turquoise, 381.5, 431, 1239.5, 1257.5)]
    [InlineData("SYMBOLIC", Turquoise, 497, 599, 1239.5, 1257.5)]
    [InlineData("#", Turquoise, 712, 728.5, 1237.5, 1258.5)]
    [InlineData("[", Purple, 651.5, 660.5, 1349, 1373.5)]
    [InlineData("]", Purple, 674, 683, 1349, 1373.5)]
    [InlineData("TIME", Turquoise, 239, 286, 1355, 1373)]
    [InlineData("STAT", Turquoise, 381.5, 430, 1355, 1373)]
    [InlineData("UNITS", Turquoise, 520, 576.5, 1355, 1373)]
    [InlineData("_", Turquoise, 702.5, 728.5, 1369.5, 1373.5)]
    [InlineData("«", Purple, 637.5, 662, 1473, 1486)]
    [InlineData("»", Purple, 671.5, 696, 1473, 1486)]
    [InlineData("I/O", Turquoise, 248.5, 277.5, 1470, 1488)]
    [InlineData("LIBRARY", Turquoise, 365, 447, 1470, 1488)]
    [InlineData("EQ", Turquoise, 515.5, 540, 1470, 1488, true)]
    [InlineData("LIB", Turquoise, 552, 581, 1470, 1488)]
    [InlineData("\" before", Turquoise, 709, 720, 1468.5, 1479)]
    [InlineData("\" after", Turquoise, 730, 740.5, 1468.5, 1479)]
    [InlineData("CONT", Purple, 66.5, 121, 1585, 1603)]
    [InlineData("=", Purple, 232.5, 249.5, 1590, 1601)]
    [InlineData(",", Purple, 375.5, 382, 1591.5, 1603.5)]
    [InlineData("π", Purple, 517.5, 537.5, 1585, 1602)]
    [InlineData("{", Purple, 646.5, 657.5, 1579, 1603)]
    [InlineData("}", Purple, 679, 690.5, 1579, 1603)]
    [InlineData("OFF", Turquoise, 131.5, 168, 1585, 1603)]
    [InlineData("→", Turquoise, 264, 308, 1587.5, 1603.5)]
    [InlineData("↵", Turquoise, 404.5, 448, 1584.5, 1603)]
    [InlineData("∠", Turquoise, 556, 583, 1582.5, 1603)]
    [InlineData(": before", Turquoise, 705, 709.5, 1588, 1600.5)]
    [InlineData(": after", Turquoise, 728, 732.5, 1588, 1600.5)]
    public void LabelIsAtItsPlace(
        string label, string colour, double left, double right, double top, double baseline, bool hasTail = false)
    {
        var search = new Rect(new Point(left, top), new Point(right, baseline)).Inflate(new Thickness(3, 3, 3, hasTail ? 5 : 3));
        var color = Capture(OpenAtDrawingSize());

        var actual = FindLabel(color, search, colour, color(search.TopLeft).ToString());

        Assert.True(Math.Abs(left - actual.X) <= 2 && Math.Abs(right - actual.Right) <= 2, $"{label}: {actual}");
        Assert.True(Math.Abs(top - actual.Y) <= 2, $"{label}: {actual}");
        Assert.True(hasTail ? actual.Bottom > baseline + 1 : Math.Abs(baseline - actual.Bottom) <= 2, $"{label}: {actual}");
    }

    /// <summary>hp48gx-look.md, On the keys: the edges, the top, and the baseline or the end of the tail.</summary>
    [AvaloniaTheory]
    [InlineData(Hp48gxKey.Mth, 88, 144.5, 829, 851)]
    [InlineData(Hp48gxKey.Prg, 210, 260, 829, 851)]
    [InlineData(Hp48gxKey.Cst, 328, 381, 829, 851)]
    [InlineData(Hp48gxKey.Var, 446.5, 498.5, 829, 851)]
    [InlineData(Hp48gxKey.Up, 575.5, 604.5, 823.5, 855)]
    [InlineData(Hp48gxKey.Nxt, 684, 737, 829, 851)]
    [InlineData(Hp48gxKey.Tick, 114, 118.5, 946, 959.5)]
    [InlineData(Hp48gxKey.Sto, 210, 260, 945, 967)]
    [InlineData(Hp48gxKey.Eval, 325.5, 383.5, 945, 967)]
    [InlineData(Hp48gxKey.Left, 455.5, 487.5, 942.5, 970.5)]
    [InlineData(Hp48gxKey.Down, 578, 606.5, 941, 973)]
    [InlineData(Hp48gxKey.Right, 693.5, 726.5, 941.5, 969.5)]
    [InlineData(Hp48gxKey.Sin, 94, 137, 1060, 1082)]
    [InlineData(Hp48gxKey.Cos, 208, 262.5, 1060, 1082)]
    [InlineData(Hp48gxKey.Tan, 328.5, 377.5, 1060, 1082)]
    [InlineData(Hp48gxKey.SquareRoot, 451.5, 492.5, 1059, 1082.5)]
    [InlineData(Hp48gxKey.Power, 572, 612, 1054.5, 1085)]
    [InlineData(Hp48gxKey.Reciprocal, 689, 730, 1055, 1086.5)]
    [InlineData(Hp48gxKey.Enter, 116, 235.5, 1174.5, 1199.5)]
    [InlineData(Hp48gxKey.ChangeSign, 328.5, 379, 1175, 1200)] // The stroke ends below the baseline.
    [InlineData(Hp48gxKey.EnterExponent, 448.5, 498.5, 1175, 1197)]
    [InlineData(Hp48gxKey.Delete, 569, 616.5, 1175, 1197)]
    [InlineData(Hp48gxKey.Backspace, 692.5, 724, 1173, 1198.5)]
    [InlineData(Hp48gxKey.Alpha, 107, 129, 1291.5, 1312.5)]
    [InlineData(Hp48gxKey.Digit7, 253.5, 275.5, 1286.5, 1317.5)]
    [InlineData(Hp48gxKey.Digit8, 396.5, 420.5, 1286.5, 1317.5)]
    [InlineData(Hp48gxKey.Digit9, 541.5, 564, 1286.5, 1317.5)]
    [InlineData(Hp48gxKey.Digit4, 250, 277.5, 1401.5, 1432.5)]
    [InlineData(Hp48gxKey.Digit5, 396.5, 419.5, 1401.5, 1432.5)]
    [InlineData(Hp48gxKey.Digit6, 542.5, 565, 1401.5, 1432.5)]
    [InlineData(Hp48gxKey.Digit1, 257, 268, 1517, 1547.5)]
    [InlineData(Hp48gxKey.Digit2, 397, 420.5, 1517, 1547.5)]
    [InlineData(Hp48gxKey.Digit3, 541, 564, 1517, 1547.5)]
    [InlineData(Hp48gxKey.Digit0, 252, 276, 1632.5, 1663.5)]
    [InlineData(Hp48gxKey.Point, 404, 414, 1643, 1653)]
    [InlineData(Hp48gxKey.Divide, 682.5, 711, 1287, 1316.5)]
    [InlineData(Hp48gxKey.Multiply, 682.5, 711, 1404, 1430.5)]
    [InlineData(Hp48gxKey.Subtract, 682.5, 711, 1527.5, 1534)]
    [InlineData(Hp48gxKey.Add, 680.5, 711.5, 1632, 1663.5)]
    [InlineData(Hp48gxKey.On, 96.5, 135, 1636.5, 1659.5)]
    [InlineData(Hp48gxKey.Space, 526, 579.5, 1636.5, 1659.5)]
    public void KeyLabelIsAtItsPlace(Hp48gxKey key, double left, double right, double top, double bottom)
    {
        var expected = new Rect(new Point(left, top), new Point(right, bottom));
        var actual = FindLabel(Capture(OpenAtDrawingSize()), expected.Inflate(3), KeyWhite, Cap);
        Assert.True(IsNear(expected, actual, 2), $"{key}: {actual}");
    }

    /// <summary>hp48gx-look.md, On the keys: the coloured fields with a dark arrow whose stem leaves the field at the bottom.</summary>
    [AvaloniaTheory]
    [InlineData(Hp48gxKey.LeftShift, "#B5ABD4", 88, 146, 1398.5, 1437.5, 94, 142, 1418, 132)]
    [InlineData(Hp48gxKey.RightShift, "#8EC7C9", 87, 146, 1512, 1552.5, 139, 92, 1532.5, 101)]
    public void ShiftKeyHasItsFieldAndItsArrow(
        Hp48gxKey key, string colour, double left, double right, double top, double bottom, double tip, double end, double middle,
        double stem)
    {
        var color = Capture(OpenAtDrawingSize());
        var expected = new Rect(new Point(left, top), new Point(right, bottom));

        // Above it, the light line of the cap is near.
        var field = FindLabel(color, expected.Inflate(new Thickness(1, 0, 1, 3)), colour, Cap);

        Assert.True(IsNear(expected, field, 1.5), $"{key}: {field}");
        AssertColour(Cap, color(new Point(left + 20, top - 1.5)));
        AssertColour(Cap, color(new Point(tip + (Math.Sign(end - tip) * 5), middle)));
        AssertColour(colour, color(new Point(end, middle)));
        AssertColour(Cap, color(new Point(stem, bottom - 1.5)));
        AssertColour(colour, color(new Point(stem, top + 4)));
    }

    /// <summary>REQ-15 and hp48gx-look.md, Front: nothing in the places of the logo, of the manufacturer, and of the small picture.</summary>
    [AvaloniaFact]
    public void FrontHasOnlyItsThreeNames()
    {
        var color = Capture(OpenAtDrawingSize());
        Rect[] names = [new(85, 64, 196, 35), new(299, 67, 83, 33), new(633, 122, 102, 22)];
        for (var y = 50; y < 148; y++)
        {
            for (var x = 60; x < 760; x++)
            {
                var place = new Point(x, y);
                Assert.True(names.Any(name => name.Contains(place)) || IsColour("#707978", color(place), 3), $"{place}");
            }
        }
    }

    /// <summary>REQ-15: each key goes down and up again with the mouse.</summary>
    [AvaloniaFact]
    public void EachKeyTakesAClick()
    {
        var window = Open(CreateModel());
        foreach (var key in Enum.GetValues<Hp48gxKey>())
        {
            HoldKey(window, key);
            Assert.Equal(key.ToString(), Assert.Single(FindKeys(window), button => button.IsDown).Name);
            LetKeyGo(window, key);
            Assert.DoesNotContain(FindKeys(window), button => button.IsDown);
        }
    }

    /// <summary>hp48gx-look.md, Keys, own choice: only the shape of a key takes a click; beside it, the case can be dragged.</summary>
    [AvaloniaTheory]
    [InlineData(73, 1153, null)] // Beside the round corners of ENTER, inside its bounding box
    [InlineData(275, 1153, null)]
    [InlineData(73, 1217, null)]
    [InlineData(275, 1217, null)]
    [InlineData(73, 691, null)] // Beside a corner of A
    [InlineData(173, 850, null)] // Between two keys, on a label, on the display, and on the case
    [InlineData(260, 1248, null)]
    [InlineData(400, 350, null)]
    [InlineData(20, 900, null)]
    [InlineData(80, 1160, Hp48gxKey.Enter)]
    [InlineData(268, 1210, Hp48gxKey.Enter)]
    [InlineData(74, 1185, Hp48gxKey.Enter)] // The opening belongs to the key.
    [InlineData(80, 698, Hp48gxKey.A)]
    public void OnlyTheShapeOfAKeyTakesAPress(double x, double y, Hp48gxKey? expected)
    {
        var window = OpenAtDrawingSize();
        bool? wasTaken = null;
        // The window begins to move with each press that nobody has taken.
        window.AddHandler(InputElement.PointerPressedEvent, (_, e) => wasTaken = e.Handled, handledEventsToo: true);

        window.MouseDown(new Point(x, y), MouseButton.Left);

        Assert.Equal(expected is not null, wasTaken);
        Assert.Equal(expected?.ToString(), FindKeys(window).SingleOrDefault(key => key.IsDown)?.Name);
        window.MouseUp(new Point(x, y), MouseButton.Left);
    }

    /// <summary>hp48gx-look.md, Keys, own choice: a pressed key moves down by 3 and gets darker until nothing holds it.</summary>
    [AvaloniaTheory]
    [InlineData("mouse")]
    [InlineData("touch")]
    [InlineData("computer key")]
    public void PressedKeyLooksPressed(string holder)
    {
        var window = OpenAtDrawingSize();
        var key = FindKey(window, Hp48gxKey.Subtract);
        var middle = FindCenter(window, Hp48gxKey.Subtract);
        var label = new Rect(676, 1520, 42, 24);
        var before = Capture(window);
        IHeadlessTouchPointer? touch = null;
        var labelBefore = FindLabel(before, label, KeyWhite, Cap);

        Hold(true);

        var pressed = Capture(window);
        Assert.True(key.IsDown);
        Assert.True(pressed(new Point(650, 1540)).G < before(new Point(650, 1540)).G - 10); // The cap
        Assert.True(pressed(new Point(697, 1531)).G < before(new Point(697, 1531)).G - 30); // The label
        AssertColour("#2C2926", pressed(new Point(660, 1507.7))); // The line at the edge of the cap was here.
        var labelPressed = FindLabel(pressed, label, "#A6A19A", "#2C2C2F");
        Assert.Equal(labelBefore.Translate(new Vector(0, 3)), labelPressed);

        Hold(false);

        var after = Capture(window);
        Assert.False(key.IsDown);
        Assert.All(FindPlaces(key.Bounds), place => Assert.Equal(before(place), after(place)));

        void Hold(bool isHeld)
        {
            switch (holder, isHeld)
            {
                case ("mouse", true): window.MouseDown(middle, MouseButton.Left); break;
                case ("mouse", false): window.MouseUp(middle, MouseButton.Left); break;
                case ("touch", true): touch = window.TouchBegin(middle); break;
                case ("touch", false): window.TouchEnd(touch!, middle); break;
                default: key.IsHeld = isHeld; break; // KeyboardTests tests the computer keys themselves.
            }
        }
    }

    /// <summary>
    /// REQ-17, as for the HP-35. A window without a screen cannot be cut, so this checks what is visible: something just
    /// inside the outline and nothing just outside.
    /// </summary>
    [AvaloniaFact]
    public void EachModelAppearsWithItsOwnOutline()
    {
        ICalculatorModel[] models = [CreateModel(), new RoundModel()];
        var window = Open(models);
        AssertOutline(models[0]);
        ChooseModel(window, 1);
        AssertOutline(models[1]);
        ChooseModel(window, 0);
        AssertOutline(models[0]);

        void AssertOutline(ICalculatorModel model)
        {
            const double distance = 5; // In pixels; the polygon has a margin of 1.5.
            window.UpdateLayout();
            var color = Capture(window);
            var area = new Rect(window.ClientSize);
            var center = area.Center;
            foreach (var corner in WindowOutline.CreatePolygon(model.Outline, model.DrawingSize, window.ClientSize, scaling: 1))
            {
                var direction = (Vector)(corner - center);
                var step = direction / direction.Length * distance;
                Assert.True(color(corner - step).A > 128);
                Assert.False(area.ContainsExclusive(corner + step) && color(corner + step).A > 128);
            }
        }
    }

    /// <summary>REQ-17, as for the HP-35: Ctrl with the wheel scales the whole arrangement, and the menu resets it.</summary>
    [AvaloniaFact]
    public void ScaledWindowKeepsTheArrangement()
    {
        var window = Open(CreateModel());
        var before = Enum.GetValues<Hp48gxKey>().Select(key => FindCenter(window, key)).ToList();
        Assert.Equal(new Size(348, 775), window.ClientSize);

        window.MouseWheel(new Point(100, 100), new Vector(0, -2), RawInputModifiers.Control);
        Dispatcher.UIThread.RunJobs(); // The window gets its new size.
        window.UpdateLayout();

        var scale = window.Height / 775;
        Assert.Equal(1 / 1.21, scale, 0.01);
        Assert.All(before.Zip(Enum.GetValues<Hp48gxKey>()), pair =>
            Assert.True(Point.Distance(pair.First * scale, FindCenter(window, pair.Second)) < 1.5));
        HoldKey(window, Hp48gxKey.Digit5);
        Assert.True(FindKey(window, Hp48gxKey.Digit5).IsDown);
        LetKeyGo(window, Hp48gxKey.Digit5);

        ChooseItem(window, "ResetSizeItem");
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(new Size(348, 775), window.ClientSize);
    }

    /// <summary>REQ-17, as for the HP-35.</summary>
    [AvaloniaFact]
    public void MenuMinimizesAndClosesTheWindow()
    {
        var window = Open(CreateModel());
        var isClosed = false;
        window.Closed += (_, _) => isClosed = true;

        ChooseItem(window, "MinimizeItem");
        Assert.Equal(WindowState.Minimized, window.WindowState);
        ChooseItem(window, "CloseItem");
        Assert.True(isClosed);
    }

    /// <summary>INV-1: the plugin brings no picture, and each font has its licence beside it.</summary>
    [AvaloniaFact]
    public void PluginContainsOnlyFontsWithTheirLicences()
    {
        var files = AssetLoader.GetAssets(new Uri("avares://Calcseum.Hp48gx.Plugin/"), null).ToList();

        Assert.Equal(
            [
                $"{AssetFolder}/Arimo-OFL.txt", $"{AssetFolder}/Arimo-Variable.ttf",
                $"{AssetFolder}/Tinos-Italic.ttf", $"{AssetFolder}/Tinos-OFL.txt",
            ],
            files.Select(file => file.ToString()).Where(file => !file.Contains('!')) // An index that the build adds
                .Order(StringComparer.Ordinal));
        Assert.All(files.Where(file => file.ToString().EndsWith(".txt", StringComparison.Ordinal)), file =>
        {
            using var reader = new StreamReader(AssetLoader.Open(file));
            Assert.Contains("SIL OPEN FONT LICENSE Version 1.1", reader.ReadToEnd());
        });
    }

    /// <summary>hp48gx-look.md, Labels. Without its font, a label would have the right size but another shape.</summary>
    [AvaloniaTheory]
    [InlineData("Arimo", FontStyle.Normal)]
    [InlineData("Tinos", FontStyle.Italic)]
    public void FontIsFound(string family, FontStyle style)
    {
        Assert.True(FontManager.Current.TryGetGlyphTypeface(new Typeface($"{AssetFolder}#{family}", style), out var font));
        Assert.StartsWith(family, font.FamilyName);
        Assert.Equal(style, font.Style);
    }

    /// <summary>A model without a ROM, so it neither runs nor writes a file.</summary>
    private static TestedModel CreateModel(double? startHeight = null)
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "missing");
        return new TestedModel(folder, folder, TimeProvider.System, startHeight);
    }

    /// <summary>One unit of the drawing is one pixel.</summary>
    private static MainWindow OpenAtDrawingSize()
    {
        // When it opens, the window shrinks to the size of the screen, so it gets this size later.
        var window = Open(CreateModel(1797));
        (window.Width, window.Height) = (808, 1797);
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        return window;
    }

    private static List<CalculatorKey> FindKeys(Window window) => window.GetVisualDescendants().OfType<CalculatorKey>().ToList();

    private static void ChooseItem(Window window, string name) =>
        window.FindControl<MenuItem>(name)!.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));

    private static IEnumerable<Point> FindPlaces(Rect area) =>
        from y in Enumerable.Range((int)Math.Floor(area.Y), (int)(Math.Ceiling(area.Bottom) - Math.Floor(area.Y)))
        from x in Enumerable.Range((int)Math.Floor(area.X), (int)(Math.Ceiling(area.Right) - Math.Floor(area.X)))
        select new Point(x, y);

    /// <summary>
    /// The smallest area with all pixels of the label, of which it fills almost the half or more. Fails if no pixel has
    /// exactly its colour, or if there is another colour than those of the label and of the background.
    /// </summary>
    private static Rect FindLabel(Func<Point, Color> color, Rect area, string label, string background)
    {
        var ground = ToVector(Color.Parse(background));
        var full = ToVector(Color.Parse(label)) - ground;
        var pixels = new List<Point>();
        var largest = 0f;
        foreach (var place in FindPlaces(area))
        {
            var difference = ToVector(color(place)) - ground;
            var share = System.Numerics.Vector3.Dot(difference, full) / full.LengthSquared();
            Assert.True((difference - (full * share)).Length() < 12, $"{place} has another colour: {color(place)}");
            largest = Math.Max(largest, share);
            if (share > 0.45)
            {
                pixels.Add(place);
            }
        }

        Assert.InRange(largest, 0.97, 1.03);
        return new Rect(
            new Point(pixels.Min(pixel => pixel.X), pixels.Min(pixel => pixel.Y)),
            new Point(pixels.Max(pixel => pixel.X) + 1, pixels.Max(pixel => pixel.Y) + 1));

        static System.Numerics.Vector3 ToVector(Color colour) => new(colour.R, colour.G, colour.B);
    }

    private static bool IsNear(Rect expected, Rect actual, double tolerance) =>
        Math.Abs(expected.X - actual.X) <= tolerance && Math.Abs(expected.Y - actual.Y) <= tolerance
        && Math.Abs(expected.Right - actual.Right) <= tolerance && Math.Abs(expected.Bottom - actual.Bottom) <= tolerance;

    private static bool IsColour(string colour, Color actual, int tolerance)
    {
        var expected = Color.Parse(colour);
        return Math.Abs(expected.R - actual.R) <= tolerance && Math.Abs(expected.G - actual.G) <= tolerance
            && Math.Abs(expected.B - actual.B) <= tolerance;
    }

    private static void AssertColour(string colour, Color actual, int tolerance = 2) =>
        Assert.True(IsColour(colour, actual, tolerance), $"{actual} instead of {colour}");

    /// <summary>Another model with another size and another outline.</summary>
    private sealed class RoundModel : ICalculatorModel
    {
        private static readonly Rect Area = new(0, 0, 300, 400);

        public string Name => "Round";

        public Size DrawingSize => Area.Size;

        public Geometry Outline { get; } = new EllipseGeometry(Area);

        public double StartHeight => 400;

        public CalculatorView CreateView() => new RoundView();

        private sealed class RoundView : CalculatorView
        {
            public RoundView() => Children.Add(new Border
            {
                Width = Area.Width,
                Height = Area.Height,
                Background = Brushes.Gray,
                Clip = new EllipseGeometry(Area),
            });

            public override string EngineLine => "";

            public override void PressComputerKey(KeyEventArgs e)
            {
            }

            public override void ReleaseComputerKey(KeyEventArgs e)
            {
            }

            public override void ReleaseHeldKeys()
            {
            }
        }
    }
}
