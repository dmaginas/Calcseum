using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.App;
using Calcseum.Plugins;

namespace Calcseum.SharpEl531th.Plugin.Tests;

/// <summary>Operates the window like a person: clicks, types, chooses a model, and reads the display.</summary>
internal static class WindowDriver
{
    // Not the user's own files.
    private static readonly string Profile = Path.Combine(AppContext.BaseDirectory, "profile");

    public static LastModelFile LastModel { get; } = new(Profile);

    public static SoundFile Sound { get; } = new(Profile);

    public static MainWindow Open() => Open(new El531thModel());

    /// <summary>The window shows the first model, and the menu offers all of them.</summary>
    public static MainWindow Open(params ICalculatorModel[] models)
    {
        var window = new MainWindow(models, models[0], LastModel, Sound, new StorageFileChooser());
        window.Show();
        Dispatcher.UIThread.RunJobs(); // The keys get their final places.
        return window;
    }

    /// <summary>One pixel is one unit in el531th-look.md.</summary>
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

    public static void Click(Window window, params El531thKey[] keys)
    {
        foreach (var key in keys)
        {
            Click(window, Center(window, FindKey(window, key)));
        }
    }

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

    public static CalculatorKey FindKey(Window window, El531thKey key) =>
        Keys(window).Single(button => button.Name == key.ToString());

    public static Point Center(Window window, Control control) =>
        control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;

    public static List<CalculatorKey> Keys(Window window) =>
        window.GetVisualDescendants().OfType<CalculatorKey>().ToList();

    public static LiquidCrystalDisplay Display(Window window) =>
        window.GetVisualDescendants().OfType<LiquidCrystalDisplay>().Single();

    /// <summary>Both lines, with the exponent after a space.</summary>
    public static (string Equation, string Number) Text(Window window)
    {
        var content = Display(window).Content!;
        return (content.Equation, $"{content.Number} {content.Exponent}".Trim());
    }

    public static string CapturePixels(Window window) => Convert.ToHexString(Pixels.Of(window).Bytes);
}
