using System.Globalization;
using static Calcseum.CasioMg880.Mg880SwitchPosition;

namespace Calcseum.CasioMg880.Tests;

/// <summary>
/// The switch, the notes, and the song: REQ-15, REQ-16, and REQ-19. The sources are those of the section Melody mode of
/// mg880-behaviour.md, or "own choice".
/// </summary>
public class Mg880MelodyTests
{
    private const string Blip = "1088 100% 0.03s";
    private const string Zero = "       0.";
    private const string SongDisplay = "       ≡";

    /// <summary>In seconds. One pass of the song has 64 of them (video A, 12.33 to 33.4 s).</summary>
    private const double Beat = 0.273;

    private static readonly Mg880Key[] NoteKeys = [.. Enum.GetValues<Mg880Key>().Take(10), Mg880Key.DecimalPoint];

    /// <summary>REQ-15. Video A, 35.8 to 41 s; "." 0 and 9 are derived. The key goes up: video A.</summary>
    [Theory]
    [InlineData(Mg880Key.DecimalPoint, 420)]
    [InlineData(Mg880Key.Digit0, 472)]
    [InlineData(Mg880Key.Digit1, 500)]
    [InlineData(Mg880Key.Digit2, 564)]
    [InlineData(Mg880Key.Digit3, 632)]
    [InlineData(Mg880Key.Digit4, 672)]
    [InlineData(Mg880Key.Digit5, 752)]
    [InlineData(Mg880Key.Digit6, 840)]
    [InlineData(Mg880Key.Digit7, 944)]
    [InlineData(Mg880Key.Digit8, 1008)]
    [InlineData(Mg880Key.Digit9, 1128)]
    public void NoteFadesUntilItsKeyGoesUp(Mg880Key key, int frequency)
    {
        var player = InMelodyMode();
        player.Press(key);
        Assert.Equal([Note(frequency, "0.11")], player.TakeTones());

        player.Wait(60); // Own choice: it stays at 30 %.
        Assert.Empty(player.TakeTones());
        player.Game.Release(key);
        Assert.Equal(["silence"], player.TakeTones());
    }

    /// <summary>REQ-15. Video A, 38 to 42 s.</summary>
    [Fact]
    public void KeysPlayAScaleAndCalculate()
    {
        var player = InMelodyMode();
        for (var key = Mg880Key.Digit1; key <= Mg880Key.Digit8; key++)
        {
            player.Press(key);
            player.Game.Release(key);
        }

        int[] scale = [500, 564, 632, 672, 752, 840, 944, 1008];
        Assert.Equal(scale.SelectMany(frequency => new[] { Note(frequency, "0.11"), "silence" }), player.TakeTones());
        Assert.Equal("12345678.", player.Display);
    }

    /// <summary>REQ-15. Own choice.</summary>
    [Fact]
    public void SecondNoteKeyReplacesTheFirstNote()
    {
        var player = InMelodyMode();
        player.Press(Mg880Key.Digit1, Mg880Key.Digit3);
        Assert.Equal([Note(500, "0.11"), Note(632, "0.11")], player.TakeTones());

        player.Game.Release(Mg880Key.Digit3);
        Assert.Equal(["silence"], player.TakeTones());
        player.Game.Release(Mg880Key.Digit1);
        Assert.Empty(player.TakeTones());

        player.Press(Mg880Key.Digit1, Mg880Key.Digit3);
        player.TakeTones();
        player.Game.Release(Mg880Key.Digit1); // The first one goes up first: the second still sounds.
        Assert.Empty(player.TakeTones());
    }

    /// <summary>REQ-15. Collector page: a blip. Its pitch, its length, and that it ends a held note: own choice.</summary>
    [Fact]
    public void OtherKeysBlipAndCalculate()
    {
        foreach (var key in Enum.GetValues<Mg880Key>().Except([.. NoteKeys, Mg880Key.Game]))
        {
            var player = InMelodyMode();
            player.Press(Mg880Key.Digit5);
            player.TakeTones();
            player.Press(key);
            player.Game.Release(Mg880Key.Digit5);
            player.Game.Release(key);
            Assert.Equal([Blip], player.TakeTones());
        }

        var calculator = InMelodyMode();
        calculator.Press(Mg880Key.Digit2, Mg880Key.Add, Mg880Key.Digit3, Mg880Key.Equals);
        Assert.Equal("       5.", calculator.Display);
        calculator.Press(Mg880Key.AllClear);
        Assert.Equal(Zero, calculator.Display);
    }

    /// <summary>REQ-15, REQ-16. Own choice: only AC and OFF end the error.</summary>
    [Fact]
    public void WithAnErrorTheKeysOnlySound()
    {
        var player = InMelodyMode();
        player.Press(Mg880Key.Digit6, Mg880Key.Divide, Mg880Key.Digit0, Mg880Key.Equals);
        foreach (var key in Enum.GetValues<Mg880Key>().Except([Mg880Key.AllClear]))
        {
            player.TakeTones();
            player.Press(key);
            var tones = player.TakeTones();
            if (NoteKeys.Contains(key))
            {
                Assert.EndsWith("30% open", Assert.Single(tones));
            }
            else
            {
                Assert.Equal(key == Mg880Key.Game ? [] : [Blip], tones);
            }

            Assert.Equal("E      0.", player.Display);
        }

        player.Game.MoveSwitch(Calculator);
        Assert.Equal("E      0.", player.Display);
        player.Game.MoveSwitch(Melody);
        Assert.Equal("E      0.", player.Display);

        player.TakeTones();
        player.Press(Mg880Key.AllClear);
        Assert.Equal([Blip], player.TakeTones());
        Assert.Equal(Zero, player.Display);
    }

    /// <summary>
    /// REQ-16. Video A, 12.33 to 33.4 s: the notes with their beats. The number of the fading steps: video A. Each note
    /// begins with its beat, and the song begins again after 64 beats.
    /// </summary>
    [Fact]
    public void SongPlaysItsNotesAgainAndAgain()
    {
        const string song =
            "500 1,632 1,672 1,752 2,- 3,500 1,632 1,672 1,752 2,- 3,500 1,632 1,672 1,752 2,632 2,500 2,632 2,564 5,"
            + "632 1,632 1,564 1,500 4,632 2,752 2,752 1,672 5,632 1,672 1,752 2,632 2,500 2,564 2,500 5";
        var notes = song.Split(',').Select(note => note.Split(' ')).ToList();
        Assert.Equal(64, notes.Sum(note => int.Parse(note[1])));

        var player = InMelodyMode();
        player.Press(Mg880Key.Game);
        foreach (var note in notes.Concat(notes))
        {
            var beats = int.Parse(note[1]);
            var step = ((decimal)Beat * beats / 8).ToString("0.#######", CultureInfo.InvariantCulture);
            Assert.Equal([note[0] == "-" ? "silence" : Note(int.Parse(note[0]), step)], player.TakeTones());
            player.Wait(beats * Beat - 0.001);
            Assert.Empty(player.TakeTones());
            Assert.Equal(SongDisplay, player.Display);
            player.Wait(0.001);
        }
    }

    /// <summary>REQ-16. Own choice: MELODY clears the calculation and the constant, and the memory stays.</summary>
    [Fact]
    public void SongClearsTheCalculationAndKeepsTheMemory()
    {
        var player = InMelodyMode();
        player.Press(Mg880Key.Digit5, Mg880Key.MemoryAdd, Mg880Key.Digit2, Mg880Key.Add, Mg880Key.Add);
        Assert.True(player.Game.HasConstant);

        player.Press(Mg880Key.Game);
        Assert.False(player.Game.HasConstant);
        Assert.True(player.Game.HasMemory);

        player.Press(Mg880Key.Game);
        Assert.Equal(Zero, player.Display);
        player.Press(Mg880Key.Digit3, Mg880Key.Equals);
        Assert.Equal("       3.", player.Display);
        player.Press(Mg880Key.MemoryRecall);
        Assert.Equal("       5.", player.Display);
    }

    /// <summary>REQ-16. Own choice: MELODY and AC stop the song without a blip.</summary>
    [Theory]
    [InlineData(Mg880Key.Game, true)]
    [InlineData(Mg880Key.AllClear, false)]
    public void MelodyAndAllClearStopTheSong(Mg880Key key, bool keepsMemory)
    {
        var player = InSong();
        player.Press(key);

        AssertStopped(player, Zero);
        Assert.Equal(keepsMemory, player.Game.HasMemory);
    }

    /// <summary>REQ-16, REQ-19. Own choice.</summary>
    [Theory]
    [InlineData(Calculator, Zero)]
    [InlineData(Off, "        ")]
    public void SwitchStopsTheSong(Mg880SwitchPosition position, string display)
    {
        var player = InSong();
        player.Game.MoveSwitch(position);

        AssertStopped(player, display);
        player.Game.MoveSwitch(Melody);
        Assert.Equal(Zero, player.Display);
    }

    /// <summary>REQ-16. Own choice.</summary>
    [Fact]
    public void NoteKeyStopsTheSongAndPlays()
    {
        foreach (var key in NoteKeys)
        {
            var player = InSong();
            player.Press(key);
            Assert.EndsWith("30% open", Assert.Single(player.TakeTones()));
            Assert.Equal(key == Mg880Key.DecimalPoint ? Zero : $"       {(int)key}.", player.Display);
            player.Wait(20);
            Assert.Empty(player.TakeTones());
            player.Game.Release(key);
            Assert.Equal(["silence"], player.TakeTones());
        }
    }

    /// <summary>REQ-16. Own choice.</summary>
    [Fact]
    public void OtherKeysDoNothingInTheSong()
    {
        var player = InSong();
        foreach (var key in Enum.GetValues<Mg880Key>().Except([.. NoteKeys, Mg880Key.Game, Mg880Key.AllClear]))
        {
            player.Press(key);
            player.Game.Release(key);
        }

        Assert.Empty(player.TakeTones());
        Assert.Equal(SongDisplay, player.Display);
        player.Press(Mg880Key.Game);
        Assert.Equal(Zero, player.Display);
        Assert.True(player.Game.HasMemory);
    }

    /// <summary>REQ-16. Own choice: a held note ends with the start of the song, and its key does not end the song.</summary>
    [Fact]
    public void KeyThatWasHeldDoesNotEndTheSong()
    {
        var player = InMelodyMode();
        player.Press(Mg880Key.Digit6, Mg880Key.Game);
        player.TakeTones();
        player.Game.Release(Mg880Key.Digit6);

        Assert.Empty(player.TakeTones());
        Assert.Equal(SongDisplay, player.Display);
    }

    /// <summary>REQ-17. Own choice: "sound on" lets the song be heard from its current beat.</summary>
    [Fact]
    public void RestOfTheCurrentNoteIsKnown()
    {
        var player = InMelodyMode();
        Assert.Equal("silence", Player.Describe(player.Game.SongTone));
        player.Press(Mg880Key.Game);
        player.Wait(3 * Beat); // Sol, two beats: eight volumes of 0.06825 s.
        Assert.Equal(Note(752, "0.06825"), Player.Describe(player.Game.SongTone));

        player.Wait(0.4); // 0.4 s are 5.86 of them.
        Assert.Equal("752 50% 0.0095s, 752 40% 0.06825s, 752 30% open", Player.Describe(player.Game.SongTone));
        player.Wait(0.14);
        Assert.Equal("752 30% open", Player.Describe(player.Game.SongTone));

        player.Wait(0.1); // The rest after it.
        Assert.Equal("silence", Player.Describe(player.Game.SongTone));
        player.Press(Mg880Key.Game);
        Assert.Equal("silence", Player.Describe(player.Game.SongTone));
    }

    /// <summary>INV-3: the length of the parts of the time does not matter.</summary>
    [Fact]
    public void OneLongTimeEqualsManyShortOnes()
    {
        var one = InSong();
        var many = InSong();
        one.Wait(20);
        for (var i = 0; i < 20_000; i++)
        {
            many.Wait(0.001);
        }

        Assert.Equal(many.TakeTones(), one.TakeTones());
        Assert.Equal(Player.Describe(many.Game.SongTone), Player.Describe(one.Game.SongTone));
    }

    /// <summary>REQ-19. Collector page: the memory is lost. The rest: own choice.</summary>
    [Fact]
    public void OffIsDarkAndClearsEverythingButTheHighScore()
    {
        var player = new Player(highScore: 220);
        Assert.Equal(Calculator, player.Game.SwitchPosition);
        player.Press(Mg880Key.Digit5, Mg880Key.MemoryAdd, Mg880Key.Digit2, Mg880Key.Add, Mg880Key.Add);

        player.Game.MoveSwitch(Off);
        player.TakeTones();
        foreach (var key in Enum.GetValues<Mg880Key>())
        {
            player.Press(key);
            player.Game.Release(key);
            player.Wait(1);
            Assert.Equal("        ", player.Display);
            Assert.False(player.Game.HasMemory || player.Game.HasConstant || player.Game.IsGameOver);
        }

        Assert.Empty(player.TakeTones());
        player.Game.MoveSwitch(Melody);
        Assert.Equal(Zero, player.Display);
        player.Game.MoveSwitch(Calculator);
        player.Press(Mg880Key.MemoryRecall);
        Assert.Equal(Zero, player.Display);
        player.Press(Mg880Key.Game);
        Assert.Equal("  000220", player.Display);
    }

    /// <summary>REQ-19. Own choice.</summary>
    [Fact]
    public void OffEndsAnError()
    {
        var player = new Player();
        player.Press(Mg880Key.Digit6, Mg880Key.Divide, Mg880Key.Digit0, Mg880Key.Equals);
        player.Game.MoveSwitch(Off);
        player.Game.MoveSwitch(Calculator);

        Assert.Equal(Zero, player.Display);
        player.Press(Mg880Key.Digit4);
        Assert.Equal("       4.", player.Display);
    }

    /// <summary>REQ-19. Video A, 42 to 46 s: the number stays. The rest of the calculation and the other direction: own choice.</summary>
    [Theory]
    [InlineData(Melody, Calculator)]
    [InlineData(Calculator, Melody)]
    public void CalculationOutlivesTheSwitch(Mg880SwitchPosition before, Mg880SwitchPosition after)
    {
        var player = new Player();
        player.Game.MoveSwitch(before);
        player.Press(Mg880Key.Digit7, Mg880Key.MemoryAdd, Mg880Key.Digit2, Mg880Key.Add);
        player.Game.MoveSwitch(after);
        Assert.Equal("       2.", player.Display);
        player.Press(Mg880Key.Digit3, Mg880Key.Equals);
        Assert.Equal("       5.", player.Display);
        player.Press(Mg880Key.MemoryRecall);
        Assert.Equal("       7.", player.Display);
    }

    /// <summary>REQ-19. Own choice: the same position changes nothing, also not a running tone.</summary>
    [Fact]
    public void SamePositionChangesNothing()
    {
        var player = InSong();
        player.Game.MoveSwitch(Melody);

        Assert.Empty(player.TakeTones());
        Assert.Equal(SongDisplay, player.Display);
    }

    /// <summary>REQ-19. Own choice. The first shot brings 60 points, which would be a new high score.</summary>
    [Theory]
    [InlineData(Melody, Zero)]
    [InlineData(Off, "        ")]
    public void SwitchEndsAGameWithoutANewHighScore(Mg880SwitchPosition position, string display)
    {
        var player = Player.InRound1();
        player.Press(Mg880Key.Add);
        player.Game.MoveSwitch(position);
        Assert.Equal(display, player.Display);
        player.Wait(60);
        Assert.Equal(display, player.Display);

        player.Game.MoveSwitch(Calculator);
        Assert.Equal(Zero, player.Display);
        Assert.Equal(0, player.Game.HighScore);
    }

    /// <summary>REQ-19. Own choice: also from <c>GAME OVER</c>, where the high score is already set.</summary>
    [Fact]
    public void SwitchLeavesGameOver()
    {
        var player = Player.InRound1("0");
        player.Press(Enumerable.Repeat(Mg880Key.Add, 30).ToArray());
        player.WaitUntilLit();
        Assert.True(player.Game.IsGameOver);
        player.Game.MoveSwitch(Melody);

        Assert.False(player.Game.IsGameOver);
        Assert.Equal(Zero, player.Display);
        Assert.Equal(60, player.Game.HighScore);
    }

    /// <summary>REQ-19, correction. Collector page: the start of the game clears the memory.</summary>
    [Fact]
    public void GameClearsTheMemory()
    {
        var player = new Player();
        player.Press(Mg880Key.Digit5, Mg880Key.MemoryAdd);
        Assert.True(player.Game.HasMemory);
        player.Press(Mg880Key.Game);
        Assert.False(player.Game.HasMemory);

        player.Game.MoveSwitch(Melody);
        player.Press(Mg880Key.MemoryRecall);
        Assert.Equal(Zero, player.Display);
    }

    /// <summary>A note as <see cref="Player.Describe"/> writes it: from 100 % down to 30 %.</summary>
    private static string Note(int frequency, string step) =>
        string.Concat(Enumerable.Range(0, 7).Select(i => $"{frequency} {100 - 10 * i}% {step}s, ")) + $"{frequency} 30% open";

    private static Player InMelodyMode()
    {
        var player = new Player();
        player.Game.MoveSwitch(Melody);
        player.TakeTones();
        return player;
    }

    /// <summary>The memory holds 5, and the first note sounds.</summary>
    private static Player InSong()
    {
        var player = InMelodyMode();
        player.Press(Mg880Key.Digit5, Mg880Key.MemoryAdd, Mg880Key.Game);
        player.Wait(0.1);
        player.TakeTones();
        return player;
    }

    private static void AssertStopped(Player player, string display)
    {
        Assert.Equal(["silence"], player.TakeTones());
        Assert.Equal(display, player.Display);
        player.Wait(20);
        Assert.Empty(player.TakeTones());
        Assert.Equal(display, player.Display);
    }
}
