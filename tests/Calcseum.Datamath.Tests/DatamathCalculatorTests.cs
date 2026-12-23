namespace Calcseum.Datamath.Tests;

/// <summary>
/// Each row names its source as datamath-behaviour.md does: "M p." is a page of the TI-2500-II manual, "T" the
/// description of the chip TMS0803 by the Datamath Calculator Museum, "E" the emulator with the program from patent
/// US3934233, and "own choice" a case that no source decides.
/// </summary>
public class DatamathCalculatorTests
{
    [Theory]
    [InlineData("M p. 2, T", "12345678[12345678.]9[12345678.]")]
    [InlineData("M p. 2, T", "1.2.3[1.23]")]
    [InlineData("E", "007[7.]")]
    [InlineData("E", ".1234567[0.1234567]8[0.1234567]")]
    [InlineData("E", "12345678.9[12345678.]")]
    [InlineData("E", "-[0.]5[5.]=[-5.]")]
    [InlineData("M p. 2, 11, 12", "C-125÷[-125.]5+[-25.]3×-[-0.]4=[88.]")]
    [InlineData("T", "-2×3=[-6.]")]
    [InlineData("T", "-2×-3=[6.]")]
    public void Entry(string source, string steps) => Keys.AssertDisplays(source, steps);

    [Theory]
    [InlineData("M p. 7, T", "[0.]C[0.]")]
    [InlineData("M p. 15", "1.2÷42=[0.0285714]")]
    [InlineData("M p. 9", "4×[4.]7.3÷[29.2]2=[14.6]")]
    [InlineData("T", "20÷3=[6.6666666]")]
    [InlineData("M p. 8", "12÷5.2=[2.3076923]")]
    public void Display(string source, string steps) => Keys.AssertDisplays(source, steps);

    /// <summary>T: right-justified, the minus directly left of the number. M p. 3: the overflow sign at the left end.</summary>
    [Theory]
    [InlineData("        0.")]
    [InlineData("       -5.", DatamathKey.Subtract, DatamathKey.Digit5, DatamathKey.Equals)]
    [InlineData("C       0.", DatamathKey.Digit1, DatamathKey.Divide, DatamathKey.Digit0, DatamathKey.Equals)]
    public void DisplayHasNinePositions(string expected, params DatamathKey[] keys)
    {
        var calculator = new DatamathCalculator();
        foreach (var key in keys)
        {
            calculator.Press(key);
        }

        Assert.Equal(expected, calculator.Display);
    }

    [Theory]
    [InlineData("T", "2×3+4×5=[50.]")]
    [InlineData("M p. 12", "12×[12.]13÷[156.]14+[11.142857]15-[26.142857]16=[10.142857]")]
    [InlineData("E", "2+×3=[6.]")]
    [InlineData("E", "2×+3=[5.]")]
    [InlineData("E", "5+-2=[3.]")]
    [InlineData("E", "5×-=[0.]")]
    [InlineData("E", "5×-+3=[3.]")]
    [InlineData("E", "5×--4=[-4.]")]
    [InlineData("M p. 7", "4.23+4=[8.23]")]
    [InlineData("M p. 7", "6-1.854=[4.146]")]
    [InlineData("M p. 7", "12.324-[12.324]7+[5.324]1.6=[6.924]")]
    [InlineData("M p. 8", "27.2×18=[489.6]")]
    public void Chain(string source, string steps) => Keys.AssertDisplays(source, steps);

    [Theory]
    [InlineData("M p. 4", "1.273-.203=[1.070]")]
    [InlineData("T", "0.45+0.55=[1.00]")]
    [InlineData("M p. 13", "65+5%=[68.25]C85-8%[-6.8]=[78.2]")]
    [InlineData("M p. 16", "17.33+55-8.28=[64.05]C22689-[22689.]22532÷[157.]11.2=[14.017857]")]
    [InlineData("M p. 13, 16", "65+5%=[68.25]85-6.8=[78.20]")]
    [InlineData("M p. 13, 16", "65+5%=[68.25]85-8%[-6.8]=[78.20]")]
    [InlineData("M p. 13, 16", "17.33+55-8.28=[64.05]22689-[22689.]22532=[157.00]")]
    [InlineData("M p. 17, 18", "16÷==[0.0625]26÷5+[5.2]5=[10.2]")]
    [InlineData("T", "1÷10000=[0.0001]=[0.]+1=[1.0000]")]
    [InlineData("own choice", "99.5+1.1234567-[100.62345]100=[0.6234500]")]
    public void DecimalPlaces(string source, string steps) => Keys.AssertDisplays(source, steps);

    [Theory]
    [InlineData("M p. 8", "2+[2.]3+[5.]+[8.]=[11.]")]
    [InlineData("M p. 8", "21-[21.]4-[17.]-[13.]-[9.]=[5.]")]
    [InlineData("own choice from M p. 2, 8", "2×3+=[9.]")]
    [InlineData("E", "4××[4.]3=[12.]")]
    [InlineData("E", "4÷÷[4.]2=[2.]")]
    [InlineData("M p. 10", "4×5=[20.]6=[24.]7=[28.]")]
    [InlineData("T", "3×2=[6.]=[18.]")]
    [InlineData("M p. 11", "12÷2=[6.]20=[10.]44=[22.]")]
    [InlineData("T", "3÷2==[0.75]")]
    [InlineData("M p. 11", "3+5=[8.]9=[14.]91=[96.]")]
    [InlineData("T", "3+2==[7.]")]
    [InlineData("T", "4+==[12.]")]
    [InlineData("M p. 11", "8-6=[2.]25=[19.]3=[-3.]")]
    [InlineData("T", "3-2==[-1.]")]
    [InlineData("T", "4-==[-4.]")]
    [InlineData("M p. 17", "25×=[625.]")]
    [InlineData("M p. 17", "5+[5.]3÷[8.]=[1.]=[0.125]")]
    [InlineData("M p. 17", "16÷==[0.0625]")]
    [InlineData("T", "4×==[64.]")]
    public void Constant(string source, string steps) => Keys.AssertDisplays(source, steps);

    [Theory]
    [InlineData("M p. 13", "1250×6%[75.]65+5%[3.25]=[68.25]")]
    [InlineData("M p. 13", "85-8%[-6.8]=[78.2]")]
    [InlineData("M p. 13", "125-10%[-12.5]=[112.5]+4%[4.5]=[117.0]")]
    [InlineData("M p. 3", "125÷500%[25.]")]
    [InlineData("T", "20×5%[1.]=[21.]")]
    [InlineData("T", "5÷20%[25.]=[1.25]")]
    [InlineData("own choice", "65+5%[3.25]×[68.25]2=[136.5]")]
    [InlineData("own choice", "20×5%[1.]+[21.]1=[22.]")]
    [InlineData("own choice", "5÷20%[25.]+[25.]1=[26.]")]
    [InlineData("own choice", "5%[0.05]")]
    [InlineData("own choice", "5+%[0.25]")]
    [InlineData("own choice", "125-10%[-12.5]+[112.5]")]
    [InlineData("own choice", "65+5%=[68.25]=[71.50]")]
    [InlineData("own choice", "20×5%=[21.]=[22.]")]
    [InlineData("own choice", "20×5%=[21.]6=[7.]")]
    public void Percent(string source, string steps) => Keys.AssertDisplays(source, steps);

    [Theory]
    [InlineData("T", "1+2C3=[3.]")]
    [InlineData("M p. 3", "4×5=C6=[6.]")]
    [InlineData("M p. 3", "1.25+1=C2+3=[5.]")]
    [InlineData("M p. 9", "5+4[4.]CE[0.]3=[8.]")]
    [InlineData("own choice", "5+4CE+[5.]1=[6.]")]
    [InlineData("E", "2+3=[5.]CE[5.]")]
    [InlineData("M p. 3", "5+CE[5.]3=[8.]")]
    [InlineData("M p. 3", "5×CE[5.]3=[15.]")]
    [InlineData("M p. 3", "65+5%CE[3.25]=[68.25]")]
    [InlineData("E", "5×-CE[0.]4=[20.]")]
    [InlineData("E", "5×-4[-4.]CE[0.]4=[20.]")]
    public void Clearing(string source, string steps) => Keys.AssertDisplays(source, steps);

    [Theory]
    [InlineData("M p. 3, 9, 10", "85000000+25150000×[C 1.1015000]7[C 1.1015000]CE[1.1015000]12.5=[13.76875]")]
    [InlineData("M p. 3", "85000000+25150000×[C 1.1015000].+-×÷%=[C 1.1015000]C[0.]")]
    [InlineData("T", "12345×12345=[C 1.5239902]")]
    [InlineData("T", "-99999999-1=[E 1.0000000]7[E 1.0000000]")]
    [InlineData("M p. 3, 4", "-99999999-1=CE[-1.0000000]")]
    [InlineData("T", "1÷0=[C 0.]7[C 0.]CE[0.]")]
    [InlineData("T", "-1÷0=[C 0.]")]
    [InlineData("M p. 3", "99999999×99999999=[C 99999998.]")]
    [InlineData("own choice", "99999999÷.0000001%[C 99999999.]")]
    public void Overflow(string source, string steps) => Keys.AssertDisplays(source, steps);

    [Theory]
    [InlineData("M p. 14", "1.76÷4=[0.44]")]
    [InlineData("M p. 14", "1.2÷2.5=[0.48]")]
    [InlineData("M p. 15", "1.76÷64=[0.0275]")]
    [InlineData("M p. 16", "17.33+[17.33]55-[72.33]8.28=[64.05]")]
    [InlineData("M p. 16", "22689-[22689.]22532÷[157.]11.2=[14.017857]")]
    [InlineData("M p. 18", "26÷[26.]5+[5.2]5÷[10.2]2=[5.1]26÷[26.]5.1+[5.0980392]5.1÷[10.198039]2=[5.0990195]×=[25.999999]")]
    public void LongerExamples(string source, string steps) => Keys.AssertDisplays(source, steps);

    /// <summary>INV-3: two calculators do not share anything.</summary>
    [Fact]
    public void CalculatorsAreIndependent()
    {
        var first = new DatamathCalculator();
        first.Press(DatamathKey.Digit5);

        Assert.Equal("0.", new DatamathCalculator().Display.Trim());
        Assert.Equal("5.", first.Display.Trim());
    }
}
