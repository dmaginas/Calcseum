using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Rendering;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>A key (ti30x-look.md, Keys). It reacts when it goes down, as on the other models.</summary>
public sealed class CalculatorKey : Button, ICustomHitTest
{
    /// <summary>True while the key is held on the computer keyboard.</summary>
    public static readonly StyledProperty<bool> IsHeldProperty =
        AvaloniaProperty.Register<CalculatorKey, bool>(nameof(IsHeld));

    private const double Travel = 3;
    private const double EdgeWidth = 2;

    /// <summary>The line at the upper edge follows the round corners and ends below them.</summary>
    private const double EdgeEnd = 0.25;

    private static readonly IBrush PressedShade = Paint.Solid("#000000", 0.25);

    private readonly KeyPlace _place;
    private readonly Label _label;
    private readonly IBrush _capBrush;
    private readonly IBrush? _edgeBrush;

    /// <summary>The quarter of the pad; null for the other keys.</summary>
    private readonly Geometry? _quarter;

    /// <summary>The shape of the cap, for the mouse.</summary>
    private readonly Geometry _shape;

    static CalculatorKey() => AffectsRender<CalculatorKey>(IsPressedProperty, IsHeldProperty);

    internal CalculatorKey(KeyPlace place)
    {
        _place = place;
        _label = KeyLabels.Find(place);
        _quarter = ArrowPad.IsArrow(place.Key) ? ArrowPad.FindQuarter(place.Key) : null;
        _shape = CreateShape(place.Cap);
        var (cap, edge) = place.Color switch
        {
            KeyColor.Light => ("#619FCD", "#A7D6F4"),
            KeyColor.Grey => ("#606A72", null),
            KeyColor.White => ("#D3D6D6", "#F0F2F1"),
            _ => ("#262836", "#797980"),
        };
        _capBrush = Paint.Solid(cap);
        _edgeBrush = edge is null ? null : Paint.Gradient(edge, cap, EdgeEnd);
        Name = place.Key.ToString();
        Content = place.Label;
        Template = null; // Render draws everything; Content only names the button for tests and screen readers.
        ClickMode = ClickMode.Press;
        ClipToBounds = false; // A pressed key moves down a little.
        UseLayoutRounding = false; // The measured places are no whole numbers.
        Focusable = false; // The computer keyboard belongs to the window.
        Width = place.Area.Width;
        Height = place.Area.Height;
        Canvas.SetLeft(this, place.Area.X);
        Canvas.SetTop(this, place.Area.Y);
    }

    public bool IsHeld
    {
        get => GetValue(IsHeldProperty);
        set => SetValue(IsHeldProperty, value);
    }

    public bool IsDown => IsPressed || IsHeld;

    /// <summary>The key draws itself, so it does not use the look of a button.</summary>
    protected override Type StyleKeyOverride => typeof(CalculatorKey);

    /// <summary>The case can be dragged beside the round corners of a key, and each quarter of the pad has its own key.</summary>
    public bool HitTest(Point point)
    {
        point += _place.Area.Position;
        return _quarter is null ? _shape.FillContains(point) : ArrowPad.FindKey(point) == _place.Key;
    }

    public override void Render(DrawingContext context)
    {
        // All shapes and labels have the places of the whole drawing. The pad does not move.
        var travel = IsDown && _quarter is null ? Travel : 0;
        using var place = context.PushTransform(Matrix.CreateTranslation(-_place.Area.X, -_place.Area.Y + travel));
        if (_quarter is not null)
        {
            _label.Draw(context);
            if (IsDown)
            {
                using var clip = context.PushGeometryClip(_quarter);
                context.DrawRectangle(PressedShade, null, ArrowPad.Cap);
            }

            return;
        }

        context.DrawRectangle(_capBrush, null, _place.Cap);
        if (_edgeBrush is not null)
        {
            context.DrawRectangle(_edgeBrush, null, _place.Cap);
            context.DrawRectangle(_capBrush, null, FindInner(_place.Cap));
        }

        _label.Draw(context);
        if (IsDown)
        {
            context.DrawRectangle(PressedShade, null, _place.Cap);
        }
    }

    /// <summary>The cap without its edge, which is only at the top and beside the upper corners.</summary>
    private static RoundedRect FindInner(RoundedRect cap) => new(
        cap.Rect.Deflate(new Thickness(EdgeWidth, EdgeWidth, EdgeWidth, 0)),
        cap.RadiiTopLeft.X - EdgeWidth, cap.RadiiTopRight.X - EdgeWidth, cap.RadiiBottomRight.X, cap.RadiiBottomLeft.X);

    private static StreamGeometry CreateShape(RoundedRect cap)
    {
        var (area, shape) = (cap.Rect, new StreamGeometry());
        using var line = shape.Open();
        line.BeginFigure(area.TopLeft + new Point(cap.RadiiTopLeft.X, 0), isFilled: true);
        line.LineTo(area.TopRight - new Point(cap.RadiiTopRight.X, 0));
        Turn(area.TopRight + new Point(0, cap.RadiiTopRight.Y), cap.RadiiTopRight);
        line.LineTo(area.BottomRight - new Point(0, cap.RadiiBottomRight.Y));
        Turn(area.BottomRight - new Point(cap.RadiiBottomRight.X, 0), cap.RadiiBottomRight);
        line.LineTo(area.BottomLeft + new Point(cap.RadiiBottomLeft.X, 0));
        Turn(area.BottomLeft - new Point(0, cap.RadiiBottomLeft.Y), cap.RadiiBottomLeft);
        line.LineTo(area.TopLeft + new Point(0, cap.RadiiTopLeft.Y));
        Turn(area.TopLeft + new Point(cap.RadiiTopLeft.X, 0), cap.RadiiTopLeft);
        line.EndFigure(isClosed: true);
        return shape;

        void Turn(Point end, Vector radii) =>
            line.ArcTo(end, new Size(radii.X, radii.Y), 0, isLargeArc: false, SweepDirection.Clockwise);
    }
}
