using Avalonia;
using Avalonia.Media;
using Calcseum.Plugins;
using Calcseum.Sound;

namespace Calcseum.Hp48gx.Plugin;

/// <summary>The HP 48GX from 1993, drawn after hp48gx-look.md.</summary>
public sealed class Hp48gxModel : ICalculatorModel
{
    /// <summary>All views share it, so a view that leaves the window does not keep the device from the next one.</summary>
    private readonly SoundOutput _sound = new(SystemSoundDevice.Open);

    public string Name => "HP 48GX";

    public Size DrawingSize { get; } = new(CaseDrawing.DrawingWidth, CaseDrawing.DrawingHeight);

    public Geometry Outline => CaseDrawing.Case;

    /// <summary>With this height, each pixel of the display gets 2 × 2 whole pixels of the screen.</summary>
    public double StartHeight => 775;

    public CalculatorView CreateView() => new Hp48gxView(_sound.Play);
}
