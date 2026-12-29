using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// A cell of the printed key foil with its labels, or a button of the case (cfx400-look.md, Keys and Buttons). The foil
/// has no caps, so a key is only its labels on the key panel; while it is down, the cell gets lighter, and a button
/// darker (own choice). It reacts when it goes down, as on the other models.
/// </summary>
public sealed class CalculatorKey : Button
{
    /// <summary>True while the key is held on the computer keyboard.</summary>
    public static readonly StyledProperty<bool> IsHeldProperty =
        AvaloniaProperty.Register<CalculatorKey, bool>(nameof(IsHeld));

    private static readonly IBrush PressedCellBrush = Paint.Solid("#FFFFFF", 0.16);
    private static readonly IBrush ButtonBrush = Paint.Solid("#C8C8C2");
    private static readonly IBrush PressedButtonBrush = Paint.Solid("#9A9A94");
    private static readonly IPen ButtonEdgePen = Paint.Line(Paint.Solid("#6E706B"), 2); // 1 wide inside the button

    private readonly KeyPlace _place;
    private readonly Label[] _labels;
    private readonly Geometry? _button;

    static CalculatorKey() => AffectsRender<CalculatorKey>(IsPressedProperty, IsHeldProperty);

    public CalculatorKey(KeyPlace place)
    {
        _place = place;
        var look = place.LookPlace;
        _labels = place.IsButton ? [] : KeyLabels.Find(place.Key, look.TopLeft);
        _button = place.IsButton ? CreateButton(place.Key) : null;
        Name = place.Key.ToString();
        Content = place.Label;
        Template = null; // Render draws everything; Content only names the button for tests and screen readers.
        ClickMode = ClickMode.Press;
        Focusable = false; // The computer keyboard belongs to the window.
        UseLayoutRounding = false; // The cells keep their measured places, 68.5 wide.
        Width = place.Area.Width;
        Height = place.Area.Height;
        Canvas.SetLeft(this, place.Area.X);
        Canvas.SetTop(this, place.Area.Y);
    }

    /// <summary>The key goes up: neither the mouse nor the computer keyboard holds it any more.</summary>
    public event Action? Released;

    public KeyPlace Place => _place;

    public bool IsHeld
    {
        get => GetValue(IsHeldProperty);
        set => SetValue(IsHeldProperty, value);
    }

    /// <summary>The mouse or the computer keyboard holds the key.</summary>
    public bool IsDown => IsPressed || IsHeld;

    /// <summary>The key draws itself, so it does not use the look of a button.</summary>
    protected override Type StyleKeyOverride => typeof(CalculatorKey);

    public override void Render(DrawingContext context)
    {
        // Transparent, but it takes the press over its whole area.
        context.DrawRectangle(Brushes.Transparent, null, new Rect(Bounds.Size));

        // Everything else in the units of cfx400-look.md.
        var look = _place.LookPlace;
        using var place = context.PushTransform(Matrix.CreateTranslation(-look.X, -look.Y));
        if (_button is not null)
        {
            // The edge lies inside the button, so that nothing is drawn beyond the outline.
            using var clip = context.PushGeometryClip(_button);
            context.DrawGeometry(IsDown ? PressedButtonBrush : ButtonBrush, ButtonEdgePen, _button);
            return;
        }

        if (IsDown)
        {
            context.DrawRectangle(PressedCellBrush, null, look.Deflate(0.65));
        }

        foreach (var label in _labels)
        {
            label.Draw(context);
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if ((change.Property == IsPressedProperty || change.Property == IsHeldProperty) && !IsDown)
        {
            Released?.Invoke();
        }
    }

    /// <summary>The part of a button that stands out of the case: its outer corners are round.</summary>
    private static Geometry CreateButton(Cfx400Key key)
    {
        var area = KeyPlace.LookArea(key);
        if (key == Cfx400Key.B)
        {
            // The pusher, cut by the side of the case at x = 0.
            var (center, radius) = (KeyPlace.PusherCenter, KeyPlace.PusherRadius);
            var reach = Math.Sqrt((radius * radius) - (center.X * center.X));
            var pusher = new StreamGeometry();
            using var shape = pusher.Open();
            shape.BeginFigure(new Point(0, center.Y + reach), isFilled: true);
            shape.ArcTo(new Point(0, center.Y - reach), new Size(radius, radius), 0, true, SweepDirection.Clockwise);
            shape.EndFigure(isClosed: true);
            return pusher;
        }

        var r = KeyPlace.ButtonRadius;
        return key == Cfx400Key.C
            ? Geometry.Parse(FormattableString.Invariant(
                $"M {area.Right},{area.Top} V {area.Bottom} H {area.Left + r} A {r},{r} 0 0 1 {area.Left},{area.Bottom - r} V {area.Top + r} A {r},{r} 0 0 1 {area.Left + r},{area.Top} Z"))
            : Geometry.Parse(FormattableString.Invariant(
                $"M {area.Left},{area.Top} H {area.Right - r} A {r},{r} 0 0 1 {area.Right},{area.Top + r} V {area.Bottom - r} A {r},{r} 0 0 1 {area.Right - r},{area.Bottom} H {area.Left} Z"));
    }
}
