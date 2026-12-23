using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.App;

namespace Calcseum.SharpEl531th.Plugin.Tests;

/// <summary>Operates the window like a person: clicks and reads the display.</summary>
internal static class WindowDriver
{
    private const int BytesPerPixel = 4;

    // Not the user's own files.
    private static readonly string Profile = Path.Combine(AppContext.BaseDirectory, "profile");

    public static LastModelFile LastModel { get; } = new(Profile);

    public static SoundFile Sound { get; } = new(Profile);

    public static MainWindow Open()
    {
        var model = new El531thModel();
        var window = new MainWindow([model], model, LastModel, Sound);
        window.Show();
        Dispatcher.UIThread.RunJobs(); // The keys get their final places.
        return window;
    }

    public static void Click(Window window, params El531thKey[] keys)
    {
        foreach (var key in keys)
        {
            var button = Keys(window).Single(button => button.Name == key.ToString());
            var center = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)!.Value;
            window.MouseDown(center, MouseButton.Left);
            window.MouseUp(center, MouseButton.Left);
        }
    }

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

    public static string CapturePixels(Window window) => Convert.ToHexString(CaptureFrame(window).Pixels);

    /// <summary>The pixels that a content changes in the empty display.</summary>
    public static Rect FindDrawnArea(Window window, El531thDisplay content)
    {
        Display(window).Content = null;
        var (empty, _) = CaptureFrame(window);
        Display(window).Content = content;
        var (drawn, rowBytes) = CaptureFrame(window);
        var changed = Enumerable.Range(0, drawn.Length).Where(i => drawn[i] != empty[i])
            .Select(i => (X: i % rowBytes / BytesPerPixel, Y: i / rowBytes)).ToList();
        return new(
            new Point(changed.Min(pixel => pixel.X), changed.Min(pixel => pixel.Y)),
            new Point(changed.Max(pixel => pixel.X) + 1, changed.Max(pixel => pixel.Y) + 1));
    }

    private static (byte[] Pixels, int RowBytes) CaptureFrame(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        using var frame = window.CaptureRenderedFrame()!;
        using var buffer = frame.Lock();
        var pixels = new byte[buffer.RowBytes * buffer.Size.Height];
        System.Runtime.InteropServices.Marshal.Copy(buffer.Address, pixels, 0, pixels.Length);
        return (pixels, buffer.RowBytes);
    }
}
