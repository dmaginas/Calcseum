namespace Calcseum.Hp35.Tests;

/// <summary>
/// Each row names its source: "M p." is a page of the HP-35 Operating Manual, "E" is the emulator with ROM v4.
/// The expected displays belong to the last keys of the row. To check the stack, a row ends with
/// R↓ three times: its last four displays are then X, Y, Z, and T.
/// </summary>
public class Hp35CalculatorTests
{
    [Theory]
    [InlineData("M p. 14", "CLx CHS 3", "-0. -3.")]
    [InlineData("M p. 14", "3 CHS ↑ CHS 4", "3. -4.")]
    [InlineData("M p. 14, stack: E", "3 CHS ↑ CHS 4 R↓", "-4. -3.")]
    [InlineData("M p. 14", "12 CHS", "-12.")]
    [InlineData("M p. 13", "9.10", "9. 9. 9.1 9.10")]
    [InlineData("M p. 19", "CLx CHS .", "-0. -.")]
    [InlineData("M p. 19", ".3", ". .3")]
    [InlineData("E, then M p. 13", "15.6 EEX 1 2", "15.6|00 15.6|01 15.6|12")]
    [InlineData("E", "15.6 EEX 1 2 3", "15.6|00 15.6|01 15.6|12 15.6|23")]
    [InlineData("E", "1 EEX 1 2 3", "1.|00 1.|01 1.|12 1.|23")]
    [InlineData("E, then M p. 13", "EEX 6", "1.|00 1.|06")]
    [InlineData("M p. 13", "9.109 EEX CHS 3 1", "9.109|-00 9.109|-03 9.109|-31")]
    [InlineData("E", "1 EEX 5 CHS CHS CHS", "1.|05 1.|-05 1.|05 1.|-05")]
    [InlineData("E", "5 CHS . EEX CHS 3 CHS", "-5. -5. -5.|00 -5.|-00 -5.|-03 -5.|03")]
    [InlineData("E", "5 EEX CHS 1 . 2", "5.|00 5.|-00 5.|-01 5.|00 5.|02")]
    [InlineData("E", "1 EEX 5 EEX", "1.|05 1.|05")]
    [InlineData("E", "12345678901", "1234567890. 1234567890.")]
    [InlineData("E", "1234567890 . 5", "1234567890. 1234567890. 1234567890.")]
    [InlineData("E", "005", "0. 00. 005.")]
    [InlineData("E", "0.005", "0. 0. 0.0 0.00 0.005")]
    [InlineData("E", "0 CHS 1", "-0. -01.")]
    [InlineData("E", "1.2.3", "1. 1. 1.2 1.2 1.23")]
    [InlineData("E", "0 EEX", "01.|00")]
    [InlineData("E", ". EEX", ".1|00")]
    [InlineData("E", "0.0 EEX", "0.01|00")]
    [InlineData("E", "0000000000 EEX", "0000000000. 0000000000.")]
    [InlineData("E", ".0000000000 EEX 5", ".0000000000 .0000000000 .0000000000")]
    public void EntryShowsWhatTheUserTypes(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    [Theory]
    [InlineData("E", "2 ↑ 3 + CHS 4 R↓", "-5. -4. 5.")]
    [InlineData("E", "2 ↑ 3 + CHS CHS 4 R↓", "-5. 5. -4. -5.")]
    [InlineData("E", "2 ↑ 3 + CHS EEX 4 R↓", "-5. -1.|00 -1.|04 5.")]
    [InlineData("E", "2 ↑ 3 + CHS ↑ 4 R↓", "-5. -5. 4. -5.")]
    [InlineData("E", "2 ↑ 3 + CHS CLx CHS 4", "0. -0. -4.")]
    [InlineData("E", "1 ↑ CHS 2 + 3", "-1. -2. -1. 3.")]
    [InlineData("E", "CLx CHS ↑", "-0. -0.")]
    [InlineData("E", "CLx CHS x⇄y x⇄y", "-0. 0. -0.")]
    [InlineData("E", "CLx CHS R↓ R↓ R↓ R↓", "-0. 0. 0. 0. -0.")]
    [InlineData("E", "0 CHS ↑ 0 +", "0.")]
    [InlineData("E", "CLx CHS 5 ×", "0.")]
    [InlineData("E", "5 ↑ 5 − CHS", "0. -0.")]
    [InlineData("E", "123.450 ↑ CHS", "123.450 -123.450")]
    [InlineData("E", "9 EEX 5 ↑ CHS", "9.|05 -9.|05")]
    [InlineData("E", "123.450 ↑ x⇄y", "123.450 123.45")]
    [InlineData("E", "123.450 ↑ CHS R↓", "-123.450 123.45")]
    [InlineData("E", "5.0 ↑ ↑", "5.0 5.0")]
    [InlineData("E", ". ↑ CHS", ". -.")]
    [InlineData("E", ". ↑ x⇄y", ". 0.")]
    [InlineData("M p. 10", "1.37 EEX 9 ↑", "1.37|09")]
    public void ChangeSignAndEnterKeepTheNumber(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    [Theory]
    [InlineData("M p. 16", "1 ↑ 2 ↑ 3 ↑ 4 R↓ R↓ R↓ R↓", "4. 3. 2. 1. 4.")]
    [InlineData("M p. 6", "1 ↑ 2 ↑ 3 ↑ 4 ↑ R↓ R↓ R↓", "4. 4. 3. 2.")]
    [InlineData("M p. 6, 7", "1 ↑ 2 ↑ 3 ↑ 4 + R↓ R↓ R↓", "7. 2. 1. 1.")]
    [InlineData("M p. 3", "2 ↑ 3 + 4 R↓", "4. 5.")]
    [InlineData("M p. 2", "1 ↑ 2 R↓ R↓", "2. 1. 0.")]
    [InlineData("M p. 16", "1 ↑ 2 R↓ 5 R↓", "1. 5. 1.")]
    [InlineData("M p. 16, values: E", "3 ↑ 12 x⇄y −", "3. 9.")]
    [InlineData("E", "1 ↑ 2 x⇄y 5 R↓ R↓", "5. 1. 2.")]
    [InlineData("E", "1 ↑ 2 CLx 3 R↓ R↓", "3. 1. 0.")]
    [InlineData("E", "2 ↑ 3 + . R↓", ". 5.")]
    [InlineData("E", "2 ↑ 3 + EEX R↓", "1.|00 5.")]
    [InlineData("E", "2 ↑ EEX R↓ R↓", "1.|00 2. 0.")]
    [InlineData("E", "2 ↑ .5 R↓ R↓", ".5 2. 0.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 4 CLR R↓ R↓ R↓ R↓", "0. 0. 0. 0. 0.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 4 CLx R↓ R↓ R↓ R↓", "0. 3. 2. 1. 0.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 CLR 5 R↓ R↓ R↓", "5. 0. 0. 0.")]
    public void StackMovesAndLifts(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    [Theory]
    [InlineData("M p. 1", "12 ↑ 3 +", "12. 3. 15.")]
    [InlineData("M p. 1", "12 ↑ 3 −", "9.")]
    [InlineData("M p. 1", "12 ↑ 3 ×", "36.")]
    [InlineData("M p. 1", "12 ↑ 3 ÷", "4.")]
    [InlineData("M p. 2", "3 ↑ +", "6.")]
    [InlineData("M p. 2", "3 ↑ ×", "9.")]
    [InlineData("M p. 3", "1 ↑ 3 + 5 + 7 + 9 +", "25.")]
    [InlineData("M p. 3", "2 ↑ 4 × 6 × 8 × 10 ×", "3840.")]
    [InlineData("M p. 4", "2 ↑ 3 + 4 ÷ 5 + 6 ×", "5. 4. 1.25 5. 6.25 6. 37.5")]
    [InlineData("M p. 4", "12 ↑ 1.58 ×", "18.96")]
    [InlineData("M p. 4", "12 ↑ 1.58 × 8 ↑ 2.67 ×", "21.36")]
    [InlineData("M p. 4", "12 ↑ 1.58 × 8 ↑ 2.67 × +", "40.32")]
    [InlineData("M p. 5", "12 ↑ 1.58 × 8 ↑ 2.67 × + 16 ↑ .54 ×", "8.64")]
    [InlineData("M p. 5", "12 ↑ 1.58 × 8 ↑ 2.67 × + 16 ↑ .54 × +", "48.96")]
    [InlineData("M p. 5", "7 ↑ 3 +", "10.")]
    [InlineData("M p. 5", "7 ↑ 3 + 5 ↑ 11 + ×", "16. 160.")]
    [InlineData("M p. 5", "7 ↑ 3 + 5 ↑ 11 + × 13 ↑ 17 + ×", "30. 4800.")]
    [InlineData("M p. 7", "3 ↑ 4 ×", "12.")]
    [InlineData("M p. 7", "3 ↑ 4 × 5 ↑ 6 × +", "30. 42.")]
    [InlineData("M p. 12", "987654 ↑ ×", "9.754604237|11")]
    [InlineData("M p. 14", "CHS 3 ↑ CHS 4 ×", "12.")]
    [InlineData("M p. 14", "CHS 3 ↑ CHS 4 × 5 CHS ×", "-5. -60.")]
    [InlineData("M p. 14", "CHS 3 ↑ CHS 4 × 5 CHS × 6 CHS ×", "-6. 360.")]
    public void ExamplesOfTheManual(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    [Theory]
    [InlineData("M p. 24", "", "0.")]
    [InlineData("M p. 8", "1 ↑ 25 ÷", ".04")]
    [InlineData("E", "1 EEX 10 ↑ 1 ×", "1.|10")]
    [InlineData("E", "9999999999 ↑ 1 ×", "9999999999.")]
    [InlineData("E", "1 ↑ 100 ÷", ".01")]
    [InlineData("E", "1 ↑ 1000 ÷", "1.|-03")]
    [InlineData("E", "2 ↑ 30 ÷", ".0666666666")]
    [InlineData("E", "2 ↑ 30 ÷ 10 ×", ".6666666667")]
    [InlineData("E", "1.234567891 ↑ 100 ÷", ".0123456789")]
    [InlineData("E", "1. ↑ 30 ÷ CHS", ".0333333333 -.0333333333")]
    public void ResultsUseTheUsualForm(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    [Theory]
    [InlineData("M p. 22", "1 ↑ 0 ÷ CLx", "*0. 0.")]
    [InlineData("E", "0 ↑ 0 ÷", "*0.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 0 ÷ R↓ R↓ R↓", "*0. 2. 1. 1.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 0 ÷ +", "*0. 2.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 0 ÷ 7 R↓ R↓ R↓", "*0. 7. 2. 1. 1.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 0 ÷ CHS 4 R↓", "*0. -0. -4. 2.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 0 ÷ ↑ 4 R↓ R↓", "*0. 0. 4. 0. 2.")]
    [InlineData("E", "5 ↑ CLx CHS ÷", "-0. *0.")]
    public void DivisionByZeroBlinksUntilTheNextKey(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    [Theory]
    [InlineData("M p. 22", "1 EEX 99 ↑ 10 ×", "9.999999999|99")]
    [InlineData("E", "1 CHS EEX 99 ↑ 10 ×", "-9.999999999|99")]
    [InlineData("E", "10 EEX 9 9", "10.|09 9.999999999|99")]
    [InlineData("E", "10 EEX 99 CHS", "9.999999999|99 -9.999999999|99")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 10 EEX 99 4 R↓ R↓ R↓", "9.999999999|99 4. 3. 2. 1.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 1 EEX 99 ↑ 10 × 5 R↓ R↓ R↓", "9.999999999|99 5. 9.999999999|99 3. 2.")]
    [InlineData("M p. 22", "1 EEX CHS 99 ↑ 10 ÷", "0.")]
    [InlineData("E", "1 CHS EEX CHS 99 ↑ 10 ÷", "0.")]
    [InlineData("E", ".01 EEX CHS 9 9", ".01|-09 0.")]
    [InlineData("E", "CHS .01 EEX CHS 9 9", "-.01|-09 0.")]
    public void RangeIsLimited(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    [Theory]
    [InlineData("M p. 23", "", " 0.            ")]
    [InlineData("M p. 12, 23", "987654 ↑ ×", " 9.754604237 11")]
    [InlineData("M p. 13, 23", "9.109 EEX CHS", " 9.109      -00")]
    [InlineData("M p. 23, value: E", "1 CHS EEX 99 ↑ 10 ×", "-9.999999999 99")]
    [InlineData("M p. 23, value: E", "2 ↑ 30 ÷", " .0666666666   ")]
    public void DisplayHasFifteenPositions(string source, string keys, string expected)
    {
        var calculator = new Hp35Calculator();
        calculator.Press(keys);
        Assert.True(expected == calculator.Display, $"{source}: {keys} shows '{calculator.Display}'");
    }

    /// <summary>INV-3: there is no global state.</summary>
    [Fact]
    public void TwoCalculatorsAreIndependent()
    {
        var first = new Hp35Calculator();
        var second = new Hp35Calculator();

        first.Press("12 ↑ 3");
        second.Press("1 ↑ 0 ÷");
        first.Press("+");

        Assert.Equal("15.", Keys.ReadDisplay(first));
        Assert.Equal("*0.", Keys.ReadDisplay(second));
    }

    /// <summary>INV-3: the engine runs without a user interface.</summary>
    [Fact]
    public void EngineReferencesOnlyTheRuntime() =>
        Assert.All(
            typeof(Hp35Calculator).Assembly.GetReferencedAssemblies(),
            assembly => Assert.StartsWith("System.", assembly.Name));

    private static void AssertDisplays(string source, string keys, string expected)
    {
        var calculator = new Hp35Calculator();
        List<string> displays = [Keys.ReadDisplay(calculator), .. calculator.Press(keys)];
        var actual = string.Join(' ', displays.TakeLast(expected.Split(' ').Length));
        Assert.True(expected == actual, $"{source}: {keys}\nexpected {expected}\nactual   {actual}");
    }
}
