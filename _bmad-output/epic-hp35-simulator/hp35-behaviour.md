# HP-35 behaviour

The behaviour that the simulator has to reproduce, in our own words. Two sources:

- **M p.** = HP-35 Operating Manual, part number 00035-90008, with the printed page (<https://literature.hpcalc.org/items/735>; read as scans on 2026-12-23)
- **E** = emulator with the original ROM v4, <https://ashleyf.github.io/HP35/?v=4>

`↑` is ENTER. "Silent" means that the manual does not say it: observe it in E, then record the result here before the test is written.

## Keys (M cover, fold-out)

| Row | Keys |
|---|---|
| Switch | OFF/ON |
| 1 | x^y, log, ln, e^x, CLR |
| 2 | √x, arc, sin, cos, tan |
| 3 | 1/x, x⇄y, R↓, STO, RCL |
| 4 | ENTER↑ (wide), CHS, EEX, CLx |
| 5 | −, 7, 8, 9 |
| 6 | +, 4, 5, 6 |
| 7 | ×, 1, 2, 3 |
| 8 | ÷, 0, decimal point, π |

- log has base 10, ln has base e (M p. 17). Angles are in degrees (M p. 18, 19). π is 3.141592654 (M p. 9).
- arc is a prefix for sin, cos, and tan and leaves the display unchanged (M p. 19).
- arc keeps a number entry open and changes nothing else: `.5 arc 3` shows `.53`, `2↑3+ arc 4` gives X 4 and Y 5, `5 STO arc 6` replaces X. It only ends the blinking of an error. arc twice counts once. Every key other than sin, cos, tan, and arc cancels it and does its usual work: `.5 arc 3 sin` is the sine of .53, `4 arc √x` shows `2.` (E).

## Computer keyboard

Our own choice, not from the manual:

| Key | Calculator key |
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

The other calculator keys have no key on the computer keyboard.

### Key press

Also our own choice, without a source: a key counts when it goes down, not when it is released. A key that is held down counts once; the repeats of the system are ignored.

## Display

- Positions: sign, 10 digits with a separate position for the decimal point, exponent sign, 2 exponent digits (M p. 23).
- Power-on shows a zero with a decimal point (M p. 24).
- The switch of E is no source for power-on: it only darkens the display, and the calculator goes on calculating with its old registers. Observed on 2026-12-23. That switching on empties the stack and the memory is our own decision (REQ-13), without a source.
- No leading zero: `.04` (M p. 8). Results have no trailing zeros: `37.5` (M p. 4). Entry keeps them: `9.10` (M p. 13). Integers end with a point: `12.` (M p. 1).
- Results above 10^10 or below 10^-2 use scientific notation (M p. 12, 22): `9.754604237   11`, `1.025156916-12`. Exactly 10^10 uses scientific notation, exactly 10^-2 does not: `.01` (E).
- Results from 10^-2 up to 10^-1 show ten places after the point; further digits are cut off, not rounded, and stay in X: `2↑30÷` shows `.0666666666`, `1.234567891↑100÷` shows `.0123456789` (E).
- Display while typing: CHS after CLx `-0.` (M p. 14), EEX and CHS after 9.109 `9.109   -00` (M p. 13), decimal point first `.`, after CHS `-.` (M p. 19).
- A number entered with EEX keeps its entered form after ENTER (M p. 10).
- ENTER makes the display blink once (M p. 2). In E every key darkens the display for 30 to 65 ms, ENTER too.

## Stack

- ENTER copies x to Y, y to Z, z to T; t is lost (M p. 6). The next number replaces x (M p. 2).
- `+ − × ÷` give y+x, y−x, y×x, y/x. The stack drops and t stays in T and Z (M p. 6, 7). x^y drops the same way (M p. 11).
- √x, 1/x, log, ln, e^x change only X (M p. 17).
- sin, cos, tan, and their arc versions keep Y and Z and copy z to T; t is lost (M p. 17).
- R↓ moves t to Z, z to Y, y to X, x to T. x⇄y swaps X and Y (M p. 16).
- A number entered after a calculation lifts the stack (M p. 3), also a number or RCL after R↓ (M p. 16). A number or RCL directly after STO does not (M p. 15).
- STO and RCL use one memory that calculations do not change (M p. 15).
- A number also lifts the stack after x⇄y. It does not after ENTER, CLx, CLR, and an error (E).
- EEX and the decimal point start a number like a digit and lift by the same rule (E).
- CLR sets X, Y, Z, and T to zero. CLx sets only X to zero (E).
- π and RCL enter a number by the same rule: they lift after a number entry, a calculation, R↓, x⇄y, π, and RCL, and replace X after ENTER, CLx, CLR, STO, and an error. A number after them lifts (E).
- After CHS outside a number entry, π and RCL lift X with its present sign: `2↑3+ CHS CHS π` gives Y 5 (E).
- STO ends the entry and keeps the entered form visible: `123.450 STO` shows `123.450`, then CHS `-123.450`. The next number replaces X, also after a calculation: `1↑2+ STO 5` gives X 5 and Y 0. CHS before STO does not make the next number negative (E).
- CLR also clears the memory, CLx does not. The memory keeps the sign of a zero (E).
- A number after a function lifts, also after an overflow (E).

## Entry

- CHS works before and after the digits (M p. 14). Directly before a number it makes the new number negative: after ENTER with -3, CHS shows `3.`, then 4 shows `-4.` (M p. 14).
- EEX after 15.6 shows `15.6   00` (E), then 1 shows `15.6   01`, 2 shows `15.6   12` (M p. 13). EEX without a number starts with `1.   00` (E).
- The manual asks for CHS before the digits of a negative exponent (M p. 13). The ROM also accepts it after them (E, see below).
- Observed in E:
  - Digits after the tenth are ignored. Leading zeros count and are shown: `005.`, `0.005`. The decimal point does not count.
  - A second decimal point is ignored.
  - A third exponent digit pushes out the first: `1 EEX 1 2 3` shows `1.   23`.
  - CHS after EEX changes the sign of the exponent, before and after its digits, as often as pressed.
  - The decimal point after EEX resets the exponent to a positive 00: `5 EEX CHS 1 .` shows `5.   00`, then 2 shows `5.   02`.
  - A second EEX is ignored.
  - EEX after a number that is zero so far appends the digit 1: `0 EEX` shows `01.   00`, `. EEX` shows `.1   00`, `0.0 EEX` shows `0.01   00`. With ten zeros, EEX is ignored.
  - CHS outside a number entry changes the sign of X. If a digit, point, or EEX follows, the new number is negative, also after pressing CHS twice, and Y gets the number with its sign before the last CHS: `2↑3+ CHS 4` gives X -4 and Y 5, `2↑3+ CHS CHS 4` gives X -4 and Y -5.
  - `CLx CHS` gives a negative zero. ENTER, x⇄y, and R↓ keep its sign; a calculation with the result zero shows `0.`.
  - After ENTER, CHS changes the sign and keeps the entered form. x⇄y and R↓ show the usual form: `123.450 ↑ x⇄y` shows `123.45`.
  - `. ↑` shows `.` with the value zero.

## Errors and range

- Improper operations show a blinking zero, CLx resets it: division by zero, √ of a negative number, ln, log, or x^y with x ≤ 0, arcsin or arccos with |x| > 1 (M p. 22).
- After a division by zero, X is zero and the stack has dropped: `1↑2↑3↑0÷` leaves X 0, Y 2, Z 1, T 1. The zero blinks about 200 ms on and 200 ms off. Not only CLx but every key ends the blinking and then does its usual work with X = 0; a number replaces this zero without a lift. 0÷0 is an error too (E).
- An improper function sets X to zero, blinks, and the next number, π, or RCL replaces this zero. The rest of the stack depends on the key (E, from `1↑2↑3↑` and an improper x):
  - √x, 1/x, ln, log: Y 3, Z 2, T 1, unchanged.
  - x^y: Y 3, Z 2, T 1, so the stack does not drop, unlike after a division by zero.
  - arcsin, arccos: the improper x moves to Y, and the stack lifts: `1↑2↑3↑1.1 arc sin` gives X 0, Y 1.1, Z 3, T 2.
- A negative zero is improper for √x, 1/x, ln, log, and as x of x^y. For sin, tan, arcsin, and arctan it gives `0.`, for cos and e^x `1.`, for arccos `90.` (E).
- `0↑2 x^y` shows `1.`, `0↑0 x^y` is an error (E).
- tan 90° is an overflow, not an error. The result has the sign of the sine: positive for 90, -270, and 450, negative for -90, 270, and -450. E shows `9.99999999   99`; Calcseum shows `9.999999999   99` like every overflow (E, last digit by M p. 22).
- From a magnitude of 10^100, by calculation or entry, the display shows `9.999999999   99`; below a magnitude of 10^-99 the number is zero (M p. 22). An overflow keeps its sign: `-9.999999999   99` (E).
- During entry the limit applies at once: `10 EEX 9 9` shows `9.999999999   99`, `.01 EEX CHS 9 9` shows `0.`. This ends the entry; the next number replaces it without a lift (E).

## Known deviations: modern mathematics

The manual prints the values of the original algorithms. Calcseum rounds the exact result to 10 digits after each step. Recomputed on 2026-12-23:

| M p. | Case | Manual | Calcseum |
|---|---|---|---|
| 9 | 2↑3÷8 x^y | 3.999999999 | 4. |
| 10 | 17↑1.05 x^y | 2.292018319 | 2.292018318 |
| 18 | ln 3.191489362 | 1.160487693 | 1.160487692 |
| 18 | then × 25000 | 29012.19233 | 29012.1923 |
| 18 | sin 30.5 | .5075383628 | .507538363 |
| 18 | cos 150 | -.8660254041 | -.8660254038 |
| 19 | arctan 10.2 | 84.40066068 | 84.40066066 |
| 32 | problem 6 | 6949.392474 | 6949.392468 |
| 33 | problem 7a | 4.33012702 | 4.330127019 |
| 33 | problem 7b, angle | 36.86989764 | 36.86989765 |
| 33 | problem 7b, hypotenuse | 5.000000003 | 4.999999999 |

E shows 80.99999994 for `2↑9 x^y`; Calcseum shows 81.

Where the original algorithm loses accuracy, the difference is larger than the last digits. Calcseum shows the exact result here too (recomputed with mpmath on 2026-12-23):

| Case | E | Calcseum |
|---|---|---|
| `89.99999999 tan` | 9.99999999   99 | 5729577951. |
| `1 EEX 9 cos` | .1714592889 | .1736481777 |
| `1 EEX 50 sin` | -.3468196899 | -.984807753 |
| `1 EEX CHS 50 sin` | 0. | 1.745329252-52 |

## Print simplifications in the manual

These printed values are not displays of the calculator. Tests use the form of the section Display.

- p. 13 prints no exponent directly after EEX; the ROM shows `00` (E, decided on 2026-12-23).
- p. 15 prints `.20` for 5÷25; the display has no trailing zeros.
- p. 11 prints shortened values, for example `179.86`.
- Some integers are printed without the decimal point: p. 10, 14, and 18.

## Examples (M)

- p. 1, 2: `12↑3` with + `15.`, − `9.`, × `36.`, ÷ `4.`; `3↑+` `6.`; `3↑×` `9.`
- p. 3: `1↑3+5+7+9+` ends with `25.`; `2↑4×6×8×10×` ends with `3840.`
- p. 4: `2↑3+4÷5+6×` shows `5.` `1.25` `6.25` `37.5`
- p. 4, 5: `12↑1.58× 8↑2.67× + 16↑.54× +` shows `18.96` `21.36` `40.32` `8.64` `48.96`
- p. 5: `7↑3+5↑11+×13↑17+×` shows `10.` `16.` `160.` `30.` `4800.`
- p. 7: `3↑4×5↑6×+` `12.` `30.` `42.`
- p. 8: `49 √x` `7.`; `25 1/x` `.04`; `3↑×4↑×+√x` `9.` `16.` `25.` `5.`
- p. 9: `3↑×π×` `28.27433389`; `9↑2 x^y` `512.`
- p. 10: `1972↑1965−1/x` `.1428571429`, then `1.37 EEX 9↑926 EEX 6÷` `1.479481641`, then `x^y` `1.057551118`
- p. 12: `987654↑×` `9.754604237   11`, then `1/x` `1.025156916-12`
- p. 14: `CHS 3↑CHS 4×5 CHS×6 CHS×` shows `12.` `-60.` `360.`
- p. 15: `25 STO`; `1 RCL÷` `.04`; `3 RCL÷` `.12`
- p. 16: `1↑2↑3↑4`, then R↓ four times restores the stack
- p. 16: `2↑9 x⇄y x^y` `512.`
- p. 17: `2↑10 x^y` `100.`
- p. 18: `CHS 25.6 tan` `-.4791197214`
- p. 19: `.3 arc sin` `17.45760312`; `CHS .7 arc cos` `134.427004`
- p. 22: `5 ln` `1.609437912`
- p. 32: `3 1/x 6 1/x + 1/x` `2.`; `292 1/x 1+1/x 15+1/x 7+1/x 3+` `3.141592653`
- p. 32: `3↑4×5↑6×+7↑8×+` `98.`; `3↑4+5↑6+×7↑8+×` `1155.`; `4↑5×7÷29↑3÷11÷+19↑2↑4+÷13↑π+4÷+×` `26.90641536`
- p. 32, problem 6: `45 cos 150 cos × 45 sin 150 sin × 60 cos × + arc cos 60 ×`
- p. 33, problem 7a: `30↑ tan x⇄y cos 5×` shows x, then `×` shows y `2.5`
- p. 33, problem 7b: `3↑↑4÷ arc tan` shows the angle, then `sin ÷` the hypotenuse
- p. 33: `2.54 STO 5↑12×3+RCL×` `160.02`; `2672↑2341 STO−1↑.35−×RCL÷12×6.5÷100×` `16.96710808`
- p. 35: `3↑4+↑25↑7↑9+√x×log↑6+×` ends with `56.`
- E: `2.02 ln e^x` `2.02`
