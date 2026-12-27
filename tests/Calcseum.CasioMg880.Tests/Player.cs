using System.Globalization;
using Calcseum.Sound;

namespace Calcseum.CasioMg880.Tests;

/// <summary>Plays the game with a time and invaders that the test chooses.</summary>
internal sealed class Player
{
    private const int Sights = 11;

    private readonly Queue<int> _digits;
    private readonly List<Tone> _tones = [];

    /// <param name="digits">The invaders without the UFOs; after them come zeros.</param>
    public Player(string digits = "", int highScore = 0)
    {
        _digits = new Queue<int>(digits.Where(char.IsDigit).Select(digit => digit - '0'));
        Game = new Mg880Simulator(NextDigit, highScore);
        Game.ToneChanged += tone => _tones.Add(tone);
    }

    public Mg880Simulator Game { get; }

    public string Display => Game.Display;

    /// <summary>The invaders that came without the UFOs, in all rounds.</summary>
    public int DigitCount { get; private set; }

    /// <summary>The tones since the last call, in the form of <see cref="Describe"/>.</summary>
    public string[] TakeTones()
    {
        var tones = _tones.Select(Describe).ToArray();
        _tones.Clear();
        return tones;
    }

    /// <summary>
    /// The parts of a tone with frequency, volume, and length: <c>495 100% 0.03s</c>. A sweep has two frequencies, a gap
    /// has none, and an open part has no length. No parts are <c>silence</c>.
    /// </summary>
    public static string Describe(Tone tone) => tone.Parts.Count == 0
        ? "silence"
        : string.Join(", ", tone.Parts.Select(part =>
        {
            var frequency = part.StartFrequency == part.EndFrequency
                ? $"{part.StartFrequency}" : $"{part.StartFrequency}-{part.EndFrequency}";
            var sound = part.Volume == 0 ? "gap" : $"{frequency} {Math.Round(part.Volume * 100)}%";
            return part.Length is { } length
                ? string.Create(CultureInfo.InvariantCulture, $"{sound} {length.TotalSeconds}s")
                : $"{sound} open";
        }));

    /// <summary>GAME, the high score, and <c>16-30</c>; then the first invader is there.</summary>
    public static Player InRound1(string digits = "", int highScore = 0)
    {
        var player = new Player(digits, highScore);
        player.StartGame();
        return player;
    }

    public void StartGame()
    {
        Press(Mg880Key.Game);
        Wait(4);
    }

    public void Press(Mg880Key key) => Game.Press(key);

    public void Press(params Mg880Key[] keys)
    {
        foreach (var key in keys)
        {
            Game.Press(key);
        }
    }

    /// <summary>Whole milliseconds, so that the rounding of the seconds does not matter.</summary>
    public void Wait(double seconds) => Game.Advance(TimeSpan.FromMilliseconds(Math.Round(seconds * 1000)));

    public void Aim(char sight)
    {
        for (var i = 0; i < Sights && Display[0] != sight; i++)
        {
            Press(Mg880Key.DecimalPoint);
        }

        Assert.Equal(sight, Display[0]);
    }

    /// <summary>Waits until the left one of the equal invaders is at a place, counted from the right from 1, and hits it.</summary>
    public void HitAt(char invader, int place)
    {
        WaitFor(invader, place);
        Aim(invader);
        Press(Mg880Key.Add);
        WaitUntilLit();
    }

    public void WaitFor(char invader, int place) =>
        WaitUntil(() => Display[0] != ' ' && Display.IndexOf(invader, 2) == 8 - place);

    public void WaitUntilLit() => WaitUntil(() => !string.IsNullOrWhiteSpace(Display));

    public void WaitUntil(Func<bool> condition)
    {
        for (var i = 0; i < 6000 && !condition(); i++)
        {
            Wait(0.01);
        }

        Assert.True(condition(), $"This did not come within a minute. The display shows '{Display}'.");
    }

    /// <summary>Clears a round of zeros: each is hit when it is alone, for 60 points in stage 1 and 100 in stage 2.</summary>
    public void ClearRoundOfZeros()
    {
        var place = Display[^1] == ' ' ? 2 : 1;
        for (var i = 0; i < 16; i++)
        {
            HitAt('0', place);
        }
    }

    private int NextDigit()
    {
        DigitCount++;
        return _digits.TryDequeue(out var digit) ? digit : 0;
    }
}
