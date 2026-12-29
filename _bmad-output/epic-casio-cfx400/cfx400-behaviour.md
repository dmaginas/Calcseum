# Behaviour of the Casio CFX-400

As of 2026-12-29. Module 463. Where the manual does not settle a case, it is listed under own choices.

## Sources, in the order of their rank

1. **Manual A:** Casio, user's guide of module 463, English pages only, scanned as 10 sheets of two pages each, https://raredigitalwatches.com/manuals/cfx_40.pdf. The clearer scan. Pages 1 to 19 carry a printed page number; "p." below means this number.
2. **Manual B:** Casio, "Module No. 463 User's Guide / Guía del propietario", English and Spanish on one large sheet, with the warranty cards for the U.K. and the U.S.A., https://www.digital-watch.com/images/casio_manuals/463-module.pdf. The same text and pictures as manual A, with the same page numbers, but scanned with less detail. It names the module number, which manual A does not.

Both are scans without a text layer. They were read from page images, enlarged where needed. Each fact below comes from manual A unless it names manual B. The two scans differ in one place; see "Differences between the scans".

### Differences between the scans

- **Roots example, p. 10:** manual A prints the example as √2 + √3 + √5 = 5.2871969. Manual B prints √2 + √3 × √5 = 5.2871969. The key sequence is the same in both: 2 √ + 3 √ × 5 √ =. The sequence and the value agree with manual B; manual A has a misprint in the example column.

### Contradictions inside the manual

- **Base-n home position, p. 11:** the table shows the key function indicator of the home position at the upper left. The display drawing on the same page shows it at the lower left, as in the scientific mode.
- **Memory example, p. 10:** the M+ key is captioned "(Mt)", a misprint for (M+). The note under the first memory key reads "works as a Min key", printed so in both scans.

## Buttons and keys

### Buttons of the case (p. 2, p. 4, p. 7)

| Position | Button | Time | Scientific and base-n | Alarm | Stopwatch |
|---|---|---|---|---|---|
| upper left | B | held a few seconds: setting | clears the entry | starts and ends the setting | — |
| lower left | C | next mode | clears all but the memory, ends an error; next mode when the display is cleared, or the time after an operation | next mode, or the time after an operation | the time |
| upper right | L | light | F1 (scientific only) | alarm and signal on/off | split, split release, reset |
| lower right | A | 12/24 hours | F2; INV in base-n | held: sound demonstration | start, stop |

In the setting of the time and the alarm, C and A move the flashing position (p. 4, p. 5).

### Calculator keys (p. 4, p. 8, p. 11)

A grid of 4 × 4 keys below the display. Each key has up to four labels: the main label in the middle, the F1 label at the upper left, the F2 label at the upper right, and the base-n label at the lower right. Where a key has one label above, centred, it counts for F1 and F2 (the table on p. 8 lists +/− in both columns).

Main labels (home position), row by row from the top:

| 1 | 2 | 3 | 4 |
|---|---|---|---|
| 7 | 8 | 9 | ÷ |
| 4 | 5 | 6 | × |
| 1 | 2 | 3 | − |
| 0 | . | = | + |

F1 labels (upper left, p. 8):

| 1 | 2 | 3 | 4 |
|---|---|---|---|
| +/− | 1/x | √ | MR |
| log | ln | xʸ | Min |
| sin | cos | tan | M− |
| °′″ (→) | EXP | ( | M+ |

F2 labels (upper right, p. 8):

| 1 | 2 | 3 | 4 |
|---|---|---|---|
| +/− | x! | x² | DEG |
| 10ˣ | eˣ | x^(1/y) | RAD |
| sin⁻¹ | cos⁻¹ | tan⁻¹ | GRA |
| ← | π | ) | % |

Base-n labels (lower right, p. 4 and the INV table on p. 11):

| 1 | 2 | 3 | 4 |
|---|---|---|---|
| DEC | BIN | OCT | HEX |
| E | F | XOR | AND |
| B | C | D | NEG |
| A | EXP | (=) | OR |

The = key has no base-n label; in the INV table it stays =.

On the key face, the F2 labels of sin, cos, and tan are printed as "−1" beside the F1 label; the table on p. 8 writes them sin⁻¹, cos⁻¹, tan⁻¹. The F1 label of the 0 key is the sign °′″; the specification on p. 17 calls this function "°′″ →" and the F2 function "°′″ ←".

**x! and x²:** on the key face of p. 4 both are tiny and blurred: the label of 8 looks like "xı" and that of 9 like "x'". The table on p. 8 prints them clearly as x! and x², in both scans. The specification on p. 17 lists x! with the range 0 ≤ x ≤ 69 (integer); the row below √ has the range |x| < 10⁵⁰ but no label, which fits x². Sure: x! on 8, x² on 9.

## Computer keyboard

Our own choice, decided 2026-12-28; the manual has no computer keyboard:

| Computer key | CFX-400 |
|---|---|
| 0 to 9, also on the number pad | the digit |
| . or , | the point |
| + − * / | + − × ÷ |
| Enter or = | = |
| B or Backspace | button B (C/ADJ) |
| C or Delete | button C (MODE/AC) |
| L | button L (LIGHT/F1) |
| A | button A (F2/INV) |

The letters count in upper and lower case. A key that is held down counts once, and holds its key or button as long as it is down, so a held B starts the setting as with the mouse. Other keys, and the keys of the table with Ctrl, Alt, or the Windows key, do nothing.

## Modes (p. 2, p. 3)

C steps through five modes, in this order, and from the last back to the first:

1. Regular timekeeping.
2. Scientific calculator: shows `C1` and the key indicator first, then `0.`.
3. Base-n calculator: shows `C2` and the key indicator first, then `0.` with `DEC`.
4. Daily alarm: mode indicator `AL`.
5. Stopwatch: mode indicator `ST`.

- "Reversion to regular timekeeping": "The watch reverts to regular timekeeping when the C button is pressed after operation, regardless of the mode" (p. 2). So C steps on only in a mode in which nothing was operated.
- In both calculator modes, C moves to another mode only when the display is cleared; else it clears (p. 7, p. 11).
- "Auto-retrieve": a calculator display left unused returns to the time in 5 or 6 minutes, the alarm display in 2 or 3 minutes (p. 2).
- The marks of the alarm and the hourly signal are shown in the top row in every mode (drawings on p. 2, p. 3, p. 7, p. 11).

## Calculator

### Display (p. 7, p. 9)

- The lower row shows the mantissa: up to 8 digits with a decimal point, and a minus sign left of the digits (drawing: `-12345678.`).
- The upper row shows at its right the exponent: 2 digits with a minus sign (drawing: `-99`).
- Indicators: `M` (memory sign) and `K` (constant sign), one above the other at the left; the angle unit `DEG`, `RAD`, or `GRA` in the top row; the key function indicator `KEY`, a box of four quarters, in the middle.
- The key function indicator lights one quarter: lower left in the home position, upper left in F1, upper right in F2 (p. 7, p. 8).
- A result between 10⁻² and 10⁸ in size is shown normally. Outside, it is shown in scientific notation with an 8-digit mantissa and an exponent up to ±99. The range is ±9.9999999 × 10⁹⁹ (figure on p. 9).
- A cleared display shows `0.`.

### Key functions F1 and F2 (p. 7, p. 8)

- L moves the indicator from home to F1, and from F1 back home. A moves it from home to F2, and from F2 back home. A moves it from F1 to F2, L from F2 to F1.
- After a function key, the indicator is back at home: in every example, each function key needs its own L or A (p. 9, p. 10).

### Entry and clearing

- An entry has an 8-digit mantissa, or an 8-digit mantissa and a 2-digit exponent up to 10^±99 (p. 16).
- EXP (F1 of .) starts the exponent (p. 8).
- +/− (F1 or F2 of 7) changes the sign of the number shown (example on p. 10).
- π (F2 of .) enters π (p. 8).
- B clears the entry for a correction (p. 7). C clears all but the memory and ends an overflow or an error (p. 7).

### Operations and priority (p. 9, p. 16)

- The four operations + − × ÷. "True Algebraic Logic": the formula is entered as written, and × ÷ come before + − (example 10 − 7 × (3 + 6) = −53).
- Brackets: ( is F1 of =, ) is F2 of =. "Up to 12 pairs of parentheses nestable in 4 levels" (p. 9, p. 16).
- Constants for + − × ÷: the operation key is pressed twice, and `K` lights. With ×, the first number is the constant: 12 × × 2.3 = gives 2.3 × 12 (p. 10).
- Percent: % is F2 of +. a × b % then + adds b percent to a, and a × b % then − takes it off (p. 10; no result is printed).

### Memory (p. 10)

- Min (F1 of ×) clears the memory and stores the number shown. In the example, Min after 53 + 6 also finishes the calculation.
- M+ (F1 of +) and M− (F1 of −) add the number shown to the memory or take it off; in the example, M+ follows =.
- MR (F1 of ÷) recalls the memory.
- `M` is the memory sign (p. 7).

### Scientific functions (p. 8, p. 16, p. 17)

Each function acts on the number shown. The key sequence is the number, then L or A, then the key.

| Function | Keys | Range of x | Accuracy |
|---|---|---|---|
| sin, cos, tan | L 1, L 2, L 3 | DEG: \|x\| < 1440°; RAD: \|x\| ≤ 8π rad; GRA: \|x\| < 1600 gra | ±1 in the 8th digit |
| sin⁻¹, cos⁻¹ | A 1, A 2 | \|x\| ≤ 1 | ±1 in the 8th digit |
| tan⁻¹ | A 3 | \|x\| < 10¹⁰⁰ | ±1 in the 8th digit |
| log, ln | L 4, L 5 | 10⁻⁹⁹ ≤ x < 10¹⁰⁰ | ±1 in the 8th digit |
| 10ˣ | A 4 | −10¹⁰⁰ < x < 100 | ±1 in the 8th digit |
| eˣ | A 5 | −10¹⁰⁰ < x ≤ 230.2585 | ±1 in the 8th digit |
| xʸ | x L 6 y = | x > 0: y real; x = 0: y > 0; x < 0: y an integer or ±1/(2n+1), n an integer | ±1 in the 8th digit |
| x^(1/y) | x A 6 y = | x > 0: y real; x = 0: y > 0; x < 0: y odd or ±1/n, n a natural number | ±1 in the 8th digit (printed for x > 0 and x = 0 only) |
| √ | L 9 | 0 ≤ x < 10¹⁰⁰ | ±1 in the 8th digit |
| x² | A 9 | \|x\| < 10⁵⁰ (row without label) | ±1 in the 8th digit |
| 1/x | L 8 | \|x\| < 10¹⁰⁰, x ≠ 0 | ±1 in the 8th digit |
| x! | A 8 | 0 ≤ x ≤ 69, x an integer | ±1 in the 8th digit |
| °′″ → (sexagesimal to decimal) | L 0 | [°, ′, ″] < 10¹⁰⁰ | ±1 in the 8th digit |
| °′″ ← (decimal to sexagesimal) | A 0 | \|x\| < 10⁹⁶ | ±1 in the 8th digit |

- Angle units: DEG (F2 of ÷), RAD (F2 of ×), GRA (F2 of −). The unit is shown in the top row (p. 7, p. 8). Before a sexagesimal conversion, DEG should be shown (p. 10).
- The manual names no internal digits. It says only "±1 in the 8th digit".
- The manual describes no error display. It says only that C "releases overflow or error check" (p. 7, p. 11), and that confusing information on the display means a wrong entry sequence (p. 17).

### Examples of the manual

The manual prints no display for these examples, only the result in the formula. "Result" is copied exactly as printed. Keys: L or A followed by a key means its F1 or F2 function, named in brackets.

| # | Example as printed | Keys as printed | Result | Page |
|---|---|---|---|---|
| 1 | Entry clear: 2 × 2.5 = 5 | 2 × 2.7 B 2.5 = (B clears 2.7) | 5 | p. 9 |
| 2 | Basics: 10 − 7 × (3 + 6) = −53 | 10 − 7 × L [(] 3 + 6 A [)] = | −53 | p. 9 |
| 3 | Constants: 2.3 × 12 = 27.6 | 12 × × 2.3 = | 27.6 | p. 10 |
| 4 | Constants: (−9) × 12 = −108 | then 9 L [+/−] = | −108 | p. 10 |
| 5 | Memory: 53 + 6 = 59, +) 23 − 8 = 15, total 74 | 53 + 6 L [Min] 23 − 8 = L [M+] L [MR] | 59, 15, 74 (as the sum in the example column) | p. 10 |
| 6 | Trigonometrics: sin⁻¹0.8 − cos⁻¹0.9 = 27°17′17″ | .8 A [sin⁻¹] − .9 A [cos⁻¹] = A [°′″ ←] | 27°17′17″ | p. 10 |
| 7 | Logarithms: log456 ÷ ln456 = 0.4342944 | 456 L [Min] L [log] ÷ L [MR] L [ln] = | 0.4342944 | p. 10 |
| 8 | Roots: √2 + √3 × √5 = 5.2871969 (manual B; manual A prints + for ×) | 2 L [√] + 3 L [√] × 5 L [√] = | 5.2871969 | p. 10 |
| 9 | Percentages: 15% add-on of 2500 | 2500 × 15 A [%] + | not printed | p. 10 |
| 10 | Percentages: 25% discount of 3500 | 3500 × 25 A [%] − | not printed | p. 10 |

Notes on the examples:

- Example 6 needs DEG. The manual does not show how the display writes 27°17′17″.
- Example 7: log 456 ÷ ln 456 equals 1 ÷ ln 10 = 0.434294481…. The printed 0.4342944 is cut, not rounded, in the 8th digit. This is the only hint of the manual on rounding.
- Examples 9 and 10 can be tested only with an own choice for their results.

## Base-n calculator (p. 11, p. 12, p. 13, p. 17)

- Base-n and logical calculations belong in this mode; arithmetic and scientific ones in the scientific mode (p. 11).
- Display: the number at the right, the base (`DEC`, `HEX`, …; drawing `1F.` with `HEX`) in the place of the angle unit (decided 2026-12-28, cfx400-look.md), `K` at the left, the key indicator. No angle unit and no exponent.
- Keys: B clears the entry; C clears all but the memory, ends an overflow or an error, and goes to another mode when the display is cleared (see Modes). A switches between the home position and INV (p. 11).
- Home position: 0 to 9, ., =, + − × ÷. INV: DEC, BIN, OCT, HEX, the digits A to F, AND, OR, XOR, NEG, EXP, and = (table on p. 11).
- As in the scientific mode, each INV key needs its own A (examples on p. 12, p. 13).
- Operations: base conversions, the four operations, constants for + − × ÷, AND, OR, XOR, NEG (p. 17).
- NEG is the two's complement. NOT, the one's complement, is NEG minus 1 (p. 13). Logical operations work in binary, octal, and hexadecimal (p. 12).

Working range (figure on p. 12):

| Base | Range | Negative from |
|---|---|---|
| Decimal | −2147483648 to 2147483647; the figure also marks −99999999 and 99999999 | — |
| Hexadecimal | 80000000 to 7FFFFFFF (−2147483648 to 2147483647) | 80000000 |
| Octal | 40000000 to 37777777 (−8388608 to 8388607) | 40000000 |
| Binary | 10000000 to 1111111 (−128 to 127) | 10000000 |

### Examples of the manual

| # | Example as printed | Keys as printed | Result | Page |
|---|---|---|---|---|
| 1 | Base conversions: 7FFF₁₆ = 32767₁₀ | A [HEX] 7 A [F] A [F] A [F] A [DEC] | 32767 (decimal) | p. 12 |
| 2 | Arithmetics: 123₈ × AB₁₆ = 3771₁₆ | A [OCT] 123 A [HEX] × A [A] A [B] = | 3771 (hexadecimal) | p. 12 |
| 3 | 19₁₆ AND 1A₁₆ = 18₁₆ | A [HEX] 19 A [AND] 1 A [A] = | 18 (hexadecimal) | p. 13 |
| 4 | 50₁₆ OR 1101₂ = 5d₁₆ | A [HEX] 50 A [BIN] A [OR] 1101 = A [HEX] | 5d (hexadecimal; printed with a small d) | p. 13 |
| 5 | 5₁₆ XOR 3₁₆ = 6₁₆ | A [HEX] 5 A [XOR] 3 = | 6 (hexadecimal) | p. 13 |
| 6 | Negation of 1C₁₆ is FFFFFFE4₁₆ | A [HEX] 1 A [C] A [NEG] | FFFFFFE4 (hexadecimal) | p. 13 |

The manual prints no display for these either. Example 2 shows that HEX converts the number shown (123₈) and the calculation goes on in the new base. Example 4 shows that BIN after an operand changes the base of the next entry, and HEX after = converts the result.

## Time, alarm, stopwatch, light, sound

### Time and calendar (p. 2, p. 4, p. 15)

- The display shows the day of the week as two letters (`SU`), month and date (`6-30`), hours and minutes (`10:58`), seconds (`50`), and `PM` in the 12-hour system.
- A in the time mode switches between 12 and 24 hours. L lights the display.
- The calendar is automatic until 2079.
- Setting: hold B for a few seconds. The flashing position moves with C or A. Enter the value with the digit keys. B ends the setting. The year is entered with its last two digits, up to 2079.
- Order of the positions with A: second, hour, minute, year, month, date, and back to second. C goes the other way (figure on p. 4).
- While the second flashes, the 0 key on a time signal corrects the seconds (p. 4; the manual does not say to what value).

### Daily alarm and hourly signal (p. 3, p. 5)

- The alarm mode shows `AL`, the current time small at the top right (`10:58`), the alarm time large (`6:45`), and `AM` or `PM`. In the 24-hour system, the alarm time is shown in 24 hours.
- Setting: B starts it, C or A move the flashing position, the digit keys enter, B ends it.
- The alarm sounds for 20 seconds at its time every day until it is turned off. Any button stops it.
- With the hourly signal on, the watch sounds on every full hour.
- L in the alarm mode steps through four states: alarm and signal on, both off, alarm only, signal only, and back to both on.
- Marks: the bars `)))))` are the alarm mark, the bell is the time-signal mark.
- Holding A in the alarm mode sounds the buzzer (sound demonstration).

### Stopwatch (p. 3, p. 6, p. 16)

- The display shows `ST`, hours:minutes and seconds in the large row (`0:00 00`), and 1/100 s at the top right (`99`). `SPLIT` lights while a split time is shown.
- A starts and stops; L takes a split time, releases it, and resets a stopped watch. A signal confirms start and stop.
- The range is 23 hours 59 minutes 59.99 seconds. Then it can be reset and started again.
- Measuring modes: normal time, net time, split time, and first and second place.

Procedures of the manual (p. 6):

| # | Measurement | Buttons |
|---|---|---|
| a | Net time | A start, A stop, A restart, A stop, L reset |
| b | Split time | A start, L split, L split release, A stop, L reset |
| c | 1st and 2nd place | A start, L split (first runner finishes), A stop (second runner finishes; read the first time), L split release (read the second time), L reset |

### Other

- The battery is a CR-1616, about 2 years (p. 17). Accuracy ±15 seconds a month (p. 15). Both are out of scope.
- The manual names no tones, no lengths of beeps, and no pattern of the hourly signal.

## Own choices

The manual does not settle these cases. Each is a proposal, **not from the manual**; tests name it "own choice". Items marked **(decide)** need the user's decision; those marked "decided" the user approved.

### Calculator

- **Internal digits and rounding (decided 2026-12-28):** the calculator works with 12 significant digits and shows the first 8, cut and not rounded (example 7 hints at cutting). Each result is rounded to 12 digits, a tie away from zero; only the display cuts to 8. `2÷3×3=` shows `2.`.
- **Rounding in the build (own choice of the build):** each step of a calculation is rounded, so `1÷3=×3=` shows `0.9999999`. The functions work with many more digits and are rounded once.
- **Error display (decided 2026-12-28):** an error shows `E` at the left of the lower row and `0.` at the right. Every key but C does nothing until C clears. C then clears all but the memory.
- **Errors:** an argument outside the ranges of the table, a division by zero, a result beyond ±9.9999999 × 10⁹⁹, a 5th open bracket, and a 13th pair of brackets in one calculation are errors. A result smaller than 10⁻⁹⁹ in size becomes 0. A result is beyond the range when it reaches 10¹⁰⁰ after the rounding to 12 digits; a typed number such as `10 EXP 99` is checked when a key takes it. tan of 90° and its odd multiples is an error in DEG and GRA; in RAD no number is exactly π/2.
- **sin 30 in RAD (decided 2026-12-28):** the range |x| ≤ 8π (25.13…) of p. 17 counts, so `30` sin in RAD shows `E`. The case `3` sin in RAD (`0.14112`) shows the unit instead.
- **Brackets (decided 2026-12-28):** "12 pairs nestable in 4 levels" means at most 4 brackets open at once and at most 12 in one calculation. = closes the open brackets; `)` without an open one does nothing.
- **Count of brackets (own choice of the build):** the count starts again after =, Min, M+, M−, and C, also when a constant or no waiting operation is involved.
- **Priority (decided 2026-12-28):** xʸ and x^(1/y) come before × ÷, which come before + −; equal operations go from left to right: `2×3 xʸ 2=` is 18, `2 xʸ 3 xʸ 2=` is 64.
- **Operation keys (decided 2026-12-28):** an operation key directly after another replaces it: `2+×3=` is 6.
- **Operation keys and brackets (own choice of the build):** = or `)` directly after an operation key drops it: `2+=` shows `2.`. A number shown before `(` is dropped: `7(3+4)=` is 7.
- **Normal display:** a result from 0.01 up to below 10⁸ in size is shown normally; 0.01 itself is normal. Zeros at the end of the decimals are not shown in a result.
- **Constants (decided 2026-12-28):** with ×, the first number is the constant (manual). With + − ÷, the number before the doubled key is the constant too, and it is the second operand, as on the MG-880: `12++3=` `15.`, `10=` `22.`; `20−−5=` `-15.`, `30=` `10.`; `4÷÷8=` `2.`. The same key twice gives the constant.
- **Constants:** another operation key or C ends the constant, and `K` goes out.
- **Constants in the build (own choice of the build):** = without a new number takes the number shown: `12++=` is 24. `(` also ends the constant. A doubled key gives a constant only while no other operation waits and no bracket is open; else it only replaces: `2+3××4=` is 14.
- **Percent:** a × b % shows a × b ÷ 100; + then shows a plus it, − shows a minus it. a ÷ b % shows a ÷ b × 100. Other uses of % do nothing: % works only when a × or ÷ is the one waiting operation, no bracket is open, and a second number was given. The result of + or − after % finishes the calculation.
- **Memory:** Min, M+, and M− also finish an open calculation, like =; with a constant, only when a new number was typed. `M` lights while the memory is not 0. A memory beyond the range is an error, and the memory stays as it was. Base-n has no memory keys; the memory stays.
- **Sexagesimal display (decided 2026-12-28):** the result of °′″ ← shows degrees, minutes, and seconds in the 8 digits, separated by small marks in the drawing of the display; seconds are cut to whole seconds when the digits do not suffice. From 10 000° on, °′″ ← shows the decimal number unchanged (decided 2026-12-28).
- **Sexagesimal display in the build (own choice of the build):** minutes and seconds take two digits each, and the seconds are always whole, as in `27°17′17` (example 6): degrees below 10 000 leave no digits for more. °′″ ← changes only the display: the value stays decimal for the next key, and DEG, RAD, GRA, L, and A keep the text.
- **°′″ → (decided 2026-12-28):** it takes the number shown as degrees, a second press as minutes, a third as seconds, and shows the decimal value each time: `12 °′″ 30 °′″ 45 °′″` shows `12.5125`.
- **°′″ → in the build (own choice of the build):** the presses show `12.`, `12.5`, `12.5125`. A press counts as the next part only if a number was typed since the one before; after the third part, or after another key, the next press takes degrees again. Except for these keys, which keep the parts: L and A; the digits, the point, EXP, and +/− while a number is typed; B, which corrects the number being typed (`12 °′″ 3 B 30 °′″` shows `12.5`); and DEG, RAD, GRA, which change only the unit. Minutes and seconds count in the direction of the degrees: −12 and 30 minutes is −12.5.
- **F1 and F2:** a function key brings the indicator home; a digit, an operation key, or B also does. C sets it home.
- **Entry:** further digits beyond 8 do nothing; a second point does nothing; +/− after EXP changes the sign of the exponent. A digit after a result starts a new number, and a third exponent digit pushes out the first (both decided 2026-12-28). EXP without a typed number takes 1, as on other Casio calculators. A typed number shows its zeros at the end until a key takes it. B also after a result: the number shown becomes 0, and the calculation stays. DEG, RAD, and GRA change only the unit; a number being typed goes on.
- **C1 and C2 (decided 2026-12-28):** shown for 1 s on entering the mode, then `0.`; any key ends it early.
- **Reaching the mode (decided 2026-12-28):** the watch opens in the time mode; C there shows `C1` and then `0.`. For the mode order, see Time and modes.
- **Leaving a calculator mode:** when the watch returns to the time by itself, the calculation is cleared; the memory and the angle unit stay. The angle unit is DEG after a new battery.

### Base-n

- **Home position (decided 2026-12-28):** lower left, as the display drawing on p. 11 shows; INV is the lower right, where the base-n labels stand. L does nothing in base-n.
- **Hex digits (decided 2026-12-28):** shown as `A b C d E F`, as on a seven-segment display; example 4 prints a small d.
- Digits that do not exist in the current base do nothing. The point does nothing. EXP in INV does nothing.
- Division cuts the result to an integer. A result outside the range of the base is an error.
- **Decimal range (decided 2026-12-28):** the display has 8 digits, so a decimal result beyond −99999999 or 99999999 is an error, although the figure reaches ±2147483647. HEX, OCT, and BIN keep 32, 24, and 8 bits. A conversion that does not fit its base is an error.
- **Priority (decided 2026-12-28):** × ÷ before + −, these before AND, AND before OR and XOR; equal ones from left to right. Constants only for + − × ÷.
- **Reaching the mode (decided 2026-12-28):** C with a cleared display in the scientific mode shows `C2`, then `0.` with `DEC`; C with a cleared display in the base-n mode goes on to the alarm mode; both only without an operation in the mode (see Time and modes). The base-n mode starts in DEC; the memory and the angle unit stay.
- Negative numbers show with a minus sign in DEC and as the two's complement in the other bases.
- **Cleared display (own choice of the build):** the display is cleared at the start, after C, and on entering a mode, until a key other than L or A. In both modes, a key that does nothing leaves it cleared: `)` without an open bracket and % outside a × b or a ÷ b in the scientific mode, a digit of no base, the point, and EXP in base-n. B ends it.
- **The name of the mode (own choice of the build):** a key during `C1` or `C2` ends the name and then acts as usual; so C C in a cleared scientific mode goes to base-n and on to the alarm mode, a third C to the stopwatch, and a fourth to the time. The plugin ends the name after 1 s.
- **Entering (own choice of the build):** the base-n mode starts anew each time, in DEC and at home; the scientific mode comes back with `0.`, at home, with its memory and angle unit.
- **Memory and unit (own choice of the build):** `M` and the angle unit are not shown in base-n; the memory stays.
- **Keys that do nothing (own choice of the build):** a digit of no base, the point, and EXP in INV change nothing, not even the indicator: INV stays lit. Every other key in INV brings the indicator home.
- **Logic in DEC (own choice of the build):** AND, OR, XOR also work in DEC, on the two's complement: `1` NEG AND `255` is `255.`.
- **Division (own choice of the build):** it cuts toward zero: `7` NEG `÷2=` is `-3.`.
- **Entry (own choice of the build):** up to 8 digits of the base; leading zeros do not count; a digit after a result starts a new number. 8 digits with the highest bit set are negative in HEX, OCT, and BIN: `10000000` in BIN is −128.
- **NEG (own choice of the build):** the negative of the number shown, with the range check of a result; after an operation key it becomes the second number: `5+2` NEG `=` is `3.`.
- **Base keys (own choice of the build):** a base key converts the number shown, an entry or an operand, and ends the entry; the next digit starts a new number in the new base. A number that does not fit the new base is an error, and the base stays: `200` BIN shows `E` with `DEC`.
- **Error (own choice of the build):** as in the scientific mode, `E` and `0.`; A does not switch INV in an error; C clears all but the base.

### Time and modes

- **Return to the time (decided 2026-12-28):** after the last key, the calculator modes return at the 6th change of the minute, and the alarm mode at the 3rd. So the time lies between 5 and 6, and between 2 and 3 minutes, as the manual says.
- Days of the week: SU, MO, TU, WE, TH, FR, SA.
- **Year (decided 2026-12-28):** the two digits stand for 1980 to 2079.
- **Holding B (decided 2026-12-28):** B starts the setting after it is held for 2 s.
- **New watch (decided 2026-12-28):** a new watch, and one whose kept state is damaged, starts in 12 hours, with no difference to the computer, DEG, and an empty memory.
- The 0 key on the time signal sets the seconds to 00; with 30 to 59 seconds, the minute goes up by one, as on other Casio watches.
- A date that does not exist after the setting (30 February) becomes the last day of the month. Digits beyond the range of a position (hour 25) do nothing.
- In the 12-hour system, `AM` or `PM` shows in the time and the alarm mode. The 12/24 choice also applies to the alarm and the setting.
- C leaves the alarm and the stopwatch modes at once; only the calculator modes need a cleared display.
- **Mode order (decided 2026-12-28):** C steps through time, scientific, base-n, alarm, stopwatch, and back to the time, as the manual says.
- **What counts as an operation (decided 2026-12-29):** the manual does not say it. Every key but C counts, also L or A alone and a key that does nothing. A key that only ends the sounding alarm does not count. C that clears a calculator does not undo it: after a calculation, the first C clears and the second goes to the time. The count starts anew on entering a mode. In the setting of the alarm, C only moves the position.
- **Opening (decided 2026-12-28):** the watch opens in the time mode. It keeps only the memory, the angle unit, the 12/24 choice, the difference to the computer's time, and the alarm (see Alarm and sounds); a calculation in progress is not kept.
- **Digits in the setting (decided 2026-12-28):** a digit enters from the right into the two digits of the position (hour 10, then `2` `3`: `2`, `23`); if the two digits are beyond the range, the digit alone is taken (`2` `5`: `2`, `5`); if that is beyond the range too, the position stays (month 6, then `0`: `6`). The hour is typed in 24 hours and shown in the system set. Digits other than 0 do nothing while the seconds flash. The time runs on during the setting.
- **Year in the setting (decided 2026-12-28):** while the year flashes, the lower row shows its four digits (`2026`) in place of hours and minutes, and the seconds are dark; the upper row stays.

Own choices of the build:

- **Holding B:** the hold counts only for a B pressed in the time mode outside the setting, with no key since; a B that ends the setting and is held starts nothing. A B held in a calculator mode only clears the entry.
- **Return:** the return counts the minutes of the shown time from the minute of the last key; if the time goes back, it counts from the new minute. The setting of the time has no return. A key during `C1` or `C2` counts as a key.
- **Setting:** setting the seconds also sets the parts of a second to 0. Each digit changes the difference at once. The date takes 1 to 31 in every month: a typed date that the month does not have (`31` in June) is shown as typed until B or until the date changes by itself, and counts as the last day of the month; the day of the week is that of the last day. A month or a year typed after it keeps the typed date: 31 May, month `6`, shows `6-31` and counts as 30 June; then `7` gives 31 July.
- **Flashing:** the flashing position is shown in the first half and dark in the second half of each second, counted from the last key, so that a key shows its digit at once.
- **Display of the time:** the hour has no leading zero, also in 24 hours (`0:05`), and neither have month and date (`7-4`). The upper row shows the day of the week at the left and the date at the right; the lower row the hours and minutes, the seconds at their right in the size of the hours, as photo W of cfx400-look.md shows, and `AM` or `PM` at its left. The key function indicator, `M`, and the angle unit are not shown in the time mode.
- **Kept state:** JSON in the file `casio-cfx-400-state.json` in the folder `Calcseum` of the local application data: `{"difference": ticks, "is24Hour": true, "unit": "Rad", "memory": "5E0", "alarm": minutes of the day, "isAlarmOn": true, "isSignalOn": false}`, the memory with all its 12 digits. The three values of the alarm may each be missing. It is damaged when it is not JSON, a value is missing or of the wrong kind, the unit is unknown, the memory has more than 12 digits or is beyond the range, the difference is over 36 600 days, or the alarm is not a whole number from 0 to 1439; other values are ignored. The plugin writes it after each key that changes it, in one step through a temporary file; a failed write goes unnoticed, and the next change tries again. A damaged file is replaced at the next change.

### Alarm and sounds

- **Sounds (decided 2026-12-29):** the alarm, the hourly signal, and the beeps are a single tone of 2048 Hz; the hourly signal is one beep of 0.1 s, the start/stop beep 0.05 s; the alarm beeps 4 times a second for 20 s.
- **Stopping the alarm (decided 2026-12-29):** the button or key that stops the alarm does nothing else.
- **New watch:** the alarm is at 0:00 (`12:00 AM`), alarm and signal are off. Setting the alarm does not turn it on.
- **Setting:** B starts it at once, at the hour; A and C both change between hour and minute. Digits enter as in the setting of the time, the hour in 24 hours. L does nothing.
- **Return:** without a key, the alarm mode returns to the time at the 3rd change of the minute, also out of its setting; the set value stays.
- **When it sounds:** when the shown time runs into the alarm minute or a full hour, in every mode, also while the watch is minimized. A time that jumps past it, by setting or because the computer slept, sounds nothing. If both fall together, only the alarm sounds.
- **Kept state:** the alarm time and the on or off state of alarm and signal are kept. A state file without them is not damaged: they are those of a new watch.

Own choices of the build:

- **Running and jumping:** a step of the computer's time of more than 0 and at most 5 s is running; a longer or a negative one is a jump. So a short stall of the app loses no alarm. A change of the time by the keys is never running.
- **Length:** the alarm sounds while the computer's time lies within 20 s after its start; a jump out of these 20 s ends it at once. The 80 beeps last 0.125 s each, with equal gaps.
- **Stopping:** the key that stops the alarm counts as a key for the return. It leaves `C1` and `C2` as they are, starts no demonstration, and a B that is held after it starts no setting. A key during an alarm that is not heard, because the sound is off or there is no device, also only ends it.
- **Demonstration:** it lasts as long as A is held, and starts anew each 20 s. In the setting, A only moves the position. Another key ends the demonstration and then acts as usual, and so does the return to the time, which counts from the press of A. An alarm that falls into it starts anew and goes on when A goes up. The hourly signal does not sound during it.
- **Sound off and on:** "sound on" brings back the rest of the alarm or of the demonstration, not a signal.
- **Display:** the current time in the upper row has no `AM` or `PM`; the one shown belongs to the alarm time. The marks also show with `C1` and `C2`. The flashing is as in the setting of the time.

### Stopwatch and light

- The stopwatch runs on in other modes and starts at zero when the watch is opened (decided 2026-12-29). It does not depend on the time shown or set.
- At 23:59:59.99 it stops; A does nothing until L resets it.
- A restart while `SPLIT` is lit keeps the split time shown. L at zero does nothing. The stopwatch mode does not return to the time by itself.
- L lights the display only in the time mode, as long as it is held.

Own choices of the build:

- **Running time:** the stopwatch measures the time that has passed since the watch was opened, which no setting of the computer's clock changes. A key counts at its press. The measured time is cut to 1/100 s in the display, not rounded; a restart goes on from the exact time. On Windows the stopwatch counts the sleep of the computer, on Linux and macOS it does not; this follows from the clock of .NET and is not tested.
- **Keys without effect:** B, the digits, the point, and the operations do nothing in the stopwatch mode.
- **End of the range:** the stop at 23:59:59.99 makes no beep, and neither does A after it. A split time that is shown then stays until L.
- **Beep:** a key that stops the alarm does not start or stop the stopwatch, and makes no beep. With the sound off, the beep is silent and does not come back.
- **Light:** it also works in the setting of the time. Another key keeps it on as long as the time mode stays; C to the scientific mode ends it, also while L is still held. The L that stops the alarm does not light. When the window loses the focus, an L held on the computer keyboard counts as let go.
- **Speed of the display:** while the 1/100 s run on the display, the plugin looks at its clock about 60 times a second, else 20 times.

### Web version

Where the web version differs from the desktop app. The tones are the same.

- **Hidden page (decided 2026-12-29):** a hidden page counts as not shown. An alarm or a signal of this time does not sound, and none is made up later. The time and the stopwatch are right at the return.
- **Return during an alarm (decided 2026-12-29):** at the return to the page within the 20 s of an alarm that began before, its rest is heard.
- **Sound that the browser refuses (decided 2026-12-29):** a browser allows sound only after an action of the user. An alarm that it keeps silent shows no message; only the documents explain it.
- **Kept state (decided 2026-12-29):** the browser keeps the same values under the name `cfx-400.state`, with the same rules for a damaged state. If it refuses, the values stay until the page is closed, without a message.
- **Touch (decided 2026-12-29):** for a finger, the area of B is as large as that of C, 42 × 38 units, because the pusher is tiny on a phone.

Own choices of the build:

- **Return of a hidden page:** the time of the absence counts as a jump, also when it is shorter than 5 s. An alarm that began before the absence runs on by its 20 s. When the page is hidden, all keys go up, so a held B starts no setting meanwhile.
- **Kept state:** the JSON has the names and limits of the desktop file, but the difference is in whole milliseconds. It is written after each key that changes it. With two windows, the last change stays (decided 2026-12-29).
- **Computer time:** the local time of the browser without its time zone. A change to summer time is a jump, as on the desktop.
- **Running time:** the clock of the browser that no setting changes, rounded to milliseconds. Whether it counts the sleep of the computer is up to the browser and is not tested (decided 2026-12-29).
- **Speed of the display:** the time, the name of the mode, the hold, and the flashing follow the frames of the browser. A key passes the time first, so it counts at its press.
- **Area of B:** x −20 to 22, y 41 to 79 of cfx400-look.md, under the other buttons and keys, and only for a finger. The mouse and a pen need the 30 × 24 units of the desktop.
- **Held finger:** a small move of the finger or a long press does not end the hold of a key.
- **Opening the sound output:** each click, touch, and key on the watch opens it, also without a tone and on the free case, so that the browser allows an alarm that comes later without a key. It pauses after 30 s of silence, and the next tone opens it again.
- **Late sound:** if the browser allows the sound within 0.5 s after the start of the alarm or of the demonstration, it is heard from its start, because opening the device takes a moment; later, only the rest is heard. The same counts when the browser interrupts the sound, as for a call. Nothing is heard of an alarm that is over or that a key ended. A signal or a beep is heard up to 1 s after its end, else not at all.
- **Sound off, hidden page:** both end a tone at once. When the sound is on and the page visible again, the rest of the alarm or of the demonstration is heard, not a signal or a beep. The choice `Sound` is common to all models of calcseum-models.
- **Limits:** after loading, the watch can be silent until the first click, touch, or key on it. A phone with its screen off, and a window that the browser counts as hidden, sound nothing. An iPhone that is set to silent stays silent.
