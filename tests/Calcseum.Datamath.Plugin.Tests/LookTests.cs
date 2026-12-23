using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.App;
using static Calcseum.Datamath.Plugin.Tests.WindowDriver;

namespace Calcseum.Datamath.Plugin.Tests;

/// <summary>Compares the drawing with the measurements in datamath-look.md.</summary>
public class LookTests
{
    private const double SwitchX = 78;

    /// <summary>datamath-look.md, Keys: 1 % of the drawing width is the limit of the plan.</summary>
    [AvaloniaFact]
    public void KeysAreWhereTheMeasurementsSay()
    {
        double[] columns = [200.5, 343.5, 486.5, 629.5];
        (double Y, double[] X)[] rows =
            [(653, columns), (796.5, columns), (940, columns), (1083.5, columns), (1227, [236.5, 415, 593.5])];
        var expected = rows.SelectMany(row => row.X.Select(x => new Point(x, row.Y))).ToList();
        var window = OpenAtDrawingSize();

        var keys = Keys(window)
            .OrderBy(key => Math.Round(Center(window, key).Y)).ThenBy(key => Center(window, key).X)
            .ToList();

        Assert.Equal(expected.Count, keys.Count);
        Assert.All(expected.Zip(keys), pair => Assert.True(Point.Distance(pair.First, Center(window, pair.Second)) < 8.3));
        Assert.All(keys, key => Assert.Equal(110, key.Bounds.Height));
        Assert.All(keys, key => Assert.Equal(key.Name is "Digit0" or "Equals" ? 182 : 110, key.Bounds.Width));
    }

    [AvaloniaFact]
    public void SwitchAndKeysAreInsideTheCaseWithoutOverlap()
    {
        var outline = new DatamathModel().Outline;
        var window = OpenAtDrawingSize();
        var places = window.GetVisualDescendants().OfType<Button>().Select(button => button.Bounds).ToList();

        Assert.Equal(20, places.Count);
        for (var i = 0; i < places.Count; i++)
        {
            Assert.True(outline.Bounds.Contains(places[i]));
            Assert.True(outline.FillContains(places[i].Center));
            Assert.All(places.Skip(i + 1), other => Assert.False(places[i].Intersects(other)));
        }

        // The slot is dark, and the outline does not cut it (datamath-look.md, Switch).
        var slot = new Rect(66, 110, 24, 120);
        Assert.All(
            [slot.TopLeft, slot.TopRight, slot.BottomLeft, slot.BottomRight],
            corner => Assert.True(outline.FillContains(corner)));
        var frame = Pixels.Of(window);
        Point[] inside = [new(67, 200), new(88, 200), new(SwitchX, 111), new(SwitchX, 228)];
        Point[] outside = [new(64, 200), new(91, 200), new(SwitchX, 108), new(SwitchX, 231)];
        Assert.All(inside, point => Assert.True(frame.At(point.X, point.Y).R < 50));
        Assert.All(outside, point => Assert.True(frame.At(point.X, point.Y).R > 100));
    }

    /// <summary>datamath-look.md, Drawing area.</summary>
    [AvaloniaFact]
    public void OutlineFollowsTheMeasurements()
    {
        var outline = new DatamathModel().Outline;

        AssertNear(new Rect(35, 35, 760, 1390), outline.Bounds);
        foreach (var (y, left) in new[] { (300, 50), (800, 35), (1000, 35) })
        {
            Assert.True(outline.FillContains(new Point(left + 2, y)));
            Assert.False(outline.FillContains(new Point(left - 2, y)));
            Assert.True(outline.FillContains(new Point(830 - left - 2, y)));
            Assert.False(outline.FillContains(new Point(830 - left + 2, y)));
        }

        static void AssertNear(Rect expected, Rect actual)
        {
            Assert.Equal(expected.X, actual.X, 1.0);
            Assert.Equal(expected.Y, actual.Y, 1.0);
            Assert.Equal(expected.Right, actual.Right, 1.0);
            Assert.Equal(expected.Bottom, actual.Bottom, 1.0);
        }
    }

    /// <summary>datamath-look.md, Colours, at a free spot of each part.</summary>
    [AvaloniaTheory]
    [InlineData(415, 150, "#B8A078")] // Case
    [InlineData(415, 1355, "#C5AC80")] // Light rim
    [InlineData(415, 1400, "#A38D68")] // Front edge
    [InlineData(160, 334, "#3A0A10")] // Red window
    [InlineData(415, 410, "#0A0808")] // Recess
    [InlineData(550, 500, "#1D1D1C")] // Name strip
    [InlineData(415, 1320, "#252523")] // Key panel
    public void PartHasItsColour(double x, double y, string colour) =>
        AssertColour(colour, Pixels.Of(OpenAtDrawingSize()).At(x, y));

    /// <summary>datamath-look.md, Keys and Colours.</summary>
    [AvaloniaFact]
    public void EachKeyHasItsColour()
    {
        const string beige = "#C3AE85";
        const string white = "#ECE7DE";
        const string orange = "#FF7A1E";
        var window = OpenAtDrawingSize();
        var frame = Pixels.Of(window);

        foreach (var key in Enum.GetValues<DatamathKey>())
        {
            var colour = key switch
            {
                >= DatamathKey.Digit0 and <= DatamathKey.Digit9 or DatamathKey.DecimalPoint => white,
                DatamathKey.Equals => orange,
                _ => beige,
            };
            var free = FindKey(window, key).Bounds.BottomLeft + new Vector(15, -15); // Beside the label
            AssertColour(colour, frame.At(free.X, free.Y));
        }
    }

    private static void AssertColour(string colour, Color actual)
    {
        var expected = Color.Parse(colour);
        Assert.InRange(actual.R, expected.R - 2, expected.R + 2);
        Assert.InRange(actual.G, expected.G - 2, expected.G + 2);
        Assert.InRange(actual.B, expected.B - 2, expected.B + 2);
    }

    /// <summary>datamath-look.md, Name strip.</summary>
    [AvaloniaFact]
    public void NameStripHasItsLabels()
    {
        var frame = Pixels.Of(OpenAtDrawingSize());

        var name = FindLabel(180, 560);
        Assert.Equal(229, name.Left, 1.0);
        Assert.Equal(497, name.Top, 1.0);
        Assert.Equal(530, name.Bottom, 1.0);

        var two = FindLabel(560, 700);
        Assert.Equal(648, two.Left, 1.0);
        Assert.Equal(676, two.Right, 1.0);
        Assert.Equal(497, two.Top, 1.0);
        Assert.Equal(530, two.Bottom, 1.0);

        Rect FindLabel(int left, int right)
        {
            var light =
                (from x in Enumerable.Range(left, right - left)
                 from y in Enumerable.Range(455, 96) // Between the lines of the strip
                 where frame.At(x, y).R > 120
                 select new Point(x, y)).ToList();
            return new Rect(
                new Point(light.Min(point => point.X), light.Min(point => point.Y)),
                new Point(light.Max(point => point.X) + 1, light.Max(point => point.Y) + 1));
        }
    }

    /// <summary>datamath-look.md, Keys: a label is dark, in the centre, 40 high, and has the width of its row.</summary>
    [AvaloniaTheory]
    [InlineData(DatamathKey.Digit0, 36, 40)]
    [InlineData(DatamathKey.Digit1, 22, 40)]
    [InlineData(DatamathKey.Digit2, 30, 40)]
    [InlineData(DatamathKey.Digit3, 32, 40)]
    [InlineData(DatamathKey.Digit4, 33, 40)]
    [InlineData(DatamathKey.Digit5, 30, 40)]
    [InlineData(DatamathKey.Digit6, 33, 40)]
    [InlineData(DatamathKey.Digit7, 30, 40)]
    [InlineData(DatamathKey.Digit8, 32, 40)]
    [InlineData(DatamathKey.Digit9, 33, 40)]
    [InlineData(DatamathKey.Clear, 30, 40)] // Width measured in S
    [InlineData(DatamathKey.ClearEntry, 68, 40)]
    [InlineData(DatamathKey.Percent, 39, 40)] // Width measured in S
    [InlineData(DatamathKey.Divide, 38, null)]
    [InlineData(DatamathKey.Multiply, 31, 31)]
    [InlineData(DatamathKey.Subtract, 38, 5)]
    [InlineData(DatamathKey.Add, 38, null)]
    [InlineData(DatamathKey.Equals, 38, 22)]
    [InlineData(DatamathKey.DecimalPoint, 13, 13)]
    public void LabelHasItsSize(DatamathKey key, int width, int? height)
    {
        var window = OpenAtDrawingSize();
        var frame = Pixels.Of(window);
        var top = FindKey(window, key).Bounds.Deflate(6);

        var dark = new List<Point>();
        for (var x = Math.Ceiling(top.X); x < top.Right; x++)
        {
            for (var y = Math.Ceiling(top.Y); y < top.Bottom; y++)
            {
                if (frame.At(x, y).R < 110)
                {
                    dark.Add(new Point(x, y));
                }
            }
        }

        Assert.Equal(width, dark.Max(point => point.X) - dark.Min(point => point.X) + 1, 2.0);
        Assert.Equal(top.Center.X, (dark.Max(point => point.X) + dark.Min(point => point.X) + 1) / 2, 2.0);
        Assert.Equal(top.Center.Y, (dark.Max(point => point.Y) + dark.Min(point => point.Y) + 1) / 2, 2.0);
        if (height is { } expected)
        {
            Assert.Equal(expected, dark.Max(point => point.Y) - dark.Min(point => point.Y) + 1, 2.0);
        }
    }

    [AvaloniaFact]
    public void PressedKeyLooksPressed()
    {
        var window = OpenAtDrawingSize();
        var free = new Point(160, 830); // On the key 7, beside its label
        var before = Pixels.Of(window).At(free.X, free.Y);

        window.KeyPress(Key.D7, RawInputModifiers.None, PhysicalKey.Digit7, "7");
        Assert.True(Pixels.Of(window).At(free.X, free.Y).R < before.R - 20);

        window.KeyRelease(Key.D7, RawInputModifiers.None, PhysicalKey.Digit7, "7");
        Assert.Equal(before, Pixels.Of(window).At(free.X, free.Y));

        window.MouseDown(free, MouseButton.Left);
        Assert.True(Pixels.Of(window).At(free.X, free.Y).R < before.R - 20);
        window.MouseUp(free, MouseButton.Left);
        Assert.Equal(before, Pixels.Of(window).At(free.X, free.Y));
    }

    /// <summary>datamath-look.md, Switch: the slider is above when ON and below when OFF.</summary>
    [AvaloniaFact]
    public void SliderShowsTheState()
    {
        var window = OpenAtDrawingSize();
        Assert.True(IsSliderAt(140));
        Assert.False(IsSliderAt(200));

        ClickSwitch(window);
        Assert.False(IsSliderAt(140));
        Assert.True(IsSliderAt(200));

        bool IsSliderAt(double y) => Pixels.Of(window).At(SwitchX, y).R > 100;
    }

    /// <summary>
    /// The displays: an integer ends with a point, and digits show that the power is on (M p. 3); the switch: M p. 2.
    /// </summary>
    [AvaloniaFact]
    public void EnlargedWindowKeepsTheArrangement()
    {
        var window = Open();
        var buttons = window.GetVisualDescendants().OfType<Button>().ToList();
        var before = buttons.Select(button => Center(window, button)).ToList();

        window.Width *= 2;
        window.Height *= 2;
        Dispatcher.UIThread.RunJobs(); // The window gets its new size.
        window.UpdateLayout();

        Assert.All(before.Zip(buttons), pair =>
        {
            var center = Center(window, pair.Second);
            Assert.Equal(pair.First.X * 2, center.X, 1.0);
            Assert.Equal(pair.First.Y * 2, center.Y, 1.0);
        });
        foreach (var key in Enum.GetValues<DatamathKey>().Where(key => key <= DatamathKey.Digit9))
        {
            Click(window, DatamathKey.Clear);
            Click(window, key);
            Assert.Equal($"{(int)key}.", Text(window));
        }

        ClickSwitch(window);
        Assert.Equal("", Text(window));
    }

    /// <summary>
    /// Each character at each of the 9 positions. The letters are the usual names of the segments: a at the top,
    /// b and c on the right, d at the bottom, e and f on the left, g in the middle (datamath-look.md, Display).
    /// C is the sign of an overflow (M p. 3) and E that of a negative one (T).
    /// </summary>
    [AvaloniaTheory]
    [InlineData("0", "abcdef")]
    [InlineData("1", "bc")]
    [InlineData("2", "abdeg")]
    [InlineData("3", "abcdg")]
    [InlineData("4", "bcfg")]
    [InlineData("5", "acdfg")]
    [InlineData("6", "acdefg")]
    [InlineData("7", "abc")]
    [InlineData("8", "abcdefg")]
    [InlineData("9", "abcdfg")]
    [InlineData("-", "g")]
    [InlineData("C", "deg")]
    [InlineData("E", "adefg")]
    [InlineData(" ", "")]
    [InlineData(" .", ".")]
    [InlineData("8.", "abcdefg.")]
    public void CharacterLightsItsSegments(string character, string expected)
    {
        var window = OpenAtDrawingSize();
        for (var position = 0; position < 9; position++)
        {
            Display(window).Text = new string(' ', position) + character;
            Dispatcher.UIThread.RunJobs();
            var frame = Pixels.Of(window);

            for (var other = 0; other < 9; other++)
            {
                Assert.Equal(other == position ? expected.Order() : [], LitSegments(frame, other));
            }
        }
    }

    /// <summary>REQ-18; digits in the display show that the power is on (M p. 3); the switch: M p. 2.</summary>
    [AvaloniaFact]
    public void DarkDisplayHasNoLitSegment()
    {
        var window = OpenAtDrawingSize();
        Click(window, DatamathKey.Digit5);
        Assert.True(HasLitPixel());

        ClickSwitch(window);
        Assert.False(HasLitPixel());

        Click(window, DatamathKey.Digit7);
        Type(window, Key.D7, "7");
        Assert.False(HasLitPixel());

        bool HasLitPixel()
        {
            var frame = Pixels.Of(window);
            for (var x = 170; x < 660; x++) // Without the round corners
            {
                for (var y = 300; y < 370; y++)
                {
                    if (frame.IsLit(x, y))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }

    /// <summary>INV-1: the plugin is drawn only with lines, so it brings no picture and no font.</summary>
    [AvaloniaFact]
    public void PluginContainsNoFiles()
    {
        Assert.Empty(AssetLoader.GetAssets(new Uri("avares://Calcseum.Datamath.Plugin/"), null));
        Assert.Empty(typeof(DatamathModel).Assembly.GetManifestResourceNames());
    }

    /// <summary>The middle of each segment, from the measures of a digit: 25 wide, 40 high from y 318, upright.</summary>
    private static IEnumerable<char> LitSegments(Pixels frame, int position)
    {
        var x = 223 + 48 * position;
        (char Name, double X, double Y)[] segments =
        [
            ('a', x, 320.5), ('b', x + 10, 329), ('c', x + 10, 346.5), ('d', x, 355.5),
            ('e', x - 10, 346.5), ('f', x - 10, 329), ('g', x, 338), ('.', x + 17, 354),
        ];
        return segments.Where(segment => frame.IsLit(segment.X, segment.Y)).Select(segment => segment.Name).Order();
    }

    internal sealed class Pixels(byte[] bytes, int width, bool isBlueFirst)
    {
        public static Pixels Of(MainWindow window)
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

        /// <summary>The glow around a segment is much darker than the segment.</summary>
        public bool IsLit(double x, double y) => At(x, y).R > 200;
    }
}
