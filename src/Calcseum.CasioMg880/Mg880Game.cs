using Calcseum.Sound;

namespace Calcseum.CasioMg880;

/// <summary>
/// The game of the MG-880 (mg880-behaviour.md, Game). It has no clock: the time passes only in <see cref="Advance"/>.
/// </summary>
/// <param name="nextDigit">Gives the next invader, 0 to 9. The UFOs do not come from here.</param>
/// <param name="highScore">The high score of earlier games.</param>
/// <param name="report">Gets each new tone at the moment when it starts.</param>
public sealed class Mg880Game(Func<int> nextDigit, int highScore, Action<Tone> report)
{
    /// <summary>The highest score that the display can show.</summary>
    public const int LargestScore = 999_999;

    private const char Ufo = 'n';
    private const string Sights = "0123456789n";
    private const string EmptyDisplay = "        ";

    private const int Stages = 2;
    private const int RoundsPerStage = 9;
    private const int InvadersPerRound = 16;
    private const int ShotsPerRound = 30;
    private const int LivesPerRound = 3;
    private const int FieldSize = 6;
    private const int UfoPoints = 300;

    /// <summary>For the high score, <c>16-30</c>, and the score during a game.</summary>
    private static readonly TimeSpan ShowTime = TimeSpan.FromSeconds(2);

    private static readonly TimeSpan ShotDarkTime = TimeSpan.FromMilliseconds(100);
    private static readonly TimeSpan UfoDarkTime = TimeSpan.FromMilliseconds(500);

    // mg880-behaviour.md, Sound.
    private static readonly Tone StartTone = Tone.Steady(1088, 0.03);
    private static readonly Tone HitTone = Tone.Steady(1088, 0.05);
    private static readonly Tone MissTone = Tone.Steady(495, 0.03);
    private static readonly Tone UfoTone = new(new TonePart(2060, 1540, 1, TimeSpan.FromSeconds(0.4)));
    private static readonly Tone LostLifeTone = Tone.Steady(736, 1.95);
    private static readonly Tone ClearedRoundTone = CreateClearedRoundTone();

    /// <summary>The invaders in the field from left to right. They stand without gaps.</summary>
    private readonly List<char> _invaders = [];

    private Phase _phase = Phase.Off;

    /// <summary>The time until the phase ends, or until the next step while a round runs.</summary>
    private TimeSpan _timeLeft;

    /// <summary>While the display is dark, the time of the phase stands still.</summary>
    private TimeSpan _darkTimeLeft;

    /// <summary>The tone of a score that appears when the display is lit again.</summary>
    private Tone? _nextTone;

    private int _stage;
    private int _round;
    private int _score;

    private int _lives;
    private int _shots;
    private int _hits;
    private int _digitSum;
    private bool _ufoIsNext;

    private int _sight;
    private int _invadersToCome;

    /// <summary>The empty places on the right of the invaders.</summary>
    private int _emptyPlaces;

    private enum Phase
    {
        Off,
        HighScore,
        InvadersAndShots,
        Round,
        LostLife,
        ClearedRound,
        GameOver,
    }

    public int HighScore { get; private set; } = Math.Clamp(highScore, 0, LargestScore);

    /// <summary>From GAME to AC, also while the end of a game is shown. Else the display belongs to the calculator.</summary>
    public bool IsOn => _phase != Phase.Off;

    /// <summary>The sign <c>GAME OVER</c> at the top left of the display.</summary>
    public bool IsGameOver => _phase == Phase.GameOver && !IsDark;

    /// <summary>
    /// The 8 positions; a decimal point belongs to the digit before it. The lives are <c>≡</c>, <c>=</c>, and <c>-</c>
    /// for three, two, and one bar.
    /// </summary>
    public string Display => IsDark
        ? EmptyDisplay
        : _phase switch
        {
            Phase.Off => EmptyDisplay,
            Phase.HighScore => $"  {HighScore:000000}",
            Phase.InvadersAndShots => $"   {InvadersPerRound}-{ShotsPerRound}",
            Phase.Round => $"{Sights[_sight]}{" -=≡"[_lives]}{Field}",
            Phase.LostLife => $"  {_score:000000}",
            _ => $"{_round}-{_score:000000}",
        };

    /// <summary>For a short time after a shot.</summary>
    public bool IsDark => _darkTimeLeft > TimeSpan.Zero;

    private string Field => (string.Concat(_invaders) + new string(' ', _emptyPlaces)).PadLeft(FieldSize);

    /// <summary>In stage 2, the invaders appear one place further left.</summary>
    private int FirstEmptyPlaces => _stage - 1;

    /// <summary>The seconds are 1.18 − 0.104 × (round − 1), equal in both stages (mg880-behaviour.md, Speed).</summary>
    private TimeSpan StepTime => TimeSpan.FromMilliseconds(1180 - 104 * (_round - 1));

    /// <summary>The keys without a meaning in the game do nothing.</summary>
    public void Press(Mg880Key key)
    {
        switch (key)
        {
            case Mg880Key.Game when _phase is Phase.Off or Phase.GameOver:
                StartGame();
                break;
            case Mg880Key.AllClear:
                _phase = Phase.Off;
                _darkTimeLeft = TimeSpan.Zero;
                _nextTone = null;
                break;
            case Mg880Key.DecimalPoint when _phase == Phase.Round:
                _sight = (_sight + 1) % Sights.Length;
                break;
            case Mg880Key.Add when _phase == Phase.Round:
                Fire();
                break;
        }
    }

    /// <summary>Lets the time pass. A step that is due at the end of this time has come before the next key.</summary>
    public void Advance(TimeSpan time)
    {
        while (time > TimeSpan.Zero)
        {
            if (IsDark)
            {
                Pass(ref _darkTimeLeft);
                ReportNextTone();
            }
            else if (_phase is Phase.Off or Phase.GameOver)
            {
                return;
            }
            else
            {
                Pass(ref _timeLeft);
                if (_timeLeft == TimeSpan.Zero)
                {
                    EndPhase();
                }
            }
        }

        void Pass(ref TimeSpan timeLeft)
        {
            var part = time < timeLeft ? time : timeLeft;
            timeLeft -= part;
            time -= part;
        }
    }

    private void EndPhase()
    {
        switch (_phase)
        {
            case Phase.HighScore:
                Show(Phase.InvadersAndShots);
                break;
            case Phase.InvadersAndShots:
                StartRound();
                break;
            case Phase.Round:
                MakeStep();
                break;
            case Phase.LostLife:
                StartField();
                break;
            case Phase.ClearedRound:
                GoToNextRound();
                break;
        }
    }

    private void Show(Phase phase)
    {
        _phase = phase;
        _timeLeft = ShowTime;
    }

    /// <summary>The tone starts together with the score: after the last shot, the display is dark first.</summary>
    private void PlayWithScore(Tone tone)
    {
        _nextTone = tone;
        ReportNextTone();
    }

    private void ReportNextTone()
    {
        if (!IsDark && _nextTone is { } tone)
        {
            _nextTone = null;
            report(tone);
        }
    }

    private void StartGame()
    {
        _stage = 1;
        _round = 1;
        _score = 0;
        _darkTimeLeft = TimeSpan.Zero;
        _nextTone = null;
        Show(Phase.HighScore);
        report(StartTone);
    }

    private void GoToNextRound()
    {
        _round++;
        if (_round > RoundsPerStage)
        {
            _round = 1;
            _stage = _stage % Stages + 1;
        }

        StartRound();
    }

    private void StartRound()
    {
        _lives = LivesPerRound;
        _shots = 0;
        _hits = 0;
        _digitSum = 0;
        _ufoIsNext = false;
        StartField();
        AddInvader();
    }

    /// <summary>The field is empty. The invaders that were not hit come, also those that came before.</summary>
    private void StartField()
    {
        _phase = Phase.Round;
        _timeLeft = StepTime;
        _sight = 0;
        _invaders.Clear();
        _invadersToCome = InvadersPerRound - _hits;
        _emptyPlaces = FirstEmptyPlaces;
    }

    private void MakeStep()
    {
        _timeLeft = StepTime;
        if (_invaders.Count + _emptyPlaces == FieldSize)
        {
            LoseLife();
        }
        else if (_invadersToCome > 0)
        {
            AddInvader();
        }
        else
        {
            _emptyPlaces++;
        }
    }

    private void AddInvader()
    {
        _invaders.Add(_ufoIsNext ? Ufo : Sights[nextDigit()]);
        _ufoIsNext = false;
        _invadersToCome--;
    }

    private void LoseLife()
    {
        _lives--;
        if (_lives > 0)
        {
            Show(Phase.LostLife);
            PlayWithScore(LostLifeTone);
        }
        else
        {
            EndGame();
        }
    }

    private void Fire()
    {
        _shots++;
        var target = _invaders.IndexOf(Sights[_sight]);
        if (target >= 0)
        {
            Hit(target);
        }
        else
        {
            Darken(ShotDarkTime);
            report(MissTone);
        }

        if (_hits == InvadersPerRound)
        {
            Show(Phase.ClearedRound);
            PlayWithScore(ClearedRoundTone);
        }
        else if (_shots == ShotsPerRound)
        {
            EndGame();
        }
    }

    private void Hit(int target)
    {
        var place = _invaders.Count - target + _emptyPlaces; // From the right, 1 to 6.
        var points = 10 * _stage * (FieldSize + 1 - place);
        var invader = _invaders[target];
        _invaders.RemoveAt(target);
        _hits++;
        if (invader == Ufo)
        {
            points += UfoPoints;
            Darken(UfoDarkTime);
            report(UfoTone);
        }
        else
        {
            CountDigit(invader - '0');
            Darken(ShotDarkTime);
            report(HitTone);
        }

        _score = Math.Min(_score + points, LargestScore);
    }

    /// <summary>A shot during a longer dark time does not shorten it.</summary>
    private void Darken(TimeSpan time) => _darkTimeLeft = _darkTimeLeft > time ? _darkTimeLeft : time;

    /// <summary>Only a hit that changes the sum brings a UFO. It takes the place of the next invader, if one still comes.</summary>
    private void CountDigit(int digit)
    {
        _digitSum += digit;
        _ufoIsNext |= digit > 0 && _digitSum % 10 == 0;
    }

    private void EndGame()
    {
        _phase = Phase.GameOver;
        HighScore = Math.Max(HighScore, _score);
        PlayWithScore(LostLifeTone);
    }

    private static Tone CreateClearedRoundTone()
    {
        const double frequency = 1088;
        var gap = Part(0, 0.22);
        return new Tone(Part(1, 0.21), gap, Part(1, 0.43), gap, Part(1, 0.43), gap, Part(1, 0.21));

        static TonePart Part(double volume, double seconds) =>
            new(frequency, frequency, volume, TimeSpan.FromSeconds(seconds));
    }
}
