using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>A flat key of the plain drawing. It reacts when it goes down, as on the other models.</summary>
public sealed class CalculatorKey : Button
{
    private const double Radius = 10;
    private const double Travel = 4;
    private const double LargeLabelSize = 30;
    private const double SmallLabelSize = 19;

    private static readonly IBrush PressedShade = Paint.Solid("#000000", 0.25);
    private static readonly IBrush DarkLabel = Paint.Solid("#1B1E22");
    private static readonly IBrush LightLabel = Paint.Solid("#FFFFFF");

    private readonly string _label;
    private readonly IBrush _capBrush;
    private readonly IBrush _labelBrush;

    static CalculatorKey() => AffectsRender<CalculatorKey>(IsPressedProperty);

    internal CalculatorKey(KeyPlace place)
    {
        _label = place.Label;
        (_capBrush, _labelBrush) = place.Color switch
        {
            KeyColor.Light => (Paint.Solid("#8CC8EE"), DarkLabel),
            KeyColor.Grey => (Paint.Solid("#9AA0A6"), DarkLabel),
            KeyColor.White => (Paint.Solid("#F2F2F2"), DarkLabel),
            _ => (Paint.Solid("#2E3238"), LightLabel),
        };
        Name = place.Key.ToString();
        Content = place.Label;
        Template = null; // Render draws everything; Content only names the button for tests and screen readers.
        ClickMode = ClickMode.Press;
        ClipToBounds = false; // A pressed key moves down a little.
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
        using var travel = context.PushTransform(Matrix.CreateTranslation(0, IsPressed ? Travel : 0));
        var cap = new Rect(Bounds.Size);
        context.DrawRectangle(_capBrush, null, cap, Radius, Radius);
        Paint.DrawLabel(context, _label, cap.Center, _label.Length > 3 ? SmallLabelSize : LargeLabelSize, _labelBrush);
        if (IsPressed)
        {
            context.DrawRectangle(PressedShade, null, cap, Radius, Radius);
        }
    }
}
