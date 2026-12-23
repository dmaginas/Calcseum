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
- arc is a prefix for sin, cos, and tan and leaves the display unchanged (M p. 19). Silent: arc before another key.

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

## Display

- Positions: sign, 10 digits with a separate position for the decimal point, exponent sign, 2 exponent digits (M p. 23).
- Power-on shows a zero with a decimal point (M p. 24).
- No leading zero: `.04` (M p. 8). Results have no trailing zeros: `37.5` (M p. 4). Entry keeps them: `9.10` (M p. 13). Integers end with a point: `12.` (M p. 1).
- Results above 10^10 or below 10^-2 use scientific notation (M p. 12, 22): `9.754604237   11`, `1.025156916-12`. Silent: exactly 10^10 and 10^-2.
- Display while typing: CHS after CLx `-0.` (M p. 14), EEX and CHS after 9.109 `9.109   -00` (M p. 13), decimal point first `.`, after CHS `-.` (M p. 19).
- A number entered with EEX keeps its entered form after ENTER (M p. 10).
- ENTER makes the display blink once (M p. 2). Silent: the duration.

## Stack

- ENTER copies x to Y, y to Z, z to T; t is lost (M p. 6). The next number replaces x (M p. 2).
- `+ − × ÷` give y+x, y−x, y×x, y/x. The stack drops and t stays in T and Z (M p. 6, 7). x^y drops the same way (M p. 11).
- √x, 1/x, log, ln, e^x change only X (M p. 17).
- sin, cos, tan, and their arc versions keep Y and Z and copy z to T; t is lost (M p. 17).
- R↓ moves t to Z, z to Y, y to X, x to T. x⇄y swaps X and Y (M p. 16).
- A number entered after a calculation lifts the stack (M p. 3), also a number or RCL after R↓ (M p. 16). A number or RCL directly after STO does not (M p. 15).
- STO and RCL use one memory that calculations do not change (M p. 15).
- Silent: lift after CLx, x⇄y, π, and RCL; RCL directly after ENTER; what CLR does to stack and memory.

## Entry

- CHS works before and after the digits (M p. 14). Directly before a number it makes the new number negative: after ENTER with -3, CHS shows `3.`, then 4 shows `-4.` (M p. 14).
- EEX after 15.6 changes nothing visible until a digit: 1 shows `15.6   01`, 2 shows `15.6   12`. EEX without a number starts with `1.` (M p. 13).
- A negative exponent needs CHS before its digits (M p. 13).
- Silent: more than 10 digits, a second decimal point, a third exponent digit, CHS after exponent digits.

## Errors and range

- Improper operations show a blinking zero, CLx resets it: division by zero, √ of a negative number, ln, log, or x^y with x ≤ 0, arcsin or arccos with |x| > 1 (M p. 22). Silent: the stack afterwards, other keys while it blinks (then as in E), tan 90°.
- From a magnitude of 10^100, by calculation or entry, the display shows `9.999999999   99`; below a magnitude of 10^-99 the number is zero (M p. 22). Silent: the sign of a negative overflow.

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

## Print simplifications in the manual

These printed values are not displays of the calculator. Tests use the form of the section Display.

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
- p. 33: `2.54 STO 5↑12×3+RCL×` `160.02`; `2672↑2341 STO−1↑.35−×RCL÷12×6.5÷100×` `16.96710808`
- p. 35: `3↑4+↑25↑7↑9+√x×log↑6+×` ends with `56.`
- E: `2.02 ln e^x` `2.02`
