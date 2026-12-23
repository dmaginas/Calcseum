namespace Calcseum.SharpEl531th.Tests;

/// <summary>
/// Function keys, conversions, chain, MDF, and RANDOM. "M [n]" is an example of the manual, "G p." a page of the guide,
/// and "own choice" a case of the section Own choices for story 2 in el531th-behaviour.md. The upper line follows from
/// the forms there.
/// </summary>
public class FunctionTests
{
    /// <summary>REQ-11, table [4].</summary>
    [Theory]
    [InlineData("M [4]", "sin 60=[sin60=|0.866025403]")]
    [InlineData("M [4]", "DRG cos(π÷4)=[cos(π÷4)=|0.707106781]{RAD}")]
    [InlineData("M [4]", "DRG DRG tan⁻¹ 1=[tan⁻¹1=|50.]{GRAD}")]
    [InlineData("M [4]", "(hyp cos 1.5+hyp sin 1.5)x²=[(cosh1.5+sin→|20.08553692]")]
    [InlineData("M [4]", "archyp tan(5÷7)=[tanh⁻¹(5÷7)=|0.895879734]")]
    [InlineData("M [4]", "ln 20=[ln20=|2.995732274]")]
    [InlineData("M [4]", "log 50=[log50=|1.698970004]")]
    [InlineData("M [4]", "eˣ 3=[e^3=|20.08553692]")]
    [InlineData("M [4]", "10ˣ 1.7=[10^1.7=|50.11872336]")]
    [InlineData("M [4]", "6x⁻¹+7x⁻¹=[6⁻¹+7⁻¹=|0.309523809]")]
    [InlineData("M [4]", "8yˣ+/−2−3yˣ4×5x²=[8^-2−3^4×5²=|-2'024.984375]")]
    [InlineData("M [4]", "12yˣ3yˣ4x⁻¹=[12^3^4⁻¹=|6.447419591]")]
    [InlineData("M [4]", "8x³=[8³=|512.]")]
    [InlineData("M [4]", "√49−4ˣ√81=[√49−4x√81=|4.]")]
    [InlineData("M [4]", "³√27=[³√27=|3.]")]
    [InlineData("M [4]", "4n!=[4!=|24.]")]
    [InlineData("M [4]", "10nPr3=[10P3=|720.]")]
    [InlineData("M [4]", "5nCr2=[5C2=|10.]")]
    [InlineData("M [4]", "500×25%[500×25%|125.]")]
    [InlineData("M [4]", "120÷400%[120÷400%|30.]")]
    [InlineData("M [4]", "500+25%[500+25%|625.]")]
    [InlineData("M [4]", "400−30%[400−30%|280.]")]
    [InlineData("G p. 12", "125+10%[125+10%|137.5]")]
    [InlineData("G p. 12", "125−20%[125−20%|100.]")]
    [InlineData("G p. 12", "125×15%[125×15%|18.75]")]
    [InlineData("G p. 12", "125÷5%[125÷5%|2'500.]")]
    [InlineData("G p. 8", "1.496 Exp 8×2×π=[1.496E08×2×π→|939'964'522.]")]
    public void Functions(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-11, further examples.</summary>
    [Theory]
    [InlineData("G p. 13", "2yˣ4=[2^4=|16.] 4ˣ√16=[4x√16=|2.]")]
    [InlineData("G p. 14", "10ˣ3=[10^3=|1'000.] log 1000=[log1000=|3.]")]
    [InlineData("G p. 15", "eˣ5=[e^5=|148.4131591] ln 10=[ln10=|2.302585093]")]
    [InlineData("G p. 16", "7n!=[7!=|5'040.]")]
    [InlineData("G p. 17", "6nPr4=[6P4=|360.] 6nCr4=[6C4=|15.]")]
    [InlineData("G p. 21", "√2+3=[√2+3=|4.414213562] 4÷ALPHA ANS=[4÷ANS=|0.906163678]")]
    [InlineData("G p. 22", "tan 45×15+1.5=[tan45×15+1.5→|16.5]")]
    [InlineData("G p. 23", "tan⁻¹(80÷100)=[tan⁻¹(80÷100)→|38.65980825]")]
    public void ExamplesOfTheGuide(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-11. The results follow from the named rule and are exact.</summary>
    [Theory]
    [InlineData("M Priority: implied product of a memory above functions", "15 STO Y sin 2 ALPHA Y=[sin2Y=|0.5]")]
    [InlineData("M Priority: implied product of a function above ×", "6÷2sin 30=[6.] 2sin 30cos 60=[0.5]")]
    [InlineData("M Priority: functions above their implied product", "sin 30cos 60=[0.25] √16√4=[8.]")]
    [InlineData("M Priority: nPr and nCr above ×", "2×5nCr2=[20.] 40÷5nCr2=[4.] 1+4nPr2×2=[25.]")]
    [InlineData("M Priority: implied products above nPr and nCr", "2√4nCr2=[6.]")]
    [InlineData("M Priority: yˣ above the implied product of a memory", "3 STO Y 2 ALPHA Y yˣ2=[2Y^2=|18.]")]
    [InlineData("M Priority: functions after their argument above yˣ", "2yˣ3x²=[512.]")]
    [InlineData("M Priority: functions after their argument first", "√9x²=[9.] 3n!n!=[720.] 2x⁻¹x²=[0.25]")]
    [InlineData("M Priority: yˣ above functions before their argument", "√2yˣ4=[4.]")]
    [InlineData("M Priority: from left to right", "2yˣ3yˣ2=[64.] 2ˣ√4ˣ√9=[3.]")]
    [InlineData("M Priority: from left to right", "4nCr2nCr2=[15.]")]
    [InlineData("Own choice: π multiplies like a memory value", "sin⁻¹1=[90.] DRG 6÷2π=[0.954929658] cos 2π=[cos2π=|1.]")]
    [InlineData("Own choice: implied multiplication", "2x²3=[2²3=|12.] 3n!(2)=[12.]")]
    [InlineData("M Priority: functions before their argument, in each other", "√√16=[2.] log 10ˣ 5=[5.] sin sin⁻¹ 0.5=[0.5]")]
    [InlineData("M Priority: functions before their argument, after yˣ", "4yˣsin 30=[4^sin30=|2.]")]
    [InlineData("Own choice: minus sign and power", "2yˣ+/−√4=[0.25]")]
    public void Priorities(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-11.</summary>
    [Theory]
    [InlineData("+/−2x²=[-2²=|-4.]")]
    [InlineData("(+/−2)x²=[(-2)²=|4.]")]
    [InlineData("8yˣ+/−2=[8^-2=|0.015625]")]
    [InlineData("+/−2yˣ2=[-2^2=|-4.] +/−(2)x²=[-(2)²=|-4.]")]
    [InlineData("2yˣ+/−2yˣ2=[2^-2^2=|0.0625]")]
    [InlineData("+/−√4×3=[-√4×3=|-6.] √+/−4=[Error 2|]")]
    [InlineData("3ˣ√+/−8=[3x√-8=|-2.] sin+/−30=[sin-30=|-0.5]")]
    [InlineData("+/−3n!=[-3!=|-6.] +/−5nCr2=[Error 2|]")]
    public void MinusSign(string steps) => Keys.Check("Own choice: minus sign and power", steps);

    /// <summary>REQ-11.</summary>
    [Theory]
    [InlineData("100+200+10%[330.]")]
    [InlineData("10+200×5%[20.]")]
    [InlineData("25%[25%|0.25]")]
    [InlineData("200−50×2%[199.] 10×20+50%[300.] 2×3×50%[3.]")]
    [InlineData("200+(5+5)%[220.] 200×(5+5%[20.] (100+10)%[1.1] (3+(4×5%[0.23]")]
    [InlineData("√100+10%[11.] 200+√100%[220.] 2√100%[0.2]")]
    [InlineData("5÷0%[Error 2|] ◀[5_÷0|0.]")]
    [InlineData("5+%[Error 1|] ◀[5+_|0.]")]
    public void Percent(string steps) => Keys.Check("Own choice: percent", steps);

    /// <summary>REQ-11: a percentage is rounded only once, so all 14 digits are right.</summary>
    [Fact]
    public void PercentIsRoundedOnce() =>
        Keys.Check("M: 14 digits", "1+1 Exp +/−11%[1.] −1=[1. -13]");

    /// <summary>REQ-11.</summary>
    [Theory]
    [InlineData("DRG sin π=[sinπ=|0.]{RAD}")]
    [InlineData("DRG tan(π÷2)=[Error 2|] ◀[_tan(π÷2)|0.]")]
    [InlineData("DRG cos(π÷2)=[0.] cos π=[-1.] sin(3π÷2)=[-1.] tan(5π)=[0.] sin+/−π=[0.]")]
    [InlineData("DRG sin 3.141592653=[5.897932385 -10]")]
    [InlineData("sin 180=[0.] cos 90=[0.] cos 270=[0.] tan 45=[1.] tan 225=[1.] sin 390=[0.5] cos 120=[-0.5] cos 300=[0.5]")]
    [InlineData("DRG DRG sin 200=[0.] cos 100=[0.] tan 50=[1.] tan 150=[-1.] tan 100=[Error 2|]")]
    public void ExactAngles(string steps) => Keys.Check("Own choice: exact angles", steps);

    /// <summary>REQ-11: the key π and each step are rounded, so these angles are only almost a multiple.</summary>
    [Fact]
    public void CalculatedMultiplesOfPiAreExactAngles()
    {
        const string source = "Own choice: exact angles";
        Keys.Check(source, "DRG sin(17π)=[0.] cos(7π÷2)=[0.] tan(7π÷2)=[Error 2|]");
        for (var k = 1; k <= 99; k++)
        {
            Keys.Check(source, $"DRG sin({k}π)=[0.]");
            if (k % 2 == 1)
            {
                Keys.Check(source, $"DRG tan({k}π÷2)=[Error 2|]");
            }
        }
    }

    /// <summary>REQ-11.</summary>
    [Theory]
    [InlineData("(+/−8)yˣ(1÷3)=[-2.] (+/−32)yˣ0.2=[-2.] (+/−2)yˣ3=[-8.] (+/−2)yˣ+/−2=[0.25]")]
    [InlineData("(+/−3)yˣ0=[1.] (+/−8)yˣ+/−(1÷3)=[-0.5]")]
    [InlineData("0.5ˣ√(+/−3)=[9.] (1÷3)ˣ√(+/−2)=[-8.] 3ˣ√(+/−8)=[-2.]")]
    [InlineData("³√+/−27=[-3.] ³√0=[0.]")]
    public void RootsOfNegativeNumbers(string steps) => Keys.Check("Own choice: roots of negative numbers", steps);

    /// <summary>REQ-11, REQ-15.</summary>
    [Theory]
    [InlineData("44+37=[81.] √=[√ANS=|9.]")]
    [InlineData("44+37= sin⁻¹=[Error 2|] ◀[_sin⁻¹ANS|0.]")]
    [InlineData("44+37= √%[√ANS%|0.09] ON/C √ STO A[√ANS⇒A|0.3]")]
    [InlineData("2+√=[Error 1|] ◀[2+√_|0.]")]
    [InlineData("√sin=[Error 1|] ◀[√sin_|0.]")]
    [InlineData("√)=[Error 1|] ◀[√_)|0.]")]
    public void MissingArgument(string steps) => Keys.Check("Own choice: function without an argument", steps);

    /// <summary>REQ-12: an example for each group; the limits are in <see cref="FunctionLimitTests"/>.</summary>
    [Theory]
    [InlineData("tan 90=[Error 2|] ◀[_tan90|0.]")]
    [InlineData("1+√(2−3)=[Error 2|] ▶[1+_√(2−3)|0.]")]
    [InlineData("5+70n!=[Error 2|] ◀[5+70_!|0.]")]
    [InlineData("5+0yˣ0=[Error 2|] ◀[5+0_^0|0.]")]
    [InlineData("0ˣ√5=[Error 2|] ◀[0_x√5|0.]")]
    [InlineData("3nPr4=[Error 2|] ◀[3_P4|0.]")]
    [InlineData("0x⁻¹=[Error 2|] ◀[0_⁻¹|0.]")]
    [InlineData("archyp cos 0=[Error 2|] ◀[_cosh⁻¹0|0.]")]
    public void ErrorPointsToTheFunction(string steps) =>
        Keys.Check("M Errors: Error 2; own choice: place of the error", steps);

    /// <summary>REQ-13, table [5].</summary>
    [Theory]
    [InlineData("M [5], G p. 6", "90 DRG▶[90▶RAD|1.570796327]{RAD} DRG▶[ANS▶GRAD|100.]{GRAD} DRG▶[ANS▶DEG|90.]{DEG}")]
    [InlineData("M [5]", "sin⁻¹0.8=[sin⁻¹0.8=|53.13010235] DRG▶[0.927295218]{RAD} DRG▶[59.03344706]{GRAD} DRG▶[53.13010235]{DEG}")]
    [InlineData("M Menus: DRG", "DRG{RAD} DRG{GRAD} DRG{DEG}")]
    [InlineData("Own choice: DRG keeps the number", "1+2 DRG[1+_|2.]{RAD} =[3.] DRG[1+2=|3.]{GRAD} ▲[1+2=|3.]")]
    [InlineData("M Playback: a conversion clears the stored equations", "1+2= 90 DRG▶{RAD} ON/C ▲[|0.]")]
    [InlineData("Decision: DRG▶ with a cleared display uses ANS", "90=ON/C DRG▶[ANS▶RAD|1.570796327]")]
    [InlineData("M [16]; the unit stays after an error", "DRG 2 Exp 98 DRG▶[Error 2|]{RAD} ◀[2E98_|0.]")]
    public void AngularUnits(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-13, table [11].</summary>
    [Theory]
    [InlineData("M [11]", "6,4→rθ[r=|7.211102551] ←,→[θ=|33.69006753] ←,→[r=|7.211102551] RCL X[X=|7.211102551] RCL Y[Y=|33.69006753]")]
    [InlineData("M [11]", "14,36→xy[x=|11.32623792] ←,→[y=|8.228993532] ←,→[x=|11.32623792] RCL X[11.32623792] RCL Y[8.228993532]")]
    [InlineData("G p. 25", "7,3→rθ[7.615773106] ←,→[23.19859051]")]
    [InlineData("G p. 25", "7.6,23.2→xy[6.985428578] ←,→[2.993958513]")]
    [InlineData("Rule of G p. 5", "6,[6,_|0.] 4[6,_|4.] →rθ ◀[6,4_|0.]")]
    [InlineData("Decision: the value in the display goes into ANS", "6,8→rθ[10.] ×2=[ANS×2=|20.] 6,8→rθ ←,→[53.13010235] ×2=[106.2602047]")]
    [InlineData("M: conversion in the unit of the calculator", "DRG DRG 0,5→rθ[5.] ←,→[100.] 5,100→xy[0.] ←,→[5.]")]
    [InlineData("Own choice: range of θ", "+/−1,0→rθ ←,→[180.] +/−1,+/−1→rθ ←,→[-135.] 0,+/−1→rθ ←,→[-90.] 0,0→rθ[0.] ←,→[0.]")]
    [InlineData("M: calculated coordinates", "3×2,√16→rθ[7.211102551] (1+2,4→rθ[Error 1|] ◀[(1+2_,4|0.]")]
    [InlineData("M Errors: Error 1", "2→rθ[Error 1|] ◀[2_|0.]")]
    [InlineData("Own choice: Error 1", "6,4=[Error 1|] ◀[6_,4|0.] ON/C 6,4,2→xy[Error 1|] ◀[6,4_,2|0.] ON/C 6,→xy[Error 1|] ◀[6,_|0.]")]
    [InlineData("Own choice: , continues with ANS", "3+3= ,4→rθ[7.211102551] ◀[ANS,4_|0.]")]
    [InlineData("Own choice: ←,→ only after a conversion", "6,4→rθ ON/C ←,→[|0.] 6+4=←,→[6+4=|10.] 6,4→rθ ◀ ←,→[6,4_|0.]")]
    [InlineData("M Playback: a conversion clears the stored equations", "1+2= 6,4→rθ ON/C ▲[|0.]")]
    [InlineData("M [16]", "+/−1,5→xy[Error 2|] ◀[-1,5_|0.] ON/C 9 Exp 99,9 Exp 99→rθ[Error 2|]")]
    public void Coordinates(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-15, table [7].</summary>
    [Theory]
    [InlineData("M [7]", "6+4=[10.] +5=[15.] 8×2=[16.] x²=[ANS²=|256.] 44+37=[81.] √=[9.]")]
    [InlineData("M Chain: also after ON/C", "44+37= ON/C √=[9.] ON/C x²=[81.]")]
    [InlineData("Own choice: continue with ANS", "1+2= x³=[ANS³=|27.] ³√=[3.] x⁻¹=[ANS⁻¹=|0.333333333] 1+2= n!=[ANS!=|6.] nPr2=[ANSP2=|30.] nCr28=[ANSC28=|435.]")]
    [InlineData("Own choice: continue with ANS", "1+2= yˣ2=[ANS^2=|9.] 1+2= ˣ√8=[ANSx√8=|2.]")]
    [InlineData("Own choice: a new equation", "1+2= sin 30=[sin30=|0.5] π=[π=|3.141592654] ALPHA ANS×2=[ANS×2=|6.283185307]")]
    [InlineData("M Playback: a chain clears the stored equations", "1+2= x²= ON/C ▲[|0.]")]
    public void Chain(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-04: only + − × ÷ are repeated, and only by =.</summary>
    [Theory]
    [InlineData("34+57= 9x²= 45=[45+K=|102.]")]
    [InlineData("34+57= √(1+3)= 45=[45+K=|102.] 2yˣ3= 45=[102.] 200×5% 45=[102.]")]
    [InlineData("34+57= sin 30×2= 4=[K×4=|2.]")]
    [InlineData("34+57= 45 STO A[45⇒A|45.] 45%[45%|0.45]")]
    [InlineData("9x²= 45=[45=|45.]")]
    public void Constant(string steps) => Keys.Check("Own choice: constant", steps);

    /// <summary>REQ-16, table [12].</summary>
    [Theory]
    [InlineData("M [12]", "SETUP 0 0 SETUP 1 1 5÷9=[0.6] ×9=[5.0] 5÷9= MDF[5÷9=|0.6] ×9=[5.4]")]
    [InlineData("Own choice: MDF takes a cut number", "2÷3=[0.666666666] MDF[0.666666666] −0.666666666=[0.]")]
    [InlineData("Own choice: MDF with an exponent and a sign", "+/−2 Exp +/−20÷3=[-6.666666667 -21] MDF +6.666666667 Exp +/−21=[0.]")]
    [InlineData("Own choice: MDF with high strokes", "10000÷3=MDF[3'333.333333] −3333.333333=[0.] 1−1=MDF[0.]")]
    [InlineData("Own choice: MDF after a conversion", "6,4→rθ MDF −7.211102551=[0.] 6,4→rθ MDF ←,→[θ=|33.69006753]")]
    [InlineData("Own choice: MDF without a result", "2÷3=ON/C MDF[|0.] −0.666666666=[6.6667 -10] 5MDF[5.] ON/C 5=▲ MDF[5=|5.]")]
    [InlineData("Own choice: MDF after RCL", "2÷3 STO A 5+0= RCL A MDF[A=|0.666666666] ON/C +0=[5.]")]
    public void Modify(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-17.</summary>
    [Theory]
    [InlineData("0", "RAN", 1000, "0.", "0.999")]
    [InlineData("1", "DICE", 6, "1.", "6.")]
    [InlineData("2", "COIN", 2, "0.", "1.")]
    [InlineData("3", "INT", 100, "0.", "99.")]
    public void RandomNumbers(string item, string name, int count, string smallest, string largest)
    {
        const string source = "M Random Function; upper line: decision";
        var requests = new List<int>();
        var isLargest = false;
        var calculator = new El531thCalculator(limit =>
        {
            requests.Add(limit);
            return isLargest ? limit - 1 : 0;
        });

        Keys.Check(calculator, source, $"RANDOM {item} ENT[{name}|{smallest}]");
        isLargest = true;
        Keys.Check(calculator, source, $"ENT[{name}|{largest}] ON/C[|0.] RCL Y[Y=|{largest}]");
        Assert.Equal([count, count], requests);
    }

    /// <summary>REQ-17.</summary>
    [Theory]
    [InlineData("Own choice: menu", "RANDOM[_RAN DICE|0   1]{DEG ▼} ▼[_COIN INT|2    3]{DEG ▲} ▶[COIN _INT|2    3] ENT[INT|0.]")]
    [InlineData("Own choice: a digit selects, ENT starts", "RANDOM 1[RAN _DICE|0   1] 3[COIN _INT|2    3] 7[COIN _INT|2    3] ENT[INT|0.]")]
    [InlineData("M: ON/C leaves the menu", "1+2 RANDOM ON/C[1+_|2.] =[3.] ▲[1+2=|3.]")]
    [InlineData("M: ON/C ends RANDOM; own choice: ANS stays", "3+4= RANDOM ENT[RAN|0.]{DEG} ON/C[|0.] ▲[|0.] +1=[8.]")]
    [InlineData("Own choice: only ENT, ON/C, and the keys that clear", "RANDOM ENT 5 + ◀ ▲ DEL SETUP 0[RAN|0.] MODE[_NORMAL STAT|0      1] ON/C[RAN|0.] CA[|0.] 5=[5=|5.]")]
    public void Random(string source, string steps) => Keys.Check(source, steps);

    [Fact]
    public void SourceOfRandomNumbersIsRequired() =>
        Assert.Throws<ArgumentNullException>(() => new El531thCalculator(null!));

    /// <summary>REQ-11.</summary>
    [Theory]
    [InlineData("Own choice: hyp", "hyp{HYP DEG} tan{DEG} 0=[tanh0=|0.]{DEG} hyp hyp{DEG} hyp 5[5.]{DEG ▲}")]
    [InlineData("Own choice: hyp", "archyp{2ndF HYP DEG} sin{DEG} 0=[sinh⁻¹0=|0.] archyp cos 1=[cosh⁻¹1=|0.] hyp ON/C[|0.]{DEG ▲} hyp 2ndF{2ndF DEG ▲} sin 1=[sin⁻¹1=|90.]")]
    [InlineData("Own choice: cursor and DEL", "2sin 30=◀◀◀[2sin_30|0.] ◀[2_sin30|0.] DEL[2_30|0.] √[2√_30|0.] ◀ DEL[2_30|0.] =[K×230=|460.]")]
    [InlineData("Own choice: cursor and DEL", "2+tan⁻¹ DEL[2+_|0.] 1=[3.]")]
    [InlineData("M: overwriting changes the data under the cursor", "INS sin 30=▶ cos[cos_30|0.]")]
    [InlineData("Own choice: playback of %", "125+10% 3+4= ▲[125+10%|137.5] ◀[125+10_|0.] =[135.]")]
    [InlineData("M Playback: no value is stored or converted", "√4= ▲ ▲[√4=|2.] ON/C ▲[√4=|2.]")]
    public void Editing(string source, string steps) => Keys.Check(source, steps);

    /// <summary>REQ-09. A function waits only if something above it follows.</summary>
    [Fact]
    public void PendingFunctionsCount()
    {
        const string source = "M Error 3; count and place: own choice";
        static string Repeat(string keys, int count) => string.Concat(Enumerable.Repeat(keys, count));
        Keys.Check(source, Repeat("√", 25) + "1=[1.]");
        Keys.Check(source, Repeat("√", 26) + "1=[Error 3|] ◀[←√√√√√√√√√√√_√→|0.]");
        Keys.Check(source, Repeat("√", 25) + "1x²=[Error 3|]");
        Keys.Check(source, Repeat("1+(", 9) + "1+2x²=[14.]");
        Keys.Check(source, Repeat("1+(", 10) + "1+2x²=[Error 3|]");
    }

    /// <summary>REQ-09. Each sign of a form is a character.</summary>
    [Fact]
    public void FunctionsCountForError4()
    {
        var calculator = Keys.Create();
        for (var i = 0; i < 28; i++)
        {
            calculator.Press(El531thKey.Hyperbolic);
            calculator.Press(El531thKey.Sine);
        }

        // 28 × 4 characters and 10 × 3; hyp is not needed.
        for (var i = 0; i < 10; i++)
        {
            calculator.Press(El531thKey.Tangent);
        }

        Keys.Check(calculator, "Own choice: a form counts its characters", "[←antantantan_|0.] √[Error 4|]");
    }
}
