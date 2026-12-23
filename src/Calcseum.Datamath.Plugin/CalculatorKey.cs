using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Calcseum.Datamath.Plugin;

/// <summary>A flat key with bevelled edges. It reacts when it goes down, as on the HP-35.</summary>
public sealed class CalculatorKey : Button
{
    /// <summary>True while the key is held on the computer keyboard.</summary>
    public static readonly StyledProperty<bool> IsHeldProperty =
        AvaloniaProperty.Register<CalculatorKey, bool>(nameof(IsHeld));

    private const double Radius = 8;
    private const double EdgeWidth = 4;
    private const double Travel = 4;

    private static readonly IBrush LabelBrush = Paint.Solid("#26241F");
    private static readonly IBrush PressedShade = Paint.Solid("#000000", 0.18);

    private readonly string _label;
    private readonly CapBrushes _brushes;

    static CalculatorKey() => AffectsRender<CalculatorKey>(IsPressedProperty, IsHeldProperty);

    public CalculatorKey(KeyPlace place)
    {
        _label = place.Label;
        _brushes = CapBrushes.For(place.Color);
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

    public bool IsHeld
    {
        get => GetValue(IsHeldProperty);
        set => SetValue(IsHeldProperty, value);
    }

    public bool IsDown => IsPressed || IsHeld;

    /// <summary>The key draws itself, so it does not use the look of a button.</summary>
    protected override Type StyleKeyOverride => typeof(CalculatorKey);

    public override void Render(DrawingContext context)
    {
        using var travel = context.PushTransform(Matrix.CreateTranslation(0, IsDown ? Travel : 0));
        var cap = new Rect(Bounds.Size);
        context.DrawRectangle(_brushes.DarkEdge, null, cap, Radius, Radius);
        using (context.PushGeometryClip(CreateUpperLeftHalf(cap)))
        {
            context.DrawRectangle(_brushes.LightEdge, null, cap, Radius, Radius);
        }

        context.DrawRectangle(_brushes.Top, null, cap.Deflate(EdgeWidth), Radius - EdgeWidth / 2, Radius - EdgeWidth / 2);
        LineLabel.DrawOnKey(context, _label, cap.Center, LabelBrush);
        if (IsDown)
        {
            context.DrawRectangle(PressedShade, null, cap, Radius, Radius);
        }
    }

    /// <summary>The light and the dark edge meet at the corners in an angle of 45°.</summary>
    private static PolylineGeometry CreateUpperLeftHalf(Rect cap)
    {
        var half = cap.Height / 2;
        return new PolylineGeometry(
            [cap.TopLeft, cap.TopRight, new(cap.Right - half, half), new(half, half), cap.BottomLeft], isFilled: true);
    }

    private sealed record CapBrushes(IBrush Top, IBrush LightEdge, IBrush DarkEdge)
    {
        private static readonly CapBrushes Beige = Create("#C3AE85", "#D8C7A2", "#9C875F");
        private static readonly CapBrushes White = Create("#ECE7DE", "#FFFFFF", "#B9B4AA");
        private static readonly CapBrushes Orange = Create("#FF7A1E", "#FFA04F", "#C95A0C");

        public static CapBrushes For(KeyColor color) => color switch
        {
            KeyColor.Beige => Beige,
            KeyColor.White => White,
            KeyColor.Orange => Orange,
            _ => throw new ArgumentOutOfRangeException(nameof(color)),
        };

        private static CapBrushes Create(string top, string lightEdge, string darkEdge) =>
            new(Paint.Solid(top), Paint.Solid(lightEdge), Paint.Solid(darkEdge));
    }
}
