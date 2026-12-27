using Avalonia;
using Avalonia.Media;
using Calcseum.Plugins;
using Calcseum.Sound;

namespace Calcseum.Hp48gx.Plugin.Tests;

/// <summary>
/// The HP 48GX with other folders for the ROM and for its memory. It never writes into the profile of the user, and it
/// notes its tones instead of playing them.
/// </summary>
/// <param name="startHeight">The height of the window; with the height of the drawing, one unit is one pixel.</param>
internal sealed class TestedModel(string romFolder, string stateFolder, TimeProvider clock, double? startHeight = null)
    : ICalculatorModel
{
    private readonly Hp48gxModel _model = new();

    public string Name => _model.Name;

    public Size DrawingSize => _model.DrawingSize;

    public Geometry Outline => _model.Outline;

    public double StartHeight => startHeight ?? _model.StartHeight;

    /// <summary>The tones that the views have played, in their order.</summary>
    public List<Tone> Tones { get; } = [];

    /// <summary>Instead of noting the tones.</summary>
    public Action<Tone>? Play { get; init; }

    public CalculatorView CreateView() => new Hp48gxView(romFolder, stateFolder, clock, Play ?? Tones.Add);
}

/// <summary>Stands still until the test lets it go on. Its time zone is one hour ahead of UTC.</summary>
internal class ManualClock : TimeProvider
{
    private static readonly DateTimeOffset Start = new(2026, 12, 27, 12, 0, 0, TimeSpan.Zero);

    /// <summary>The time that has passed, as the clock without a date counts it.</summary>
    private long _ticks;

    /// <summary>How far somebody has set the time of day.</summary>
    private TimeSpan _change;

    public override long TimestampFrequency => TimeSpan.TicksPerSecond;

    public override TimeZoneInfo LocalTimeZone { get; } =
        TimeZoneInfo.CreateCustomTimeZone("Test", TimeSpan.FromHours(1), null, null);

    public TimeSpan Passed => new(_ticks);

    public override long GetTimestamp() => _ticks;

    /// <summary>How often somebody has asked for the time of day. The view does it once in each of its steps.</summary>
    public int Looks { get; private set; }

    public override DateTimeOffset GetUtcNow()
    {
        Looks++;
        return Start + Passed + _change;
    }

    public void Advance(TimeSpan time) => _ticks += time.Ticks;

    /// <summary>Changes only the time of day, as when the user sets the clock of the computer, or after its sleep.</summary>
    public void SetTimeOfDay(TimeSpan change) => _change += change;
}

/// <summary>
/// Goes on a little each time the view looks at the time of day. So no short press falls between two pictures, also on a
/// busy machine.
/// </summary>
internal sealed class SteadyClock(double milliseconds = 10) : ManualClock
{
    public override DateTimeOffset GetUtcNow()
    {
        Advance(TimeSpan.FromMilliseconds(milliseconds));
        return base.GetUtcNow();
    }
}
