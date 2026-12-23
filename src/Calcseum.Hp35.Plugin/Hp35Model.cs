using Avalonia;
using Avalonia.Media;
using Calcseum.Plugins;

namespace Calcseum.Hp35.Plugin;

/// <summary>The HP-35 from 1972.</summary>
public sealed class Hp35Model : ICalculatorModel
{
    public string Name => "HP-35";

    public Size DrawingSize { get; } = new(CaseDrawing.DrawingWidth, CaseDrawing.DrawingHeight);

    public Geometry Outline => CaseDrawing.Case;

    /// <summary>As high as a 1080p screen at 125 % allows.</summary>
    public double StartHeight => 760;

    public CalculatorView CreateView() => new Hp35View();
}
