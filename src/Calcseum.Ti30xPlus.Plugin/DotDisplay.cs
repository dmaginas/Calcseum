using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>
/// The display of 192 × 72 dots (ti30x-look.md, Display): the status line with 2ND, FIX, H, B, or O, SCI or ENG, DEG, RAD, or
/// GRAD, ▸ of the multi-tap, ▲, ▼, and the marks L1 to L3 of the data editor, and below it the dots of the engine with the
/// cursor over them. A chequered cursor stays for about two seconds (own choice; the engine has no clock).
/// </summary>
public sealed class DotDisplay : Control
{
    public static readonly StyledProperty<Ti30xScreen?> ContentProperty =
        AvaloniaProperty.Register<DotDisplay, Ti30xScreen?>(nameof(Content));

    /// <summary>How long the chequered cursor is shown.</summary>
    internal static readonly TimeSpan ChequeredTime = TimeSpan.FromSeconds(2);

    private const double DotWidth = 3.04;
    private const double DotHeight = 3;

    /// <summary>The upper left corner of the first dot, in the drawing.</summary>
    private static readonly Point FirstDot = new(108, 380);

    /// <summary>The marks L1 to L3: their first columns, and their width and height in dots (section Measures of the data editor).</summary>
    private static readonly int[] MarkColumns = [0, 63, 128];
    private const int MarkWidth = 8;
    private const int MarkHeight = 7;

    private const double PaneRadius = 8;
    private static readonly IBrush PaneBrush = Paint.Solid("#AAAFA7");
    private static readonly IBrush DarkBrush = Paint.Solid("#0A0C0B");

    /// <summary>The soft shadow inside the edge is darkest at the top.</summary>
    private static readonly BoxShadows PaneShadow = new(
        new BoxShadow { IsInset = true, Blur = 20, OffsetY = 5, Color = Color.Parse("#565952") });

    private readonly DispatcherTimer _chequeredTimer = new() { Interval = ChequeredTime };

    static DotDisplay() => AffectsRender<DotDisplay>(ContentProperty);

    public DotDisplay()
    {
        Width = CaseDrawing.DisplayWindow.Width;
        Height = CaseDrawing.DisplayWindow.Height;
        IsHitTestVisible = false;
        UseLayoutRounding = false; // The measured place is no whole number.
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
        context.DrawRectangle(PaneBrush, null, new RoundedRect(new Rect(Bounds.Size), PaneRadius), PaneShadow);
        if (Content is not { } screen)
        {
            return;
        }

        using var place = context.PushTransform(Matrix.CreateTranslation(FirstDot - CaseDrawing.DisplayWindow.Position));
        context.DrawGeometry(DarkBrush, null, CreateShape(FindDarkDots(screen)));
    }

    /// <summary>
    /// One shape for all dots, and one rectangle for neighbouring dots of a row: so no light line shows between the dots at any
    /// size of the window.
    /// </summary>
    private static StreamGeometry CreateShape(bool[,] dots)
    {
        var shape = new StreamGeometry();
        using var line = shape.Open();
        line.SetFillRule(FillRule.NonZero);
        for (var row = 0; row < dots.GetLength(0); row++)
        {
            for (var column = 0; column < Ti30xScreen.Width; column++)
            {
                var start = column;
                while (column < Ti30xScreen.Width && dots[row, column])
                {
                    column++;
                }

                if (column > start)
                {
                    var (left, right) = (start * DotWidth, column * DotWidth);
                    var (top, bottom) = (row * DotHeight, (row + 1) * DotHeight);
                    line.BeginFigure(new Point(left, top), isFilled: true);
                    line.LineTo(new Point(right, top));
                    line.LineTo(new Point(right, bottom));
                    line.LineTo(new Point(left, bottom));
                    line.EndFigure(isClosed: true);
                }
            }
        }

        return shape;
    }

    /// <summary>The dots of the whole display: the status line, and the four text lines with the cursor.</summary>
    private bool[,] FindDarkDots(Ti30xScreen screen)
    {
        var dots = new bool[Ti30xScreen.StatusHeight + Ti30xScreen.Height, Ti30xScreen.Width];
        foreach (var sign in PlaceSigns(screen))
        {
            for (var row = 0; row < sign.Dots.GetLength(0); row++)
            {
                for (var column = 0; column < sign.Width; column++)
                {
                    dots[row, sign.Column + column] = sign.Dots[row, column];
                }
            }
        }

        for (var row = 0; row < Ti30xScreen.Height; row++)
        {
            for (var column = 0; column < Ti30xScreen.Width; column++)
            {
                dots[Ti30xScreen.StatusHeight + row, column] = IsDark(screen, column, row);
            }
        }

        return dots;
    }

    /// <summary>
    /// The signs of the status line that are shown, each at its column (ti30x-look.md, Display). While the calculator is off, there
    /// are none. 2ND stands to the right of the mark L1 while the marks are shown.
    /// </summary>
    internal static List<StatusSign> PlaceSigns(Ti30xScreen screen)
    {
        (bool IsShown, string Label, int Column)[] signs =
        [
            (screen.Second, "2ND", screen.ListMarks ? 12 : 3), (screen.Fix, "FIX", 27),
            (screen.Base == NumberBase.Hexadecimal, "H", 41), (screen.Base == NumberBase.Binary, "B", 46), (screen.Base == NumberBase.Octal, "O", 50),
            (screen.Notation == Notation.Scientific, "SCI", 72), (screen.Notation == Notation.Engineering, "ENG", 84),
            (screen.Angle == AngleUnit.Degree, "DEG", 98), (screen.Angle == AngleUnit.Radian, "RAD", 113),
            (screen.Angle == AngleUnit.Gradian, "GRAD", 139), (screen.MultiTap, "▸", 162), (screen.MoreAbove, "▲", 172),
            (screen.MoreBelow, "▼", 180),
        ];
        if (screen.IsOff)
        {
            return [];
        }

        var placed = signs.Where(sign => sign.IsShown)
            .Select(sign => new StatusSign(sign.Label, sign.Column, StatusFont.Draw(sign.Label), IsInverted: false)).ToList();
        if (screen.ListMarks)
        {
            placed.AddRange(MarkColumns.Select((column, list) => CreateMark($"L{list + 1}", column)));
        }

        return placed;
    }

    /// <summary>A mark of a list: light letters in a dark box with a margin of one dot.</summary>
    private static StatusSign CreateMark(string label, int column)
    {
        var letters = StatusFont.Draw(label);
        var dots = new bool[MarkHeight, MarkWidth];
        for (var y = 0; y < MarkHeight; y++)
        {
            for (var x = 0; x < MarkWidth; x++)
            {
                var isLetter = y is > 0 and <= StatusFont.Height && x > 0 && x <= letters.GetLength(1) && letters[y - 1, x - 1];
                dots[y, x] = !isLetter;
            }
        }

        return new StatusSign(label, column, dots, IsInverted: true);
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

/// <summary>A sign of the status line.</summary>
/// <param name="Column">Its first column on the display; its first row is that of the display.</param>
/// <param name="Dots">Rows, then columns; true is a dark dot.</param>
/// <param name="IsInverted">A mark of a list: light on a dark box (p. 2, 35).</param>
internal sealed record StatusSign(string Label, int Column, bool[,] Dots, bool IsInverted)
{
    public int Width => Dots.GetLength(1);
}
