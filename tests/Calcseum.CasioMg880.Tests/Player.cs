namespace Calcseum.CasioMg880.Tests;

/// <summary>Plays the game with a time and invaders that the test chooses.</summary>
internal sealed class Player
{
    private const int Sights = 11;

    private readonly Queue<int> _digits;

    /// <param name="digits">The invaders without the UFOs; after them come zeros.</param>
    public Player(string digits = "", int highScore = 0)
    {
        _digits = new Queue<int>(digits.Where(char.IsDigit).Select(digit => digit - '0'));
        Game = new Mg880Simulator(NextDigit, highScore);
    }

    public Mg880Simulator Game { get; }

    public string Display => Game.Display;

    /// <summary>The invaders that came without the UFOs, in all rounds.</summary>
    public int DigitCount { get; private set; }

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
