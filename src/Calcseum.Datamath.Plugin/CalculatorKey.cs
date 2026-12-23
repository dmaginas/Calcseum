using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Datamath.Plugin;

/// <summary>A plain key with its label. It reacts when it goes down, as on the HP-35.</summary>
public sealed class CalculatorKey : Button
{
    private const double Radius = 14;
    private const double LabelSize = 64;

    private static readonly IBrush CapBrush = new SolidColorBrush(Color.Parse("#E8E4DA")).ToImmutable();
    private static readonly IBrush PressedBrush = new SolidColorBrush(Color.Parse("#B9B5AB")).ToImmutable();
    private static readonly IBrush LabelBrush = new SolidColorBrush(Color.Parse("#1C1C20")).ToImmutable();

    private readonly string _label;

    static CalculatorKey() => AffectsRender<CalculatorKey>(IsPressedProperty);

    public CalculatorKey(KeyPlace place)
    {
        _label = place.Label;
        Name = place.Key.ToString();
        Content = place.Label;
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
        var cap = new Rect(Bounds.Size);
        context.DrawRectangle(IsPressed ? PressedBrush : CapBrush, null, cap, Radius, Radius);
        var label = new FormattedText(
            _label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, LabelSize, LabelBrush);
        context.DrawText(label, new Point(cap.Center.X - label.Width / 2, cap.Center.Y - label.Height / 2));
    }
}
