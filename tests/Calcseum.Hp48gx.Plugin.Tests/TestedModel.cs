using Avalonia;
using Avalonia.Media;
using Calcseum.Plugins;

namespace Calcseum.Hp48gx.Plugin.Tests;

/// <summary>The HP 48GX with another folder for the ROM.</summary>
internal sealed class TestedModel(string romFolder, TimeProvider clock) : ICalculatorModel
{
    private readonly Hp48gxModel _model = new();

    public string Name => _model.Name;

    public Size DrawingSize => _model.DrawingSize;

    public Geometry Outline => _model.Outline;

    public double StartHeight => _model.StartHeight;

    public CalculatorView CreateView() => new Hp48gxView(romFolder, clock);
}

internal sealed class ManualClock : TimeProvider
{
    private long _ticks;

    public override long TimestampFrequency => TimeSpan.TicksPerSecond;

    public override long GetTimestamp() => _ticks;

    public void Advance(TimeSpan time) => _ticks += time.Ticks;
}

/// <summary>
/// Goes on by 10 ms each time the view looks at it. So no short press falls between two pictures, also on a busy machine.
/// </summary>
internal sealed class SteadyClock : TimeProvider
{
    private long _ticks;

    public override long TimestampFrequency => TimeSpan.TicksPerSecond;

    public override long GetTimestamp() => _ticks += TimeSpan.FromMilliseconds(10).Ticks;
}
