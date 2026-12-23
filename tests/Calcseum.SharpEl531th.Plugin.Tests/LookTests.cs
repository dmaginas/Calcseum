using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using Calcseum.App;
using Calcseum.Hp35.Plugin;
using Calcseum.Plugins;
using static Calcseum.SharpEl531th.Plugin.Tests.WindowDriver;

namespace Calcseum.SharpEl531th.Plugin.Tests;

/// <summary>REQ-25 and REQ-26. Compares the drawing with the measurements in el531th-look.md; each test names its section.</summary>
public class LookTests
{
    private const string Orange = "#D58725";
    private const string Green = "#6DC99C";
    private const string White = "#D2D1CF";
    private const string BlackField = "#282A29";

    private static readonly Rect Lcd = new(86, 203, 628, 208);

    private static readonly El531thDisplay Dark = new("", null, CursorForm.Insert, "", "", DisplaySigns.None);

    /// <summary>el531th-look.md, Keys.</summary>
    [AvaloniaFact]
    public void KeysAreWhereTheMeasurementsSay()
    {
        var window = OpenAtDrawingSize();
        double[] functions = [81.3, 191.3, 301.3, 411.3, 521.3, 631.3];
        double[] digits = [81.3, 221.3, 361.3];
        double[] operations = [507.3, 625.3];
        var expected = new List<(string Label, Rect Area)>();
        Add(514.3, new Size(118.4, 45.3), [65.8, 615.8], "HOME", "ON/C");
        Add(684, new Size(118.4, 45.3), [65.8, 615.8], "2ndF", "MODE");
        Add(755.9, new Size(118.4, 45.3), [203.3, 340.8, 478.3], "ALPHA", "SET UP", "DEL");
        Add(842.7, new Size(87.4, 54.3), functions, "hyp", "sin", "cos", "tan", "π", "DRG");
        Add(934.5, new Size(87.4, 54.3), functions, "yˣ", "√", "x²", "x³", "log", "ln");
        Add(1026.4, new Size(87.4, 54.3), functions, "Exp", "a b/c", "D°M'S", "RCL", "STO", "M+");
        Add(1121.3, new Size(115.4, 84.3), digits, "7", "8", "9");
        Add(1235.1, new Size(115.4, 84.3), digits, "4", "5", "6");
        Add(1348.9, new Size(115.4, 84.3), digits, "1", "2", "3");
        Add(1463.3, new Size(115.4, 84.3), digits, "0", ".", "+/−");
        Add(1132.8, new Size(93.4, 61.3), operations, "(", ")");
        Add(1246.6, new Size(93.4, 61.3), operations, "×", "÷");
        Add(1360.4, new Size(93.4, 61.3), operations, "+", "−");
        Add(1475.3, new Size(211.4, 61.3), [507.3], "=");
        Add(539, new Size(192, 48), [305], "▲");
        Add(657, new Size(192, 48), [305], "▼");
        Add(600, new Size(159, 44), [143, 500], "◀", "▶");
        Add(763.5, new Size(30, 30), [694], "RESET");

        Assert.Equal(48 + 1, expected.Count);
        Assert.Equal(expected.Count, Keys(window).Count);
        Assert.All(expected, key =>
        {
            var actual = Keys(window).Single(other => key.Label.Equals(other.Content)).Bounds;
            Assert.True(IsNear(key.Area, actual, 0.6), $"{key}: {actual}");
        });

        void Add(double y, Size size, double[] places, params string[] labels) =>
            expected.AddRange(places.Zip(labels, (x, label) => (label, new Rect(new Point(x, y), size))));
    }

    /// <summary>el531th-look.md, Drawing area.</summary>
    [AvaloniaFact]
    public void PartsAreInsideTheCaseWithoutOverlap()
    {
        var outline = new El531thModel().Outline;
        Assert.Equal(new Size(800, 1610), new El531thModel().DrawingSize);
        Assert.True(IsNear(new Rect(0, 0, 800, 1610), outline.Bounds, 0.1), $"{outline.Bounds}");
        var window = OpenAtDrawingSize();
        Assert.Equal(Lcd, Display(window).Bounds);

        var places = Keys(window).Select(key => key.Bounds).Append(Display(window).Bounds).ToList();
        for (var i = 0; i < places.Count; i++)
        {
            Assert.All(
                [places[i].TopLeft, places[i].TopRight, places[i].BottomLeft, places[i].BottomRight],
                corner => Assert.True(outline.FillContains(corner)));
            Assert.All(places.Skip(i + 1), other => Assert.False(places[i].Intersects(other)));
        }
    }

    /// <summary>el531th-look.md, Drawing area and Colours, at a free spot of each part.</summary>
    [AvaloniaTheory]
    [InlineData(1, 900, "#D4D4D4")] // White edge, outside
    [InlineData(798, 900, "#D4D4D4")]
    [InlineData(400, 1, "#D4D4D4")]
    [InlineData(400, 1607, "#D4D4D4")]
    [InlineData(17, 300, "#FFFFFF")] // White edge
    [InlineData(782, 300, "#FFFFFF")]
    [InlineData(400, 15, "#FFFFFF")]
    [InlineData(400, 1597, "#FFFFFF")]
    [InlineData(11, 900, "#FFFFFF")]
    [InlineData(788, 900, "#FFFFFF")]
    [InlineData(23.5, 300, "#303030")] // Thin dark line
    [InlineData(775.5, 300, "#303030")]
    [InlineData(400, 24, "#303030")]
    [InlineData(400, 60, "#F6F6F5")] // Upper part
    [InlineData(400, 440, "#F6F6F5")]
    [InlineData(25, 485, BlackField)]
    [InlineData(775, 485, BlackField)]
    [InlineData(17, 700, BlackField)]
    [InlineData(782, 700, BlackField)]
    [InlineData(400, 1588, BlackField)]
    [InlineData(400, 622, BlackField)] // Between the arrow keys
    [InlineData(400, 534, "#101010")] // Dark field around them
    [InlineData(137, 622, "#101010")]
    [InlineData(664, 622, "#101010")]
    [InlineData(400, 710, "#101010")]
    [InlineData(400, 204, "#4E5A46")] // Rim of the LCD
    [InlineData(87, 300, "#4E5A46")]
    [InlineData(94, 211, "#BBC7AF")] // LCD at its corners
    [InlineData(706, 403, "#9FAD93")]
    [InlineData(709, 778, "#0A0A0A")] // RESET
    [InlineData(125, 692, "#EB911F")] // Rings
    [InlineData(74, 707, "#EB911F")]
    [InlineData(262, 764, "#70DAAA")]
    [InlineData(211, 778, "#70DAAA")]
    [InlineData(330, 570, "#FFFFFF")] // Arrow keys and their lower edge
    [InlineData(330, 680, "#FFFFFF")]
    [InlineData(230, 620, "#FFFFFF")]
    [InlineData(560, 620, "#FFFFFF")]
    [InlineData(400, 585.5, "#D8D8D8")]
    public void PartHasItsColour(double x, double y, string colour) =>
        AssertColour(colour, Pixels.Of(OpenAtDrawingSize()).At(x, y), 4);

    /// <summary>el531th-look.md, Drawing area: the corners of the parts are round.</summary>
    [AvaloniaTheory]
    [InlineData(33, 41, "#FFFFFF")] // Outside of the front, inside the case
    [InlineData(766, 41, "#FFFFFF")]
    [InlineData(31, 1569, "#FFFFFF")] // Outside of the black field
    [InlineData(768, 1569, "#FFFFFF")]
    [InlineData(87, 204, "#F6F6F5")] // Outside of the LCD
    [InlineData(712, 409, "#F6F6F5")]
    public void PartHasRoundCorners(double x, double y, string colour) =>
        AssertColour(colour, Pixels.Of(OpenAtDrawingSize()).At(x, y), 16);

    /// <summary>el531th-look.md, Keys and Colours.</summary>
    [AvaloniaFact]
    public void EachKeyHasItsColours()
    {
        var window = OpenAtDrawingSize();
        var frame = Pixels.Of(window);
        El531thKey[] others =
            [El531thKey.Up, El531thKey.Down, El531thKey.Left, El531thKey.Right, El531thKey.Reset];
        foreach (var key in Enum.GetValues<El531thKey>().Except(others))
        {
            var bounds = FindKey(window, key).Bounds;
            var isRoundOrFunction = bounds.Height < 60;
            AssertColour(isRoundOrFunction ? "#2D2E2F" : "#161616", frame.At(bounds.Center.X + 28, bounds.Y + 4.5));
            AssertColour("#8E8F91", frame.At(bounds.Center.X, Math.Ceiling(bounds.Y)), 8);
            AssertColour("#454647", frame.At(bounds.Center.X, Math.Ceiling(bounds.Bottom - 2)), 8);
            var beside = frame.At(bounds.Center.X - 30, bounds.Bottom + 2);
            Assert.True(beside.G < 0x2A - 8, $"{key}: {beside}"); // The field is darker around it.
        }
    }

    /// <summary>
    /// el531th-look.md, Front and Beside the keys: the edges, the top of the capitals or small letters, and the baseline.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("OFF", Orange, 657, 693, 495, 509)]
    [InlineData("CA", Orange, 661, 689, 663, 679)]
    [InlineData("STAT VAR", White, 219, 306, 736, 751)]
    [InlineData("INS", Orange, 521, 554, 735, 751)]
    [InlineData("RESET", White, 631, 692, 771, 787)]
    [InlineData("arc hyp", Orange, 55, 131, 818, 835, true)]
    [InlineData("sin⁻¹", Orange, 190, 230, 818, 835)]
    [InlineData("cos⁻¹", Orange, 304, 349, 818, 835)]
    [InlineData("tan⁻¹", Orange, 409, 453, 818, 835)]
    [InlineData("DRG▶", Orange, 510, 567, 819, 835)]
    [InlineData("NOT", White, 137, 180, 819, 835)]
    [InlineData("AND", White, 235, 280, 819, 835)]
    [InlineData("OR", White, 358, 386, 819, 835)]
    [InlineData("XOR", White, 460, 501, 819, 835)]
    [InlineData("XNOR", White, 568, 626, 819, 835)]
    [InlineData("ˣ√", Orange, 84, 122, 915, 930)]
    [InlineData("x⁻¹", Orange, 304, 339, 911, 930)]
    [InlineData("³√", Orange, 414, 449, 915, 930)]
    [InlineData("10ˣ", Orange, 524, 558, 911, 930)]
    [InlineData("eˣ", Orange, 634, 659, 912, 930)]
    [InlineData("A", Green, 152, 166, 914, 930)]
    [InlineData("B", Green, 265, 276, 914, 930)]
    [InlineData("C", Green, 374, 386, 914, 930)]
    [InlineData("D", Green, 482, 496, 914, 930)]
    [InlineData("E", Green, 596, 606, 914, 930)]
    [InlineData("F", Green, 707, 716, 914, 930)]
    [InlineData("←,→", Orange, 91, 159, 1009, 1021)]
    [InlineData("d/c", Orange, 215, 256, 1004, 1021, true)]
    [InlineData("↔DEG", Orange, 307, 382, 1006, 1021)]
    [InlineData(",", Orange, 524, 531, 1011, 1022)]
    [InlineData("M−", Orange, 634, 665, 1006, 1021)]
    [InlineData("X", Green, 483, 496, 1006, 1021)]
    [InlineData("Y", Green, 592, 606, 1006, 1021)]
    [InlineData("M", Green, 699, 716, 1006, 1021)]
    [InlineData("(x,y)", White, 541, 589, 1084, 1099, true)]
    [InlineData("DATA", White, 636, 681, 1086, 1099)]
    [InlineData("CD", Orange, 690, 714, 1086, 1099)]
    [InlineData("RANDOM", Orange, 80, 154, 1099, 1115)]
    [InlineData("→rθ", Orange, 226, 275, 1101, 1115)]
    [InlineData("→xy", Orange, 366, 418, 1101, 1115, true)]
    [InlineData("ȳ", Green, 177, 193, 1096, 1115, true)]
    [InlineData("sy", Green, 308, 333, 1101, 1115, true)]
    [InlineData("σy", Green, 443, 473, 1101, 1115, true)]
    [InlineData("x′", Orange, 513, 535, 1112, 1128)]
    [InlineData("y′", Orange, 629, 652, 1112, 1128, true)]
    [InlineData("a", Green, 585, 596, 1114, 1128)]
    [InlineData("b", Green, 703, 714, 1110, 1128)]
    [InlineData("n!", Orange, 86, 110, 1211, 1230)]
    [InlineData("nCr", Orange, 226, 274, 1212, 1230)]
    [InlineData("nPr", Orange, 366, 414, 1212, 1230)]
    [InlineData("x̄", Green, 177, 192, 1212, 1230)]
    [InlineData("sx", Green, 305, 331, 1216, 1230)]
    [InlineData("σx", Green, 442, 471, 1216, 1230)]
    [InlineData("c", Green, 591, 603, 1224, 1239)]
    [InlineData("r", Green, 713, 721, 1224, 1239)]
    [InlineData("%", Orange, 86, 112, 1327, 1343)]
    [InlineData("Σxy", Green, 150, 197, 1327, 1343, true)]
    [InlineData("Σy", Green, 300, 332, 1327, 1343, true)]
    [InlineData("Σy²", Green, 434, 474, 1325, 1343, true)]
    [InlineData("MDF", Orange, 86, 131, 1441, 1457)]
    [InlineData("n", Green, 178, 190, 1444, 1457)]
    [InlineData("Σx", Green, 299, 331, 1441, 1457)]
    [InlineData("M-CLR", Orange, 361, 427, 1441, 1457)]
    [InlineData("Σx²", Green, 438, 478, 1439, 1457)]
    [InlineData("ANS", Green, 649, 691, 1451, 1467)]
    [InlineData("ENT", White, 594, 632, 1543, 1559)]
    [InlineData("NEG(−)", White, 387, 451, 1554, 1570, true)]
    public void LabelIsAtItsPlace(
        string label, string colour, double left, double right, double top, double baseline, bool hasTail = false)
    {
        var frame = Pixels.Of(OpenAtDrawingSize());
        var search = new Rect(new Point(left, top), new Point(right, baseline)).Inflate(new Thickness(3, 4, 3, hasTail ? 5 : 3));

        var actual = Pixels.FindBounds(frame.Find(search, pixel => FindLabelColour(pixel) == colour));

        Assert.True(Math.Abs(left - actual.X) <= 2 && Math.Abs(right - actual.Right) <= 2, $"{label}: {actual}");
        Assert.True(Math.Abs(top - actual.Y) <= 2.5, $"{label}: {actual}");
        Assert.True(hasTail ? actual.Bottom > baseline + 1 : Math.Abs(baseline - actual.Bottom) <= 2, $"{label}: {actual}");
    }

    /// <summary>el531th-look.md, Front: "Calcseum" and the name, and nothing in the places of the logo and of D.A.L.</summary>
    [AvaloniaFact]
    public void FrontHasOnlyItsTwoNames()
    {
        var frame = Pixels.Of(OpenAtDrawingSize());
        var name = frame.Find(new Rect(50, 60, 700, 135), IsLetter);
        Assert.True(IsNear(new Rect(95, 98, 160, 24), Pixels.FindBounds(name), 1.5), $"{Pixels.FindBounds(name)}");
        AssertColour("#505050", FindDarkest(name));

        var model = frame.Find(new Rect(50, 415, 700, 50), IsLetter);
        Assert.True(IsNear(new Rect(594, 445, 111, 18), Pixels.FindBounds(model), 1.5), $"{Pixels.FindBounds(model)}");
        AssertColour("#6C6C6C", FindDarkest(model));

        Color FindDarkest(IEnumerable<Point> pixels) => pixels.Select(pixel => frame.At(pixel.X, pixel.Y)).MinBy(colour => colour.G);

        static bool IsLetter(Color colour) => colour.G < 200;
    }

    /// <summary>el531th-look.md, Beside the keys: orange fields with dark letters and an arrow.</summary>
    [AvaloniaTheory]
    [InlineData("▶HEX", 505, 1220)]
    [InlineData("▶BIN", 623, 1220)]
    [InlineData("▶PEN", 513, 1334)]
    [InlineData("▶OCT", 631, 1334)]
    [InlineData("▶DEC", 513, 1448)]
    public void FieldOfABaseIsAtItsPlace(string label, double x, double y)
    {
        var frame = Pixels.Of(OpenAtDrawingSize());
        var expected = new Rect(x, y, 82, 21);

        var field = Pixels.FindBounds(frame.Find(expected.Inflate(4), colour => IsColour("#C07A24", colour, 6)));
        Assert.True(IsNear(expected, field, 1.5), $"{label}: {field}");

        var letters = frame.Find(expected.Deflate(2), colour => IsColour("#141414", colour, 10));
        var bounds = Pixels.FindBounds(letters);
        Assert.InRange(bounds.X - x, 4, 10);
        Assert.InRange(bounds.Right - x, 69, 77);
        Assert.InRange(bounds.Height, 12, 14.5);
    }

    /// <summary>el531th-look.md, Beside the keys: the brackets around ENT and NEG, each from its upper to its inner end.</summary>
    [AvaloniaTheory]
    [InlineData(580, 1533, 1552, 590)]
    [InlineData(647, 1533, 1552, 636)]
    [InlineData(373, 1544, 1563, 384)]
    [InlineData(465, 1544, 1563, 455)]
    public void BracketIsAtItsPlace(double x, double top, double bottom, double end)
    {
        var frame = Pixels.Of(OpenAtDrawingSize());
        for (var y = top + 5; y < bottom; y++) // Its upper end is on the edge of the key.
        {
            Assert.Equal(White, FindLabelColour(frame.At(x, y)));
        }

        for (var i = 0; i < Math.Abs(end - x) - 1; i++)
        {
            Assert.Equal(White, FindLabelColour(frame.At(x + (Math.Sign(end - x) * i), bottom)));
        }
    }

    /// <summary>el531th-look.md, On the keys, with the colours: the edges, the top, and the baseline or the end of the tail.</summary>
    [AvaloniaTheory]
    [InlineData(El531thKey.Home, White, 89, 161, 527, 547)]
    [InlineData(El531thKey.OnClear, "#FF66AA", 641, 708, 525, 549)]
    [InlineData(El531thKey.SecondFunction, Orange, 95, 155, 697, 717)]
    [InlineData(El531thKey.Mode, White, 639, 711, 696, 717)]
    [InlineData(El531thKey.Alpha, Green, 227, 298, 769, 788)]
    [InlineData(El531thKey.SetUp, White, 364, 436, 768, 789)]
    [InlineData(El531thKey.Delete, White, 513, 562, 768, 789)]
    [InlineData(El531thKey.Hyperbolic, White, 100, 150, 855, 883)]
    [InlineData(El531thKey.Sine, White, 214, 256, 855, 877)]
    [InlineData(El531thKey.Cosine, White, 321, 369, 862, 877)]
    [InlineData(El531thKey.Tangent, White, 431, 479, 858, 877)]
    [InlineData(El531thKey.Pi, White, 552, 578, 860, 880)]
    [InlineData(El531thKey.AngularUnit, White, 648, 702, 860, 880)]
    [InlineData(El531thKey.Power, White, 107, 145, 945, 979)]
    [InlineData(El531thKey.SquareRoot, White, 218, 252, 952, 971)]
    [InlineData(El531thKey.Square, White, 327, 362, 948, 972)]
    [InlineData(El531thKey.Cube, White, 436, 471, 948, 972)]
    [InlineData(El531thKey.Logarithm, White, 545, 585, 947, 976)]
    [InlineData(El531thKey.NaturalLogarithm, White, 664, 686, 950, 973)]
    [InlineData(El531thKey.Exponent, White, 99, 151, 1039, 1068)]
    [InlineData(El531thKey.Fraction, White, 208, 262, 1040, 1067)]
    [InlineData(El531thKey.Sexagesimal, White, 315, 375, 1043, 1064)]
    [InlineData(El531thKey.Recall, Green, 432, 478, 1043, 1064)]
    [InlineData(El531thKey.Store, Green, 540, 590, 1043, 1064)]
    [InlineData(El531thKey.MemoryAdd, Green, 655, 695, 1043, 1064)]
    [InlineData(El531thKey.Digit7, "#FFFFFF", 122.5, 155.5, 1138.5, 1188.5)]
    [InlineData(El531thKey.Digit8, "#FFFFFF", 262.5, 295.5, 1138.5, 1188.5)]
    [InlineData(El531thKey.Digit9, "#FFFFFF", 402.5, 435.5, 1138.5, 1188.5)]
    [InlineData(El531thKey.Digit4, "#FFFFFF", 122.5, 155.5, 1252, 1302)]
    [InlineData(El531thKey.Digit5, "#FFFFFF", 262.5, 295.5, 1252, 1302)]
    [InlineData(El531thKey.Digit6, "#FFFFFF", 402.5, 435.5, 1252, 1302)]
    [InlineData(El531thKey.Digit1, "#FFFFFF", 131, 147, 1366, 1416)]
    [InlineData(El531thKey.Digit2, "#FFFFFF", 262.5, 295.5, 1366, 1416)]
    [InlineData(El531thKey.Digit3, "#FFFFFF", 402.5, 435.5, 1366, 1416)]
    [InlineData(El531thKey.Digit0, "#FFFFFF", 122.5, 155.5, 1480, 1530)]
    [InlineData(El531thKey.OpenParenthesis, "#FFFFFF", 548, 561, 1143, 1184)]
    [InlineData(El531thKey.CloseParenthesis, "#FFFFFF", 665, 678, 1143, 1184)]
    [InlineData(El531thKey.Multiply, "#FFFFFF", 536, 573, 1260, 1295)]
    [InlineData(El531thKey.Divide, "#FFFFFF", 651, 693, 1258, 1297)]
    [InlineData(El531thKey.Add, "#FFFFFF", 533, 575, 1370, 1412)]
    [InlineData(El531thKey.Subtract, "#FFFFFF", 651, 693, 1388, 1394)]
    [InlineData(El531thKey.Equals, "#FFFFFF", 592, 634, 1493, 1516)]
    [InlineData(El531thKey.DecimalPoint, "#FFFFFF", 271, 287, 1497, 1513)]
    [InlineData(El531thKey.ChangeSign, "#FFFFFF", 381, 457, 1483, 1527)]
    [InlineData(El531thKey.Up, "#686868", 392, 410, 554, 564)]
    [InlineData(El531thKey.Down, "#686868", 392, 410, 680, 690)]
    [InlineData(El531thKey.Left, "#686868", 170, 180, 614, 630)]
    [InlineData(El531thKey.Right, "#686868", 622, 632, 614, 630)]
    public void KeyLabelIsAtItsPlace(El531thKey key, string colour, double left, double right, double top, double bottom)
    {
        var frame = Pixels.Of(OpenAtDrawingSize());
        var expected = new Rect(new Point(left, top), new Point(right, bottom));
        var search = expected.Inflate(key is El531thKey.SecondFunction or El531thKey.Alpha ? 2.9 : 4); // Inside of the ring
        var background = frame.At(search.X, search.Center.Y).R;

        var label = frame.Find(search, pixel => FindDifference(pixel) > 60);

        Assert.True(IsNear(expected, Pixels.FindBounds(label), 2.5), $"{key}: {Pixels.FindBounds(label)}");
        var strongest = label.MaxBy(point => FindDifference(frame.At(point.X, point.Y)));
        AssertColour(colour, frame.At(strongest.X, strongest.Y), 6);

        // The caps are grey, so the strongest of the three colours tells best how much of a pixel the label fills.
        int FindDifference(Color pixel) =>
            new[] { pixel.R, pixel.G, pixel.B }.Max(value => Math.Abs(value - background));
    }

    /// <summary>el531th-look.md, Keys, own choice: a pressed key moves down and gets darker.</summary>
    [AvaloniaTheory]
    [InlineData(El531thKey.Digit7, 100, 1160, 1122, Key.D7, "7")]
    [InlineData(El531thKey.Up, 340, 570, 540, Key.Up, null)]
    [InlineData(El531thKey.Sine, 200, 860, 843.7, Key.S, "s")]
    public void PressedKeyLooksPressed(El531thKey key, double x, double free, double edge, Key computerKey, string? symbol)
    {
        var window = OpenAtDrawingSize();
        var before = Pixels.Of(window);
        var isPressed = () => Pixels.Of(window).At(x, free).R < before.At(x, free).R - 4
            && Pixels.Of(window).At(FindKey(window, key).Bounds.Center.X, edge).R < 45;
        Assert.False(isPressed());

        window.KeyPress(computerKey, RawInputModifiers.None, PhysicalKey.None, symbol);
        Assert.True(isPressed());
        window.KeyRelease(computerKey, RawInputModifiers.None, PhysicalKey.None, symbol);
        Assert.Equal(before.At(x, free), Pixels.Of(window).At(x, free));

        window.MouseDown(new Point(x, free), MouseButton.Left);
        Assert.True(isPressed());
        window.MouseUp(new Point(x, free), MouseButton.Left);
        Assert.Equal(before.At(x, free), Pixels.Of(window).At(x, free));
    }

    /// <summary>el531th-look.md, Keys: only the shape of a key takes a click; beside it, the case can be dragged.</summary>
    [AvaloniaTheory]
    [InlineData(307, 541, null)] // Beside the slanted sides of the arrow keys, inside their bounding boxes
    [InlineData(495, 541, null)]
    [InlineData(307, 703, null)]
    [InlineData(144, 601, null)]
    [InlineData(658, 643, null)]
    [InlineData(400, 622, null)] // Between them
    [InlineData(67, 516, null)] // Beside the round corner of HOME
    [InlineData(400, 300, null)] // Display
    [InlineData(660, 779, null)] // The label RESET
    [InlineData(400, 60, null)] // Case
    [InlineData(5, 900, null)]
    [InlineData(400, 545, El531thKey.Up)]
    [InlineData(310, 583, El531thKey.Up)]
    [InlineData(310, 661, El531thKey.Down)]
    [InlineData(150, 622, El531thKey.Left)]
    [InlineData(652, 622, El531thKey.Right)]
    [InlineData(696, 766, El531thKey.Reset)] // Own choice: a square around the circle
    [InlineData(722, 791, El531thKey.Reset)]
    [InlineData(75, 537, El531thKey.Home)]
    public void OnlyShapesOfKeysTakeAPress(double x, double y, El531thKey? expected)
    {
        var window = OpenAtDrawingSize();
        bool? wasTaken = null;
        // The window begins to move with each press that nobody has taken.
        window.AddHandler(InputElement.PointerPressedEvent, (_, e) => wasTaken = e.Handled, handledEventsToo: true);

        window.MouseDown(new Point(x, y), MouseButton.Left);

        Assert.Equal(expected is not null, wasTaken);
        Assert.Equal(expected?.ToString(), Keys(window).SingleOrDefault(key => key.IsDown)?.Name);
        window.MouseUp(new Point(x, y), MouseButton.Left);
    }

    /// <summary>el531th-look.md, Signs: from the upper left corner of the LCD.</summary>
    [AvaloniaTheory]
    [InlineData(DisplaySigns.SecondFunction, 74, 116, 16, 29)]
    [InlineData(DisplaySigns.Hyperbolic, 130, 165, 16, 29)]
    [InlineData(DisplaySigns.Alpha, 164, 225, 16, 29)]
    [InlineData(DisplaySigns.Fix, 239, 267, 16, 29)]
    [InlineData(DisplaySigns.Sci, 267, 296, 16, 29)]
    [InlineData(DisplaySigns.Eng, 298, 334, 16, 29)]
    [InlineData(DisplaySigns.Deg, 348, 384, 16, 29)]
    [InlineData(DisplaySigns.Rad, 386, 423, 16, 29)]
    [InlineData(DisplaySigns.Grad, 371, 423, 16, 29)]
    [InlineData(DisplaySigns.Statistics, 535, 588, 12, 30)]
    [InlineData(DisplaySigns.Memory, 599, 617, 12, 30)]
    [InlineData(DisplaySigns.MoreLeft, 10, 36, 36, 51)]
    [InlineData(DisplaySigns.MoreRight, 590, 616, 36, 51)]
    [InlineData(DisplaySigns.MoreAbove, 10, 36, 59, 69)]
    [InlineData(DisplaySigns.MoreBelow, 10, 36, 77, 87)]
    [InlineData(DisplaySigns.Binary, 595, 615, 155, 195)]
    [InlineData(DisplaySigns.Pental, 595, 615, 155, 195)]
    [InlineData(DisplaySigns.Octal, 595, 615, 175, 195)]
    [InlineData(DisplaySigns.Hexadecimal, 595, 615, 155, 195)]
    public void SignIsAtItsPlace(DisplaySigns sign, double left, double right, double top, double bottom)
    {
        var expected = new Rect(new Point(left, top), new Point(right, bottom));
        var actual = Pixels.FindBounds(FindLit(OpenAtDrawingSize(), Dark with { Signs = sign }));
        Assert.True(IsNear(expected, actual, 3), $"{sign}: {actual}");
    }

    /// <summary>
    /// el531th-look.md, Signs: they do not touch each other, except DEG, RAD, and GRAD, which share letters, and the bases,
    /// which share a place. All together are the sum of the single ones.
    /// </summary>
    [AvaloniaFact]
    public void SignsDoNotTouch()
    {
        DisplaySigns[] units = [DisplaySigns.Deg, DisplaySigns.Rad, DisplaySigns.Grad];
        DisplaySigns[] bases = [DisplaySigns.Binary, DisplaySigns.Pental, DisplaySigns.Octal, DisplaySigns.Hexadecimal];
        var window = OpenAtDrawingSize();
        var signs = Enum.GetValues<DisplaySigns>().Where(sign => sign != DisplaySigns.None)
            .Select(sign => (Sign: sign, Lit: FindLit(window, Dark with { Signs = sign }))).ToList();
        foreach (var (sign, lit) in signs)
        {
            var wider = lit.SelectMany(pixel => new[] { pixel, pixel.WithX(pixel.X + 1), pixel.WithY(pixel.Y + 1) }).ToHashSet();
            foreach (var (other, otherLit) in signs.Where(other => other.Sign != sign
                && !(units.Contains(sign) && units.Contains(other.Sign)) && !(bases.Contains(sign) && bases.Contains(other.Sign))))
            {
                Assert.False(wider.Overlaps(otherLit), $"{sign} touches {other}");
            }
        }

        // GRAD and three of the bases stay out, because a shared letter that is drawn twice has darker edges.
        var separate = signs.Where(sign => sign.Sign != DisplaySigns.Grad && !bases[1..].Contains(sign.Sign)).ToList();
        var all = FindLit(window, Dark with { Signs = separate.Aggregate(DisplaySigns.None, (sum, sign) => sum | sign.Sign) });
        Assert.True(all.SetEquals(separate.SelectMany(sign => sign.Lit)));

        // The longest equation and the largest numbers do not touch them either, nor each other.
        var equation = FindLit(window, Dark with { Equation = new string('E', 12) });
        var number = FindLit(window, Dark with { Number = "-8'888'888'888.", Exponent = "-88" });
        Assert.False(equation.Overlaps(number));
        Assert.All(signs.Where(sign => !bases.Contains(sign.Sign)), sign => Assert.False(sign.Lit.Overlaps(number)));
        Assert.All(signs, sign => Assert.False(sign.Lit.Overlaps(equation)));
        var inBase = FindLit(window, Dark with { Number = "8888888888" });
        Assert.All(signs, sign => Assert.False(sign.Lit.Overlaps(inBase)));
    }

    /// <summary>el531th-look.md, Upper line: 12 places with 5 × 7 dots; each row stands a little further left.</summary>
    [AvaloniaTheory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(11)]
    public void CharacterHasItsDots(int place)
    {
        string[] rows = ["#####", "#....", "#....", "####.", "#....", "#....", "#####"]; // E, drawn by us
        var frame = Show(OpenAtDrawingSize(), Dark with { Equation = new string(' ', place) + "E" });
        for (var row = 0; row < 7; row++)
        {
            for (var column = 0; column < 5; column++)
            {
                var dot = new Point(
                    43 + (44.87 * place) + (7.28 * column) + (0.45 * (6 - row)) + 3.6, 35 + (8.6 * row) + 4.05);
                Assert.Equal(rows[row][column] == '#', frame.IsDark(dot + Lcd.Position));
            }
        }

        var bounds = Pixels.FindBounds(FindLit(frame));
        var left = 43 + (44.87 * place);
        Assert.True(IsNear(new Rect(new Point(left, 35), new Point(left + 39, 94.5)), bounds, 1.5), $"{bounds}");
    }

    /// <summary>el531th-look.md, Upper line, own choices: a triangle below the place or a rectangle around it.</summary>
    [AvaloniaTheory]
    [InlineData(0, CursorForm.Insert, 53, 69, 95, 99)]
    [InlineData(11, CursorForm.Insert, 547, 563, 95, 99)]
    [InlineData(0, CursorForm.Overwrite, 39, 86, 31, 99)]
    [InlineData(11, CursorForm.Overwrite, 533, 580, 31, 99)]
    public void CursorIsAtItsPlace(int place, CursorForm form, double left, double right, double top, double bottom)
    {
        var window = OpenAtDrawingSize();
        var cursor = FindLit(window, Dark with { CursorPlace = place, CursorForm = form });
        var expected = new Rect(new Point(left, top), new Point(right, bottom));
        Assert.True(IsNear(expected, Pixels.FindBounds(cursor), 2.5), $"{Pixels.FindBounds(cursor)}");
        Assert.False(cursor.Overlaps(FindLit(window, Dark with { Equation = "EEEEEEEEEEEE" })));
    }

    /// <summary>el531th-look.md, Upper line, own choices: at least one free pixel is between the cursor and the lower line.</summary>
    [AvaloniaTheory]
    [InlineData(CursorForm.Insert)]
    [InlineData(CursorForm.Overwrite)]
    public void CursorDoesNotTouchTheLowerLine(CursorForm form)
    {
        var window = OpenAtDrawingSize();
        var lowerLine = new HashSet<Point>();
        foreach (var mark in "'°′\"")
        {
            var number = "-" + string.Concat(Enumerable.Repeat($"8{mark}", 10));
            lowerLine.UnionWith(FindLit(window, Dark with { Number = number, Exponent = "-88" }));
        }

        var around = lowerLine.SelectMany(pixel =>
            from x in new[] { -1, 0, 1 }
            from y in new[] { -1, 0, 1 }
            select pixel + new Point(x, y)).ToHashSet();
        for (var place = 0; place < 12; place++)
        {
            var cursor = FindLit(window, Dark with { CursorPlace = place, CursorForm = form });
            Assert.NotEmpty(cursor);
            Assert.False(around.Overlaps(cursor), $"Place {place}");
        }
    }

    /// <summary>
    /// el531th-look.md, Lower line. The letters are the usual names of the segments: a at the top, b and c on the right, d
    /// at the bottom, e and f on the left, g in the middle. The capitals and small letters: manual, N-Base.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("0", "abcdef")]
    [InlineData("1", "bc")]
    [InlineData("2", "abdeg")]
    [InlineData("3", "abcdg")]
    [InlineData("4", "bcfg")]
    [InlineData("5", "acdfg")]
    [InlineData("6", "acdefg")]
    [InlineData("7", "abcf")]
    [InlineData("8", "abcdefg")]
    [InlineData("9", "abcdfg")]
    [InlineData("A", "abcefg")]
    [InlineData("b", "cdefg")]
    [InlineData("C", "adef")]
    [InlineData("d", "bcdeg")]
    [InlineData("E", "adefg")]
    [InlineData("F", "aefg")]
    [InlineData("r", "eg")]
    [InlineData("-", "g")]
    [InlineData("8.", "abcdefg.")]
    public void CharacterLightsItsSegments(string character, string expected)
    {
        var window = OpenAtDrawingSize();
        foreach (var place in new[] { 0, 4, 9 })
        {
            var frame = Show(window, Dark with { Number = character + new string(' ', 9 - place) });
            for (var other = 0; other < 10; other++)
            {
                Assert.Equal(other == place ? expected.Order() : [], LitSegments(frame, other));
            }
        }
    }

    /// <summary>el531th-look.md, Lower line: 43 wide with the slant, y 109 to 194, leaning to the right by 6°.</summary>
    [AvaloniaTheory]
    [InlineData(0, 69.5)]
    [InlineData(9, 518)]
    public void DigitIsSlantedAndHasItsSize(int place, double middle)
    {
        var frame = Show(OpenAtDrawingSize(), Dark with { Number = "8" + new string(' ', 9 - place) });
        var lit = FindLit(frame);
        Assert.True(IsNear(new Rect(middle - 21.5, 109, 43, 85), Pixels.FindBounds(lit), 1.5), $"{Pixels.FindBounds(lit)}");

        var top = Pixels.FindBounds(lit.Where(pixel => pixel.Y == 111).ToList()).Center.X;
        var bottom = Pixels.FindBounds(lit.Where(pixel => pixel.Y == 191).ToList()).Center.X;
        Assert.Equal(80 * Math.Tan(6 * Math.PI / 180), top - bottom, 1.5);
    }

    /// <summary>el531th-look.md, Lower line: the sign before 10 digits, the marks, and the exponent.</summary>
    [AvaloniaTheory]
    [InlineData("-          ", "", 10, 37, 146, 154)]
    [InlineData(" .", "", 536, 543, 189, 199)]
    [InlineData(" '", "", 542, 549, 101, 114)]
    [InlineData(" °", "", 539, 552, 100, 114)]
    [InlineData(" ′", "", 542, 549, 101, 123)]
    [InlineData(" \"", "", 539, 552, 101, 123)]
    [InlineData("", "88", 549, 615, 107.5, 176)] // With ×10
    [InlineData("", "-88", 549, 615, 107.5, 176)]
    public void MarkIsAtItsPlace(string number, string exponent, double left, double right, double top, double bottom)
    {
        var lit = FindLit(OpenAtDrawingSize(), Dark with { Number = number, Exponent = exponent });
        var expected = new Rect(new Point(left, top), new Point(right, bottom));
        Assert.True(IsNear(expected, Pixels.FindBounds(lit), 2), $"{Pixels.FindBounds(lit)}");
    }

    /// <summary>el531th-look.md, Lower line: the parts of the exponent.</summary>
    [AvaloniaFact]
    public void ExponentHasItsParts()
    {
        var window = OpenAtDrawingSize();
        var positive = FindLit(window, Dark with { Exponent = "88" });
        var negative = FindLit(window, Dark with { Exponent = "-88" });
        AssertBounds(new Rect(551, 124, 12, 5), negative.Except(positive));
        AssertBounds(new Rect(569.5, 107.5, 20, 39.5), positive.Where(pixel => pixel.Y < 150 && pixel.X < 592));
        AssertBounds(new Rect(595, 107.5, 20, 39.5), positive.Where(pixel => pixel.Y < 150 && pixel.X > 592));
        AssertBounds(new Rect(549, 156, 35, 20), positive.Where(pixel => pixel.Y > 150));

        static void AssertBounds(Rect expected, IEnumerable<Point> pixels) =>
            Assert.True(IsNear(expected, Pixels.FindBounds(pixels.ToList()), 1.5), $"{Pixels.FindBounds(pixels.ToList())} instead of {expected}");
    }

    /// <summary>el531th-look.md, Lower line: unlit parts are invisible, and after OFF the LCD is empty.</summary>
    [AvaloniaFact]
    public void SwitchedOffDisplayIsEmpty()
    {
        var window = OpenAtDrawingSize();
        var empty = ReadPane(Show(window, null));
        Assert.Equal(empty, ReadPane(Show(window, Dark)));
        Click(window, El531thKey.Digit5);
        Assert.NotEqual(empty, ReadPane(Pixels.Of(window)));

        Click(window, El531thKey.SecondFunction, El531thKey.OnClear);

        Assert.Equal(empty, ReadPane(Pixels.Of(window)));

        static List<Color> ReadPane(Pixels frame) =>
            frame.Find(Lcd, _ => true).Select(pixel => frame.At(pixel.X, pixel.Y)).ToList();
    }

    /// <summary>
    /// REQ-26, as for the HP-35. A window without a screen cannot be cut, so this checks what is visible: something just
    /// inside the outline and nothing just outside.
    /// </summary>
    [AvaloniaFact]
    public void EachModelAppearsWithItsOwnOutline()
    {
        var model = new El531thModel();
        var window = Open(model, new Hp35Model());
        AssertOutline(window, model);
        ChooseModel(window, "HP-35");
        AssertOutline(window, new Hp35Model());
        ChooseModel(window, "Sharp EL-531TH");
        AssertOutline(window, model);

        static void AssertOutline(MainWindow window, ICalculatorModel model)
        {
            const double distance = 5; // In pixels; the polygon has a margin of 1.5.
            window.UpdateLayout();
            var frame = Pixels.Of(window);
            var area = new Rect(window.ClientSize);
            var center = area.Center;
            foreach (var corner in WindowOutline.CreatePolygon(model.Outline, model.DrawingSize, window.ClientSize, scaling: 1))
            {
                var direction = (Vector)(corner - center);
                var step = direction / direction.Length * distance;
                Assert.True(frame.IsDrawn(corner - step));
                Assert.False(area.ContainsExclusive(corner + step) && frame.IsDrawn(corner + step));
            }
        }
    }

    /// <summary>REQ-26, as for the HP-35: Ctrl with the wheel scales the whole arrangement, and the keys still work.</summary>
    [AvaloniaFact]
    public void ScaledWindowKeepsTheArrangement()
    {
        var window = Open();
        var before = Keys(window).Select(key => Center(window, key)).ToList();
        var height = window.Height;

        window.MouseWheel(new Point(100, 100), new Vector(0, -2), RawInputModifiers.Control);
        Dispatcher.UIThread.RunJobs(); // The window gets its new size.
        window.UpdateLayout();

        var scale = window.Height / height;
        Assert.Equal(1 / 1.21, scale, 0.01);
        Assert.All(before.Zip(Keys(window)), pair =>
            Assert.True(Point.Distance(pair.First * scale, Center(window, pair.Second)) < 1.5));
        Click(window, El531thKey.Digit5, El531thKey.Up, El531thKey.Reset, El531thKey.Digit6);
        Assert.Equal(("", "6."), Text(window));
    }

    /// <summary>REQ-26, as for the HP-35.</summary>
    [AvaloniaFact]
    public void MenuMinimizesAndClosesTheWindow()
    {
        var window = Open();
        var isClosed = false;
        window.Closed += (_, _) => isClosed = true;

        Choose("MinimizeItem");
        Assert.Equal(WindowState.Minimized, window.WindowState);
        Choose("CloseItem");
        Assert.True(isClosed);

        void Choose(string name) => window.FindControl<MenuItem>(name)!.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
    }

    /// <summary>INV-1: the plugin brings no picture, and each font has its licence beside it.</summary>
    [AvaloniaFact]
    public void PluginContainsOnlyFontsWithTheirLicences()
    {
        const string folder = "avares://Calcseum.SharpEl531th.Plugin/Assets/Fonts/";
        var files = AssetLoader.GetAssets(new Uri("avares://Calcseum.SharpEl531th.Plugin/"), null);

        Assert.Equal(
            [
                folder + "SourceSans3-OFL.txt", folder + "SourceSans3-Regular.ttf", folder + "SourceSans3-Semibold.ttf",
                folder + "SourceSerif4-OFL.txt", folder + "SourceSerif4-SemiboldIt.ttf",
            ],
            files.Select(file => file.ToString()).Where(file => !file.Contains('!')) // An index that the build adds
                .Order(StringComparer.Ordinal));
        Assert.All(files.Where(file => file.ToString().EndsWith(".txt", StringComparison.Ordinal)), file =>
        {
            using var reader = new StreamReader(AssetLoader.Open(file));
            Assert.Contains("SIL OPEN FONT LICENSE Version 1.1", reader.ReadToEnd());
        });
    }

    /// <summary>el531th-look.md, Labels. Without its font, a label would have the right size but another shape.</summary>
    [AvaloniaTheory]
    [InlineData("Source Sans 3", FontStyle.Normal, FontWeight.Normal)]
    [InlineData("Source Sans 3", FontStyle.Normal, FontWeight.SemiBold)]
    [InlineData("Source Serif 4", FontStyle.Italic, FontWeight.SemiBold)]
    public void FontIsFound(string family, FontStyle style, FontWeight weight)
    {
        var typeface = new Typeface($"avares://Calcseum.SharpEl531th.Plugin/Assets/Fonts#{family}", style, weight);
        Assert.True(FontManager.Current.TryGetGlyphTypeface(typeface, out var font));
        Assert.StartsWith(family, font.FamilyName);
        Assert.Equal((style, weight), (font.Style, font.Weight));
    }

    /// <summary>The window with this content instead of that of the engine.</summary>
    private static Pixels Show(Window window, El531thDisplay? content)
    {
        Display(window).Content = content;
        return Pixels.Of(window);
    }

    private static HashSet<Point> FindLit(Window window, El531thDisplay content) => FindLit(Show(window, content));

    /// <summary>The dark pixels from the upper left corner of the LCD, without its rim.</summary>
    private static HashSet<Point> FindLit(Pixels frame) =>
        frame.Find(Lcd.Deflate(8), colour => colour.G < 100).Select(pixel => pixel - Lcd.Position).ToHashSet();

    /// <summary>The middle of each segment, from the measures of a digit.</summary>
    private static IEnumerable<char> LitSegments(Pixels frame, int place)
    {
        var middle = 69.5 + (49.83 * place);
        (char Name, double X, double Y)[] segments =
        [
            ('a', 0, 114), ('b', 12, 130), ('c', 12, 173), ('d', 0, 189), ('e', -12, 173), ('f', -12, 130), ('g', 0, 151.5),
        ];
        var lit = segments
            .Where(segment => IsLit(segment.X + ((151.5 - segment.Y) * Math.Tan(6 * Math.PI / 180)), segment.Y))
            .Select(segment => segment.Name);
        return (IsLit(21.5, 194) ? lit.Append('.') : lit).Order();

        bool IsLit(double x, double y) => frame.IsDark(new Point(middle + x, y) + Lcd.Position);
    }

    /// <summary>
    /// The colour of the label that a pixel on the black field belongs to, also where a letter only fills a part of it;
    /// null for the field itself.
    /// </summary>
    private static string? FindLabelColour(Color pixel)
    {
        var background = ToVector(Color.Parse(BlackField));
        var difference = ToVector(pixel) - background;
        var (colour, share, rest) = new[] { Orange, Green, White }.Select(colour =>
        {
            var full = ToVector(Color.Parse(colour)) - background;
            var share = System.Numerics.Vector3.Dot(difference, full) / full.LengthSquared();
            return (colour, share, rest: (difference - (full * share)).Length());
        }).MinBy(candidate => candidate.rest);
        return share > 0.4 && rest < 40 ? colour : null;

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
}
