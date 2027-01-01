using Avalonia;
using Avalonia.Media;
using Calcseum.Plugins;

namespace Calcseum.Ti30xPlus.Plugin.Tests;

/// <summary>
/// The TI-30X Plus with a clock that moves only when a test says so, and a folder of its own for the state file, which does
/// not exist until the view writes into it. It never reads or writes the profile of the user; only AppFindsAndStartsTheModel
/// starts the real model, which reads the user's state file and, with no key pressed, never writes it.
/// </summary>
internal sealed class TestedModel : ICalculatorModel
{
    private readonly Ti30xModel _model = new();
    private readonly ManualClock _clock = new();

    /// <param name="folder">The folder of an earlier model, as after a restart of the app; else a new one.</param>
    public TestedModel(string? folder = null) =>
        Folder = folder ?? Path.Combine(AppContext.BaseDirectory, "states", Guid.NewGuid().ToString("N"), "Calcseum");

    public string Folder { get; }

    public string StatePath => Path.Combine(Folder, StateFile.Name);

    public string Name => _model.Name;

    public Size DrawingSize => _model.DrawingSize;

    public Geometry Outline => _model.Outline;

    public double StartHeight => _model.StartHeight;

    public CalculatorView CreateView() => new Ti30xView(Folder, _clock);

    public void WriteState(string text)
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllText(StatePath, text);
    }

    public void PassTime(TimeSpan time) => _clock.Advance(time);

    private sealed class ManualClock : TimeProvider
    {
        private long _ticks;

        public override long TimestampFrequency => TimeSpan.TicksPerSecond;

        public override long GetTimestamp() => _ticks;

        public void Advance(TimeSpan time) => _ticks += time.Ticks;
    }
}
