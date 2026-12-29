using Avalonia;
using Avalonia.Media;
using Calcseum.Plugins;
using Calcseum.Sound;

namespace Calcseum.CasioCfx400.Plugin;

/// <summary>
/// The Casio CFX-400, a watch with a scientific calculator, module 463: the watch head without the bracelet,
/// 34 × 42.5 mm (cfx400-look.md). It has the time, the scientific, the base-n, the alarm,
/// and the stopwatch mode, and the light.
/// </summary>
public sealed class Cfx400Model : ICalculatorModel
{
    /// <summary>All views share it, so a view that leaves the window does not keep the device from the next one.</summary>
    private readonly SoundOutput _sound = new(SystemSoundDevice.Open);

    public string Name => "Casio CFX-400";

    public Size DrawingSize { get; } = new(CaseDrawing.DrawingWidth, CaseDrawing.DrawingHeight);

    public Geometry Outline => CaseDrawing.Case;

    /// <summary>Much larger than the watch, so that the 16 keys and their small labels can be read: own choice.</summary>
    public double StartHeight => 600;

    public CalculatorView CreateView() => new Cfx400View(StateFile.DefaultFolder, TimeProvider.System, _sound.Play);
}
