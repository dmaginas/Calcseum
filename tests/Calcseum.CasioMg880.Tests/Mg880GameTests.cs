namespace Calcseum.CasioMg880.Tests;

/// <summary>
/// Each test names its source as mg880-behaviour.md does: "Video A, B, C" with the second, "SL-880" for the manual of
/// the successor, or "own choice" for a case that no source decides. The invaders that a source does not show are invented.
/// </summary>
public class Mg880GameTests
{
    /// <summary>One step of round 1: video B, 7 to 13 s.</summary>
    private const double Step = 1.18;

    private static readonly Mg880Key[] GameKeys =
        [Mg880Key.Game, Mg880Key.AllClear, Mg880Key.DecimalPoint, Mg880Key.Add];

    /// <summary>REQ-05. Video A, 47 to 50 s; SL-880. The places of the high score and of 16-30: own choice.</summary>
    [Fact]
    public void GameStartsWithTheHighScoreAndTheNumbersOfTheRound()
    {
        var player = new Player("2", highScore: 220);
        Assert.Equal("       0.", player.Display);

        player.Press(Mg880Key.Game);
        Assert.Equal("  000220", player.Display);
        player.Wait(1.99);
        Assert.Equal("  000220", player.Display);
        player.Wait(0.01);
        Assert.Equal("   16-30", player.Display);
        player.Wait(1.99);
        Assert.Equal("   16-30", player.Display);
        player.Wait(0.01);
        Assert.Equal("0≡     2", player.Display);
    }

    /// <summary>REQ-06. Video B, 7 to 13 s.</summary>
    [Fact]
    public void InvadersAdvanceWithEachStep()
    {
        var player = Player.InRound1("296229");

        string[] fields = ["     2", "    29", "   296", "  2962", " 29622", "296229"];
        for (var i = 0; i < fields.Length; i++)
        {
            Assert.Equal("0≡" + fields[i], player.Display);
            player.Wait(Step - 0.01);
            Assert.Equal("0≡" + fields[i], player.Display);
            player.Wait(0.01);
        }

        Assert.Equal("  000000", player.Display); // The field was full.
    }

    /// <summary>REQ-06. Video A, 73 to 77 s: after the 16th invader. The digits are invented.</summary>
    [Fact]
    public void EmptyPlacesFollowTheLastInvader()
    {
        var player = Player.InRound1("0000 0000 0000 0123");
        for (var i = 0; i < 12; i++)
        {
            player.HitAt('0', 1);
        }

        player.WaitFor('3', 1);
        Assert.Equal("  0123", player.Display[2..]);
        player.Wait(Step);
        Assert.Equal(" 0123 ", player.Display[2..]);
        player.HitAt('2', 3); // Those on the left of the gap move right.
        Assert.Equal("  013 ", player.Display[2..]);
        player.Wait(Step);
        Assert.Equal(" 013  ", player.Display[2..]);
        Assert.Equal(16, player.DigitCount);
    }

    /// <summary>REQ-07. SL-880.</summary>
    [Fact]
    public void AimCountsTheSightUp()
    {
        var player = Player.InRound1();
        var sights = "";
        for (var i = 0; i < 11; i++)
        {
            player.Press(Mg880Key.DecimalPoint);
            sights += player.Display[0];
        }

        Assert.Equal("123456789n0", sights);
    }

    /// <summary>REQ-07. Video C, 358 s; video A, 61 and 72 s.</summary>
    [Fact]
    public void FireHitsTheLeftOneOfEqualInvaders()
    {
        var player = Player.InRound1("05041");
        player.WaitFor('1', 1);
        Assert.Equal("0≡ 05041", player.Display);

        player.Press(Mg880Key.Add);
        player.WaitUntilLit();

        Assert.Equal("0≡  5041", player.Display);
    }

    /// <summary>REQ-07. SL-880: 30 shots in a round, and each counts.</summary>
    [Fact]
    public void ShotWithoutAnEqualInvaderChangesOnlyTheNumberOfShots()
    {
        var player = Player.InRound1("5");
        for (var i = 0; i < 29; i++)
        {
            player.Press(Mg880Key.Add);
            player.WaitUntilLit();
            Assert.Equal("0≡     5", player.Display);
        }

        player.Press(Mg880Key.Add);
        player.WaitUntilLit();
        Assert.Equal("1-000000", player.Display);
        Assert.True(player.Game.IsGameOver);
    }

    /// <summary>REQ-07. Video A, 58 s. That the time of the step stands still: own choice.</summary>
    [Fact]
    public void DisplayIsDarkAfterAHitAndTheStepWaits()
    {
        var player = Player.InRound1("05");
        player.Wait(1);
        player.Press(Mg880Key.Add);
        AssertDarkFor(player, 0.1, "0≡      ");

        player.Wait(Step - 1 - 0.01);
        Assert.Equal("0≡      ", player.Display);
        player.Wait(0.01);
        Assert.Equal("0≡     5", player.Display);
    }

    /// <summary>REQ-14, correction. Video A, 54.3 and 91.7 s. That the time of the step stands still: own choice.</summary>
    [Fact]
    public void DisplayIsDarkAfterAMissAndTheStepWaits()
    {
        var player = Player.InRound1("55");
        player.Wait(1);
        player.Press(Mg880Key.Add);
        AssertDarkFor(player, 0.1, "0≡     5");

        player.Wait(Step - 1 - 0.01);
        Assert.Equal("0≡     5", player.Display);
        player.Wait(0.01);
        Assert.Equal("0≡    55", player.Display);
    }

    /// <summary>REQ-14, correction. Own choice: a miss does not shorten the 0.5 s after a UFO.</summary>
    [Fact]
    public void MissDoesNotShortenTheDarkTimeAfterAUfo()
    {
        var player = Player.InRound1("73");
        player.HitAt('7', 1);
        player.HitAt('3', 1);
        player.WaitFor('n', 1);
        player.Aim('n');
        player.Press(Mg880Key.Add);
        player.Wait(0.1);
        player.Press(Mg880Key.Add);
        AssertDarkFor(player, 0.4, "n≡      ");
    }

    /// <summary>REQ-07, REQ-08, REQ-09. Video A, 93 s; SL-880: 300 points more.</summary>
    [Fact]
    public void UfoDarkensTheDisplayLongerAndBrings300PointsMore()
    {
        var player = Player.InRound1("73");
        player.HitAt('7', 1);
        player.HitAt('3', 1);
        player.WaitFor('n', 1);
        player.Aim('n');
        player.Press(Mg880Key.Add);
        AssertDarkFor(player, 0.5, "n≡      ");

        Assert.Equal(60 + 60 + 360, FindScore(player));
    }

    /// <summary>REQ-08. SL-880.</summary>
    [Theory]
    [InlineData(1, 60)]
    [InlineData(2, 50)]
    [InlineData(3, 40)]
    [InlineData(4, 30)]
    [InlineData(5, 20)]
    [InlineData(6, 10)]
    public void PlaceGivesThePointsInStage1(int place, int points)
    {
        var player = Player.InRound1("7111111");
        player.HitAt('7', place);

        Assert.Equal(points, FindScore(player));
    }

    /// <summary>REQ-08, REQ-12. SL-880.</summary>
    [Theory]
    [InlineData(2, 100)]
    [InlineData(3, 80)]
    [InlineData(4, 60)]
    [InlineData(5, 40)]
    [InlineData(6, 20)]
    public void PlaceGivesThePointsInStage2(int place, int points)
    {
        var player = Player.InRound1(new string('0', 9 * 16) + "7111111");
        ClearRounds(player, 9);
        Assert.Equal("0≡    7 ", player.Display);
        player.HitAt('7', place);

        Assert.Equal(9 * 16 * 60 + points, FindScore(player));
    }

    /// <summary>REQ-08. Own choice: the step comes first, so the hit brings the points of the next place.</summary>
    [Fact]
    public void StepThatIsDueComesBeforeTheShot()
    {
        var early = Player.InRound1("01");
        early.Wait(Step - 0.001);
        early.Press(Mg880Key.Add);
        Assert.Equal(60, FindScore(early));

        var due = Player.InRound1("01");
        due.Wait(Step);
        due.Press(Mg880Key.Add);
        Assert.Equal(50, FindScore(due));
    }

    /// <summary>
    /// REQ-08, REQ-09, REQ-10, REQ-11. Video B, round 1: the first six invaders, and the five hits with their places.
    /// The other invaders are invented so that these hits are possible.
    /// </summary>
    [Fact]
    public void ReplayOfVideoB()
    {
        var player = Player.InRound1("296229 4119115191 3111111111111111");
        player.WaitUntil(() => player.Display == "0=     4");
        player.HitAt('4', 3);
        player.HitAt('9', 3);
        player.HitAt('5', 2);
        player.HitAt('9', 1);
        player.WaitUntil(() => player.Display == "  000190");
        player.HitAt('3', 4);
        Assert.Equal("3-   111", player.Display);
        player.WaitFor('n', 1);
        Assert.Equal("3-  111n", player.Display); // 4 + 9 + 5 + 9 + 3 = 30

        player.WaitUntil(() => player.Game.IsGameOver);
        Assert.Equal("1-000220", player.Display);
        Assert.Equal(220, player.Game.HighScore);
    }

    /// <summary>
    /// REQ-08, REQ-09, REQ-12. Video A, round 2: the invaders, the hits 5 7 8 before the UFO, and the points. The places
    /// and the order of the later hits are not known; these are invented so that they give the same points. So is
    /// round 1, which only brings the 600 points from before.
    /// </summary>
    [Fact]
    public void ReplayOfRound2OfVideoA()
    {
        var player = Player.InRound1(new string('0', 16) + "754826 510589048");
        foreach (var place in new[] { 4, 4, 4, 4, 4, 4, 4, 3, 3, 3, 3, 3, 3, 3, 2, 1 })
        {
            player.HitAt('0', place);
        }

        Assert.Equal("1-000600", player.Display);

        player.HitAt('5', 1);
        player.HitAt('7', 5);
        player.HitAt('8', 3);
        player.HitAt('4', 3);
        Assert.DoesNotContain('n', player.Display);
        player.WaitFor('n', 1);
        Assert.Equal(16 + 6, player.DigitCount); // The UFO is the seventh invader: 5 + 7 + 8 = 20.
        foreach (var (invader, place) in new[]
                 {
                     ('2', 4), ('n', 3), ('6', 3), ('0', 1), ('5', 3), ('1', 6), ('5', 6),
                     ('8', 5), ('9', 6), ('8', 4), ('4', 5), ('0', 5),
                 })
        {
            player.HitAt(invader, place);
        }

        Assert.Equal("2-001390", player.Display);
        Assert.Equal(16 + 15, player.DigitCount); // One of the 16 invaders was a UFO.
    }

    /// <summary>REQ-09. SL-880 names the sums 10, 20, 30.</summary>
    [Fact]
    public void SumOfZeroBringsNoUfo()
    {
        var player = Player.InRound1();
        player.ClearRoundOfZeros();

        Assert.Equal("1-000960", player.Display);
        Assert.Equal(16, player.DigitCount);
    }

    /// <summary>REQ-09. Own choice: a zero does not change the sum, so it brings no second UFO.</summary>
    [Fact]
    public void ZeroAfterAMultipleOf10BringsNoUfo()
    {
        var player = Player.InRound1("5501");
        player.HitAt('5', 1);
        player.HitAt('5', 1);
        player.HitAt('n', 1);
        player.HitAt('0', 1);
        player.Wait(Step);

        Assert.Equal('1', player.Display[^1]);
    }

    /// <summary>REQ-09. Own choice: the UFO comes although one more hit changes the sum before the next step.</summary>
    [Fact]
    public void UfoStillComesAfterAnotherQuickHit()
    {
        var player = Player.InRound1("553");
        player.WaitFor('3', 1);
        player.HitAt('5', 3);
        player.HitAt('5', 2);
        player.HitAt('3', 1);
        player.Wait(Step);

        Assert.Equal('n', player.Display[^1]);
    }

    /// <summary>REQ-09. mg880-behaviour.md, Game: none comes after the 16th invader. The digits are invented.</summary>
    [Fact]
    public void NoUfoComesAfterThe16thInvader()
    {
        var player = Player.InRound1(new string('0', 14) + "46");
        for (var i = 0; i < 14; i++)
        {
            player.HitAt('0', 1);
        }

        player.WaitFor('6', 1);
        player.HitAt('4', 2);
        player.HitAt('6', 1);

        Assert.Equal($"1-{14 * 60 + 50 + 60:000000}", player.Display);
        player.Wait(2);
        Assert.Equal("0≡     0", player.Display); // Round 2.
    }

    /// <summary>REQ-09, REQ-10. Own choice: the UFO is due after the 16th invader, and a lost life brings more invaders.</summary>
    [Fact]
    public void UfoThatIsDueComesAfterALostLife()
    {
        var player = Player.InRound1(new string('0', 13) + "551");
        for (var i = 0; i < 13; i++)
        {
            player.HitAt('0', 1);
        }

        player.WaitFor('1', 1);
        player.HitAt('5', 3);
        player.HitAt('5', 2);
        player.WaitUntil(() => player.Display == "0=      ");
        player.Wait(Step);

        Assert.Equal("0=     n", player.Display);
    }

    /// <summary>
    /// REQ-10. Video A, 112 to 132 s: 1 hit, a lost life, and 15 invaders after it; the sum goes on. The digits are
    /// invented. That the score stands without the round, and that the first invader comes after one step: own choice.
    /// </summary>
    [Fact]
    public void LostLifeEmptiesTheFieldAndKeepsTheSum()
    {
        var player = Player.InRound1("3111111 7" + new string('2', 14));
        player.HitAt('3', 1);
        player.WaitFor('1', 6);
        Assert.Equal("3≡111111", player.Display);
        player.WaitUntil(() => player.Display == "  000060");
        player.Wait(1.98);
        Assert.Equal("  000060", player.Display);
        player.Wait(0.02);
        Assert.Equal("0=      ", player.Display);
        player.Wait(Step);
        Assert.Equal("0=     7", player.Display);
        player.HitAt('7', 1); // 3 + 7 = 10
        player.HitAt('n', 1);

        // 16 less the hits: 13 more invaders, all of them hit for 60 points.
        for (var i = 0; i < 13; i++)
        {
            player.HitAt('2', 1);
        }

        Assert.StartsWith("1-", player.Display);
        Assert.False(player.Game.IsGameOver);
    }

    /// <summary>REQ-10. SL-880: 30 shots in a round. Video B: the bars of the lives.</summary>
    [Fact]
    public void LostLifeKeepsTheNumberOfShots()
    {
        var player = Player.InRound1("5");
        Fire(player, 20);
        player.Aim('9');
        player.WaitUntil(() => player.Display.StartsWith("0= ", StringComparison.Ordinal));
        player.Aim('9');
        Fire(player, 9);
        Assert.False(player.Game.IsGameOver);
        Fire(player, 1);
        Assert.True(player.Game.IsGameOver);
    }

    /// <summary>REQ-11. Video B: three bars, two, one, and the end.</summary>
    [Fact]
    public void GameEndsWithTheThirdLife()
    {
        var player = Player.InRound1();
        var lives = "";
        while (!player.Game.IsGameOver)
        {
            if (player.Display[0] == '0' && !lives.EndsWith(player.Display[1]))
            {
                lives += player.Display[1];
            }

            player.Wait(0.1);
        }

        Assert.Equal("≡=-", lives);
        Assert.Equal("1-000000", player.Display);
        player.Wait(600);
        Assert.Equal("1-000000", player.Display);
        Assert.True(player.Game.IsGameOver);
    }

    /// <summary>REQ-11. Video C, 315 s: AC. SL-880: a new game.</summary>
    [Fact]
    public void GameOverStaysUntilGameOrAllClear()
    {
        var player = Player.InRound1("55");
        Fire(player, 30);
        foreach (var key in Enum.GetValues<Mg880Key>().Except([Mg880Key.Game, Mg880Key.AllClear]))
        {
            player.Press(key);
            Assert.True(player.Game.IsGameOver);
            Assert.Equal("1-000000", player.Display);
        }

        player.Press(Mg880Key.AllClear);
        Assert.False(player.Game.IsGameOver);
        Assert.Equal("       0.", player.Display);

        player.StartGame();
        Fire(player, 30);
        Assert.True(player.Game.IsGameOver);
        player.Press(Mg880Key.Game);
        Assert.False(player.Game.IsGameOver);
        Assert.Equal("  000000", player.Display);
    }

    /// <summary>REQ-11, REQ-07. Own choice: the display is dark after the last hit too, and then the end appears.</summary>
    [Fact]
    public void HitWithThe30thShotCountsBeforeTheGameIsOver()
    {
        var player = Player.InRound1("50");
        Fire(player, 29);
        player.Aim('5');
        player.Press(Mg880Key.Add);
        Assert.False(player.Game.IsGameOver);
        AssertDarkFor(player, 0.1, "1-000060");

        Assert.True(player.Game.IsGameOver);
        Assert.Equal(60, player.Game.HighScore);
    }

    /// <summary>REQ-12. Video A, 140 s: three lives again; SL-880: 16 invaders and 30 shots.</summary>
    [Fact]
    public void ClearedRoundIsFollowedByTheNextOne()
    {
        var player = Player.InRound1("111111");
        player.WaitUntil(() => player.Display == "0=     0");
        player.Press(Mg880Key.Add);
        player.WaitUntilLit();
        for (var i = 0; i < 15; i++)
        {
            player.HitAt('0', 1);
        }

        Assert.Equal("1-000960", player.Display);
        player.Wait(1.99);
        Assert.Equal("1-000960", player.Display);
        player.Wait(0.01);
        Assert.Equal("0≡     0", player.Display);
        var before = player.DigitCount;
        player.Aim('9');
        Fire(player, 14);
        player.ClearRoundOfZeros(); // With the 30th shot: the round is cleared, and the game goes on. Own choice.
        Assert.Equal("2-001920", player.Display);
        Assert.False(player.Game.IsGameOver);
        Assert.Equal(15, player.DigitCount - before);
        player.Wait(2);
        Assert.Equal("0≡     0", player.Display);
    }

    /// <summary>
    /// REQ-12. mg880-behaviour.md, Speed: round 1 from video B, 5 and 8 from video C, the others derived; stage 2 has
    /// the same speeds, own choice. SL-880: the order of the stages, and the empty place in stage 2.
    /// </summary>
    [Fact]
    public void RoundsBecomeFasterAndTheStagesFollowEachOther()
    {
        double[] seconds = [1.18, 1.076, 0.972, 0.868, 0.764, 0.66, 0.556, 0.452, 0.348];
        var player = Player.InRound1();
        for (var i = 0; i < 27; i++)
        {
            var isStage2 = i / 9 == 1;
            var (first, second) = isStage2 ? ("0≡    0 ", "0≡   00 ") : ("0≡     0", "0≡    00");
            Assert.Equal(first, player.Display);
            player.Wait(seconds[i % 9] - 0.001);
            Assert.Equal(first, player.Display);
            player.Wait(0.001);
            Assert.Equal(second, player.Display);
            player.HitAt('0', isStage2 ? 3 : 2);

            for (var hit = 1; hit < 16; hit++)
            {
                player.HitAt('0', isStage2 ? 2 : 1);
            }

            Assert.StartsWith($"{i % 9 + 1}-", player.Display);
            player.Wait(2);
        }
    }

    /// <summary>REQ-06, REQ-12. SL-880: five places in stage 2.</summary>
    [Fact]
    public void FieldOfStage2IsFullWithFiveInvaders()
    {
        var player = Player.InRound1(new string('0', 9 * 16) + "12345");
        ClearRounds(player, 9);
        player.WaitFor('5', 2);
        Assert.Equal("0≡12345 ", player.Display);
        player.Wait(Step);

        Assert.Equal("  008640", player.Display);
    }

    /// <summary>REQ-13. SL-880: a higher score replaces the high score.</summary>
    [Theory]
    [InlineData(59, 60)]
    [InlineData(60, 60)]
    [InlineData(61, 61)]
    public void OnlyAHigherScoreIsANewHighScore(int before, int after)
    {
        var player = Player.InRound1("05", before);
        player.Press(Mg880Key.Add);
        Fire(player, 28);
        Assert.Equal(before, player.Game.HighScore);
        Fire(player, 1);

        Assert.Equal(after, player.Game.HighScore);
        player.Press(Mg880Key.Game);
        Assert.Equal($"  {after:000000}", player.Display);
    }

    /// <summary>REQ-13. Own choice.</summary>
    [Fact]
    public void AllClearDuringAGameSetsNoHighScore()
    {
        var player = Player.InRound1("0");
        player.Press(Mg880Key.Add);
        player.Press(Mg880Key.AllClear);

        Assert.Equal("       0.", player.Display);
        Assert.Equal(0, player.Game.HighScore);
        player.Wait(60);
        Assert.Equal("       0.", player.Display);
    }

    /// <summary>Own choice.</summary>
    [Fact]
    public void GameKeyDoesNothingDuringAGame()
    {
        var player = new Player("5", highScore: 7);
        player.Press(Mg880Key.Game);
        player.Wait(1);
        player.Press(Mg880Key.Game);
        player.Wait(1);
        Assert.Equal("   16-30", player.Display);
        player.Press(Mg880Key.Game);
        player.Wait(2);
        player.Press(Mg880Key.Game);
        Assert.Equal("0≡     5", player.Display);
    }

    /// <summary>Own choice: AIM and FIRE do nothing while a score or 16-30 is shown.</summary>
    [Fact]
    public void AimAndFireDoNothingWhileAScoreIsShown()
    {
        var player = new Player("5");
        player.Press(Mg880Key.Game);
        AimAndFire(); // The high score.
        player.Wait(2);
        AimAndFire(); // 16-30
        player.Wait(2);
        Assert.Equal("0≡     5", player.Display);
        player.WaitUntil(() => player.Display == "  000000");
        AimAndFire(); // The score after a lost life.
        player.WaitUntil(() => player.Display == "0=      ");
        Fire(player, 29); // The field is empty, so each shot misses.
        Assert.False(player.Game.IsGameOver);
        Fire(player, 1);
        Assert.True(player.Game.IsGameOver);

        void AimAndFire()
        {
            var display = player.Display;
            Fire(player, 30);
            player.Press(Mg880Key.DecimalPoint);
            Assert.Equal(display, player.Display);
        }
    }

    /// <summary>Own choice: the calculator keys do nothing during a game.</summary>
    [Fact]
    public void OtherKeysDoNothing()
    {
        var player = Player.InRound1("5");
        foreach (var key in Enum.GetValues<Mg880Key>().Except(GameKeys))
        {
            player.Press(key);
            Assert.Equal("0≡     5", player.Display);
        }
    }

    /// <summary>Own choice: the display has 6 digits for the score. Stage 2 brings up to 1600 points in a round.</summary>
    [Fact]
    public void ScoreStopsAtSixDigits()
    {
        var player = Player.InRound1();

        // 18 rounds bring 9 × 960 + 9 × 1600 = 23040 points, so 44 times are more than a million.
        ClearRounds(player, 44 * 18);
        player.ClearRoundOfZeros();

        Assert.Equal("1-999999", player.Display);
    }

    /// <summary>INV-3: the length of the parts of the time does not matter.</summary>
    [Fact]
    public void OneLongTimeEqualsManyShortOnes()
    {
        var one = new Player("123456789");
        var many = new Player("123456789");
        one.Press(Mg880Key.Game);
        many.Press(Mg880Key.Game);
        one.Wait(20);
        for (var i = 0; i < 20_000; i++)
        {
            many.Wait(0.001);
        }

        Assert.Equal(many.Display, one.Display);
        Assert.Equal('=', one.Display[1]);
    }

    private static void AssertDarkFor(Player player, double seconds, string after)
    {
        Assert.Equal("        ", player.Display);
        player.Wait(seconds - 0.001);
        Assert.Equal("        ", player.Display);
        player.Wait(0.001);
        Assert.Equal(after, player.Display);
    }

    /// <summary>Fires without a pause, then waits until the dark time of the last shot is over.</summary>
    private static void Fire(Player player, int shots)
    {
        for (var i = 0; i < shots; i++)
        {
            player.Press(Mg880Key.Add);
        }

        player.WaitUntilLit();
    }

    private static void ClearRounds(Player player, int rounds)
    {
        for (var i = 0; i < rounds; i++)
        {
            player.ClearRoundOfZeros();
            player.Wait(2);
        }
    }

    /// <summary>The display shows the score only between the rounds, so the player loses a life for it.</summary>
    private static int FindScore(Player player)
    {
        player.WaitUntil(() => player.Display.StartsWith("  ", StringComparison.Ordinal) && player.Display[2] != ' ');
        return int.Parse(player.Display);
    }
}
