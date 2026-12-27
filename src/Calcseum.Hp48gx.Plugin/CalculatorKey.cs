using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>A key. It reacts when it goes down.</summary>
public sealed class CalculatorKey : Button
{
    private const double Radius = 4;
    private const double LabelSize = 14;

    /// <summary>The arrows of the shift keys are small in the fonts.</summary>
    private const double ArrowSize = 20;

    private static readonly IBrush KeyBrush = Paint.Solid("#4A4F55");
    private static readonly IBrush PressedBrush = Paint.Solid("#2A2D31");
    private static readonly IPen Edge = new Pen(Paint.Solid("#17191B")).ToImmutable();

    private readonly KeyPlace _place;

    static CalculatorKey() => AffectsRender<CalculatorKey>(IsPressedProperty);

    public CalculatorKey(KeyPlace place)
    {
        _place = place;
        Name = place.Key.ToString();
        Content = place.Label.Length > 0 ? place.Label : place.Alpha;
        Template = null; // Render draws everything; Content only names the button for tests and screen readers.
        ClickMode = ClickMode.Press;
        Focusable = false; // The computer keyboard belongs to the window.
        Width = place.Area.Width;
        Height = place.Area.Height;
        Canvas.SetLeft(this, place.Area.X);
        Canvas.SetTop(this, place.Area.Y);
    }

    /// <summary>The key draws itself, so it does not use the look of a button.</summary>
    protected override Type StyleKeyOverride => typeof(CalculatorKey);

    public override void Render(DrawingContext context)
    {
        var area = new Rect(Bounds.Size);
        context.DrawRectangle(IsPressed ? PressedBrush : KeyBrush, Edge, area.Deflate(0.5), Radius, Radius);
        var (size, brush) = _place.Key switch
        {
            Hp48gxKey.LeftShift => (ArrowSize, Paint.LeftShift),
            Hp48gxKey.RightShift => (ArrowSize, Paint.RightShift),
            _ => (LabelSize, Paint.Label),
        };
        Paint.DrawText(context, _place.Label, area.Center, size, area.Width - 4, brush);
    }
}
