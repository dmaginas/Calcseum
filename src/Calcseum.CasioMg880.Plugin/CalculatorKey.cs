using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>A flat key of the plain drawing. It reacts when it goes down, as on the other models.</summary>
public sealed class CalculatorKey : Button
{
    /// <summary>True while the key is held on the computer keyboard.</summary>
    public static readonly StyledProperty<bool> IsHeldProperty =
        AvaloniaProperty.Register<CalculatorKey, bool>(nameof(IsHeld));

    private const double Radius = 10;
    private const double Travel = 4;
    private const double LargeLabelSize = 40;
    private const double SmallLabelSize = 22;

    private static readonly IBrush CapBrush = Paint.Solid("#3A3D42");
    private static readonly IBrush GameCapBrush = Paint.Solid("#2C5FB3");
    private static readonly IBrush LabelBrush = Paint.Solid("#FFFFFF");
    private static readonly IBrush PressedShade = Paint.Solid("#000000", 0.25);

    private readonly string _label;
    private readonly IBrush _capBrush;

    static CalculatorKey() => AffectsRender<CalculatorKey>(IsPressedProperty, IsHeldProperty);

    public CalculatorKey(KeyPlace place)
    {
        _label = place.Label;
        _capBrush = place.Key == Mg880Key.Game ? GameCapBrush : CapBrush;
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

    /// <summary>The key goes up: neither the mouse nor the computer keyboard holds it any more.</summary>
    public event Action? Released;

    public bool IsHeld
    {
        get => GetValue(IsHeldProperty);
        set => SetValue(IsHeldProperty, value);
    }

    public bool IsDown => IsPressed || IsHeld;

    /// <summary>The key draws itself, so it does not use the look of a button.</summary>
    protected override Type StyleKeyOverride => typeof(CalculatorKey);

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if ((change.Property == IsPressedProperty || change.Property == IsHeldProperty) && !IsDown)
        {
            Released?.Invoke();
        }
    }

    public override void Render(DrawingContext context)
    {
        using var travel = context.PushTransform(Matrix.CreateTranslation(0, IsDown ? Travel : 0));
        var cap = new Rect(Bounds.Size);
        context.DrawRectangle(_capBrush, null, cap, Radius, Radius);
        Paint.DrawLabel(context, _label, cap.Center, _label.Length > 2 ? SmallLabelSize : LargeLabelSize, LabelBrush);
        if (IsDown)
        {
            context.DrawRectangle(PressedShade, null, cap, Radius, Radius);
        }
    }
}
