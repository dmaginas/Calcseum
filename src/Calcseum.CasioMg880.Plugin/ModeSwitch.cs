using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>
/// The switch OFF, melody, CAL: three ovals, joined by lines to the positions of a slider in a slot (mg880-look.md, Switch).
/// A click on an oval or on a third of the slot moves it there directly. The space between belongs to the case.
/// </summary>
public sealed class ModeSwitch : Control
{
    public static readonly StyledProperty<Mg880SwitchPosition> PositionProperty =
        AvaloniaProperty.Register<ModeSwitch, Mg880SwitchPosition>(nameof(Position));

    private const double OvalRadius = 32;
    private const double OvalCenterY = 496;
    private const double SlotRadius = 8;
    private const double SliderWidth = 28;
    private const double SliderRadius = 3;

    /// <summary>From the left oval to the right one, and from the ovals to the slot.</summary>
    private static readonly Rect Area = new(25.5, 463.5, 262, 177.5);

    private static readonly Rect Slot = new(109, 577, 96, 64);
    private static readonly Size OvalSize = new(83, 65);

    // In the order of Mg880SwitchPosition, like the brushes below.
    private static readonly double[] OvalCenters = [67, 156.5, 246];
    private static readonly double[] SliderCenters = [132, 157, 182];

    private static readonly IBrush[] OvalBrushes = [Paint.Solid("#7A7458"), Paint.Solid("#E04E0A"), Paint.Solid("#40609A")];

    private static readonly IBrush LabelBrush = Paint.Solid("#F2F2EE");
    private static readonly IPen NotePen = Paint.Line(LabelBrush, 2.4);
    private static readonly IBrush LineBrush = Paint.Solid("#2A2B2A");
    private static readonly IPen LinePen = Paint.Line(LineBrush, 2);
    private static readonly IBrush SlotBrush = Paint.Solid("#22221E");
    private static readonly IBrush SliderBrush = Paint.Solid("#3A3933");
    private static readonly IBrush RidgeBrush = Paint.Solid("#8A8C86");

    private static readonly LineLabel OffLabel = new("OFF", new(67, OvalCenterY), new(32, 12), LabelBrush, stroke: 2);
    private static readonly LineLabel CalculatorLabel = new("CAL", new(246, OvalCenterY), new(34, 12), LabelBrush, stroke: 2);

    private static readonly Geometry PositionLines = Geometry.Parse("M 67,536 V 561 H 132 M 156.5,536 V 561 M 246,536 V 561 H 182");

    private static readonly Rect[] PositionSquares = [new(128, 557, 8, 8), new(152.5, 557, 8, 8), new(178, 557, 8, 8)];

    /// <summary>The stem and the flag of a plain eighth note, our own drawing. The note is 26 high.</summary>
    private static readonly Geometry NoteLines = Geometry.Parse("M 158.5,503.5 V 484.2 C 159.5,489 166,489.5 164,496.5");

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

    /// <summary>The third of the slot that belongs to a position, within the switch.</summary>
    public static Rect FindArea(Mg880SwitchPosition position)
    {
        var width = Slot.Width / SliderCenters.Length;
        return new Rect(Slot.X - Area.X + (int)position * width, Slot.Y - Area.Y, width, Slot.Height);
    }

    /// <summary>The oval that names a position, within the switch.</summary>
    public static Rect FindOval(Mg880SwitchPosition position) =>
        new Rect(OvalSize).Translate(new Vector(
            OvalCenters[(int)position] - OvalSize.Width / 2 - Area.X, OvalCenterY - OvalSize.Height / 2 - Area.Y));

    public override void Render(DrawingContext context)
    {
        foreach (var position in Enum.GetValues<Mg880SwitchPosition>())
        {
            context.DrawRectangle(OvalBrushes[(int)position], null, FindOval(position), OvalRadius, OvalRadius);
        }

        using var places = context.PushTransform(Matrix.CreateTranslation(-Area.X, -Area.Y));
        OffLabel.Draw(context);
        CalculatorLabel.Draw(context);
        context.DrawGeometry(null, NotePen, NoteLines);
        context.DrawEllipse(LabelBrush, null, new Point(154, 504.6), 5.7, 4.4);

        context.DrawGeometry(null, LinePen, PositionLines);
        foreach (var square in PositionSquares)
        {
            context.DrawRectangle(LineBrush, null, square);
        }

        context.DrawRectangle(SlotBrush, null, Slot, SlotRadius, SlotRadius);
        var center = SliderCenters[(int)Position];
        context.DrawRectangle(
            SliderBrush, null, new Rect(center - SliderWidth / 2, 587, SliderWidth, 46), SliderRadius, SliderRadius);
        context.DrawRectangle(RidgeBrush, null, new Rect(center - 2, 591, 4, 38));
    }

    /// <summary>A press beside the ovals and the slot goes on to the window, which then moves.</summary>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        var point = e.GetCurrentPoint(this);
        if (point.Properties.IsLeftButtonPressed && FindPosition(point.Position) is { } position)
        {
            PositionChosen?.Invoke(position);
            e.Handled = true; // Else the window would begin to move.
        }
    }

    private static Mg880SwitchPosition? FindPosition(Point point)
    {
        foreach (var position in Enum.GetValues<Mg880SwitchPosition>())
        {
            if (new RoundedRect(FindOval(position), OvalRadius).ContainsExclusive(point) || FindArea(position).Contains(point))
            {
                return position;
            }
        }

        return null;
    }
}
