# Calcseum

One app for several real pocket calculators. Each model has its own display, its own keys, and its own way of calculating, and you switch between them.

Every operating system brings a calculator app, but it is always the same calculator. Calcseum brings real models to your screen. [Why Calcseum exists](MOTIVATION.md) says more.

**[Download](https://github.com/dmaginas/Calcseum/releases/latest)** for Windows, Linux, and macOS: unpack the file of your system and start the app, see [Packages](#packages). Nothing has to be installed.

> Status: version 1.1.0. Six models are complete, with all of their keys and switches, in the desktop app and in the web version: the HP-35, the Texas Instruments Datamath II, the Casio MG-880, the Sharp EL-531TH, the Casio CFX-400, and the TI-30X Plus MathPrint. The HP 48GX is in work.

The HP-35 from 1972 is a simulator. It behaves like the original (stack, keys, display format, errors) but calculates with modern mathematics, so the last digits can differ. If you supply [a ROM file](#rom-file), an emulator of the original processor runs the original program at its original speed instead. The Datamath II (TI-2500 II) from 1974 is a simulator too, with 8 digits that are cut and not rounded, constants, and percent. The MG-880 from 1980 is a simulator too, with 8 digits, constants, percent, a memory, the game Digital Invader, and a melody mode. Its tones are calculated; there is no recording. The EL-531TH, a scientific school calculator of the 2010s, is a simulator too. It calculates with 14 digits and shows 10. The [HP 48GX](#hp-48gx) from 1993 is in work: it is an emulator that needs a ROM file of yours. It calculates, beeps, loads and saves objects as files, and takes memory cards. The [Casio CFX-400](#casio-cfx-400), a watch of the 1980s with a scientific calculator, is a simulator with the time, an alarm, a stopwatch, a scientific mode that calculates with 12 digits and shows 8, and a mode for other number bases. The [TI-30X Plus MathPrint](#ti-30x-plus-mathprint) of 2018 is a simulator that shows fractions, roots, and powers as in a textbook, calculates with 13 digits, keeps roots and multiples of π exact, calculates with complex numbers, calculates and converts in HEX, BIN, and OCT with bitwise operators, calculates with angles in degrees, radians, and grads, has logarithms to any base and powers of e and 10, calculates sums, products, prime factors, factorials, combinations, and permutations, gives random numbers, stores values in eight variables, repeats a stored operation, evaluates an expression for values that it asks for, knows 20 physical constants, converts units, keeps data in three lists, sorts, fills, and sums them, calculates their statistics and the normal, binomial, and Poisson distribution, shows results in scientific or engineering notation or with fixed decimals, and has the one-line entry Classic too. More models follow later. This repository contains no ROMs.

A [web version](#web-version) for computers and phones has all four models too.

| Path | Content |
|---|---|
| [src/Calcseum.App](src/Calcseum.App) | The app: it finds the models, shows one of them, and knows none of them |
| [src/Calcseum.Plugins](src/Calcseum.Plugins) | What a model has to offer to the app |
| [src/Calcseum.Hp35.Plugin](src/Calcseum.Hp35.Plugin) | The HP-35 as a plugin: drawing, keys, and computer keyboard |
| [src/Calcseum.Hp35](src/Calcseum.Hp35) | The two engines of the HP-35, simulator and emulator, without a user interface |
| [src/Calcseum.Datamath.Plugin](src/Calcseum.Datamath.Plugin) | The Datamath II as a plugin: drawing, keys, and computer keyboard |
| [src/Calcseum.Datamath](src/Calcseum.Datamath) | The engine of the Datamath II without a user interface |
| [src/Calcseum.CasioMg880.Plugin](src/Calcseum.CasioMg880.Plugin) | The MG-880 as a plugin: drawing, keys, computer keyboard, and the file with the high score |
| [src/Calcseum.CasioMg880](src/Calcseum.CasioMg880) | The engine of the MG-880, calculator, game, and melody mode, without a user interface; it reports its tones |
| [src/Calcseum.SharpEl531th.Plugin](src/Calcseum.SharpEl531th.Plugin) | The EL-531TH as a plugin: drawing, keys, and computer keyboard |
| [src/Calcseum.SharpEl531th](src/Calcseum.SharpEl531th) | The engine of the EL-531TH without a user interface |
| [src/Calcseum.Hp48gx.Plugin](src/Calcseum.Hp48gx.Plugin) | The HP 48GX as a plugin, in work: drawing, keys, computer keyboard, the tones of its beeper, and the file with the memory |
| [src/Calcseum.Hp48gx](src/Calcseum.Hp48gx) | The engine of the HP 48GX, an emulator without a ROM or a user interface: memory, hardware registers, timers, display, and keys around the Saturn processor. [Its document](_bmad-output/epic-hp-48gx/hp48gx-hardware.md) has the rules and their sources |
| [src/Calcseum.CasioCfx400.Plugin](src/Calcseum.CasioCfx400.Plugin) | The CFX-400 as a plugin: drawing, keys, buttons, computer keyboard, the tones of its alarm and its stopwatch, and the file with what the watch keeps |
| [src/Calcseum.CasioCfx400](src/Calcseum.CasioCfx400) | The engine of the CFX-400, time, scientific, base-n, alarm, and stopwatch mode, without a user interface; it reports its tones |
| [src/Calcseum.Ti30xPlus.Plugin](src/Calcseum.Ti30xPlus.Plugin) | The TI-30X Plus as a plugin: drawing, keys, computer keyboard, its display of dots, and the file with what it keeps |
| [src/Calcseum.Ti30xPlus](src/Calcseum.Ti30xPlus) | The engine of the TI-30X Plus without a user interface: the entry in MathPrint and in Classic, its layout in our own dot font, exact fractions, roots, and multiples of π, the trigonometric and hyperbolic functions, logarithms, sums, products, number functions, combinations, and random numbers, the eight variables, the data editor with its three lists, their formulas, sorts, sequences, and sums, the statistics of one or two of them, nine regressions, seven functions of the normal, binomial, and Poisson distribution, complex numbers, the number bases HEX, BIN, and OCT with their bitwise operators, the functions f(x) and g(x) with their table, the stored operation, the evaluation of expressions, 20 physical constants, 40 conversions of units, and the menus MODE, math, RANDOM, COMPLEX, and that of the number bases. [Its document](_bmad-output/epic-ti30x-plus/ti30x-behaviour.md) has the rules and their sources |
| [src/Calcseum.Sound](src/Calcseum.Sound) | The sound output that the plugins share: tones of a square wave, and the sound libraries of Windows, Linux, and macOS. The MG-880, the HP 48GX, and the CFX-400 use it |
| [src/Calcseum.Saturn](src/Calcseum.Saturn) | The Saturn processor of several HP calculators, without a memory, a ROM, or a user interface. The HP 48GX uses it. [Its document](_bmad-output/epic-hp-48gx/hp48gx-processor.md) has the instructions and their sources |
| [web](web) | The web version: the app in `src`, and the built-in TI-Datamath with its engine and its drawing in `models`. All other web models, also the HP-35, the MG-880, the EL-531TH, the CFX-400, and the TI-30X Plus, are in the repository [calcseum-models](https://github.com/dmaginas/calcseum-models) |
| [BUILD.md](BUILD.md) | How to build, test, and package the app, and how to build and upload the web version |
| [docs/plugin-guide.md](docs/plugin-guide.md) | How to write a calculator of your own, outside of this repository |
| [tests](tests) | Tests of all parts; each behaviour names its source. `Calcseum.Test.Plugin` is a model only for the tests. `cases` has the test cases that the web version uses too |
| [_bmad-output/forge-calculator-models](_bmad-output/forge-calculator-models/forge-calculator-models.md) | What is decided, what was rejected, and what is still open |
| [docs/vision](docs/vision/Technical_Concept_Universal_Calculator_CEP.md) | Long-term technical concept, with the [German original](docs/vision/Technisches_Konzept_Universal_Calculator_CEP.md); not the scope of the first version |

## Build and run

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```sh
dotnet build Calcseum.slnx
dotnet test Calcseum.slnx
dotnet run --project src/Calcseum.App
```

[BUILD.md](BUILD.md) says more: the tests of single models, the packages for Windows, Linux, and macOS, and what helps if something fails.

You can also write a model outside of this repository, only with the package. The [plugin guide](docs/plugin-guide.md) shows how, with a complete example.

## Use

Right-click the calculator to choose a model; the menu marks the current one. The grey line below the models names the engine that calculates. A model that you choose is switched on and has no earlier numbers; only the [HP 48GX](#hp-48gx) goes on where it was. The app starts with the model shown last, at the first start with the HP-35. `--model` on the command line chooses another one, in upper or lower case:

```sh
Calcseum.exe --model HP-35
Calcseum.exe --model TI-Datamath
Calcseum.exe --model "Casio MG-880"
Calcseum.exe --model "Sharp EL-531TH"
Calcseum.exe --model "HP 48GX"
Calcseum.exe --model "Casio CFX-400"
Calcseum.exe --model "TI-30X Plus MathPrint"
```

If there is no model with this name, a message lists the available ones.

Only the calculator is visible, without a window around it. Drag its case to move it, turn the mouse wheel with Ctrl to change its size, and right-click it to reset the size, minimize, or close it.

A model can have entries of its own in the menu, below the line that names its engine, such as Load object… and Save object… of the [HP 48GX](#objects-as-files), and submenus such as its slots for [memory cards](#memory-cards). An entry that works with a file shows a file selection first. If the model refuses, a message says why.

A model with sound has the entry `Sound` in the menu. It turns the sound off and on, and the choice counts for all models and also after a new start of the app. If the computer cannot play sound, everything else works.

### HP-35

The switch at the top left turns the HP-35 off and on. It is on when the app starts. Switching it off clears the stack and the memory. It does not close the app.

The mouse presses all keys. These also work on the computer keyboard:

| Computer keyboard | Calculator key |
|---|---|
| 0 to 9, also on the number pad | the digit |
| . or , | decimal point |
| + − * / | + − × ÷ |
| Enter | ENTER↑ |
| Backspace | CLx |
| Delete | CLR |
| E | EEX |
| N | CHS |
| P | π |

#### ROM file

Without a ROM file, the simulator calculates. With one, the emulator runs the original program of the HP-35. Calcseum contains no ROM, and you need the right to use the one that you supply.

Put the file into a folder `rom` in the folder of the plugin, with the name `hp-35.rom`: `plugins/hp-35/rom/hp-35.rom`. It is a text file with 768 words, one in each line: address, colon, word, both octal. The addresses ascend, and the largest word is 1777. Empty lines do not count. An invented example of one line:

```text
0003:1017
```

The app reads the file each time the HP-35 is switched on. After you add, change, or remove it, turn the switch off and on again. The emulator is tested with version 2 of the original program, which has a known bug: `2.02 ln e^x` shows `2.` and not `2.02`.

The menu shows which engine runs. While the HP-35 is off, it shows the one that ran last.

| Line in the menu | Meaning |
|---|---|
| `Emulator: rom/hp-35.rom` | The original program runs |
| `Simulator: no file rom/hp-35.rom` | There is no file with this name at this place |
| `Simulator: rom/hp-35.rom has 767 words instead of 768` | Words are missing, for example because the file was cut short |
| `Simulator: rom/hp-35.rom has more than 768 words` | There are too many words |
| `Simulator: rom/hp-35.rom, line 5 is not valid` | This line does not have the form above, its word is too large, or its address is not higher than the one before |
| `Simulator: rom/hp-35.rom cannot be read` | Another program has locked the file, or you have no permission to read it |

### TI-Datamath

The small slider in the left edge of the case, near the top, turns the Datamath off and on: up is on. It is on when the model appears. While it is off, the display is dark and the keys do nothing. Switching it on again starts with `0.` and without earlier numbers.

C clears everything, CE only the number that you are typing. If a result is too large or a divisor is zero, a C appears at the left end of the display, or an E for a negative number. Then only C and CE work; CE removes the sign and keeps the number.

The mouse presses all keys. All of them also work on the computer keyboard:

| Computer keyboard | Calculator key |
|---|---|
| 0 to 9, also on the number pad | the digit |
| . or , | decimal point |
| + − * / | + − × ÷ |
| % | % |
| Enter or = | = |
| Backspace | CE |
| Delete | C |

### Casio MG-880

The switch at the left has three positions. Click on an oval, or on the left, middle, or right part of the black slot, to move it there. "Calcseum" stands in the place of the logo, and the label AUTO POWER-OFF is only part of the drawing: the MG-880 does not switch itself off.

- **OFF:** the display is dark, and the keys do nothing. Switching off clears the calculation and the memory. The high score stays.
- **♪** (the orange oval): the [melody mode](#melody-mode). The calculation stays when you move the switch between ♪ and CAL.
- **CAL:** the calculator and the game. The MG-880 starts here. Moving the switch ends a running game without a new high score.

The mouse presses all keys. All of them also work on the computer keyboard, but the switch needs the mouse:

| Computer keyboard | Calculator key |
|---|---|
| 0 to 9, also on the number pad | the digit |
| . or , | decimal point, AIM in the game |
| + | +, FIRE in the game |
| − * / | − × ÷ |
| % | % |
| Enter or = | = |
| Backspace | C |
| Delete | AC |
| G | the blue key: GAME, and MELODY in the melody mode |
| R | MR |
| M | M+ |
| N | M− |

A key that you hold down counts once. In the melody mode, its note lasts as long as you hold it.

#### Calculator

The keys work in the order in which you press them: `1 + 2 ÷ 3 × 4 − 5.5 =` shows `-1.5`. The display has 8 digits, or 7 and a minus sign. Digits that do not fit are cut and not rounded.

- **Constant:** press an operation key twice, and its number stays for further calculations. `23 + + 12 =` shows `35.`, then `45 =` shows `68.` The sign K is lit meanwhile.
- **Percent:** `200 × 5 %` shows `10.`, and + or − then adds it to 200 or takes it away. `30 ÷ 60 %` shows how many percent 30 is of 60. `120 + 25 %` shows the price of which 25 % are the profit, and − then the profit. `12 − 10 %` shows the change from 10 to 12 in percent.
- **Memory:** M+ and M− finish the calculation and add the result to the memory or take it away. MR shows the memory. The sign M is lit while the memory is not 0.
- **Clearing:** C clears the number that you are typing, and after an operation key or = the whole calculation. AC clears everything, also the memory.
- **Error:** if a result is too large or a divisor is zero, an `E` appears at the left end of the display, and only AC works.

#### Game

GAME, the blue key, starts the game and clears the calculation and the memory. A hit, a miss, a UFO, a cleared round, and a lost life have different tones. The display shows the high score, then `16-30` for 16 invaders and 30 shots, and then round 1. The left digit is your sight, the bars beside it are your three lives, and the invaders come from the right.

- AIM counts the sight up: 0 to 9, then `n`, then 0 again.
- FIRE removes an invader that equals the sight, the left one if there are several. The further left it is, the fewer points it brings: 60 to 10.
- When the digits hit in a round add up to 10, 20, 30, and so on, a UFO `n` follows. It brings 300 points more.
- If an invader passes the last place on the left, you lose a life, and the invaders that you have not hit come again.
- A round ends when all 16 invaders are hit. The next one is faster. After 9 rounds comes stage 2, where the invaders start one place further left and bring 100 to 20 points.
- The game is over without lives, or after 30 shots in a round. GAME starts a new one, and AC leads back to the calculator with `0.` and an empty memory; AC during a game ends it without a new high score.

The high score stays after the app is closed. It is in the file `%LOCALAPPDATA%\Calcseum\casio-mg-880-high-score.txt`; delete the file while the app is closed to start with 0 again.

#### Melody mode

The keys `.` and 0 to 9 play notes from La to Re, and 1 to 8 are a scale from Do to Do. A note lasts as long as you hold its key, and it fades. The other keys play a short blip. All of them calculate meanwhile, so the scale shows `12345678.`

MELODY, the blue key, plays "When the Saints Go Marching In" again and again, and the display shows three bars. MELODY, AC, a note key, or the switch stops it.

#### Sound on the operating systems

| System | Sound output | State |
|---|---|---|
| Windows | `winmm`, part of Windows | measured |
| Linux | ALSA, the library `libasound.so.2`; most desktops have it, on Debian and Ubuntu it is in the package `libasound2` or `libasound2t64` | measured in a container, and heard on Ubuntu 26.04 LTS in a virtual machine |
| macOS | AudioToolbox, part of macOS | not tested, because no Mac was available |

There is a package only for Windows; on the other systems, start the app from the source. Without the library, the MG-880, the HP 48GX, and the CFX-400 work silently. After 30 seconds of silence, the app closes the sound output. The next tone then comes a moment later. If you let its key go before that, you hear the note only briefly.

### Sharp EL-531TH

The mouse presses all keys and the small RESET switch beside DEL. "Calcseum" stands in the place of the logo. These also work on the computer keyboard:

| Computer keyboard | Calculator key |
|---|---|
| 0 to 9, also on the number pad | the digit |
| . or , | decimal point |
| + − * / ( ) | + − × ÷ ( ) |
| Enter or = | = |
| Arrow keys | ◀ ▶ ▲ ▼ |
| Backspace | DEL |
| Delete | ON/C |
| Home | HOME |
| Tab | 2ndF; in the web version Z, see below |
| Space | ALPHA |
| A, B, C, D, F | yˣ, √, x², x³, ln: the keys with these green letters |
| E | Exp; in HEX and while ALPHA is lit, log, the key with the green E |
| X, Y, M | RCL, STO, M+: the keys with these green letters |
| S, O, T, H | sin, cos, tan, hyp |
| L | log |
| P | π |
| N | +/− |

A key that you hold down counts once. MODE, SET UP, DRG, a b/c, D°M'S, and RESET need the mouse.

Enter a whole equation and press =. The upper line shows the equation, the lower one the number that you are typing or the result. × and ÷ come before + and −, and `2(1+2)` multiplies without ×, even before ÷: `6÷2(1+2)=` shows `1.` 2ndF chooses the orange label above a key, ALPHA the green one. Of the green labels, the memories A to F, X, Y, M, and ANS work, in a number base also NOT, AND, OR, XOR, and XNOR, and in the statistics mode their values.

- **Correct:** ◀ and ▶ move the cursor, also after a result. DEL deletes the character at the cursor, or the last one at the end. 2ndF INS changes between inserting (a triangle as cursor) and overwriting (a rectangle).
- **Earlier equations:** ▲ and ▼ show them with their results, 2ndF ▲ the oldest one. Together they have at most 142 characters.
- **Go on with a result:** an operation continues with it; the equation then begins with `ANS`. This clears the earlier equations.
- **Constant:** after a result, enter only a number and press =. The last operation is repeated: `34+57=` shows `91.`, then `45=` shows `102.` The constant is shown as K. ON/C ends it.
- **Functions:** enter them as you write them: `sin 60 =`, `√ 49 =`, `8 x³ =`, `2 yˣ 4 =`, `4 2ndF ˣ√ 81 =`. hyp and 2ndF arc hyp come before sin, cos, or tan. `2sin30` multiplies without ×. +/− before a power belongs to the result: `-2²` is −4, `(-2)²` is 4. After a result, `√ =` calculates its root.
- **Angles:** DRG changes the unit: DEG, RAD, GRAD. 2ndF DRG▶ also converts the number to the next unit.
- **Percent:** 2ndF % ends the equation instead of =: `500×25%` shows `125.`, `500+25%` shows `625.`
- **Memories:** STO and a green letter store the result, RCL and the letter show it, ALPHA and the letter enter it into the equation: `56 STO A`, then `ALPHA A ÷ 2 =`. M+ and 2ndF M− add to the memory M and subtract from it. ON/C STO M clears it.
- **Coordinates:** separate the two values with 2ndF `,` and convert them with 2ndF →rθ or →xy: `6 , 4 →rθ` shows r, and 2ndF ←,→ then shows θ. X and Y keep both values.
- **Fractions:** a b/c separates the parts, and the display shows them with `r`: 3 a b/c 1 a b/c 2 is `3r1r2`, 3 1/2. `3r1r2+4r3=` shows `4r5r6.` After a result, a b/c changes between fraction and decimal number, also for a result like `1.65`, and 2ndF d/c between mixed number and improper fraction. A fraction with more than 10 places is shown as a decimal number.
- **Times and angles in degrees, minutes, and seconds:** press D°M'S after the degrees and after the minutes: 12 D°M'S 39 D°M'S 18.05 is `12°39'18.05"`. The minutes and seconds may be left out. 2ndF ↔DEG calculates the equation and changes between time and decimal number. Time + time is a time, and so is time × number; time + number is a decimal number.
- **Number bases:** 2ndF ▶BIN (÷), ▶PEN (+), ▶OCT (−), ▶HEX (×), and ▶DEC (=) convert the number in the display, or calculate the equation first. With a cleared display they choose the base for the next number. The sign b, P, o, or H at the right shows it: `25 ▶BIN` is `11001` b. A base has only whole numbers: what is behind the decimal point is cut off at the end of the calculation. A negative number is a complement with 10 digits: −1 in BIN is `1111111111`.
- **Keys in a number base:** in HEX, the keys yˣ, √, x², x³, log, and ln are the digits A to F. hyp, sin, cos, tan, and π are NOT, AND, OR, XOR, and XNOR, without ALPHA before them, and +/− is NEG: `1011 AND 101 =` shows `1`. The decimal point, fractions, times, and functions have no effect. ON/C keeps the base; ▶DEC, CA, HOME, and MODE 0 lead back to decimal numbers.
- **Statistics:** MODE 1 and a digit choose what is calculated, and the sign STAT appears: 0 SD for single values, or a regression: 1 LINE `y=a+bx`, 2 QUAD `y=a+bx+cx²`, 3 EXP `y=a·e^(bx)`, 4 LOG `y=a+b·ln x`, 5 PWR `y=a·x^b`, 6 INV `y=a+b/x`. ▼ shows the items from 3 on. The choice clears the data; MODE 0 and HOME lead back to the normal mode.
- **Enter data:** in this mode, M+ is DATA and STO is (x,y). `95 DATA` enters a value, `75 (x,y) 3 DATA` three times 75. A regression takes x, y, and a frequency if you like: `21 (x,y) 40 (x,y) 3 DATA`. The display shows the number of data sets, and DATA again repeats the last one. Up to 100 numbers fit; a frequency counts too.
- **Correct data:** ▼ and ▲ show the data as X1, Y1, N1 (the frequency), X2, and so on. Type a new value and press DATA to replace the one that is shown, or press 2ndF CD (M+) to delete its set. ON/C first if you want to add a set instead.
- **Statistics values:** RCL and a green label show a value, ALPHA enters it into the equation: x̄, sx (with n − 1), σx (with n), n, the sums, and for a regression also the values of y, a, b, c, and r. `3 2ndF y'` estimates y for x = 3, `46 2ndF x'` x for y = 46. In QUAD there can be two values x'; 2ndF ←,→ changes between them.
- **Limits of the statistics mode:** the memories A to F, X, Y, and M, the number bases, and the earlier equations are not available.
- **Rounding:** 2ndF MDF changes the result to the number in the display, and the calculation goes on with it.
- **Random numbers:** 2ndF RANDOM, then 0 for 0 to 0.999, 1 for a die, 2 for a coin, or 3 for 0 to 99. = shows the first number and each further one. ON/C ends it.
- **Notation:** SET UP 0 and then 0 FIX, 1 SCI, 2 ENG, 3 NORM1, or 4 NORM2. SET UP 1 and a digit set the places after the decimal point for FIX, SCI, and ENG. ◀ ▶ and = choose an item too, and ON/C leaves the menu.
- **Clearing:** ON/C clears the equation. 2ndF CA, HOME, and MODE 0 also clear the earlier equations and all memories but M. 2ndF M-CLR 0 0 clears M too. RESET sets everything back, also the notation and the angular unit. 2ndF OFF makes the display empty; ON/C switches on again.

| Error | Cause |
|---|---|
| `Error 1` | The equation is not complete or not valid, or DATA has too few or too many values |
| `Error 2` | A division by zero, a number that is too large, a time outside the range (from 10000° on, or below 0°0'0.00001" but not 0), a number that the function does not take, a number outside the range of the number base, a statistics value that the data do not give, or data that do not suit the regression |
| `Error 3` | Too many parentheses and operations that wait for each other, or more than 100 numbers as data |
| `Error 4` | More than 142 characters |

After an error, ◀ or ▶ puts the cursor on its place, and ON/C clears the equation.

### HP 48GX

This model is in work. It calculates with the original program, has all 49 keys, [loads and saves objects as files](#objects-as-files), and takes [memory cards](#memory-cards) in its two slots. The [web version](#web-version) has it too, with the same drawing and computer keyboard, with [sound](#sound-in-the-web-version), objects as files, memory cards, and a memory that the browser keeps.

The beeper sounds as the program switches it: `BEEP`, the error beep, and the alarms. Its tones count in the time of the calculator, so `440 1 BEEP` is one second of the note A. Flag −56 set turns the error beep and `BEEP` off. `Sound` in the menu turns the tones off and on, as for the MG-880 ([sound on the operating systems](#sound-on-the-operating-systems)).

The mouse and the touch screen press all keys. A key stays down as long as you hold it, and you can hold several at the same time. "Calcseum" stands in the place of the logo.

#### Computer keyboard

All keys also work on the computer keyboard. One rule covers the letters: a letter presses the key beside which it stands in white. So after α, you simply type text.

| Computer keyboard | Calculator key |
|---|---|
| 0 to 9, also on the number pad | the digit |
| . or , | . |
| + − * / | + − × ÷ |
| A to F | the six menu keys below the display |
| G to X | the key with this white letter, for example S for SIN and N for STO |
| Y, Z | +/−, EEX |
| ' | ' |
| Space | SPC |
| Enter | ENTER |
| Backspace, Delete | ⬅, DEL |
| Arrow keys | ◀ ▶ ▲ ▼ |
| Page Up, Page Down | left shift ↰, right shift ↱ |
| Home | α |
| Esc | ON, CANCEL |

Upper and lower case are the same. A computer key holds its key as long as it is down, so Esc and C together are ON-C, which stops the program and clears the stack. With Ctrl, Alt, or the Windows key, nothing happens.

An example from the User's Guide: `4.7`, Enter, `2.1`, W shows `25.7872779682`, which is 4.7 to the power of 2.1. W is the key yˣ.

#### ROM file of the HP 48GX

The HP 48GX is only an emulator. Without a ROM file, the display shows `ROM FILE MISSING`, and the keys do nothing. Calcseum contains no ROM, and you need the right to use the one that you supply.

Put the file into a folder `rom` in the folder of the plugin, with the name `hp-48gx.rom`: `plugins/hp-48gx/rom/hp-48gx.rom`. It has 524288 bytes, with the lower half of each byte first. The app only reads the file, each time the HP 48GX appears. After you add or change it, choose another model in the menu and then the HP 48GX again.

At the first start, the program asks `Try To Recover Memory?`. Press the key below `NO`, the last one of the first row. Wait two seconds before you go on: the program is still clearing its memory and forgets the keys of this time.

The menu shows whether the original program runs.

| Line in the menu | Meaning |
|---|---|
| `Emulator: rom/hp-48gx.rom, revision K` | The original program runs; the letter is its revision |
| `No program: no file rom/hp-48gx.rom` | There is no file with this name at this place |
| `No program: rom/hp-48gx.rom has 524287 bytes instead of 524288` | The file is too short or too long, or it has another form |
| `No program: rom/hp-48gx.rom is not a program of the HP 48GX` | The file has no text with the version of this model, for example because the halves of its bytes are exchanged |
| `No program: rom/hp-48gx.rom is damaged, its checksum is wrong` | At least one byte was changed |
| `No program: rom/hp-48gx.rom cannot be read` | Another program has locked the file, or you have no permission to read it |

#### Objects as files

The menu of the HP 48GX has two entries that exchange objects with the computer, for example programs of other authors.

- **Load object…** puts the object of a file on level 1 of the stack. Two kinds of files work, as the calculator receives them by its serial port: binary files, which start with `HPHP48-` and a letter, and text files, which start with a header such as `%%HP: T(3)A(D)F(.);`. The program of the calculator itself reads a text file, with the translation mode and the fraction mark of its header, and evaluates nothing: a text with one program gives this program, a text with several objects gives them as one program-like object, and a name stays a name.
- **Save object…** writes the object on level 1 into a binary file with the header `HPHP48-K`. The stack and the memory stay as they are. Saving as text is not possible.
- **When:** while the calculator calculates, for example during `4 WAIT`, or while a key is still held, the entry waits until the calculator waits for a key at the stack again. At a halted program (HALT) both entries work as at the stack, and CONT goes on. They are refused with a reason while a command line is open, while the calculator is off, and in an input form, a choose box, the MatrixWriter, `0 WAIT`, or another environment. Press ON first. Only one load or save can wait at a time. If you choose another model or close the app meanwhile, the waiting entry ends with a reason and changes nothing.
- **Refused:** a file without one of the two headers, a file of an HP 49 (`HPHP49-`), a damaged object, a text that the calculator cannot read (the reason names the line and the column), a text without an object, an object larger than the free memory, and a file larger than 512 KB. With a refused file, the stack stays as it was. After a text, the calculator may keep the text in its memory until it cleans up, and LAST ARG may change. Bytes after the object of a binary file are ignored, so files that other tools have padded load too. Saving refuses an empty stack and a command of the ROM itself.
- **Files:** a file that cannot be read, or a place where no file can be written, gives a reason. A file that is replaced stays as it was if the writing fails.
- **Revision K only:** the entries need to know where the program keeps its stack, and that is known only for revision K. With another revision, both are refused with a reason. A saved program can depend on the revision, so the header names it.

The [web version](#web-version) has both entries too, with the same rules and the same files, so a program that one of them saved loads in the other. These points differ there:

- The entries are in the menu only while a program runs.
- The file is always named `object.hp`, and the browser saves it as a download.
- A save waits at most 4 seconds for the calculator. If it still calculates then, nothing is saved, and a message says so.
- If you remove or change the ROM file while a load or a save waits, it ends without a change and without a message.

#### Memory cards

The HP 48GX has two slots for RAM cards. The menu has a submenu for each, `Slot 1` and `Slot 2`, after Save object….

- **New RAM card:** puts an empty card into the slot. Slot 1 takes 32 KB or 128 KB, slot 2 also 512 KB, 1 MB, 2 MB, and 4 MB. Slot 1 is port 1. A card in slot 2 gives one port for each 128 KB, from port 2 on: a card of 512 KB gives the ports 2 to 5.
- **Card from file…** puts a card with the content of a file into the slot, for example a card of your own with libraries. The file has the bytes of the card, with the lower half of each byte first, as the ROM file. Its size must be one that the slot takes; otherwise the message names them.
- **Save card…** writes the content of the card into a file of this form. It works also while the calculator is on.
- **Remove card** takes the card out; its content is gone unless you saved it. The app does not ask.
- **Only while off:** a card goes in or out only while the calculator is off (RS(ON)), as on the original. The program sees the change at the next ON. A slot that holds a card takes no other one. Each card is writable; there is no write protection.
- **Kept:** the cards and their content are part of the [kept memory](#kept-memory), so its file grows by their size, up to about 4.3 MB. A file of an earlier version of Calcseum opens with its memory and with both slots empty.
- **Revision K:** this revision was never sold in an HP 48GX and has known errors with cards. With a card of 4 MB it offers the ports 2 to 32; port 33 gives an error. Whether this comes from revision K or from the emulator is not yet known.
- **[Web version](#web-version):** it has the same cards, and a card file of one works in the other. The entries stand directly in the menu, each with the name of its slot, for example `Slot 1: New RAM card 32 KB`, and only those that fit: an empty slot offers the new cards and Card from file…, a used one Save card… and Remove card. The browser saves a card as `card-1.bin` or `card-2.bin`, after its slot, and keeps the cards with the memory.

#### Kept memory

The HP 48GX keeps its memory when you close it or choose another model: programs, variables, stack, settings, and the memory cards. If it was off, it stays off until you press ON. Each time it appears, its clock gets the date and time of the computer. A time that you set in the calculator counts until then.

- **File:** the memory is in the file `%LOCALAPPDATA%\Calcseum\hp-48gx-state.bin`. It contains no part of the ROM. The app writes it when the HP 48GX leaves the window and once a minute while it is shown, so a crash loses at most the last minute. The [web version](#web-version) has a memory of its own in the browser.
- **Clear the memory:** delete this file while the app is closed. The next start is a first start again.
- **Unusable file:** if the file is damaged, belongs to another ROM, or cannot be read, the HP 48GX starts with an empty memory. The app does not delete the old file, but renames it to `hp-48gx-state.unusable-1.bin`, the next one to `-2`, and so on. A file that could not be read, for example because another program had locked it, can be intact. To use an old file again, for example after you go back to the earlier ROM, close the app, delete or move the new `hp-48gx-state.bin`, which the app writes when it closes, and then give the old file this name.
- **Two windows:** the one that closes last decides which memory stays.

### Casio CFX-400

The CFX-400 has the time, two calculator modes, an alarm, and a stopwatch. The drawing shows the watch head without the bracelet, and "Calcseum" stands in the place of the logo. The [web version](#web-version) has it too, with [sound](#sound-in-the-web-version).

The watch has four buttons at its sides and 16 keys below the display. The mouse presses all of them. The manual names the buttons B, C, L, and A; the watch prints what they do:

- **C/ADJ** (B, upper left): held for 2 seconds in the time mode, it starts the setting; in the alarm mode, a press starts it. In a calculator mode, it clears the number that you are typing.
- **MODE/AC** (C, lower left): the next mode. In a calculator mode, it first clears all but the memory and ends an error; only on a cleared display does it leave the mode. After you have used a mode, it goes straight to the time.
- **LIGHT/F1** (L, upper right): held in the time mode, it lights the display. F1 in the scientific mode, alarm and hourly signal on or off in the alarm mode, split time and reset in the stopwatch mode.
- **F2/INV** (A, lower right): 12 or 24 hours in the time mode, F2 in the scientific mode, INV in the base-n mode, start and stop in the stopwatch mode. Held in the alarm mode, it sounds the alarm.

The watch opens in the time mode. C steps through the time, the scientific mode, which shows `C1` first, the base-n mode, which shows `C2` first, the alarm mode, which shows `AL`, the stopwatch mode, which shows `ST`, and back to the time. Once you have pressed another key in a mode, C goes straight to the time instead; so after setting the alarm, one press is enough. A calculator mode that you leave unused returns to the time after 5 to 6 minutes, the alarm mode after 2 to 3, the stopwatch mode never.

- **Time:** the day of the week, the date, and the time of the computer. To set it, hold C/ADJ for 2 seconds: the seconds flash. F2/INV moves to the hour, the minute, the year, the month, and the date, MODE/AC back. The digit keys type the value; on the seconds, 0 sets them to 00. C/ADJ ends the setting. The watch keeps the difference to the computer's time.
- **Scientific mode:** each key has three labels. L before a key chooses the label at its upper left (F1), A the one at its upper right (F2); the box KEY shows which. Each function needs its own L or A. The watch calculates with 12 digits and shows 8, cut and not rounded, with an exponent at the upper right. It has brackets, a memory (Min, M+, M−, MR), constants (press an operation key twice; K lights), percent, the angle units DEG, RAD, and GRA, and the conversion to and from degrees, minutes, and seconds. After an error, `E` stands at the left, and only MODE/AC works.
- **Base-n mode:** the green labels at the lower right of the keys, reached with A each time: the bases DEC, BIN, OCT, and HEX, the hex digits A to F, and AND, OR, XOR, and NEG. The base stands in the place of the angle unit.
- **Alarm mode:** the current time is small at the upper right, the alarm time large below it. To set it, press C/ADJ: the hour flashes. F2/INV or MODE/AC changes between hour and minute, the digit keys type the value, the hour in 24 hours, and C/ADJ ends the setting. LIGHT/F1 steps through the alarm alone, the hourly signal alone, both, and none. Five bars at the upper right show in every mode that the alarm is on, a bell that the signal is on.
- **Stopwatch mode:** hours, minutes, and seconds are large, the 1/100 s small at the upper right. F2/INV starts and stops, each time with a beep, and a new start measures on. LIGHT/F1 holds the time shown while the stopwatch measures on, and `SPLIT` lights; a second press shows the measured time again. When the stopwatch stands, LIGHT/F1 sets it to zero. It runs on in the other modes and does not depend on the computer's clock being set. On Windows it counts the sleep of the computer, on Linux and macOS it does not. At 23:59:59.99 it stops until you reset it. It starts at zero each time you open the watch.

The alarm beeps for 20 seconds each day at its time, and any key or button stops it and does nothing else. The hourly signal is one short beep. Both sound only while the app shows the watch, also minimized; a time that jumps past them, because you set it or the computer slept, sounds nothing. The tones are calculated; there is no recording. `Sound` in the menu turns them off and on ([sound on the operating systems](#sound-on-the-operating-systems)).

These also work on the computer keyboard:

| Computer keyboard | CFX-400 |
|---|---|
| 0 to 9, also on the number pad | the digit |
| . or , | the point |
| + − * / | + − × ÷ |
| Enter or = | = |
| B or Backspace | C/ADJ |
| C or Delete | MODE/AC |
| L | LIGHT/F1 |
| A | F2/INV |

Upper and lower case are the same. A key that you hold down counts once; held C/ADJ starts the setting as with the mouse. With Ctrl, Alt, or the Windows key, nothing happens.

The watch keeps the memory, the angle unit, the choice of 12 or 24 hours, the difference to the computer's time, and the alarm time with the states of alarm and signal in the file `%LOCALAPPDATA%\Calcseum\casio-cfx-400-state.json`; a calculation in progress and the stopwatch are not kept. Delete the file while the app is closed to start with a new watch. A damaged file gives a new watch too.

### TI-30X Plus MathPrint

The TI-30X Plus MathPrint shows the entry in four lines of dots as in a textbook: fractions, mixed numbers, powers, roots, logarithms, absolute values, sums, and products, nested up to four levels. The mouse presses all 45 keys, each quarter of the arrow pad its own arrow key, and [the computer keyboard](#computer-keyboard-of-the-ti-30x-plus) presses the keys of the first functions. "Calcseum" stands in the place of the logo and the name of the manufacturer. The [web version](#web-version) has it too, with the same functions.

- **Entry:** ◀ and ▶ move the cursor, also through the fields of a template; a digit typed in the middle replaces the one under the cursor, and after 2nd [insert] it is put before it. delete removes a character, clear the entry, and clear on an empty line the screen. ▼ goes from a numerator to its denominator, ▲ back. An operator at the start of an entry puts `ans` before it.
- **Templates:** n/d, 2nd [U n/d], xⁿ, x², 2nd [√], 2nd [ⁿ√], and 2nd [1/x]. A number before n/d, U n/d, or ⁿ√ becomes its first part. A key for a fifth level makes the cursor chequered for about two seconds.
- **Results:** 13 digits, of which up to 10 are shown. A result is a reduced fraction if the entry holds a fraction and no decimal number, its denominator is at most 1000, and its value below 1000; 2nd [f◂▸d] at the end of the entry changes between fraction and decimal. Percent, EE, and the order of operations are those of the guidebook.
- **Exact results:** a square root is simplified, √8 gives 2√2, and sums and products of roots stay exact within the limits of the device, for example 99√997. A rational multiple of π stays exact too, 144π or 5π over 6; e is always decimal. The key π e i types π, e, and i by pressing it again; ▶ ends that. On an empty line, ◂▸≈ shows the last result in its other form, as a new line of the history, and `ans` takes it.
- **Variables:** sto→ types →, and the key x types x, y, z, t, a, b, c, and d by pressing it again; enter on an entry that ends with →x stores its result into x, exactly if it is exact. 2nd [recall] shows the menu RECALL VAR with the eight values; enter or the number of an item pastes the value at the cursor. 2nd [clear var] 1 sets all eight to 0. A variable in an entry stands for its value, 2x is 2 times x.
- **Modes:** mode shows the MODE menu of two pages; the arrow keys choose an item, enter sets it, and clear goes back to the entry. SCI, ENG, and a number of decimals from 0 to 9 change how new decimal results and the values in RECALL VAR are shown, not how the calculator calculates; fractions, roots, multiples of π, and earlier lines stay. DEGREE, RADIAN, and GRADIAN set the unit of all angles; a+bi and r∠θ set the form of complex results, and DEC, HEX, BIN, and OCT the number base.
- **Angles:** the keys sin, cos, and tan type the function, its inverse, the hyperbolic function, and its inverse by pressing them again. Multiples of 30° and 45° give exact results, sin(60) gives √3 over 2; the inverse functions give such angles exactly, π over 4 in RADIAN. The key math shows a menu with four tabs; ▶ and ◀ change the tab, and enter or the number of an item types it. DMS has °, ′, ″, r, and g, which give the unit of the angle before them, and ▸DMS, which shows a result as `1°30′0″`. R◂▸P changes between polar and rectangular coordinates, with 2nd [,] between the two arguments.
- **MATH and NUM:** the first two tabs of the key math. ▸n/d◂▸Un/d at the end of an entry changes between an improper fraction and a mixed number, 9 over 2 gives 4 1/2, and ▸Pfactor shows prime factors, 253 gives `11*23`. lcm, gcd, round, iPart, fPart, int, min, max, and mod are functions with their arguments in parentheses. abs, sum, and prod are templates: the cursor of sum starts in the lower bound, and ▶ goes to the upper one and then to the expression with x. In Classic they are `abs(value)`, `sum(expression,variable,lower,upper)`, and `prod(expression,variable,lower,upper)`. The value stored in the variable stays. Exact values give exact results, also sums of fractions and roots. An entry with more than 10000 terms, or with terms that take very much work, ends with Break.
- **Probability:** the key ! nCr nPr types `!`, `nCr`, and `nPr` by pressing it again: 4! gives 24, 52 nCr 5 gives 2598960, and 8 nPr 3 gives 336. A factorial takes whole numbers from 0 to 69. 2nd [random] shows the menu RANDOM: rand gives a random number between 0 and 1, and randint(A,B) a whole number from A to B. A whole number stored into rand, `5→rand`, starts the sequence there, so that the same numbers follow each time; without it, the sequence starts at a random place once and goes on from there each time.
- **Lists:** data opens the data editor with the lists L1, L2, and L3 beside each other, each with up to 50 elements. The arrow keys highlight a cell, 2nd ▲ and 2nd ▼ the start and the end of the list. What you type goes into the edit line below, in the symbols of Classic; ▼ or enter takes it over and goes to the next cell. enter on an element opens its value, delete removes it, and ◂▸≈ changes it between exact and decimal. A cell shows seven characters, the edit line up to 10 digits; the value stays exact. data in the editor shows a menu: CLR clears one list or all of them, FORMULA gives a list a formula, and OPS sorts, fills, or sums a list. 2nd [quit] goes back to the home screen, and the lists stay.
- **List formulas:** sto→ on a highlighted cell, or Add/Edit Frmla in the tab FORMULA of data, opens the formula of its list. Type it as an entry; data then shows the menu NAMES, which types L1, L2, or L3. enter calculates one value for each row: with 9/5*L1+32 for L2, the elements 8, −1, and 4 of L1 give 46.4, 30.2, and 39.2. The list then follows each change of the lists in its formula, and its own elements can be neither typed nor deleted; the inverted name in the edit line shows this. If it can no longer be calculated, for example because the lists have different lengths, it is empty until it can be again. →x at the end of a formula stores its last element. Clear L1 Frmla to Clear L3 Frmla and Clear ALL in the tab FORMULA delete formulas; the values stay.
- **Sorting, filling, and summing lists:** the tab OPS of data. Sort Sm-Lg and Sort Lg-Sm sort one list; the others do not move with it. Sequence fills a list: choose it, then type an expression with x, the start, the end, and the step; πx from 1 to 4 with the step 1 gives π, 2π, 3π, and 4π. Sum List shows the sum of a list, exactly if its elements are exact, and STORE puts it into a variable. ◀ and ▶ choose, enter sets and goes on, and enter on SORT, SEQUENCE FILL, CALC, or DONE carries it out; clear goes back to the lists. A list with a formula can be summed, but neither sorted nor filled.
- **Statistics:** 2nd [stat-reg/distr] shows a menu; 1-VAR STATS and 2-VAR STATS ask for the lists and, with FREQ, for a list that says how often each element counts. ◀ and ▶ choose, enter sets, and enter on CALC calculates. StatVars then shows the values: the count, the means, the standard deviations, and the sums, for one list also the median and the quartiles, and for two lists the line y = ax + b with its correlation. enter or the number of a value puts its name into the entry; y′(55) gives y for x = 55 on the line, and x′( the other way round. StatVars in the menu shows the last values again, until the next calculation or a reset.
- **Regressions:** the menu of the statistics also has LinReg, PropReg, RecipReg, QuadraticReg, CubicReg, LnReg, PwrReg, ExpReg, and expReg. They ask for the lists in the same way, show the equation beside CALC, and put its values a, b, c, and d with r² and r, or R², before those of the statistics. y′( and x′( then follow this equation; after QuadraticReg and CubicReg there is no x′(. RegEQ→ also stores the equation into f(x) or g(x), for the function table.
- **Distributions:** 2nd [stat-reg/distr] ▶ shows DISTR with Normalpdf, Normalcdf, invNormal, Binomialpdf, Binomialcdf, Poissonpdf, and Poissoncdf. Each asks for its values on one to three pages; enter and ▼ go on, ▲ goes back, and enter on CALC calculates. −1E99 and 1E99 stand for minus infinity and infinity. A single value is shown with all of its 13 digits, also far out in a tail, and STORE puts it into a variable. For the binomial and the Poisson functions, SINGLE takes one x, and LIST each x of a list; ALL, only for the binomial ones, takes all from 0 to n, with at most 49 trials. LIST and ALL put their values into the list of SAVE TO: with 3, 6, and 9 in L1, 20 trials, and p = 0.6, Binomialpdf gives 4.230E-5, 0.004854, and 0.070995. More than 10000 trials or events end with Break.
- **Function table:** table shows the menu FUNCTION TABLE. Add/Edit Func opens the pages of f(x) and g(x), which are typed as an entry; enter goes on to TABLE SETUP with the first x, the step, and the choice between Auto and `x = ?`, and enter on CALC shows the table: x(36−x) from 15 with the step 3 gives 315, 324, and 315. ▲ and ▼ go on without an end, ◀ and ▶ go to the values, and ◂▸≈ changes a value between exact and decimal. With `x = ?`, you type up to three x yourself. A function without a value at an x shows Error in its cell. f( and g( in the menu type the functions into any entry, so f(8) works on the home screen, in a list, and in another function.
- **Stored operation:** 2nd [set op] opens the page `op=`, where you type an operation such as `*2+3`; enter stores it. 2nd [op] puts it behind the entry and evaluates both: 4 gives `4*2+3` with 11. Pressed again, it applies the operation to the last result with all its digits, `11*2+3` with 25, and `n=2` before the result counts. A typed entry, enter, or a new operation starts the count again. 2nd [quit] on the page keeps the operation of before; clear and then enter removes it.
- **Expression evaluation:** 2nd [expr-eval] opens the page `Expr=` with the entry, the marked line of the history, or the expression of the last time. Type an expression with variables, such as `2x+z`; enter asks for each of its variables once, in the order x, y, z, t, a, b, c, d, and offers its stored value. clear empties it, enter stores the value, ▲ goes back. After the last one, the expression and its result stand on the home screen: x = 1/4 and z = √27 give 1+6√3 over 2. 2nd [quit] goes back to the home screen as it was; the values confirmed before stay stored.
- **Constants:** 2nd [constants] shows 20 physical constants, with their names on the first tab and their units on the second; enter or the number puts the sign of the chosen one into the entry. `2c` gives 599584916. The small signs c, e, and a0 are not the variables c and a and not the e of the key π e i; in a fraction or an exponent, where all characters are small, they look the same but keep their own values. A result with a constant is a decimal number.
- **Conversions:** 2nd [convert] shows CONVERSIONS with five pages: English-Metric, Temperature, Speed, Length, Pressure, and Power, Energy. The arrow keys choose one of 40 conversions, enter puts it behind the entry, and a second enter converts the value of the whole entry: `(200) kWh▸J` gives 720000000. The result is a decimal number, and sto→ can store it. The factors come from the standard NIST SP 811. A conversion works in a list and in its formula too, but not in f(x) and g(x).
- **Complex numbers:** i of the key π e i calculates: (1+2i)÷(1−i) gives −1/2+3/2 i, with exact parts. 2nd [complex] shows the menu COMPLEX with ∠, polar angle, magnitude, ▸r∠θ, ▸a+bi, conjugate, real, and imaginary; enter or the number types the item. In RADIAN, 5∠3π/2▸a+bi gives −5i, and 3+4i▸r∠θ gives 5∠0.927295218. Under REAL, a complex result comes only from i or ∠ in the entry, a variable, or `ans`; √(−4) gives Domain there, 2i under a+bi, and 2∠π/2 under r∠θ. +, −, ×, ÷, the powers 2 and 3, 1/x, n/d, and % take complex values; other functions give Invalid data type, and the data editor, the distributions, and the table Input must be Real. A result wider than the screen stands in two lines.
- **Number bases:** with HEX, BIN, or OCT in the MODE menu, the status line shows H, B, or O, numbers are read in this base, and a result is a whole number with its sign, `1010b` or `FEh`; decimals are cut off, and a negative result is its two's complement with 10 digits. 2nd [A] to 2nd [F] type the digits A to F. 2nd [base n] shows a menu with three tabs: CONVR has ▸Hex, ▸Bin, ▸Dec, and ▸Oct for the end of an entry, 127▸Hex gives `7Fh`; TYPE has the signs h, b, d, and o, which give the base of the number before them, so `FFh` is 255 also in DEC; LOGIC has and, or, xor, xnor, nand, not(, and 2's( for whole numbers, 192 nand 48 gives −1. HEX reaches from −9999999999 to 9999999999, OCT from −536870912 to 536870911, and BIN from −512 to 511; beyond that comes Overflow. data, table, 2nd [stat-reg/distr], 2nd [convert], and 2nd [expr-eval] work only in DEC.
- **Logarithms:** the key ln log types ln, log, and logBASE by pressing it again, and e□ 10□ a power of e or of 10. logBASE is a template with a low base; ▶ goes from the base to the value and then behind it. In Classic they are `logBASE(value,base)`, `e^(`, and `⏨^(`, where ⏨ is a narrow 10. A logarithm that is a whole number is exact, so 1 over log(100) gives 1 over 2; all others are decimal. A power of 10 gives the same as 10 xⁿ.
- **Classic:** with CLASSIC in the MODE menu, entries and results stand in one line each, and the keys of the templates type symbols: `1⁄8` with a thick slash, `4␣5⁄9`, `2^5`, `√(2)`, `3ˣ√64`, and `3⁻¹`. `^` goes from left to right, so 2^3^2 gives 64, not 512 as in MathPrint; a numerator or a denominator of more than one part needs parentheses. Results stay exact, `2√(2)`. Earlier lines keep their form, and what is pasted from them comes in one line with the same value.
- **History:** ▲ marks the earlier entries and results, enter pastes the marked one at the cursor; 2nd ▲ does it from a denominator. The history keeps 37 entries.
- **Errors:** Argument, Break, Change mode to DEC., Dimension mismatch, Division by 0, Domain, Formula, Frequency, Invalid function, List Dimension, Memory limit reached, Operation is not defined, Overflow, Statistics, Step size must not be 0, Syntax, Expression is too long, a message for StatVars without a calculation, and those of the distributions, for example Enter sigma>0, fill the screen; clear brings the entry back with the cursor at its end, 2nd [quit] an empty entry. After an error of the statistics, both leave the entry as it was.
- **Reset:** 2nd [reset] shows the menu RESET; 2 clears the history, the variables, the lists, the statistics, the functions, the stored operation, the kept expression of 2nd [expr-eval], and `ans`, and sets the default modes. All of them stay after the calculator is switched off or the app is closed.
- **Off and on:** 2nd [off] switches the calculator off; then only on works, and the home screen is empty. ▲ still shows the history. Three minutes after the last key, the calculator switches itself off, and on brings back the same screen with an unfinished entry. To close the app or to choose another model counts as 2nd [off].

What the calculator keeps is in the file `%LOCALAPPDATA%\Calcseum\ti-30x-plus-state.json`: the modes, the variables, the history with `ans`, the lists with their formulas, the statistics, the functions with TABLE SETUP, the stored operation, the kept expression, and the place in the sequence of the random numbers. Delete the file while the app is closed to start with a reset calculator. A damaged file gives a reset calculator too.

#### Computer keyboard of the TI-30X Plus

| Computer keyboard | Calculator key |
|---|---|
| 0 to 9, also on the number pad | the digit |
| . or , | . |
| + − * / ( ) | + − × ÷ ( ) |
| Enter or = | enter |
| Arrow keys | ◀ ▶ ▲ ▼ |
| Backspace | delete |
| Delete or Esc | clear |
| Home | on |
| Tab | 2nd |
| N | (−) |
| F | n/d |
| Y or ^ | xⁿ |
| Q | x² |
| E | EE |
| S, C, T | sin, cos, tan |
| L | ln log |
| W | e□ 10□ |
| P | π e i |
| ! | ! nCr nPr |
| X | x with yzt and abcd |
| R | sto→ |
| A | ◂▸≈ |
| M, D, B, O | math, data, table, mode |

Upper and lower case are the same, and a key that is held down counts once. With Ctrl, Alt, or the Windows key, nothing happens. On a German keyboard, ^ waits for the next key, so Y is easier. 1, F, 2, ▶, +, 1, F, 3, and Enter show 5/6. In the web version, Z presses 2nd in place of Tab.

## Web version

The web version shows a calculator in a museum showcase, in the current versions of Chrome, Edge, Firefox, and Safari, also on Android and iOS. It is at [emaginasion.com/products/calcseum](https://emaginasion.com/products/calcseum/). [BUILD.md](BUILD.md#web-version) shows how to build it, try it on a phone, and upload it.

So far it has the [HP-35](#hp-35), the [TI-Datamath](#ti-datamath), the [Casio MG-880](#casio-mg-880), the [Sharp EL-531TH](#sharp-el-531th), the [HP 48GX](#hp-48gx), the [Casio CFX-400](#casio-cfx-400), and the [TI-30X Plus MathPrint](#ti-30x-plus-mathprint). Their keys, their switches, and the computer keyboard work as in the desktop app, except that Z presses 2ndF of the EL-531TH and 2nd of the TI-30X Plus in place of Tab, see below. The Datamath is part of the site. The HP-35, the MG-880, the EL-531TH, the HP 48GX, the CFX-400, and the TI-30X Plus are in the repository [calcseum-models](https://github.com/dmaginas/calcseum-models) and come from a server of their own, see [External models](#external-models). The HP-35 is a simulator there too, until you choose [a ROM file](#rom-file-in-the-web-version). The HP 48GX runs only with a ROM file, see below.

The web MG-880 has the calculator, the game, and the [melody mode](#melody-mode), with [sound](#sound-in-the-web-version). The browser keeps the high score; if it refuses to store data, the high score stays until you close the page. While the page is hidden, the MG-880 is silent, and the game and the song stand still. Then they go on from the same place.

The web EL-531TH calculates with equations, functions, fractions, times, number bases, and statistics as in the desktop app. Z presses 2ndF in place of Tab, because Tab moves the focus in the browser, so that the menu stays reachable without a mouse. Its memories and the data of the statistics live only while the page is open.

The web HP 48GX runs the original program as in the desktop app, with a ROM file that you choose in its menu. Calcseum contains no ROM, and you need the right to use the one that you choose. Without one, its display shows `ROM FILE MISSING`. The [README of the model](https://github.com/dmaginas/calcseum-models/blob/main/models/hp-48gx/README.md#rom-file) describes the file and the lines of the menu. The browser keeps the file for your next visit, as for the [HP-35](#rom-file-in-the-web-version). It also keeps the memory of the calculator on your device, one for each ROM: programs, variables, stack, settings, and memory cards are there at your next visit, and the clock gets the time of the device. `Remove ROM file` keeps this memory. ON-A-F and then NO clears it as on the original, with Esc, A, and F on the computer keyboard, and the browser deletes it when you clear the data of the site or close a private window. [More about the kept memory](https://github.com/dmaginas/calcseum-models/blob/main/models/hp-48gx/README.md#kept-memory) is in the README of the model. Its beeper [sounds](#sound-in-the-web-version) as in the desktop app. It [loads and saves objects as files](#objects-as-files) and takes [memory cards](#memory-cards); a message over the calculator says why a file or a card was refused, and its button, Enter, or Esc closes it. Its drawing and its [computer keyboard](#computer-keyboard) are those of the desktop app, so `4.7`, Enter, `2.1`, W shows `25.7872779682` there too. While the page is hidden, it stands still, and at the return its clock gets the missed time.

The web CFX-400 has all five modes, the drawing, and the [computer keyboard](#casio-cfx-400) of the desktop app, and the [sound](#sound-in-the-web-version) of the alarm, the hourly signal, and the stopwatch. It shows the time of the device. The browser keeps the memory, the angle unit, the choice of 12 or 24 hours, the difference to the time of the device, and the alarm for your next visit. While the page is hidden, no alarm begins, and none is made up later; at the return, the time and the stopwatch are right. Whether the stopwatch counts the sleep of the computer depends on the browser. A finger may also touch the case around the small button C/ADJ. [More about it](https://github.com/dmaginas/calcseum-models/blob/main/models/cfx-400/README.md) is in the README of the model.

The web TI-30X Plus has all functions, the drawing, and the [computer keyboard](#computer-keyboard-of-the-ti-30x-plus) of the desktop app, but Z presses 2nd in place of Tab, because Tab moves the focus in the browser. The browser keeps for your next visit what the desktop app keeps in its file; an unfinished entry is not kept. Three minutes after the last key it is off, also while the page is hidden, and Home or its key on brings the same screen back. Clear the data of the site to start with a reset calculator. [More about it](https://github.com/dmaginas/calcseum-models/blob/main/models/ti-30x-plus/README.md) is in the README of the model.

- Press the keys with the mouse or a finger. A key counts when it goes down. On the HP-35, the HP 48GX, and the TI-30X Plus, a finger may also touch the gap beside a key: the nearer key counts.
- `Menu` at the top left shows the models and marks the current one. Choose another one to switch to it; it is then switched on and has no earlier numbers, except the HP 48GX, which goes on where it was, and the TI-30X Plus, which keeps its history. The grey line below the models names the engine that calculates. `Licences` opens the licences of the parts inside.
- The site starts with the model chosen last, at the first visit with the HP-35. The browser stores only the name of this model, the servers that you agreed to, see below, the high score of the MG-880, the choice for the sound, the memory of the HP 48GX, what the CFX-400 and the TI-30X Plus keep, and the last file that you chose for each model of the owner, such as a ROM file, see [External models](#external-models). If it refuses to store data, the site always starts with the HP-35.
- The browser loads a model when you choose it. If that fails, for example without a connection, a message appears in the showcase. Reload the page or choose another model.
- The label below the calculator shows its name and its year or decade. Below them stand the author and the version of the model, which the model itself supplies, and the address from which it was loaded. For a model that is part of the site, this is the address of the site. Calcseum does not check whether author and version are true. In a small window the label takes some of the room of the calculator.
- The calculator fits itself into the window, but it gets no larger than the desktop app at its start.
- The models of Calcseum itself calculate in the browser; what you enter is not sent anywhere. Closing or reloading the page switches the calculator off and on again, without earlier numbers; only the HP 48GX keeps its memory, the CFX-400 its settings and its memory M, and the TI-30X Plus what the desktop app keeps too.

### Sound in the web version

The MG-880 plays its tones and its song in the browser too, and the HP 48GX the tones of its beeper: `BEEP`, the error beep, and the alarms. The CFX-400 sounds its alarm, its hourly signal, and the beeps of its stopwatch. All tones are calculated; there is no recording.

- `Sound` in the menu turns the sound off and on. The browser keeps the choice, and it counts for all models with sound from [calcseum-models](https://github.com/dmaginas/calcseum-models). If the browser refuses to store it, it counts until you close the page or choose another model.
- An iPhone that is set to silent stays silent. Turn the silent mode off to hear the calculators.
- A browser allows sound only after a click, a touch, or a key. If it stays silent when you use only the computer keyboard, click once on the calculator.
- The alarm of the CFX-400 comes without a key. So click or touch the watch once after the page has loaded; before that, it can stay silent, without a message. If the browser allows the sound during an alarm, you hear the rest of its 20 seconds.
- While the page is hidden, all are silent. A tone of the HP 48GX does not go on at the return, and an alarm of this time sounds only then. The CFX-400 sounds no alarm of this time; of an alarm that began before, you hear the rest if you return within its 20 seconds.
- A phone with its screen off, and a window that the browser counts as hidden, sound nothing.
- If the browser cannot play sound, everything else works.

### ROM file in the web version

The HP-35 in the browser can run the original program too. Calcseum contains no ROM, and you need the right to use the one that you choose. The file has the form that the section [ROM file](#rom-file) describes; its name does not matter.

- `Choose ROM file…` in the menu opens the file selection. The program of a valid file starts at once, switched on. With a file that is not valid, the simulator starts, and the menu names the reason.
- `Remove ROM file` is in the menu while a file is chosen, valid or not, also while the HP-35 is off. It forgets the file and starts the simulator, switched on.
- Switching the HP-35 off and on starts the program anew, without a new selection. When you return from another model, it runs again too, without earlier numbers.
- The browser reads the file on your device; it is sent nowhere. The browser keeps a copy, so that the program runs again at your next visit without a new selection. It keeps a file that is not valid too, and the menu then names the reason again; only a file that the browser cannot read is not kept. `Remove ROM file` deletes this copy. Each browser and each device has its own copy, a private window forgets it when it is closed, and the browser deletes it when you clear the data of the site; then choose the file again.

The menu shows which engine runs, here with a file named `hp-35-v2.rom`. While the HP-35 is off, it shows the one that ran last.

| Line in the menu | Meaning |
|---|---|
| `Simulator` | No file is chosen |
| `Emulator: hp-35-v2.rom` | The original program runs |
| `Simulator: hp-35-v2.rom has 767 words instead of 768` | Words are missing, for example because the file was cut short |
| `Simulator: hp-35-v2.rom has more than 768 words` | There are too many words |
| `Simulator: hp-35-v2.rom, line 5 is not valid` | This line does not have the right form, its word is too large, or its address is not higher than the one before |
| `Simulator: hp-35-v2.rom cannot be read` | The browser could not read the file, for example because you have no permission to read it |

### External models

The web version can also show models that come from another server. The owner of the site enters each of them by hand in a list. They work like the others: the same menu, the same size, the same computer keyboard. A model can add entries of its own to the menu.

- If the list names an author, the menu shows them. The label shows the author, the version, and the address that belong to the model, see above.
- A model that names no author or no version is not shown; the message of a failed load appears instead.
- Before the first model from the server of another operator is loaded, Calcseum names this server and asks. Until you agree, it gets no request. If you agree, it sees your IP address, and the browser remembers your choice for this server. If you refuse, the calculator before stays with its numbers.
- An external model runs in a frame that the browser keeps away from the page and the storage of Calcseum. Where it calculates is up to its author: it can also send what you enter to its own server. Calcseum does not check its results.
- A model can ask for a file with an entry in the menu. The entry opens the file selection, and Calcseum passes the selected file to this model only, without a further question. Calcseum itself sends the file to no server. It keeps the file, so that the model gets it again when you return to it. For a model of the owner, the browser also keeps a copy on your device, in the storage of Calcseum and not in the one of the model, so that the model gets the file again at your next visit; the model can delete it, as `Remove ROM file` of the HP-35 does. Each browser and each device has its own copy, a private window forgets it when it is closed, and the browser deletes it when you clear the data of the site. If the browser refuses to store it, and for a model of another operator, Calcseum forgets the file when the page is closed or loaded again. A model of another author can send the file on to a server, so select only files that you want to give to this author.
- With some entries, a model asks for a file only for once. Calcseum passes this file one time and keeps nothing of it; the file that it keeps for the model stays.
- A model can answer the choice of an entry with a file, which the browser then saves as a download. Calcseum accepts at most one file for each choice, at most 5 seconds after it. The file of a model of another author comes from this author, so open it only if you trust the author.
- If a model does not answer within 10 seconds, the same message appears as after a failed load.

The list has the HP-35, the MG-880, the HP 48GX, the EL-531TH, the CFX-400, and the TI-30X Plus. They come from a server of the owner, so Calcseum does not ask before it loads them. The repository [calcseum-models](https://github.com/dmaginas/calcseum-models) has the external models of Calcseum, two examples, and a [guide](https://github.com/dmaginas/calcseum-models/blob/main/docs/guide.md) that shows how to write one. Other authors may open pull requests there.

## Packages

The [latest release](https://github.com/dmaginas/Calcseum/releases/latest) has one package for each system; [BUILD.md](BUILD.md#packages) shows how to create them. None of them needs an installed .NET.

| System | File | Start |
|---|---|---|
| Windows x64 | `Calcseum-win-x64.zip` | `Calcseum.exe` |
| Linux x64 | `Calcseum-linux-x64.tar.gz` | `Calcseum/Calcseum.App`; `sh add-to-menu.sh` in the same folder adds it with its icon to the application menu |
| macOS, Apple silicon | `Calcseum-macos-arm64.tar.gz` | `Calcseum/Calcseum.app` |
| macOS, Intel | `Calcseum-macos-x64.tar.gz` | `Calcseum/Calcseum.app` |

Each package contains the app, the folder `plugins` with one subfolder for each model, the folder `plugin-interface` for authors of plugins, the licences of the parts inside, and `NOTICE.txt` with the last two paragraphs of this README. On macOS, `plugins` is inside the app bundle, in `Calcseum.app/Contents/MacOS`. `plugin-interface` holds `Calcseum.Plugins.dll` with its documentation and the [plugin guide](docs/plugin-guide.md) as Markdown and PDF; the app does not need it. Keep `plugins` beside the executable: the app looks for its models only there.

- **Windows:** `Calcseum.exe` is not signed, so Windows can show a warning at the first start.
- **Linux:** unpack it with `tar -xzf Calcseum-linux-x64.tar.gz`; the app keeps its right to run. Run `sh add-to-menu.sh` again after you moved the folder.
- **macOS:** the app is not signed by a developer, so macOS refuses the first start. Open it once with a right-click and Open, or allow it in System Settings, Privacy & Security, or run `xattr -dr com.apple.quarantine Calcseum.app` in the Terminal. The macOS packages are not tested, because no Mac was available.

All files of a model are in its subfolder: `plugins/hp-35`, `plugins/ti-datamath`, `plugins/casio-mg-880`, `plugins/sharp-el-531th`, `plugins/hp-48gx`, `plugins/casio-cfx-400`, or `plugins/ti-30x-plus`. To remove a model, close the app and delete its subfolder. To add one, put its subfolder into `plugins`. You can rename a subfolder; the name in the menu comes from the plugin. The app ignores libraries that are directly in `plugins` or deeper than one subfolder.

Plugins are programs that run with the same rights as the app. Put only plugins that you trust into the folder. The [plugin guide](docs/plugin-guide.md) shows how to write one.

## Icon

The icon is our own drawing: a pocket calculator whose keys are the arches of an amphitheatre.

`Calcseum.exe` contains the icon, and the windows show it in the taskbar. On Linux and macOS, an executable cannot contain an icon, so `dotnet publish` adds what these systems need: `calcseum.png` with `add-to-menu.sh` on Linux, and the app bundle `Calcseum.app` on macOS.

## Contributing

Only the owner changes this repository: changes of others are refused, and pull requests are turned off. You may change a copy of your own, and reports of errors are welcome as [issues](https://github.com/dmaginas/Calcseum/issues). The [plugin guide](docs/plugin-guide.md) shows how to write a calculator outside of this repository. Calculators for the web version are welcome as pull requests in [calcseum-models](https://github.com/dmaginas/calcseum-models). [CONTRIBUTING.md](CONTRIBUTING.md) says more.

## License

[MIT](LICENSE) © 2026 Dimos Maginas.

The fonts Arimo and Tinos (HP-35, HP 48GX, and CFX-400) are under the [SIL Open Font License](src/Calcseum.Hp35.Plugin/Assets/Fonts/Arimo-OFL.txt), and so are [Source Sans 3](src/Calcseum.SharpEl531th.Plugin/Assets/Fonts/SourceSans3-OFL.txt) and [Source Serif 4](src/Calcseum.SharpEl531th.Plugin/Assets/Fonts/SourceSerif4-OFL.txt) (EL-531TH and TI-30X Plus). [licenses](licenses) contains the licences of the libraries that do not bring their own file. The web version ships no font file. The build writes the licences of its libraries into the file `licences.txt` of the site. The letters on the web HP-35, the web HP 48GX, and the web CFX-400 are outlines of Arimo and Tinos, and those on the web EL-531TH and the web TI-30X Plus outlines of Source Sans 3 and Source Serif 4; their licences are in [calcseum-models](https://github.com/dmaginas/calcseum-models).

The folders `.agents/skills`, `.claude/skills`, and `_bmad` contain tools of the [BMAD method](https://github.com/bmad-code-org/BMAD-METHOD), © 2025 BMad Code, LLC, under their own [MIT licence](_bmad/LICENSE). The files that this licence links to are in the repository of the BMAD method. The tools are only for the development and are not in the package.

The MIT licence does not cover the name "Calcseum" and the icon of the app. An unchanged copy may keep both. A changed copy must not use the name "Calcseum" as its own name, but it may say that it is based on Calcseum. A changed copy must not use the icon either; it needs an icon of its own.

Calcseum is an independent project and is not connected with any calculator manufacturer. Product names belong to their owners.
