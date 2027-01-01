using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.App;
using Calcseum.Plugins;

namespace Calcseum.Ti30xPlus.Plugin.Tests;

/// <summary>Operates the window like a person: clicks the keys and reads the display.</summary>
internal static class WindowDriver
{
    // Not the user's own files.
    private static readonly string Profile = Path.Combine(AppContext.BaseDirectory, "profile");

    public static LastModelFile LastModel { get; } = new(Profile);

    public static SoundFile Sound { get; } = new(Profile);

    public static MainWindow Open(params ICalculatorModel[] models)
    {
        models = models.Length == 0 ? [new TestedModel()] : models;
        var window = new MainWindow(models, models[0], LastModel, Sound, new StorageFileChooser());
        window.Show();
        Dispatcher.UIThread.RunJobs(); // The keys get their final places.
        return window;
    }

    /// <summary>One pixel is one unit of the drawing.</summary>
    public static MainWindow OpenAtDrawingSize()
    {
        // When it opens, the window shrinks to the size of the screen, so it gets this size later.
        var window = Open();
        SetSize(window, CaseDrawing.DrawingWidth, CaseDrawing.DrawingHeight);
        return window;
    }

    public static void SetSize(Window window, double width, double height)
    {
        (window.Width, window.Height) = (width, height);
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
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

    public static void Click(Window window, params Ti30xKey[] keys)
    {
        foreach (var key in keys)
        {
            var point = Center(window, FindKey(window, key));
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
        }
    }

    public static CalculatorKey FindKey(Window window, Ti30xKey key) =>
        Keys(window).Single(button => button.Name == key.ToString());

    public static Point Center(Window window, Control control) =>
        control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;

    public static List<CalculatorKey> Keys(Window window) =>
        window.GetVisualDescendants().OfType<CalculatorKey>().ToList();

    public static DotDisplay Display(Window window) =>
        window.GetVisualDescendants().OfType<DotDisplay>().Single();

    public static Ti30xScreen Screen(Window window) => Display(window).Content!;

    /// <summary>What the display shows. A key that was pressed before can differ from a new one by a trace at its smooth edge.</summary>
    public static List<Avalonia.Media.Color> CaptureDisplay(Window window)
    {
        var frame = Pixels.Of(window);
        var display = Display(window);
        var area = new Rect(
            display.TranslatePoint(default, window)!.Value, display.TranslatePoint(new Point(display.Bounds.Width, display.Bounds.Height), window)!.Value);
        return frame.Find(area, _ => true).Select(pixel => frame.At(pixel.X, pixel.Y)).ToList();
    }

    /// <summary>What the window shows, as text to compare.</summary>
    public static string CapturePixels(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        using var frame = window.CaptureRenderedFrame()!;
        using var buffer = frame.Lock();
        var bytes = new byte[buffer.RowBytes * buffer.Size.Height];
        Marshal.Copy(buffer.Address, bytes, 0, bytes.Length);
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes));
    }
}
