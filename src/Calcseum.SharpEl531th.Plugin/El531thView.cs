using Avalonia.Input;
using Calcseum.Plugins;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>The EL-531TH: passes clicks to the engine and shows its display.</summary>
public sealed class El531thView : CalculatorView
{
    private readonly El531thCalculator _calculator = new(Random.Shared.Next);
    private readonly LiquidCrystalDisplay _display = new() { Name = "Display" };

    public El531thView()
    {
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        foreach (var place in KeyPlace.All)
        {
            var key = new CalculatorKey(place);
            key.Click += (_, _) =>
            {
                _calculator.Press(place.Key);
                ShowDisplay();
            };
            Children.Add(key);
        }

        ShowDisplay();
    }

    public override string EngineLine => "Simulator";

    /// <summary>The computer keyboard comes in a later story.</summary>
    public override void PressComputerKey(KeyEventArgs e)
    {
    }

    public override void ReleaseComputerKey(KeyEventArgs e)
    {
    }

    public override void ReleaseHeldKeys()
    {
    }

    private void ShowDisplay() => _display.Content = _calculator.Display;
}
