namespace Calcseum.CasioMg880;

/// <summary>
/// The MG-880 without a user interface: its calculator and its game, which share the keys and the display. The behaviour
/// and its sources are in <c>_bmad-output/epic-casio-mg880/mg880-behaviour.md</c>.
/// </summary>
/// <param name="nextDigit">Gives the next invader of the game, 0 to 9.</param>
/// <param name="highScore">The high score of earlier games.</param>
public sealed class Mg880Simulator(Func<int> nextDigit, int highScore = 0)
{
    private readonly Mg880Calculator _calculator = new();
    private readonly Mg880Game _game = new(nextDigit, highScore);

    public int HighScore => _game.HighScore;

    /// <summary>The sign <c>GAME OVER</c> at the top left of the display.</summary>
    public bool IsGameOver => _game.IsGameOver;

    /// <summary>The sign <c>K</c>: an operation has a constant.</summary>
    public bool HasConstant => _calculator.HasConstant;

    /// <summary>The sign <c>M</c>: the memory is not 0. It goes out while the display is dark after a hit.</summary>
    public bool HasMemory => _calculator.HasMemory && !_game.IsDark;

    /// <summary>The 8 positions; a decimal point belongs to the digit before it.</summary>
    public string Display => _game.IsOn ? _game.Display : _calculator.Display;

    public void Press(Mg880Key key)
    {
        if (key == Mg880Key.AllClear)
        {
            _game.Press(key);
            _calculator.Press(key);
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
            _calculator.ClearCalculation(); // The memory stays.
            _game.Press(key);
        }
    }

    /// <summary>Lets the time pass. Only the game needs it.</summary>
    public void Advance(TimeSpan time) => _game.Advance(time);
}
