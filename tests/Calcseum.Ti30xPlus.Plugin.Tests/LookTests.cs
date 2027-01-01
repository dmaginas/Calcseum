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
using static Calcseum.Ti30xPlus.Plugin.Tests.WindowDriver;

namespace Calcseum.Ti30xPlus.Plugin.Tests;

/// <summary>REQ-26 and REQ-28. Compares the drawing with the measurements in ti30x-look.md; each test names its section.</summary>
public class LookTests
{
    private const string White = "#FFFFFF";
    private const string OnWhiteKey = "#171928";
    private const string Front = "#252734";

    private static readonly Rect Pane = new(103, 364.5, 594, 243.5);
    private static readonly double[] Columns = [102.5, 228.7, 355, 481.3, 607];

    /// <summary>A screen without a dot and without a sign.</summary>
    private static readonly Ti30xScreen Dark = new Ti30xCalculator().Screen with { Cursor = null, IsOff = true };

    /// <summary>ti30x-look.md, Keys.</summary>
    [AvaloniaFact]
    public void KeysAreWhereTheMeasurementsSay()
    {
        var expected = new Dictionary<Ti30xKey, Rect>();
        Add(690, 69, Ti30xKey.Second, Ti30xKey.Mode, Ti30xKey.Delete);
        Add(791, 69, Ti30xKey.Logarithm, Ti30xKey.Math, Ti30xKey.Data);
        Add(892, 69, Ti30xKey.PowerOfE, Ti30xKey.Exponent, Ti30xKey.Probability, Ti30xKey.Table, Ti30xKey.Clear);
        Add(992, 69, Ti30xKey.Pi, Ti30xKey.Sine, Ti30xKey.Cosine, Ti30xKey.Tangent, Ti30xKey.Divide);
        Add(1093, 69, Ti30xKey.Power, Ti30xKey.Fraction, Ti30xKey.OpenParenthesis, Ti30xKey.CloseParenthesis, Ti30xKey.Multiply);
        Add(1194, 69, Ti30xKey.Square, null, null, null, Ti30xKey.Subtract);
        Add(1295, 69, Ti30xKey.Variable, null, null, null, Ti30xKey.Add);
        Add(1396, 69, Ti30xKey.Store, null, null, null, Ti30xKey.Toggle);
        Add(1496, 69, Ti30xKey.On, null, null, null, Ti30xKey.Enter);
        Add(1193, 77, null, Ti30xKey.Digit7, Ti30xKey.Digit8, Ti30xKey.Digit9);
        Add(1304.5, 77, null, Ti30xKey.Digit4, Ti30xKey.Digit5, Ti30xKey.Digit6);
        Add(1415.5, 77, null, Ti30xKey.Digit1, Ti30xKey.Digit2, Ti30xKey.Digit3);
        Add(1526.5, 77, null, Ti30xKey.Digit0, Ti30xKey.DecimalPoint, Ti30xKey.Negative);

        // The quarters of the arrow pad at x 490–689 and y 700–849: the bounds of their triangles.
        expected.Add(Ti30xKey.Left, new Rect(490, 700, 99.5, 149));
        expected.Add(Ti30xKey.Right, new Rect(589.5, 700, 99.5, 149));
        expected.Add(Ti30xKey.Up, new Rect(490, 700, 199, 74.5));
        expected.Add(Ti30xKey.Down, new Rect(490, 774.5, 199, 74.5));

        var window = OpenAtDrawingSize();
        Assert.Equal(45, expected.Count);
        Assert.Equal(45, Keys(window).Count);
        Assert.All(expected, key =>
            Assert.True(IsNear(key.Value, FindKey(window, key.Key).Bounds, 0.1), $"{key}: {FindKey(window, key.Key).Bounds}"));

        void Add(double y, double height, params Ti30xKey?[] keys)
        {
            foreach (var (x, key) in Columns.Zip(keys))
            {
                if (key is { } found)
                {
                    expected.Add(found, new Rect(x, y, 93, height));
                }
            }
        }
    }

    /// <summary>ti30x-look.md, Drawing area.</summary>
    [AvaloniaFact]
    public void PartsAreInsideTheCaseWithoutOverlap()
    {
        var model = new Ti30xModel();
        Assert.Equal(new Size(800, 1702), model.DrawingSize);
        Assert.Equal(790, model.StartHeight);
        Assert.True(IsNear(new Rect(0, 0, 800, 1702), model.Outline.Bounds, 0.1), $"{model.Outline.Bounds}");
        var window = OpenAtDrawingSize();
        Assert.Equal(Pane, Display(window).Bounds);

        var places = Keys(window).Where(key => !IsArrow(key)).Select(key => key.Bounds)
            .Append(new Rect(490, 700, 199, 149)).Append(Pane).ToList();
        Assert.Equal(43, places.Count);
        for (var i = 0; i < places.Count; i++)
        {
            Assert.All(
                [places[i].TopLeft, places[i].TopRight, places[i].BottomLeft, places[i].BottomRight],
                corner => Assert.True(model.Outline.FillContains(corner)));
            Assert.All(places.Skip(i + 1), other => Assert.False(places[i].Intersects(other)));
        }

        static bool IsArrow(CalculatorKey key) => key.Name is "Left" or "Right" or "Up" or "Down";
    }

    /// <summary>ti30x-look.md, Drawing area and Colours, at a free spot of each part.</summary>
    [AvaloniaTheory]
    [InlineData(400, 3, "#FAFAFA")] // White edge
    [InlineData(4, 850, "#D9DBDA")]
    [InlineData(795, 850, "#D9DBDA")]
    [InlineData(400, 1693, "#D9DBDA")]
    [InlineData(400, 18, Front)] // The front begins behind it
    [InlineData(11, 850, Front)]
    [InlineData(788, 850, Front)]
    [InlineData(400, 1681, Front)]
    [InlineData(400, 60, Front)]
    [InlineData(20, 644, "#171923")] // Seam
    [InlineData(780, 643, "#171923")]
    [InlineData(400, 640, Front)]
    [InlineData(145, 160, "#20090A")] // Solar cell
    [InlineData(400, 102, "#20090A")]
    [InlineData(400, 224, "#20090A")]
    [InlineData(105, 160, "#20090A")]
    [InlineData(694, 160, "#20090A")]
    [InlineData(187, 160, "#3B2D2C")]
    [InlineData(272, 160, "#3B2D2C")]
    [InlineData(357, 160, "#3B2D2C")]
    [InlineData(443, 160, "#3B2D2C")]
    [InlineData(528, 160, "#3B2D2C")]
    [InlineData(614, 160, "#3B2D2C")]
    [InlineData(400, 550, "#AAAFA7")] // Display
    [InlineData(95, 1530, Front)] // Guard beside the key on
    [InlineData(560, 720, "#636D74")] // Arrow pad and its triangles
    [InlineData(590, 775, "#636D74")]
    [InlineData(530, 745, "#636D74")]
    [InlineData(590, 723, "#8D969B")]
    [InlineData(590, 826, "#8D969B")]
    [InlineData(513, 775, "#8D969B")]
    [InlineData(667, 775, "#8D969B")]
    [InlineData(590, 698, "#0F0F11")] // Gap around it
    [InlineData(487, 775, "#0F0F11")]
    [InlineData(691, 775, "#0F0F11")]
    [InlineData(590, 851, "#0F0F11")]
    public void PartHasItsColour(double x, double y, string colour) =>
        AssertColour(colour, Pixels.Of(OpenAtDrawingSize()).At(x, y), 3);

    /// <summary>ti30x-look.md, Drawing area: each corner lies outside of its round part, a little inside it does not.</summary>
    [AvaloniaTheory]
    [InlineData(30, 37, 41, 48, "#DDDDDD")] // Dark front
    [InlineData(769, 37, 758, 48, "#DDDDDD")]
    [InlineData(30, 1662, 41, 1651, "#D9DBDA")]
    [InlineData(769, 1662, 758, 1651, "#D9DBDA")]
    [InlineData(107, 104, 112, 109, Front)] // Solar cell
    [InlineData(692, 104, 687, 109, Front)]
    [InlineData(103, 226, 106, 223, Front)]
    [InlineData(104, 365, 108, 369, Front)] // Display
    [InlineData(695, 607, 691, 603, Front)]
    public void PartHasRoundCorners(double x, double y, double insideX, double insideY, string outside)
    {
        var frame = Pixels.Of(OpenAtDrawingSize());
        AssertColour(outside, frame.At(x, y), 30);
        Assert.False(IsColour(outside, frame.At(insideX, insideY), 12), $"{frame.At(insideX, insideY)}");
    }

    /// <summary>ti30x-look.md, Display: a soft shadow about 12 wide, darkest at the top.</summary>
    [AvaloniaFact]
    public void DisplayHasItsShadow()
    {
        var frame = Pixels.Of(OpenAtDrawingSize());
        var middle = frame.At(400, 550).G;
        Assert.InRange(frame.At(400, 366).G, 0x59, middle - 50);
        Assert.InRange(frame.At(105, 550).G, frame.At(400, 366).G + 1, middle - 20);
        Assert.InRange(frame.At(694, 550).G, frame.At(400, 366).G + 1, middle - 20);
        Assert.InRange(frame.At(400, 606).G, frame.At(400, 366).G + 1, middle - 5);
        Assert.InRange(frame.At(400, 384).G, middle - 8, middle);
    }

    /// <summary>ti30x-look.md, Keys and Colours: the cap, its upper edge, and the narrow black gap.</summary>
    [AvaloniaFact]
    public void EachKeyHasItsColours()
    {
        var window = OpenAtDrawingSize();
        var frame = Pixels.Of(window);
        foreach (var place in KeyPlace.All.Where(place => !ArrowPad.IsArrow(place.Key)))
        {
            var (cap, edge) = place.Color switch
            {
                KeyColor.Light => ("#619FCD", "#A7D6F4"),
                KeyColor.Grey => ("#606A72", "#606A72"),
                KeyColor.White => ("#D3D6D6", "#F0F2F1"),
                _ => ("#262836", "#797980"),
            };
            var area = place.Area;
            AssertColour(cap, frame.At(area.Center.X, area.Bottom - 5));
            AssertColour(edge, frame.At(area.Center.X, Math.Ceiling(area.Y)), 8);
            Assert.All(
                new[] { new Point(area.Center.X, area.Bottom + 2), new Point(area.Right + 2, area.Center.Y) },
                point => AssertColour("#0F0F11", frame.At(point.X, point.Y)));
        }

        Ti30xKey[] grey = [Ti30xKey.Divide, Ti30xKey.Multiply, Ti30xKey.Subtract, Ti30xKey.Add, Ti30xKey.Toggle, Ti30xKey.Enter];
        Assert.Equal(grey.Order(), KeysOf(KeyColor.Grey).Where(key => !ArrowPad.IsArrow(key)).Order());
        Assert.Equal([Ti30xKey.Second], KeysOf(KeyColor.Light));
        Assert.Equal(12, KeysOf(KeyColor.White).Count());

        static IEnumerable<Ti30xKey> KeysOf(KeyColor color) => KeyPlace.All.Where(place => place.Color == color).Select(place => place.Key);
    }

    /// <summary>ti30x-look.md, Keys: the outer corner of the block of white keys is rounder than the others.</summary>
    [AvaloniaTheory]
    [InlineData(232.5, 1197.5, 317.5, 1197.5)] // 7: its upper left corner, and its upper right one
    [InlineData(570, 1197.5, 485.5, 1197.5)] // 9
    [InlineData(232.5, 1599, 317.5, 1599)] // 0
    [InlineData(570, 1599, 485.5, 1599)] // (−)
    public void BlockOfWhiteKeysHasRoundCorners(double x, double y, double otherX, double otherY)
    {
        var frame = Pixels.Of(OpenAtDrawingSize());
        Assert.True(frame.At(x, y).G < 0x40, $"{frame.At(x, y)}");
        Assert.True(frame.At(otherX, otherY).G > 0xC0, $"{frame.At(otherX, otherY)}");
    }

    /// <summary>ti30x-look.md, Front. The values are those of photo B; the last one is our own.</summary>
    [AvaloniaTheory]
    [InlineData(243, 436, 251, 298.5)] // TI-30X
    [InlineData(455, 555, 249, 299)] // Plus
    [InlineData(329, 474, 317, 343)] // MathPrint
    [InlineData(337, 463, 1628, 1650)] // Calcseum
    public void FrontLabelIsAtItsPlace(double left, double right, double top, double bottom)
    {
        var expected = new Rect(new Point(left, top), new Point(right, bottom));
        var label = Pixels.Of(OpenAtDrawingSize()).Find(expected.Inflate(8), colour => colour.G > 0x90);
        Assert.True(IsNear(expected, Pixels.FindBounds(label), 2), $"{Pixels.FindBounds(label)}");
    }

    /// <summary>ti30x-look.md, Front: nothing else stands there, so neither the logo nor the name of the manufacturer.</summary>
    [AvaloniaFact]
    public void FrontHasOnlyItsNames()
    {
        var frame = Pixels.Of(OpenAtDrawingSize());
        Assert.True(IsNear(new Rect(337, 1628, 126, 22), Find(new Rect(110, 1612, 580, 65)), 2));
        Assert.True(IsNear(new Rect(243, 249, 312, 94), Find(new Rect(20, 230, 760, 132)), 2));
        Assert.Equal(default, Find(new Rect(100, 25, 600, 73)));
        Assert.Equal(default, Find(new Rect(20, 612, 760, 50)));

        Rect Find(Rect area) => Pixels.FindBounds(frame.Find(area, colour => !IsColour(Front, colour, 20) && colour.G > 0x40));
    }

    /// <summary>
    /// ti30x-look.md, On the keys: the edges of the ink. Where several functions stand in one range, the letters reach its end
    /// only as far as their own height goes. The rows 1 to 3 are those of photo B, the others those of photo F.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(Ti30xKey.Second, "#32313C", 124, 172, 713, 737)]
    [InlineData(Ti30xKey.Mode, White, 239, 313, 712, 736)]
    [InlineData(Ti30xKey.Delete, White, 361, 440, 712, 736)]
    [InlineData(Ti30xKey.Logarithm, White, 116, 183, 812, 842)]
    [InlineData(Ti30xKey.Math, White, 242, 307, 812, 836)]
    [InlineData(Ti30xKey.Data, White, 373, 428, 812, 836)]
    [InlineData(Ti30xKey.Up, "#8D969B", 580, 600, 714.5, 727.5)]
    [InlineData(Ti30xKey.Down, "#8D969B", 580, 600, 821.5, 834.5)]
    [InlineData(Ti30xKey.Left, "#8D969B", 504.5, 517.5, 765, 785)]
    [InlineData(Ti30xKey.Right, "#8D969B", 662.5, 675.5, 765, 785)]
    [InlineData(Ti30xKey.PowerOfE, White, 111, 189, 903, 934)]
    [InlineData(Ti30xKey.Exponent, White, 260, 291, 911, 936)]
    [InlineData(Ti30xKey.Probability, White, 370, 426, 898, 947)]
    [InlineData(Ti30xKey.Table, White, 494, 558, 911, 936)]
    [InlineData(Ti30xKey.Clear, White, 621, 682, 911, 936)]
    [InlineData(Ti30xKey.Pi, White, 125, 169, 1002, 1044)]
    [InlineData(Ti30xKey.Sine, White, 252, 304, 1000, 1049)]
    [InlineData(Ti30xKey.Cosine, White, 379, 437, 1000, 1049)]
    [InlineData(Ti30xKey.Tangent, White, 503, 560, 1000, 1049)]
    [InlineData(Ti30xKey.Divide, White, 635, 668, 1010, 1043)]
    [InlineData(Ti30xKey.Power, White, 128, 169, 1104, 1137)]
    [InlineData(Ti30xKey.Fraction, White, 263, 285, 1104, 1146)]
    [InlineData(Ti30xKey.OpenParenthesis, White, 398, 403, 1110, 1140)]
    [InlineData(Ti30xKey.CloseParenthesis, White, 522, 530, 1110, 1140)]
    [InlineData(Ti30xKey.Multiply, White, 635, 668, 1113, 1142)]
    [InlineData(Ti30xKey.Square, White, 128, 169, 1203, 1237)]
    [InlineData(Ti30xKey.Subtract, White, 635, 668, 1226.5, 1230.5)]
    [InlineData(Ti30xKey.Variable, White, 109, 189, 1305, 1347)]
    [InlineData(Ti30xKey.Add, White, 635, 668, 1313, 1346)]
    [InlineData(Ti30xKey.Store, White, 117, 183, 1418, 1438)]
    [InlineData(Ti30xKey.Toggle, White, 615, 687, 1418, 1438)]
    [InlineData(Ti30xKey.On, White, 134, 167, 1517, 1540)]
    [InlineData(Ti30xKey.Enter, White, 618, 684, 1517, 1540)]
    [InlineData(Ti30xKey.Digit7, OnWhiteKey, 262, 288, 1210.5, 1252.5)]
    [InlineData(Ti30xKey.Digit8, OnWhiteKey, 388.5, 414.5, 1210.5, 1252.5)]
    [InlineData(Ti30xKey.Digit9, OnWhiteKey, 515, 541, 1210.5, 1252.5)]
    [InlineData(Ti30xKey.Digit4, OnWhiteKey, 262, 288, 1322, 1364)]
    [InlineData(Ti30xKey.Digit5, OnWhiteKey, 388.5, 414.5, 1322, 1364)]
    [InlineData(Ti30xKey.Digit6, OnWhiteKey, 515, 541, 1322, 1364)]
    [InlineData(Ti30xKey.Digit1, OnWhiteKey, 268, 282, 1433, 1475)] // The 1 is narrower.
    [InlineData(Ti30xKey.Digit2, OnWhiteKey, 388.5, 414.5, 1433, 1475)]
    [InlineData(Ti30xKey.Digit3, OnWhiteKey, 515, 541, 1433, 1475)]
    [InlineData(Ti30xKey.Digit0, OnWhiteKey, 262, 288, 1544, 1586)]
    [InlineData(Ti30xKey.DecimalPoint, OnWhiteKey, 395.5, 406.5, 1572.5, 1583.5)]
    [InlineData(Ti30xKey.Negative, OnWhiteKey, 502, 550, 1550, 1581)]
    public void KeyLabelIsAtItsPlace(Ti30xKey key, string colour, double left, double right, double top, double bottom)
    {
        var frame = Pixels.Of(OpenAtDrawingSize());
        var expected = new Rect(new Point(left, top), new Point(right, bottom));
        var search = expected.Inflate(6);
        var background = frame.At(search.X, search.Y);

        var label = frame.Find(search, pixel => FindShare(pixel) > 0.4);

        var tolerance = top < 960 ? 2 : 3;
        Assert.True(IsNear(expected, Pixels.FindBounds(label), tolerance), $"{key}: {Pixels.FindBounds(label)}");
        var strongest = label.MaxBy(point => FindShare(frame.At(point.X, point.Y)));
        AssertColour(colour, frame.At(strongest.X, strongest.Y), 8);

        double FindShare(Color pixel) => (double)(pixel.G - background.G) / (Color.Parse(colour).G - background.G);
    }

    /// <summary>ti30x-look.md, Above the keys: light blue and centred, in the range of its row. Only photo F gives the rows from 4 on.</summary>
    [AvaloniaFact]
    public void SecondLabelsAreAtTheirPlaces()
    {
        // The half circles of the contrast keys have their triangle beside them, and stat-reg/distr has its own edges.
        var ranges = new Dictionary<Ti30xKey, (double Left, double Right)>
        {
            [Ti30xKey.Data] = (335, 467), [Ti30xKey.Subtract] = (621, 660), [Ti30xKey.Add] = (638, 680),
        };
        (double Top, double Bottom, Ti30xKey[] Keys)[] rows =
        [
            (665, 684, [Ti30xKey.Mode, Ti30xKey.Delete]),
            (766, 786, [Ti30xKey.Data]),
            (865, 884, [Ti30xKey.Probability, Ti30xKey.Table]),
            (964, 984, [Ti30xKey.Pi, Ti30xKey.Divide]),
            (1066, 1087, [Ti30xKey.Power, Ti30xKey.Fraction, Ti30xKey.OpenParenthesis, Ti30xKey.CloseParenthesis, Ti30xKey.Multiply]),
            (1167, 1188, [Ti30xKey.Square, Ti30xKey.Digit7, Ti30xKey.Digit8, Ti30xKey.Digit9, Ti30xKey.Subtract]),
            (1267, 1287, [Ti30xKey.Variable, Ti30xKey.Add]),
            (1280, 1295, [Ti30xKey.Digit4, Ti30xKey.Digit5, Ti30xKey.Digit6]),
            (1368, 1386, [Ti30xKey.Store, Ti30xKey.Toggle]),
            (1390, 1405, [Ti30xKey.Digit1, Ti30xKey.Digit2, Ti30xKey.Digit3]),
            (1468, 1486, [Ti30xKey.On]),
            (1501, 1516, [Ti30xKey.Digit0, Ti30xKey.DecimalPoint, Ti30xKey.Negative]),
        ];
        Assert.Equal(KeyPlace.All.Count(place => place.Second.Length > 0), rows.Sum(row => row.Keys.Length));

        var window = OpenAtDrawingSize();
        var frame = Pixels.Of(window);
        foreach (var (top, bottom, keys) in rows)
        {
            var tolerance = top < 900 ? 2 : 3;
            var all = new List<Rect>();
            foreach (var key in keys)
            {
                var area = FindKey(window, key).Bounds;
                var search = new Rect(new Point(area.X - 23, top - 3), new Point(area.Right + 23, bottom + 3));
                var label = Pixels.FindBounds(frame.Find(search, IsBlue));
                all.Add(label);
                Assert.NotEqual(default, label);
                var (left, right) = ranges.TryGetValue(key, out var range) ? range : (area.Center.X - (label.Width / 2), area.Center.X + (label.Width / 2));
                Assert.True(Math.Abs(left - label.X) <= tolerance && Math.Abs(right - label.Right) <= tolerance, $"{key}: {label}");
                Assert.True(label.Y >= top - tolerance && label.Bottom <= bottom + tolerance, $"{key}: {label}");
            }

            Assert.True(Math.Abs(top - all.Min(label => label.Y)) <= tolerance, $"{top}: {all.Min(label => label.Y)}");
            Assert.True(Math.Abs(bottom - all.Max(label => label.Bottom)) <= tolerance, $"{bottom}: {all.Max(label => label.Bottom)}");
        }

        static bool IsBlue(Color pixel) => pixel.B - pixel.R > 35 && pixel.G > 0x60;
    }

    /// <summary>ti30x-look.md, Keys, own choice: a pressed key moves down and gets darker.</summary>
    [AvaloniaTheory]
    [InlineData(Ti30xKey.Digit7, Key.D7, "7")]
    [InlineData(Ti30xKey.Sine, Key.S, "s")]
    [InlineData(Ti30xKey.Second, Key.Tab, "\t")]
    [InlineData(Ti30xKey.Enter, Key.Enter, "\r")]
    public void PressedKeyLooksPressed(Ti30xKey key, Key computerKey, string symbol)
    {
        var window = OpenAtDrawingSize();
        var area = FindKey(window, key).Bounds;
        var (free, edge) = (new Point(area.X + 8, area.Bottom - 12), new Point(area.Center.X, area.Y + 1.5));
        var before = Pixels.Of(window);
        Assert.False(IsPressed());

        window.KeyPress(computerKey, RawInputModifiers.None, PhysicalKey.None, symbol);
        Assert.True(IsPressed());
        window.KeyRelease(computerKey, RawInputModifiers.None, PhysicalKey.None, symbol);
        Assert.Equal(before.At(free.X, free.Y), Pixels.Of(window).At(free.X, free.Y));

        window.MouseDown(free, MouseButton.Left);
        Assert.True(IsPressed());
        window.MouseUp(free, MouseButton.Left);
        Assert.Equal(before.At(free.X, free.Y), Pixels.Of(window).At(free.X, free.Y));

        bool IsPressed()
        {
            var frame = Pixels.Of(window);
            return frame.At(free.X, free.Y).G < before.At(free.X, free.Y).G - 6 && IsColour("#0F0F11", frame.At(edge.X, edge.Y), 3);
        }
    }

    /// <summary>ti30x-look.md, Keys, own choice: of the pad, only the pressed quarter gets darker, and nothing moves.</summary>
    [AvaloniaTheory]
    [InlineData(Ti30xKey.Left, Key.Left)]
    [InlineData(Ti30xKey.Right, Key.Right)]
    [InlineData(Ti30xKey.Up, Key.Up)]
    [InlineData(Ti30xKey.Down, Key.Down)]
    public void OnlyThePressedQuarterGetsDarker(Ti30xKey key, Key computerKey)
    {
        var quarters = new Dictionary<Ti30xKey, Point>
        {
            [Ti30xKey.Left] = new(540, 775), [Ti30xKey.Right] = new(640, 775), [Ti30xKey.Up] = new(590, 745), [Ti30xKey.Down] = new(590, 805),
        };
        var window = OpenAtDrawingSize();
        window.KeyPress(computerKey, RawInputModifiers.None, PhysicalKey.None, null);
        var frame = Pixels.Of(window);
        Assert.All(quarters, quarter =>
            AssertColour(quarter.Key == key ? "#4A5257" : "#636D74", frame.At(quarter.Value.X, quarter.Value.Y)));
        AssertColour("#0F0F11", frame.At(590, 851));
    }

    /// <summary>ti30x-look.md, Keys: only the shape of a key takes a click; beside it, the case can be dragged.</summary>
    [AvaloniaTheory]
    [InlineData(492, 702, null)] // Beside the round corners of the pad
    [InlineData(687, 702, null)]
    [InlineData(492, 847, null)]
    [InlineData(687, 847, null)]
    [InlineData(103.5, 691, null)] // Beside the round corner of 2nd
    [InlineData(231, 1195.5, null)] // Beside the rounder corner of 7
    [InlineData(211, 725, null)] // Between two keys
    [InlineData(400, 480, null)] // Display
    [InlineData(276, 675, null)] // The label quit
    [InlineData(95, 1530, null)] // Guard
    [InlineData(400, 60, null)] // Case
    [InlineData(4, 900, null)]
    [InlineData(590, 703, Ti30xKey.Up)]
    [InlineData(515, 705, Ti30xKey.Up)]
    [InlineData(590, 770, Ti30xKey.Up)]
    [InlineData(590, 846, Ti30xKey.Down)]
    [InlineData(664, 844, Ti30xKey.Down)]
    [InlineData(493, 775, Ti30xKey.Left)]
    [InlineData(495, 717, Ti30xKey.Left)]
    [InlineData(580, 775, Ti30xKey.Left)]
    [InlineData(686, 775, Ti30xKey.Right)]
    [InlineData(684, 832, Ti30xKey.Right)]
    [InlineData(104, 725, Ti30xKey.Second)]
    [InlineData(276, 1600, Ti30xKey.Digit0)]
    public void OnlyShapesOfKeysTakeAPress(double x, double y, Ti30xKey? expected)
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

    /// <summary>ti30x-look.md, Display: the entry of photo B. Each dot of the engine is at its place, and above them only DEG.</summary>
    [AvaloniaFact]
    public void EntryOfThePhotoHasItsDots()
    {
        var window = OpenAtDrawingSize();
        Click(window, Ti30xKey.Second, Ti30xKey.Square, Ti30xKey.Digit4, Ti30xKey.Digit5, Ti30xKey.Right, Ti30xKey.Add);
        Click(window, Ti30xKey.Digit1, Ti30xKey.Fraction, Ti30xKey.Digit2, Ti30xKey.Right);
        Click(window, Ti30xKey.Second, Ti30xKey.Square, Ti30xKey.Digit8, Ti30xKey.Digit0, Ti30xKey.Enter);
        Assert.Equal("√{45}+{1/2}√{80}|5√{5}", Screen(window).Lines[0]);

        var screen = Screen(window);
        var lit = FindLitDots(Pixels.Of(window));
        var expected =
            from row in Enumerable.Range(0, Ti30xScreen.Height)
            from column in Enumerable.Range(0, Ti30xScreen.Width)
            where screen.Dots[row, column] ^ IsInCursor(screen.Cursor!, row, column)
            select (row + Ti30xScreen.StatusHeight, column);
        Assert.Equal(expected.ToHashSet(), lit.Where(dot => dot.Row >= Ti30xScreen.StatusHeight).ToHashSet());

        var status = lit.Where(dot => dot.Row < Ti30xScreen.StatusHeight).ToList();
        Assert.Equal((98, 109), (status.Min(dot => dot.Column), status.Max(dot => dot.Column)));
        Assert.Equal((0, 4), (status.Min(dot => dot.Row), status.Max(dot => dot.Row)));

        static bool IsInCursor(Ti30xCursor cursor, int row, int column)
        {
            var (y, x) = (row - cursor.Top, column - cursor.Left);
            return y >= 0 && x >= 0 && y < cursor.Pattern.GetLength(0) && x < cursor.Pattern.GetLength(1) && cursor.Pattern[y, x];
        }
    }

    /// <summary>ti30x-look.md, Display: the columns and rows of each sign, the last ones included.</summary>
    [AvaloniaTheory]
    [InlineData("2ND", 3, 15, 0, 4)]
    [InlineData("FIX", 27, 37, 0, 4)]
    [InlineData("H", 41, 44, 0, 4)]
    [InlineData("B", 46, 49, 0, 4)]
    [InlineData("O", 50, 53, 0, 4)]
    [InlineData("SCI", 72, 82, 0, 4)]
    [InlineData("ENG", 84, 96, 0, 4)]
    [InlineData("DEG", 98, 109, 0, 4)]
    [InlineData("RAD", 113, 126, 0, 4)]
    [InlineData("GRAD", 139, 157, 0, 4)]
    [InlineData("▸", 162, 164, 0, 4)]
    [InlineData("▲", 172, 176, 0, 2)]
    [InlineData("▼", 180, 184, 2, 4)]
    public void SignIsAtItsPlace(string label, int left, int right, int top, int bottom)
    {
        // An angle is always shown; RAD stands beside each other sign, and DEG beside RAD.
        var screen = Dark with { IsOff = false, Angle = label == "RAD" ? AngleUnit.Degree : AngleUnit.Radian };
        var lit = label switch
        {
            "2ND" => screen with { Second = true },
            "FIX" => screen with { Fix = true },
            "H" => screen with { Base = NumberBase.Hexadecimal },
            "B" => screen with { Base = NumberBase.Binary },
            "O" => screen with { Base = NumberBase.Octal },
            "SCI" => screen with { Notation = Notation.Scientific },
            "ENG" => screen with { Notation = Notation.Engineering },
            "DEG" => screen with { Angle = AngleUnit.Degree },
            "RAD" => screen with { Angle = AngleUnit.Radian },
            "GRAD" => screen with { Angle = AngleUnit.Gradian },
            "▸" => screen with { MultiTap = true },
            "▲" => screen with { MoreAbove = true },
            _ => screen with { MoreBelow = true },
        };
        var window = OpenAtDrawingSize();
        var without = FindLitDots(Show(window, screen));
        var dots = FindLitDots(Show(window, lit)).Except(without).ToList();

        Assert.Equal((left, right), (dots.Min(dot => dot.Column), dots.Max(dot => dot.Column)));
        Assert.Equal((top, bottom), (dots.Min(dot => dot.Row), dots.Max(dot => dot.Row)));
    }

    /// <summary>Measures of the data editor (ti30x-behaviour.md): dark boxes of 8 × 7 dots with light letters; 2ND stands beside L1.</summary>
    [AvaloniaFact]
    public void MarksOfTheListsAreAtTheirPlaces()
    {
        var window = OpenAtDrawingSize();
        var screen = Dark with { IsOff = false };
        var without = FindLitDots(Show(window, screen));
        var marks = FindLitDots(Show(window, screen with { ListMarks = true })).Except(without).ToHashSet();
        foreach (var left in new[] { 0, 63, 128 })
        {
            var mark = marks.Where(dot => dot.Column >= left && dot.Column < left + 8).ToHashSet();
            marks.ExceptWith(mark);
            var edge = from row in Enumerable.Range(0, 7)
                       from column in Enumerable.Range(0, 8)
                       where row is 0 or 6 || column is 0 or 7
                       select (row, left + column);
            Assert.Superset(edge.ToHashSet(), mark);
            Assert.Equal(6, mark.Max(dot => dot.Row));
            Assert.InRange(mark.Count, 30, 46); // The letters are light.
        }

        Assert.Empty(marks);

        var second = FindLitDots(Show(window, screen with { ListMarks = true, Second = true }))
            .Where(dot => dot.Column is > 7 and < 63).ToList();
        Assert.Equal((12, 24), (second.Min(dot => dot.Column), second.Max(dot => dot.Column)));
    }

    /// <summary>ti30x-look.md, Display: no light line shows between the dots, at any size of the window.</summary>
    [AvaloniaTheory]
    [InlineData(1702)]
    [InlineData(1100)]
    [InlineData(790)]
    [InlineData(613)]
    public void DotsHaveNoGaps(double height)
    {
        var window = OpenAtDrawingSize();
        SetSize(window, height * 800 / 1702, height);
        var dots = new bool[Ti30xScreen.Height, Ti30xScreen.Width];
        for (var i = 0; i < 24 * 24; i++)
        {
            dots[20 + (i / 24), 50 + (i % 24)] = true;
        }

        var frame = Show(window, Dark with { Dots = dots });

        var scale = height / 1702;
        var block = new Rect((108 + (50 * 3.04)) * scale, (380 + (28 * 3)) * scale, 24 * 3.04 * scale, 24 * 3 * scale).Deflate(2);
        var pixels = frame.Find(block, _ => true);
        Assert.NotEmpty(pixels);
        Assert.All(pixels, pixel => AssertColour("#0A0C0B", frame.At(pixel.X, pixel.Y), 4));
    }

    /// <summary>ti30x-look.md, Display: when the calculator is off, the display is empty, and so are unlit signs.</summary>
    [AvaloniaFact]
    public void SwitchedOffDisplayIsEmpty()
    {
        var window = OpenAtDrawingSize();
        var empty = ReadPane(Show(window, null));
        Click(window, Ti30xKey.Digit5);
        Assert.NotEqual(empty, ReadPane(Pixels.Of(window)));

        Click(window, Ti30xKey.Second, Ti30xKey.On);

        Assert.Equal(empty, ReadPane(Pixels.Of(window)));

        static List<Color> ReadPane(Pixels frame) =>
            frame.Find(Pane, _ => true).Select(pixel => frame.At(pixel.X, pixel.Y)).ToList();
    }

    /// <summary>
    /// REQ-28, as for the HP-35. A window without a screen cannot be cut, so this checks what is visible: something just
    /// inside the outline and nothing just outside.
    /// </summary>
    [AvaloniaFact]
    public void EachModelAppearsWithItsOwnOutline()
    {
        var model = new TestedModel();
        var window = Open(model, new Hp35Model());
        AssertOutline(window, model);
        ChooseModel(window, "HP-35");
        AssertOutline(window, new Hp35Model());
        ChooseModel(window, model.Name);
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

    /// <summary>REQ-28, as for the HP-35: Ctrl with the wheel scales the whole arrangement, and the keys still work.</summary>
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
        Click(window, Ti30xKey.Digit5, Ti30xKey.Digit7, Ti30xKey.Left, Ti30xKey.Digit6);
        Assert.Equal("56", Screen(window).Lines[^1]);
    }

    /// <summary>REQ-28, as for the HP-35.</summary>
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
        const string folder = "avares://Calcseum.Ti30xPlus.Plugin/Assets/Fonts/";
        var files = AssetLoader.GetAssets(new Uri("avares://Calcseum.Ti30xPlus.Plugin/"), null);

        Assert.Equal(
            [
                folder + "SourceSans3-Bold.ttf", folder + "SourceSans3-Light.ttf", folder + "SourceSans3-OFL.txt",
                folder + "SourceSans3-Regular.ttf", folder + "SourceSans3-Semibold.ttf",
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

    /// <summary>ti30x-look.md, Labels. Without its font, a label would have the right size but another shape.</summary>
    [AvaloniaTheory]
    [InlineData("Source Sans 3", FontStyle.Normal, FontWeight.Light)]
    [InlineData("Source Sans 3", FontStyle.Normal, FontWeight.Normal)]
    [InlineData("Source Sans 3", FontStyle.Normal, FontWeight.SemiBold)]
    [InlineData("Source Sans 3", FontStyle.Normal, FontWeight.Bold)]
    [InlineData("Source Serif 4", FontStyle.Italic, FontWeight.SemiBold)]
    public void FontIsFound(string family, FontStyle style, FontWeight weight)
    {
        var typeface = new Typeface($"avares://Calcseum.Ti30xPlus.Plugin/Assets/Fonts#{family}", style, weight);
        Assert.True(FontManager.Current.TryGetGlyphTypeface(typeface, out var font));
        Assert.StartsWith(family, font.FamilyName);
        Assert.Equal((style, weight), (font.Style, font.Weight));
    }

    /// <summary>The window with this content instead of that of the engine.</summary>
    private static Pixels Show(Window window, Ti30xScreen? content)
    {
        Display(window).Content = content;
        return Pixels.Of(window);
    }

    /// <summary>The dark dots of a window at the size of the drawing, each read in its middle.</summary>
    private static HashSet<(int Row, int Column)> FindLitDots(Pixels frame) =>
    [
        .. from row in Enumerable.Range(0, 72)
           from column in Enumerable.Range(0, 192)
           where frame.IsDark(new Point(108 + (3.04 * (column + 0.5)), 380 + (3 * (row + 0.5))))
           select (row, column),
    ];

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
