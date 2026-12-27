using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.App;
using Calcseum.Plugins;

namespace Calcseum.Datamath.Plugin.Tests;

/// <summary>Operates the window like a person: clicks, chooses a model, and reads the display.</summary>
internal static class WindowDriver
{
    // Not the user's own files.
    private static readonly LastModelFile LastModel = new(Path.Combine(AppContext.BaseDirectory, "profile"));
    private static readonly SoundFile Sound = new(Path.Combine(AppContext.BaseDirectory, "profile"));

    public static MainWindow Open() => Open(new DatamathModel());

    /// <summary>The window shows the first model, and the menu offers all of them.</summary>
    public static MainWindow Open(params ICalculatorModel[] models)
    {
        var window = new MainWindow(models, models[0], LastModel, Sound, new StorageFileChooser());
        window.Show();
        Dispatcher.UIThread.RunJobs(); // The keys get their final places.
        return window;
    }

    /// <summary>One pixel is one unit in datamath-look.md.</summary>
    public static MainWindow OpenAtDrawingSize()
    {
        // When it opens, the window shrinks to the size of the screen, so it gets this size later.
        var window = Open();
        window.Width = CaseDrawing.DrawingWidth;
        window.Height = CaseDrawing.DrawingHeight;
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        return window;
    }

    public static void Click(Window window, DatamathKey key) => Click(window, Center(window, FindKey(window, key)));

    public static void ClickSwitch(Window window) => Click(window, Center(window, Switch(window)));

    public static void Click(Window window, Point point)
    {
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
    }

    public static void Type(Window window, Key key, string? symbol, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        window.KeyPress(key, modifiers, PhysicalKey.None, symbol);
        window.KeyRelease(key, modifiers, PhysicalKey.None, symbol);
    }

    public static void ChooseModel(Window window, string name)
    {
        window.ContextMenu!.Items.OfType<MenuItem>().Single(item => name.Equals(item.Header))
            .RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Opens the menu with a right click, reads the line about the engine as it is drawn, and closes the menu.</summary>
    public static string ReadEngineLine(Window window)
    {
        var place = new Point(window.Width / 2, window.Height / 2);
        window.MouseDown(place, MouseButton.Right);
        window.MouseUp(place, MouseButton.Right);
        Dispatcher.UIThread.RunJobs();
        var menu = window.ContextMenu!;
        Assert.True(menu.IsOpen);
        var item = menu.Items.OfType<MenuItem>().Single(item => item.Name == "EngineItem");
        Assert.False(item.IsEffectivelyEnabled);
        var line = item.GetVisualDescendants().OfType<AccessText>().Single(text => text.Name != "PART_InputGestureText");
        var drawn = string.Concat(line.TextLayout.TextLines.SelectMany(l => l.TextRuns).Select(run => run.Text.ToString()));
        menu.Close();
        Dispatcher.UIThread.RunJobs();
        return drawn;
    }

    public static List<CalculatorKey> Keys(Window window) =>
        window.GetVisualDescendants().OfType<CalculatorKey>().ToList();

    public static CalculatorKey FindKey(Window window, DatamathKey key) =>
        Keys(window).Single(button => button.Name == key.ToString());

    public static PowerSwitch Switch(Window window) =>
        window.GetVisualDescendants().OfType<PowerSwitch>().Single();

    public static Point Center(Window window, Control control) =>
        control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;

    public static SevenSegmentDisplay Display(Window window) =>
        window.GetVisualDescendants().OfType<SevenSegmentDisplay>().Single();

    public static string Text(Window window) => Display(window).Text.Trim();
}
