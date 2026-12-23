using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Hp35.Plugin;

/// <summary>A key in its opening. It reacts when it goes down; that is our own choice.</summary>
public sealed class CalculatorKey : Button
{
    /// <summary>True while the key is held on the computer keyboard.</summary>
    public static readonly StyledProperty<bool> IsHeldProperty =
        AvaloniaProperty.Register<CalculatorKey, bool>(nameof(IsHeld));

    private const double OpeningRadius = 14;
    private const double CapMargin = 8;
    private const double CapRadius = 9;
    private const double FrontHeight = 13;
    private const double Travel = 6;
    private const double LabelCapHeight = 42;

    private static readonly IBrush OpeningBrush = new SolidColorBrush(Color.Parse("#0B0A09"));
    private static readonly IPen OpeningPen = new Pen(new SolidColorBrush(Color.Parse("#25221E")), 3);
    private static readonly IBrush PressedShade = new SolidColorBrush(Colors.Black, 0.18);

    private readonly KeyPlace _place;
    private readonly CapBrushes _brushes;

    static CalculatorKey() => AffectsRender<CalculatorKey>(IsPressedProperty, IsHeldProperty);

    public CalculatorKey(KeyPlace place)
    {
        _place = place;
        _brushes = CapBrushes.For(place.Color);
        Name = place.Key.ToString();
        Content = place.Label.Replace(" ", "");
        Template = null; // Render draws everything; Content only names the button for tests and screen readers.
        ClickMode = ClickMode.Press;
        Focusable = false; // The computer keyboard belongs to the window.
        Width = place.Opening.Width;
        Height = place.Opening.Height;
        Canvas.SetLeft(this, place.Opening.X);
        Canvas.SetTop(this, place.Opening.Y);
    }

    public bool IsHeld
    {
        get => GetValue(IsHeldProperty);
        set => SetValue(IsHeldProperty, value);
    }

    public bool IsDown => IsPressed || IsHeld;

    /// <summary>The key draws itself, so it does not use the look of a button.</summary>
    protected override Type StyleKeyOverride => typeof(CalculatorKey);

    public override void Render(DrawingContext context)
    {
        var opening = new Rect(Bounds.Size);
        context.DrawRectangle(OpeningBrush, OpeningPen, opening, OpeningRadius, OpeningRadius);

        using var clip = context.PushClip(new RoundedRect(opening, OpeningRadius));
        using var travel = context.PushTransform(Matrix.CreateTranslation(0, IsDown ? Travel : 0));
        var cap = opening.Deflate(CapMargin);
        var top = new Rect(cap.X + 3, cap.Y + 2, cap.Width - 6, cap.Height - FrontHeight - 2);
        context.DrawRectangle(_brushes.Front, null, cap, CapRadius, CapRadius);
        context.DrawRectangle(_brushes.Top, null, top, CapRadius, CapRadius);

        // The light comes from the upper right: it shines in the lower and right edge of the top face.
        var edge = top.Deflate(4);
        context.DrawGeometry(null, _brushes.Reflection, CreateReflection(edge));

        if (_place.HasLabelOnKey)
        {
            KeyLabel.Draw(
                context, _place.Label, top.Center.X, top.Center.Y + LabelCapHeight / 2, LabelCapHeight, _brushes.Label);
        }

        if (IsDown)
        {
            context.DrawRectangle(PressedShade, null, cap, CapRadius, CapRadius);
        }
    }

    private static StreamGeometry CreateReflection(Rect edge)
    {
        var geometry = new StreamGeometry();
        using var line = geometry.Open();
        line.BeginFigure(new Point(edge.X + 10, edge.Bottom), isFilled: false);
        line.LineTo(new Point(edge.Right - 6, edge.Bottom));
        line.QuadraticBezierTo(edge.BottomRight, new Point(edge.Right, edge.Bottom - 6));
        line.LineTo(new Point(edge.Right, edge.Y + 8));
        line.EndFigure(false);
        return geometry;
    }

    private sealed record CapBrushes(IBrush Top, IBrush Front, IBrush Label, IPen Reflection)
    {
        private static readonly CapBrushes Black = Create("#141213", "#1D1A1B", "#060506", "#F2EFE2", 0.38);
        private static readonly CapBrushes Grey = Create("#5B5650", "#656059", "#302D29", "#F2EFE2", 0.42);
        private static readonly CapBrushes Blue = Create("#5DAAD2", "#66B2D9", "#32758F", "#F2EFE2", 0.6);
        private static readonly CapBrushes Light = Create("#EDE6D6", "#F3EDDF", "#AA9A81", "#4A443C", 0.9);

        public static CapBrushes For(KeyColor color) => color switch
        {
            KeyColor.Black => Black,
            KeyColor.Grey => Grey,
            KeyColor.Blue => Blue,
            KeyColor.Light => Light,
            _ => throw new ArgumentOutOfRangeException(nameof(color)),
        };

        private static CapBrushes Create(string top, string topLight, string front, string label, double reflection) =>
            new(
                new LinearGradientBrush
                {
                    StartPoint = RelativePoint.TopLeft,
                    EndPoint = RelativePoint.BottomRight,
                    GradientStops =
                    {
                        new GradientStop(Color.Parse(top), 0),
                        new GradientStop(Color.Parse(top), 0.55),
                        new GradientStop(Color.Parse(topLight), 1),
                    },
                }.ToImmutable(),
                new SolidColorBrush(Color.Parse(front)).ToImmutable(),
                new SolidColorBrush(Color.Parse(label)).ToImmutable(),
                new Pen(new SolidColorBrush(Colors.White, reflection), 2.5, lineCap: PenLineCap.Round).ToImmutable());
    }
}
