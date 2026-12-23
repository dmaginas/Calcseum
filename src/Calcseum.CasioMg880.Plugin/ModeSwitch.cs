using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>The switch OFF, melody, CAL, still plain. A click on a position moves it there directly.</summary>
public sealed class ModeSwitch : Control
{
    public static readonly StyledProperty<Mg880SwitchPosition> PositionProperty =
        AvaloniaProperty.Register<ModeSwitch, Mg880SwitchPosition>(nameof(Position));

    private const double SlotHeight = 40;
    private const double SliderMargin = 4;
    private const double LabelCenterY = 14;
    private const double LabelSize = 24;

    /// <summary>The first two places of the row above the keys.</summary>
    private static readonly Rect Area = new(50, 492, 220, 76);

    /// <summary>The labels in the order of <see cref="Mg880SwitchPosition"/>.</summary>
    private static readonly string[] Labels = ["OFF", "♪", "CAL"];

    private static readonly double PositionWidth = Area.Width / Labels.Length;

    private static readonly IBrush LabelBrush = Paint.Solid("#26282B");
    private static readonly IBrush SlotBrush = Paint.Solid("#26282B");
    private static readonly IBrush SliderBrush = Paint.Solid("#E4E5E6");

    static ModeSwitch() => AffectsRender<ModeSwitch>(PositionProperty);

    public ModeSwitch()
    {
        Width = Area.Width;
        Height = Area.Height;
        Canvas.SetLeft(this, Area.X);
        Canvas.SetTop(this, Area.Y);
    }

    /// <summary>The user clicked on this position.</summary>
    public event Action<Mg880SwitchPosition>? PositionChosen;

    public Mg880SwitchPosition Position
    {
        get => GetValue(PositionProperty);
        set => SetValue(PositionProperty, value);
    }

    /// <summary>The click area of a position, within the switch.</summary>
    public static Rect FindArea(Mg880SwitchPosition position) =>
        new((int)position * PositionWidth, 0, PositionWidth, Area.Height);

    public override void Render(DrawingContext context)
    {
        context.DrawRectangle(Brushes.Transparent, null, new Rect(Bounds.Size)); // Only what is drawn takes a click.
        var slot = new Rect(0, Area.Height - SlotHeight, Area.Width, SlotHeight);
        context.DrawRectangle(SlotBrush, null, slot, 8, 8);
        var slider = new Rect(FindArea(Position).X, slot.Y, PositionWidth, SlotHeight).Deflate(SliderMargin);
        context.DrawRectangle(SliderBrush, null, slider, 6, 6);
        foreach (var position in Enum.GetValues<Mg880SwitchPosition>())
        {
            var center = new Point(FindArea(position).Center.X, LabelCenterY);
            Paint.DrawLabel(context, Labels[(int)position], center, LabelSize, LabelBrush);
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        var point = e.GetCurrentPoint(this);
        if (point.Properties.IsLeftButtonPressed)
        {
            var position = Math.Clamp((int)(point.Position.X / PositionWidth), 0, Labels.Length - 1);
            PositionChosen?.Invoke((Mg880SwitchPosition)position);
            e.Handled = true; // Else the window would begin to move.
        }
    }
}
