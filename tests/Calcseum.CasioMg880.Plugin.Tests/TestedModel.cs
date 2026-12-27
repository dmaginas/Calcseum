using Avalonia;
using Avalonia.Media;
using Calcseum.App;
using Calcseum.Plugins;
using Calcseum.Sound;
using static Calcseum.CasioMg880.Plugin.Tests.WindowDriver;

namespace Calcseum.CasioMg880.Plugin.Tests;

/// <summary>The MG-880 with a folder, a clock, and invaders for one test. It never writes into the profile of the user.</summary>
internal sealed class TestedModel : ICalculatorModel, IDisposable
{
    private readonly Mg880Model _model = new();
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("Calcseum-");
    private readonly ManualClock _clock = new();

    /// <summary>All invaders are equal.</summary>
    public int Invader { get; init; }

    /// <summary>The tones that the view plays. No test opens a sound device.</summary>
    public List<Tone> Tones { get; } = [];

    /// <summary>What plays the tones instead of <see cref="Tones"/>.</summary>
    public Action<Tone>? Play { get; init; }

    /// <summary>A folder that does not exist yet, as at the first start of the app.</summary>
    public string Folder => Path.Combine(_folder.FullName, "Calcseum");

    public string HighScorePath => Path.Combine(Folder, HighScoreFile.Name);

    public string Name => _model.Name;

    public Size DrawingSize => _model.DrawingSize;

    public Geometry Outline => _model.Outline;

    public double StartHeight => _model.StartHeight;

    public CalculatorView CreateView() => new Mg880View(Folder, _clock, () => Invader, Play ?? Tones.Add);

    public void WriteHighScore(string text)
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllText(HighScorePath, text);
    }

    public void PassTime(TimeSpan time) => _clock.Advance(time);

    /// <summary>The view makes up only 0.1 s at once. A key without a meaning in the game and in the song gives it this time.</summary>
    public void Wait(MainWindow window, double seconds)
    {
        for (var i = 0; i < Math.Round(seconds * 10); i++)
        {
            PassTime(TimeSpan.FromMilliseconds(100));
            Click(window, Mg880Key.Percent);
        }
    }

    public void Dispose() => _folder.Delete(recursive: true);

    private sealed class ManualClock : TimeProvider
    {
        private long _ticks;

        public override long TimestampFrequency => TimeSpan.TicksPerSecond;

        public override long GetTimestamp() => _ticks;

        public void Advance(TimeSpan time) => _ticks += time.Ticks;
    }
}
