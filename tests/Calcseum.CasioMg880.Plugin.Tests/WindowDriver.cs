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

namespace Calcseum.CasioMg880.Plugin.Tests;

/// <summary>Operates the window like a person: clicks, types, chooses a model, and reads the display.</summary>
internal static class WindowDriver
{
    /// <summary>Not the user's own file.</summary>
    public static LastModelFile LastModel { get; } = new(Path.Combine(AppContext.BaseDirectory, "profile"));

    /// <summary>The window shows the first model, and the menu offers all of them.</summary>
    public static MainWindow Open(params ICalculatorModel[] models)
    {
        var window = new MainWindow(models, models[0], LastModel);
        window.Show();
        Dispatcher.UIThread.RunJobs(); // The keys get their final places.
        return window;
    }

    public static void Click(Window window, Mg880Key key)
    {
        var center = Center(window, FindKey(window, key));
        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);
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

    public static CalculatorKey FindKey(Window window, Mg880Key key) =>
        Keys(window).Single(button => button.Name == key.ToString());

    public static LiquidCrystalDisplay Display(Window window) =>
        window.GetVisualDescendants().OfType<LiquidCrystalDisplay>().Single();

    public static string Text(Window window) => Display(window).Text.Trim();

    public static Control View(Window window) => window.FindControl<Viewbox>("Drawing")!.Child!;

    private static Point Center(Window window, Control control) =>
        control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;
}
