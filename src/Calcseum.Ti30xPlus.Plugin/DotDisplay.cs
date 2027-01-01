using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>
/// The display of 192 × 72 dots: the status line with 2ND, FIX, H, B, or O, SCI or ENG, DEG, RAD, or GRAD, ▸ of the
/// multi-tap, ▲, and ▼ as text and the marks L1 to L3 of the data editor, and the dots of the engine with the cursor over them. A chequered cursor stays for about two seconds (own choice; the engine has
/// no clock).
/// </summary>
public sealed class DotDisplay : Control
{
    public static readonly StyledProperty<Ti30xScreen?> ContentProperty =
        AvaloniaProperty.Register<DotDisplay, Ti30xScreen?>(nameof(Content));

    /// <summary>How long the chequered cursor is shown.</summary>
    internal static readonly TimeSpan ChequeredTime = TimeSpan.FromSeconds(2);

    private const double Dot = 600.0 / Ti30xScreen.Width;
    private const double DotSize = Dot * 0.88;
    private const double SignSize = 19;

    /// <summary>The marks L1 to L3: their first columns, and their width and height in dots (section Measures of the data editor).</summary>
    private static readonly int[] MarkColumns = [0, 63, 128];
    private const int MarkWidth = 8;
    private const int MarkHeight = 7;

    private static readonly IBrush PaneBrush = Paint.Solid("#C7CDBE");
    private static readonly IBrush DarkBrush = Paint.Solid("#1C211D");

    private readonly DispatcherTimer _chequeredTimer = new() { Interval = ChequeredTime };

    static DotDisplay() => AffectsRender<DotDisplay>(ContentProperty);

    public DotDisplay()
    {
        Width = CaseDrawing.DisplayWindow.Width;
        Height = CaseDrawing.DisplayWindow.Height;
        IsHitTestVisible = false;
        Canvas.SetLeft(this, CaseDrawing.DisplayWindow.X);
        Canvas.SetTop(this, CaseDrawing.DisplayWindow.Y);
        _chequeredTimer.Tick += (_, _) => EndChequered();
    }

    /// <summary>What the engine shows.</summary>
    public Ti30xScreen? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>The cursor is chequered: the engine refused a key less than two seconds ago, and no key came since.</summary>
    public bool IsChequered { get; private set; }

    /// <summary>The time is over.</summary>
    internal void EndChequered()
    {
        _chequeredTimer.Stop();
        IsChequered = false;
        InvalidateVisual();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentProperty)
        {
            _chequeredTimer.Stop();
            IsChequered = Content?.CursorFull == true;
            if (IsChequered)
            {
                _chequeredTimer.Start();
            }
        }
    }

    public override void Render(DrawingContext context)
    {
        context.DrawRectangle(PaneBrush, null, new Rect(Bounds.Size));
        if (Content is not { } screen)
        {
            return;
        }

        foreach (var sign in PlaceSigns(screen))
        {
            if (sign.IsInverted)
            {
                context.DrawRectangle(DarkBrush, null, sign.Area);
            }

            Paint.DrawLabel(context, sign.Label, sign.Area.Center, SignSize, sign.IsInverted ? PaneBrush : DarkBrush);
        }

        var top = Ti30xScreen.StatusHeight * Dot;
        for (var row = 0; row < Ti30xScreen.Height; row++)
        {
            for (var column = 0; column < Ti30xScreen.Width; column++)
            {
                if (IsDark(screen, column, row))
                {
                    context.DrawRectangle(DarkBrush, null, new Rect(column * Dot, top + (row * Dot), DotSize, DotSize));
                }
            }
        }
    }

    /// <summary>
    /// The signs of the status line that are shown. Each has its own place, FIX to RAD as on p. 5, 13, 24, 53, and 54; those of GRAD and O
    /// are own choices. While the calculator is off, there are none. 2ND stands to the right of the mark L1 while the marks are shown.
    /// </summary>
    internal static List<StatusSign> PlaceSigns(Ti30xScreen screen)
    {
        (bool IsShown, string Label, double X)[] signs =
        [
            (screen.Second, "2ND", screen.ListMarks ? 56 : 30), (screen.Fix, "FIX", 102),
            (screen.Base == NumberBase.Hexadecimal, "H", 43 * Dot), (screen.Base == NumberBase.Binary, "B", 47.5 * Dot), (screen.Base == NumberBase.Octal, "O", 51.5 * Dot),
            (screen.Notation == Notation.Scientific, "SCI", 240), (screen.Notation == Notation.Engineering, "ENG", 282),
            (screen.Angle == AngleUnit.Degree, "DEG", 332), (screen.Angle == AngleUnit.Radian, "RAD", 378),
            (screen.Angle == AngleUnit.Gradian, "GRAD", 464), (screen.MultiTap, "▸", 510), (screen.MoreAbove, "▲", 540),
            (screen.MoreBelow, "▼", 570),
        ];
        const double height = Ti30xScreen.StatusHeight * Dot;
        var placed = new List<StatusSign>();
        if (screen.IsOff)
        {
            return placed;
        }

        foreach (var (_, label, x) in signs.Where(sign => sign.IsShown))
        {
            var width = Paint.MeasureLabel(label, SignSize);
            placed.Add(new StatusSign(label, new Rect(x - (width / 2), 0, width, height), IsInverted: false));
        }

        if (screen.ListMarks)
        {
            placed.AddRange(MarkColumns.Select((column, list) =>
                new StatusSign($"L{list + 1}", new Rect(column * Dot, 0, MarkWidth * Dot, MarkHeight * Dot), IsInverted: true)));
        }

        return placed;
    }

    /// <summary>The dot of the engine, turned over by the cursor, or the chequered cursor in its place.</summary>
    private bool IsDark(Ti30xScreen screen, int column, int row)
    {
        var isDark = screen.Dots[row, column];
        if (screen.Cursor is not { } cursor)
        {
            return isDark;
        }

        var x = column - cursor.Left;
        var y = row - cursor.Top;
        if (x < 0 || y < 0 || y >= cursor.Pattern.GetLength(0) || x >= cursor.Pattern.GetLength(1))
        {
            return isDark;
        }

        return IsChequered ? (x + y) % 2 == 0 : isDark ^ cursor.Pattern[y, x];
    }
}

/// <summary>A sign of the status line in its place on the display.</summary>
/// <param name="IsInverted">A mark of a list: light on a dark box (p. 2, 35).</param>
internal sealed record StatusSign(string Label, Rect Area, bool IsInverted);
