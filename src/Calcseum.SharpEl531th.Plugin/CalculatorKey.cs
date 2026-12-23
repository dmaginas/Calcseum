using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>A flat key of the plain drawing. It reacts when it goes down, as on the other models.</summary>
public sealed class CalculatorKey : Button
{
    private const double Radius = 10;
    private const double Travel = 4;
    private const double LargeLabelSize = 34;
    private const double SmallLabelSize = 23;

    private static readonly IBrush FunctionBrush = Paint.Solid("#3A3F47");
    private static readonly IBrush DigitBrush = Paint.Solid("#5B626D");
    private static readonly IBrush SecondFunctionBrush = Paint.Solid("#C26A1B");
    private static readonly IBrush LabelBrush = Paint.Solid("#FFFFFF");
    private static readonly IBrush PressedShade = Paint.Solid("#000000", 0.25);

    private readonly string _label;
    private readonly IBrush _capBrush;

    static CalculatorKey() => AffectsRender<CalculatorKey>(IsPressedProperty);

    public CalculatorKey(KeyPlace place)
    {
        _label = place.Label;
        _capBrush = place.Key switch
        {
            <= El531thKey.DecimalPoint => DigitBrush,
            El531thKey.SecondFunction => SecondFunctionBrush,
            _ => FunctionBrush,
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
        Paint.DrawLabel(context, _label, cap.Center, _label.Length > 3 ? SmallLabelSize : LargeLabelSize, LabelBrush);
        if (IsPressed)
        {
            context.DrawRectangle(PressedShade, null, cap, Radius, Radius);
        }
    }
}
