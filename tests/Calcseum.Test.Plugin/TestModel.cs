using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Calcseum.Plugins;

namespace Calcseum.Test.Plugin;

/// <summary>A calculator with the outline of a diamond that only collects its input. It says that it has sound.</summary>
public class TestModel : ICalculatorModel
{
    public string Name => "Test model";

    public Size DrawingSize { get; } = new(1000, 800);

    public Geometry Outline { get; } = Geometry.Parse("M 500,50 L 900,400 L 500,750 L 100,400 Z");

    public double StartHeight => 400;

    public CalculatorView CreateView() => new TestView(Outline);
}

public sealed class TestView : CalculatorView, ISoundSource
{
    public TestView(Geometry outline) =>
        Children.Add(new Avalonia.Controls.Shapes.Path { Data = outline, Fill = Brushes.Green, IsHitTestVisible = false });

    /// <summary>The app must show it as it is, also the underscore.</summary>
    public override string EngineLine => "Engine of the test_model";

    public bool IsSoundOn { get; set; } = true;

    public string Typed { get; private set; } = "";

    public int HeldKeys { get; private set; }

    public override void PressComputerKey(KeyEventArgs e)
    {
        Typed += e.KeySymbol;
        HeldKeys++;
    }

    public override void ReleaseComputerKey(KeyEventArgs e) => HeldKeys--;

    public override void ReleaseHeldKeys() => HeldKeys = 0;
}

/// <summary>A defective model in the same file: the app must skip only this one.</summary>
public sealed class FailingModel : ICalculatorModel
{
    public FailingModel() => throw new InvalidOperationException("This model always fails.");

    public string Name => "Failing model";

    public Size DrawingSize => default;

    public Geometry Outline => throw new NotSupportedException();

    public double StartHeight => 0;

    public CalculatorView CreateView() => throw new NotSupportedException();
}
