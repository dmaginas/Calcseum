using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Rendering;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>A key: a cap in its opening (hp48gx-look.md, Keys). It reacts when it goes down.</summary>
public sealed class CalculatorKey : Button, ICustomHitTest
{
    /// <summary>True while the key is held on the computer keyboard.</summary>
    public static readonly StyledProperty<bool> IsHeldProperty =
        AvaloniaProperty.Register<CalculatorKey, bool>(nameof(IsHeld));

    internal static readonly IBrush CapBrush = Paint.Solid("#3A3A3E");

    private const double OpeningRadius = 18;
    private const double CapRadius = 14;
    private const double EdgeWidth = 3;
    private const double Travel = 3;

    private static readonly IBrush OpeningBrush = Paint.Solid("#2C2926");
    private static readonly IBrush NotchBrush = Paint.Solid("#5C5D5C");
    private static readonly IBrush EdgeBrush = Paint.Solid("#C5BEB0");
    private static readonly IBrush PressedShade = new SolidColorBrush(Colors.Black, 0.25).ToImmutable();

    private readonly KeyPlace _place;
    private readonly IReadOnlyList<Label> _labels;
    private readonly Geometry _opening;
    private readonly Geometry _notch;
    private readonly Geometry _cap;

    /// <summary>The light line at the upper edge gets thinner around the corners.</summary>
    private readonly Geometry _edge;

    static CalculatorKey() => AffectsRender<CalculatorKey>(IsPressedProperty, IsHeldProperty);

    public CalculatorKey(KeyPlace place)
    {
        var area = place.Area;
        _place = place;
        _labels = KeyLabels.Find(place);
        _opening = new RectangleGeometry(area, OpeningRadius, OpeningRadius);
        _notch = Paint.Polygon(
            new(area.Center.X - 6.5, area.Y + 0.5), new(area.Center.X + 6.5, area.Y + 0.5),
            new(area.Center.X + 8, area.Y + 7.5), new(area.Center.X - 8, area.Y + 7.5));
        _cap = new RectangleGeometry(place.Cap, CapRadius, CapRadius);
        _edge = new CombinedGeometry(
            GeometryCombineMode.Exclude, _cap, new RectangleGeometry(place.Cap.Translate(new(0, EdgeWidth)), CapRadius, CapRadius));
        Name = place.Key.ToString();
        Content = place.Label;
        Template = null; // Render draws everything; Content only names the button for tests and screen readers.
        ClickMode = ClickMode.Press;
        UseLayoutRounding = false; // The measured places are no whole numbers.
        Focusable = false; // The computer keyboard belongs to the window.
        Width = area.Width;
        Height = area.Height;
        Canvas.SetLeft(this, area.X);
        Canvas.SetTop(this, area.Y);
    }

    public bool IsHeld
    {
        get => GetValue(IsHeldProperty);
        set => SetValue(IsHeldProperty, value);
    }

    /// <summary>Held by the mouse, a finger, or the computer keyboard.</summary>
    public bool IsDown => IsPressed || IsHeld;

    /// <summary>The key draws itself, so it does not use the look of a button.</summary>
    protected override Type StyleKeyOverride => typeof(CalculatorKey);

    /// <summary>The case can be dragged beside the round corners of a key.</summary>
    public bool HitTest(Point point) => _opening.FillContains(point + _place.Area.Position);

    public override void Render(DrawingContext context)
    {
        // All shapes and labels have the places of the whole drawing.
        using var place = context.PushTransform(Matrix.CreateTranslation(-_place.Area.X, -_place.Area.Y));
        context.DrawGeometry(OpeningBrush, null, _opening);
        context.DrawGeometry(NotchBrush, null, _notch);
        using var travel = context.PushTransform(Matrix.CreateTranslation(0, IsDown ? Travel : 0));
        context.DrawGeometry(CapBrush, null, _cap);
        context.DrawGeometry(EdgeBrush, null, _edge);
        foreach (var label in _labels)
        {
            label.Draw(context);
        }

        if (IsDown)
        {
            context.DrawGeometry(PressedShade, null, _cap);
        }
    }
}
