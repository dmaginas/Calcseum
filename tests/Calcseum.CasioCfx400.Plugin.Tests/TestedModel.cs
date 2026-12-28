using Avalonia;
using Avalonia.Media;
using Calcseum.Plugins;

namespace Calcseum.CasioCfx400.Plugin.Tests;

/// <summary>The CFX-400 with a clock that moves only when a test says so.</summary>
internal sealed class TestedModel : ICalculatorModel
{
    private readonly Cfx400Model _model = new();
    private readonly ManualClock _clock = new();

    public string Name => _model.Name;

    public Size DrawingSize => _model.DrawingSize;

    public Geometry Outline => _model.Outline;

    public double StartHeight => _model.StartHeight;

    public CalculatorView CreateView() => new Cfx400View(_clock);

    public void PassTime(TimeSpan time) => _clock.Advance(time);

    private sealed class ManualClock : TimeProvider
    {
        private long _ticks;

        public override long TimestampFrequency => TimeSpan.TicksPerSecond;

        public override long GetTimestamp() => _ticks;

        public void Advance(TimeSpan time) => _ticks += time.Ticks;
    }
}
