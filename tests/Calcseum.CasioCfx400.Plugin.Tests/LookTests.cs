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
using static Calcseum.CasioCfx400.Plugin.Tests.WindowDriver;

namespace Calcseum.CasioCfx400.Plugin.Tests;

/// <summary>
/// REQ-20 and REQ-22 of the story "Users see a Casio CFX-400 true to the device". Compares the drawing with the
/// measurements in cfx400-look.md, in its units; each test names its section.
/// </summary>
public sealed class LookTests
{
    private readonly TestedModel _model = new();

    /// <summary>cfx400-look.md, Keys: the cells of the grid, 68.5 wide, between the lines of the rows.</summary>
    [AvaloniaFact]
    public void KeysAreWhereTheMeasurementsSay()
    {
        double[] columns = [67.25, 135.75, 204.25, 272.75];
        (double Y, double Height)[] rows = [(262, 38), (300.25, 38.5), (338.5, 38), (376.5, 38)];
        var window = Open(_model);

        var keys = Keys(window).Where(key => !key.Place.IsButton)
            .OrderBy(key => key.Bounds.Center.Y).ThenBy(key => key.Bounds.X).ToList();

        Assert.Equal(16, keys.Count);
        Assert.All(rows.SelectMany(row => columns.Select(x => (Center: new Point(x + CaseDrawing.Origin, row.Y), row.Height))).Zip(keys), pair =>
        {
            Assert.Equal(pair.First.Center, pair.Second.Bounds.Center);
            Assert.Equal(68.5, pair.Second.Bounds.Width);
            Assert.Equal(pair.First.Height, pair.Second.Bounds.Height);
        });
    }

    /// <summary>cfx400-look.md, Drawing area and Buttons: the outline reaches from C at the left to A at the right.</summary>
    [AvaloniaFact]
    public void OutlineHasTheMeasuredSize()
    {
        Assert.Equal(new Size(384, 425), _model.DrawingSize);
        Assert.Equal(new Rect(2, 0, 380, 425), _model.Outline.Bounds);
        Assert.Equal(600, _model.StartHeight);

        var display = Display(Open(_model)).Bounds;
        Assert.Equal(new Rect(57 + CaseDrawing.Origin, 39, 226, 113), display);
    }

    /// <summary>cfx400-look.md, Colours, at a free spot of each part (x and y in the units of cfx400-look.md).</summary>
    [AvaloniaTheory]
    [InlineData(170, 4, "#CFCFCA")] // Upper part
    [InlineData(10, 300, "#CFCFCA")] // Lower part
    [InlineData(170, 194, "#CFCFCA")] // Bar
    [InlineData(170, 203, "#F2F2EE")] // Its light stripes
    [InlineData(170, 211.5, "#F2F2EE")]
    [InlineData(170, 208.5, "#7E807C")] // The dark line between them
    [InlineData(170, 9.75, "#EDEDE8")] // Bevel
    [InlineData(170, 25, "#262624")] // Black panel
    [InlineData(170, 16.75, "#D8D8D0")] // Silver line
    [InlineData(32.75, 100, "#D8D8D0")]
    [InlineData(65, 140, "#DADBC8")] // LCD
    [InlineData(270, 45, "#CFCDB4")] // Its indicator row
    [InlineData(308, 53, "#7FD6CF")] // Colour strips
    [InlineData(308, 82, "#F2F2EE")]
    [InlineData(308, 113, "#7FD6CF")]
    [InlineData(308, 142, "#E2A070")]
    [InlineData(46, 43, "#F2F2EE")] // Squares
    [InlineData(46, 149, "#F2F2EE")]
    [InlineData(298, 44, "#F2F2EE")]
    [InlineData(298, 153, "#F2F2EE")]
    [InlineData(170, 229.5, "#A89F6A")] // Rim
    [InlineData(23.5, 300, "#A89F6A")]
    [InlineData(29.5, 300, "#2E302F")] // Key panel
    [InlineData(170, 239, "#2E302F")]
    [InlineData(101.5, 277, "#B8B595")] // Grid
    [InlineData(98, 281, "#B8B595")]
    [InlineData(33, 300, "#B8B595")]
    [InlineData(98, 277, "#2E302F")] // Free spot of the key 7
    [InlineData(-10, 145, "#C8C8C2")] // Buttons
    [InlineData(350, 62, "#C8C8C2")]
    [InlineData(350, 150, "#C8C8C2")]
    [InlineData(-4, 60, "#C8C8C2")]
    public void PartHasItsColour(double x, double y, string colour) =>
        AssertColour(colour, Pixels.Of(OpenAtLookScale(_model)).At(x, y), 3);

    /// <summary>cfx400-look.md, Drawing area: nothing is drawn beside the bar, the buttons, and the round corners.</summary>
    [AvaloniaTheory]
    [InlineData(4, 202)] // Beside the bar
    [InlineData(336, 202)]
    [InlineData(-15, 100)] // Above C
    [InlineData(-6, 50)] // Above B
    [InlineData(355, 100)] // Between L and A
    [InlineData(1, 1)] // Corners
    [InlineData(339, 1)]
    [InlineData(2, 423)]
    [InlineData(338, 423)]
    public void NothingIsDrawnBesideTheCase(double x, double y) =>
        Assert.False(Pixels.Of(OpenAtLookScale(_model)).IsDrawn(x, y));

    /// <summary>
    /// cfx400-look.md, Front labels: each label at its place and in its size; the button names turned. The area that is
    /// searched lies round the label on its background.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("Calcseum", 79, 25, 135, 34, 76, 22, 140, 37)]
    [InlineData("CFX-400", 192, 26, 267, 35, 188, 22, 272, 37)]
    [InlineData("SCIENTIFIC CALCULATOR", 85, 159, 262, 168, 82, 155, 266, 168.3)]
    [InlineData("C/ADJ", 42.5, 49, 49.5, 80, 38, 47.5, 54, 85)]
    [InlineData("MODE/AC", 42.5, 96, 49.5, 143, 38, 90, 54, 145)]
    [InlineData("LIGHT/F1", 294.5, 49, 301.5, 95, 290, 48, 304, 99)]
    [InlineData("F2/INV", 294.5, 105, 301.5, 149, 290, 100, 304, 149.3)]
    [InlineData("Square above C/ADJ", 42.5, 39.5, 49.5, 46.5, 38, 36, 54, 47.5)]
    [InlineData("Square below F2/INV", 294.5, 149.5, 301.5, 156.5, 290, 149.34, 304, 160)]
    public void FrontLabelIsAtItsPlace(
        string label, double left, double top, double right, double bottom,
        double searchLeft, double searchTop, double searchRight, double searchBottom)
    {
        var expected = new Rect(new Point(left, top), new Point(right, bottom));
        var area = new Rect(new Point(searchLeft, searchTop), new Point(searchRight, searchBottom));

        var actual = Pixels.Of(OpenAtLookScale(_model)).FindDrawing(area, 60);

        Assert.True(IsNear(expected, actual, 1.2), $"{label}: {actual} instead of {expected}");
    }

    /// <summary>INV-1, decided 2026-12-28: "Calcseum" in place of the logo, and no JAPAN N, on the front or the keys.</summary>
    [AvaloniaFact]
    public void NoLogoOfTheManufacturer()
    {
        var keys = KeyPlace.Keys.Concat(KeyPlace.Buttons).SelectMany(place => new[] { place.Label, place.F1, place.F2, place.BaseN });
        var words = CaseDrawing.FrontWords.Concat(keys).ToList();

        Assert.Equal("Calcseum", CaseDrawing.FrontWords[0]);
        Assert.Equal(["CFX-400", "SCIENTIFIC CALCULATOR", "C/ADJ", "MODE/AC", "LIGHT/F1", "F2/INV"], CaseDrawing.FrontWords[1..]);
        Assert.DoesNotContain(words, word => word.Contains("CASIO", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(words, word => word.Contains("JAPAN", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>INV-1: the plugin brings only its two fonts with their licences; no picture.</summary>
    [AvaloniaFact]
    public void PluginContainsOnlyTheFonts()
    {
        var files = AssetLoader.GetAssets(new Uri("avares://Calcseum.CasioCfx400.Plugin/"), null)
            .Select(file => file.AbsolutePath).Where(path => !path.StartsWith("/!")).Order(); // Without what Avalonia adds

        Assert.Equal(
            ["/Assets/Fonts/Arimo-OFL.txt", "/Assets/Fonts/Arimo-Variable.ttf", "/Assets/Fonts/Tinos-Italic.ttf", "/Assets/Fonts/Tinos-OFL.txt"],
            files);
    }

    /// <summary>
    /// cfx400-look.md, Keys and Colours: the main label at the lower left, F1 at the upper left, F2 at the upper right,
    /// the base-n label at the lower right, each in its colour. +/− is one label for both, in the colour of F1 (own
    /// choice); = has no base-n label.
    /// </summary>
    [AvaloniaFact]
    public void EachKeyLabelHasItsPlaceAndColour()
    {
        var window = OpenAtLookScale(_model);
        var frame = Pixels.Of(window);
        foreach (var place in KeyPlace.Keys)
        {
            var corner = place.LookPlace.TopLeft;
            Rect At(double left, double top, double right, double bottom) =>
                new(corner + new Point(left, top), corner + new Point(right, bottom));

            var f1 = At(3, 2, 34, 18);
            var f2 = At(38, 2, 66, 18);
            var main = At(12, 18, 36, 35);
            var baseN = At(37, 19, 66, 35);
            var isBoth = place.Key == Cfx400Key.Digit7;
            AssertLabel(place.Key, "F1", f1, "#3FA3A0");
            AssertLabel(place.Key, "F2", f2, isBoth ? "#3FA3A0" : "#B86A2E");
            AssertLabel(place.Key, "main", main, "#E6E0C4");
            if (place.Key == Cfx400Key.Equals)
            {
                Assert.Equal(default, frame.FindDrawing(baseN, 40));
            }
            else
            {
                AssertLabel(place.Key, "base-n", baseN, "#4FB27E");
            }

            // The main label is centred at x 24 and y 26 of the key, 12 high for a digit.
            if (place.Key <= Cfx400Key.Digit9)
            {
                var digit = frame.FindDrawing(main, 60);
                Assert.Equal(corner.X + 24, digit.Center.X, 1.5);
                Assert.Equal(corner.Y + 26, digit.Center.Y, 1.0);
                Assert.Equal(12, digit.Height, 1.0);
            }
        }

        void AssertLabel(Cfx400Key key, string name, Rect area, string colour)
        {
            var actual = frame.FindFurthest(area);
            Assert.True(IsColour(colour, actual, 12), $"{key}, {name}: {actual} instead of {colour}");
        }
    }

    /// <summary>cfx400-look.md, Keys: the small labels have their centres at y 10 and 26, 7 high.</summary>
    [AvaloniaTheory]
    [InlineData(Cfx400Key.Digit8, 3, 2, 34, 18, 22, 10)] // 1/x
    [InlineData(Cfx400Key.Divide, 38, 2, 66, 18, 52, 10)] // DEG
    [InlineData(Cfx400Key.Digit7, 37, 19, 66, 35, 50, 26)] // DEC
    [InlineData(Cfx400Key.Multiply, 38, 2, 66, 18, 52, 10)] // RAD
    public void SmallLabelIsAtItsPlace(
        Cfx400Key key, double left, double top, double right, double bottom, double centerX, double centerY)
    {
        var corner = KeyPlace.Keys.Single(place => place.Key == key).LookPlace.TopLeft;
        var area = new Rect(corner + new Point(left, top), corner + new Point(right, bottom));

        var label = Pixels.Of(OpenAtLookScale(_model)).FindDrawing(area, 40);

        Assert.Equal(corner.X + centerX, label.Center.X, 1.5);
        Assert.Equal(corner.Y + centerY, label.Center.Y, 1.0);
        Assert.Equal(7, label.Height, 1.2);
    }

    /// <summary>cfx400-look.md, Keys, own choice: a pressed cell gets lighter, a pressed button darker.</summary>
    [AvaloniaFact]
    public void PressedKeyLooksPressed()
    {
        var window = OpenAtLookScale(_model);
        var (cellX, cellY) = (33 + 62, 243 + 34); // On the key 7, beside its labels
        var (buttonX, buttonY) = (-10, 145.0); // On C
        var before = Pixels.Of(window);
        bool IsLighter(Pixels frame) => frame.At(cellX, cellY).G > before.At(cellX, cellY).G + 15;
        bool IsDarker(Pixels frame) => frame.At(buttonX, buttonY).G < before.At(buttonX, buttonY).G - 15;

        window.KeyPress(Key.D7, RawInputModifiers.None, PhysicalKey.Digit7, "7");
        Assert.True(IsLighter(Pixels.Of(window)));
        window.KeyRelease(Key.D7, RawInputModifiers.None, PhysicalKey.Digit7, "7");
        Assert.Equal(before.At(cellX, cellY), Pixels.Of(window).At(cellX, cellY));

        var point = FromLook(cellX, cellY);
        window.MouseDown(point, MouseButton.Left);
        Assert.True(IsLighter(Pixels.Of(window)));
        window.MouseUp(point, MouseButton.Left);

        point = FromLook(buttonX, buttonY);
        window.MouseDown(point, MouseButton.Left);
        Assert.True(IsDarker(Pixels.Of(window)));
        window.MouseUp(point, MouseButton.Left);
        Assert.Equal(before.At(buttonX, buttonY), Pixels.Of(window).At(buttonX, buttonY));
    }

    /// <summary>REQ-20: a click on a button reaches the watch as before, also on its visible part outside the case.</summary>
    [AvaloniaTheory]
    [InlineData(-5, 60, Cfx400Key.B)]
    [InlineData(-15, 145, Cfx400Key.C)]
    [InlineData(10, 145, Cfx400Key.C)]
    [InlineData(355, 62, Cfx400Key.L)]
    [InlineData(355, 150, Cfx400Key.A)]
    public void ClickOnAButtonPressesIt(double x, double y, Cfx400Key button)
    {
        var window = OpenAtLookScale(_model);
        Click(window, Cfx400Key.C);
        Click(window, "12+3");
        var engine = new Cfx400Watch(TestedModel.StartTime, null);
        foreach (var key in new[] { Cfx400Key.C, Cfx400Key.Digit1, Cfx400Key.Digit2, Cfx400Key.Add, Cfx400Key.Digit3, button })
        {
            engine.Press(key);
        }

        Click(window, FromLook(x, y));

        Assert.Equal(engine.Display, State(window));
    }

    /// <summary>
    /// REQ-22, as for the MG-880: only the keys and the buttons take a press; the window begins to move with each other
    /// press on the case, the display, or the labels.
    /// </summary>
    [AvaloniaTheory]
    [InlineData(170, 5, false)] // Case
    [InlineData(170, 100, false)] // Display
    [InlineData(100, 30, false)] // Calcseum
    [InlineData(46, 60, false)] // C/ADJ
    [InlineData(170, 202, false)] // Bar
    [InlineData(170, 230, false)] // Rim
    [InlineData(67, 262, true)] // Key 7
    [InlineData(273, 377, true)] // Key +
    [InlineData(-5, 60, true)] // B
    [InlineData(355, 150, true)] // A
    public void OnlyKeysAndButtonsTakeAPress(double x, double y, bool isTaken)
    {
        var window = OpenAtLookScale(_model);
        bool? wasTaken = null;
        window.AddHandler(InputElement.PointerPressedEvent, (_, e) => wasTaken = e.Handled, handledEventsToo: true);

        Click(window, FromLook(x, y));

        Assert.Equal(isTaken, wasTaken);
    }

    /// <summary>
    /// REQ-22, as for the HP-35 and the MG-880. A window without a screen cannot be cut, so this checks what is visible
    /// round the corners of the polygon that cuts the window: something just inside the outline and nothing just
    /// outside. The outline of the CFX-400 is not convex, so a point beside a corner counts only on the side of the
    /// outline it lies on.
    /// </summary>
    [AvaloniaFact]
    public void EachModelAppearsWithItsOwnOutline()
    {
        var window = Open(_model, new Hp35Model());
        AssertOutline(window, _model);
        ChooseModel(window, "HP-35");
        AssertOutline(window, new Hp35Model());
        ChooseModel(window, "Casio CFX-400");
        AssertOutline(window, _model);

        static void AssertOutline(MainWindow window, ICalculatorModel model)
        {
            const double distance = 5; // In pixels; the polygon has a margin of 1.5.
            window.UpdateLayout();
            var frame = Pixels.Of(window);
            var area = new Rect(window.ClientSize);
            var center = area.Center;
            var scale = Math.Min(area.Width / model.DrawingSize.Width, area.Height / model.DrawingSize.Height);
            Point ToDrawing(Point pixel) => ((pixel - center) / scale) + new Point(model.DrawingSize.Width / 2, model.DrawingSize.Height / 2);
            // A point counts only if it is at least 2 units away from the other side, because of the smooth edges.
            bool IsAll(Point pixel, bool isInside) => new Vector[] { new(0, 0), new(2, 0), new(-2, 0), new(0, 2), new(0, -2) }
                .All(offset => model.Outline.FillContains(ToDrawing(pixel) + offset) == isInside);
            var corners = WindowOutline.CreatePolygon(model.Outline, model.DrawingSize, window.ClientSize, scaling: 1);
            var checkedInside = 0;
            foreach (var corner in corners)
            {
                var direction = (Vector)(corner - center);
                var step = direction / direction.Length * distance;
                if (IsAll(corner - step, isInside: true))
                {
                    checkedInside++;
                    Assert.True(frame.IsDrawnInWindow(corner - step), $"Nothing drawn inside {corner}");
                }

                if (IsAll(corner + step, isInside: false))
                {
                    Assert.False(area.ContainsExclusive(corner + step) && frame.IsDrawnInWindow(corner + step), $"{model.Name}: drawn outside {corner}, {ToDrawing(corner + step)}");
                }
            }

            Assert.True(checkedInside > corners.Count / 2, $"Only {checkedInside} of {corners.Count} corners");
        }
    }

    /// <summary>REQ-22, as for the HP-35: Ctrl with the wheel scales the whole arrangement, and the keys still work.</summary>
    [AvaloniaFact]
    public void ScaledWindowKeepsTheArrangement()
    {
        var window = Open(_model);
        var before = Keys(window).Select(key => Center(window, key)).ToList();
        var height = window.Height;

        window.MouseWheel(new Point(100, 100), new Vector(0, -2), RawInputModifiers.Control);
        Dispatcher.UIThread.RunJobs(); // The window gets its new size.
        window.UpdateLayout();

        var scale = window.Height / height;
        Assert.Equal(1 / 1.21, scale, 0.01);
        Assert.All(before.Zip(Keys(window)), pair =>
            Assert.True(Point.Distance(pair.First * scale, Center(window, pair.Second)) < 1.5));
        Click(window, "C");
        Assert.Equal("C1", Display(window).Text);
        Click(window, "5");
        Assert.Equal("5.", Display(window).Text);
    }

    /// <summary>REQ-22, as for the HP-35.</summary>
    [AvaloniaFact]
    public void MenuMinimizesAndClosesTheWindow()
    {
        var window = Open(_model);
        var isClosed = false;
        window.Closed += (_, _) => isClosed = true;

        Choose("MinimizeItem");
        Assert.Equal(WindowState.Minimized, window.WindowState);
        Choose("CloseItem");
        Assert.True(isClosed);

        void Choose(string name) => window.FindControl<MenuItem>(name)!.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
    }

    internal static bool IsNear(Rect expected, Rect actual, double tolerance) =>
        Math.Abs(expected.X - actual.X) <= tolerance && Math.Abs(expected.Y - actual.Y) <= tolerance
        && Math.Abs(expected.Right - actual.Right) <= tolerance && Math.Abs(expected.Bottom - actual.Bottom) <= tolerance;

    internal static bool IsColour(string colour, Color actual, int tolerance)
    {
        var expected = Color.Parse(colour);
        return Math.Abs(expected.R - actual.R) <= tolerance && Math.Abs(expected.G - actual.G) <= tolerance
            && Math.Abs(expected.B - actual.B) <= tolerance;
    }

    internal static void AssertColour(string colour, Color actual, int tolerance = 2) =>
        Assert.True(IsColour(colour, actual, tolerance), $"{actual} instead of {colour}");
}

/// <summary>A frame of the window; the points are in the units of cfx400-look.md at <see cref="WindowDriver.LookScale"/>.</summary>
internal sealed class Pixels(byte[] bytes, int width, int height, bool isBlueFirst)
{
    public static Pixels Of(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        using var frame = window.CaptureRenderedFrame()!;
        using var buffer = frame.Lock();
        Assert.Equal(32, buffer.Format.BitsPerPixel);
        var bytes = new byte[buffer.RowBytes * buffer.Size.Height];
        System.Runtime.InteropServices.Marshal.Copy(buffer.Address, bytes, 0, bytes.Length);
        return new Pixels(bytes, buffer.RowBytes, buffer.Size.Height, buffer.Format == PixelFormat.Bgra8888);
    }

    /// <summary>The colour at a point of cfx400-look.md.</summary>
    public Color At(double x, double y)
    {
        var point = FromLook(x, y);
        return AtPixel((int)point.X, (int)point.Y);
    }

    /// <summary>The window is transparent beside the calculator.</summary>
    public bool IsDrawn(double x, double y)
    {
        var point = FromLook(x, y);
        return IsDrawnInWindow(point);
    }

    public bool IsDrawnInWindow(Point pixel) => bytes[((int)pixel.Y * width) + ((int)pixel.X * 4) + 3] > 128;

    /// <summary>A lit segment on the light LCD.</summary>
    public bool IsDark(double x, double y) => At(x, y).G < 120;

    /// <summary>The colour in the area that differs most in brightness from its upper left corner.</summary>
    public Color FindFurthest(Rect area)
    {
        var background = At(area.X, area.Y).G;
        return PixelsIn(area).Select(pixel => AtPixel(pixel.X, pixel.Y)).MaxBy(colour => Math.Abs(colour.G - background));
    }

    /// <summary>
    /// The bounds of all pixels in the area that differ in brightness from its upper left corner, in the units of
    /// cfx400-look.md; empty if there are none.
    /// </summary>
    public Rect FindDrawing(Rect area, int difference)
    {
        var background = At(area.X, area.Y).G;
        var drawing = PixelsIn(area).Where(pixel => Math.Abs(AtPixel(pixel.X, pixel.Y).G - background) > difference).ToList();
        if (drawing.Count == 0)
        {
            return default;
        }

        var scale = WindowDriver.LookScale;
        return new Rect(
            new Point((drawing.Min(pixel => pixel.X) / scale) - CaseDrawing.Origin, drawing.Min(pixel => pixel.Y) / scale),
            new Point(((drawing.Max(pixel => pixel.X) + 1) / scale) - CaseDrawing.Origin, (drawing.Max(pixel => pixel.Y) + 1) / scale));
    }

    /// <summary>The dark pixels in the area, as points of cfx400-look.md at their middle.</summary>
    public IEnumerable<Point> FindDark(Rect area)
    {
        var scale = WindowDriver.LookScale;
        return PixelsIn(area).Where(pixel => AtPixel(pixel.X, pixel.Y).G < 120)
            .Select(pixel => new Point(((pixel.X + 0.5) / scale) - CaseDrawing.Origin, (pixel.Y + 0.5) / scale));
    }

    private static Point FromLook(double x, double y) => WindowDriver.FromLook(x, y);

    private IEnumerable<(int X, int Y)> PixelsIn(Rect area)
    {
        var (topLeft, bottomRight) = (FromLook(area.Left, area.Top), FromLook(area.Right, area.Bottom));
        for (var x = (int)Math.Ceiling(topLeft.X); x < bottomRight.X; x++)
        {
            for (var y = (int)Math.Ceiling(topLeft.Y); y < Math.Min(bottomRight.Y, height); y++)
            {
                yield return (x, y);
            }
        }
    }

    private Color AtPixel(int x, int y)
    {
        var start = (y * width) + (x * 4);
        var (first, green, third) = (bytes[start], bytes[start + 1], bytes[start + 2]);
        return isBlueFirst ? Color.FromRgb(third, green, first) : Color.FromRgb(first, green, third);
    }
}
