using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace Calcseum.Hp35.Plugin;

/// <summary>The slide switch: the slider is at the right end when ON (hp35-look.md, Switch).</summary>
public sealed class PowerSwitch : ToggleButton
{
    private const double SliderWidth = 105;
    private const int Grooves = 7;

    private static readonly Rect Slot = new(392, 487, 153, 53);

    private static readonly IBrush SlotBrush = new SolidColorBrush(Color.Parse("#080707")).ToImmutable();
    private static readonly IPen SlotPen = new Pen(new SolidColorBrush(Color.Parse("#25221E")), 3).ToImmutable();
    private static readonly IBrush SliderBrush = new SolidColorBrush(Color.Parse("#1B191A")).ToImmutable();
    private static readonly IPen GroovePen = new Pen(new SolidColorBrush(Color.Parse("#050505")), 5).ToImmutable();
    private static readonly IPen RidgePen = new Pen(new SolidColorBrush(Color.Parse("#4B4749")), 2).ToImmutable();

    static PowerSwitch() => AffectsRender<PowerSwitch>(IsCheckedProperty);

    public PowerSwitch()
    {
        Content = "OFF/ON";
        Template = null; // Render draws everything; Content only names the button for tests and screen readers.
        ClickMode = ClickMode.Press;
        Focusable = false; // The computer keyboard belongs to the window.
        Width = Slot.Width;
        Height = Slot.Height;
        Canvas.SetLeft(this, Slot.X);
        Canvas.SetTop(this, Slot.Y);
    }

    /// <summary>The switch draws itself, so it does not use the look of a button.</summary>
    protected override Type StyleKeyOverride => typeof(PowerSwitch);

    public override void Render(DrawingContext context)
    {
        var slot = new Rect(Bounds.Size);
        context.DrawRectangle(SlotBrush, SlotPen, slot, 4, 4);

        var left = IsChecked == true ? slot.Width - SliderWidth : 0;
        var slider = new Rect(left, 3, SliderWidth, slot.Height - 6);
        context.DrawRectangle(SliderBrush, null, slider, 3, 3);
        context.DrawLine(RidgePen, slider.TopLeft + new Vector(3, 1), slider.TopRight + new Vector(-3, 1));

        var distance = SliderWidth / (Grooves + 1);
        for (var i = 1; i <= Grooves; i++)
        {
            var x = slider.X + i * distance;
            context.DrawLine(GroovePen, new Point(x, slider.Y + 3), new Point(x, slider.Bottom - 2));
            context.DrawLine(RidgePen, new Point(x + 4, slider.Y + 3), new Point(x + 4, slider.Bottom - 2));
        }
    }
}
