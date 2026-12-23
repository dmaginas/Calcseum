using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace Calcseum.Datamath.Plugin;

/// <summary>The slide switch in the left edge of the case: the slider is at the upper end when ON (datamath-look.md, Switch).</summary>
public sealed class PowerSwitch : ToggleButton
{
    private const double SliderHeight = 60;
    private const double SliderMargin = 3;
    private const int Grooves = 6;

    private static readonly Rect Slot = new(66, 110, 24, 120);

    /// <summary>The slot is narrow, so a click beside it counts too.</summary>
    private static readonly Rect ClickArea = new(56, 110, 50, 120);

    private static readonly IBrush SlotBrush = Paint.Solid("#0A0808");
    private static readonly IBrush SliderBrush = Paint.Solid("#C3AE85");
    private static readonly IPen GroovePen = Paint.Line(Paint.Solid("#9C875F"), 3);
    private static readonly IPen RidgePen = Paint.Line(Paint.Solid("#D8C7A2"), 2);

    static PowerSwitch() => AffectsRender<PowerSwitch>(IsCheckedProperty);

    public PowerSwitch()
    {
        Content = "OFF/ON";
        Template = null; // Render draws everything; Content only names the button for tests and screen readers.
        ClickMode = ClickMode.Press;
        Focusable = false; // The computer keyboard belongs to the window.
        Width = ClickArea.Width;
        Height = ClickArea.Height;
        Canvas.SetLeft(this, ClickArea.X);
        Canvas.SetTop(this, ClickArea.Y);
    }

    /// <summary>The switch draws itself, so it does not use the look of a button.</summary>
    protected override Type StyleKeyOverride => typeof(PowerSwitch);

    public override void Render(DrawingContext context)
    {
        using var drawing = context.PushTransform(Matrix.CreateTranslation(-ClickArea.X, -ClickArea.Y));
        context.DrawRectangle(Brushes.Transparent, null, ClickArea); // Only what is drawn takes a click.

        context.DrawRectangle(SlotBrush, null, Slot, 4, 4);

        var top = IsChecked == true ? Slot.Top : Slot.Bottom - SliderHeight;
        var slider = new Rect(Slot.X, top, Slot.Width, SliderHeight).Deflate(SliderMargin);
        context.DrawRectangle(SliderBrush, null, slider, 3, 3);

        var distance = slider.Height / (Grooves + 1);
        for (var i = 1; i <= Grooves; i++)
        {
            var y = slider.Y + i * distance;
            context.DrawLine(GroovePen, new Point(slider.X + 2, y), new Point(slider.Right - 2, y));
            context.DrawLine(RidgePen, new Point(slider.X + 2, y + 2.5), new Point(slider.Right - 2, y + 2.5));
        }
    }
}
