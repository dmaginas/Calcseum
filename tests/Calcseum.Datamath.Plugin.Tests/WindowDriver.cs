using Avalonia;
using Avalonia.Controls;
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
    /// <summary>Not the user's own file.</summary>
    private static readonly LastModelFile LastModel = new(Path.Combine(AppContext.BaseDirectory, "profile"));

    public static MainWindow Open() => Open(new DatamathModel());

    /// <summary>The window shows the first model, and the menu offers all of them.</summary>
    public static MainWindow Open(params ICalculatorModel[] models)
    {
        var window = new MainWindow(models, models[0], LastModel);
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
