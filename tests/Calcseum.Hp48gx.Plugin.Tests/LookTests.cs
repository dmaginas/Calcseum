using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.VisualTree;
using static Calcseum.Hp48gx.Plugin.Tests.WindowDriver;

namespace Calcseum.Hp48gx.Plugin.Tests;

/// <summary>The plain drawing. The places of the keys are those of hp48gx-behaviour.md, section 1.</summary>
public class LookTests
{
    private static readonly Rect Case = new(0, 0, CaseDrawing.DrawingWidth, CaseDrawing.DrawingHeight);

    /// <summary>REQ-01.</summary>
    [Fact]
    public void ModelHasItsName() => Assert.Equal("HP 48GX", new Hp48gxModel().Name);

    /// <summary>The enumeration has the order of the table. Six keys in the rows 1 to 4, five in the rows 5 to 9.</summary>
    [AvaloniaFact]
    public void All49KeysStandInTheirRowsWithoutOverlap()
    {
        var window = Open(CreateModel());
        var keys = window.GetVisualDescendants().OfType<CalculatorKey>()
            .Select(key => (key.Name, Area: new Rect(key.TranslatePoint(default, window)!.Value, key.Bounds.Size)))
            .OrderBy(key => key.Area.Y).ThenBy(key => key.Area.X)
            .ToList();

        Assert.Equal(Enum.GetNames<Hp48gxKey>(), keys.Select(key => key.Name));
        Assert.Equal([6, 6, 6, 6, 5, 5, 5, 5, 5], keys.GroupBy(key => key.Area.Y).Select(row => row.Count()));
        for (var i = 0; i < keys.Count; i++)
        {
            Assert.True(Case.Contains(keys[i].Area));
            Assert.False(LiquidCrystalDisplay.Area.Intersects(keys[i].Area));
            Assert.All(keys.Skip(i + 1), other => Assert.False(keys[i].Area.Intersects(other.Area)));
        }
    }

    /// <summary>REQ-04: the corners, and a pattern where each second pixel is dark.</summary>
    [AvaloniaFact]
    public void PixelsOfThePictureAreDark()
    {
        var window = Open(CreateModel());
        Show(window, IsDark, Hp48gxAnnunciators.None);

        var color = Capture(window);

        for (var y = 0; y < Hp48gxPicture.Height; y++)
        {
            for (var x = 0; x < Hp48gxPicture.Width; x++)
            {
                var place = LiquidCrystalDisplay.Area.Position + LiquidCrystalDisplay.PictureOrigin
                    + (new Point(x + 0.5, y + 0.5) * LiquidCrystalDisplay.PixelSize);
                Assert.True(IsDark(x, y) == IsInk(color(place)), $"The pixel ({x}, {y}) is wrong.");
            }
        }

        static bool IsDark(int x, int y) => y is 0 or 63 || x is 0 or 130 || (y > 30 && (x + y) % 2 == 0);
    }

    /// <summary>REQ-04.</summary>
    [AvaloniaFact]
    public void EachAnnunciatorHasASignOfItsOwn()
    {
        var window = Open(CreateModel());
        Hp48gxAnnunciators[] signs =
        [
            Hp48gxAnnunciators.LeftShift, Hp48gxAnnunciators.RightShift, Hp48gxAnnunciators.Alpha,
            Hp48gxAnnunciators.Alert, Hp48gxAnnunciators.Busy, Hp48gxAnnunciators.Transmitting,
        ];

        Assert.Empty(FindSigns(Hp48gxAnnunciators.None));
        for (var i = 0; i < signs.Length; i++)
        {
            Assert.Equal([i], FindSigns(signs[i]));
        }

        Assert.Equal([0, 1, 2, 3, 4, 5], FindSigns(signs.Aggregate((all, sign) => all | sign)));

        IEnumerable<int> FindSigns(Hp48gxAnnunciators annunciators)
        {
            Show(window, (_, _) => false, annunciators);
            var color = Capture(window);
            return Enumerable.Range(0, signs.Length)
                .Where(i => CountInk(color, LiquidCrystalDisplay.FindSign(i).Translate(LiquidCrystalDisplay.Area.Position)) > 0)
                .ToList();
        }
    }

    /// <summary>REQ-08: without a file, the display has two lines of text; with a program, they are gone.</summary>
    [AvaloniaFact]
    public void NoticeIsDrawnWithoutAProgram()
    {
        Assert.Equal(["ROM FILE MISSING", "rom/hp-48gx.rom"], LiquidCrystalDisplay.Notice);
        var window = Open(CreateModel());
        var (upper, lower) = (LiquidCrystalDisplay.Area.WithHeight(79), LiquidCrystalDisplay.Area.WithHeight(79).Translate(new Vector(0, 79)));

        var color = Capture(window);
        Assert.True(CountInk(color, upper) > 200);
        Assert.True(CountInk(color, lower) > 100);

        Show(window, (_, _) => false, Hp48gxAnnunciators.None);
        color = Capture(window);
        Assert.Equal(0, CountInk(color, LiquidCrystalDisplay.Area.Deflate(4)));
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

    /// <summary>A model without a ROM, so it neither runs nor writes a file.</summary>
    private static TestedModel CreateModel()
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "missing");
        return new TestedModel(folder, folder, TimeProvider.System);
    }

    private static void Show(Window window, Func<int, int, bool> isDark, Hp48gxAnnunciators annunciators) =>
        FindDisplay(window).Picture = CreatePicture(isDark, annunciators);

    private static Hp48gxPicture CreatePicture(Func<int, int, bool> isDark, Hp48gxAnnunciators annunciators) =>
        new(
            from y in Enumerable.Range(0, Hp48gxPicture.Height)
            from x in Enumerable.Range(0, Hp48gxPicture.Width)
            select isDark(x, y),
            annunciators);

    private static bool IsInk(Color color) => color.G < 100;

    private static int CountInk(Func<Point, Color> color, Rect area) =>
        (from y in Enumerable.Range((int)area.Y, (int)area.Height)
         from x in Enumerable.Range((int)area.X, (int)area.Width)
         where IsInk(color(new Point(x, y)))
         select x).Count();
}
