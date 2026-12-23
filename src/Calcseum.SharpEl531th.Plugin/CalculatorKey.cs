using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Rendering;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>A key or the RESET switch (el531th-look.md, Keys). It reacts when it goes down, as on the other models.</summary>
public sealed class CalculatorKey : Button, ICustomHitTest
{
    /// <summary>True while the key is held on the computer keyboard.</summary>
    public static readonly StyledProperty<bool> IsHeldProperty =
        AvaloniaProperty.Register<CalculatorKey, bool>(nameof(IsHeld));

    private const double EdgeWidth = 2;
    private const double ArrowEdgeWidth = 3;
    private const double Travel = 3;
    private const double RingWidth = 3;
    private const double ResetRadius = 10;

    private static readonly IBrush EdgeBrush =
        Paint.Gradient("#8E8F91", "#454647", new RelativePoint(0, 1, RelativeUnit.Relative));

    private static readonly IBrush FunctionBrush = Paint.Solid("#2D2E2F");
    private static readonly IBrush DigitBrush = Paint.Solid("#161616");
    private static readonly IBrush ArrowBrush = Paint.Solid("#FFFFFF");
    private static readonly IBrush ArrowEdgeBrush = Paint.Solid("#D8D8D8");
    private static readonly IBrush ResetBrush = Paint.Solid("#0A0A0A");
    private static readonly IBrush PressedShade = Paint.Solid("#000000", 0.25);

    private readonly KeyPlace _place;
    private readonly Geometry _shape;
    private readonly Label? _label;

    static CalculatorKey() => AffectsRender<CalculatorKey>(IsPressedProperty, IsHeldProperty);

    public CalculatorKey(KeyPlace place)
    {
        _place = place;
        _shape = KeyShape.Find(place);
        _label = KeyLabels.Find(place);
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

    /// <summary>The case can be dragged beside the shape of a key, also inside its bounding box.</summary>
    public bool HitTest(Point point) => _shape.FillContains(point + _place.Area.Position);

    public override void Render(DrawingContext context)
    {
        // All shapes and labels have the places of the whole drawing.
        using var place = context.PushTransform(
            Matrix.CreateTranslation(-_place.Area.X, -_place.Area.Y + (IsDown ? Travel : 0)));
        if (_place.Key == El531thKey.Reset)
        {
            context.DrawEllipse(ResetBrush, null, _place.Area.Center, ResetRadius, ResetRadius);
            return;
        }

        if (KeyShape.IsArrow(_place.Key))
        {
            DrawArrowCap(context);
        }
        else
        {
            DrawCap(context);
        }

        _label?.Draw(context);
        if (IsDown)
        {
            context.DrawGeometry(PressedShade, null, _shape);
        }
    }

    private void DrawArrowCap(DrawingContext context)
    {
        context.DrawGeometry(ArrowEdgeBrush, null, _shape);
        using var clip = context.PushGeometryClip(_shape);
        using var raise = context.PushTransform(Matrix.CreateTranslation(0, -ArrowEdgeWidth));
        context.DrawGeometry(ArrowBrush, null, _shape);
    }

    private void DrawCap(DrawingContext context)
    {
        var radius = _place.Radius - EdgeWidth;
        context.DrawGeometry(EdgeBrush, null, _shape);
        context.DrawRectangle(FindCapBrush(_place.Key), null, _place.Area.Deflate(EdgeWidth), radius, radius);
        if (FindRing(_place.Key) is var (ring, brush))
        {
            var line = ring.Deflate(RingWidth / 2);
            context.DrawRectangle(null, Paint.Line(brush, RingWidth), line, line.Height / 2, line.Height / 2);
        }
    }

    private static IBrush FindCapBrush(El531thKey key) => key switch
    {
        <= El531thKey.ChangeSign or El531thKey.Add or El531thKey.Subtract or El531thKey.Multiply or El531thKey.Divide
            or El531thKey.OpenParenthesis or El531thKey.CloseParenthesis or El531thKey.Equals => DigitBrush,
        _ => FunctionBrush,
    };

    private static (Rect Area, IBrush Brush)? FindRing(El531thKey key) => key switch
    {
        El531thKey.SecondFunction => (new Rect(72.5, 691, 105, 32), Paint.Solid("#EB911F")),
        El531thKey.Alpha => (new Rect(210, 763, 105, 31), Paint.Solid("#70DAAA")),
        _ => null,
    };
}
