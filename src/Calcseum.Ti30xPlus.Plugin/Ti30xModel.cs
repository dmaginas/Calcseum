using Avalonia;
using Avalonia.Media;
using Calcseum.Plugins;

namespace Calcseum.Ti30xPlus.Plugin;

/// <summary>The TI-30X Plus MathPrint, a school calculator of 2018 that shows fractions, roots, and powers as in a textbook.</summary>
public sealed class Ti30xModel : ICalculatorModel
{
    public string Name => "TI-30X Plus MathPrint";

    public Size DrawingSize { get; } = new(CaseDrawing.DrawingWidth, CaseDrawing.DrawingHeight);

    public Geometry Outline => CaseDrawing.Case;

    public double StartHeight => 790;

    public CalculatorView CreateView() => new Ti30xView(StateFile.DefaultFolder, TimeProvider.System);
}
