using Calcseum.Sound;

namespace Calcseum.CasioMg880.Tests;

/// <summary>
/// The tones of the game, as the engine reports them: REQ-14. The sources are the rows of the table in the section Sound
/// of mg880-behaviour.md; the time is that of video A. The invaders are invented.
/// </summary>
public class Mg880SoundTests
{
    private const string Hit = "1088 100% 0.05s";
    private const string Miss = "495 100% 0.03s";
    private const string Ufo = "2060-1540 100% 0.4s";
    private const string LostLife = "736 100% 1.95s";

    private const string ClearedRound =
        "1088 100% 0.21s, gap 0.22s, 1088 100% 0.43s, gap 0.22s, 1088 100% 0.43s, gap 0.22s, 1088 100% 0.21s";

    /// <summary>46.2 s. The other pictures before the round have no tone of their own.</summary>
    [Fact]
    public void GameStartsWithATone()
    {
        var player = new Player();
        player.Press(Mg880Key.Game);
        Assert.Equal(["1088 100% 0.03s"], player.TakeTones());

        player.Wait(4);
        Assert.Equal("0≡     0", player.Display);
        player.Press(Mg880Key.Game); // It does nothing now.
        Assert.Empty(player.TakeTones());
    }

    /// <summary>52.4 s and 54.3 s.</summary>
    [Fact]
    public void HitAndMissHaveDifferentTones()
    {
        var player = InRound1("05");
        player.Press(Mg880Key.Add);
        Assert.Equal([Hit], player.TakeTones());
        player.WaitUntilLit();
        player.Press(Mg880Key.Add);
        Assert.Equal([Miss], player.TakeTones());
        player.WaitUntilLit();
        Assert.Empty(player.TakeTones());
    }

    /// <summary>92.9 s.</summary>
    [Fact]
    public void ToneOfAUfoFalls()
    {
        var player = InRound1("73");
        player.HitAt('7', 1);
        player.HitAt('3', 1);
        player.WaitFor('n', 1);
        player.Aim('n');
        player.TakeTones();

        player.Press(Mg880Key.Add);

        Assert.Equal([Ufo], player.TakeTones());
    }

    /// <summary>77.4 s. That the display is dark first and the tone comes with the score: own choice.</summary>
    [Fact]
    public void ClearedRoundHasFourTonesWithTheScore()
    {
        var player = InRound1();
        for (var i = 0; i < 15; i++)
        {
            player.HitAt('0', 1);
        }

        player.WaitFor('0', 1);
        player.TakeTones();
        player.Press(Mg880Key.Add);
        player.Wait(0.099);
        Assert.Equal([Hit], player.TakeTones());
        Assert.Equal("        ", player.Display);

        player.Wait(0.001);
        Assert.Equal([ClearedRound], player.TakeTones());
        Assert.Equal("1-000960", player.Display);

        player.Wait(2);
        Assert.Equal("0≡     0", player.Display);
        Assert.Empty(player.TakeTones());
    }

    /// <summary>113.2 s; the last life: video B, 39.7 s.</summary>
    [Fact]
    public void EachLostLifeHasTheSameTone()
    {
        var player = InRound1();
        for (var life = 0; life < 3; life++)
        {
            player.WaitUntil(() => player.Display is "  000000" or "1-000000");
            Assert.Equal([LostLife], player.TakeTones());
            player.Wait(2);
        }

        Assert.True(player.Game.IsGameOver);
        player.Wait(60);
        Assert.Empty(player.TakeTones());
    }

    /// <summary>Own choice: the end after the 30th shot has the tone of the last life, after the dark time.</summary>
    [Theory]
    [InlineData("5", Miss)]
    [InlineData("50", Hit)]
    public void GameOverAfterThe30thShotSoundsLikeALostLife(string invaders, string lastShot)
    {
        var player = InRound1(invaders);
        for (var i = 0; i < 29; i++)
        {
            player.Press(Mg880Key.Add);
        }

        Assert.Equal(Enumerable.Repeat(Miss, 29), player.TakeTones());
        player.WaitUntilLit();
        if (lastShot == Hit)
        {
            player.Aim('5');
        }

        player.Press(Mg880Key.Add);
        player.Wait(0.099);
        Assert.Equal([lastShot], player.TakeTones());
        Assert.False(player.Game.IsGameOver);
        player.Wait(0.001);
        Assert.Equal([LostLife], player.TakeTones());
        Assert.True(player.Game.IsGameOver);
    }

    /// <summary>Own choice: a new game or AC during the dark time after the last shot; the tone of the score does not come later.</summary>
    [Theory]
    [InlineData(Mg880Key.Game, "1088 100% 0.03s")]
    [InlineData(Mg880Key.AllClear, "silence")]
    public void ToneOfTheScoreDoesNotComeAfterAnotherKey(Mg880Key key, string expected)
    {
        var player = InRound1("5");
        for (var i = 0; i < 30; i++)
        {
            player.Press(Mg880Key.Add);
        }

        player.TakeTones();
        player.Press(key);
        player.Wait(4);

        Assert.Equal([expected], player.TakeTones());
    }

    /// <summary>51 to 57 s: 13 changes of the sight without a tone. The other keys do nothing: own choice.</summary>
    [Fact]
    public void AimAndTheKeysWithoutEffectAreSilent()
    {
        var player = InRound1("5");
        foreach (var key in Enum.GetValues<Mg880Key>().Except([Mg880Key.Add, Mg880Key.AllClear]))
        {
            player.Press(key);
            player.Game.Release(key);
        }

        Assert.Empty(player.TakeTones());
    }

    /// <summary>Own choice: calculating in the position CAL is silent.</summary>
    [Fact]
    public void CalculatorIsSilent()
    {
        var player = new Player();
        foreach (var key in Enum.GetValues<Mg880Key>().Except([Mg880Key.Game, Mg880Key.AllClear]))
        {
            player.Press(key);
            player.Game.Release(key);
        }

        player.Press(Mg880Key.AllClear);
        player.Press(Mg880Key.Digit6, Mg880Key.Divide, Mg880Key.Digit0, Mg880Key.Equals, Mg880Key.Game);

        Assert.Equal("E      0.", player.Display);
        Assert.DoesNotContain(player.TakeTones(), tone => tone != "silence");
    }

    /// <summary>Own choice: AC and the switch end each tone at once.</summary>
    [Theory]
    [InlineData(null)]
    [InlineData(Mg880SwitchPosition.Melody)]
    [InlineData(Mg880SwitchPosition.Off)]
    public void AllClearAndTheSwitchEndATone(Mg880SwitchPosition? position)
    {
        var player = InRound1();
        player.WaitUntil(() => player.Display == "  000000");
        Assert.Equal([LostLife], player.TakeTones());
        if (position is { } p)
        {
            player.Game.MoveSwitch(p);
        }
        else
        {
            player.Press(Mg880Key.AllClear);
        }

        Assert.Equal(["silence"], player.TakeTones());
        player.Wait(60);
        Assert.Empty(player.TakeTones());
    }

    private static Player InRound1(string digits = "")
    {
        var player = Player.InRound1(digits);
        player.TakeTones();
        return player;
    }
}
