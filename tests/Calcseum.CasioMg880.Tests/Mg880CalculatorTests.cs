namespace Calcseum.CasioMg880.Tests;

/// <summary>
/// Each case names its source as mg880-behaviour.md does: "SL-880", "H-1", or "CQ-1" with the page, or "own choice" for
/// a case that no source decides. The numbers of a rule without an example are invented.
/// </summary>
public class Mg880CalculatorTests
{
    /// <summary>REQ-02. The rows of the table in the section Calculator.</summary>
    [Theory]
    [InlineData("SL-880", "4-6=[-2.]")]
    [InlineData("SL-880", "1+2÷3×4-5.5=[-1.5]")]
    [InlineData("CQ-1 p. 14", "12+3-45.6×89÷7=[-389.0571]")]
    [InlineData("SL-880", "2+3C4=[6.]")]
    [InlineData("SL-880", "2+-7=[-5.]")]
    [InlineData("SL-880", "23++12=[35.:K]45=[68.:K]")]
    [InlineData("SL-880", "5--7=[2.:K]2=[-3.:K]")]
    [InlineData("SL-880", "12××2=[24.:K]4=[48.:K]")]
    [InlineData("SL-880", "9÷÷45=[5.:K]72=[8.:K]")]
    [InlineData("CQ-1 p. 15", "3.3××23=[75.9:K]116=[382.8:K]")]
    [InlineData("CQ-1 p. 15", "12÷÷963=[80.25:K]2580=[215.:K]")]
    [InlineData("SL-880", "200×5%[10.]")]
    [InlineData("SL-880", "100×5%[5.]+[105.]")]
    [InlineData("SL-880", "500×20%[100.]-[400.]")]
    [InlineData("SL-880", "30÷60%[50.]")]
    [InlineData("SL-880", "12-10%[20.]")]
    [InlineData("SL-880", "120+25%[160.]-[40.]")]
    [InlineData("SL-880", "80×9M+[720.:M]50×6M-[300.:M]20×3M+[60.:M]MR[480.:M]")]
    public void ExamplesOfTheManuals(string source, string steps) => Keys.AssertDisplays(source, steps);

    /// <summary>REQ-02.</summary>
    [Theory]
    [InlineData("SL-880", "23+[23.]+[23.:K]12[12.:K]=[35.:K]")]
    [InlineData("own choice", "23++12=[35.:K]=[58.:K]=[81.:K]")]
    [InlineData("own choice", "23+++[23.:K]12=[35.:K]")]
    [InlineData("own choice", "23++=[46.:K]")]
    [InlineData("own choice", "23++×[23.]2=[46.]")]
    [InlineData("own choice", "23++12=×[35.]2=[70.]")]
    [InlineData("own choice", "23++12=+[35.]+[35.:K]1=[36.:K]")]
    [InlineData("own choice", "23++12+[12.]5=[17.]")]
    [InlineData("own choice", "23++12×[12.]5=[60.]")]
    [InlineData("own choice", "23++C[0.]4=[4.]")]
    [InlineData("own choice", "23++12=C[0.]4=[4.]")]
    [InlineData("own choice", "23++12C[0.:K]45=[68.:K]")]
    [InlineData("own choice", "23++12CC[0.]4=[4.]")]
    [InlineData("own choice", "5--7C-[0.:K]7=[2.:K]")]
    [InlineData("own choice", "5--7C×[5.]2=[10.]")]
    [InlineData("own choice", "23++AC[0.]4=[4.]")]
    [InlineData("own choice", "2+3++[5.:K]4=[9.:K]")]
    [InlineData("own choice", "2+××[2.:K]4=[8.:K]")]
    [InlineData("own choice", "5÷÷0=[0.:K]")]
    [InlineData("own choice", "0÷÷5=[E 0.:K]AC[0.]")]
    public void Constant(string source, string steps) => Keys.AssertDisplays(source, steps);

    /// <summary>REQ-02.</summary>
    [Theory]
    [InlineData("own choice", "5×=[5.]")]
    [InlineData("own choice", "5+3==[8.]")]
    [InlineData("own choice", "5+3=7[7.]=[7.]")]
    [InlineData("own choice", "5+3=×2=[16.]")]
    [InlineData("SL-880", "5+×-÷2=[2.5]")]
    [InlineData("SL-880", "1+2+[3.]3+[6.]4=[10.]")]
    public void Operations(string source, string steps) => Keys.AssertDisplays(source, steps);

    /// <summary>REQ-02.</summary>
    [Theory]
    [InlineData("own choice", "100×5%+7[7.]=[7.]")]
    [InlineData("own choice", "100×5%++[105.]7=[112.]")]
    [InlineData("own choice", "100×5%+++[105.:K]")]
    [InlineData("own choice", "100×5%+-[105.]7=[98.]")]
    [InlineData("own choice", "120+25%-×2=[80.]")]
    [InlineData("own choice", "10+30%[14.285714]-[4.285714]")]
    [InlineData("own choice", "120+25%--[40.]1=[39.]")]
    [InlineData("own choice", "120+25%+[160.]1=[161.]")]
    [InlineData("own choice", "12-10%-[20.]1=[19.]")]
    [InlineData("own choice", "30÷60%+[50.]1=[51.]")]
    [InlineData("own choice", "100×5%×[5.]2=[10.]")]
    [InlineData("own choice", "100×5%=[5.]+1=[6.]")]
    [InlineData("own choice", "100×5%7+[7.]1=[8.]")]
    [InlineData("own choice", "100×5%C[0.]+1=[1.]")]
    [InlineData("own choice", "100×5%M+[5.:M]+1=[6.:M]")]
    [InlineData("own choice", "2+3×20%[1.]+[6.]")]
    [InlineData("own choice", "%[0.]5%[5.]")]
    [InlineData("own choice", "5×%[5.]2=[10.]")]
    [InlineData("own choice", "5×2C%[0.]3=[15.]")]
    [InlineData("own choice", "5××2%[2.:K]=[10.:K]")]
    [InlineData("own choice", "100×5%%[5.]+[105.]")]
    // Cut once: 1 ÷ 3 × 100 with an intermediate cut would show 33.33333.
    [InlineData("own choice", "1÷3%[33.333333]")]
    [InlineData("own choice", "2-3%[-33.33333]")]
    public void Percent(string source, string steps) => Keys.AssertDisplays(source, steps);

    /// <summary>REQ-02.</summary>
    [Theory]
    [InlineData("H-1 p. 3", "2+3CC4=[4.]")]
    [InlineData("H-1 p. 3", "2+3C[0.]C[0.]4=[4.]")]
    [InlineData("H-1 p. 3", "2+C[0.]4=[4.]")]
    [InlineData("own choice", "2+3=C[0.]4=[4.]")]
    [InlineData("own choice", "2×3C=[2.]")]
    [InlineData("own choice", "2-3C-[2.]5=[-3.]")]
    [InlineData("own choice", "2+3C×[2.]4=[8.]")]
    [InlineData("H-1 p. 3", "5C[0.]7+1=[8.]")]
    [InlineData("H-1 p. 4", "5M+CMR[5.:M]AC[0.]MR[0.]")]
    [InlineData("H-1 p. 3", "5M+2+CC[0.:M]MR[5.:M]")]
    public void Clearing(string source, string steps) => Keys.AssertDisplays(source, steps);

    /// <summary>REQ-02.</summary>
    [Theory]
    [InlineData("SL-880", "5M+[5.:M]M-[5.]MR[0.]")]
    [InlineData("H-1 p. 3", "3M+5+MR[3.:M]=[8.:M]")]
    [InlineData("H-1 p. 3", "2+3M+[5.:M]MR[5.:M]")]
    [InlineData("H-1 p. 3", "5M-[5.:M]MR[-5.:M]")]
    [InlineData("own choice", "3M+MR7[7.:M]")]
    [InlineData("own choice", "3M+5+MRC[0.:M]4=[9.:M]")]
    [InlineData("own choice", "3M+7[7.:M]+[7.:M]")]
    [InlineData("own choice", "5+M+[5.:M]MR[5.:M]1=[1.:M]")]
    [InlineData("own choice", "23++12M+[35.:MK]MR[35.:MK]")]
    [InlineData("own choice", "23++12=M+[35.:MK]MR[35.:MK]")]
    [InlineData("own choice", "23++M+[23.:MK]MR[23.:MK]")]
    [InlineData("own choice", "1÷3M+M+M+MR[0.9999999:M]")]
    public void Memory(string source, string steps) => Keys.AssertDisplays(source, steps);

    /// <summary>REQ-03.</summary>
    [Theory]
    [InlineData("own choice", "123456789[12345678.]")]
    [InlineData("own choice", "12345678.9[12345678.]")]
    [InlineData("own choice", "1.2.3[1.23]")]
    [InlineData("own choice", "007[7.]")]
    [InlineData("own choice", ".[0.]5[0.5]")]
    [InlineData("own choice", "1.50[1.50]=[1.5]")]
    [InlineData("own choice", "1.50+[1.5]")]
    [InlineData("own choice", ".12345678[0.1234567]")]
    [InlineData("own choice", "5+3=.5[0.5]")]
    public void Entry(string source, string steps) => Keys.AssertDisplays(source, steps);

    /// <summary>REQ-03.</summary>
    [Theory]
    [InlineData("own choice", "2÷3=[0.6666666]")]
    [InlineData("own choice", "1÷3×3=[0.9999999]")]
    [InlineData("own choice", "0-2÷3=[-0.666666]")]
    [InlineData("own choice", "0-1÷10000000=[0.]")]
    [InlineData("own choice", "0-1÷10000000+0-1=[-1.]")]
    [InlineData("H-1 p. 4", "12345678+.9=[12345678.]")]
    [InlineData("own choice", ".1+.2=[0.3]")]
    [InlineData("own choice", "1.5+1.5=[3.]")]
    public void ResultsAreCut(string source, string steps) => Keys.AssertDisplays(source, steps);

    /// <summary>REQ-04. The number beside E at a division by zero, its place, and the signs K and M beside E: own choice.</summary>
    [Theory]
    [InlineData("H-1 p. 6", "6÷0=[E 0.]")]
    [InlineData("own choice", "5-0%[E 0.]")]
    [InlineData("own choice", "5+100%[E 0.]")]
    [InlineData("own choice", "5÷0%[E 0.]")]
    [InlineData("H-1 p. 6", "99999999+1=[E 1.]")]
    [InlineData("H-1 p. 6", "12345678×100=[E 12.34567]")]
    [InlineData("H-1 p. 6", "0-9999999=[-9999999.]-1=[E -0.1]")]
    [InlineData("H-1 p. 6", "0-12345678=[E -0.12345]")]
    [InlineData("H-1 p. 6", "99999999+1×[E 1.]")]
    [InlineData("H-1 p. 6", "99999999M+1M+[E 1.:M]")]
    [InlineData("H-1 p. 6", "9999999M-1M-[E -0.1:M]")]
    [InlineData("H-1 p. 6", "6÷0M+[E 0.]AC[0.]MR[0.]")]
    [InlineData("own choice", "99999999×99999999=[E 9999999.]")]
    [InlineData("own choice", "99999999÷.0000001%[E 9999999.]")]
    public void Error(string source, string steps) => Keys.AssertDisplays(source, steps);

    /// <summary>REQ-04. Own choice: E is in the first position, and the number at the right end.</summary>
    [Fact]
    public void ErrorUsesAll8Positions()
    {
        var player = new Player();
        Press(player, Mg880Key.Digit6, Mg880Key.Divide, Mg880Key.Digit0, Mg880Key.Equals);

        Assert.Equal("E      0.", player.Display);
    }

    /// <summary>REQ-04. H-1 p. 6, CQ-1 p. 14: only AC. GAME: own choice.</summary>
    [Fact]
    public void OnlyAllClearEndsAnError()
    {
        var player = new Player();
        Press(player, Mg880Key.Digit5, Mg880Key.MemoryAdd, Mg880Key.Divide, Mg880Key.Digit0, Mg880Key.Equals);
        foreach (var key in Enum.GetValues<Mg880Key>().Except([Mg880Key.AllClear]))
        {
            player.Press(key);
            Assert.Equal("E      0.", player.Display);
            Assert.True(player.Game.HasMemory);
        }

        player.Press(Mg880Key.AllClear);
        Assert.Equal("       0.", player.Display);
        Assert.False(player.Game.HasMemory);
        Press(player, Mg880Key.Digit4, Mg880Key.Equals);
        Assert.Equal("       4.", player.Display);
    }

    /// <summary>REQ-02. Own choice: GAME ends the calculation, the keys play, and AC clears the memory too.</summary>
    [Fact]
    public void GameEndsTheCalculationAndAllClearLeadsBack()
    {
        var player = new Player("15");
        Press(player, Mg880Key.Digit5, Mg880Key.MemoryAdd, Mg880Key.Digit2, Mg880Key.Add, Mg880Key.Add);
        Assert.True(player.Game.HasConstant);
        player.StartGame();
        Assert.Equal("0≡     1", player.Display);
        Assert.False(player.Game.HasConstant);
        Assert.True(player.Game.HasMemory);

        player.Press(Mg880Key.DecimalPoint);
        Assert.Equal("1≡     1", player.Display);
        player.Press(Mg880Key.Add);
        Assert.Equal("        ", player.Display);
        Assert.False(player.Game.HasMemory); // The whole display is dark.
        player.WaitUntilLit();
        Assert.Equal("1≡      ", player.Display);
        Assert.True(player.Game.HasMemory);

        player.Press(Mg880Key.AllClear);
        Assert.Equal("       0.", player.Display);
        Assert.False(player.Game.HasMemory);
        Press(player, Mg880Key.Digit3, Mg880Key.Equals);
        Assert.Equal("       3.", player.Display); // 2 + is gone.
    }

    private static void Press(Player player, params Mg880Key[] keys)
    {
        foreach (var key in keys)
        {
            player.Press(key);
        }
    }
}
