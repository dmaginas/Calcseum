using Avalonia.Controls;
using Avalonia.Input;

namespace Calcseum.Plugins;

/// <summary>
/// The drawing of a calculator with its keys, in the units of <see cref="ICalculatorModel.DrawingSize"/>.
/// The app gives it its size and passes the computer keyboard to it.
/// </summary>
public abstract class CalculatorView : Canvas
{
    /// <summary>
    /// One line about the engine that runs, for the menu. It can change while the view is shown; the app reads it each
    /// time the menu opens.
    /// </summary>
    public abstract string EngineLine { get; }

    /// <summary>A computer key goes down. The system repeats this while the key is held.</summary>
    public abstract void PressComputerKey(KeyEventArgs e);

    /// <summary>A computer key goes up. It does not arrive if another window has the keyboard by then.</summary>
    public abstract void ReleaseComputerKey(KeyEventArgs e);

    /// <summary>The window cannot hear any more when the held keys go up.</summary>
    public abstract void ReleaseHeldKeys();
}
