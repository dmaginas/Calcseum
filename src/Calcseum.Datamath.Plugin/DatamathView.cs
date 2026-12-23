using Avalonia.Input;
using Calcseum.Plugins;

namespace Calcseum.Datamath.Plugin;

/// <summary>The Datamath II: passes clicks to the engine and shows its display. It has no computer keyboard yet.</summary>
public sealed class DatamathView : CalculatorView
{
    private readonly DatamathCalculator _calculator = new();
    private readonly SevenSegmentDisplay _display = new() { Name = "DisplayText" };

    public DatamathView()
    {
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        foreach (var place in KeyPlace.All)
        {
            var key = new CalculatorKey(place);
            key.Click += (_, _) => PressKey(place.Key);
            Children.Add(key);
        }

        _display.Text = _calculator.Display;
    }

    public override void PressComputerKey(KeyEventArgs e)
    {
    }

    public override void ReleaseComputerKey(KeyEventArgs e)
    {
    }

    public override void ReleaseHeldKeys()
    {
    }

    private void PressKey(DatamathKey key)
    {
        _calculator.Press(key);
        _display.Text = _calculator.Display;
    }
}
