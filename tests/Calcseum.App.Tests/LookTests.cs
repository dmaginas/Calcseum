using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.Hp35;
using static Calcseum.App.Tests.WindowDriver;

namespace Calcseum.App.Tests;

/// <summary>Compares the drawing with the measurements in hp35-look.md.</summary>
public class LookTests
{
    /// <summary>The inside of the silver frame, as narrow as at its top.</summary>
    private static readonly Rect Panel = new(238, 436, 1014, 1849);

    /// <summary>hp35-look.md, Keys: 1 % of the drawing width is the limit of the plan.</summary>
    [AvaloniaFact]
    public void KeysAreWhereTheMeasurementsSay()
    {
        double[] functionColumns = [329, 537, 745, 953, 1161];
        double[] digitColumns = [318, 555, 846, 1137];
        (double Y, double[] X)[] rows =
        [
            (682, functionColumns), (888, functionColumns), (1094, functionColumns), (1300, [431, 745, 953, 1161]),
            (1506, digitColumns), (1712, digitColumns), (1918, digitColumns), (2124, digitColumns),
        ];
        var expected = rows.SelectMany(row => row.X.Select(x => new Point(x, row.Y))).ToList();
        var window = OpenAtDrawingSize();

        var centers = window.GetVisualDescendants().OfType<CalculatorKey>()
            .Select(key => Center(window, key))
            .OrderBy(center => Math.Round(center.Y)).ThenBy(center => center.X)
            .ToList();

        Assert.Equal(expected.Count, centers.Count);
        Assert.All(expected.Zip(centers), pair => Assert.True(Point.Distance(pair.First, pair.Second) < 14.9));
    }

    [AvaloniaFact]
    public void SwitchAndKeysAreInsideTheCaseWithoutOverlap()
    {
        var window = OpenAtDrawingSize();
        var places = window.GetVisualDescendants().OfType<Button>()
            .Select(button => new Rect(button.TranslatePoint(default, window)!.Value, button.Bounds.Size))
            .ToList();

        Assert.Equal(36, places.Count);
        for (var i = 0; i < places.Count; i++)
        {
            Assert.True(Panel.Contains(places[i]));
            Assert.All(places.Skip(i + 1), other => Assert.False(places[i].Intersects(other)));
        }
    }

    [AvaloniaFact]
    public async Task EnlargedWindowKeepsTheArrangement()
    {
        var window = WindowDriver.Open();
        var buttons = window.GetVisualDescendants().OfType<Button>().ToList();
        var before = buttons.Select(button => Center(window, button)).ToList();

        window.Width *= 2;
        window.Height *= 2;
        Dispatcher.UIThread.RunJobs(); // The window gets its new size.
        window.UpdateLayout();
        Assert.Equal(new Size(916, 1520), window.ClientSize);

        Assert.All(before.Zip(buttons), pair =>
        {
            var center = Center(window, pair.Second);
            Assert.Equal(pair.First.X * 2, center.X, 1.0);
            Assert.Equal(pair.First.Y * 2, center.Y, 1.0);
        });
        foreach (var key in Enum.GetValues<Hp35Key>().Where(key => key <= Hp35Key.Digit9))
        {
            Click(window, Hp35Key.ClearX);
            Click(window, key);
            await WaitUntil(window, dark: false);
            Assert.Equal($"{(int)key}.", Text(window));
        }
    }

    /// <summary>A wide window has free space at both sides instead of a distorted drawing.</summary>
    [AvaloniaFact]
    public void WideWindowKeepsTheProportions()
    {
        var window = Open(1490 * 2, 2470);
        var clear = Center(window, FindKey(window, Hp35Key.Clear));
        var pi = Center(window, FindKey(window, Hp35Key.Pi));

        Assert.Equal(1161 - 1137, clear.X - pi.X, 1.0);
        Assert.Equal(2124 - 682, pi.Y - clear.Y, 1.0);
    }

    /// <summary>
    /// Each character at each of the 15 positions. The letters are the usual names of the segments: a at the top,
    /// b and c on the right, d at the bottom, e and f on the left, g in the middle (hp35-look.md, Display digits).
    /// </summary>
    [AvaloniaTheory]
    [InlineData('0', "abcdef")]
    [InlineData('1', "bc")]
    [InlineData('2', "abdeg")]
    [InlineData('3', "abcdg")]
    [InlineData('4', "bcfg")]
    [InlineData('5', "acdfg")]
    [InlineData('6', "acdefg")]
    [InlineData('7', "abc")]
    [InlineData('8', "abcdefg")]
    [InlineData('9', "abcdfg")]
    [InlineData('-', "g")]
    [InlineData('.', ".")]
    [InlineData(' ', "")]
    public void CharacterLightsItsSegments(char character, string expected)
    {
        var window = OpenAtDrawingSize();
        window.FindControl<SevenSegmentDisplay>("DisplayText")!.Text = new string(character, 15);
        var frame = Pixels.Of(window);

        for (var position = 0; position < 15; position++)
        {
            // The middle of each segment, from the measures of a digit: 28 wide, 48 high from y 211, leaning by 5°.
            var x = 337 + 61 * position;
            (char Name, double X, double Y)[] segments =
            [
                ('a', x + 1.9, 213.5), ('b', x + 12.4, 224.2), ('c', x + 10.6, 245.8), ('d', x - 1.9, 256.5),
                ('e', x - 12.4, 245.8), ('f', x - 10.6, 224.2), ('g', x, 235), ('.', x, 255),
            ];

            // The point and the segment d lie on each other, so only the expected one of them is checked.
            var hidden = character == '.' ? 'd' : '.';
            var lit = segments
                .Where(segment => segment.Name != hidden)
                .Where(segment => frame.IsLit(segment.X, segment.Y))
                .Select(segment => segment.Name)
                .Order();

            Assert.Equal(expected.Order(), lit);
        }
    }

    [AvaloniaFact]
    public void DarkDisplayHasNoLitSegment()
    {
        var window = OpenAtDrawingSize();
        ClickSwitch(window);
        var frame = Pixels.Of(window);

        for (var x = 275; x < 1215; x++)
        {
            for (var y = 160; y < 320; y++)
            {
                Assert.False(frame.IsLit(x, y));
            }
        }
    }

    /// <summary>The app contains fonts with their licences and no picture.</summary>
    [AvaloniaFact]
    public void AppContainsNoBitmap()
    {
        var files = AssetLoader.GetAssets(new Uri("avares://Calcseum.App/Assets"), null)
            .Select(uri => Path.GetFileName(uri.AbsolutePath)).Order(StringComparer.Ordinal);

        Assert.Equal(["Arimo-OFL.txt", "Arimo-Variable.ttf", "Tinos-Italic.ttf", "Tinos-OFL.txt"], files);
    }

    /// <summary>Without its file, a font would silently become another one.</summary>
    [AvaloniaTheory]
    [InlineData("Arimo", FontStyle.Normal, FontWeight.Normal)]
    [InlineData("Tinos", FontStyle.Italic, FontWeight.Normal)]
    public void FontsComeFromTheApp(string name, FontStyle style, FontWeight weight)
    {
        var typeface = new Typeface(new FontFamily($"avares://Calcseum.App/Assets/Fonts#{name}"), style, weight);

        Assert.True(FontManager.Current.TryGetGlyphTypeface(typeface, out var glyphs));
        Assert.Equal(name, glyphs.FamilyName);
    }

    /// <summary>One pixel is one unit in hp35-look.md.</summary>
    private static MainWindow OpenAtDrawingSize() => Open(CaseDrawing.DrawingWidth, CaseDrawing.DrawingHeight);

    private static MainWindow Open(double width, double height)
    {
        // When it opens, the window shrinks to the size of the screen, so it gets this size later.
        var window = WindowDriver.Open();
        window.Width = width;
        window.Height = height;
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        return window;
    }

    private sealed class Pixels(byte[] bytes, int width, int redOffset)
    {
        public static Pixels Of(MainWindow window)
        {
            using var frame = window.CaptureRenderedFrame()!;
            using var buffer = frame.Lock();
            Assert.Equal(32, buffer.Format.BitsPerPixel);
            var bytes = new byte[buffer.RowBytes * buffer.Size.Height];
            System.Runtime.InteropServices.Marshal.Copy(buffer.Address, bytes, 0, bytes.Length);
            return new Pixels(bytes, buffer.RowBytes, buffer.Format == PixelFormat.Bgra8888 ? 2 : 0);
        }

        /// <summary>The glow around a segment is much darker than the segment.</summary>
        public bool IsLit(double x, double y) => bytes[(int)y * width + (int)x * 4 + redOffset] > 200;
    }
}
