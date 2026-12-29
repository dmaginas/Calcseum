using Avalonia;
using Avalonia.Media;
using Calcseum.Plugins;
using Calcseum.Sound;

namespace Calcseum.CasioCfx400.Plugin.Tests;

/// <summary>
/// The CFX-400 with a clock that moves only when a test says so, and a folder of its own for the state file, which
/// does not exist until the view writes into it. It never reads or writes the profile of the user; only
/// AppFindsAndStartsTheModel starts the real model, which reads the user's state file and, with no key pressed, never
/// writes it; its sound is off. No other test can open a sound device.
/// </summary>
internal sealed class TestedModel : ICalculatorModel
{
    /// <summary>The computer's local time at the start: Tuesday, 2026-06-30, 22:58:50.</summary>
    public static readonly DateTime StartTime = new(2026, 6, 30, 22, 58, 50);

    private readonly Cfx400Model _model = new();
    private readonly ManualClock _clock;

    /// <param name="folder">The folder of an earlier model, as after a restart of the app; else a new one.</param>
    /// <param name="startTime">The computer's local time at the start; else <see cref="StartTime"/>.</param>
    public TestedModel(string? folder = null, DateTime? startTime = null)
    {
        Folder = folder ?? Path.Combine(AppContext.BaseDirectory, "states", Guid.NewGuid().ToString("N"), "Calcseum");
        _clock = new ManualClock(startTime ?? StartTime);
    }

    public string Folder { get; }

    /// <summary>The tones that the view plays. No test opens a sound device.</summary>
    public List<Tone> Tones { get; } = [];

    /// <summary>What plays the tones instead of <see cref="Tones"/>.</summary>
    public Action<Tone>? Play { get; init; }

    public string StatePath => Path.Combine(Folder, StateFile.Name);

    public string Name => _model.Name;

    public Size DrawingSize => _model.DrawingSize;

    public Geometry Outline => _model.Outline;

    public double StartHeight => _model.StartHeight;

    /// <summary>The computer's local time now.</summary>
    public DateTime Now => _clock.GetLocalNow().DateTime;

    public CalculatorView CreateView() => new Cfx400View(Folder, _clock, Play ?? Tones.Add);

    public void WriteState(string text)
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllText(StatePath, text);
    }

    public void PassTime(TimeSpan time) => _clock.Advance(time);

    /// <summary>A person sets the computer's clock on or back; the running time does not change.</summary>
    public void SetComputerClock(TimeSpan change) => _clock.SetLocalTime(change);

    /// <summary>The local time is the time in UTC, so that the tests do not depend on the zone of the computer.</summary>
    private sealed class ManualClock(DateTime start) : TimeProvider
    {
        private long _ticks;
        private TimeSpan _change;

        public override long TimestampFrequency => TimeSpan.TicksPerSecond;

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

        public override long GetTimestamp() => _ticks;

        public override DateTimeOffset GetUtcNow() =>
            new DateTimeOffset(DateTime.SpecifyKind(start, DateTimeKind.Utc)).AddTicks(_ticks) + _change;

        public void Advance(TimeSpan time) => _ticks += time.Ticks;

        public void SetLocalTime(TimeSpan change) => _change += change;
    }
}
