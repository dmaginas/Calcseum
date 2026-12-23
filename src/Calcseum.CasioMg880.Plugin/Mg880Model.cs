using Avalonia;
using Avalonia.Media;
using Calcseum.CasioMg880.Plugin.Sound;
using Calcseum.Plugins;

namespace Calcseum.CasioMg880.Plugin;

/// <summary>The Casio MG-880 from 1980.</summary>
public sealed class Mg880Model : ICalculatorModel
{
    /// <summary>All views share it, so a view that leaves the window does not keep the device from the next one.</summary>
    private readonly SoundOutput _sound = new(SystemSoundDevice.Open);

    public string Name => "Casio MG-880";

    public Size DrawingSize { get; } = new(CaseDrawing.DrawingWidth, CaseDrawing.DrawingHeight);

    public Geometry Outline => CaseDrawing.Case;

    /// <summary>The same scale as the other models: 4.9 pixels for each millimetre.</summary>
    public double StartHeight => 558;

    public CalculatorView CreateView() =>
        new Mg880View(HighScoreFile.DefaultFolder, TimeProvider.System, () => Random.Shared.Next(10), _sound.Play);
}
