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
    // Not the user's own files.
    public static LastModelFile LastModel { get; } = new(Path.Combine(AppContext.BaseDirectory, "profile"));

    /// <summary>A test that changes the sound uses its own file.</summary>
    public static SoundFile SoundSetting { get; } = new(Path.Combine(AppContext.BaseDirectory, "profile"));

    /// <summary>The window shows the first model, and the menu offers all of them.</summary>
    public static MainWindow Open(params ICalculatorModel[] models) => Open(null, models);

    public static MainWindow Open(SoundFile? sound, params ICalculatorModel[] models)
    {
        var window = new MainWindow(models, models[0], LastModel, sound ?? SoundSetting, new StorageFileChooser());
        window.Show();
        Dispatcher.UIThread.RunJobs(); // The keys get their final places.
        return window;
    }

    /// <summary>One pixel is one unit in mg880-look.md.</summary>
    public static MainWindow OpenAtDrawingSize(ICalculatorModel model)
    {
        // When it opens, the window shrinks to the size of the screen, so it gets this size later.
        var window = Open(model);
        window.Width = CaseDrawing.DrawingWidth;
        window.Height = CaseDrawing.DrawingHeight;
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        return window;
    }

    public static void Click(Window window, Point point)
    {
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
    }

    public static void Click(Window window, Mg880Key key)
    {
        Hold(window, key);
        LetGo(window, key);
    }

    /// <summary>Presses the mouse button on a key and does not let it go.</summary>
    public static void Hold(Window window, Mg880Key key) =>
        window.MouseDown(Center(window, FindKey(window, key)), MouseButton.Left);

    public static void LetGo(Window window, Mg880Key key) =>
        window.MouseUp(Center(window, FindKey(window, key)), MouseButton.Left);

    public static void ClickSwitch(Window window, Mg880SwitchPosition position)
    {
        var point = Switch(window).TranslatePoint(ModeSwitch.FindArea(position).Center, window)!.Value;
        Click(window, point);
    }

    public static ModeSwitch Switch(Window window) => window.GetVisualDescendants().OfType<ModeSwitch>().Single();

    public static MenuItem SoundItem(Window window) => window.FindControl<MenuItem>("SoundItem")!;

    public static void ChooseSound(Window window)
    {
        SoundItem(window).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Dispatcher.UIThread.RunJobs();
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

    public static string ReadPixels(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        using var frame = window.CaptureRenderedFrame()!;
        using var buffer = frame.Lock();
        var pixels = new byte[buffer.RowBytes * buffer.Size.Height];
        System.Runtime.InteropServices.Marshal.Copy(buffer.Address, pixels, 0, pixels.Length);
        return Convert.ToHexString(pixels);
    }

    public static Point Center(Window window, Control control) =>
        control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;
}
