using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Calcseum.Hp35;
using Calcseum.Hp35.Plugin;
using Calcseum.Plugins;
using Calcseum.Test.Plugin;
using static Calcseum.Hp35.Plugin.Tests.WindowDriver;

namespace Calcseum.App.Tests;

/// <summary>
/// Only the calculator is visible, and it is moved and scaled without a frame: REQ-19 and REQ-20 of
/// epic-hp35-simulator, and REQ-21 of epic-datamath-plugins for each model.
/// </summary>
public class WindowTests
{
    /// <summary>A window has whole pixels.</summary>
    private const double Rounding = 1.5;

    [AvaloniaFact]
    public void WindowHasNoFrameAndNoBackground()
    {
        var window = Open();

        Assert.Equal(WindowDecorations.None, window.WindowDecorations);
        Assert.Equal(Colors.Transparent, Assert.IsAssignableFrom<ISolidColorBrush>(window.Background).Color);
    }

    [AvaloniaTheory]
    [InlineData(typeof(Hp35Model), 760, 836, 1490.0 / 2470)]
    [InlineData(typeof(TestModel), 400, 440, 1000.0 / 800)]
    public void WheelWithControlScalesInProportionAroundTheCentre(
        Type model, double startHeight, double enlargedHeight, double proportion)
    {
        var window = Open(CreateModel(model));
        window.Position = new PixelPoint(300, 200);
        var center = CenterOnScreen(window);

        Turn(window, 1, RawInputModifiers.Control);

        Assert.Equal(enlargedHeight, window.Height, Rounding);
        Assert.Equal(proportion, window.Width / window.Height, 0.002);
        Assert.True(Point.Distance(center, CenterOnScreen(window)) <= Rounding);

        Turn(window, -1, RawInputModifiers.Control);
        Assert.Equal(startHeight, window.Height, Rounding);
    }

    [AvaloniaFact]
    public void SizeStaysBetweenHalfTheStartSizeAndTheScreen()
    {
        var window = Open();

        Turn(window, -50, RawInputModifiers.Control);
        Assert.Equal(380, window.Height, Rounding);

        Turn(window, 50, RawInputModifiers.Control);
        var screen = window.Screens.ScreenFromWindow(window)!;
        Assert.Equal(screen.WorkingArea.Height / screen.Scaling, window.Height, Rounding);
    }

    /// <summary>The height counts on a wide screen, the width on a narrow one, both in units of the scaling.</summary>
    [Theory]
    [InlineData(1920, 1032, 1, 1032)]
    [InlineData(1920, 1008, 1.5, 672)]
    [InlineData(1080, 1872, 1, 1790.3)]
    public void LargestSizeFitsTheScreen(int width, int height, double scaling, double expected) =>
        Assert.Equal(expected, MainWindow.FindLargestHeight(new PixelSize(width, height), scaling, new Size(1490, 2470)), 0.1);

    [AvaloniaFact]
    public void WindowThatIsTooLargeShrinksToTheScreenWhenItOpens()
    {
        var window = Create(new Hp35Model());
        window.Width = 1490;
        window.Height = 2470;
        window.Show();
        Dispatcher.UIThread.RunJobs();

        var screen = window.Screens.ScreenFromWindow(window)!;
        Assert.Equal(screen.WorkingArea.Height / screen.Scaling, window.Height, Rounding);
        Assert.Equal(1490.0 / 2470, window.Width / window.Height, 0.002);
    }

    [AvaloniaFact]
    public void HeldComputerKeyGoesUpWhenTheMenuOpens()
    {
        var window = Open();
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.Digit5, "5");
        Assert.True(FindKey(window, Hp35Key.Digit5).IsDown);

        window.ContextMenu!.Open(window);
        Dispatcher.UIThread.RunJobs();

        Assert.False(FindKey(window, Hp35Key.Digit5).IsDown);
    }

    [AvaloniaFact]
    public void WheelAloneDoesNothing()
    {
        var window = Open();

        Turn(window, 1, RawInputModifiers.None);

        Assert.Equal(new Size(458, 760), new Size(window.Width, window.Height));
    }

    [AvaloniaTheory]
    [InlineData(typeof(Hp35Model), 760)]
    [InlineData(typeof(TestModel), 400)]
    public void MenuResetsTheSizeMinimizesAndCloses(Type model, double startHeight)
    {
        var window = Open(CreateModel(model));
        var isClosed = false;
        window.Closed += (_, _) => isClosed = true;
        Turn(window, 1, RawInputModifiers.Control);

        Choose(window, "ResetSizeItem");
        Assert.Equal(startHeight, window.Height, Rounding);

        Choose(window, "MinimizeItem");
        Assert.Equal(WindowState.Minimized, window.WindowState);

        Choose(window, "CloseItem");
        Assert.True(isClosed);
    }

    /// <summary>A press on the case moves the window; it must not press a key.</summary>
    [AvaloniaFact]
    public async Task PressOnTheCaseDoesNotChangeTheDisplay()
    {
        var window = Open();
        Click(window, Hp35Key.Digit7);
        await WaitUntil(window, dark: false);

        window.MouseDown(OnTheCase(window), MouseButton.Left);
        window.MouseUp(OnTheCase(window), MouseButton.Left);

        await AssertStays(window, "7.");
    }

    /// <summary>The corners of the window are outside; the outermost points of the case (hp35-look.md) are inside.</summary>
    [AvaloniaTheory]
    [InlineData(458, 760, 1)]
    [InlineData(458, 760, 1.25)]
    [InlineData(1490, 2470, 1)]
    public void OutlineFollowsTheCase(double width, double height, double scaling)
    {
        var polygon = WindowOutline.CreatePolygon(
            new Hp35Model().Outline, new Size(1490, 2470), new Size(width, height), scaling);
        var unit = height * scaling / 2470;

        Assert.Equal(95 * unit, polygon.Min(corner => corner.X), 2.5);
        Assert.Equal(1395 * unit, polygon.Max(corner => corner.X), 2.5);
        Assert.Equal(62 * unit, polygon.Min(corner => corner.Y), 2.5);
        Assert.Equal(2400 * unit, polygon.Max(corner => corner.Y), 2.5);

        // The case is narrower at the top: nothing of it is left of x 150 above y 120.
        Assert.DoesNotContain(polygon, corner => corner.X < 150 * unit && corner.Y < 120 * unit);
    }

    [AvaloniaFact]
    public void OutlineFollowsAnotherModel()
    {
        var model = new TestModel();

        var polygon = WindowOutline.CreatePolygon(model.Outline, model.DrawingSize, new Size(500, 400), scaling: 1);

        Assert.Equal(50, polygon.Min(corner => corner.X), 2.5);
        Assert.Equal(450, polygon.Max(corner => corner.X), 2.5);
        Assert.Equal(25, polygon.Min(corner => corner.Y), 2.5);
        Assert.Equal(375, polygon.Max(corner => corner.Y), 2.5);
    }

    private static ICalculatorModel CreateModel(Type model) => (ICalculatorModel)Activator.CreateInstance(model)!;

    /// <summary>Between the name plate and the lower edge.</summary>
    private static Point OnTheCase(MainWindow window) => new(window.Width / 2, window.Height * 2385 / 2470);

    private static void Turn(MainWindow window, double steps, RawInputModifiers modifiers)
    {
        window.MouseWheel(OnTheCase(window), new Vector(0, steps), modifiers);
        Dispatcher.UIThread.RunJobs(); // The window gets its new size.
    }

    private static void Choose(MainWindow window, string item)
    {
        window.FindControl<MenuItem>(item)!.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    private static Point CenterOnScreen(MainWindow window) =>
        window.Position.ToPoint(1) + new Point(window.Width, window.Height) * (window.RenderScaling / 2);
}
