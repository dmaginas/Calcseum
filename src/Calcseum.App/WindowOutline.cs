using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.App;

/// <summary>
/// Cuts the window to the outline of the calculator, so that a click beside it reaches the program behind it.
/// A transparent window alone would keep these clicks.
/// </summary>
public static partial class WindowOutline
{
    /// <summary>The distance between two corners of the polygon, in units of the drawing.</summary>
    private const double Step = 6;

    /// <summary>Room for the smooth edge of the drawing, in pixels.</summary>
    private const double Margin = 1.5;

    private const int Winding = 2;

    public static void Apply(Window window, Geometry outline, Size drawing)
    {
        if (!OperatingSystem.IsWindows() || window.TryGetPlatformHandle() is not { HandleDescriptor: "HWND" } handle)
        {
            return;
        }

        var corners = CreatePolygon(outline, drawing, window.ClientSize, window.RenderScaling)
            .Select(corner => new NativePoint((int)Math.Round(corner.X), (int)Math.Round(corner.Y)))
            .ToArray();
        var region = CreatePolygonRgn(corners, corners.Length, Winding);

        // Windows owns the region after a success.
        if (region != 0 && SetWindowRgn(handle.Handle, region, true) == 0)
        {
            DeleteObject(region);
        }
    }

    /// <summary>The outline in pixels of a window that shows the whole drawing in its middle.</summary>
    public static IReadOnlyList<Point> CreatePolygon(Geometry outline, Size drawing, Size size, double scaling)
    {
        var scale = scaling * Math.Min(size.Width / drawing.Width, size.Height / drawing.Height);
        var drawingCenter = new Point(drawing.Width / 2, drawing.Height / 2);
        var windowCenter = new Point(size.Width, size.Height) * (scaling / 2);
        var center = outline.Bounds.Center;

        var corners = new List<Point>();
        for (var distance = 0.0; distance < outline.ContourLength; distance += Step)
        {
            if (outline.TryGetPointAtDistance(distance, out var point))
            {
                var margin = new Vector(
                    Margin * (point.X - center.X) / (outline.Bounds.Width / 2),
                    Margin * (point.Y - center.Y) / (outline.Bounds.Height / 2));
                corners.Add(windowCenter + (point - drawingCenter) * scale + margin);
            }
        }

        return corners;
    }

    [StructLayout(LayoutKind.Sequential)]
    private readonly record struct NativePoint(int X, int Y);

    [LibraryImport("gdi32.dll")]
    private static partial nint CreatePolygonRgn([In] NativePoint[] points, int count, int fillMode);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DeleteObject(nint handle);

    [LibraryImport("user32.dll")]
    private static partial int SetWindowRgn(nint window, nint region, [MarshalAs(UnmanagedType.Bool)] bool redraw);
}
