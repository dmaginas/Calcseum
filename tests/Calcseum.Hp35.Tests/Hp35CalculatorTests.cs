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
    [InlineData("M p. 8", "49 √x", "7.")]
    [InlineData("M p. 8", "25 1/x", ".04")]
    [InlineData("M p. 8", "3 ↑ × 4 ↑ × + √x", "9. 4. 4. 16. 25. 5.")]
    [InlineData("M p. 9, 16", "9 ↑ 2 x^y", "512.")]
    [InlineData("M p. 10", "1972 ↑ 1965 − 1/x", "7. .1428571429")]
    [InlineData("M p. 10", "1972 ↑ 1965 − 1/x 1.37 EEX 9 ↑ 926 EEX 6 ÷", "1.479481641")]
    [InlineData("M p. 10", "1972 ↑ 1965 − 1/x 1.37 EEX 9 ↑ 926 EEX 6 ÷ x^y", "1.057551118")]
    [InlineData("M p. 12", "987654 ↑ × 1/x", "9.754604237|11 1.025156916|-12")]
    [InlineData("M p. 16", "2 ↑ 9 x⇄y x^y", "512.")]
    [InlineData("M p. 17", "2 ↑ 10 x^y", "100.")]
    [InlineData("M p. 18", "CHS 25.6 tan", "-.4791197214")]
    [InlineData("M p. 19", ".3 arc sin", ".3 .3 17.45760312")]
    [InlineData("M p. 19", "CHS .7 arc cos", "-.7 -.7 134.427004")]
    [InlineData("M p. 22", "5 ln", "1.609437912")]
    [InlineData("M p. 32", "3 1/x 6 1/x + 1/x", ".5 2.")]
    [InlineData("M p. 32", "292 1/x 1 + 1/x 15 + 1/x 7 + 1/x 3 +", "3.141592653")]
    [InlineData("M p. 32", "3 ↑ 4 × 5 ↑ 6 × + 7 ↑ 8 × +", "98.")]
    [InlineData("M p. 32", "3 ↑ 4 + 5 ↑ 6 + × 7 ↑ 8 + ×", "1155.")]
    [InlineData("M p. 32", "4 ↑ 5 × 7 ÷ 29 ↑ 3 ÷ 11 ÷ + 19 ↑ 2 ↑ 4 + ÷ 13 ↑ π + 4 ÷ + ×", "26.90641536")]
    [InlineData("M p. 33", "2.54 STO 5 ↑ 12 × 3 + RCL ×", "2.54 160.02")]
    [InlineData("M p. 33", "2672 ↑ 2341 STO − 1 ↑ .35 − × RCL ÷ 12 × 6.5 ÷ 100 ×", "16.96710808")]
    [InlineData("M p. 35", "3 ↑ 4 + ↑ 25 ↑ 7 ↑ 9 + √x × log ↑ 6 + ×", "56.")]
    [InlineData("E", "2.02 ln e^x", "2.02")]
    public void FunctionExamplesOfTheManual(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    /// <summary>The last digits differ from the source on purpose: section Known deviations, calculated with mpmath.</summary>
    [Theory]
    [InlineData("M p. 9", "2 ↑ 3 ÷ 8 x^y", "4.")]
    [InlineData("M p. 10", "17 ↑ 1.05 x^y", "2.292018318")]
    [InlineData("M p. 18", "3.191489362 ln", "1.160487692")]
    [InlineData("M p. 18", "3.191489362 ln 25000 ×", "29012.1923")]
    [InlineData("M p. 18", "30.5 sin", ".507538363")]
    [InlineData("M p. 18", "150 cos", "-.8660254038")]
    [InlineData("M p. 19", "10.2 arc tan", "84.40066066")]
    [InlineData("M p. 32, problem 6", "45 cos 150 cos × 45 sin 150 sin × 60 cos × + arc cos 60 ×", "6949.392468")]
    [InlineData("M p. 33, problem 7a", "30 ↑ tan x⇄y cos 5 × ×", "4.330127019 2.5")]
    [InlineData("M p. 33, problem 7b", "3 ↑ ↑ 4 ÷ arc tan", "36.86989765")]
    [InlineData("M p. 33, problem 7b", "3 ↑ ↑ 4 ÷ arc tan sin ÷", "4.999999999")]
    [InlineData("E", "2 ↑ 9 x^y", "81.")]
    [InlineData("E", "89.99999999 tan", "5729577951.")]
    [InlineData("E", "1 EEX 9 cos", ".1736481777")]
    [InlineData("E", "1 EEX 50 sin", "-.984807753")]
    [InlineData("E", "1 EEX CHS 50 sin", "1.745329252|-52")]
    public void KnownDeviationsShowTheExactResult(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    /// <summary>The source describes the key. The value is exact mathematics; the square of 100005 is a tie.</summary>
    [Theory]
    [InlineData("E", "180 sin", "0.")]
    [InlineData("M p. 18", "60 cos", ".5")]
    [InlineData("M p. 11", "2 ↑ 100005 x^y", "1.000100003|10")]
    public void ExactResultsAndTiesAreRoundedOnce(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    [Theory]
    [InlineData("M p. 17", "1 ↑ 2 ↑ 3 ↑ 30 sin R↓ R↓ R↓", ".5 3. 2. 2.")]
    [InlineData("M p. 17", "1 ↑ 2 ↑ 3 ↑ 60 cos R↓ R↓ R↓", ".5 3. 2. 2.")]
    [InlineData("M p. 17", "1 ↑ 2 ↑ 3 ↑ 45 tan R↓ R↓ R↓", "1. 3. 2. 2.")]
    [InlineData("M p. 17", "1 ↑ 2 ↑ 3 ↑ .5 arc sin R↓ R↓ R↓", "30. 3. 2. 2.")]
    [InlineData("M p. 17", "1 ↑ 2 ↑ 3 ↑ .5 arc cos R↓ R↓ R↓", "60. 3. 2. 2.")]
    [InlineData("M p. 17", "1 ↑ 2 ↑ 3 ↑ 1 arc tan R↓ R↓ R↓", "45. 3. 2. 2.")]
    [InlineData("M p. 17", "1 ↑ 2 ↑ 3 ↑ 4 √x R↓ R↓ R↓", "2. 3. 2. 1.")]
    [InlineData("M p. 17", "1 ↑ 2 ↑ 3 ↑ 4 1/x R↓ R↓ R↓", ".25 3. 2. 1.")]
    [InlineData("M p. 17", "1 ↑ 2 ↑ 3 ↑ 100 log R↓ R↓ R↓", "2. 3. 2. 1.")]
    [InlineData("M p. 17", "1 ↑ 2 ↑ 3 ↑ 1 ln R↓ R↓ R↓", "0. 3. 2. 1.")]
    [InlineData("M p. 17", "1 ↑ 2 ↑ 3 ↑ 0 e^x R↓ R↓ R↓", "1. 3. 2. 1.")]
    [InlineData("M p. 11", "1 ↑ 2 ↑ 3 ↑ 4 x^y R↓ R↓ R↓", "64. 2. 1. 1.")]
    [InlineData("E", "1 ↑ 4 √x 5 R↓ R↓ R↓", "5. 2. 1. 0.")]
    [InlineData("E", "1 ↑ 90 tan 5 R↓ R↓ R↓", "5. 9.999999999|99 1. 0.")]
    public void FunctionsMoveTheStack(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    [Theory]
    [InlineData("M p. 9", "3 ↑ × π ×", "9. 3.141592654 28.27433389")]
    [InlineData("E", "1 ↑ 2 π R↓ R↓ R↓", "3.141592654 2. 1. 0.")]
    [InlineData("E", "1 ↑ 2 + π R↓ R↓", "3.141592654 3. 0.")]
    [InlineData("E", "1 ↑ 2 R↓ π R↓ R↓", "3.141592654 1. 0.")]
    [InlineData("E", "1 ↑ 2 x⇄y π R↓ R↓ R↓", "3.141592654 1. 2. 0.")]
    [InlineData("E", "π π R↓ R↓ R↓", "3.141592654 3.141592654 0. 0.")]
    [InlineData("E", "7 STO RCL π R↓ R↓ R↓", "3.141592654 7. 0. 0.")]
    [InlineData("E", "1 ↑ π R↓ R↓", "3.141592654 1. 0.")]
    [InlineData("E", "1 ↑ 2 CLx π R↓ R↓", "3.141592654 1. 0.")]
    [InlineData("E", "1 ↑ 2 CLR π R↓", "3.141592654 0.")]
    [InlineData("E", "1 ↑ 2 STO π R↓ R↓", "3.141592654 1. 0.")]
    [InlineData("E", "1 ↑ 2 ↑ 0 ÷ π R↓ R↓", "*0. 3.141592654 1. 0.")]
    [InlineData("E", "1 ↑ 2 ↑ 0 ln π R↓ R↓", "*0. 3.141592654 2. 1.")]
    [InlineData("E", "π 5 R↓ R↓", "5. 3.141592654 0.")]
    [InlineData("E", "2 ↑ 3 + CHS CHS π R↓", "-5. 5. 3.141592654 5.")]
    [InlineData("E", "2 ↑ 3 + CHS π R↓", "-5. 3.141592654 -5.")]
    public void PiEntersANumber(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    [Theory]
    [InlineData("M p. 15", "25 STO 1 RCL ÷", "25. 1. 25. .04")]
    [InlineData("M p. 15", "25 STO 1 RCL ÷ 3 RCL ÷", "3. 25. .12")]
    [InlineData("M p. 15", "1 STO 2 STO 5 RCL", "2.")]
    [InlineData("M p. 15, stack: E", "1 ↑ 2 STO RCL R↓ R↓ R↓", "2. 1. 0. 0.")]
    [InlineData("E", "7 STO 1 ↑ 2 RCL R↓ R↓ R↓", "7. 2. 1. 0.")]
    [InlineData("E", "7 STO 1 ↑ RCL R↓ R↓", "7. 1. 0.")]
    [InlineData("E", "7 STO 1 ↑ 2 + RCL R↓ R↓", "7. 3. 0.")]
    [InlineData("M p. 16", "7 STO 1 ↑ 2 R↓ RCL R↓ R↓", "7. 1. 0.")]
    [InlineData("E", "7 STO 1 ↑ 2 x⇄y RCL R↓ R↓", "7. 1. 2.")]
    [InlineData("E", "7 STO 1 ↑ 2 CLx RCL R↓ R↓", "7. 1. 0.")]
    [InlineData("E", "7 STO 1 ↑ 2 ↑ 0 ln RCL R↓ R↓", "*0. 7. 2. 1.")]
    [InlineData("E", "7 STO RCL RCL R↓ R↓ R↓", "7. 7. 0. 0.")]
    [InlineData("E", "7 STO RCL 5 R↓ R↓", "5. 7. 0.")]
    [InlineData("E", "7 STO 2 ↑ 3 + CHS CHS RCL R↓", "-5. 5. 7. 5.")]
    [InlineData("E", "7 STO CLR RCL", "7. 0. 0.")]
    [InlineData("E", "7 STO CLx RCL", "7. 0. 7.")]
    [InlineData("E", "CLx CHS STO 5 RCL", "-0. -0. 5. -0.")]
    [InlineData("E", "123.450 STO CHS", "123.450 -123.450")]
    [InlineData("E", "1 ↑ 2 + STO 5 R↓", "3. 5. 0.")]
    [InlineData("E", "1 ↑ 2 + CHS STO 5 R↓", "-3. -3. 5. 0.")]
    public void MemoryKeepsTheLastStoredNumber(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    [Theory]
    [InlineData("E", ".5 arc 3", ".5 .53")]
    [InlineData("E", ".5 arc 3 sin", ".53 9.250113117|-03")]
    [InlineData("E", "2 ↑ 3 + arc 4 R↓", "5. 4. 5.")]
    [InlineData("E", "5 STO arc 6 R↓", "5. 6. 0.")]
    [InlineData("E", ".5 arc arc sin", ".5 .5 30.")]
    [InlineData("E", "4 arc √x", "4. 2.")]
    [InlineData("E", "900 arc √x sin", "900. 30. .5")]
    [InlineData("E", "30 arc ↑ sin", "30. 30. .5")]
    [InlineData("E", "1 CHS √x arc", "*0. 0.")]
    [InlineData("E", "1 ↑ 2 CHS √x arc 5 R↓", "*0. 0. 5. 1.")]
    public void ArcChangesOnlyTheNextAngleKey(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    [Theory]
    [InlineData("M p. 22", "1 CHS √x CLx", "*0. 0.")]
    [InlineData("M p. 22", "0 ln CLx", "*0. 0.")]
    [InlineData("M p. 22", "1 CHS ln CLx", "*0. 0.")]
    [InlineData("M p. 22", "0 log CLx", "*0. 0.")]
    [InlineData("M p. 22", "1 CHS log CLx", "*0. 0.")]
    [InlineData("M p. 22", "2 ↑ 0 x^y CLx", "*0. 0.")]
    [InlineData("M p. 22", "2 ↑ 1 CHS x^y CLx", "*0. 0.")]
    [InlineData("M p. 22", "0 1/x CLx", "*0. 0.")]
    [InlineData("M p. 22", "1.1 arc sin CLx", "*0. 0.")]
    [InlineData("M p. 22", "1.1 CHS arc sin CLx", "*0. 0.")]
    [InlineData("M p. 22", "1.1 arc cos CLx", "*0. 0.")]
    [InlineData("M p. 22", "1.1 CHS arc cos CLx", "*0. 0.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 4 CHS √x R↓ R↓ R↓", "*0. 3. 2. 1.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 0 1/x R↓ R↓ R↓", "*0. 3. 2. 1.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 0 ln R↓ R↓ R↓", "*0. 3. 2. 1.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 0 log R↓ R↓ R↓", "*0. 3. 2. 1.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 0 x^y R↓ R↓ R↓", "*0. 3. 2. 1.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 1.1 arc sin R↓ R↓ R↓", "*0. 1.1 3. 2.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 1.1 arc cos R↓ R↓ R↓", "*0. 1.1 3. 2.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 0 x^y 7 R↓ R↓ R↓", "*0. 7. 3. 2. 1.")]
    [InlineData("E", "1 ↑ 2 ↑ 3 ↑ 1.1 arc sin 7 R↓ R↓ R↓", "*0. 7. 1.1 3. 2.")]
    [InlineData("E", "0 ↑ 2 x^y", "2. 1.")]
    [InlineData("E", "0 ↑ 0 x^y", "*0.")]
    public void ImproperFunctionsBlinkUntilTheNextKey(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    [Theory]
    [InlineData("E", "CLx CHS √x", "-0. *0.")]
    [InlineData("E", "CLx CHS 1/x", "-0. *0.")]
    [InlineData("E", "CLx CHS ln", "-0. *0.")]
    [InlineData("E", "CLx CHS log", "-0. *0.")]
    [InlineData("E", "2 ↑ CLx CHS x^y", "-0. *0.")]
    [InlineData("E", "CLx CHS sin", "-0. 0.")]
    [InlineData("E", "CLx CHS tan", "-0. 0.")]
    [InlineData("E", "CLx CHS arc sin", "-0. -0. 0.")]
    [InlineData("E", "CLx CHS arc tan", "-0. -0. 0.")]
    [InlineData("E", "CLx CHS cos", "-0. 1.")]
    [InlineData("E", "CLx CHS e^x", "-0. 1.")]
    [InlineData("E", "CLx CHS arc cos", "-0. -0. 90.")]
    public void NegativeZeroIsImproperOrCountsAsZero(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    /// <summary>E shows one digit less for the tangent; the last digit is from M p. 22.</summary>
    [Theory]
    [InlineData("M p. 22", "100 ↑ 10 x^y", "9.999999999|99")]
    [InlineData("E", "90 tan", "9.999999999|99")]
    [InlineData("E", "270 CHS tan", "9.999999999|99")]
    [InlineData("E", "450 tan", "9.999999999|99")]
    [InlineData("E", "90 CHS tan", "-9.999999999|99")]
    [InlineData("E", "270 tan", "-9.999999999|99")]
    [InlineData("E", "450 CHS tan", "-9.999999999|99")]
    [InlineData("M p. 22", "300 CHS e^x", "0.")]
    [InlineData("M p. 22", "300 e^x", "9.999999999|99")]
    public void FunctionRangeIsLimited(string source, string keys, string expected) =>
        AssertDisplays(source, keys, expected);

    /// <summary>E: every key ends the blinking and works with X = 0. Only a key that is improper on 0 blinks again.</summary>
    [Fact]
    public void EveryKeyEndsTheBlinking()
    {
        foreach (var key in Enum.GetValues<Hp35Key>())
        {
            var expected = key switch
            {
                <= Hp35Key.Digit9 => $"{key - Hp35Key.Digit0}.",
                Hp35Key.DecimalPoint => ".",
                Hp35Key.ChangeSign => "-0.",
                Hp35Key.EnterExponent => "1.|00",
                Hp35Key.Exponential or Hp35Key.Cosine => "1.",
                Hp35Key.Pi => "3.141592654",
                Hp35Key.Divide or Hp35Key.Power or Hp35Key.CommonLogarithm or Hp35Key.NaturalLogarithm
                    or Hp35Key.Reciprocal => "*0.",
                _ => "0.",
            };
            var calculator = new Hp35Calculator();
            calculator.Press("1 CHS √x");
            Assert.Equal("*0.", Keys.ReadDisplay(calculator));

            calculator.Press(key);
            var actual = Keys.ReadDisplay(calculator);
            Assert.True(expected == actual, $"{key}: expected {expected}, actual {actual}");
        }
    }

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
