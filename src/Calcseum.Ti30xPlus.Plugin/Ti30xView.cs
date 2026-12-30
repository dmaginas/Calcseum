using Avalonia.Input;
using Calcseum.Plugins;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>The TI-30X Plus: passes clicks to the engine and shows its display. The computer keyboard comes with story 7.</summary>
public sealed class Ti30xView : CalculatorView
{
    /// <summary>Its random numbers start anew for each calculator (own choice of story 15).</summary>
    private readonly Ti30xCalculator _calculator = new(Random.Shared.Next());
    private readonly DotDisplay _display = new() { Name = "Display" };

    public Ti30xView()
    {
        Children.Add(new CaseDrawing());
        Children.Add(_display);
        foreach (var place in KeyPlace.All)
        {
            var key = new CalculatorKey(place);
            key.Click += (_, _) => PressKey(place.Key);
            Children.Add(key);
        }

        ShowDisplay();
    }

    public override string EngineLine => "Simulator";

    public override void PressComputerKey(KeyEventArgs e)
    {
    }

    public override void ReleaseComputerKey(KeyEventArgs e)
    {
    }

    public override void ReleaseHeldKeys()
    {
    }

    private void PressKey(Ti30xKey key)
    {
        _calculator.Press(key);
        ShowDisplay();
    }

    private void ShowDisplay() => _display.Content = _calculator.Screen;
}
