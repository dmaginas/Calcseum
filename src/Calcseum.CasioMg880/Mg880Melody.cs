using Calcseum.Sound;

namespace Calcseum.CasioMg880;

/// <summary>
/// The notes and the song of the melody mode (mg880-behaviour.md, Melody mode). It has no clock: the time passes only in
/// <see cref="Advance"/>.
/// </summary>
/// <param name="report">Gets each new tone at the moment when it starts.</param>
internal sealed class Mg880Melody(Action<Tone> report)
{
    private const double LowDo = 500;
    private const double LowRe = 564;
    private const double Mi = 632;
    private const double Fa = 672;
    private const double Sol = 752;

    /// <summary>In the song, the frequency of a rest.</summary>
    private const double Rest = 0;

    /// <summary>The volumes of a note, from 100 % to 30 %.</summary>
    private const int VolumesPerNote = 8;

    private static readonly TimeSpan KeyStepTime = TimeSpan.FromMilliseconds(110);
    private static readonly TimeSpan BeatTime = TimeSpan.FromMilliseconds(273);
    private static readonly Tone Blip = Tone.Steady(1088, 0.03);

    private static readonly Dictionary<Mg880Key, double> KeyFrequencies = new()
    {
        [Mg880Key.DecimalPoint] = 420,
        [Mg880Key.Digit0] = 472,
        [Mg880Key.Digit1] = LowDo,
        [Mg880Key.Digit2] = LowRe,
        [Mg880Key.Digit3] = Mi,
        [Mg880Key.Digit4] = Fa,
        [Mg880Key.Digit5] = Sol,
        [Mg880Key.Digit6] = 840,
        [Mg880Key.Digit7] = 944,
        [Mg880Key.Digit8] = 1008,
        [Mg880Key.Digit9] = 1128,
    };

    /// <summary>"When the Saints Go Marching In", a traditional song: 64 beats.</summary>
    private static readonly (double Frequency, int Beats)[] Song =
    [
        (LowDo, 1), (Mi, 1), (Fa, 1), (Sol, 2), (Rest, 3),
        (LowDo, 1), (Mi, 1), (Fa, 1), (Sol, 2), (Rest, 3),
        (LowDo, 1), (Mi, 1), (Fa, 1), (Sol, 2), (Mi, 2), (LowDo, 2), (Mi, 2), (LowRe, 5),
        (Mi, 1), (Mi, 1), (LowRe, 1), (LowDo, 4), (Mi, 2), (Sol, 2), (Sol, 1), (Fa, 5),
        (Mi, 1), (Fa, 1), (Sol, 2), (Mi, 2), (LowDo, 2), (LowRe, 2), (LowDo, 5),
    ];

    /// <summary>The key whose note sounds until it goes up.</summary>
    private Mg880Key? _heldKey;

    /// <summary>The place in the song, and how much of its note or rest is over.</summary>
    private int _songPlace;

    private TimeSpan _elapsed;

    public bool IsSongPlaying { get; private set; }

    /// <summary>The rest of the note that the song plays now.</summary>
    public Tone SongTone
    {
        get
        {
            var (frequency, beats) = Song[_songPlace];
            return IsSongPlaying && frequency != Rest
                ? Tone.Fading(frequency, BeatTime * beats / VolumesPerNote, _elapsed)
                : Tone.Silence;
        }
    }

    public static bool IsNoteKey(Mg880Key key) => KeyFrequencies.ContainsKey(key);

    /// <summary>A note key plays its note, each other key a short blip.</summary>
    public void PressKey(Mg880Key key)
    {
        IsSongPlaying = false;
        var isNoteKey = KeyFrequencies.TryGetValue(key, out var frequency);
        _heldKey = isNoteKey ? key : null;
        report(isNoteKey ? Tone.Fading(frequency, KeyStepTime) : Blip);
    }

    /// <summary>Only the key that was pressed last can end its note.</summary>
    public void ReleaseKey(Mg880Key key)
    {
        if (key == _heldKey)
        {
            Stop();
        }
    }

    public void StartSong()
    {
        _heldKey = null;
        IsSongPlaying = true;
        GoTo(0);
    }

    /// <summary>Ends the song and each tone.</summary>
    public void Stop()
    {
        _heldKey = null;
        IsSongPlaying = false;
        report(Tone.Silence);
    }

    /// <summary>Lets the time pass. Only the song needs it.</summary>
    public void Advance(TimeSpan time)
    {
        while (IsSongPlaying && time > TimeSpan.Zero)
        {
            var timeLeft = BeatTime * Song[_songPlace].Beats - _elapsed;
            if (time < timeLeft)
            {
                _elapsed += time;
                return;
            }

            time -= timeLeft;
            GoTo((_songPlace + 1) % Song.Length);
        }
    }

    private void GoTo(int songPlace)
    {
        _songPlace = songPlace;
        _elapsed = TimeSpan.Zero;
        report(SongTone);
    }
}
