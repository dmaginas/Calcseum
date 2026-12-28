using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// A calculator key with its four labels, or a button of the case, drawn plainly. It reacts when it goes down, as on the
/// other models.
/// </summary>
public sealed class CalculatorKey : Button
{
    private const double Radius = 8;
    private const double LabelInset = 6;

    private static readonly IBrush KeyBrush = Paint.Solid("#5A5E66");
    private static readonly IBrush ButtonBrush = Paint.Solid("#8A8E96");
    private static readonly IBrush PressedBrush = Paint.Solid("#3E4148");
    private static readonly IBrush MainBrush = Paint.Solid("#F4F4F0");
    private static readonly IBrush F1Brush = Paint.Solid("#F0C24A");
    private static readonly IBrush F2Brush = Paint.Solid("#7CC4F0");
    private static readonly IBrush BaseNBrush = Paint.Solid("#E07A7A");
    private static readonly IBrush ButtonLabelBrush = Paint.Solid("#F4F4F0");

    private readonly KeyPlace _place;

    static CalculatorKey() => AffectsRender<CalculatorKey>(IsPressedProperty);

    public CalculatorKey(KeyPlace place)
    {
        _place = place;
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

    public KeyPlace Place => _place;

    /// <summary>The key draws itself, so it does not use the look of a button.</summary>
    protected override Type StyleKeyOverride => typeof(CalculatorKey);

    public override void Render(DrawingContext context)
    {
        var area = new Rect(Bounds.Size);
        var brush = IsPressed ? PressedBrush : _place.IsButton ? ButtonBrush : KeyBrush;
        context.DrawRectangle(brush, null, area, Radius, Radius);
        if (_place.IsButton)
        {
            // The button sticks out of the case; its letter is on the part that is seen.
            var visible = _place.Area.X < CaseDrawing.DrawingWidth / 2 ? area.Width * 0.35 : area.Width * 0.65;
            Paint.DrawText(context, _place.Label, new Point(visible, area.Height / 2), 16, area.Width, ButtonLabelBrush);
            return;
        }

        var width = area.Width;
        var labelY = 14.0;
        if (_place.F1 == _place.F2)
        {
            Paint.DrawText(context, _place.F1, new Point(width / 2, labelY), 13, width - 2 * LabelInset, F1Brush);
        }
        else
        {
            Paint.DrawText(context, _place.F1, new Point(width * 0.27, labelY), 13, width / 2 - LabelInset, F1Brush);
            Paint.DrawText(context, _place.F2, new Point(width * 0.73, labelY), 13, width / 2 - LabelInset, F2Brush);
        }

        Paint.DrawText(context, _place.Label, new Point(width / 2, area.Height * 0.55), 26, width, MainBrush);
        Paint.DrawText(
            context, _place.BaseN, new Point(width * 0.8, area.Height - 11), 11, width * 0.4 - LabelInset, BaseNBrush);
    }
}
