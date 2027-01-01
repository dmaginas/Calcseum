using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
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
