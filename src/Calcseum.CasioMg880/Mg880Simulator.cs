using Calcseum.Sound;

namespace Calcseum.CasioMg880;

/// <summary>
/// The MG-880 without a user interface: its switch, its calculator, its game, and its melody mode, which share the keys,
/// the display, and the sound. The behaviour and its sources are in
/// <c>_bmad-output/epic-casio-mg880/mg880-behaviour.md</c>.
/// </summary>
public sealed class Mg880Simulator
{
    private const string DarkDisplay = "        ";
    private const string SongDisplay = "       ≡";

    private readonly Mg880Calculator _calculator = new();
    private readonly Mg880Game _game;
    private readonly Mg880Melody _melody;

    /// <param name="nextDigit">Gives the next invader of the game, 0 to 9.</param>
    /// <param name="highScore">The high score of earlier games.</param>
    public Mg880Simulator(Func<int> nextDigit, int highScore = 0)
    {
        _game = new Mg880Game(nextDigit, highScore, Report);
        _melody = new Mg880Melody(Report);
    }

    /// <summary>
    /// A new tone starts now and replaces the one before; <see cref="Tone.Silence"/> only ends it. The engine plays
    /// nothing itself.
    /// </summary>
    public event Action<Tone>? ToneChanged;

    public Mg880SwitchPosition SwitchPosition { get; private set; } = Mg880SwitchPosition.Calculator;

    public int HighScore => _game.HighScore;

    /// <summary>The sign <c>GAME OVER</c> at the top left of the display.</summary>
    public bool IsGameOver => _game.IsGameOver;

    /// <summary>The sign <c>K</c>: an operation has a constant.</summary>
    public bool HasConstant => _calculator.HasConstant;

    /// <summary>The sign <c>M</c>: the memory is not 0.</summary>
    public bool HasMemory => _calculator.HasMemory;

    /// <summary>The rest of the note that the song plays now, for a listener who turns the sound on meanwhile.</summary>
    public Tone SongTone => _melody.SongTone;

    /// <summary>
    /// The 8 positions; a decimal point belongs to the digit before it. The song shows only <c>≡</c>, three bars.
    /// </summary>
    public string Display =>
        SwitchPosition == Mg880SwitchPosition.Off ? DarkDisplay
        : _melody.IsSongPlaying ? SongDisplay
        : _game.IsOn ? _game.Display
        : _calculator.Display;

    public void MoveSwitch(Mg880SwitchPosition position)
    {
        if (position == SwitchPosition)
        {
            return;
        }

        SwitchPosition = position;
        _melody.Stop();
        _game.Press(Mg880Key.AllClear);
        if (position == Mg880SwitchPosition.Off)
        {
            _calculator.Press(Mg880Key.AllClear);
        }
    }

    public void Press(Mg880Key key)
    {
        switch (SwitchPosition)
        {
            case Mg880SwitchPosition.Melody when _melody.IsSongPlaying:
                PressDuringSong(key);
                break;
            case Mg880SwitchPosition.Melody:
                PressInMelodyMode(key);
                break;
            case Mg880SwitchPosition.Calculator:
                PressInCalculatorMode(key);
                break;
        }
    }

    /// <summary>The key goes up. Only a note of the melody mode ends with it.</summary>
    public void Release(Mg880Key key) => _melody.ReleaseKey(key);

    /// <summary>Lets the time pass. Only the game and the song need it.</summary>
    public void Advance(TimeSpan time)
    {
        _game.Advance(time);
        _melody.Advance(time);
    }

    private void PressInCalculatorMode(Mg880Key key)
    {
        if (key == Mg880Key.AllClear)
        {
            _game.Press(key);
            _calculator.Press(key);
            Report(Tone.Silence);
        }
        else if (_game.IsOn)
        {
            _game.Press(key);
        }
        else if (key != Mg880Key.Game)
        {
            _calculator.Press(key);
        }
        else if (!_calculator.IsError)
        {
            _calculator.Press(Mg880Key.AllClear); // The memory too.
            _game.Press(key);
        }
    }

    private void PressInMelodyMode(Mg880Key key)
    {
        if (key != Mg880Key.Game)
        {
            _melody.PressKey(key);
            _calculator.Press(key);
        }
        else if (!_calculator.IsError)
        {
            _calculator.ClearCalculation(); // The memory stays.
            _melody.StartSong();
        }
    }

    private void PressDuringSong(Mg880Key key)
    {
        if (Mg880Melody.IsNoteKey(key))
        {
            PressInMelodyMode(key);
        }
        else if (key is Mg880Key.Game or Mg880Key.AllClear)
        {
            _melody.Stop();
            if (key == Mg880Key.AllClear)
            {
                _calculator.Press(key);
            }
        }
    }

    private void Report(Tone tone) => ToneChanged?.Invoke(tone);
}
