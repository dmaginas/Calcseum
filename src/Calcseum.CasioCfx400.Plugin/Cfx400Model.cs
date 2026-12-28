using Avalonia;
using Avalonia.Media;
using Calcseum.Plugins;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// The Casio CFX-400, a watch with a scientific calculator, module 463. For now its time mode and its two calculator
/// modes.
/// </summary>
public sealed class Cfx400Model : ICalculatorModel
{
    public string Name => "Casio CFX-400";

    public Size DrawingSize { get; } = new(CaseDrawing.DrawingWidth, CaseDrawing.DrawingHeight);

    public Geometry Outline => CaseDrawing.Case;

    /// <summary>A plain drawing, larger than the watch, so that the 16 keys and their labels can be read.</summary>
    public double StartHeight => 600;

    public CalculatorView CreateView() => new Cfx400View(StateFile.DefaultFolder, TimeProvider.System);
}
