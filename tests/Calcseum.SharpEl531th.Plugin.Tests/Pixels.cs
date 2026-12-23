using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;

namespace Calcseum.SharpEl531th.Plugin.Tests;

/// <summary>What a window shows.</summary>
internal sealed class Pixels(byte[] bytes, int width, bool isBlueFirst)
{
    public byte[] Bytes { get; } = bytes;

    public static Pixels Of(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        using var frame = window.CaptureRenderedFrame()!;
        using var buffer = frame.Lock();
        Assert.Equal(32, buffer.Format.BitsPerPixel);
        var bytes = new byte[buffer.RowBytes * buffer.Size.Height];
        Marshal.Copy(buffer.Address, bytes, 0, bytes.Length);
        return new Pixels(bytes, buffer.RowBytes, buffer.Format == PixelFormat.Bgra8888);
    }

    public Color At(double x, double y)
    {
        var start = ((int)y * width) + ((int)x * 4);
        var (first, green, third) = (Bytes[start], Bytes[start + 1], Bytes[start + 2]);
        return isBlueFirst ? Color.FromRgb(third, green, first) : Color.FromRgb(first, green, third);
    }

    /// <summary>The window is transparent beside the calculator.</summary>
    public bool IsDrawn(Point point) => Bytes[((int)point.Y * width) + ((int)point.X * 4) + 3] > 128;

    /// <summary>A lit part of the light LCD.</summary>
    public bool IsDark(Point point) => At(point.X, point.Y).G < 85;

    /// <summary>The pixels of the area with this property.</summary>
    public HashSet<Point> Find(Rect area, Func<Color, bool> isWanted) =>
    [
        .. from x in Enumerable.Range((int)Math.Ceiling(area.X), (int)(Math.Floor(area.Right) - Math.Ceiling(area.X)))
           from y in Enumerable.Range((int)Math.Ceiling(area.Y), (int)(Math.Floor(area.Bottom) - Math.Ceiling(area.Y)))
           where isWanted(At(x, y))
           select new Point(x, y),
    ];

    /// <summary>The smallest area with all of these pixels; empty if there are none.</summary>
    public static Rect FindBounds(IReadOnlyCollection<Point> pixels) => pixels.Count == 0
        ? default
        : new Rect(
            new Point(pixels.Min(pixel => pixel.X), pixels.Min(pixel => pixel.Y)),
            new Point(pixels.Max(pixel => pixel.X) + 1, pixels.Max(pixel => pixel.Y) + 1));
}
