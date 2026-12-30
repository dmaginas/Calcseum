using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>
/// The display of 192 × 72 dots: the status line with 2ND, FIX, SCI or ENG, DEG, RAD, or GRAD, ▸ of the
/// multi-tap, ▲, and ▼ as text, and the dots of the engine with the cursor over them. A chequered cursor stays for about two seconds (own choice; the engine has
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

        // Each sign has its own place, FIX to RAD as on p. 5, 13, and 24; that of GRAD is an own choice.
        (bool IsShown, string Label, double X)[] signs =
        [
            (screen.Second, "2ND", 30), (screen.Fix, "FIX", 102),
            (screen.Notation == Notation.Scientific, "SCI", 240), (screen.Notation == Notation.Engineering, "ENG", 282),
            (screen.Angle == AngleUnit.Degree, "DEG", 332), (screen.Angle == AngleUnit.Radian, "RAD", 378),
            (screen.Angle == AngleUnit.Gradian, "GRAD", 430), (screen.MultiTap, "▸", 510), (screen.MoreAbove, "▲", 540),
            (screen.MoreBelow, "▼", 570),
        ];
        foreach (var (_, label, x) in signs.Where(sign => sign.IsShown))
        {
            Paint.DrawLabel(context, label, new Point(x, Ti30xScreen.StatusHeight * Dot / 2), SignSize, DarkBrush);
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
