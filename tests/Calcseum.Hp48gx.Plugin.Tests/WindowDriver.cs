using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.App;
using Calcseum.Plugins;

namespace Calcseum.Hp48gx.Plugin.Tests;

/// <summary>Operates the window like a person: presses keys and looks at the display.</summary>
internal static class WindowDriver
{
    // Not the user's own files.
    private static readonly LastModelFile LastModel = new(Path.Combine(AppContext.BaseDirectory, "profile"));
    private static readonly SoundFile Sound = new(Path.Combine(AppContext.BaseDirectory, "profile"));

    /// <summary>The window shows the first model, and the menu offers all of them.</summary>
    public static MainWindow Open(params ICalculatorModel[] models) => Open(null, models);

    /// <summary>A test that changes the sound uses its own file.</summary>
    public static MainWindow Open(SoundFile? sound, params ICalculatorModel[] models)
    {
        var window = new MainWindow(models, models[0], LastModel, sound ?? Sound, new StorageFileChooser());
        window.Show();
        Dispatcher.UIThread.RunJobs(); // The keys get their final places.
        return window;
    }

    /// <summary>Chooses a model in the menu.</summary>
    public static void ChooseModel(MainWindow window, int index)
    {
        window.ContextMenu!.Items.OfType<MenuItem>().ElementAt(index).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    public static MenuItem SoundItem(Window window) => window.FindControl<MenuItem>("SoundItem")!;

    public static void ChooseSound(Window window)
    {
        SoundItem(window).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    public static CalculatorKey FindKey(Window window, Hp48gxKey key) =>
        window.GetVisualDescendants().OfType<CalculatorKey>().Single(button => button.Name == key.ToString());

    public static LiquidCrystalDisplay FindDisplay(Window window) =>
        window.GetVisualDescendants().OfType<LiquidCrystalDisplay>().Single();

    public static Hp48gxView FindView(Window window) => window.GetVisualDescendants().OfType<Hp48gxView>().Single();

    public static Point FindCenter(Window window, Hp48gxKey key)
    {
        var button = FindKey(window, key);
        return button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;
    }

    public static void HoldKey(Window window, Hp48gxKey key) => window.MouseDown(FindCenter(window, key), MouseButton.Left);

    public static void LetKeyGo(Window window, Hp48gxKey key) => window.MouseUp(FindCenter(window, key), MouseButton.Left);

    public static void Click(Window window, Hp48gxKey key)
    {
        HoldKey(window, key);
        LetKeyGo(window, key);
    }

    /// <summary>What the window shows, as a function from a place to its colour. Beside the calculator, it is transparent.</summary>
    public static Func<Point, Color> Capture(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        using var frame = window.CaptureRenderedFrame()!;
        using var buffer = frame.Lock();
        Assert.Equal(32, buffer.Format.BitsPerPixel);
        var bytes = new byte[buffer.RowBytes * buffer.Size.Height];
        Marshal.Copy(buffer.Address, bytes, 0, bytes.Length);
        var (width, isBlueFirst) = (buffer.RowBytes, buffer.Format == PixelFormat.Bgra8888);
        return place =>
        {
            var start = ((int)place.Y * width) + ((int)place.X * 4);
            var (first, green, third, opacity) = (bytes[start], bytes[start + 1], bytes[start + 2], bytes[start + 3]);
            return isBlueFirst ? Color.FromArgb(opacity, third, green, first) : Color.FromArgb(opacity, first, green, third);
        };
    }
}
