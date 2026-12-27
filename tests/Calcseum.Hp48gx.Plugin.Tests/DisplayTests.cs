using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Calcseum.App;
using static Calcseum.Hp48gx.Plugin.Tests.WindowDriver;

namespace Calcseum.Hp48gx.Plugin.Tests;

/// <summary>REQ-08 and REQ-15: the display. The measures are those of hp48gx-look.md, section Display.</summary>
public class DisplayTests
{
    private const double PixelSize = 4.636;

    private static readonly Rect Display = new(87, 175, 638, 357);
    private static readonly Rect Picture = new(100, 216, Hp48gxPicture.Width * PixelSize, Hp48gxPicture.Height * PixelSize);
    private static readonly Color Ink = Color.Parse("#4A4D72");

    /// <summary>The table of the annunciators; y is 186 to 208 for all of them.</summary>
    private static readonly (Hp48gxAnnunciators Sign, double Left, double Right)[] Signs =
    [
        (Hp48gxAnnunciators.LeftShift, 111, 154),
        (Hp48gxAnnunciators.RightShift, 237, 280),
        (Hp48gxAnnunciators.Alpha, 338, 375),
        (Hp48gxAnnunciators.Alert, 436, 484),
        (Hp48gxAnnunciators.Busy, 558, 593),
        (Hp48gxAnnunciators.Transmitting, 655, 710),
    ];

    /// <summary>Section Drawing area. Also with the scaling of Windows, as long as a pixel gets a whole number.</summary>
    [AvaloniaTheory]
    [InlineData(1, 2)]
    [InlineData(1.5, 3)]
    [InlineData(2, 4)]
    public void PixelsAreSharpInTheStartSize(double scaling, int expected)
    {
        var window = Open();
        window.SetRenderScaling(scaling);

        AssertSharp(window, expected);
    }

    /// <summary>The drawing itself does not change with the window, so the display has to follow it.</summary>
    [AvaloniaFact]
    public void PixelsAreSharpAgainAfterAChangeOfTheSize()
    {
        var window = Open();
        var height = window.Height;
        AssertSharp(window, 2);

        window.MouseWheel(new Point(170, 40), new Vector(0, 1), RawInputModifiers.Control);
        Dispatcher.UIThread.RunJobs();
        Assert.True(window.Height > height);
        AssertProportions(window);

        window.MouseWheel(new Point(170, 40), new Vector(0, -1), RawInputModifiers.Control);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(height, window.Height);
        AssertSharp(window, 2);
    }

    [AvaloniaTheory]
    [InlineData(400)]
    [InlineData(640)]
    [InlineData(853)]
    [InlineData(1000)]
    [InlineData(1200)]
    public void PictureHasTheRightProportionsInOtherSizes(double height) => AssertProportions(Open(height));

    /// <summary>Colours of the display; the middle has the mean of both ends.</summary>
    [AvaloniaFact]
    public void DisplayHasItsColours()
    {
        var window = OpenInUnitsOfTheDrawing();
        Show(window, (x, _) => x == 60, Hp48gxAnnunciators.None);
        var frame = Frame.Of(window);

        AssertClose(Color.Parse("#798C7B"), frame[(int)Display.X + 2, 350]);
        AssertClose(Color.Parse("#77877A"), frame[(int)Display.Center.X, 350]);
        AssertClose(Color.Parse("#758275"), frame[(int)Display.Right - 14, 350]);
        AssertClose(Ink, frame[(int)(Picture.X + (60.5 * PixelSize)), 350]);

        // The dark shadow at the top and at the right.
        Assert.True(frame[400, (int)Display.Y + 1].G < 80);
        Assert.True(frame[(int)Display.Right - 2, 350].G < 80);

        static void AssertClose(Color expected, Color actual) => Assert.True(
            Math.Abs(expected.R - actual.R) <= 2 && Math.Abs(expected.G - actual.G) <= 2 && Math.Abs(expected.B - actual.B) <= 2,
            $"expected {expected}, actual {actual}");
    }

    /// <summary>One sign at its place, and nothing anywhere else. The places do not touch, so neither do the signs.</summary>
    [AvaloniaFact]
    public void EachAnnunciatorStandsAtItsPlace()
    {
        var window = OpenInUnitsOfTheDrawing();
        Show(window, (_, _) => false, Hp48gxAnnunciators.None);
        var empty = Frame.Of(window);

        foreach (var (sign, left, right) in Signs)
        {
            Show(window, (_, _) => false, sign);
            var bounds = FindBounds(Frame.Of(window).Where((x, y, color) => color != empty[x, y]));

            Assert.InRange(bounds.Left, left - 1, left + 2);
            Assert.InRange(bounds.Right, right - 2, right + 1);
            Assert.InRange(bounds.Top, 185, 188);
            Assert.InRange(bounds.Bottom, 206, 209);
        }

        Show(window, (_, _) => false, Signs.Aggregate(Hp48gxAnnunciators.None, (all, sign) => all | sign.Sign));
        var columns = Frame.Of(window).Where((x, y, color) => color != empty[x, y]).Select(pixel => pixel.X).ToHashSet();
        Assert.All(Signs, sign => Assert.Contains(columns, x => x > sign.Left && x < sign.Right));
        Assert.All(columns, x => Assert.Contains(Signs, sign => x >= sign.Left - 1 && x <= sign.Right + 1));
    }

    /// <summary>REQ-08: without a file, the display has two lines of text; with a program, they are gone. Their size is our own choice.</summary>
    [AvaloniaFact]
    public void BothLinesOfTheNoticeFit()
    {
        Assert.Equal(["ROM FILE MISSING", "rom/hp-48gx.rom"], LiquidCrystalDisplay.Notice);
        var window = OpenInUnitsOfTheDrawing();
        var notice = Frame.Of(window);
        Show(window, (_, _) => false, Hp48gxAnnunciators.None);
        var empty = Frame.Of(window);

        // The outermost edge is a mixed colour that a second drawing changes a little.
        var inside = Display.Deflate(4);
        var text = notice.Where((x, y, color) => color != empty[x, y] && inside.Contains(new Point(x, y))).ToList();
        var middle = Display.Center.Y;
        var upper = FindBounds(text.Where(pixel => pixel.Y < middle));
        var lower = FindBounds(text.Where(pixel => pixel.Y >= middle));

        var room = Display.Deflate(20);
        Assert.True(room.Contains(upper), $"{upper}");
        Assert.True(room.Contains(lower), $"{lower}");
        Assert.True(upper.Width > 300);
        Assert.True(lower.Width > 200);
        Assert.True(lower.Top - upper.Bottom > 5);
    }

    /// <summary>The picture arrives 60 times a second; only a change is drawn.</summary>
    [AvaloniaFact]
    public void EqualPictureReplacesNothing()
    {
        var display = new LiquidCrystalDisplay();
        var first = CreatePicture((x, y) => x == y, Hp48gxAnnunciators.Busy);
        display.Picture = first;

        display.Picture = CreatePicture((x, y) => x == y, Hp48gxAnnunciators.Busy);
        Assert.Same(first, display.Picture);

        var otherSign = CreatePicture((x, y) => x == y, Hp48gxAnnunciators.None);
        display.Picture = otherSign;
        Assert.Same(otherSign, display.Picture);

        var otherPixel = CreatePicture((x, y) => x == y || (x, y) == (130, 63), Hp48gxAnnunciators.None);
        display.Picture = otherPixel;
        Assert.Same(otherPixel, display.Picture);

        display.Picture = null;
        Assert.Null(display.Picture);
    }

    /// <summary>Each pixel of the picture covers exactly this many pixels of the screen, all in its colour or in none.</summary>
    private static void AssertSharp(Window window, int size)
    {
        Show(window, (_, _) => false, Hp48gxAnnunciators.None);
        var empty = Frame.Of(window);
        Show(window, IsDark, Hp48gxAnnunciators.None);
        var frame = Frame.Of(window);

        var changed = frame.Where((x, y, color) => color != empty[x, y]).ToHashSet();
        var bounds = FindBounds(changed);
        Assert.Equal(new Size(size * Hp48gxPicture.Width, size * Hp48gxPicture.Height), bounds.Size);
        Assert.All(changed, pixel => Assert.Equal(Ink, frame[pixel.X, pixel.Y]));
        for (var y = 0; y < (int)bounds.Height; y++)
        {
            for (var x = 0; x < (int)bounds.Width; x++)
            {
                Assert.Equal(IsDark(x / size, y / size), changed.Contains(((int)bounds.X + x, (int)bounds.Y + y)));
            }
        }

        // Less than one pixel of the screen beside the measured place.
        var scale = frame.Width / 808.0;
        Assert.InRange(bounds.X, (Picture.X * scale) - 1, (Picture.X * scale) + 1);
        Assert.InRange(bounds.Y, (Picture.Y * scale) - 1.5, (Picture.Y * scale) + 1.5);

        // The frame, and a pattern where each second pixel is dark.
        static bool IsDark(int x, int y) => y is 0 or 63 || x is 0 or 130 || (y > 30 && (x + y) % 2 == 0);
    }

    /// <summary>A dark picture is as large as measured, and no light lines stand between its pixels.</summary>
    private static void AssertProportions(Window window)
    {
        Show(window, (_, _) => false, Hp48gxAnnunciators.None);
        var empty = Frame.Of(window);
        Show(window, (_, _) => true, Hp48gxAnnunciators.None);
        var frame = Frame.Of(window);

        var bounds = FindBounds(frame.Where((x, y, color) => color != empty[x, y]));
        var scale = frame.Width / 808.0;
        Assert.InRange(bounds.Width, (Picture.Width * scale) - 2, (Picture.Width * scale) + 2);
        Assert.InRange(bounds.Height, (Picture.Height * scale) - 2, (Picture.Height * scale) + 2);
        Assert.All(
            frame.Where((x, y, _) => bounds.Deflate(1).Contains(new Point(x + 0.5, y + 0.5))),
            pixel => Assert.True(frame[pixel.X, pixel.Y] == Ink, $"{pixel} is {frame[pixel.X, pixel.Y]}"));
    }

    private static Rect FindBounds(IEnumerable<(int X, int Y)> pixels)
    {
        var all = pixels.ToList();
        Assert.NotEmpty(all);
        return new Rect(
            new Point(all.Min(pixel => pixel.X), all.Min(pixel => pixel.Y)),
            new Point(all.Max(pixel => pixel.X) + 1, all.Max(pixel => pixel.Y) + 1));
    }

    /// <summary>A model without a ROM, so it neither runs nor writes a file.</summary>
    private static MainWindow Open(double? startHeight = null)
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "missing");
        return WindowDriver.Open(new TestedModel(folder, folder, TimeProvider.System, startHeight));
    }

    /// <summary>
    /// A unit of the drawing is a pixel of the screen. The screen of the tests is too small for a window of this height, so
    /// the window has half of it and two pixels for each of its units.
    /// </summary>
    private static MainWindow OpenInUnitsOfTheDrawing()
    {
        var window = Open(1797 / 2.0);
        window.SetRenderScaling(2);
        return window;
    }

    private static void Show(Window window, Func<int, int, bool> isDark, Hp48gxAnnunciators annunciators) =>
        FindDisplay(window).Picture = CreatePicture(isDark, annunciators);

    private static Hp48gxPicture CreatePicture(Func<int, int, bool> isDark, Hp48gxAnnunciators annunciators) =>
        new(
            from y in Enumerable.Range(0, Hp48gxPicture.Height)
            from x in Enumerable.Range(0, Hp48gxPicture.Width)
            select isDark(x, y),
            annunciators);

    /// <summary>What the window shows, pixel by pixel of the screen.</summary>
    private sealed class Frame(byte[] bytes, int width, int height, int rowBytes, bool isBlueFirst)
    {
        public int Width => width;

        public Color this[int x, int y]
        {
            get
            {
                var start = (y * rowBytes) + (x * 4);
                var (first, green, third) = (bytes[start], bytes[start + 1], bytes[start + 2]);
                return isBlueFirst ? Color.FromRgb(third, green, first) : Color.FromRgb(first, green, third);
            }
        }

        public static Frame Of(Window window)
        {
            Dispatcher.UIThread.RunJobs();
            using var frame = window.CaptureRenderedFrame()!;
            using var buffer = frame.Lock();
            Assert.Equal(32, buffer.Format.BitsPerPixel);
            var bytes = new byte[buffer.RowBytes * buffer.Size.Height];
            Marshal.Copy(buffer.Address, bytes, 0, bytes.Length);
            return new Frame(
                bytes, buffer.Size.Width, buffer.Size.Height, buffer.RowBytes,
                buffer.Format == Avalonia.Platform.PixelFormat.Bgra8888);
        }

        public IEnumerable<(int X, int Y)> Where(Func<int, int, Color, bool> isWanted) =>
            from y in Enumerable.Range(0, height)
            from x in Enumerable.Range(0, width)
            where isWanted(x, y, this[x, y])
            select (x, y);
    }
}
