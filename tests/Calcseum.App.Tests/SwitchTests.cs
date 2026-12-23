using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Calcseum.Hp35;
using Calcseum.Hp35.Plugin;
using Calcseum.Plugins;
using Calcseum.Test.Plugin;
using static Calcseum.Hp35.Plugin.Tests.WindowDriver;

namespace Calcseum.App.Tests;

/// <summary>The models in the context menu: REQ-04.</summary>
public class SwitchTests
{
    private const string Hp35 = "HP-35";
    private const string Test = "Test model";

    /// <summary>REQ-01 and the decision that the menu marks the current model.</summary>
    [AvaloniaFact]
    public void MenuListsTheModelsAndMarksTheCurrentOne()
    {
        var window = OpenBoth();
        Assert.Equal([(Hp35, true), (Test, false)], ModelItems(window).Select(item => ((string)item.Header!, item.IsChecked)));

        ChooseModel(window, Test);
        Assert.Equal([(Hp35, false), (Test, true)], ModelItems(window).Select(item => ((string)item.Header!, item.IsChecked)));
    }

    /// <summary>REQ-05 of the story "Users see which engine runs": the line is directly below the models.</summary>
    [AvaloniaFact]
    public void EngineLineIsDirectlyBelowTheModels()
    {
        var items = OpenBoth().ContextMenu!.Items;

        Assert.Equal("EngineItem", Assert.IsType<MenuItem>(items[2]).Name);
        Assert.IsType<Separator>(items[3]);
    }

    /// <summary>REQ-05 of the same story: the line belongs to the current model, and the app shows it as it is.</summary>
    [AvaloniaFact]
    public void MenuShowsTheEngineLineOfTheCurrentModel()
    {
        var window = OpenBoth();
        Assert.Equal("Simulator: no file rom/hp-35.rom", ReadEngineLine(window));

        ChooseModel(window, Test);
        Assert.Equal("Engine of the test_model", ReadEngineLine(window));

        ChooseModel(window, Hp35);
        Assert.Equal("Simulator: no file rom/hp-35.rom", ReadEngineLine(window));
    }

    /// <summary>A model that appears again is switched on and has forgotten its numbers.</summary>
    [AvaloniaFact]
    public async Task ModelStartsAfreshWhenItAppearsAgain()
    {
        var window = OpenBoth();
        Click(window, Hp35Key.Digit5);
        Click(window, Hp35Key.Store);

        ChooseModel(window, Test);
        Assert.IsType<TestView>(FindView(window));

        ChooseModel(window, Hp35);
        Assert.Equal("0.", Text(window)); // M p. 24
        Click(window, Hp35Key.Recall);
        await WaitUntil(window, dark: false);
        Assert.Equal("0.", Text(window));
    }

    [AvaloniaFact]
    public async Task ChoosingTheCurrentModelChangesNothing()
    {
        var window = OpenBoth();
        Click(window, Hp35Key.Digit5);
        await WaitUntil(window, dark: false);

        ChooseModel(window, Hp35);

        await AssertStays(window, "5.");
        Assert.Equal([true, false], ModelItems(window).Select(item => item.IsChecked));
    }

    /// <summary>Our own choice: an enlarged calculator is followed by an equally enlarged one at the same place.</summary>
    [AvaloniaFact]
    public void SwitchKeepsTheCentreAndTheScaleFactor()
    {
        var window = OpenBoth();
        window.Position = new PixelPoint(300, 200);
        window.MouseWheel(new Point(229, 734), new Vector(0, 1), RawInputModifiers.Control);
        Dispatcher.UIThread.RunJobs();
        var center = CenterOnScreen();

        ChooseModel(window, Test);
        Assert.Equal(550, window.Width, 1.5);
        Assert.Equal(440, window.Height, 1.5);
        Assert.True(Point.Distance(center, CenterOnScreen()) <= 1.5);

        for (var i = 0; i < 5; i++) // The rounding to whole pixels must not add up.
        {
            ChooseModel(window, Hp35);
            ChooseModel(window, Test);
        }

        ChooseModel(window, Hp35);
        Assert.Equal(836, window.Height, 1.5);
        Assert.True(Point.Distance(center, CenterOnScreen()) <= 1.5);

        Point CenterOnScreen() =>
            window.Position.ToPoint(1) + new Point(window.Width, window.Height) * (window.RenderScaling / 2);
    }

    /// <summary>The screen limits the taller model; that does not change the size that the user chose.</summary>
    [AvaloniaFact]
    public void ModelLimitedByTheScreenKeepsTheScaleFactorForTheNextOne()
    {
        var window = OpenBoth();
        ChooseModel(window, Test);
        for (var i = 0; i < 8; i++)
        {
            window.MouseWheel(new Point(200, 200), new Vector(0, 1), RawInputModifiers.Control);
            Dispatcher.UIThread.RunJobs();
        }

        var enlarged = window.Height;
        var screen = window.Screens.ScreenFromWindow(window)!;
        var largest = screen.WorkingArea.Height / screen.Scaling;
        Assert.True(760 * enlarged / 400 > largest + 100, "The HP-35 must be too tall for the screen.");

        ChooseModel(window, Hp35);
        Assert.Equal(largest, window.Height, 1.5);

        ChooseModel(window, Test);
        Assert.Equal(enlarged, window.Height, 1.5);
    }

    [AvaloniaFact]
    public void ComputerKeyboardBelongsToTheCurrentModel()
    {
        var window = OpenBoth();
        ChooseModel(window, Test);
        var view = Assert.IsType<TestView>(FindView(window));

        Type(window, Key.D5, "5");
        Assert.Equal(("5", 0), (view.Typed, view.HeldKeys));

        window.KeyPress(Key.D6, RawInputModifiers.None, PhysicalKey.Digit6, "6");
        Assert.Equal(1, view.HeldKeys);
        window.ContextMenu!.Open(window);
        Dispatcher.UIThread.RunJobs();
        Assert.Equal(0, view.HeldKeys);
    }

    /// <summary>The timer of a blinking error must not go on without its window.</summary>
    [AvaloniaFact]
    public async Task ModelThatLeavesTheWindowStopsBlinking()
    {
        var window = OpenBoth();
        foreach (var key in new[] { Hp35Key.Digit1, Hp35Key.Enter, Hp35Key.Digit0, Hp35Key.Divide })
        {
            Click(window, key);
        }

        await WaitUntil(window, dark: false);
        var display = Display(window);
        ChooseModel(window, Test);

        var changes = 0;
        display.PropertyChanged += (_, e) => changes += e.Property == SevenSegmentDisplay.TextProperty ? 1 : 0;
        await Task.Delay(700, TestContext.Current.CancellationToken); // Longer than one blinking period of 400 ms.
        Assert.Equal(0, changes);
    }

    internal static CalculatorView FindView(Window window) =>
        (CalculatorView)window.FindControl<Viewbox>("Drawing")!.Child!;

    internal static void ChooseModel(Window window, string name)
    {
        ModelItems(window).Single(item => name.Equals(item.Header)).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    private static List<MenuItem> ModelItems(Window window) =>
        window.ContextMenu!.Items.OfType<MenuItem>().Where(item => item.ToggleType == MenuItemToggleType.Radio).ToList();

    private static MainWindow OpenBoth() => Open(new Hp35Model(), new TestModel());
}
