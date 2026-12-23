using Avalonia;
using Avalonia.Media;
using Calcseum.Plugins;

namespace Calcseum.SharpEl531th.Plugin;

/// <summary>The Sharp EL-531TH, a scientific school calculator of the 2010s.</summary>
public sealed class El531thModel : ICalculatorModel
{
    public string Name => "Sharp EL-531TH";

    public Size DrawingSize { get; } = new(CaseDrawing.DrawingWidth, CaseDrawing.DrawingHeight);

    public Geometry Outline => CaseDrawing.Case;

    public double StartHeight => 760;

    public CalculatorView CreateView() => new El531thView();
}
