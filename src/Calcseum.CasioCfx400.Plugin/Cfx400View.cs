using Avalonia.Input;
using Calcseum.Plugins;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>The CFX-400: passes clicks on the keys and the buttons to the engine and shows its display.</summary>
public sealed class Cfx400View : CalculatorView
{
    private readonly Cfx400Calculator _calculator = new();

    private readonly LiquidCrystalDisplay _display = new() { Name = "DisplayText" };

    public Cfx400View()
    {
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        foreach (var place in KeyPlace.Keys.Concat(KeyPlace.Buttons))
        {
            var key = new CalculatorKey(place);
            key.Click += (_, _) => Press(place.Key);
            Children.Add(key);
        }

        _display.State = _calculator.Display;
    }

    public override string EngineLine => "Simulator";

    /// <summary>The computer keyboard comes with the look true to the watch (story 5).</summary>
    public override void PressComputerKey(KeyEventArgs e)
    {
    }

    public override void ReleaseComputerKey(KeyEventArgs e)
    {
    }

    public override void ReleaseHeldKeys()
    {
    }

    private void Press(Cfx400Key key)
    {
        _calculator.Press(key);
        _display.State = _calculator.Display;
    }
}
