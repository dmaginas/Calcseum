using Avalonia;
using Avalonia.Media;
using Calcseum.Plugins;

namespace Calcseum.Datamath.Plugin;

/// <summary>The Texas Instruments Datamath II (TI-2500 II) from 1974.</summary>
public sealed class DatamathModel : ICalculatorModel
{
    public string Name => "TI-Datamath";

    public Size DrawingSize { get; } = new(CaseDrawing.DrawingWidth, CaseDrawing.DrawingHeight);

    public Geometry Outline => CaseDrawing.Case;

    /// <summary>The same scale as the HP-35, which is 147 mm high: 4.9 pixels for each millimetre.</summary>
    public double StartHeight => 715;

    public CalculatorView CreateView() => new DatamathView();
}
