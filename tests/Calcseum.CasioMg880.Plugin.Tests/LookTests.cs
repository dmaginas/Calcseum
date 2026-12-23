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
using static Calcseum.CasioMg880.Mg880SwitchPosition;
using static Calcseum.CasioMg880.Plugin.Tests.WindowDriver;

namespace Calcseum.CasioMg880.Plugin.Tests;

/// <summary>REQ-21 and REQ-22. Compares the drawing with the measurements in mg880-look.md; each test names its section.</summary>
public sealed class LookTests : IDisposable
{
    private readonly TestedModel _model = new();

    public void Dispose() => _model.Dispose();

    /// <summary>mg880-look.md, Keys.</summary>
    [AvaloniaFact]
    public void KeysAreWhereTheMeasurementsSay()
    {
        double[] columns = [98, 219, 340, 461, 582];
        (double Y, double Height, double[] X)[] rows =
            [(609.5, 65, columns[2..]), (720.5, 75, columns), (831.5, 75, columns), (942.5, 75, columns), (1053, 75, columns)];
        var expected = rows.SelectMany(row => row.X.Select(x => (Center: new Point(x, row.Y), row.Height))).ToList();
        var window = OpenAtDrawingSize(_model);

        var keys = Keys(window)
            .OrderBy(key => Math.Round(Center(window, key).Y)).ThenBy(key => Center(window, key).X)
            .ToList();

        Assert.Equal(23, keys.Count);
        Assert.All(expected.Zip(keys), pair =>
        {
            Assert.True(Point.Distance(pair.First.Center, Center(window, pair.Second)) <= 1);
            Assert.Equal(96, pair.Second.Bounds.Width);
            Assert.Equal(pair.First.Height, pair.Second.Bounds.Height, 1.0);
        });
    }

    /// <summary>mg880-look.md, Drawing area and Switch: the measured edges, and nothing overlaps.</summary>
    [AvaloniaFact]
    public void PartsAreInsideTheCaseWithoutOverlap()
    {
        var outline = _model.Outline;
        var window = OpenAtDrawingSize(_model);
        Assert.Equal(new Rect(0, 0, 680, 1140), outline.Bounds);
        Assert.Equal(new Rect(113, 85, 454, 123), Display(window).Bounds);

        var modeSwitch = Switch(window);
        var switchParts = Enum.GetValues<Mg880SwitchPosition>()
            .SelectMany(position => new[] { ModeSwitch.FindOval(position), ModeSwitch.FindArea(position).Deflate(0.01) })
            .Select(area => area.Translate((Vector)modeSwitch.TranslatePoint(default, window)!.Value));
        var places = Keys(window).Select(key => key.Bounds).Append(Display(window).Bounds).Concat(switchParts).ToList();

        Assert.Equal(23 + 1 + 6, places.Count);
        for (var i = 0; i < places.Count; i++)
        {
            Assert.All(
                [places[i].TopLeft, places[i].TopRight, places[i].BottomLeft, places[i].BottomRight],
                corner => Assert.True(outline.FillContains(corner)));
            Assert.All(places.Skip(i + 1), other => Assert.False(places[i].Intersects(other)));
        }
    }

    /// <summary>mg880-look.md, Colours, at a free spot of each part. The lines of the brushed front change it a little.</summary>
    [AvaloniaTheory]
    [InlineData(340, 5, "#22221E")] // Black edge at the top
    [InlineData(340, 1135, "#22221E")] // Black edge at the bottom
    [InlineData(500, 550, "#C8CAC7")] // Front
    [InlineData(12, 700, "#E9EAE6")] // Light strips
    [InlineData(667, 700, "#E9EAE6")]
    [InlineData(340, 35, "#B4B6AF")] // Panel around the display
    [InlineData(340, 53, "#191A16")] // Bezel
    [InlineData(340, 74, "#6E776F")] // Grey frame
    [InlineData(130, 160, "#A3A88F")] // LCD
    [InlineData(340, 301, "#2A2B2A")] // Thin line
    [InlineData(340, 438, "#7A7458")] // Brown stripe
    [InlineData(67, 474, "#7A7458")] // Oval OFF
    [InlineData(156, 474, "#E04E0A")] // Oval of the melody mode
    [InlineData(246, 474, "#40609A")] // Oval CAL
    [InlineData(156, 510, "#E04E0A")]
    [InlineData(120, 610, "#22221E")] // Slot; the slider is at the right
    [InlineData(575, 407, "#40609A")] // Foot of the badge
    [InlineData(555, 377, "#E04E0A")] // Notes of the badge
    [InlineData(591, 371, "#E04E0A")]
    [InlineData(0, 700, "#A3A5A2")] // Outer edge of the front
    [InlineData(679, 700, "#A3A5A2")]
    [InlineData(132, 561, "#2A2B2A")] // Square at a line of the switch
    [InlineData(154, 504, "#F2F2EE")] // Head of the melody sign
    [InlineData(173, 610, "#3A3933")] // Slider
    [InlineData(182, 610, "#8A8C86")] // Its ridge
    [InlineData(541, 188, "#1E231F")] // Lit segment: the point of 0.
    [InlineData(524, 134, "#1E231F")] // The upper bar of the 0
    public void PartHasItsColour(double x, double y, string colour) =>
        AssertColour(colour, Pixels.Of(OpenAtDrawingSize(_model)).At(x, y), 5);

    /// <summary>mg880-look.md, Keys and Colours.</summary>
    [AvaloniaFact]
    public void EachKeyHasItsColours()
    {
        var window = OpenAtDrawingSize(_model);
        var frame = Pixels.Of(window);
        foreach (var key in Enum.GetValues<Mg880Key>())
        {
            var bounds = FindKey(window, key).Bounds;
            var middle = Math.Floor(bounds.Center.Y);
            AssertColour(key == Mg880Key.Game ? "#3C6CC0" : "#5C5B52", frame.At(bounds.X + 13, middle));
            AssertColour("#22221E", frame.At(bounds.X + 3, middle));
            AssertColour("#22221E", frame.At(bounds.Right - 4, middle));
            AssertColour(key == Mg880Key.Game ? "#6D93D6" : "#7D7C72", frame.At(bounds.X + 7, middle)); // Lighter edge
            AssertColour("#F2F2EE", frame.FindFurthest(bounds.Deflate(12)));
        }
    }

    /// <summary>
    /// mg880-look.md, Colours. These strokes are too thin to fill a pixel for certain, so the pixel that differs most from
    /// the background counts, and it may still contain a little of it.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("GAME beside CAL", 291, 487, 55, 18, "#7483A0", 4)]
    [InlineData("Outline of the panel", 26, 150, 8, 4, "#6F716C", 18)] // 1.5 wide on the edge between two pixels, so each is only filled by three quarters
    [InlineData("OFF", 48, 487, 38, 18, "#F2F2EE", 4)]
    [InlineData("CAL", 226, 487, 40, 18, "#F2F2EE", 4)]
    [InlineData("GAME in the badge", 537, 393, 79, 14, "#F2F2EE", 4)]
    [InlineData("Calcseum", 48, 358, 127, 27, "#2A2B2A", 4)]
    [InlineData("MG-880", 423, 362, 76, 20, "#2A2B2A", 4)]
    [InlineData("ELECTRONIC CALCULATOR", 179, 363, 222, 18, "#2A2B2A", 4)]
    [InlineData("AUTO POWER-OFF", 475, 488, 153, 18, "#2A2B2A", 4)]
    [InlineData("MELODY", 62, 653, 72, 18, "#2A2B2A", 4)]
    public void ThinStrokeHasItsColour(
        string part, double x, double y, double width, double height, string colour, int tolerance)
    {
        var actual = Pixels.Of(OpenAtDrawingSize(_model)).FindFurthest(new Rect(x, y, width, height));
        Assert.True(IsColour(colour, actual, tolerance), $"{part}: {actual} instead of {colour}");
    }

    /// <summary>mg880-look.md, Front labels, Switch, and Keys: each label is at its place and has its size.</summary>
    [AvaloniaTheory]
    [InlineData("Calcseum", 51, 361, 172, 382)]
    [InlineData("ELECTRONIC CALCULATOR", 182, 366, 398, 378)]
    [InlineData("Upright line", 411, 364, 413, 380)]
    [InlineData("MG-880", 426, 365, 496, 379)]
    [InlineData("GAME in the badge", 540, 394.5, 613, 405.5)]
    [InlineData("OFF", 51, 490, 83, 502)]
    [InlineData("Melody sign", 148, 483, 166, 509)]
    [InlineData("CAL", 229, 490, 263, 502)]
    [InlineData("GAME beside CAL", 294, 490, 343, 502)]
    [InlineData("AUTO POWER-OFF", 478, 491, 625, 503)]
    [InlineData("MELODY", 65.5, 656, 130.5, 668)]
    [InlineData("GAME", 73.5, 762, 122.5, 774)]
    [InlineData("Si above 7", 212, 665, 226, 677)]
    [InlineData("Do above 8", 329.5, 665, 350.5, 677)]
    [InlineData("Re above 9", 451, 665, 471, 677)]
    [InlineData("Fa above 4", 210.5, 776, 227.5, 788)]
    [InlineData("Sol above 5", 328, 776, 352, 788)]
    [InlineData("La above 6", 452.5, 776, 469.5, 788)]
    [InlineData("Do above 1", 208.5, 886, 229.5, 898)]
    [InlineData("Re above 2", 330, 886, 350, 898)]
    [InlineData("Mi above 3", 452.5, 886, 469.5, 898)]
    [InlineData("Si above 0", 212, 997, 226, 1009)]
    [InlineData("La above the point", 331.5, 988, 348.5, 1000)]
    [InlineData("ON", 86, 1095, 110, 1107)]
    [InlineData("AIM", 325.5, 1095, 354.5, 1107)]
    [InlineData("FIRE", 566, 1095, 598, 1107)]
    public void LabelIsAtItsPlace(string label, double left, double top, double right, double bottom)
    {
        var expected = new Rect(new Point(left, top), new Point(right, bottom));
        var actual = Pixels.Of(OpenAtDrawingSize(_model)).FindDrawing(expected.Inflate(3), 25);

        Assert.True(IsNear(expected, actual, 2), $"{label}: {actual} instead of {expected}");
    }

    /// <summary>mg880-look.md, Keys: a label is in the centre and has the measured size.</summary>
    [AvaloniaTheory]
    [InlineData(Mg880Key.Digit0, 30, 27)]
    [InlineData(Mg880Key.Digit1, 9, 27)]
    [InlineData(Mg880Key.Digit2, 30, 27)]
    [InlineData(Mg880Key.Digit3, 30, 27)]
    [InlineData(Mg880Key.Digit4, 30, 27)]
    [InlineData(Mg880Key.Digit5, 30, 27)]
    [InlineData(Mg880Key.Digit6, 30, 27)]
    [InlineData(Mg880Key.Digit7, 30, 27)]
    [InlineData(Mg880Key.Digit8, 30, 27)]
    [InlineData(Mg880Key.Digit9, 30, 27)]
    [InlineData(Mg880Key.MemoryRecall, 58, 22)]
    [InlineData(Mg880Key.MemorySubtract, 58, 22)]
    [InlineData(Mg880Key.MemoryAdd, 58, 22)]
    [InlineData(Mg880Key.AllClear, 44, 27)]
    [InlineData(Mg880Key.Clear, 28, 27)]
    [InlineData(Mg880Key.Percent, 40, 26)]
    [InlineData(Mg880Key.Divide, 37, 28)]
    [InlineData(Mg880Key.Multiply, 28, 28)]
    [InlineData(Mg880Key.Subtract, 33, 4.5)]
    [InlineData(Mg880Key.Equals, 33, 18)]
    [InlineData(Mg880Key.Add, 35, 28)]
    [InlineData(Mg880Key.DecimalPoint, 6, 6)]
    [InlineData(Mg880Key.Game, 27, 27)]
    public void KeyLabelHasItsSize(Mg880Key key, double width, double height)
    {
        var window = OpenAtDrawingSize(_model);
        var cap = FindKey(window, key).Bounds.Deflate(10);
        var expected = new Rect(cap.Center.X - width / 2, cap.Center.Y - height / 2, width, height);

        var actual = Pixels.Of(window).FindDrawing(cap, 50);

        Assert.True(IsNear(expected, actual, 2), $"{key}: {actual} instead of {expected}");
    }

    /// <summary>mg880-look.md, Keys: thin blue frames around the blue key, AIM, and FIRE, interrupted nowhere.</summary>
    [AvaloniaTheory]
    [InlineData(43, 672, 153, 779)]
    [InlineData(285, 1004, 395, 1112)]
    [InlineData(527, 1004, 637, 1112)]
    public void BlueFrameIsClosed(int left, int top, int right, int bottom)
    {
        var frame = Pixels.Of(OpenAtDrawingSize(_model));
        for (var x = left; x < right; x++)
        {
            AssertBlue(x, top);
            AssertBlue(x, bottom - 1);
        }

        for (var y = top; y < bottom; y++)
        {
            AssertBlue(left, y);
            AssertBlue(right - 1, y);
        }

        void AssertBlue(int x, int y) => AssertColour("#40609A", frame.At(x, y));
    }

    /// <summary>mg880-look.md, Keys, own choice: the cap of a pressed key moves down and gets darker.</summary>
    [AvaloniaFact]
    public void PressedKeyLooksPressed()
    {
        var window = OpenAtDrawingSize(_model);
        var free = new Point(190, 740); // On the key 7, beside its label
        var edge = new Point(219, 691); // Its upper edge, which moves away
        var before = Pixels.Of(window);
        var isPressed = () => Pixels.Of(window).At(free.X, free.Y).R < before.At(free.X, free.Y).R - 15
            && Pixels.Of(window).At(edge.X, edge.Y).R < 50;
        Assert.False(isPressed());

        window.KeyPress(Key.D7, RawInputModifiers.None, PhysicalKey.Digit7, "7");
        Assert.True(isPressed());
        window.KeyRelease(Key.D7, RawInputModifiers.None, PhysicalKey.Digit7, "7");
        Assert.Equal(before.At(free.X, free.Y), Pixels.Of(window).At(free.X, free.Y));

        window.MouseDown(free, MouseButton.Left);
        Assert.True(isPressed());
        window.MouseUp(free, MouseButton.Left);
        Assert.Equal(before.At(free.X, free.Y), Pixels.Of(window).At(free.X, free.Y));
    }

    /// <summary>
    /// mg880-look.md, Display. The letters are the usual names of the segments: a at the top, b and c on the right, d at
    /// the bottom, e and f on the left, g in the middle. The bars of <c>≡</c> and <c>=</c>: mg880-behaviour.md, Game.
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
    [InlineData("E", "adefg")]
    [InlineData("n", "ceg")]
    [InlineData("≡", "adg")]
    [InlineData("=", "dg")]
    [InlineData("-", "g")]
    [InlineData(" ", "")]
    [InlineData(" .", ".")]
    [InlineData("8.", "abcdefg.")]
    public void CharacterLightsItsSegments(string character, string expected)
    {
        var display = OpenDisplay();
        for (var position = 0; position < 8; position++)
        {
            var frame = Show(display, new string(' ', position) + character);
            for (var other = 0; other < 8; other++)
            {
                Assert.Equal(other == position ? expected.Order() : [], LitSegments(frame, other));
            }
        }
    }

    /// <summary>mg880-look.md, Display: 36 wide with their slant, y 131 to 192, and leaning to the right by 8°.</summary>
    [AvaloniaTheory]
    [InlineData(0, 194)]
    [InlineData(7, 524)]
    public void DigitIsSlantedAndHasItsSize(int position, double center)
    {
        var frame = Show(OpenDisplay(), new string(' ', position) + "8");
        var expected = new Rect(center - 18, 131, 36, 61);
        var digit = frame.FindDrawing(new Rect(116, 126, 448, 78), 60);
        Assert.True(IsNear(expected, digit, 2), $"{digit} instead of {expected}");

        // From the middle of the upper bar to that of the lower one.
        var top = frame.FindDrawing(new Rect(center - 22, 132, 44, 1), 60).Center.X;
        var bottom = frame.FindDrawing(new Rect(center - 22, 190, 44, 1), 60).Center.X;
        Assert.Equal(58 * Math.Tan(8 * Math.PI / 180), top - bottom, 1.5);
    }

    /// <summary>mg880-look.md, Display: each sign is above the digits, also above 8 at each position.</summary>
    [AvaloniaTheory]
    [InlineData("GAME OVER", 163, 318)]
    [InlineData("M", 390, 410)]
    [InlineData("K", 461.5, 478.5)]
    public void SignIsAtItsPlace(string sign, double left, double right)
    {
        var display = OpenDisplay();
        var row = new Rect(116, 95, 448, 34); // Above the digits
        Assert.Equal(default, Show(display, "88888888").FindDrawing(row, 60));

        display.IsGameOver = sign == "GAME OVER";
        display.HasMemory = sign == "M";
        display.HasConstant = sign == "K";
        var actual = Show(display, "88888888").FindDrawing(row, 60);

        var expected = new Rect(new Point(left, 99), new Point(right, 119));
        Assert.True(IsNear(expected, actual, 2), $"{sign}: {actual} instead of {expected}");
    }

    /// <summary>mg880-look.md, Display: unlit segments are invisible, and OFF leaves the LCD empty.</summary>
    [AvaloniaFact]
    public void SwitchedOffDisplayIsEmpty()
    {
        var window = OpenAtDrawingSize(_model);
        var pane = Display(window).Bounds.Deflate(5);
        Click(window, Mg880Key.Digit5);
        Click(window, Mg880Key.MemoryAdd);
        Assert.NotEqual(default, Pixels.Of(window).FindDrawing(pane, 3));

        ClickSwitch(window, Off);
        Assert.Equal(default, Pixels.Of(window).FindDrawing(pane, 3));
    }

    /// <summary>mg880-look.md, Switch. The clicks: own choice.</summary>
    [AvaloniaTheory]
    [InlineData(67, 496, Off)] // Ovals
    [InlineData(30, 496, Off)]
    [InlineData(156.5, 496, Melody)]
    [InlineData(156.5, 466, Melody)]
    [InlineData(246, 496, Calculator)]
    [InlineData(284, 496, Calculator)]
    [InlineData(112, 600, Off)] // Thirds of the slot
    [InlineData(139, 600, Off)]
    [InlineData(143, 600, Melody)]
    [InlineData(171, 638, Melody)]
    [InlineData(175, 600, Calculator)]
    [InlineData(202, 580, Calculator)]
    public void ClickMovesTheSwitch(double x, double y, Mg880SwitchPosition expected)
    {
        var window = OpenAtDrawingSize(_model);
        ClickSwitch(window, expected == Off ? Calculator : Off);
        Assert.NotEqual(expected, Switch(window).Position);

        Click(window, new Point(x, y));

        Assert.Equal(expected, Switch(window).Position);
        Assert.Equal(expected == Off ? "" : "0.", Text(window));
        var frame = Pixels.Of(window);
        double[] sliders = [122, 152, 192]; // Beside the ridge, where the slider is only in one position
        Assert.Equal(sliders[(int)expected], Assert.Single(sliders, slider => frame.At(slider, 610).R > 45));
        double[] ridges = [132, 157, 182];
        Assert.Equal(ridges[(int)expected], Assert.Single(ridges, ridge => frame.At(ridge, 610).R > 120));
    }

    /// <summary>mg880-look.md, Switch: the space between the ovals and the slot belongs to the case, which can be dragged there.</summary>
    [AvaloniaTheory]
    [InlineData(100, 550, false)] // Between the lines
    [InlineData(200, 545, false)]
    [InlineData(67, 545, false)] // On a line
    [InlineData(112, 494, false)] // Between two ovals
    [InlineData(27, 465, false)] // Beside the round corner of an oval
    [InlineData(60, 610, false)] // Beside the slot
    [InlineData(230, 610, false)]
    [InlineData(300, 540, false)] // Beside the switch
    [InlineData(340, 160, false)] // Display
    [InlineData(67, 480, true)] // Oval
    [InlineData(120, 610, true)] // Slot
    [InlineData(219, 720, true)] // Key
    public void OnlySwitchAndKeysTakeAPress(double x, double y, bool isTaken)
    {
        var window = OpenAtDrawingSize(_model);
        ClickSwitch(window, Melody);
        bool? wasTaken = null;
        // The window begins to move with each press that nobody has taken.
        window.AddHandler(InputElement.PointerPressedEvent, (_, e) => wasTaken = e.Handled, handledEventsToo: true);

        Click(window, new Point(x, y));

        Assert.Equal(isTaken, wasTaken);
        Assert.Equal(isTaken && y < 700 ? Off : Melody, Switch(window).Position);
    }

    /// <summary>
    /// REQ-22, as for the HP-35. A window without a screen cannot be cut, so this checks what is visible: something just
    /// inside the outline and nothing just outside.
    /// </summary>
    [AvaloniaFact]
    public void EachModelAppearsWithItsOwnOutline()
    {
        var window = Open(_model, new Hp35Model());
        AssertOutline(window, _model);
        ChooseModel(window, "HP-35");
        AssertOutline(window, new Hp35Model());
        ChooseModel(window, "Casio MG-880");
        AssertOutline(window, _model);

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

    /// <summary>REQ-22; mg880-look.md, Drawing area: the case fills the area, but not its round corners.</summary>
    [AvaloniaFact]
    public void CornersOfTheCaseAreRound()
    {
        var frame = Pixels.Of(OpenAtDrawingSize(_model));
        foreach (var x in new[] { 0, 679 })
        {
            foreach (var y in new[] { 0, 1139 })
            {
                Assert.False(frame.IsDrawn(new Point(x, y)));
                Assert.True(frame.IsDrawn(new Point(Math.Abs(x - 5), Math.Abs(y - 5))));
            }

            Assert.True(frame.IsDrawn(new Point(x, 570)));
        }
    }

    /// <summary>REQ-22, as for the HP-35: Ctrl with the wheel scales the whole arrangement, and the switch and keys still work.</summary>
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
        Click(window, Mg880Key.Digit5);
        Assert.Equal("5.", Text(window));
        ClickSwitch(window, Off);
        Assert.Equal("", Text(window));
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

    /// <summary>INV-1: the plugin is drawn only with lines and areas, so it brings no picture and no font.</summary>
    [AvaloniaFact]
    public void PluginContainsNoFiles()
    {
        Assert.Empty(AssetLoader.GetAssets(new Uri("avares://Calcseum.CasioMg880.Plugin/"), null));
        Assert.Empty(typeof(Mg880Model).Assembly.GetManifestResourceNames());
    }

    /// <summary>The LCD alone, at its place of the drawing: no view overwrites its text with that of the engine.</summary>
    private static LiquidCrystalDisplay OpenDisplay()
    {
        var display = new LiquidCrystalDisplay();
        new Window { Content = new Canvas { Children = { display } }, Width = 700, Height = 400 }.Show();
        return display;
    }

    private static Pixels Show(LiquidCrystalDisplay display, string text)
    {
        display.Text = text;
        Dispatcher.UIThread.RunJobs();
        return Pixels.Of((Window)TopLevel.GetTopLevel(display)!);
    }

    /// <summary>The middle of each segment, from the measures of a digit: 36 wide with its slant, 61 high from y 131.</summary>
    private static IEnumerable<char> LitSegments(Pixels frame, int position)
    {
        var center = 194 + 47.2 * position;
        (char Name, double X, double Y)[] segments =
        [
            ('a', 0, 134.5), ('b', 10.2, 147), ('c', 10.2, 176), ('d', 0, 188.5),
            ('e', -10.2, 176), ('f', -10.2, 147), ('g', 0, 161.5),
        ];
        var lit = segments
            .Where(segment => frame.IsDark(center + segment.X + (161.5 - segment.Y) * Math.Tan(8 * Math.PI / 180), segment.Y))
            .Select(segment => segment.Name);
        return (frame.IsDark(center + 17, 188) ? lit.Append('.') : lit).Order();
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

    private static void AssertColour(string colour, Color actual, int tolerance = 2)
    {
        var expected = Color.Parse(colour);
        Assert.InRange(actual.R, expected.R - tolerance, expected.R + tolerance);
        Assert.InRange(actual.G, expected.G - tolerance, expected.G + tolerance);
        Assert.InRange(actual.B, expected.B - tolerance, expected.B + tolerance);
    }

    private sealed class Pixels(byte[] bytes, int width, bool isBlueFirst)
    {
        public static Pixels Of(Window window)
        {
            using var frame = window.CaptureRenderedFrame()!;
            using var buffer = frame.Lock();
            Assert.Equal(32, buffer.Format.BitsPerPixel);
            var bytes = new byte[buffer.RowBytes * buffer.Size.Height];
            System.Runtime.InteropServices.Marshal.Copy(buffer.Address, bytes, 0, bytes.Length);
            return new Pixels(bytes, buffer.RowBytes, buffer.Format == PixelFormat.Bgra8888);
        }

        public Color At(double x, double y)
        {
            var start = (int)y * width + (int)x * 4;
            var (first, green, third) = (bytes[start], bytes[start + 1], bytes[start + 2]);
            return isBlueFirst ? Color.FromRgb(third, green, first) : Color.FromRgb(first, green, third);
        }

        /// <summary>The window is transparent beside the calculator.</summary>
        public bool IsDrawn(Point point) => bytes[(int)point.Y * width + (int)point.X * 4 + 3] > 128;

        /// <summary>A lit segment on the light LCD.</summary>
        public bool IsDark(double x, double y) => At(x, y).R < 80;

        /// <summary>The colour in the area that differs most in brightness from its upper left corner.</summary>
        public Color FindFurthest(Rect area)
        {
            var background = At(area.X, area.Y).G;
            return (from x in Enumerable.Range((int)area.X, (int)area.Width)
                    from y in Enumerable.Range((int)area.Y, (int)area.Height)
                    select At(x, y)).MaxBy(colour => Math.Abs(colour.G - background));
        }

        /// <summary>The bounds of all pixels in the area that differ in brightness from its upper left corner; empty if there are none.</summary>
        public Rect FindDrawing(Rect area, int difference)
        {
            var background = At(Math.Ceiling(area.X), Math.Ceiling(area.Y)).G;
            var drawing = new List<Point>();
            for (var x = Math.Ceiling(area.X); x < area.Right; x++)
            {
                for (var y = Math.Ceiling(area.Y); y < area.Bottom; y++)
                {
                    if (Math.Abs(At(x, y).G - background) > difference)
                    {
                        drawing.Add(new Point(x, y));
                    }
                }
            }

            return drawing.Count == 0
                ? default
                : new Rect(
                    new Point(drawing.Min(point => point.X), drawing.Min(point => point.Y)),
                    new Point(drawing.Max(point => point.X) + 1, drawing.Max(point => point.Y) + 1));
        }
    }
}
