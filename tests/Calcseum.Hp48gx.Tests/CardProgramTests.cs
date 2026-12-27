using System.Globalization;

namespace Calcseum.Hp48gx.Tests;

/// <summary>
/// REQ-23, REQ-24, REQ-25 with the original program, see <see cref="OriginalProgram"/>. The expected values come from the
/// User's Guide (tagged names of ports, PVARS) and from revision K, measured on 2026-12-27 (hp48gx-hardware.md, 11 and
/// 12.6, marked K). The cards are made by the tests, as zeros or as the bytes that a test saved.
/// </summary>
public class CardProgramTests
{
    private const int Kilobyte = 1024;

    /// <summary>
    /// REQ-23, REQ-24: a new card of 128 KB in slot 1 holds a variable of port 1, which has about 128 KB free (K: 131048.5).
    /// Removed, the variable is gone; inserted again from its bytes, it is back.
    /// </summary>
    [Fact]
    public void Port1HoldsAVariableUntilTheCardIsRemoved()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("RS(ON)");
        Assert.Null(program.Emulator.InsertCard(1, null, 128 * Kilobyte));
        program.Press("ON ON");

        program.Press("1 RS(+) 1 ▶ α A SPC α α S T O ENTER");
        Assert.Equal("1: 1", Recall(program, 1));
        program.Press("ON LS(DEL) 1 SPC α α P V A R S ENTER");
        var lines = program.Read().Lines;
        Assert.Equal("2: { :1: A }", lines[^2].Text);
        Assert.InRange(ReadNumber(lines[^1].Text), 128_000, 131_072);

        program.Press("ON LS(DEL) RS(ON)");
        var card = program.Emulator.ReadCard(1)!;
        Assert.Null(program.Emulator.RemoveCard(1));
        program.Press("ON ON");
        Assert.NotEqual("1: 1", Recall(program, 1));

        program.Press("ON LS(DEL) RS(ON)");
        Assert.Null(program.Emulator.InsertCard(1, card, card.Length));
        program.Press("ON ON");
        Assert.Equal("1: 1", Recall(program, 1));
    }

    /// <summary>
    /// REQ-23, REQ-25: a new card of 512 KB in slot 2 gives the ports 2 to 5 with 128 KB each. Each keeps its variable, also
    /// after the state was kept. K: the reads of 7F040 + 2n select bank n, so port k lies in bank k − 2 of the card.
    /// </summary>
    [Fact]
    public void EachBankOfPort2KeepsItsVariable()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("RS(ON)");
        Assert.Null(program.Emulator.InsertCard(2, null, 512 * Kilobyte));
        program.Press("ON ON");

        foreach (var port in new[] { 2, 3, 4, 5 })
        {
            program.Press($"{port}{port} RS(+) {port} ▶ α A SPC α α S T O ENTER");
            var card = program.Emulator.ReadCard(2)!;
            Assert.Equal(
                [.. Enumerable.Range(2, 4).Select(bank => bank <= port)],
                Enumerable.Range(0, 4).Select(bank => card.AsSpan(bank * 128 * Kilobyte, 128 * Kilobyte).ContainsAnyExcept((byte)0)));
        }

        program.Press("ON LS(DEL) 3 SPC α α P V A R S ENTER");
        Assert.Equal("1: 131048.5", program.Read().Lines[^1].Text);

        program.Press("ON LS(DEL) RS(ON)");
        var copy = program.CloseAndOpen();
        Assert.Equal(program.Emulator.ReadCard(2), copy.Emulator.ReadCard(2));
        copy.Press("ON");
        foreach (var port in new[] { 5, 2, 4, 3 })
        {
            Assert.Equal($"1: {port}{port}", Recall(copy, port));
        }
    }

    /// <summary>REQ-25: a state of version 1, kept before this story, goes on with its variable and without cards.</summary>
    [Fact]
    public void StateOfVersion1GoesOnWithItsVariables()
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("7 ENTER ' α A STO");
        var file = OriginalProgram.ReadFile();
        var (_, content) = StateFrame.Unwrap(file.Rom!, program.Emulator.Save())!.Value;
        var earlier = StateFrame.Wrap(file.Rom!, content[..^10], version: 1);

        var emulator = Hp48gxEmulator.Restore(file.Rom!, earlier);

        Assert.NotNull(emulator);
        Assert.Null(emulator.ReadCard(1));
        Assert.Null(emulator.ReadCard(2));
        var copy = OriginalProgram.Continue(emulator);
        copy.Press("ON α A ENTER");
        Assert.Equal("1: 7", copy.Read().Lines[^1].Text);
    }

    /// <summary>
    /// REQ-23: after ON, the program notes the cards at 8052F–80535: 7 nibbles in address order. Source: the table of
    /// hp48gx-hardware.md, 7 (K), its rows without write protection.
    /// </summary>
    [Theory]
    [InlineData(0, 0, "000000F")]
    [InlineData(32, 0, "C100001")]
    [InlineData(128, 0, "C200002")]
    [InlineData(0, 128, "00C2108")]
    [InlineData(128, 512, "C2C240A")]
    public void ProgramNotesTheCardsOfHardware7(int port1, int port2, string notes)
    {
        var program = OriginalProgram.StartWithEmptyStack();
        program.Press("RS(ON)");
        if (port1 > 0)
        {
            Assert.Null(program.Emulator.InsertCard(1, null, port1 * Kilobyte));
        }

        if (port2 > 0)
        {
            Assert.Null(program.Emulator.InsertCard(2, null, port2 * Kilobyte));
        }

        program.Press("ON ON");

        var ram = program.Emulator.Machine.Ram.ToArray();
        Assert.Equal(notes, string.Concat(Enumerable.Range(0x52F, 7).Select(i => ram[i].ToString("X", CultureInfo.InvariantCulture))));
    }

    private static string Recall(OriginalProgram program, int port)
    {
        program.Press($"ON LS(DEL) RS(+) {port} ▶ α A SPC α α R C L ENTER");
        return program.Read().Lines[^1].Text;
    }

    private static double ReadNumber(string line) => double.Parse(line[(line.IndexOf(':') + 1)..], CultureInfo.InvariantCulture);
}
