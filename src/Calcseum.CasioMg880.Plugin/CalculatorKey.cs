using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>A cap in a black frame (mg880-look.md, Keys). It reacts when it goes down, as on the other models.</summary>
public sealed class CalculatorKey : Button
{
    /// <summary>True while the key is held on the computer keyboard.</summary>
    public static readonly StyledProperty<bool> IsHeldProperty =
        AvaloniaProperty.Register<CalculatorKey, bool>(nameof(IsHeld));

    private const double FrameRadius = 9;
    private const double CapRadius = 5;
    private const double CapMargin = 7;
    private const double EdgeWidth = 1.5;
    private const double Travel = 3;

    private static readonly IBrush FrameBrush = Paint.Solid("#22221E");
    private static readonly IBrush CapBrush = Paint.Solid("#5C5B52");
    private static readonly IBrush CapEdgeBrush = Paint.Solid("#7D7C72");
    private static readonly IBrush GameCapBrush = Paint.Solid("#3C6CC0");
    private static readonly IBrush GameCapEdgeBrush = Paint.Solid("#6D93D6");
    private static readonly IBrush PressedShade = Paint.Solid("#000000", 0.25);

    private readonly KeyLabel _label;
    private readonly IBrush _capBrush;
    private readonly IBrush _edgeBrush;

    static CalculatorKey() => AffectsRender<CalculatorKey>(IsPressedProperty, IsHeldProperty);

    public CalculatorKey(KeyPlace place)
    {
        _label = KeyLabel.Find(place.Key);
        (_capBrush, _edgeBrush) = place.Key == Mg880Key.Game ? (GameCapBrush, GameCapEdgeBrush) : (CapBrush, CapEdgeBrush);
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
        var frame = new Rect(Bounds.Size);
        context.DrawRectangle(FrameBrush, null, frame, FrameRadius, FrameRadius);

        // The lighter edge stays visible at the top and at the left.
        using var travel = context.PushTransform(Matrix.CreateTranslation(0, IsDown ? Travel : 0));
        var cap = frame.Deflate(CapMargin);
        context.DrawRectangle(_edgeBrush, null, cap, CapRadius, CapRadius);
        context.DrawRectangle(_capBrush, null, cap.Deflate(new Thickness(EdgeWidth, EdgeWidth, 0, 0)), CapRadius, CapRadius);
        if (IsDown)
        {
            context.DrawRectangle(PressedShade, null, cap, CapRadius, CapRadius);
        }

        _label.Draw(context, cap.Center);
    }
}
