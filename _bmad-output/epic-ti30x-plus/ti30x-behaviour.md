# Behaviour of the TI-30X Plus MathPrint

As of 2027-01-01. This document covers all stories, 1 to 24. The user owns a device. The owner takes no more readings since 2026-12-30; what no source shows is an own choice of the story that needs it.

## Sources, in the order of their rank

1. **Guidebook:** Texas Instruments, *Wissenschaftlicher Schulrechner TI-30X Plus MathPrint™ Handbuch*, software 1.0, May 2018 (German, 72 PDF pages; a copy of the user, not in the repository). Page numbers here are the printed ones; the PDF page is 4 higher. The guidebook shows the screen after most examples.
2. **Device:** the TI-30X Plus MathPrint of the user. A reading names its number, for example D3, and its date.
3. **Own calculation:** only for digits that no other source shows, calculated with far more than 13 digits and rounded as the section Digits states.
4. **Standard:** NIST Special Publication 811, Appendix B.8, for the factors of the conversions of units, which the guidebook does not name: <https://www.nist.gov/pml/special-publication-811/nist-guide-si-appendix-b-conversion-factors/nist-guide-si-appendix-b8> (read on 2026-12-31).

The guidebook warns that the real screen can differ slightly from its pictures (p. 7). If the device differs, the reading applies and is noted here.

## Display (guidebook p. 1, 2; measured from its screen pictures)

- The display has 192 × 72 dots: a status line of 8 rows and four text lines of 16 rows. A character of the normal font takes 12 dots, so a line has 16 characters. All 240 large screen pictures of the guidebook fit this grid.
- Numerators, denominators, and exponents use a smaller font.
- The entry stands at the left. The result stands at the right of the same line if there is room, otherwise at the right of the next line.
- A fraction, root, or power makes its entry higher than 16 rows. If the screen is full, the oldest content moves out at the top, also by a part of a line (p. 8, 13).
- An entry that is too long for the line is cut off with ▸ at the right after enter (p. 24). While typing, ◀ and ▶ scroll it.
- × is shown as `*`, ÷ as `/`, the negative sign as a short high `-`, EE as a small `E`.

| Sign | Meaning |
|---|---|
| 2ND | 2nd was pressed |
| DEG | angle mode, always shown; RAD and GRAD: see Modes |
| ▲ ▼ | an entry of the history lies before or after the visible part |
| filled block | normal cursor; the next key replaces the character under it |
| chequered block | the entry is full |
| underline | insert cursor |
| dotted box | empty field of a template |
| block with ▸ | cursor in a template; ▶ leaves it |

## Keys of story 1

"2nd [x]" is the second function x. The place of the keys and which key carries which second function come from a photo of the device (D1).

| Key | Function |
|---|---|
| 0 to 9, `.`, (−) | digits, decimal point, negative sign |
| + − × ÷ ( ) | operators and parentheses |
| enter | evaluates the entry |
| n/d | fraction template |
| 2nd [U n/d] | mixed number template |
| 2nd [f◂▸d] | converts at the end of an entry between fraction and decimal |
| x² | square |
| xⁿ | power, with the exponent as a template |
| 2nd [√], 2nd [ⁿ√] | square root, n-th root |
| 2nd [1/x] | reciprocal, shown as a fraction with 1 above |
| 2nd [%] | percent |
| EE | exponent of ten |
| 2nd [answer] | `ans` |
| ◀ ▶ ▲ ▼ | cursor, templates, history |
| 2nd ◀, 2nd ▶ | start and end of the entry |
| 2nd ▲ | from a denominator to the history |
| delete, 2nd [insert] | deletes, inserts |
| clear | clears the entry or an error message |
| 2nd [quit] | back to the home screen |
| 2nd [reset] | menu; 2 resets the calculator |
| on | switches on |

### Keyboard (D1, photo of the device, 2026-12-29)

Five columns, from the top. The arrow pad takes the columns 4 and 5 of the first two rows. A key face with several labels carries them all on the face; a second function in [ ] is printed above the key.

| Row | Column 1 | Column 2 | Column 3 | Column 4 | Column 5 |
|---|---|---|---|---|---|
| 1 | 2nd | mode [quit] | delete [insert] | arrow pad | arrow pad |
| 2 | ln log | math | data [stat-reg/distr] | arrow pad | arrow pad |
| 3 | e□ 10□ | EE | ! nCr nPr [random] | table [expr-eval] | clear |
| 4 | π e i [complex] | sin sin⁻¹ | cos cos⁻¹ | tan tan⁻¹ | ÷ [%] |
| 5 | x□ [ⁿ√] | n/d [1/x] | ( [constants] | ) [op] | × [set op] |
| 6 | x² [√] | 7 [U n/d] | 8 [convert] | 9 [base n] | − [◂◐] |
| 7 | x with abcd, yzt [clear var] | 4 [D] | 5 [E] | 6 [F] | + [◑▸] |
| 8 | sto→ [recall] | 1 [A] | 2 [B] | 3 [C] | ◂▸≈ [f◂▸d] |
| 9 | on [off] | 0 [reset] | . [,] | (−) [answer] | enter |

- The key xⁿ of this document is printed x□; the toggle key is printed ◂▸≈. n/d is printed as two small boxes over a bar, its second function 1/x as 1 over a small box, and U n/d as a large box beside a fraction of two small boxes (confirmed by the user, 2026-12-29).
- 2nd is light blue, ÷ × − + ◂▸≈ and enter are grey, the digits and the point are white, all other keys are dark. The colours and measures are in ti30x-look.md.

- 2nd pressed again takes 2nd back (p. 2).
- All other keys do nothing until their story is built.

## Computer keyboard

Our own choice, as the EL-531TH where both have the same key; tests name this section.

| Key | Calculator key |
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

A key that is held down counts once, and its key is drawn as pressed until it goes up. Upper and lower case are the same. The character counts, not the place of the key: on a German keyboard, ^ waits for the next key and may not arrive, and Y does the same. With Ctrl, Alt, or the Windows key, and with all other keys, nothing happens. While the calculator is off, only Home works.

## Entry (p. 1, 7, 11, 15, 16)

- ◀ and ▶ move the cursor in the entry. A character typed in the middle replaces the one under the cursor (D15: 12345, ◀ ◀ 9 gives 12395); after 2nd [insert], it is put before it.
- delete removes the character under the cursor; at the end of the entry, the one before it.
- The entry takes at least 300 digits (D3). The guidebook shows the chequered cursor when it is full (p. 2), but names no limit.
- clear removes the entry. The history stays and can be reached with ▲ (p. 12).
- enter on an empty line evaluates the last entry again (p. 18: clear enter after 2E5).
- An operator at the start of an entry puts `ans` before it (p. 8).
- The history holds 37 entries of `ans+1`; older ones are gone (D4). Whether longer entries make it hold fewer is not known.
- ▲ moves from the entry into the history; enter pastes the marked entry or result at the cursor.
- In a numerator, ▼ goes to the denominator, and ▲ in the denominator back. For the history, 2nd ▲ is needed there.
- n/d after a number takes this number as the numerator: 9 n/d 2 gives 9/2 (p. 16). The cursor then stands in the denominator. After 1 + 2, only the 2 is taken; after a `)`, the whole parenthesis (D13).
- ▶ leaves a template.
- Templates nest up to four levels: fractions, roots, xⁿ, ⁿ√, eⁿ, and 10ⁿ (p. 1). A key for a fifth level makes the cursor chequered for a few seconds and does nothing else (D14).
- After enter, the calculator can add parentheses that show how it read the entry, for example around a mixed number (p. 16).

## Order of operations (p. 9, 10)

1. Parentheses
2. Functions before their argument that need a `)`
3. Functions after their argument: x², units of angles
4. Powers and roots. In MathPrint, xⁿ goes from right to left: 2^3^2 = 512. This holds for nested templates; two templates side by side go from left to right: 2 xⁿ 3 ▶ xⁿ 2 = 64 (D16). x² and 1/x go from left to right: 3 x² x² = 81.
5. Negation
6. Fractions
7. nPr, nCr
8. Multiplication, implied multiplication, division
9. Addition and subtraction
10. and, nand
11. or, xor, xnor
12. Conversions at the end, for example ▸f◂▸d
13. sto→
14. enter

Equal levels go from left to right. Implied multiplication has the level of ×.

## Digits (p. 4, 9)

- The TI-30X Plus calculates with 13 digits and shows up to 10, plus sign and point. `ans` keeps 13 digits.
- The display rounds: 2 ÷ 3 = `0.666666667`. `ans` keeps 0.6666666666667, so `ans` − .6666666666 = `6.67E-11` (D8).
- Zeros at the end are left out: √37 = 6.082762530 shows `6.08276253` (p. 8).
- A number below 1 has a 0 before the point: `0.625`.
- Small numbers stay in normal notation and are rounded to 10 digits, the 0 before the point counted: 1 ÷ 3000 = `0.000333333`, 1 ÷ 30000 = `0.000033333` (D7).
- A result with more than 10 digits before the point switches to scientific notation: 9999999999 + 1 = `1E10` (D7).

## Fractions (p. 15, 16)

- A result is a fraction if it fits the format of the calculator and the entry holds no decimal number. It is reduced and improper.
- The format (D5 to D5f): the reduced denominator is at most 1000, and the value is below 1000. 1/1000, 2/2000, 9999/1000, and 6999/7 stay fractions; 1/1001, 7001/7, and 2999/2 become decimal. Whether a negative value has the same limit is not known.
- A decimal number anywhere in the entry makes the result decimal. A number with E but without a point is not decimal: n/d 5E3 ▼ 2E4 gives 1/4, and 1E0 + n/d 1 ▼ 2 gives 3/2 (p. 18, D17).
- ÷ gives a decimal number: 225 ÷ 4 = 56.25 (p. 13), while n/d gives a fraction.
- ÷ keeps the exact value: 1 ÷ 2 + n/d 1 ▼ 4 gives the fraction 3/4 (D6). So a result is a fraction if the entry holds a fraction template and no decimal number, also beside ÷; an entry with ÷ and without a template gives a decimal number.

## Examples of the guidebook for story 1

Default settings. Each row starts with clear unless it says "then". For the rows of the pages 5 and 6, the guidebook prints only the screens; their keys follow from the entry.

| Keys | Entry on the screen | Result | Page |
|---|---|---|---|
| 2nd [√] 25 enter | √25 | 5 | 2, 3 |
| 1 n/d 8 enter | 1 over 8 | 1 over 8 | 5 |
| 4 2nd [U n/d] 5 ▼ 9 enter | 4 5/9 | 41 over 9 | 5 |
| 2 xⁿ 5 enter | 2⁵ | 32 | 5 |
| 3 2nd [ⁿ√] 64 enter | ³√64 | 4 | 6 |
| 7 x² − 4 ( 3 ) ( 1 ) enter | 7²−4(3)(1) | 37 | 7 |
| then 2nd [√] ▲ ▲ enter enter | √(7²−4(3)(1)), one bar over all | √37, in story 1 6.08276253 | 8 |
| 3 × 3 enter | 3*3 | 9 | 8 |
| then × 3 enter | ans*3 | 27 | 9 |
| then 3 2nd [ⁿ√] 2nd [answer] enter | ³√ans | 3 | 9 |
| 2 xⁿ 3 xⁿ 2 enter | 2 with 3 and 2 raised | 512 | 9 |
| 3 x² x² enter | not shown | 81 | 9 |
| 60 + 5 × (−) 12 enter | 60+5*-12 | 0 | 10 |
| 1 + (−) 8 + 12 enter | 1+-8+12 | 5 | 10 |
| 2nd [√] 9 + 16 enter | √(9+16), one bar | 5 | 10 |
| 4 × ( 2 + 3 ) enter | 4*(2+3) | 20 | 10 |
| 4 ( 2 + 3 ) enter | 4(2+3) | 20 | 11 |
| 2nd [√] 3 xⁿ 2 ▶ + 4 xⁿ 2 enter | √(3²+4²), one bar | 5 | 11 |
| ( (−) 3 ) x² enter | (-3)² | 9 | 11 |
| (−) 3 x² enter | -3² | -9 | 11 |
| n/d 3 ▼ 4 ▶ + 1 2nd [U n/d] 7 ▼ 12 enter | 3/4+(1 7/12), parentheses added | 7 over 3 | 16 |
| 4 2nd [U n/d] 1 ▼ 2 ▶ 2nd [f◂▸d] enter | 4 1/2▸f◂▸d | 4.5 | 16 |
| n/d 1.2 + 1.3 ▼ 4 enter | 1.2+1.3 over 4 | 0.625 | 16 |
| n/d (−) 5 + 2nd [√] 5 x² − 4 ( 1 ) ( 6 ) ▼ 2 ( 1 ) enter | the fraction with the root in the numerator | -2 | 17 |
| 2 2nd [%] × 150 enter | 2%*150 | 3 | 17 |
| 3 2nd [%] × 5000 enter | 3%*5000 | 150 | 17 |
| then + 2.3 2nd [%] × 7300 enter | ans+2.3%*7300 | 317.9, in the next line | 18 |
| then × 280 enter | ans*280 | 89012 | 18 |
| 2 EE 5 enter | 2E5 | 200000 | 18 |
| 5 x² + 4 xⁿ 2 + 1 ▶ enter | 5²+4²⁺¹ | 89 | 19 |
| 10 xⁿ (−) 2 enter | 10⁻² | 1 over 100 | 19 |
| 2nd [√] 49 enter | √49 | 7 | 19 |
| 2nd [√] 3 x² + 2 xⁿ 4 enter | √(3²+2⁴), one bar | 5 | 19 |
| 6 2nd [ⁿ√] 64 enter | ⁶√64 | 2 | 19 |
| 3 enter ; 2nd [1/x] enter | 3 ; 1 over ans | 3 ; 1 over 3 | 20 |

The same pages show examples with sto→, the MODE menu, π, and functions. They belong to the stories 2, 9 to 11, and 13 to 15.

## Errors (p. 62 to 65)

The message fills the screen, centred (D9, 2026-12-29): line 1 is `Error`, inverted; a message of two words takes the lines 2 and 3 (`Division`, `by 0`), a message of one word stands in line 3 (`Syntax`, `Overflow`). The guidebook says that clear puts the cursor at or near the place of the error (p. 62). The device puts it at the end of the entry, for all four messages of D9; the reading applies. 2nd [quit] goes to the home screen without correcting. Story 1 needs these; each other story adds its own.

| Message | Cause |
|---|---|
| Argument | a function has the wrong number of arguments (story 9); the lower bound of a sum or a product is above the upper one (story 14) |
| Break | the on key ended the evaluation (story 14, see its own choice Long sums) |
| Change mode to DEC. | an application that works only in DEC, while HEX, BIN, or OCT is set (story 24) |
| Calculate 1-Var,2-Var Stat or a regression. | StatVars was chosen before any statistics (story 16) |
| Dimension mismatch | 2-VAR STATS with lists of different lengths (story 16); a formula of such lists (story 18) |
| Division by 0 | the entry divides by 0 |
| Formula | a formula of a list has no name of a list, or leads back to its own list (story 18) |
| Domain | ⁿ√y with n = 0, or y < 0 and n not an odd integer; 0 to the power 0; √ of a negative number; ln, log, or logBASE of 0 or less (story 13); ! of anything but a whole number from 0 to 69, nCr or nPr with anything but whole numbers of 0 or more (story 15) |
| Expression is too long | a pasted text exceeds the length of an entry |
| Frequency: Enter FREQ≥0 | an element of the list chosen for FREQ is negative (story 16) |
| Overflow | a value outside the range of the calculator |
| Statistics | 1-VAR STATS or 2-VAR STATS without data points (story 16) |
| Syntax | functions, arguments, parentheses, or commas in the wrong place |

## Clearing (p. 11)

2nd [reset] 2 sets the default settings and clears variables, pending operations, history, statistics, the stored operation, and `ans`.

2nd [reset] shows this menu (D2, 2026-12-29), at the left, with only DEG in the status line:

```
RESET
1:No
2:Yes
```

The title RESET is inverted, and so is the number `1:` of the chosen item; the fourth line is empty.

After 2, the device shows (D2, 2026-12-29), centred, with only DEG in the status line:

```
MEMORY CLEARED
TI-30X Plus MP
v1.0.1.21
(C)2018 TEXAS INSTRUMENTS
```

The first three lines use the normal font. The fourth holds 25 characters and so uses a smaller font. The version is that of the device of the user; the guidebook describes software 1.0.

The screen stays until the user presses clear (D2, 2026-12-29).

Decision of 2026-12-29: Calcseum shows `(C)2026 CALCSEUM` in the fourth line instead of the name of the manufacturer. With 16 characters, it uses the normal font.

## Own choices of story 1

What no source shows, the build of story 1 chose as follows. A test that relies on one names it as `Own choice`.

- **Size of the entry:** the entry is full at 300 symbols; a template counts as one, and so does `ans`. A further key is refused with the chequered cursor.
- **Dot font and measures:** our own characters of 5 × 7 dots. The normal font draws each dot as 2 × 2 dots in a place of 12 × 16, the small one as 1 dot in a place of 6 × 8. A fraction bar has one free column at each side, one free row above and below it; an exponent ends 3 rows above the middle of a normal character, 1 above a small one; the root sign is 7 columns wide, 5 in the small font. The cursor does not blink.
- **Result beside its entry:** if two places of 12 dots stay free between them; else the result stands at the right of the next line. Story 15 changed this from one place, because p. 42 shows `2598960` below `52 nCr 5`, see its section Room for a result.
- **Cursor:** typed over a template, a character is put before it, and the cursor is then an underline. At the end of a field of a template it is a block with ▸. insert lasts until the cursor moves, enter, or clear.
- **Moving:** ▶ at the end of a field goes to the next field of its template, after the last one behind the template; ◀ goes the same way back, and ◀ after a template goes to the end of its last field. ▼ and ▲ also work from a template deeper inside a numerator or a denominator; elsewhere ▼ does nothing. 2nd ◀ and 2nd ▶ go to the start and the end of the whole entry.
- **delete:** a template under the cursor, or before it at the end of a row, is removed whole; in an empty field, delete does nothing.
- **What a template takes:** n/d, 2nd [U n/d], 2nd [ⁿ√], and 2nd [1/x] take the number before the cursor (digits, point, and E with its negative sign), `ans`, a parenthesis, or a template, each with the x², xⁿ, and % after it. A negative sign is not taken. Without such a part, the cursor goes into the first field; 1/x then into its denominator.
- **ans before an operator:** + − × ÷, x², xⁿ, 2nd [%], 2nd [1/x], and 2nd [f◂▸d] on an empty entry. `ans` is 0 at the start and after a reset.
- **History:** the first ▲ marks the newest result, the next one its entry, and so on up. The marked entry or result is inverted and kept in view; ▼ below the newest result, clear, or 2nd [quit] go back to the entry, and any other key leaves the history and works as usual. A result is pasted as it is shown, a fraction as a template. A paste that needs a fifth level is refused with the chequered cursor; one that makes the entry too long shows Expression is too long. An entry with an error does not go into the history.
- **Screen:** clear on an empty line clears the screen; ▲ shows the history again. 2nd [quit] on the home screen does nothing, after an error it leaves an empty entry, and in the menu RESET it leaves the menu like 1. In the menu, ▲ and ▼ choose the item and enter takes it; clear leaves it. Keys that story 1 does not build, also after 2nd, do nothing.
- **Mixed number:** after enter, a mixed number that has something before it in its row stands in parentheses (p. 16 shows one after +, p. 5 one at the start, p. 16 one before ▸f◂▸d). The sign of a negative whole number belongs to the whole mixed number.
- **Values:** a point makes a number decimal; E does not (D17, section Fractions; story 2 changed the first choice, under which E counted like a point). % counts like ÷ for the rule of the section Fractions, because 200 + 10% gives 200.1 (D12). A whole result keeps all its digits in `ans` if it has at most 13; a decimal result keeps 13. An exact step whose denominator gets more than 300 digits, or a power whose exact value would take too long, goes on as a decimal number. Implied multiplication also stands before a negative sign and before a template.
- **Range:** from 1E100 on, a value is an overflow, also in the middle of an entry; a decimal number below 1E-99 is 0.
- **Digits:** 13 and 10 digits are rounded with ties away from zero. A number that would show only zeros in normal notation, so below 0.0000000005, is shown in scientific notation, with up to 10 digits before the E.
- **f◂▸d:** a decimal number becomes the simplest fraction with a denominator of at most 1000 whose 13 digits are the same, if it fits the format; else it stays decimal.
- **Chequered cursor:** the engine marks the refused key, and the view shows the chequered cursor for 2 seconds or until the next key.

## Keys of story 2

| Key | Function |
|---|---|
| π e i | multi-tap: one press gives π, two give e, three give i, four π again (p. 6, 20, 29, D25); calculating with i comes with story 5 |
| ◂▸≈ | toggle: shows the last result in its other form (p. 8) |

- ▶ ends a multi-tap; while it lasts, a small ▸ stands at the right of the status line (p. 2, 6).
- π alone gives `π`; e is never exact: e gives `2.718281828`, 2e `5.436563657`; π ▶ π gives `9.869604401` (D25).
- π is 3.14159265359 for the calculation and `3.141592654` on the display; e is 2.718281828459 and `2.718281828` (p. 20, 29).

## Exact results (p. 8, 15, 20, 28)

- ◂▸≈ switches a result, where possible, between a fraction and a decimal number, an exact root and a decimal number, and an exact multiple of π and a decimal number (p. 8).
- A square root is simplified: √8 gives `2√2` (p. 8), √12 `2√3`, √50 `5√2`, √2000 `20√5`, √1000000 `1000` (D20). A root that is not simplified stays: `√37` (p. 8), `√58` (p. 28).
- Only square roots are exact: ³√16 = 2∛2 gives `2.5198421` (D23).
- A point in the entry makes a root decimal: √8. gives `2.828427125`, √2 + 0.5 `1.914213562` (D23).
- `ans` keeps the exact value: √8, then ans² gives `8` (D24).
- f◂▸d leaves a multiple of π and a root exact: 2π▸f◂▸d gives `2π` (D24), √8▸f◂▸d `2√2` (D24b); typed inside a root, it gives Syntax (D24).
- Both limits hold together: √9771597 gives `99√997` (D21).
- Products and sums of roots stay exact: √2 × √3 gives `√6`, √2 + √2 `2√2`, 1 + √2 `1+√2`, √2 + √3 `√3+√2`, (√2)² `2` (D21). √2 × π is decimal: `4.442882938` (D21).
- A root in a denominator is moved into the numerator: √(1/2) and 1/√2 both give √2 over 2 (D20).
- A root with a large radicand or factor is decimal: √999999 = 3√111111 gives `999.9995` (D20), √1009 `31.76476035`, √8000000 = 2000√2 `2828.427125` (D20b). The simplified radicand may be at most 1000: √997 stays, √1000 gives `10√10`, √1001 `31.63858404` (D20c). The factor 999 is too large: √1996002 = 999√2 gives `1412.799349` (D20c); the factor may be at most 99: √19602 gives `99√2`, √20000 = 100√2 `141.4213562` (D20d).
- A multiple of π is shown without a sign between: 2 × π gives `2π`, π × 12² gives `144π` (p. 20). The entry keeps its `*`.
- Only a rational multiple of π stays exact: π/2 + π/3 gives 5π over 6, `1000π` and `1001π` stay, π/1000 stays a fraction, π/1001 gives `0.003138454` (D22). π + 1, π², and 1/π are decimal; so is π × 0.5, because of the point (D22). The factor has no limit up to 10 digits: `9999999999π`; 999π/1000 and 1001π/1000 stay fractions (D22b). Unlike a fraction alone, the value may be 1000 or more.
- The guidebook pictures of the stories 9 and 11 show further forms: `π/4` and `5√2/2` as fractions with π or a root in the numerator (p. 27), and exact results that FIX and SCI leave alone (p. 5, 18, 24, 28).
- Which terms stay exact, their limits, and when a result becomes decimal, the guidebook does not say; the readings D20 to D24b settle it, as the lines above state.

## Toggle (p. 5, 8, 20, 27)

- ◂▸≈ on an empty line takes the last result as it is shown, puts a small ◂▸ behind it, and shows at once its other form at the right, in the same line or the next one; the guidebook lists no enter (p. 8, 20).
- It works also after clear: clear removes only the entry (p. 27).
- Each further ◂▸≈ adds a new line with the shown result and ◂▸, and switches back: `2.828427125◂▸` gives `2√2` (D18).
- enter on the empty line after it repeats the last line, `2.828427125◂▸`, and shows the decimal number (D18).
- A whole number stays: 5 gives `5`. A decimal number becomes a fraction, as with f◂▸d: 1.5 gives 3/2; a fraction becomes decimal: 1/4 gives `0.25` (D18).
- The toggled value becomes `ans`: after `2√2◂▸`, `ans*1` gives `2.828427125` (D19).
- The lines with ◂▸ go into the history like other entries (D19).
- ◂▸≈ typed in an entry, here in a root before enter, gives Syntax (D19).

## Examples of the guidebook for story 2

Default settings. Each row starts with clear unless it says "then".

| Keys | Entry on the screen | Result | Page |
|---|---|---|---|
| 2nd [√] 8 enter | √8 | 2√2 | 8 |
| then ◂▸≈ | 2√2◂▸ | 2.828427125, in the next line | 8 |
| 7 x² − 4 ( 3 ) ( 1 ) enter, 2nd [√] ▲ ▲ enter enter | √(7²−4(3)(1)) | √37 | 8 |
| then ◂▸≈ | √37◂▸ | 6.08276253 | 8 |
| 2 × π enter | 2*π | 2π | 20 |
| then ◂▸≈ | 2π◂▸ | 6.283185307 | 20 |
| π × 12 x² enter | π*12² | 144π | 20 |
| then ◂▸≈ | 144π◂▸ | 452.3893421, in the next line | 20 |
| n/d 1 ▼ 8 enter | 1 over 8 | 1 over 8 | 5 |
| then ◂▸≈ | 1/8◂▸ | 0.125 | 5 |
| 2nd [√] 3 x² + 7 x² enter | √(3²+7²) | √58 | 28 |

The examples with FIX, SCI, and ENG belong to story 11, those with Classic to story 12, those with sin and tan⁻¹ to story 9, those with abs and prod to story 14, and those with sto→ and recall to story 10.

## Own choices of story 2

What no source shows, the build of story 2 chose as follows. A test that relies on one names it as `Own choice`.

- **Multi-tap:** the key π e i puts the next constant in the place of the one just typed while the multi-tap lasts. ▶ only ends it; any other key, also 2nd, ends it and then works as usual: π 2 gives `π2`.
- **i:** until story 5, i alone gives `i`, and any other entry with i gives Syntax (decision of 2026-12-29). After `i`, `ans` keeps its value, and ◂▸≈ does nothing.
- **Which steps stay exact:** sums, differences, and products of roots; a quotient by a root of one term, whose root moves into the numerator; whole powers of roots up to the exponent 1000. A divisor of two or more roots makes the step decimal. A multiple of π stays exact with + and − of another multiple of π, with × and ÷ by a rational, and π ÷ π gives a rational; π¹ stays, every other power of π is decimal. Only the template √ is exact: an n-th root that is not rational is decimal, also with the index 2.
- **Size:** a radicand or a coefficient with more than 300 digits makes a step decimal, as for the denominator of a fraction. Square factors are searched by trial division up to 10000; a rest above 10001³ that is no square and has no factor up to there makes the root decimal.
- **Limits of a result:** at most two terms, the rational part counted; a common denominator of at most 1000; a rational part with at most 10 digits. A factor of π with more than 10 digits is decimal: 12345678901π gives `3.878509414E10`. With ÷ and without a fraction template, a coefficient that is no whole number makes the result decimal, as for a fraction: √2 ÷ 2 gives `0.707106781`, √8 ÷ 2 gives `√2`.
- **Form of a result:** a sum with a denominator is one fraction over it: (1+√2)/2 is shown as 1+√2 over 2. The sign of a single term stands before the fraction, as for a fraction; in a sum, the signs stay in the numerator. A negative root is `-2√2`, a difference `1-2√2`.
- **f◂▸d:** on an exact root or a multiple of π, ▸f◂▸d changes nothing (D24, D24b); if it does not fit the limits, the result is decimal as without ▸f◂▸d.
- **Toggle:** a decimal result that has an exact value within the limits shows it; else the fraction that f◂▸d finds; else it stays: 225 ÷ 4 gives `56.25`, ◂▸≈ then 225 over 4; √1001 stays `31.63858404`. An exact toggled value becomes `ans` exactly, a decimal one with 13 digits. ◂▸≈ before the first result does nothing.
- **◂▸ in an entry:** typed at the end of an entry, ◂▸ toggles its result: 1.5◂▸ gives 3 over 2. Anywhere else, also after a template, it gives Syntax, as D19 shows inside a root. ▸f◂▸d and ◂▸ together give Syntax.
- **What a template takes:** n/d, 2nd [U n/d], 2nd [ⁿ√], and 2nd [1/x] take π, e, and i before the cursor like `ans` (Own choices of story 1): π 2nd [1/x] gives 1 over π.
- **1/x:** 2nd [1/x] on an empty line puts `ans` before it also after clear (D26): 3 enter clear 2nd [1/x] π gives π over 3. D22 typed 2nd [1/x] π after π x², so it gave 1/π² × π = 1/π.
- **Digits:** π and e are kept with 50 and 40 places, and a root with at least 60, before they are rounded to 13 digits; a decimal step with π or a root uses these 13 digits.

## Keys of story 10

| Key | Function |
|---|---|
| sto→ | types `→`; the variable after it gets the value of the entry (p. 11, 12) |
| x (with abcd, yzt) | multi-tap: one press gives x, then y, z, t, a, b, c, d, and x again (p. 6, 12, 54, D27) |
| 2nd [recall] | menu RECALL VAR; enter pastes the value of the chosen variable (p. 6, 12) |
| 2nd [clear var] | menu CLEAR VAR; 1:Yes sets all eight variables to 0 (p. 12) |

- ▶ ends a multi-tap of x, as for π e i; to type two variables in a row, ▶ stands between them (p. 6, 12). While it lasts, the small ▸ stands at the right of the status line (p. 13).

## Variables (p. 1, 6, 10, 11 to 14)

- There are eight variables: x, y, z, t, a, b, c, d. Each is 0 after a reset (p. 6: RECALL VAR shows `1:x=0` to `8:d=0`).
- sto→ stores the value of the whole entry before it and replaces the old value: → has level 13, after all operations (p. 10, 13). The line shows the entry with `→x` and the stored value as its result: 15 sto→ x enter gives `15→x` and `15` (p. 12).
- sto→ on an empty line puts `ans` before it: sto→ x x gives `ans→y` (p. 13); before the first result `ans` is 0 (D30).
- →x must end the entry: sto→ without a variable, anything after the variable, → inside parentheses, and a second → give Syntax (D30). In a field of a template, sto→ types nothing (D30b).
- x right after a result starts a new entry; `ans` is not put before it (D27).
- A variable in an entry stands for its value when enter evaluates it: `y` gives `225` (p. 13), `150*y` gives the product (p. 14).
- 2nd [recall] shows the menu RECALL VAR: the title inverted, then three items `1:x=15`, `2:y=0`, `3:z=0`, with `↓` in place of the colon of the last visible item when more follow (p. 12). The number of the chosen item is inverted. enter pastes the value, not the name: recall x, then x² gives `15²` (p. 12) and `150*196000` (p. 13).
- A variable keeps an exact result exactly; the menu shows it in its exact form, and recall pastes this form: √8 stored gives `1:x=2√2`, and enter pastes `2√2` (D28). A fraction stands in one line, `2:y=1/3`; a decimal number with the digits of a result, `1:x=0.666666667` (D28, D29).
- In RECALL VAR, the number of an item pastes its value at once, without enter (D29); clear goes back to the home screen as it was (D29).
- In RECALL VAR, ◀ and ▶ do nothing; 2nd [quit] goes back to the home screen as it was (D32).
- Menus: ▲ and ▼ or the number of an item choose it; clear goes back without choosing; 2nd [quit] goes to the home screen (p. 6).
- 2nd [clear var] shows the menu CLEAR VAR with `1:Yes` and `2:No`; 1 sets all eight variables to 0 (p. 12). Both go back to the home screen as it was, with the entry; `ans` stays (D31).
- 2nd [reset] 2 clears the variables too (p. 11).
- The variables stay after the calculator is switched off (p. 1); this is the matter of story 6.
- Which value the statistics, the table, and the expression evaluator write into the variables (p. 29, 45, 54) is the matter of the stories 4, 18, and 19. Storing into rand (p. 43) is in the section Probability.

## Examples of the guidebook for story 10

Default settings. Each row starts with clear unless it says "then".

| Keys | Entry on the screen | Result | Page |
|---|---|---|---|
| 2nd [clear var] | menu CLEAR VAR, 1:Yes and 2:No | none | 12 |
| then 1, 15 sto→ x enter | 15→x | 15 | 12 |
| then 2nd [recall] | menu RECALL VAR: 1:x=15, 2:y=0, 3↓z=0 | none | 12 |
| then enter x² enter | 15² | 225 | 12 |
| then sto→ x x enter | ans→y | 225 | 13 |
| then x x enter | y | 225 | 13 |
| then ÷ 4 enter | ans/4 | 56.25 | 13 |

The examples of p. 13 and 14 with 350 × 560 and 340 × 610 use ENG and belong to story 11; p. 22 with iPart and fPart to story 14.

## Own choices of story 10

What no source shows, the build of story 10 chose as follows. A test that relies on one names it as `Own choice`.

- **Store:** a variable keeps the whole result of its line. A later entry uses the value that `ans` would get from it, so an exact result stays exact; RECALL VAR shows, and recall pastes, the result as it is shown, also a decimal one with its 10 digits: 2 ÷ 3 stored and recalled pastes `0.666666667`. enter on the empty line after `15→x` stores again, as it repeats every other entry.
- **Place of →:** a conversion, ▸f◂▸d or ◂▸, may stand just before `→v`, because it has level 12 and → level 13: `1.5◂▸→x` stores 3/2. → in a parenthesis that enter closes, as in `(2→x`, and → without a value before it give Syntax. Until story 5, storing i gives Syntax, as every entry with i but i alone.
- **sto→ in a template:** in a field of a template, sto→ does nothing, and the cursor does not become chequered (D30b).
- **Multi-tap of x:** as that of π e i (Own choices of story 2): any other key, also 2nd, ends it and works; ▶ only ends it.
- **Variables as operands:** a variable is a value of one symbol like `ans` and π: implied multiplication stands before and after it, 2x is 2·x and x2 is x·2 (D27 shows xy), and n/d, 2nd [U n/d], 2nd [ⁿ√], and 2nd [1/x] take it before the cursor.
- **RECALL VAR:** the menu opens with x chosen. The colon of the first item shown is `↑` while items lie above. ▲ on x and ▼ on d do nothing; the three items shown move by one. The number of the chosen item is inverted with the place after it, as in the menu RESET. The value stands in one line of the normal font: a fraction as `1/3`, a part with a sign between its terms in parentheses, `(1+√2)/2`, a root with the sign √ of our font, `2√2`, the negative sign short and high, and E small, as in a result. A line wider than 16 places is cut off after 15 with ▸, as a long entry of the history; for a value with an exponent, see Own choices of story 11. 9, 0, and all other keys do nothing, also after 2nd, but for 2nd [quit]. A paste that needs a fifth level is refused with the chequered cursor, one that makes the entry too long shows Expression is too long, as for the history.
- **CLEAR VAR:** the menu opens with 1:Yes chosen; ▲ and ▼ change the choice, and enter takes it; clear and 2nd [quit] leave the menu like 2.
- **Text form:** for tests, an item of RECALL VAR is written whole, also where the screen cuts it off with ▸, with `-` for the negative sign and `E` for the small E: `1:x=-6.666666667E19`.

## Modes (p. 2, 4, 5, 13, 18, 24, 28, 53)

- mode opens the MODE menu. It has six rows on two pages, in characters narrower than the normal font; the arrow ↓ at the bottom right of the first page and ↑ at the top right of the second show that there is another page (p. 4).

| Page | Row | Items, the default first |
|---|---|---|
| 1 | Angle | DEGREE, RADIAN, GRADIAN |
| 1 | Notation | NORMAL, SCI, ENG |
| 1 | Decimals | FLOAT, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 |
| 1 | Complex | REAL, a+bi, r∠θ |
| 2 | Number base | DEC, HEX, BIN, OCT |
| 2 | Format | MATHPRINT, CLASSIC |

- The set item of each row is inverted (p. 4).
- The arrow keys choose an item, and enter sets it; the menu stays open (p. 4, 18, 28). mode opens it on DEGREE: `mode enter ▼ ▼ ▶ ▶ enter` sets DEGREE and then 1 decimal (p. 28).
- clear or 2nd [quit] goes back to the home screen (p. 4) with its earlier lines. These keep the form in which they were calculated: 2E5 with `200000` stays, and enter adds the line 2E5 with `2E5` (p. 18).
- The status line shows FIX, SCI or ENG, and DEG, RAD, or GRAD (p. 2). A new mode is there at once, also in the menu (p. 18, 24).
- The modes change only how a result is shown; the calculator keeps the full precision (p. 4).
- SCI shows one digit before the point and a power of ten: 12345 gives `1.2345E4` (p. 5).
- ENG shows 1 to 999 before the point and an exponent that is a multiple of 3: 350 × 560 gives `196E3` (p. 13), 0 gives `0E0` (p. 13, D27).
- FIX shows a fixed number of decimals: 2π toggled with FIX 2 gives `6.28` (p. 5).
- Exact results stay exact: with SCI, 1/4 stays a fraction (p. 18); with FIX, `2π` and `√58` stay (p. 5, 28). Their decimal form follows the mode.
- RECALL VAR shows the values in the set notation, `1:x=196E3` and `3↓z=0E0` in ENG, but enter pastes `196000` (p. 13).
- 2nd [reset] 2 sets the default modes (p. 11).
- What RADIAN and GRADIAN change is in the section Angles and trigonometry; the complex formats that of story 5, the number bases that of story 24.

## Classic (p. 5, 6, 9, 15, 17)

- CLASSIC shows entries and results in one line each (p. 5).

| MathPrint | Classic, entry | Classic, result | Page |
|---|---|---|---|
| fraction | thick slash, `1/8` | `1/8` | 5, 15 |
| mixed number | `4␣5/9`, with a low open box between the parts | `41/9` | 5, 17 |
| power | `2^5` | 32 | 5 |
| square root | `√(2)`, the key types the parenthesis | with ◂▸ `1.414213562` | 6 |
| n-th root | `3ˣ√64` | 4 | 6 |

- x² stays raised: `(2²-1)/(2²+1)` (p. 17).
- The thick slash of n/d differs from the thin one of ÷ (p. 15).
- xⁿ goes from left to right: 2^3^2 = 64 (p. 9).
- ◂▸ in Classic stands behind the entry: `2π◂▸` with FIX 2 gives `6.28`, `√(2)◂▸` gives `1.414213562` (p. 5, 6). The pictures show no line before it, so the key was typed at the end of the entry, before enter; after enter, it adds a line as in MathPrint: `1/8◂▸` with `0.125` (p. 5).
- A numerator or denominator of more than one part needs parentheses that the user types (p. 15, 17).
- The guidebook also speaks of classic entries in the mode MATHPRINT (p. 15, 16), so both kinds can stand in one entry.

## Examples of the guidebook for story 11

Default settings, unless the row sets a mode. Each row starts with clear unless it says "then".

| Keys | Entry on the screen | Result | Page |
|---|---|---|---|
| mode ▼ ▶ enter clear 12345 enter | 12345, status SCI DEG | 1.2345E4 | 5 |
| 2 EE 5 enter, mode ▼ ▶ enter, clear enter | 2E5 ; again 2E5 | 200000 ; 2E5 | 18 |
| then clear 4 EE 2 × 6 EE (−) 1 enter | 4E2*6E-1 | 2.4E2 | 18 |
| then n/d 5 EE 3 ▼ 2 EE 4 enter | 5E3 over 2E4 | 1 over 4 | 18 |
| then 2nd [answer] 2nd [f◂▸d] enter | ans▸f◂▸d | 2.5E-1 | 18 |
| then clear ( 5 × 10 xⁿ 3 ▶ ) ÷ ( 2 × 10 xⁿ 4 ▶ ) enter | (5*10³)/(2*10⁴) | 2.5E-1, in the next line | 18 |
| then clear 5 EE 3 ÷ 2 EE 4 enter | 5E3/2E4 | 2.5E-1 | 19 |
| mode ▼ ▶ ▶ enter clear 350 × 560 sto→ x enter | 350*560→x, status ENG DEG | 196E3 | 13 |
| then 340 × 610 sto→ x x enter | 340*610→y | 207.4E3, in the next line | 13 |
| then clear 150 × 2nd [recall] | RECALL VAR: 1:x=196E3, 2:y=207.4E3, 3↓z=0E0 | none | 13 |
| then enter enter | 150*196000 | 29.4E6, in the next line | 13 |
| then clear 210 × 2nd [recall] enter enter | 210*196000 | 41.16E6, in the next line | 13 |
| then clear 150 × x x enter | 150*y | 31.11E6 | 14 |
| then 210 × x x enter | 210*y | 43.554E6 | 14 |
| mode ▼ ▼ ▶ ▶ ▶ enter clear 2 π enter ◂▸≈ | 2π ; 2π◂▸, status FIX DEG | 2π ; 6.28 | 5 |
| mode ▼ ▼ ▶ ▶ enter clear 2nd [√] 3 x² + 7 x² enter ◂▸≈ | √(3²+7²) ; √58◂▸ | √58 ; 7.6 | 28 |

The keys of the rows of p. 5 follow from the screens.

## Own choices of story 11

The owner takes no more readings (decision of 2026-12-30). What the guidebook leaves open, story 11 chose as follows. A test that relies on one names it as `Own choice`.

- **Drawing of the menu:** the characters of the small font in places of 8 × 12 dots, with 6 dots between two items; this comes close to the pictures of p. 4. The chosen item has a line under it, the set item is inverted; an item can have both.
- **Moving:** ▼ and ▲ go to the first item of the next row, also across the pages; the second page shows its two rows alone. p. 28 shows that ▼ does not go to the set item. ▲ in the first row, ▼ in the last one, ◀ on the first item, and ▶ on the last one do nothing.
- **Items not yet built:** all items of the menu can be set. Until their story was built, enter left the setting as it was: CLASSIC until story 12, a+bi and r∠θ until story 5, and HEX, BIN, and OCT until story 24.
- **Other keys:** they do nothing in the menu, also after 2nd, but for 2nd [quit]. clear and 2nd [quit] go back to the home screen with the entry as it was, as D31 shows for CLEAR VAR.
- **SCI:** up to 10 digits before the E, zeros at the end left out: 5 gives `5E0`, 0 `0E0`, 2 ÷ 3 `6.666666667E-1`.
- **ENG:** the same with one to three digits before the point: 2 ÷ 3 gives `666.6666667E-3`, 0.00012 `120E-6`. If rounding gives 1000, the exponent grows: 999.99999999999 gives `1E3`.
- **FIX:** the decimals are filled with zeros, also for a whole number: 5 with FIX 2 gives `5.00`, 1 ÷ 1000 `0.00`. A result that rounds to zero has no sign. If the digits before the point and the decimals are more than 10, fewer decimals are shown: 12345.678 with FIX 9 gives `12345.67800`, 1234567890 with FIX 2 `1234567890`.
- **FIX with an exponent:** in SCI and ENG, and for a value that NORMAL shows with an exponent because it is too large, FIX counts the decimals before the E: 12345 with FIX 2 gives `1.23E4` in SCI and `12.35E3` in ENG, 1E12 in NORMAL `1.00E12`. A small value stays in normal notation with FIX.
- **Rounding:** from the 13 digits of the value, with ties away from zero, as for 10 digits.
- **Exact results:** a fraction, a root, or a multiple of π keeps its form, with its whole numbers unchanged; a whole number follows the mode.
- **Toggle:** the line that ◂▸≈ adds takes the result as it is shown, but calculates with its full value: with FIX 2, 1/3 gives `0.33`, and again ◂▸≈ gives `0.33◂▸` with 1/3.
- **Pasting:** RECALL VAR pastes a decimal value as NORMAL and FLOAT show it, in every mode (p. 13 shows it for ENG). A result of the history is pasted as it is shown there.
- **Angle mode:** it is set and shown, and has no effect until story 9.

The build added:

- **Measures of the menu:** the rows stand 12 dots apart from the top, as on p. 4, and the page arrow stands in the corner at the bottom or the top right. In its place of 12 rows, a set item is inverted over the first 9, and the line under the chosen item is the eleventh.
- **Opening:** mode also opens the menu from the history, and clear then goes to the home screen. In an error message, in the other menus, and in the MODE menu itself, mode does nothing. 2nd in the menu is shown and can be taken back; after it, the arrow keys, enter, and clear do nothing either.
- **Status line:** each sign has its own place, FIX, SCI, ENG, DEG, and RAD as on p. 5, 13, and 24. The guidebook shows no GRAD there; it stands to the right of the place of RAD.
- **FIX 0:** no point is shown: 2 ÷ 3 gives `1`. If rounding adds a digit before the point, the limit of 10 digits counts it: 99999.9999999 with FIX 9 gives `100000.0000`.
- **enter after a toggle:** on the empty line, it evaluates the digits that the line shows, as in D18: `0.33◂▸` with FIX 2 gives 33/100.
- **Wide values in RECALL VAR:** the exponent of a value that is cut off stays, behind the ▸: 2 ÷ 3 in SCI is shown as `1:x=6.66666▸E-1`. This changes the cut of story 10, which would hide it.
- **End of the range:** a value just below 1E100 that rounds up is shown as `1E100`, for example 9.6E99 with FIX 0.
- **Text form:** for tests, a set item of the menu stands in `[ ]`, `›` stands before the chosen one, and the page arrow at the end of its row: `›[DEGREE] RADIAN GRADIAN`.

## Examples of the guidebook for story 12

CLASSIC is set (mode ▼ ▼ ▼ ▼ ▼ ▶ enter clear), else the default settings. Each row starts with clear unless it says "then". Here `⁄` is the thick slash. The keys of the rows of p. 5 and 6 follow from the screens.

| Keys | Entry on the screen | Result | Page |
|---|---|---|---|
| with SCI: 12345 enter | 12345 | 1.2345E4 | 5 |
| 1 n/d 8 enter | 1⁄8 | 1⁄8 | 5 |
| then ◂▸≈ | 1⁄8◂▸ | 0.125 | 5 |
| with FIX 2: 2 π ◂▸≈ enter | 2π◂▸ | 6.28 | 5 |
| 4 2nd [U n/d] 5 n/d 9 enter | 4␣5⁄9 | 41⁄9 | 5 |
| 2 xⁿ 5 enter | 2^5 | 32 | 5 |
| 2nd [√] 2 ) ◂▸≈ enter | √(2)◂▸ | 1.414213562, in the next line | 6 |
| 3 2nd [ⁿ√] 64 enter | 3ˣ√64 | 4 | 6 |
| 2 xⁿ 3 xⁿ 2 enter | 2^3^2 | 64 | 9 |
| 3 x² x² enter | 3²² | 81 | 9 |
| 3 n/d 4 + 1 2nd [U n/d] 7 n/d 12 enter | 3⁄4+1␣7⁄12 | 7⁄3 | 17 |
| 4 2nd [U n/d] 1 n/d 2 2nd [f◂▸d] enter | 4␣1⁄2▸f◂▸d | 4.5 | 17 |
| ( 2 x² − 1 ) n/d ( 2 x² + 1 ) enter | (2²-1)⁄(2²+1) | 3⁄5, in the next line | 17 |

The example 9 n/d 2 math 1 (p. 17) belongs to story 14.

## Own choices of story 12

What no source shows, story 12 chose as follows. A test that relies on one names it as `Own choice`.

- **Keys:** in Classic, n/d types `⁄`, 2nd [U n/d] `␣`, xⁿ `^`, 2nd [√] `√(`, 2nd [ⁿ√] `ˣ√`, and 2nd [1/x] `⁻¹`, each as one symbol that the cursor passes and delete removes as a whole. On an empty line, `⁄`, `^`, `ˣ√`, and `⁻¹` put `ans` before them, as p. 8 shows for operators; `␣` and `√(` do not.
- **Reciprocal:** `⁻¹` stands after its argument like x² and has its level; its result can be a fraction: 3⁻¹ gives `1⁄3`.
- **Order:** as on p. 9 and 10. x², `⁻¹`, and % come before `^` and `ˣ√`: 2^3² gives 512, 3ˣ√8² gives 4. `^` and `ˣ√` go from left to right, and a negative sign may follow them: 2^⁻2. Fractions come after the negative sign and before ×: 2^3⁄4 gives 2, 1⁄2⁄3 gives `1⁄6`, 6÷1⁄2 gives 12. For xⁿ templates and x² in MathPrint, the order stays as built.
- **Mixed number:** `␣` needs a whole number or operand before it and a fraction with one `⁄` after it, else enter gives Syntax. The sign of the whole number belongs to the whole mixed number, as in MathPrint.
- **√(:** it is an open parenthesis: enter closes it (D11), and → inside it gives Syntax (D30).
- **Results:** they follow the same rules as in MathPrint, also the exact ones, but stand in one line: `2√(2)`, `(1+√(2))⁄2`, `(5π)⁄6`. A part of a fraction with more than one operand stands in parentheses, so that a pasted result keeps its value.
- **Change of the mode:** the lines on the screen keep their form. MATHPRINT to CLASSIC writes an entry that is not finished in one line and puts the cursor at its end; empty fields become nothing. CLASSIC to MATHPRINT leaves the entry as it is.
- **Pasting:** in CLASSIC, everything from the history, RECALL VAR, the repeat with enter, and ◂▸≈ comes in one line. In MATHPRINT, a classic line is pasted as it is and calculates by its own rules, beside templates too.
- **From MathPrint into one line:** a field with more than one operand gets parentheses. A fraction, a mixed number, 1/x (as `1⁄x`), or an n-th root gets parentheses around it, unless it stands alone or beside + − × ÷ → a parenthesis, a negative sign before it, or a conversion after it. A power followed by x² or % does too, with its base. So the value stays the same: 2 before the template 1/2 becomes `2(1⁄2)`.
- **RECALL VAR:** its lines stay as in MathPrint (D28), `1:x=2√2`.
- **Drawing:** each classic symbol takes whole places of the normal font: `⁄`, `␣`, `^`, and `²` one, `√(`, `ˣ√`, and `⁻¹` two. A classic line is 16 rows high.
- **Reset:** it sets MATHPRINT, the default (p. 4, 11).

The build added:

- **Signs in one line:** the parentheses of the rule above stay away from a negative sign before a single operand in an exponent, a radicand, a numerator, or a denominator: `10^⁻2`. A whole number or an index with a sign gets them, `(⁻4)␣1⁄2`, because there the sign would count for the whole part. For the same reason, ⁻0␣1⁄2 is `-1⁄2`.
- **Powers in one line:** a power also gets parentheses before a number, `(2^3)5`, whose digits would join the exponent, and after `^` or `ˣ√`. A fraction, a mixed number, 1/x, or an n-th root gets them behind `^`, `ˣ√`, `⁄`, or `␣` too, also with a negative sign between.
- **Open parentheses:** one that is open at the end of a field is closed in one line. An empty root becomes `√()`.
- **Pasting beside a number:** the items beside the cursor count for the parentheses too: 2, then the fraction 1/3 from RECALL VAR gives `2(1⁄3)`. A line that is already classic is pasted as it is, so 2, then `1⁄3` gives `21⁄3`.
- **Length:** the length in one line counts for a paste. An entry that gets longer than 300 symbols by the change to CLASSIC stays whole, but takes no more symbols.
- **Mixed numbers and ⁄:** 4␣1⁄2⁄3 and 1⁄2␣3⁄4 give Syntax.
- **What a template takes:** in MATHPRINT, n/d and the other templates take the last operand of a classic line with its x², `⁻¹`, and %, and `√(` with its contents. After `^` or `ˣ√`, they take only the operand behind it.
- **Conversions after an open parenthesis:** as after `(`, ▸f◂▸d and ◂▸ at the end of an entry with an open `√(` work on the whole entry.
- **Limits of the same value:** a template xⁿ with an empty exponent is an error in MathPrint, but in one line its `^` takes what follows: 2 with an empty exponent before (3) becomes `2^(3)`. A power pasted right behind a number that follows `^` joins it: 2³ after `3^5` becomes `3^52^3`.
- **Characters:** `⁄` is higher and thicker than `/`; `²`, `ˣ`, and `¹` are small and high in their places.

## Keys of story 9

| Key | Function |
|---|---|
| sin sin⁻¹ | multi-tap: `sin(`, `sin⁻¹(`, `sinh(`, `sinh⁻¹(`, and `sin(` again (p. 6, 26, 28) |
| cos cos⁻¹, tan tan⁻¹ | the same with cos and tan |
| math | the menu with the tabs MATH, NUM, DMS, and R◂▸P (p. 7) |
| 2nd [,] | the comma between two arguments (p. 26) |

## Angles and trigonometry (p. 7, 9, 10, 23 to 28, 62, 63)

- math opens the menu on MATH. ▶ and ◀ change the tab: math ▶ ▶ opens DMS (p. 23), math ◀ opens R◂▸P (p. 26), so the tabs go round.
- Line 1 shows the four tabs, `MATH NUM DMS R◂▸P`, the open one inverted; ◂▸ takes one place. The items stand below as in RECALL VAR, with `↓` for the colon of the last visible one when more follow (p. 23).
- enter takes the chosen item, its number takes it at once, also when it is not visible (p. 23, 25). The function or sign is then typed at the cursor.

| Tab | Items |
|---|---|
| MATH | 1:▸n/d◂▸Un/d, 2:lcm(, 3:gcd(, 4:▸Pfactor, 5:sum(, 6:prod( |
| NUM | 1:abs(, 2:round(, 3:iPart(, 4:fPart(, 5:int(, 6:min(, 7:max(, 8:mod( |
| DMS | 1:°, 2:′, 3:″, 4:r, 5:g, 6:▸DMS |
| R◂▸P | 1:P▸Rx(, 2:P▸Ry(, 3:R▸Pr(, 4:R▸Pθ( |

- The guidebook prints `'` and `"`; this document and the tests write ′ and ″. r and g stand raised behind the angle, written ʳ and ᵍ here (p. 23).
- All angles that go in or come out have the set angle unit (p. 23). A sign behind an angle gives its unit, whatever unit is set: sin(30°) is 1/2 in RAD, sin(π/6ʳ) is 1/2 in DEG, and 2πʳ alone gives 360 in DEG (p. 23, 25).
- The unit signs have level 3 like x² (p. 9), ▸DMS has level 12 like ▸f◂▸d (p. 10).
- Degrees, minutes, and seconds behind each other are one angle: 12°31′45″ (p. 24).
- ▸DMS shows an angle in degrees, minutes, and seconds: `1°30′0″`. On an empty line it puts `ans` before it. FIX does not change it: with FIX 2, `39°26′23″` (p. 23, 24).
- P▸Rx(r,θ) and P▸Ry(r,θ) give x and y, R▸Pr(x,y) and R▸Pθ(x,y) give r and θ (p. 26). They have level 2, as sin has (p. 9).
- Results are exact where a fraction, a root, or a multiple of π gives them: 1/2, 5√2 over 2, 5√3 over 2, π over 4 (p. 23 to 27).
- The angle unit has no effect on hyperbolic functions (p. 28).
- Parentheses grow with a fraction inside them, also that of `sin(` (p. 24, 25, 27, 28). ⁻¹ takes one place of the normal font (p. 27).
- Domain: tan of 90°, −90°, 270°, −270°, and so on, in each unit; sin⁻¹ and cos⁻¹ of a value above 1 or below −1 (p. 63).
- Argument: a function has the wrong number of arguments (p. 62).

## Examples of the guidebook for story 9

Each row starts with clear and the default settings unless it says "then". The modes stay in a chain of "then".

| Keys | Entry on the screen | Result | Page |
|---|---|---|---|
| mode ▶ enter clear sin 30 math ▶ ▶ | menu with DMS open: 1:°, 2:′, 3↓″, status RAD | none | 23 |
| then 1 ) enter | sin(30°) | 1 over 2 | 23 |
| then mode enter clear 2 π math ▶ ▶ 4 enter | 2πʳ, status DEG | 360 | 23 |
| then 1.5 math ▶ ▶ 6 enter | 1.5▸DMS | 1°30′0″ | 23 |
| mode ▼ ▼ ▶ ▶ ▶ enter clear 12 math ▶ ▶ 1 31 math ▶ ▶ 2 45 math ▶ ▶ 3 + 26 math ▶ ▶ 1 54 math ▶ ▶ 2 38 math ▶ ▶ 3 enter | 12°31′45″+26°54′38″, cut off with ▸ | 39.44, in the next line | 24 |
| then math ▶ ▶ 6 enter | ans▸DMS | 39°26′23″, in the next line | 24 |
| then clear sin 30 ) enter | sin(30), status FIX DEG | 1 over 2 | 24 |
| then mode ▶ enter clear sin π n/d 6 ▶ ) enter | sin(π over 6), status FIX RAD | 1 over 2 | 24 |
| then clear sin 30 math ▶ ▶ enter ) enter | sin(30°) | 1 over 2 | 25 |
| then mode enter clear sin π n/d 6 ▶ math ▶ ▶ 4 ) enter | sin(π over 6 ʳ), status FIX DEG | 1 over 2 | 25 |
| mode ▼ ▼ ▶ ▶ enter clear math ◀ 1 5 2nd [,] 30 ) enter | P▸Rx(5,30) | 5√3 over 2 | 26 |
| then math ◀ 2 5 2nd [,] 30 ) enter | P▸Ry(5,30) | 5 over 2 | 26 |
| then math ◀ 3 3 2nd [,] 4 ) enter | R▸Pr(3,4) | 5.0 | 26 |
| then math ◀ 4 3 2nd [,] 4 ) enter | R▸Pθ(3,4) | 53.1 | 26 |
| tan 45 ) enter | tan(45) | 1 | 27 |
| tan tan 1 ) enter | tan⁻¹(1) | 45 | 27 |
| 5 × cos 60 ) enter | 5*cos(60) | 5 over 2 | 27 |
| mode ▶ enter clear tan π n/d 4 ▶ ) enter | tan(π over 4) | 1 | 27 |
| then clear tan tan 1 ) enter | tan⁻¹(1) | π over 4 | 27 |
| then ◂▸≈ | π/4◂▸ | 0.785398163 | 27 |
| then clear 5 × cos π n/d 4 ▶ ) enter | 5*cos(π over 4) | 5√2 over 2 | 27 |
| then clear ◂▸≈ | 5√2/2◂▸ | 3.535533906, see Own choices | 27 |
| mode enter ▼ ▼ ▶ ▶ enter clear tan tan 7 n/d 3 ▶ ) enter | tan⁻¹(7 over 3) | 66.8 | 28 |
| then 90 − 2nd [answer] enter | 90-ans | 23.2 | 28 |
| sin sin sin 5 ) + 2 enter | sinh(5)+2 | 76.20321058, in the next line | 29 |
| then ▲ ▲ enter 2nd ◀ sin sin sin sin enter | sinh⁻¹(5)+2 | 4.312438341, in the next line | 29 |

The following rows of p. 28, √(3²+7²) and its toggle, are in the examples of story 11.

## Own choices of story 9

What no source shows, story 9 chose as follows. A test that relies on one names it as `Own choice`.

- **Functions as symbols:** `sin(`, `P▸Rx(`, and each other function is one symbol with an open parenthesis, in MathPrint and in Classic. The cursor passes it, delete removes it, and typing replaces it as a whole. enter closes the parenthesis (D11). A template takes the function with its argument, as it takes a parenthesis.
- **Multi-tap:** as that of π e i (Own choices of story 2): any other key, also 2nd, ends it and works; ▶ only ends it, as in sin ▶ sin.
- **Menu:** it opens with the first item chosen, also after a change of the tab. ▶ on R◂▸P goes to MATH. ▲, ▼, ↑, and the scrolling work as in RECALL VAR. clear and 2nd [quit] go back to the entry as it was; all other keys do nothing, also after 2nd. math also opens it from the history, not from an error message or another menu.
- **MATH and NUM:** their items did nothing in story 9; story 14 built them.
- **Typing from the menu:** a sign or a function replaces the character under the cursor, as a key does; insert stays on. °, ′, ″, r, g, and ▸DMS on an empty line put `ans` before them; the functions and the comma do not.
- **Units:** x° is x·π/180 in RAD and x·10/9 in GRAD, xʳ is x·180/π in DEG, xᵍ is x·9/10 in DEG, each step exact where the values are: 30° alone gives π over 6 in RAD.
- **One angle:** a number with ′ or ″ right behind °, or with ″ right behind ′, is added to the angle: 1°30′ is 1.5. Any other value there is multiplied: 2°3 gives 6. A part may be 60 or more, and ′ or ″ may stand alone. A negative sign counts for the whole angle.
- **′ and ″ count like ÷** for the rule of the section Fractions: 1°30′ gives `1.5`, not 3 over 2.
- **▸DMS:** the angle has the set unit, so in RAD π▸DMS gives `180°0′0″`. `ans` and →x keep the angle in this unit. ▸DMS elsewhere than at the end, or beside ▸f◂▸d or ◂▸, gives Syntax. ◂▸≈ after it shows the decimal number. The angle is pasted with its signs.
- **Digits of ▸DMS:** the angle is rounded as a number of seconds, to at most 10 digits and at most 6 decimals; zeros at the end are left out: 1.23456▸DMS gives `1°14′4.416″`. SCI, ENG, and FIX do not change it. From 1E10 seconds on, the result stays decimal.
- **Exact values:** sin, cos, and tan are exact for an exact angle that is a multiple of 30° or 45°, and the inverse functions for the values of these angles. All others are decimal, also sin(15). In RAD the angle is then 0 or a multiple of π. A point makes a result decimal, as everywhere: sin⁻¹(0.5) gives `30` in DEG and `0.523598776` in RAD. ÷ counts as before: sin(π÷4) gives `0.707106781`.
- **Range of the inverse functions:** sin⁻¹ and tan⁻¹ give −90° to 90°, cos⁻¹ 0° to 180°, and R▸Pθ above −180° to 180°. R▸Pθ(0,0) is 0.
- **Quarter turns with a decimal number in RAD:** if an angle below 1000 has the same 13 digits as a multiple of π/2, it counts as this multiple. So cos(π÷2) and cos(π×0.5) both give 0, and tan(π×0.5) gives Domain.
- **Large and small angles:** there is no limit but the range of numbers. The digits are right to the 10th for each angle with its 13 digits: sin(1E20) in RAD gives `-0.645251285`.
- **Hyperbolic functions:** always decimal. cosh⁻¹ of a value below 1 and tanh⁻¹ of 1 or more, or −1 or less, give Domain; sinh and cosh above the range give Overflow.
- **P▸Rx to R▸Pθ:** R▸Pr is exact where the root is: R▸Pr(1,1) gives √2. A square on the way does not overflow.
- **Errors:** Argument for too few or too many arguments, sin(30,2) or P▸Rx(5). Syntax for an empty argument, sin(), and for a comma outside of the arguments of a function. sin(i) gives Syntax until story 5.
- **Drawing:** each character of a function takes one place, ⁻¹ together one, and °, ′, ″, ʳ, and ᵍ one each. A parenthesis grows from its opening to its closing sign or to the end of its field. Our fraction 5√2 over 2 is narrower than that of the device, so `5√2/2◂▸` and 3.535533906 fit in one line; p. 27 shows two.
- **Classic:** functions, signs, and the comma are the same. A fraction, mixed number, 1/x, or n-th root needs no parentheses beside a comma; before a unit sign it gets them, and so does a power: `(2^3)°`.

The build added:

- **One angle:** only a number that is typed as digits goes on with an angle; its `E` with a sign belongs to it. x², a power, or a reciprocal after the last sign counts for the whole angle: 1°30′² gives 2.25. A template takes the whole angle, 1°30′ n/d 2 gives 1°30′ over 2.
- **▸DMS:** it stands just before `→v`, as the other conversions do, and works on the whole entry after an open parenthesis. `ans` gets what it would get without ▸DMS, so π▸DMS in RAD keeps π. Zeros are written: `0°20′0″`. The limit of 1E10 seconds counts after the rounding.
- **Toggle of an angle:** ◂▸≈ adds the line `1°30′0″◂▸` with 1.5. enter on the empty line after it evaluates what the line shows, so it gives 3 over 2, as 1.5◂▸ does.
- **RECALL VAR:** an angle of ▸DMS stands there with its signs and is pasted so; pasted under another unit, it is converted, while the variable in an entry keeps its number.
- **Menu of math:** after 2nd, only 2nd [quit] works, as in the MODE menu. ◂▸ takes one place in the items too.
- **Order of the errors:** the arguments are calculated first, so sin(1÷0,2) gives Division by 0. An empty argument is Syntax, also beside a wrong number of arguments.
- **Mixed numbers:** enter puts no parentheses around a mixed number that is a whole argument of a function, also if enter closes the function.
- **Growing parentheses:** they grow only around a template that is higher than a line, not around x², and only as high as their contents. The parentheses outside of them grow as well. The cursor covers a function whole, with its grown parenthesis.
- **Text form:** for tests, the menu stands as `MATH NUM [DMS] R◂▸P`, the open tab in `[ ]`.
- **Quarter turns behind a unit sign:** the rule for decimal numbers in RAD holds there too, so tan((π×0.5)ʳ) gives Domain in DEG as well. It holds only for decimal values.
- **Exact coordinates:** multiples of π stay exact among themselves: R▸Pr(3π,4π) gives `5π`, P▸Ry(π,30) π over 2. If the sum of the squares in R▸Pr has more than 40 digits, only a rational root stays exact.
- **R▸Pθ just below the negative x-axis:** an angle that rounds to −180° is shown as -180, for example R▸Pθ(-1,-1E-50).
- **Digits behind a unit sign:** a function takes the angle before its unit sign, not the converted one with 13 digits: tan(89.9999°) gives the same in RAD as in DEG. A step between the sign and the function, except a negative sign, works with 13 digits.
- **Very large angles with ▸DMS:** if the angle in degrees leaves the range, the result stays decimal too, as from 1E10 seconds on. `ans` keeps its exact value there.
- **Nesting:** at most 50 parentheses and functions can stand inside each other; one more gives Expression is too long.
- **Overflow of angles:** a unit sign whose converted angle leaves the range gives Overflow, as 1E99ʳ in DEG, and so does tan very near a quarter turn.

## Keys of story 13

| Key | Function |
|---|---|
| ln log | multi-tap: `ln(`, `log(`, logBASE, and `ln(` again (p. 6, 29) |
| e□ 10□ | multi-tap: a power of e, a power of 10, and e again (p. 6, 29) |

## Logarithms and powers of e and 10 (p. 1, 6, 9, 29, 30, 63)

- ln(value) is the natural logarithm, log(value) the one to base 10 (p. 29). Both have level 2, as sin has (p. 9).
- logBASE is a template in MathPrint; in Classic it is `logBASE(value,base)` (p. 29).
- e□ and 10□ are templates with a raised exponent, and count for the four levels (p. 1, 29).
- The guidebook draws the 10 of 10□ narrow, in one place of the normal font, low beside its exponent (p. 29).
- A parenthesis around a power grows with it: `log(` before 10⁵ (p. 29).
- Domain: ln, log, or logBASE of a value of 0 or less (p. 63).

## Examples of the guidebook for story 13

Default settings. Each row starts with clear unless it says "then".

| Keys | Entry on the screen | Result | Page |
|---|---|---|---|
| ln ln 1 ) enter | log(1) | 0 | 29 |
| then ln 5 ) × 2 enter | ln(5)*2 | 3.218875825, in the next line | 29 |
| e□ e□ ln ln 2 ) enter | 10 with log(2) raised | 2 | 29 |
| then ln ln e□ e□ 5 ▶ ) enter | log(10⁵) | 5 | 29 |
| e□ .5 enter | e with .5 raised | 1.648721271 | 30 |

The guidebook shows no example of logBASE and none in Classic.

## Own choices of story 13

What no source shows, story 13 chose as follows. A test that relies on one names it as `Own choice`.

- **Multi-tap:** as that of π e i (Own choices of story 2). It goes on while the cursor stands in the empty first field of the template just typed: the key again takes the template away and puts the next form there. ▶ only ends it and leaves the cursor in the field. Neither key puts `ans` before it.
- **logBASE:** the base stands low and small behind `log`, the value in parentheses that belong to the template. The cursor starts in the base; ▶ goes to the value, and ▶ again leaves the template, so no `)` is typed. It counts for the four levels like the other templates.
- **Refused templates:** where a fifth level or a full entry refuses logBASE, `log(` stays, the cursor becomes chequered, and the multi-tap ends. e□ is refused in the same way and types nothing.
- **Over a character:** e□, 10□, and logBASE are put before the character under the cursor, as every template is; `ln(` and `log(` replace it, as `sin(` does.
- **One operand:** a template or a function with its argument is one operand. 2 before 10³ is 2 × 1000, and n/d takes it whole.
- **Exact values:** a logarithm is exact if it is a whole number and value and base are exact: log(100), log to base 1/2 of 8, ln(1). All others are decimal: log to base 4 of 8 gives `1.5`. e□ is decimal, but for the exponent 0, which gives an exact 1. 10□ gives what 10 xⁿ gives, so 10⁻² is 1 over 100.
- **Digits:** e□ calculates with e to more than 13 digits, not with the 2.718281828459 of p. 29; no shown digit depends on it. A value or a base very near 1 keeps its digits: ln((1E50+1) over 1E50) gives `1E-50`.
- **Base:** a base of 0 or less, or of 1, gives Domain, because it is outside of the definition.
- **Errors:** an empty field or argument gives Syntax. Argument for ln(5,2), and in Classic for logBASE with one or three arguments. A logarithm or a power with i gives Syntax until story 5.
- **Classic:** e□ types `e^(` and 10□ `⏨^(`, each as one symbol with an open parenthesis, as `sin(`; ⏨ is the narrow 10 of p. 29 in one place. So e^(2)² is the square of e². `logBASE(` takes eight places.
- **From MathPrint into one line:** the templates become `e^(…)`, `⏨^(…)`, and `logBASE(value,base)`. They need no parentheses around them, because they bring their own.
- **Drawing:** the base of logBASE fills the lower half of the line, so that the line stays 16 rows high; a higher base grows downwards. The exponent stands as that of xⁿ.
- **Text form:** for tests, `e^{.5}`, `⏨^{5}`, and `log_{2}(8)`; in Classic as on the screen.

The build added:

- **Whole logarithms of roots and π:** the values of the section Exact results count as exact too: log to base √2 of 8 is an exact 6, and log to base 2π of 2π an exact 1. If the base is a sum of roots, its powers are checked up to the exponent 1000; with more than four terms, the rational part counted, only the exponents 1 and -1 are, so that no logarithm takes long, and every other one is decimal. A value that only rounds to a whole power stays decimal, as log(1E50+1).
- **Digits of irrational values:** ln, log, logBASE, and e□ take a root or π with all its digits. 10□ takes it with 13 digits, as 10 xⁿ does.
- **Base very near 1:** if the logarithm leaves the range, it gives Overflow.
- **Full entry:** `log(` as the last of the 300 symbols stays too, although logBASE would only take its place. e□ and 10□ still change there, and so does logBASE in Classic.
- **Order of the errors:** in logBASE, the value is calculated before the base, in MathPrint and in Classic.
- **Comma in a field:** e□ or logBASE with a comma in a field gives Syntax in MathPrint. In one line, the comma counts as one of the function, so there it can give Argument.
- **Drawing in a small field:** in an exponent or a part of a fraction, the base of logBASE also starts at the middle line; it reaches below the small line there. The parentheses of logBASE grow only with the value, by the rule of story 9.

## Keys of story 14

| Key | Function |
|---|---|
| math 1 to 6 | MATH: ▸n/d◂▸Un/d, lcm(, gcd(, ▸Pfactor, sum(, prod( (p. 7, 20, 21) |
| math ▶ 1 to 8 | NUM: abs(, round(, iPart(, fPart(, int(, min(, max(, mod( (p. 7, 21, 22) |

## Menus MATH and NUM (p. 10, 15 to 17, 20 to 22, 62)

- ▸n/d◂▸Un/d at the end of an entry changes between an improper fraction and a mixed number. It has level 12, as ▸f◂▸d has (p. 10, 15). In Classic, the mixed number is `4␣1/2` (p. 17).
- lcm(a,b) is the least common multiple, gcd(a,b) the greatest common divisor (p. 20).
- ▸Pfactor shows the prime factors of a number, with `*` between them. It is valid only at the end of an entry on the home screen (p. 10, 20, 21).
- sum( and prod( are templates in MathPrint: Σ or Π with the upper bound above it and `x=` with the lower bound below it, in the small font, then the expression in parentheses that belong to the template and grow with it. The cursor starts in the lower bound; ▶ goes to the upper one, then into the expression (p. 21).
- In Classic they are sum(expression,variable,lower,upper) and prod(expression,variable,lower,upper) (p. 21).
- A lower bound above the upper one gives Argument (p. 62).
- abs( is a template in MathPrint, the value between two bars; its result can be exact (p. 22). In Classic it is abs(value) (p. 21).
- round(value,decimals) rounds to a number of decimals: 1.245 to `1.2`, 1.255 to `1.3` (p. 21, 22).
- iPart(value) is the whole part, fPart(value) the part behind the point, int(value) the largest whole number that is not above the value (p. 21, 22).
- min(a,b) and max(a,b) give the smaller and the larger one of two numbers, mod(a,b) the rest of a ÷ b (p. 22).

## Examples of the guidebook for story 14

Default settings. Each row starts with clear unless it says "then".

| Keys | Entry on the screen | Result | Page |
|---|---|---|---|
| 9 n/d 2 ▶ math 1 enter | 9 over 2▸n/d◂▸Un/d | 4 1/2 | 16, 21 |
| CLASSIC: 9 n/d 2 math 1 enter | 9/2▸n/d◂▸Un/d | 4␣1/2, in the next line | 17 |
| math 2 6 2nd [,] 9 ) enter | lcm(6,9) | 18 | 21 |
| math 3 18 2nd [,] 33 ) enter | gcd(18,33) | 3 | 21 |
| 253 math 4 enter | 253▸Pfactor | 11*23, in the next line | 21 |
| math 5 1 ▶ 4 ▶ x × 2 enter | Σ from x=1 to 4 of (x*2) | 20 | 21 |
| math 6 1 ▶ 5 ▶ 1 n/d x ▶ ▶ enter | Π from x=1 to 5 of (1 over x) | 1 over 120 | 21 |
| math ▶ 1 (−) 2nd [√] 5 enter | -√5 between bars | √5 | 22 |
| math ▶ 2 1.245 2nd [,] 1 ) enter | round(1.245,1) | 1.2, in the next line | 22 |
| then ▲ ▲ enter ◀ ◀ ◀ ◀ ◀ 5 enter | round(1.255,1) | 1.3, in the next line | 22 |
| 4.9 sto→ x enter | 4.9→x | 4.9 | 22 |
| then math ▶ 3 x ) enter | iPart(x) | 4 | 22 |
| then math ▶ 4 x ) enter | fPart(x) | 0.9 | 22 |
| math ▶ 5 (−) 5.6 ) enter | int(-5.6) | -6 | 22 |
| math ▶ 6 4 2nd [,] (−) 5 ) enter | min(4,-5) | -5 | 22 |
| then math ▶ 7 .6 2nd [,] .7 ) enter | max(.6,.7) | 0.7 | 22 |
| math ▶ 8 17 2nd [,] 12 ) enter | mod(17,12) | 5 | 22 |
| then ▲ ▲ enter ◀ ◀ 6 enter | mod(17,16) | 1 | 22 |

The picture of the row with Π shows the indicator SCI, which the keys do not set; the fraction is the same with it.

## Own choices of story 14

What no source shows, story 14 chose as follows. A test that relies on one names it as `Own choice`.

- **Typing from the menu:** ▸n/d◂▸Un/d and ▸Pfactor on an empty line put `ans` before them, all others do not. The functions are symbols with an open parenthesis, as sin( is. The templates abs, sum, and prod count for the four levels, and are put before the character under the cursor and refused as every template is.
- **▸n/d◂▸Un/d:** a result that is a fraction above 1 or below −1 is shown as a mixed number, and the sign stands before the whole number. If the entry is nothing but a mixed number, or nothing but `ans` after a result shown as one, its improper fraction is shown. Every other result stays: a proper fraction, a whole or a decimal number, a root, a multiple of π. The limits of a fraction apply to the improper one, so ÷ without a fraction template stays decimal.
- **▸Pfactor:** equal factors are a power, raised in MathPrint and with `^` in Classic: 72 gives 2³*3². A prime number and 1 give themselves. A value that is no whole number from 1 to 9999999999 gives Domain.
- **After both conversions:** `ans` and →x get the value, not its form. SCI, ENG, and FIX leave the form alone. ◂▸≈ shows the decimal number, for ▸Pfactor the number itself. The history and RECALL VAR paste what is shown; RECALL VAR shows `4␣1/2` and `2^3*3^2`. Only one conversion may stand at the end, just before `→x` if there is one; elsewhere it gives Syntax.
- **Wide results:** factors that are wider than the line are cut off at the right with ▸, as a long entry is; a paste takes them whole.
- **lcm and gcd:** both values are whole numbers of 0 or more, else Domain. gcd(0,5) is 5, gcd(0,0) is 0, and lcm with 0 is 0. An lcm outside of the range gives Overflow.
- **Variable of a sum:** it is always x in the template. In Classic, the second argument is one of the eight variables and nothing else, else Syntax. In the expression, the variable stands for the running whole number; the stored variable keeps its value, and the bounds see the stored one. In a sum inside a sum, the inner x hides the outer one.
- **Bounds:** they are whole numbers, also below 0, else Domain. A bound with a point makes the result decimal.
- **Terms:** they are added or multiplied with the rules of + and ×, so exact terms give an exact result: 1 over x from 1 to 4 gives 25 over 12. A decimal result is rounded to 13 digits only once, at the end.
- **Long sums:** the calculator has no clock and the key on ends nothing here, so an entry evaluates at most 10000 terms, those of nested sums multiplied. One more gives Break, the message of the guidebook for an evaluation that was ended.
- **round:** the number of decimals is a whole number from 0 to 9, as in FIX, else Domain. Ties go away from zero. The result is a decimal number, also for a fraction or a root.
- **iPart, fPart, int:** iPart cuts towards zero, so iPart(-5.6) is -5 and fPart(-5.6) is -0.6. fPart is the value minus its iPart by the rules of −: fPart(7 over 2) is 1 over 2, fPart(√5) is -2+√5.
- **mod:** a − b × int(a ÷ b), so the result has the sign of b: mod(-17,12) is 7. The values need not be whole: mod(7 over 2,1) is 1 over 2. Where int(a ÷ b) is 0, the result is a itself, so mod(π,4) is π. b = 0 gives Division by 0.
- **Exact values:** abs, min, max, iPart, fPart, int, mod, lcm, and gcd keep an exact value exact. If one value is decimal, the result is decimal: min(1 over 2,.7) gives `0.5`.
- **Errors:** Argument for a wrong number of arguments, also of sum( and prod(. Syntax for an empty field or argument and for i, until story 5. The bounds are evaluated before the expression, also in Classic.
- **From MathPrint into one line:** the templates become `abs(…)`, `sum(…,x,lower,upper)`, and `prod(…,x,lower,upper)`, without parentheses around them.
- **Drawing:** a bar of abs takes one place and is as high as the value. Σ and Π take one place of the normal font, with the bounds centred above and below. Each character of a function takes one place, and so does ◂▸: ▸n/d◂▸Un/d takes nine.
- **Text form:** for tests, `|⁻√{5}|`, `Σ_{1}^{4}(x*2)`, and `Π_{1}^{5}({1/x})`; in Classic as on the screen.

The build added:

- **Counting of terms:** in nested sums, only the innermost terms count, so 100 times 100 terms are allowed and 100 times 101 give Break. The terms of sums beside each other are added.
- **Terms with much work:** Break also comes if the terms together take too much work, although they are not more than 10000. The work of each step is estimated without a clock, so that an entry always gives the same. 10000 terms are possible for polynomials such as x²+x³ and for a few functions or roots in each term, sin(x)+cos(x) or √x+√(x+1) for example; (1+√2) to the power −200 gives Break there, but not in 1000 terms, and so does x with 150 times % behind it.
- **Many roots:** a step whose result has more than 50 different roots goes on as a decimal number, in every entry and not only in a sum or a product, so that no power takes long: √1+√2+… to √80, squared three times, gives 2.87940918E21.
- **▸n/d◂▸Un/d:** the parentheses that enter puts around a mixed number after its sign do not count, so `⁻(4 1/2)▸n/d◂▸Un/d` still is nothing but a mixed number. A variable that holds a mixed number counts as its value, so x▸n/d◂▸Un/d shows a mixed number.
- **Decimal numbers with a whole value:** ▸Pfactor, lcm, gcd, the bounds, and the decimals of round take them as whole numbers: 72.▸Pfactor gives 2³*3².
- **Digits of irrational values:** the functions of NUM take a root or π with all its digits. fPart does so too where the rules of − make its result decimal: fPart(1E20π) gives `0.264338328`.
- **Values of terms:** in the expression, the variable is an exact whole number, also if a bound has a point; only the result is decimal then.
- **Range of a sum:** each step has the range of numbers, so a sum or a product that leaves it on the way gives Overflow.
- **Order of the errors:** in a sum or a product, an empty field comes first, in Classic also a wrong number of arguments and a wrong variable; then the lower bound, the upper bound, and the expression follow.
- **Comma in a field:** as in story 13, a comma in a field of abs, sum, or prod gives Syntax in MathPrint and can give Argument in one line.

## Keys of story 15

| Key | Function |
|---|---|
| ! nCr nPr | multi-tap: `!`, `nCr`, `nPr`, and `!` again (p. 6, 42) |
| 2nd [random] | menu RANDOM: 1:rand, 2:randint( (p. 42, 43) |

## Probability (p. 6, 9, 10, 42, 43, 63)

- n! is the factorial, for a whole number n from 0 to 69; 0! is 1 (p. 42). Any other value gives Domain (p. 63).
- n nCr r is the number of combinations, n nPr r the number of permutations, for whole numbers n and r of 0 or more (p. 42). Any other value gives Domain (p. 63). Both have level 7, after fractions and before × (p. 10).
- On the screen, a blank stands on each side of nCr and nPr: `52 nCr 5` (p. 42).
- 2nd [random] shows the menu RANDOM: the title inverted, then `1:rand` and `2:randint(`; the fourth line is empty (p. 43). The number of an item types it at once (p. 43).
- rand gives a random number between 0 and 1 (p. 42).
- randint(A,B) gives a random whole number from A to B, both included (p. 42).
- A whole number of 0 or more stored into rand sets the start of the sequence (p. 42). The line shows `5→rand` with `5` as its result (p. 43).

### Random numbers

The guidebook prints two random results after `5→rand`: rand gives `0.000093165`, and then randint(3,5) gives `5` (p. 43). Both follow from this published generator, so a stored start gives the same sequence here as in the guidebook:

- The state is a whole number s from 1 to 2147483562. Each random number first replaces s by 40014 × s mod 2147483563; then rand is s ÷ 2147483563, and randint(A,B) is A plus the whole part of (B − A + 1) × s ÷ 2147483563.
- Storing 5 sets s to 5. The states after it are 200070 and 1563150291: 200070 ÷ 2147483563 is 0.0000931648574, and 1563150291 ÷ 2147483563 is 0.7278986056, which gives 3 + 2 = 5.
- These are the multiplier and the modulus of the first of the two generators in P. L'Ecuyer, *Efficient and Portable Combined Random Number Generators*, Communications of the ACM 31 (1988). The first printed number agrees in all its digits; the second is one of only three possible values and proves less. That the device goes on in this way is an assumption; further numbers are own calculations.
- The guidebook also says that the start is chosen anew at random with each random number (p. 42). This document reads it as the change of s with each number, because the second printed number fits it.

### Room for a result

- A result stands beside its entry only if two places stay free between them. p. 42 shows `52 nCr 5` (8 places) with `2598960` (7 places) in the next line, although one place would stay free. With two free places, `350*560→x` with `196E3` (p. 13) and `2π◂▸` with `6.283185307` (p. 20) stand in one line.
- ◂▸ takes one place, also at the end of an entry and in ▸f◂▸d (p. 16, 18, 20). Up to story 14, it took two there.

## Examples of the guidebook for story 15

Default settings. The first row starts with clear, the last one too.

| Keys | Entry on the screen | Result | Page |
|---|---|---|---|
| 4 ! enter | 4! | 24 | 42 |
| then 52 ! ! 5 enter | 52 nCr 5 | 2598960, in the next line | 42 |
| then 8 ! ! ! 3 enter | 8 nPr 3 | 336 | 43 |
| then 5 sto→ 2nd [random] | menu RANDOM: 1:rand, 2:randint( | none | 43 |
| then 1 enter | 5→rand | 5 | 43 |
| then 2nd [random] 1 enter | rand | 0.000093165, in the next line | 43 |
| then 2nd [random] 2 3 2nd [,] 5 ) enter | randint(3,5) | 5 | 43 |
| 25 ! ! 3 enter | 25 nCr 3 | 2300 | 43 |

`!` in the column Keys is the key ! nCr nPr.

## Own choices of story 15

What no source shows, story 15 chose as follows. A test that relies on one names it as `Own choice`.

- **Multi-tap:** as that of π e i (Own choices of story 2). On an empty line, the key puts `ans` before `!`, as an operator does, and it stays there for nCr and nPr. For 3!!, ▶ stands between the two presses.
- **Level of !:** 3, as a function after its argument (p. 9), from left to right with x², xⁿ, and %: 3!² is 36, and 2³! in MathPrint is 8!. The negative sign comes later, so −3! is −6. In Classic, `^` comes later too: 2^3! is 64.
- **nCr and nPr:** from left to right among each other, so 5 nCr 2 nCr 3 is 120. 2×5 nCr 2 and 2(5) nCr 2 are 20. A negative sign belongs to its number, so −5 nCr 2 gives Domain. If r is above n, the result is 0.
- **Exact values:** the results are whole numbers and exact. A decimal number with a whole value is taken as one, `4.!`, and makes the result decimal. A value from 1E100 on gives Overflow: 70 nPr 70, 337 nCr 168.
- **Operands:** `!` belongs to the operand before it, so n/d and the other templates take 4! whole. Of 5 nCr 2, they take only the 2. rand is a value of one symbol like `ans`: 2rand is 2 × rand.
- **Menu RANDOM:** it works as the menu RESET: ▲ and ▼ choose, enter takes the item; clear and 2nd [quit] go back to the entry as it was, all other keys do nothing, also after 2nd. insert stays on, as for the menu math.
- **rand:** each rand and each randint( takes the next number of the sequence, in the order in which the entry is evaluated, also in each term of a sum. enter on an empty line evaluates the entry again and so gives a new number. An entry that ends with an error does not give its numbers back.
- **Start:** a stored number is taken modulo 2147483563. If this gives 0, the start is 12345. In the app, a calculator without a kept state starts with a random number (Own choices of story 6); without one, for tests, the engine starts as after `0→rand`.
- **Storing into rand:** anything but a whole number of 0 or more gives Domain, and the sequence goes on as before. →rand ends the entry as →x does, with the same errors, and a conversion may stand before it. sto→ on an empty line gives `ans→rand`.
- **reset and CLEAR VAR:** the sequence goes on. It is kept after the app is closed (Own choices of story 6).
- **randint:** A and B are whole numbers, also below 0, else Domain; A above B gives Domain too. If both are exact, the result is exact. In a range of more than 2147483562 numbers, not every one of them can come.
- **Errors:** Argument for randint with one or three arguments. Syntax for a missing number before or after nCr and nPr, for `!` without a number before it, for an empty argument, and for i, until story 5.
- **From MathPrint into one line:** a power before `!` gets parentheses with its base, `(2^3)!`; so does a fraction, a mixed number, 1/x, or an n-th root. Beside nCr and nPr, none of them needs any.
- **Drawing:** nCr and nPr take five places with their blanks, rand four, randint( eight. In the small font, the blanks stay.
- **Text form:** for tests as on the screen: `4!`, `52 nCr 5`, `5→rand`, `randint(3,5)`.

The build added:

- **Digits of rand:** a random number is decimal and has 13 digits, as every decimal number.
- **Start behind a conversion:** →rand takes the value that `ans` gets from the line: `10/2▸f◂▸d→rand` starts at 5. enter on the empty line after `5→rand` starts there again.
- **Errors of randint:** the arguments are calculated first, then their number is checked, then their values; only a randint without an error takes a number of the sequence.
- **Work of terms:** in a sum or a product, !, nCr, and nPr count for the limit of story 14 with the length of their calculation. So 10000 terms are possible with 5 nCr 2 many times in each, but with 336 nCr 168 only once; twice gives Break.
- **Menu RANDOM:** it opens with rand chosen, also from the history; ▲ on rand and ▼ on randint( go to the other item, as in the menu RESET.

## Keys of story 3

| Key | Function |
|---|---|
| data | on the home screen: the data editor; in the data editor: its menu CLR, FORMULA, OPS (p. 45, 46) |
| 2nd ▲, 2nd ▼ | in the data editor: start and end of the list (p. 46) |

## Data editor (p. 2, 8, 10, 11, 12, 35 to 41, 45 to 47)

- data shows the lists L1, L2, and L3 beside each other, each with up to 50 elements (p. 45). The marks L1, L2, and L3 stand in the status line above their columns, inverted (p. 2, 35).
- Four rows of the lists are visible, and below them, under a line, the edit line. It names the highlighted cell and shows its value: `L1(1)=3` (p. 41). All three columns scroll together (p. 35, 37).
- The cell behind the last element of a list is shown as seven dashes; its edit line is empty: `L1(5)=` (p. 35). An empty list has its dashes in row 1, so they are not visible while the rows from 2 on are shown (p. 37).
- ◀ ▶ ▲ ▼ highlight a cell; then a value is typed into the edit line (p. 46). ▼ and enter take it over and go to the next cell: 45 ▼ 55 ▼ 55 ▼ 55 enter ends at `L1(5)=` (p. 35).
- ▶ from row 3 of L1 to an empty L2 goes to row 1 of L2 (p. 36).
- A new value replaces the old one: ▼ ▼ ▼ 15 enter changes the fourth element (p. 37). data opens the editor on L1(1), as this example needs.
- An entry can be an expression: 2 n/d 4 gives `1⁄2` in the cell, 4 n/d 4 gives `1` (p. 47). Fractions, roots, and multiples of π stay exact (p. 46). They stand in one line, with the thick slash of Classic (p. 47).
- The number format, FIX, and the angle mode change how a cell is shown (p. 46).
- A cell has room for seven characters, and the point besides: 0.0048542… is shown as `0.004854`, 0.0709950… as `0.070995`, and 0.0000423037… as `4.230E-5`, with its last zero (p. 41).
- sto→ in the edit line stores the value of the cell into a variable (p. 12, 46).
- ◂▸≈ on a highlighted cell changes its form (p. 8, 46). delete deletes the cell. enter, then clear, clears the edit line (p. 46).
- ▸DMS and ▸Pfactor are ignored in the data editor; the value is shown without them (p. 10).
- 2nd [quit] goes to the home screen (p. 11, 46). The lists stay. 2nd [reset] 2 clears them (p. 11).
- data in the editor shows the menu with three tabs, CLR open (p. 35). ▶ goes to FORMULA (p. 37, 47), ◀ to OPS (p. 47). It works as the menu math, with `↑` and `↓` in place of a colon (p. 35, 37).

| CLR | FORMULA | OPS |
|---|---|---|
| 1:Clear L1 | 1:Add/Edit Frmla | 1:Sort Sm-Lg... |
| 2:Clear L2 | 2:Clear L1 Frmla | 2:Sort Lg-Sm... |
| 3:Clear L3 | 3:Clear L2 Frmla | 3:Sequence... |
| 4:Clear ALL | 4:Clear L3 Frmla | 4:Sum List... |
| | 5:Clear ALL | |

- An item of CLR clears its list and goes back to the editor; after 4:Clear ALL, typing starts in L1(1) (p. 35, 40).
- The formulas are the matter of story 18, OPS of story 20, statistics of the stories 16 and 17, distributions of story 19.

### Measures of the data editor (measured from the pictures of p. 35 to 41 and 47)

Dots of the 192 × 72 of the display, the first one 0, the 8 rows of the status line counted.

- The marks stand in the rows 0 to 6 at the columns 0, 63, and 128.
- Upright lines stand at the columns 63 and 128, from row 8 to row 57; a line across stands in row 58.
- The four rows of the lists begin at the rows 8, 20, 32, and 44, 12 dots each. The edit line has the rows 60 to 71.
- A character takes 8 × 12 dots, the point only 4 columns. The text of a cell begins one or two dots right of the edge of its column.
- A highlighted value is inverted over 62 dots, the dashes over their 56.

## Examples of the guidebook for story 3

Default settings, empty lists. The rows show the four lines of the lists, then the edit line. `›` stands before the highlighted cell, `|` between the columns.

| Keys | Screen | Page |
|---|---|---|
| data data ▼ ▼ ▼ | [CLR] FORMULA OPS; 2↑Clear L2; 3:Clear L3; ›4:Clear ALL | 35 |
| then enter 45 ▼ 55 ▼ 55 ▼ 55 enter | 55; 55; 55; ›-------; L1(5)= | 35 |
| data 45 ▼ 55 ▼ ▶ 30 ▼ 25 ▼ | 45, 30, -------; 55, 25; -------, ›-------; empty; L2(3)= | 36 |
| data data ▶ ▼ ▼ ▼ ▼ | CLR [FORMULA] OPS; 3↑Clear L2 Frmla; 4:Clear L3 Frmla; ›5:Clear ALL | 37 |
| then enter 12 ▼ 13 ▼ 10 ▼ 11 ▼ ▶ 1 ▼ .5 ▼ 1 ▼ .5 enter | 13, 0.5; 10, 1; 11, 0.5; -------, ›-------; L2(5)= | 37 |
| then 2nd [quit] data ▼ ▼ ▼ 15 enter | 13, 0.5; 10, 1; 15, 0.5; ›-------, -------; L1(5)= | 37 |
| data 33 ▼ 49 ▼ 65 ▼ 79 ▼ ▶ 5.3 ▼ 14.45 ▼ 20.21 ▼ 38.45 enter | 49, 14.45; 65, 20.21; 79, 38.45; -------, ›-------; L2(5)= | 38 |
| data 1 ▼ 2 ▼ 3 ▼ 4 ▼ 5 ▼ ▶ 5 ▼ 8 ▼ 11 ▼ 14 ▼ 17 enter | 3, 11; 4, 14; 5, 17; -------, ›-------; L2(6)= | 39 |
| data data 4 0 ▼ 1 ▼ 2 ▼ 3 ▼ 4 ▼ ▶ 10 ▼ 14 ▼ 23 ▼ 35 ▼ 48 enter | 2, 23; 3, 35; 4, 48; -------, ›-------; L2(6)= | 40 |
| data 3 ▼ 6 ▼ 9 enter | 3, -------, -------; 6; 9; ›-------; L1(4)= | 41 |
| data 1 n/d 4 ▼ 2 n/d 4 ▼ 3 n/d 4 ▼ 4 n/d 4 enter | 1⁄2; 3⁄4; 1; ›-------; L1(5)= | 47 |
| then ▶ data ▶ | CLR [FORMULA] OPS; ›1:Add/Edit Frmla; 2:Clear L1 Frmla; 3↓Clear L2 Frmla | 47 |

- p. 47 prints a further data between `data data 4` and `1 n/d 4`. It would open the menu, and 1 would choose Clear L1, so that n/d 4 could not give the 1/4 that the page shows. This document takes it as a misprint.
- p. 37 goes to the editor from the results of the statistics; the example of story 3 goes there from the home screen, that of story 16 as on p. 37.

## Own choices of story 3

What no source shows, story 3 chose as follows. A test that relies on one names it as `Own choice`.

- **Highlighted or editing:** a cell is highlighted until a key types something; this starts a new, empty entry in the edit line. enter on an element opens its value there, with the cursor at the end; on the dashes it does nothing. While editing, ◀, ▶, 2nd ◀, 2nd ▶, delete, and 2nd [insert] work as in an entry, ◂▸≈ and 2nd [f◂▸d] type their sign, and ▲, ▼, and enter take the value over.
- **After taking over:** ▼ and enter go down, ▲ goes up. From L1(50), ▼ and enter stay there. An empty edit line leaves the cell as it was, and so does a value opened with enter and not changed, so that it keeps all of its digits.
- **clear:** clears the edit line; on an empty edit line, it ends the editing. On a highlighted cell it does nothing.
- **Moving:** ▲ in row 1, ▼ on the dashes, ◀ in L1, and ▶ in L3 do nothing. ◀ and ▶ go to the same row, at most to the dashes of the other list. 2nd ▼ goes to the dashes, or to element 50 of a full list; 2nd ◀ and 2nd ▶ do nothing on a highlighted cell. The rows shown move only as far as the highlighted cell needs.
- **delete:** the elements below move up. On the dashes it does nothing.
- **Edit line:** it takes everything in one line in the symbols of Classic, also in MATHPRINT: n/d types `⁄`, and recall and the other menus paste in this form. It has 24 places of 8 dots, a point as wide as the others; a longer entry scrolls as on the home screen, and a longer value is cut off with ▸. An operator at the start of an entry puts `ans` before it, as on the home screen. The value of a cell does not become `ans` and does not go into the history.
- **sto→:** in the edit line it works as in an entry, `L1(1)=3→x`, also into rand. On a highlighted cell it opens the formula of the list (story 18).
- **Errors:** an entry that cannot be evaluated shows its error; clear goes back to the edit line with the cursor at its end, 2nd [quit] to the home screen. The list stays as it was. i gives Syntax until story 5, also alone.
- **Unfinished entry:** 2nd [quit] and mode drop it. A menu leaves it: clear goes back to it, and an item types into it. An item of CLR drops it.
- **Entry of the home screen:** an unfinished one waits while the editor is open; data ends insert there. data also opens the editor from the history.
- **Conversions:** ▸f◂▸d, ◂▸, and ▸n/d◂▸Un/d work in the edit line as in an entry. Before →x, ▸DMS and ▸Pfactor are ignored too.
- **Shown value of a cell:** as the modes show a result, if it fits into the seven characters and the point; the signs and E count. Else a decimal or whole number is rounded to fit. It takes an exponent if it is below 0.001 or has more than seven characters before the point; then zeros at the end stay if digits were cut off: 1 ÷ 3000 gives `3.333E-4`, 12345678 `1.2346E7`, 12000000 `1.2E7`. Otherwise zeros at the end are left out, but for FIX: 2 ÷ 3 gives `0.666667`, −2 ÷ 3 `-0.66667`. SCI and ENG round what stands before the E: 2 ÷ 3 gives `6.667E-1` and `666.7E-3`; where ENG does not fit, the cell is shown as in SCI. An exact value that is too wide is cut off after six characters with ▸: `123⁄10▸`.
- **Shown value of the edit line:** as a result on the home screen, in one line, with up to 10 digits. A change of the modes changes all cells at once.
- **◂▸≈ on a cell:** toggles it as a result; the new form stays, and a later calculation takes it: √2 becomes its 13 digits. A line without another form stays.
- **Menu of the editor:** the item chosen and the tab work as in the menu math; data does nothing in it. Clear ALL goes to L1(1); Clear L1 to L3 stay in their column, at most on its dashes. The items 2 to 5 of FORMULA go back to the editor, also if there is no formula to clear; story 18 built FORMULA. Story 20 built OPS.
- **mode in the editor:** opens the MODE menu; clear goes to the home screen (p. 4). The other menus go back to the editor.
- **Other keys:** 2nd [set op], 2nd [table], and the other keys of later stories do nothing; table opens its menu since story 4. A multi-tap key starts an entry and works as on the home screen.
- **Status line:** the marks L1 to L3 stand beside the other signs. GRAD, whose place is an own choice of story 11, moves to the right of the mark L3.
- **Text form:** for tests, the four rows with `|` between the columns and `›` before the highlighted cell, then the edit line: `<45|30|-------; 55|25|; -------|›-------|; ||; L2(3)=>`. A cell is written as it is shown.

The build added:

- **2nd [quit]:** it goes from the editor to the home screen also in a menu or an error that was opened there (p. 6, 11, 46); clear goes back to the editor. After an error, the unfinished entry of the home screen stays.
- **2nd ▲ and 2nd ▼ while editing:** they take the value over, as ▲ and ▼ do, and then go to the start or the end of the list.
- **Opened value:** enter opens a decimal value as NORMAL and FLOAT show it, in every mode, as RECALL VAR pastes it (p. 13), and an exact one as Classic writes it, `2√(2)`; the cell itself shows `2√2`. An opened value counts as not changed if the edit line has the same text again. If only →v was added, the variable gets the value with all of its digits, and the cell keeps it. Any other change calculates with the digits in the edit line, as with a value of RECALL VAR, also a conversion: ◂▸ behind `0.666666667` finds no fraction, but ◂▸≈ on the highlighted cell gives `2⁄3`.
- **Empty edit line:** after clear, ▼, ▲, and enter leave the cell as it was and go on. ◂▸≈ types its sign there too, which alone gives Syntax.
- **FIX in a cell:** zeros fill the decimals as far as the seven characters have room, also before an exponent: 5 with FIX 9 gives `5.000000`, 12345678 with FIX 2 `1.23E7`. Zeros that stay because digits were cut off stay in SCI and ENG too: 2.00003 gives `2.0000E0`.
- **Rounding in a cell:** a value that fits as the modes show it is not rounded again, also below 0.001: `0.0005`. If rounding gives a digit more, the form is chosen again: 9999999.6 gives `1.0000E7`.
- **Drawing:** the characters of the small font, one column and two rows inside their places of 8 × 12 dots. The highlight covers the 12 rows of its line. The edit line scrolls together with the name of the cell.
- **Status line:** 2ND stands to the right of the mark L1 while the marks are shown, and at its usual place on all other screens. The marks are shown only in the editor, not in its menu.

## Keys of story 16

| Key | Function |
|---|---|
| 2nd [stat-reg/distr] | menu STAT-REG, DISTR, from the home screen and from the data editor (p. 30, 36, 37) |

## Statistics (p. 11, 30, 33 to 40, 62 to 65)

- 2nd [stat-reg/distr] shows a menu with the tabs STAT-REG and DISTR, STAT-REG open (p. 35, 41). It works as the menu math, but ▲ on the first item goes to the last one (p. 40). An item from the tenth on has no number: ` ↑PwrReg ax^b`, ` :ExpReg ab^x` (p. 40).

| STAT-REG | DISTR |
|---|---|
| 1:StatVars | 1:Normalpdf |
| 2:1-VAR STATS | 2:Normalcdf |
| 3:2-VAR STATS | 3:invNormal |
| 4:LinReg  ax+b | 4:Binomialpdf |
| 5:PropReg ax | 5:Binomialcdf |
| 6:RecipReg a/x+b | 6:Poissonpdf |
| 7:QuadraticReg | 7:Poissoncdf |
| 8:CubicReg | |
| 9:LnReg a+blnx | |
| :PwrReg ax^b | |
| :ExpReg ab^x | |
| :expReg ae^(bx) | |

- 1-VAR STATS and 2-VAR STATS show a setup screen in the small characters of the data editor: DATA with L1 L2 L3, and FREQ with ONE L1 L2 L3; 2-VAR STATS has xDATA and yDATA. It opens with L1, for yDATA L2, and ONE, also after an earlier choice (p. 35 to 38).
- In the setup screen, ◀ and ▶ choose an item of the row; enter sets it and goes to the next row (p. 37). ▼ goes on without setting. From the last row, both go to CALC, which is then inverted; enter there calculates (p. 35 to 38).
- The result screen StatVars follows: a title with the calculation and its lists, `1-Var:L1,1` or `2-Var:L1,L2,1`, 1 for ONE (p. 35, 38), then three of the values. ▼ and ▲ go through them, and ▲ on the first goes to the last (p. 36).
- enter or the number of a value puts its name into the entry of the home screen (p. 35); x′( and y′( are functions that take a number and `)` (p. 36, 38). enter then gives the value as a result.
- STAT-REG 1 shows the same screen again (p. 36). The values stay until the next statistics or regression (p. 30); changing a list does not change them (p. 37). 2nd [reset] 2 deletes them (p. 11).

| 1-Var | 2-Var | Value |
|---|---|---|
| n | n | sum of the frequencies |
| x̄ | x̄, ȳ | mean |
| Sx | Sx, Sy | standard deviation of the sample, with n − 1 |
| σx | σx, σy | standard deviation of the population, with n |
| Σx, Σx² | Σx, Σx², Σy, Σy² | sums |
| | Σxy | sum of the products |
| | a, b | slope and intercept of the linear regression y = ax + b |
| | r², r | correlation |
| | x′(, y′( | x for a y, and y for an x, on this line |
| minX, maxX | minX, maxX, minY, maxY | smallest and largest value |
| Q1, Med, Q3 | | median of the values between minX and Med, of all, between Med and maxX |

- Order in 2-Var: n, x̄, Sx, σx, ȳ, Sy, σy, Σx, Σx², Σy, Σy², Σxy, a, b, r², r, x′(, y′(, minX, maxX, minY, maxY. The pictures of p. 36, 38, and 40 show n to Sx, Σxy to b, r to minX, and Sx to ȳ, and that four values follow y′(; the others stand as in the table of p. 33 and 34.
- A frequency can be a decimal number. Then Sx is not defined and shows `Error`; all other values are shown (p. 34, 35, 37).

### Digits of the values in StatVars (compared with an own calculation)

- A value is cut off at the end of the line, not rounded, and without ▸: b is −18.66637320977 and shows `-18.66637320`; r is 0.96341171728 and shows `0.9634117172` (p. 38). x̄ shows 11 digits, `11.333333333` (p. 37). The text below the picture of p. 38 rounds: −18.66637321.
- Sx is an exception: 1.581138830084 shows `1.58113883` (p. 40). So the standard deviations are shown as a result, rounded to 10 digits without zeros at the end. All printed values of S and σ agree.

### Measures of the setup screen (measured from the pictures of p. 35 to 38)

Dots of the 192 × 72 of the display, the first one 0.

- The rows begin at the rows 8, 21, 34, and 47, 12 dots each: the title, then the lists. A character takes 8 dots.
- The title is inverted from the column 0. DATA: and FREQ: begin at the column 20, the x or y of 2-VAR STATS at 10.
- L1, L2, and L3 of DATA are inverted at the columns 72, 96, and 120 over 16 dots; ONE at 63 over 25, and L1, L2, L3 of FREQ at 96, 120, and 144.
- CALC stands at the columns 160 to 191 in the rows 60 to 71. ↑ stands at the right of the title row.

## Examples of the guidebook for story 16

Default settings. The lists are typed first, as in the examples of story 3.

| Keys | Screen | Page |
|---|---|---|
| L1 = 45, 55, 55, 55: 2nd [quit] 2nd [stat-reg/distr] | [STAT-REG] DISTR; ›1:StatVars; 2:1-VAR STATS; 3↓2-VAR STATS | 35 |
| then 2 ▼ ▼ | 1-VAR STATS, DATA L1, FREQ ONE, on CALC | 35 |
| then enter | 1-Var:L1,1; ›1:n=4; 2:x̄=52.5; 3↓Sx=5 | 35 |
| then 2 enter | x̄ with 52.5 | 35 |
| then × 2 enter | ans*2 with 105 | 35 |
| L1 = 45, 55, L2 = 30, 25: 2nd [stat-reg/distr] 3 ▼ ▼ ▼ | 2-VAR STATS, xDATA L1, yDATA L2, FREQ ONE, on CALC | 36 |
| then enter 2nd [quit] 2nd [stat-reg/distr] 1 ▲ ▲ ▲ ▲ ▲ ▲ | 2-Var:L1,L2,1; › ↑x′(; :y′(; ↓minX=45 | 36 |
| then enter 45 ) enter | x′(45) with 15 | 36 |
| L1 = 12, 13, 10, 11, L2 = 1, 0.5, 1, 0.5: 2nd [stat-reg/distr] 2 ▼ ▶ ▶ enter | 1-VAR STATS, DATA L1, FREQ L2, on CALC | 37 |
| then enter | 1-Var:L1,L2; ›1:n=3; 2:x̄=11.333333333; 3↓Sx=Error | 37 |
| then data ▼ ▼ ▼ 15 enter 2nd [stat-reg/distr] 2 ▼ ▶ ▶ enter enter | 1-Var:L1,L2; ›1:n=3; 2:x̄=12; 3↓Sx=Error | 37 |
| L1 = 33, 49, 65, 79, L2 = 5.3, 14.45, 20.21, 38.45: 2nd [quit] 2nd [stat-reg/distr] 3 ▼ ▼ ▼ enter | 2-Var:L1,L2,1; ›1:n=4; 2:x̄=56.5; 3↓Sx=19.89137166 | 38 |
| then ▼ to b | ↑Σxy=5234.15; :a=0.6773251895; › ↓b=-18.66637320 | 38 |
| then ▼ to y′( | ↑r=0.9634117172; :x′(; › ↓y′( | 38 |
| then enter 55 ) enter | y′(55) with 18.58651222 in a line of its own | 38, 39 |

- p. 37 explains the values of its example: n is the sum of the weights, 3, and Σx the weighted sum, 34.
- p. 40 shows Sx, σx, and ȳ after a regression; their digits are used here, the example belongs to story 17.

## Own choices of story 16

What no source shows, story 16 chose as follows. A test that relies on one names it as `Own choice`.

- **Order in 1-Var:** n, x̄, Sx, σx, Σx, Σx², minX, Q1, Med, Q3, maxX. The first three are shown on p. 35.
- **Menu:** ▼ on the last item goes to the first one; so it does in StatVars. Story 19 built the items of DISTR; story 17 built the items 4 to 12 of STAT-REG. clear and 2nd [quit] go to the home screen.
- **From the data editor:** 2nd [stat-reg/distr] leaves the editor, as mode does; an unfinished entry of a cell is dropped. The menu, the setup screen, the values, and their errors lead to the home screen, whose own unfinished entry waited. From the history, the menu opens too.
- **Setup screen:** a line under an item shows the chosen place, as in the MODE menu. ◀ and ▶ stop at the ends of a row, ▲ on the first row does nothing, and a row is entered on its set item. ↑ is always drawn, as in the pictures. Digits and other keys do nothing.
- **Keys in StatVars:** clear and 2nd [quit] go to the home screen; data opens the editor on L1(1) (p. 37); 2nd [stat-reg/distr] opens the menu. Other keys do nothing.
- **Names in an entry:** a name is one symbol with the value that StatVars has when enter evaluates it, a decimal number. Implied multiplication, n/d, and the powers treat it as `ans`. a and b look like the variables a and b, but are not the same. A name that the last calculation does not have, for example ȳ after 1-Var, gives the message Calculate 1-Var,2-Var Stat or a regression.; one with the value Error gives Statistics.
- **Precision:** the sums are calculated from the values of the elements without rounding; each value is then rounded to 13 digits. x′( and y′( use a and b with these 13 digits. The calculation changes neither `ans` nor the history.
- **Shown values:** in NORMAL and FLOAT, all values but S and σ have their 13 digits, zeros at the end left out, cut off at the end of the line. An exponent stays visible, and the digits before it are cut. The conditions for an exponent are those of a result. With FIX, SCI, or ENG, all values are shown as a result in this mode.
- **Frequencies:** a frequency of 0 leaves its element out, also for min and max. A list for FREQ with another length than the data gives Dimension mismatch. A negative one gives its message before any other error but this. If all are 0, or a list is empty, Statistics is shown.
- **S:** Sx and Sy are `Error` if any frequency is not a whole number, and if n is 1.
- **Quartiles:** with whole frequencies, an element counts as often as its frequency. If n is odd, the median itself belongs to neither half: 1, 2, 3, 4, 5 has Q1 1.5 and Q3 4.5. With n = 1, all three are this value. With decimal frequencies, the sorted elements are counted up to n/4, n/2, and 3n/4: the first element that passes this sum counts, and if one meets it exactly, the mean of it and the next. The example of p. 37 has Q1 10, Med 11.5, and Q3 12.
- **Regression without a line:** if all x are equal, a, b, r², and r are `Error`; if all y are equal, only r² and r are. x′( with a slope of 0 gives Division by 0; without a line, both functions give Statistics.
- **Errors:** after clear and after 2nd [quit], an error of CALC or of StatVars shows the home screen with its entry. The values of the calculation before stay. A sum outside the range gives Overflow. The messages stand below `Error`: `Calculate`, `1-Var,2-Var Stat`, `or a regression.`; `Dimension`, `mismatch`; `Frequency:`, `Enter FREQ≥0`; `Statistics` in line 3.
- **Text form:** for tests, the menu and StatVars as the menu of the data editor, `<1-Var:L1,1; ›1:n=4; 2:x̄=52.5; 3↓Sx=5>`, a value as it is cut off. An item without a number begins with a blank: `› ↑x′(`. The setup screen has the set items in `[ ]` and `›` before the chosen place: `<1-VAR STATS ↑; DATA: [L1] L2 L3; FREQ: [ONE] L1 L2 L3; ›CALC>`; 2-VAR STATS has five parts.

The build added:

- **Exponent for want of places:** in StatVars, a value whose digits before the point do not fit beside its name, or that would show only zeros, takes an exponent, whatever mode is set: minX = 1234567890 gives `minX=1.23456E9`. If the point would be the last character, it goes too.
- **Cut in SCI, ENG, and FIX:** the form of a result can be too long for the line too; then its last digits are cut in the same way, `Sx=1.9891371E1`.
- **Range:** any value outside the range gives Overflow, not only a sum, for example a slope.
- **insert:** it stays on at home while the menu is open, as for the menu math, so that a name can be put into the middle of an entry. data from StatVars ends it, as from the home screen.
- **Setup screen:** ▼ on CALC does nothing, and ▲ goes from there to the last row. In a set item, a free row sets the line of the chosen place apart.
- **StatVars:** the title is inverted, as in RECALL VAR. It opens on the first value.
- **An argument of x′( and y′(:** more than one gives Argument, none gives Syntax, as for all functions; enter closes the parenthesis.

## Keys of story 17

No new key. The items 4 to 12 of the menu STAT-REG get their function (p. 30 to 32, 39, 40).

## Regressions (p. 30 to 32, 39 to 41)

| Item | Equation | Points | Values before those of 2-Var |
|---|---|---|---|
| 4:LinReg ax+b | y = ax + b | 2 | a, b, r², r |
| 5:PropReg ax | y = ax | 1 | a |
| 6:RecipReg a/x+b | y = a/x + b | 2 | a, b, r², r |
| 7:QuadraticReg | y = ax² + bx + c | 3 | a, b, c, R² |
| 8:CubicReg | y = ax³ + bx² + cx + d | 4 | a, b, c, d, R² |
| 9:LnReg a+blnx | y = a + b ln x | | a, b, r², r |
| :PwrReg ax^b | y = ax^b | | a, b, r², r |
| :ExpReg ab^x | y = ab^x | | a, b, r², r |
| :expReg ae^(bx) | y = ae^(bx) | 2 | a, b, r², r |

- All of them use the method of least squares. LnReg fits y to ln x, PwrReg ln y to ln x, ExpReg and expReg ln y to x, and RecipReg y to 1/x ("linearised data", p. 31, 32). r² and r belong to these changed values: the 0.994802811 of p. 40 is that of ln y and x.
- PropReg also takes data on a vertical line, but not only zeros (p. 31). With 3 points, the quadratic goes through all of them, and so does the cubic with 4 (p. 31).
- A regression opens a setup screen with xDATA, yDATA, FREQ, and RegEQ→ with NO f(x) g(x). It opens with L1, L2, ONE, and NO. Below stands the equation, `y=ax+b`, beside CALC (p. 39, 40). RegEQ→ stores the equation into f(x) or g(x), which story 4 adds.
- StatVars then has the title `ax+b:L1,L2,1` or `ab^x:L1,L2,1`, the values of the regression, and the values of 2-Var without their linear regression: n is at 5 and ȳ at 9 after ExpReg (p. 40).
- A regression replaces the values of the calculation before. 2-VAR STATS replaces a, b, r², and r by those of a line (p. 30, 41).

### Digits of the regressions (compared with an own calculation)

- p. 40 shows `a=9.8752598923`, `b=1.4998307325`, and `r²=0.994802811`. Exactly, a is 9.87525989228, so a cut would give `9.8752598922`. A rounding to the 12 places of the line does not fit either, because p. 38 cuts b off there.
- Steps with 13 digits explain it. If each logarithm, product, sum, and quotient is rounded to 13 digits, a is 9.875259892315, b 1.499830732542, and r² 0.9948028114493: cut off, they are all as printed. 12 or 14 digits, or steps that are cut off, do not give all three.
- Steps, with u and v for the changed x and y, and f for the frequency: the sums of f, f·u, f·v, f·(u·u), f·(v·v), f·(u·v) in the order of the list; P = Σuv − Σu·Σv ÷ n; Q = Σuu − Σu·Σu ÷ n; R = Σvv − Σv·Σv ÷ n; slope = P ÷ Q; intercept = Σv ÷ n − slope · (Σu ÷ n); r² = P·P ÷ (Q·R). Other orders of the steps also give the printed digits; this one was chosen.

### Measures of the regression setup screen (measured from the pictures of p. 39 and 40)

Dots of the 192 × 72 of the display, the first one 0. It is the setup screen of story 16, scrolled up by one row.

- xDATA, yDATA, FREQ, and RegEQ→ begin at the rows 8, 21, 34, and 47; the title of the screen is not visible. ↑ stands at the right of the first row.
- RegEQ→ begins at the column 2, its colon stands below those of the other rows. NO is inverted at the columns 71 to 87. f(x) begins at 96, inverted over 29 dots, and g(x) at 134.
- The equation begins at the column 2 in the row 60, beside CALC.
- In the menu, two blanks stand between LinReg and ax+b (p. 39), but one between PwrReg and ax^b, and so for ExpReg and expReg (p. 40).

## Examples of the guidebook for story 17

Default settings. The lists are typed first, as in the examples of story 3.

| Keys | Screen | Page |
|---|---|---|
| L1 = 1, 2, 3, 4, 5, L2 = 5, 8, 11, 14, 17: 2nd [quit] 2nd [stat-reg/distr] ▼ ▼ ▼ | [STAT-REG] DISTR; 2↑1-VAR STATS; 3:2-VAR STATS; ›4↓LinReg  ax+b | 39 |
| then enter | xDATA L1, yDATA L2, FREQ ONE, RegEQ→ NO, y=ax+b | 39 |
| then ▼ ▼ ▼ ▼ enter | ax+b:L1,L2,1; ›1:a=3; 2:b=2; 3↓r²=1 | 39 |
| L1 = 0, 1, 2, 3, 4, L2 = 10, 14, 23, 35, 48: 2nd [stat-reg/distr] ▲ ▲ | [STAT-REG] DISTR; ↑PwrReg ax^b; › :ExpReg ab^x; :expReg ae^(bx) | 40 |
| then enter ▼ ▼ ▼ ▶ enter | xDATA L1, yDATA L2, FREQ ONE, RegEQ→ f(x), y=ab^x, on CALC | 40 |
| then enter | ab^x:L1,L2,1; ›1:a=9.8752598923; 2:b=1.4998307325; 3↓r²=0.994802811 | 40 |
| then 2nd [stat-reg/distr] 1 ▼ ▼ ▼ ▼ ▼ ▼ ▼ ▼ | ab^x:L1,L2,1; 7↑Sx=1.58113883; 8:σx=1.414213562; ›9↓ȳ=26 | 40 |

- The table of f(x) on p. 40 belongs to story 4.

## Own choices of story 17

What no source shows, story 17 chose as follows. A test that relies on one names it as `Own choice`.

- **RegEQ→:** f(x) and g(x) can be set, as p. 40 shows, but story 17 stored nothing; since story 4, these functions get the equation (Own choices of story 4).
- **Setup screen:** it works as that of story 16, and its title is never shown: ▲ on xDATA does nothing.
- **Titles:** `ax+b`, `ax`, `a/x+b`, `a+blnx`, `ax^b`, `ab^x`, and `ae^(bx)`. The two long equations would not leave room for the lists; their titles are `Quad:L1,L2,1` and `Cubic:L1,L2,1`.
- **Equations below:** `y=ax`, `y=a/x+b`, `y=ax²+bx+c`, `y=ax³+bx²+cx+d`, `y=a+blnx`, `y=ax^b`, and `y=ae^(bx)`.
- **Precision:** LinReg, PropReg, RecipReg, QuadraticReg, and CubicReg need no logarithm. They are calculated exactly, and each value is rounded to 13 digits once, as in 2-Var; LinReg gives the values of 2-Var. LnReg, PwrReg, ExpReg, and expReg calculate in the steps above. The steps have no range; only a value of StatVars does. So points that lie exactly on a curve can give a last digit that is off: 1, 2, 3, 4 with 3, 12, 27, 48 gives `a=2.9999999999` and `b=2.0000000000`. An r² above 1 becomes 1, and r is its root with the sign of P.
- **Order:** behind the values of the regression follow n, x̄, Sx, σx, ȳ, Sy, σy, Σx, Σx², Σy, Σy², Σxy, x′(, y′(, minX, maxX, minY, maxY, as in 2-Var.
- **R²:** 1 minus the sum of the squares of the distances from the curve, divided by that of the distances from ȳ. All sums count the frequencies.
- **y′( and x′(:** they use the equation of the regression with the 13 digits of its values, also c and d. x′( is missing after QuadraticReg and CubicReg, because more than one x can belong to a y. Errors follow the functions of the calculator: x′( gives Division by 0 if no x or every x belongs to the y, for example with a slope of 0, and Domain where a logarithm has no value; y′( gives Division by 0 at 0 for RecipReg, and Domain at 0 for LnReg.
- **Not enough points:** what counts are the different values of x, not the points: LinReg, RecipReg, LnReg, PwrReg, ExpReg, and expReg need 2, QuadraticReg 3, and CubicReg 4. With less, and for PropReg if all x are 0, CALC gives Statistics. 2-VAR STATS shows Error for its line instead (story 16).
- **All y equal:** r², r, and R² are `Error`. The curve is flat, whatever the steps would give: the constant is this y, all other coefficients are 0, but b is 1 for ExpReg. The values themselves decide whether all y or all x are equal, not a rounded step.
- **Values too close together:** if Q is not above 0 after the steps, CALC gives Statistics; if R is not, r² and r are `Error`.
- **Values without a logarithm:** an x of 0 or less gives Domain for LnReg and PwrReg, a y of 0 or less for PwrReg, ExpReg, and expReg. An x of 0 gives Division by 0 for RecipReg. An element with the frequency 0 does not count here either.
- **Order of the errors:** Dimension mismatch, Frequency, Statistics for empty lists, Domain or Division by 0, Statistics for too few points, Overflow.
- **Names in an entry:** c, d, and R² are names as a and b are. A name that the last regression does not have, for example b after PropReg or r after QuadraticReg, gives the message Calculate 1-Var,2-Var Stat or a regression.
- **Text form:** as that of story 16, without a title: `<xDATA: [L1] L2 L3 ↑; yDATA: L1 [L2] L3; FREQ: [ONE] L1 L2 L3; RegEQ→: NO [f(x)] g(x); y=ab^x ›CALC>`.

The build added:

- **x′( after PwrReg:** a y of 0 gives x = 0 if b is above 0, and Division by 0 if b is below 0, because then no x belongs to it. A y whose sign is not that of a gives Domain, except if the reduced b has an odd numerator and an odd denominator: then a power of a negative x has this sign, as with b = 3, and x is negative. y′( takes a negative x as xⁿ does.
- **x′( after a flat curve:** with b = 0, or b = 1 for ExpReg, it gives Division by 0 before the logarithm is taken, so also for a y of 0 or less.
- **Range of the estimates:** they calculate the equation as an entry would, so the range of the calculator holds for each part of it: a power from 1E100 on gives Overflow, and one below 1E-99 is 0, also where the product with a would lie inside the range. The same holds for a itself: ExpReg of the years 2000 to 2004 with the y of p. 40 has an a far below 1E-99, so StatVars shows `a=0`, and y′(2002) gives Overflow. Years counted from 0 avoid it.
- **Highlights of RegEQ→:** f(x) and g(x) are inverted over 29 dots, which end with the last dot of the parenthesis in our own font too.

## Keys of story 18

| Key | Function |
|---|---|
| data, while a formula is typed | the menu NAMES with L1, L2, and L3 (p. 46, 47) |
| sto→ on a highlighted cell | opens the formula of its list (p. 46) |

## List formulas (p. 45 to 49, 62 to 65)

- 1:Add/Edit Frmla opens the formula of the highlighted column: the whole column is inverted, and the edit line shows a lock and `L2=` (p. 47, 48). data there opens the menu NAMES; its item puts L1, L2, or L3 into the formula (p. 46, 47).
- enter calculates the list and highlights its first element (p. 47, 49). The formula is calculated once for each row: L2 = 9/5*L1+32 gives 46.4, 30.2, and 39.2 for 8, −1, and 4 (p. 49). A conversion at the end works on each element: L1▸f◂▸d gives 0.25, 0.5, 0.75, and 1 (p. 47).
- While a list has a formula, the name of a highlighted cell in the edit line is inverted (p. 46, 47, 49). An opened cell shows its name plain (p. 49).
- The list is calculated again when a list in its formula changes: 21 as the fourth element of L1 gives 69.8 in L2 (p. 46, 49).
- enter, 2nd ▶, sto→, and a variable store an element of such a list (p. 49).
- → in a formula stores the last element of the calculated list into the variable. A list cannot be stored (p. 46).
- A formula can use all functions of the calculator and real numbers (p. 47).
- To delete a list with a formula, its formula is cleared first, then the list (p. 46). FORMULA 2 to 4 clear one formula, 5 all of them.

| Message | Condition (p. 62 to 65) |
|---|---|
| Formula | A formula has no name of a list, or the name of its own list |
| Dimension / mismatch | The lists of a formula have different lengths |

### Measures of the list formulas (measured from the pictures of p. 47 to 49)

Dots of the 192 × 72 of the display, the first one 0. The characters are those of the data editor; a blank takes 5 dots, a colon and a point 4.

- The inverted column of L2 has the columns 65 to 125 and the rows 8 to 55. The lock stands at the columns 1 to 9 of the edit line, L2= begins behind it at 12.
- The inverted name `L2(1)=` has the columns 0 to 43 and the rows 60 to 71.
- NAMES is a menu in the large characters, its title inverted.

## Examples of the guidebook for story 18

Default settings, empty lists. "L1 = …" stands for typing the list as in story 3.

| Keys | Screen | Page |
|---|---|---|
| data 1 n/d 4 ▼ 2 n/d 4 ▼ 3 n/d 4 ▼ 4 n/d 4 enter ▶ data ▶ enter | 1⁄4, 1⁄2, 3⁄4, 1; the column L2 inverted; 🔒L2= | 47 |
| then data | [NAMES]; ›1:L1; 2:L2; 3:L3 | 47 |
| then enter 2nd [f◂▸d] | 🔒L2=L1▸f◂▸d | 47 |
| then enter | L2: ›0.25, 0.5, 0.75, 1; L2(1)=0.25, its name inverted | 47 |
| data data 4 data ▶ 5 8 ▼ (−) 1 ▼ 4 ▼ ▶ data ▶ 1 | 8, −1, 4; the column L2 inverted; 🔒L2= | 48 |
| then 9 ÷ 5 × data 1 + 32 | 🔒L2=9/5*L1+32 | 49 |
| then enter | L2: ›46.4, 30.2, 39.2; L2(1)=46.4, its name inverted | 49 |
| then ◀ ▼ ▼ ▼ 21 enter | L1: −1, 4, 21, ›-------; L2: 30.2, 39.2, 69.8, -------; L1(5)= | 49 |
| then ▲ ▶ enter 2nd ▶ sto→ x x x | L2(4)=69.8→z | 49 |
| then enter 2nd [recall] ▼ ▼ | RECALL VAR; 1:x=0; 2:y=0; ›3↓z=69.8 | 49 |

## Own choices of story 18

What no source shows, story 18 chose as follows. A test that relies on one names it as `Own choice`.

- **Opening a formula:** an unfinished entry of a cell is dropped. After Add/Edit Frmla, the formula belongs to the column of the highlighted cell, whichever row it has.
- **Typing a formula:** the edit line works as for a cell; L1, L2, and L3 are one symbol each and multiply as `ans` does: 2L1. They exist only in a formula. A formula that is there opens with the cursor at its end. ▲ and ▼ do nothing. clear clears the line; on an empty line it goes back to the cell. An empty line with enter clears the formula. In NAMES, clear goes back to the formula. 2nd [quit] and mode drop what was typed.
- **Errors of a formula:** after enter, an error is shown, and the formula and the list stay as they were; clear goes back to the typed line. The first check is Syntax, then Formula, then Dimension mismatch, then the calculation. A circle over two or three lists, L1 = L2 and L2 = L1, gives Formula too.
- **Calculated again:** each change of an element, of its form, or of the length of a list calculates all lists that depend on it, also over another formula. Variables, `ans`, and rand have their values of that moment; a change of them, or of the angle unit, calculates nothing. → stores each time. All elements of one calculation see the variables of before.
- **No longer calculable:** the change of a list always stays. If a formula then gives an error, for example Dimension mismatch while the second list is still being typed, its list is empty without a message, and its formula stays; it is filled again as soon as it can be calculated. enter on the opened formula shows the error.
- **Empty lists:** a formula of an empty list gives an empty list. The cell L2(1) is then highlighted.
- **A list with a formula is protected:** on a highlighted cell, keys and menus type nothing, and delete does nothing. enter opens an element, but only →v behind it has an effect; any other change is dropped. ◂▸≈ changes the form of an element until the next calculation. CLR leaves the list alone, also Clear ALL; it is empty then if the lists of its formula are.
- **Clearing a formula:** the values stay in the list and can be changed again. The highlighted cell stays.
- **Long calculations:** the limits of story 14 for the terms and the work of an entry hold for all elements of one calculation together; beyond them, Break is shown.
- **Reset:** 2nd [reset] 2 deletes the formulas too.
- **Text form:** the lock is `🔒`, and an inverted name stands in `[ ]`: `[L2(1)=]0.25`. In the inverted column, `›` stands before each of its four cells.

The build added:

- **NAMES:** it opens on L1; ▲ and ▼ stop at its ends, ◀, ▶, and other keys do nothing, also after 2nd.
- **Typing a formula:** 2nd ▲ and 2nd ▼ do nothing either. The other menus work as for a cell. enter behind 1:Add/Edit Frmla keeps the formula as it was typed, also with open parentheses.
- **Check of the syntax:** it needs no values, so `1/0+` gives Syntax, also over empty lists. A wrong number of arguments belongs to the calculation: over empty lists, it is not noticed yet.
- **Conversions:** ▸DMS and ▸Pfactor are ignored as in a cell. ▸n/d◂▸Un/d behind a name always gives a mixed number, also if the element is shown as one.
- **Following lists:** each is calculated once for a change, after the lists that it needs. A change of an element also counts if its new value is the same. Only →v behind an opened value changes no element, so nothing is calculated.
- **→ in a formula:** over empty lists it stores nothing. →rand with a last value that rand does not take gives Domain, and nothing changes.
- **A protected cell:** the menus open, but their items type nothing; a multi-tap does not start. →v behind an opened element is the only text that is read, so any other text gives no error.
- **FORMULA 2 to 5:** they leave an unfinished entry of a cell. If the list was protected, the entry can then be taken over.
- **Drawing:** the lock is our own, 9 × 9 dots in the rows 61 to 69. The first dots of `L2=` stand in the column 12. In the inverted name, a parenthesis takes 6 columns in place of 8, so that `L2(1)=` has the measured 44; plain names keep their places of story 3. The inverted columns of L1 and L3 are 1 to 61 and 130 to 190.

## Keys of story 20

No new key. The items of the menu OPS get their function (p. 47).

## OPS (p. 41, 47, 48, 62 to 65)

- OPS sorts a list from small to large or from large to small, fills a list with a sequence, and sums a list, whose sum can be stored into a variable (p. 47).
- 3:Sequence... shows the title SEQUENCE FILL and FILL LIST with L1 L2 L3 above `1≤dim(list)≤50`, then a second page with EXPR IN x, START x, END x, STEP SIZE, and SEQUENCE FILL in place of CALC (p. 47, 48). enter there fills the list and highlights its first element (p. 48).
- 4:Sum List... shows the title SUM LIST and the row SUM LIST with L1 L2 L3 above CALC. After CALC stand SUM OF LIST with the exact sum, STORE with No and the eight variables, and DONE (p. 41, 48).
- A sum that is too long for its line is cut off and ends with …: 0.0758915335… (p. 41). An own calculation gives 0.07589153353142.

| Message | Condition (p. 62 to 65) |
|---|---|
| List Dimension / 1≤dim(list)≤50 | The sum of an empty list, or a sequence with no element or more than 50 |
| Step size must / not be 0. | STEP SIZE is 0 |

### Measures of OPS (measured from the pictures of p. 41, 47, and 48)

As those of the list formulas.

- SEQUENCE FILL, page 1: the title in the rows 8 to 19 from the column 0, FILL LIST: from the row 21 on. Its lists are inverted at the columns 82, 106, and 130 over 16 dots. `1≤dim(list)≤50` stands in the row 60, ↑ and ↓ at the right of the first and the last row.
- SEQUENCE FILL, page 2: the rows begin at 8, 21, 34, and 47, the values at the column 72. EXPR and STEP begin at the column 0; the colons stand below each other. SEQUENCE FILL is inverted at the columns 90 to 191 in the rows 60 to 71.
- SUM LIST: the lists are inverted at the columns 77, 101, and 125 over 16 dots.
- After CALC: SUM OF LIST= in the row 21 with its value from the column 92 on; … at the columns 184 to 188. STORE: in the row 34 has No at 52, x at 76, y at 92, and z, t, a, b, c, and d 14 or 15 dots apart from 106 on, each inverted over 8 dots. DONE is inverted at the columns 159 to 191.

## Examples of the guidebook for story 20

Default settings. The first row follows the example of p. 47 in story 18.

| Keys | Screen | Page |
|---|---|---|
| then ▶ data ◀ 3 ▶ ▶ enter | SEQUENCE FILL; FILL LIST: L1 L2 [L3]; 1≤dim(list)≤50 | 47 |
| then π x enter 1 enter 4 enter 1 enter | EXPR IN x:πx; START x:1; END x:4; STEP SIZE:1; on SEQUENCE FILL | 48 |
| then enter | L3: ›π, 2π, 3π, 4π; L3(1)=π | 48 |
| then data ◀ 4 enter | SUM LIST; SUM LIST: [L1] L2 L3; on CALC | 48 |
| then enter ▶ ▶ ▶ enter | SUM OF LIST=5⁄2; STORE: No x y [z] t a b c d; on DONE | 48 |
| then enter | z is 5⁄2 | 48 |
| L2 = 4.230370987868E-5, 0.004854350708579, 0.07099487911296: data ◀ 4 ▶ enter enter ▶ ▶ ▶ ▶ enter | SUM OF LIST=0.0758915335…; STORE with [t]; on DONE | 41 |

- p. 41 and 48 print one enter more behind the choice of the variable than their pictures show: it presses DONE.
- The lists of p. 41 come from Binomialpdf, which is the matter of story 19; story 20 types its values.

## Own choices of story 20

What no source shows, story 20 chose as follows. A test that relies on one names it as `Own choice`.

- **Sorting:** the items open a page SORT SM-LG or SORT LG-SM with the row SORT LIST and SORT in place of CALC, with the places of SUM LIST. It goes by the values, keeps their exact forms and the order of equal ones, and highlights the first element. An empty or a single-element list stays. The other lists do not move with it.
- **Setup screens of OPS:** they work as that of the statistics: a line under an item shows the chosen place, enter sets and goes on, ▼ goes on without setting. They always open with L1 and No. clear goes back to the editor, 2nd [quit] to the home screen. ▲ on the first row and all other keys do nothing. An unfinished entry of a cell is dropped as soon as an item of OPS is taken, as with CLR.
- **Two pages of SEQUENCE FILL:** p. 47 shows page 1 still after enter. So enter and ▼ go to its last row, and the next enter, ▼, or key that types goes to page 2; a typed key goes into EXPR. ▲ on EXPR goes back to page 1.
- **Fields of a sequence:** EXPR opens empty, START, END, and STEP SIZE with 1. The chosen field shows its text with the cursor at its start. A key that types replaces the text of a field; ◀ and ▶ put the cursor into it instead, at its end and at its start. enter and ▼ go down, ▲ goes up, and the text stays. clear empties the field; on an empty field and on SEQUENCE FILL it goes back to the editor. Each field takes an expression in the symbols of Classic, with the menus and the multi-tap keys of a cell; data does nothing. A text is evaluated only at SEQUENCE FILL, where an empty field gives Syntax. A longer text scrolls while its field is chosen, and is cut off with ▸ otherwise. After an error, clear goes back to the page with all of its texts.
- **Values of a sequence:** x takes START + k × STEP for k = 0, 1, 2, and so on, up to END; the step can be negative or a fraction, and START = END gives one element. The three are evaluated once, EXPR once for each element, so that rand there gives different numbers. A name of a list cannot be typed. The variable x keeps its value. `→` in a field gives Syntax. The sequence replaces the whole list; if one term gives an error, the list stays.
- **Order of the errors of a sequence:** Formula for a protected list, Syntax in any field, other errors of START, END, and STEP SIZE, Step size, List Dimension, then those of the terms. The limits of story 14 hold for all terms together; beyond them, Break is shown.
- **Lists that follow:** a sort and a sequence are one change of their list; the lists whose formulas depend on it are calculated again once (story 18).
- **Sum:** it is added by the rules of +, so that fractions, roots, and multiples of π stay exact, and is shown in one line as in the edit line, a decimal one with all of its 13 digits in NORMAL and FLOAT. … stands for what does not fit. After CALC, STORE is chosen on No; ▲ does not go back to the choice of the list. The sum of an empty list gives its error at CALC, and clear goes back to the page. A list with a formula can be summed. DONE stores it, if No is not set, and goes back to the highlighted cell. Neither `ans` nor the history changes.
- **List with a formula:** a sequence into such a list and a sort of it give Formula at SEQUENCE FILL and at SORT, as its formula is cleared first (story 18). clear goes back to the page.
- **Text form:** `<SEQUENCE FILL ↑; FILL LIST: L1 L2 [L3]; ›1≤dim(list)≤50 ↓>`, `<EXPR IN x:πx ↑; START x:1; END x:4; STEP SIZE:1; ›SEQUENCE FILL>`, `<SUM LIST ↑; SUM OF LIST=5⁄2; STORE: No x y [z] t a b c d; ›DONE>`.

The build added:

- **Page 1 of SEQUENCE FILL:** on its last row, the keys of the menus go to page 2 too, and what they type goes into EXPR. ◀, ▶, delete, and insert do nothing there; ▲ goes back to FILL LIST. What page 1 and page 2 hold stays when the page changes.
- **Opening a field:** ◀ and ▶ open it without 2nd; behind ▶, insert is on, so that a digit goes before the text. Until a field is opened, delete, 2nd [insert], 2nd ◀, and 2nd ▶ do nothing.
- **Keys that do nothing:** mode and 2nd [stat-reg/distr] do nothing on all pages, also in a field. 2nd [reset] works in a field.
- **Number of elements:** (END − START) ÷ STEP by the rules of − and ÷, rounded down, plus 1. A decimal quotient is rounded to 13 digits first, so 0 to 1 with the step 1÷3 has 4 elements. A quotient beyond the range of the calculator gives List Dimension.
- **A long sum:** if it has an exponent, … stands before the exponent, which stays visible: `3.333333…E-21`. If only zeros of another number would stay, it takes an exponent, as in StatVars: `-6.5E-10`.
- **Drawing:** a row of items has its label 4 dots before the first item. The names START x and END x end at the colons, whose places begin at the column 67. A field has the columns 72 to 183. The last row of page 1 has a line under it when it is chosen. SORT and CALC are inverted at the columns 160 to 191. ≤ and … are drawn in our own font.
- **Text form:** `›` before the name of a field shows that it is chosen: `›START x:1`.

## Keys of story 19

No new key. The items of the tab DISTR of 2nd [stat-reg/distr] get their function (p. 32).

## Distributions (p. 11, 32, 33, 41, 62 to 65)

- 2nd [stat-reg/distr] ▶ opens DISTR with seven functions (p. 32).

| Item | Gives | Default values (p. 32, 33) |
|---|---|---|
| Normalpdf | density of the normal distribution at x: e^(−(x−μ)²/(2σ²)) / (√(2π)·σ) | mu 0, sigma 1 |
| Normalcdf | probability between LOWERbnd and UPPERbnd | mu 0, sigma 1, LOWERbnd −1E99, UPPERbnd 1E99 |
| invNormal | x whose area at its left is given | area 1, mu 0, sigma 1 |
| Binomialpdf | probability of exactly x successes in n trials: C(n, x)·p^x·(1−p)^(n−x) | none named |
| Binomialcdf | probability of at most x successes | none named |
| Poissonpdf | probability of x events: e^(−μ)·μ^x / x! | mu 1 |
| Poissoncdf | probability of at most x events | mu 1 |

- −1E99 to 1E99 stands for minus infinity to infinity (p. 32).
- x of a Binomial function is one value (SINGLE), a list (LIST), or all values from 0 to n (ALL); a Poisson function has SINGLE and LIST (p. 33).
- p. 33 describes the cdf with "for exactly x successes"; its name, cumulated probability, and its list of all cumulated probabilities show that it adds the values from 0 to x.
- Binomialpdf shows its name and `x: SINGLE LIST ALL`, with ↑ and ↓ at the right. ▶ sets the next item at once, before enter. enter goes to the next page with the title Binomialpdf LIST and the fields TRIALS=n= and p(SUCCESS)=, and enter behind the second field to the last page with xLIST, SAVE TO, and CALC. xLIST opens with L1 and SAVE TO with L2. enter on CALC fills the list and shows the data editor on L1(1) (p. 41).
- Results of distributions can be stored in variables (p. 11).

| Message | Condition (p. 62 to 65) |
|---|---|
| Bounds: / Enter / LOWER≤UPPER | LOWERbnd is larger than UPPERbnd |
| Enter 0≤area≤1 | The area of invNormal is outside |
| Enter sigma>0 | sigma is 0 or negative |
| Input must be / non-negative / Integer | TRIALS or x is not a whole number of 0 or more |
| Mean: / Enter mu>0 | mu of a Poisson function is 0 or negative |
| Probability: / Enter 0≤p≤1 | p is outside |
| TRIALS: / Enter 0≤n≤49 | n is more than 49 with ALL |

### Measures of the distributions (measured from the pictures of p. 41)

As those of OPS.

- The title is inverted from the column 0 in the rows 8 to 19; `Binomialpdf` covers 84 dots and `Binomialpdf LIST` 124. i and l are narrower than the other characters there.
- `x:` stands at the column 0 in the row 21. SINGLE begins at 23, LIST is inverted at the columns 79 to 110, and ALL begins at 119. A blank takes 8 dots there.
- The fields begin at the column 0 in the rows 21 and 34, and the typed value follows the equals sign without a space.
- xLIST begins at the column 17 in the row 21, SAVE TO at 1 in the row 34. Their lists are inverted at the columns 70, 94, and 118 over 16 dots.
- CALC is inverted at the columns 160 to 191 in the rows 60 to 71.

## Examples of the guidebook for story 19

Default settings, empty lists. Then the example goes on with the sum of L2 in story 20: 0.0758915335… in t.

| Keys | Screen | Page |
|---|---|---|
| L1 = 3, 6, 9: 2nd [stat-reg/distr] ▶ ▼ ▼ ▼ | STAT-REG [DISTR]; 2↑Normalcdf; 3:invNormal; ›4↓Binomialpdf | 41 |
| then enter ▶ | Binomialpdf; x: SINGLE [LIST] ALL | 41 |
| then enter 20 ▼ 0.6 | Binomialpdf LIST; TRIALS=n=20; p(SUCCESS)=0.6 with the cursor behind it | 41 |
| then enter ▼ ▼ | xLIST: [L1] L2 L3; SAVE TO: L1 [L2] L3; on CALC | 41 |
| then enter | L1: ›3, 6, 9; L2: 4.230E-5, 0.004854, 0.070995; L1(1)=3 | 41 |

### Values of an own calculation

Calculated with 60 digits and rounded to 13.

| Function | Input | Value |
|---|---|---|
| Normalpdf | x 1 ; x 0 ; x 105, mu 100, sigma 15 | 0.2419707245191 ; 0.3989422804014 ; 0.0251588818462 |
| Normalcdf | −1 to 1 ; 90 to 120, mu 100, sigma 15 ; the default values | 0.6826894921371 ; 0.6562962427272 ; 1 |
| Normalcdf | 10 to 1E99 ; 9 to 10 | 7.619853024161E-24 ; 1.128512207424E-19 |
| invNormal | area 0.975 ; 0.5 ; 0.9, mu 100, sigma 15 ; 1E-20 | 1.95996398454 ; 0 ; 119.2232734832 ; −9.262340089798 |
| Binomialpdf | n 20, p 0.6, x 3, 6, 9 | 4.230370987868E-5, 0.004854350708579, 0.07099487911296 |
| Binomialcdf | n 20, p 0.6, x 3, 6, 9 | 4.734497069203E-5, 0.006465875352035, 0.1275212461472 |
| Binomialpdf | n 4, p 0.5, ALL | 0.0625, 0.25, 0.375, 0.25, 0.0625 |
| Binomialcdf | n 4, p 0.5, ALL | 0.0625, 0.3125, 0.6875, 0.9375, 1 |
| Binomialpdf | n 1000, p 0.5, x 500 | 0.02522501817836 |
| Poissonpdf | mu 1, x 0 ; mu 2.5, x 3 ; mu 300, x 300 | 0.3678794411714 ; 0.2137630172497 ; 0.02302654614919 |
| Poissoncdf | mu 2.5, x 3 ; mu 3, x 0, 1, 2 | 0.7575761331331 ; 0.04978706836786, 0.1991482734715, 0.4231900811268 |

## Own choices of story 19

What no source shows, story 19 chose as follows. A test that relies on one names it as `Own choice`.

- **Pages:** the fields stand in the order of the guidebook, and each page but the last has ↓. The title of a Binomial or Poisson function has the chosen SINGLE, LIST, or ALL behind it from the second page on.

| Function | Pages |
|---|---|
| Normalpdf | x=, mu=, sigma=, CALC |
| Normalcdf | mu=, sigma= ; LOWERbnd=, UPPERbnd=, CALC |
| invNormal | area=, mu=, sigma=, CALC |
| Binomialpdf, Binomialcdf | x: SINGLE LIST ALL ; TRIALS=n=, p(SUCCESS)= ; then x= with SINGLE, xLIST and SAVE TO with LIST, SAVE TO with ALL, and CALC |
| Poissonpdf, Poissoncdf | x: SINGLE LIST ; mu= ; then x= with SINGLE, xLIST and SAVE TO with LIST, and CALC |

- **Moving:** enter and ▼ go down, and from the last row of a page to the next page; ▲ goes up, and from the first row to the last row of the page before. On the first row of the first page, ▲ does nothing. In the row x:, ◀ and ▶ set the item at once (p. 41); in xLIST and SAVE TO, a line shows the chosen place and enter sets it, as in the statistics.
- **Opening:** each item of DISTR always opens with its default values, SINGLE, L1 for xLIST, and L2 for SAVE TO, also with ALL. A field without a default value in the guidebook opens empty.
- **Fields:** they work as those of SEQUENCE FILL (story 20), also with the menus, the multi-tap keys, and clear. A variable has its stored value. An empty field and `→` give Syntax at CALC.
- **Leaving:** clear, after it has emptied a field, and 2nd [quit] go to the home screen, whose unfinished entry waited, as in the statistics. mode, data, and 2nd [stat-reg/distr] do nothing on the pages.
- **One value:** CALC with SINGLE and of a normal function shows a page as that of SUM LIST: the title, VALUE= with all of its 13 digits, STORE with No and the eight variables, and DONE. DONE stores the value, if No is not set, and goes to the home screen.
- **A list:** LIST and ALL replace the list of SAVE TO as one change, which the dependent lists follow (story 18), and show the editor on L1(1), whichever list was filled (p. 41). SAVE TO can be the list of xLIST. ALL puts the value for x = 0 into the first element.
- **Values:** always decimal numbers, calculated without loss and rounded once to 13 digits, also far out in a tail. One below 1E-99 is 0. `ans`, the history, and StatVars do not change.
- **Ends of the normal distribution:** a bound of −1E99 or less is minus infinity and one of 1E99 or more infinity. invNormal gives −1E99 for the area 0 and 1E99 for the area 1, whatever mu and sigma are.
- **Ends of the discrete distributions:** x larger than n gives 0 for the pdf and 1 for the cdf. With p = 0 or p = 1, all of the probability lies on 0 or n; 0⁰ counts as 1 there.
- **Order of the errors:** Formula, if the list of SAVE TO has a formula; Syntax in any field; other errors of the fields; the conditions of the table of messages for the fields, in the order of the pages; List Dimension for an empty xLIST; a wrong x in the list. The bounds are compared after sigma. If anything fails, all lists stay. clear then goes back to the page with all of its texts.
- **Large numbers:** with SINGLE and LIST, TRIALS can be more than 49. If TRIALS of a Binomial function or x of a Poisson function is more than 10,000, Break is shown.
- **Text form:** `<Binomialpdf ↑; x: SINGLE ›[LIST] ALL ↓>`, `<Binomialpdf LIST ↑; TRIALS=n=20; ›p(SUCCESS)=0.6 ↓>`, `<Binomialpdf LIST ↑; xLIST: [L1] L2 L3; SAVE TO: L1 [L2] L3; ›CALC>`, `<Normalpdf ↑; VALUE=0.2419707245191; STORE: ›[No] x y z t a b c d; DONE>`.

The build added:

- **Fields:** an exact root or multiple of π in a field counts with far more than 13 digits, a decimal number with its 13. Only the fields of the pages that belong to the chosen SINGLE, LIST, or ALL are evaluated and checked. What a page holds stays when another one is shown, also after another choice in the row x:.
- **Bounds:** LOWER≤UPPER compares the values as they were typed. Two bounds that are both infinite on the same side give 0.
- **Order of the errors:** within a Binomial function, TRIALS (a whole number, then with ALL at most 49), p, and x of SINGLE; within a Poisson function, mu and x of SINGLE. Break for TRIALS comes before List Dimension; Break for an x of a Poisson function in a list comes after a wrong x anywhere in it.
- **Messages:** one of a single line, such as Enter sigma>0, stands in line 3 as a single word does. > is drawn in our own font.
- **VALUE=:** the value begins right behind the equals sign. If its zeros behind the point leave no room for all 13 digits, it takes an exponent: `4.230370987868E-5`. With FIX, SCI, and ENG it is shown as a result. `-1.281551565545E-20` begins 4 dots further left.
- **Drawing:** in a title, i takes 7 dots, l 6, and a blank 8, which gives the measured widths. The row x: has no line under its item, as it is always the set one. ▸ cuts off a text that is not chosen before the column 184.

Further values, an own calculation with mpmath 1.3.0: with 400 digits, those of invNormal with 80, and rounded to 13. The areas of the normal distribution come from its tails by the function erfc, invNormal from a search of the zero on the logarithm of the tail, and the cdf of the discrete distributions from the sum of all their terms. mu 0 and sigma 1 apply unless a row names others. A 0 with a star stands for a value below 1E-99; values at the ends follow the own choices above.

| Function | Input | Value |
|---|---|---|
| Normalpdf | x 21 ; x 1E50, sigma 1E51 | 6.902029420127E-97 ; 3.96952547477E-52 |
| Normalpdf | x 25E-99, sigma 1E-99 ; x 1E-98, sigma 2E-99 | 7.653929736419E-38 ; 7.433597573671E92 |
| Normalpdf | x 4E-98, sigma 1E-99 ; x −9E99, mu 9E99, sigma 1E-99 | 0* ; 0* |
| Normalcdf | −1E99 to −10 ; −10 to −9 | 7.619853024161E-24 ; 1.128512207424E-19 |
| Normalcdf | 0 to 1 ; −4 to 0.5 ; 2.9 to 8 | 0.3413447460685 ; 0.6914307900322 ; 0.001865813300383 |
| Normalcdf | 2.999 to 3.001 ; 0.001 to 0.004 ; −0.0005 to 0.0005 | 8.863708642141E-6 ; 0.001196822652321 ; 3.989422637788E-4 |
| Normalcdf | 3 to 3.0000000001 ; 7 to 7.0001 | 4.431848411273E-13 ; 9.131523986877E-16 |
| Normalcdf | sigma 1E50: 1 to 2 ; −1 to 2 ; 1 to 2 with mu 5E50 | 3.989422804014E-51 ; 1.196826841204E-50 ; 1.486719514734E-56 |
| Normalcdf | 20 to 1E99 ; −1E99 to −21 | 2.753624118606E-89 ; 3.279278018979E-98 |
| Normalcdf | 1 to 1 ; 50 to 60 ; 0 to 9E98 | 0 ; 0* ; 0.5 |
| Normalcdf | mu 5E98, sigma 9E99: −1E99 to 1E99 ; −9E99 to 9E99 ; 1E99 to 9E99 ; −9E99 to −1E99 ; −1E99 to 5E98 | 1 ; 1 ; 0 ; 0 ; 0.5 |
| invNormal | area 1E-99 ; 0.001 ; 0.9999999999999 | −21.16517934394 ; −3.090232306168 ; 7.348796102801 |
| invNormal | area 0.4999999999999 ; 0.5000000000001 | −2.506628274631E-13 ; 2.506628274631E-13 |
| invNormal | area 0.025, mu 1.95996398454 ; area 0.1, sigma 1E-20 | −5.423552459443E-14 ; −1.281551565545E-20 |
| invNormal | area 0.5, mu 7, sigma 3 ; area 0 and 1, mu 100, sigma 15 | 7 ; −1E99 and 1E99 |
| Binomialpdf | n 1000, p 0.5, x 200 ; n 50, p 0.5, x 25 | 6.17555054274E-86 ; 0.1122751726592 |
| Binomialpdf | n 10000, p 0.5, x 5000, 4000, 3500, 10000 | 0.007978646139382, 2.906489316175E-90, 0*, 0* |
| Binomialpdf | n 10000, p 0.0001, x 0, 1, 20 | 0.3678610464329, 0.3678978362166, 1.48652033145E-19 |
| Binomialpdf | n 4, p 0.5, x 5, 9E99 ; n 4, p 0, x 0, 1, 4, 5 ; n 4, p 1, x 0, 3, 4, 5 ; n 0, p 0 and 1, x 0, 1 | 0, 0 ; 1, 0, 0, 0 ; 0, 0, 1, 0 ; 1, 0 |
| Binomialcdf | n 1000, p 0.5, x 200 ; n 10000, p 0.9999, x 9970 | 8.224993677887E-86 ; 1.375940778208E-33 |
| Binomialcdf | n 10000, p 0.5, x 5000, 4000, 3500, 10000 | 0.5039893230697, 8.702158206134E-90, 0*, 1 |
| Binomialcdf | n 4, p 0.5, x 5, 9E99 ; n 4, p 0, x 0, 1, 4, 5 ; n 4, p 1, x 0, 3, 4, 5 ; n 0, p 0.5, x 0, 1 | 1, 1 ; 1, 1, 1, 1 ; 0, 0, 1, 1 ; 1, 1 |
| Poissonpdf | mu 300, x 100 ; mu 10000, x 10000, 8000 | 2.843002530679E-41 ; 0.003989389558963, 2.190285894855E-96 |
| Poissonpdf | mu 1E-99, x 0, 1, 2 ; mu 225, x 0 ; mu 231, x 0 | 1, 1E-99, 0* ; 1.921947727824E-98 ; 0* |
| Poissoncdf | mu 300, x 100, 300 ; mu 10000, x 10000, 8000 | 4.254024040891E-41, 0.5153487572629 ; 0.502659581219, 1.092967817875E-95 |
| Poissoncdf | mu 5000, x 4000 ; mu 1000000 and 9E99, x 10000 | 6.96136428511E-49 ; 0* |

## Keys of story 4

| Key | Function |
|---|---|
| table | the menu FUNCTION TABLE (p. 49) |

## Function table (p. 11, 30, 40, 49 to 52, 64)

- table shows the menu FUNCTION TABLE with `1:Add/Edit Func`, `2:f(`, and `3:g(` (p. 49, 51).
- 1 opens the page `f(x)=` with the text that is there; enter goes on to the page `g(x)=`, and enter there to TABLE SETUP (p. 50, 51). ▼ goes on too (p. 40). Each page has ↑ and ↓ at the right.
- clear empties the text of a page and stays on it, also if it was empty before (p. 50: enter clear enter with an empty g(x)).
- The functions stand in the large characters of an entry, in MathPrint if it is set. A long one is cut off with ▸ (p. 40).
- TABLE SETUP has Start=, Step=, a row with Auto and `x = ?`, and CALC. At first it has 0, 1, and Auto (p. 50). It keeps what was set until the next change (p. 51: Auto must be chosen again after `x = ?`). A typed number replaces the text of a field (p. 51). ◀ ▶ choose in the third row, and enter sets and goes on (p. 51, 52).
- Start is the first x of the table, Step the distance to the next one; it can be negative (p. 50). Auto calculates the rows from them. With `x = ?` (Ask-x) the user types each x; the table then has at most three rows, whose x can be typed over (p. 50).
- enter on CALC shows the table: x, f(x), and g(x) as the heads of three columns, three rows, and below a line for the highlighted cell, `x=15`. A function without a text has no column (p. 50 to 52).
- With `x = ?`, enter behind a typed x calculates its row and goes to the next one; behind the third x it stays there (p. 51).
- ◂▸≈ on a value of the table changes its form (p. 49). clear goes back to TABLE SETUP (p. 50), 2nd [quit] to the home screen (p. 11, 51).
- 2 and 3 of the menu type `f(` and `g(` into an entry, for example `f(8)` (p. 49, 51).
- The table shows real numbers and works only in DEC; complex functions are evaluated only on the home screen (p. 50). This is the matter of the stories 5 and 24.
- RegEQ→ stores the equation of a regression into f(x) or g(x) (p. 30, 40).

| Message | Condition (p. 64) |
|---|---|
| Invalid / function | A function is evaluated that has no text |
| Memory limit / reached | Two functions refer to each other, or a calculation is very long |

### Measures of the function table (measured from the pictures of p. 40 and 50 to 52)

Dots of the 192 × 72 of the display, the first one 0.

- The pages of the functions use the grid of an entry: `f(x)=` takes the first five of the 16 places. ↑ and ↓ stand at the columns 185 to 190, ↑ from row 9 on, ↓ down to row 70. A long text has 13 places and then ▸ at the column 168; the place under ↑ stays empty.
- TABLE SETUP uses the characters of the data editor. The title is inverted at the columns 0 to 88 in the rows 8 to 19. The rows of Start=, Step=, and Auto begin at 21, 34, and 47. Auto is inverted at the columns 0 to 34, `x = ?` at 65 to 98, both in the rows 47 to 58. CALC is inverted at the columns 160 to 191 in the rows 60 to 71. ↑ stands at the right of the title; there is no ↓.
- The table has the lines of the data editor: upright ones at the columns 63 and 128, the one across in row 58. The heads begin at row 8, x at the column 25, f(x) at 80, and g(x) at 141. The three rows begin at 20, 32, and 44. A highlighted x is inverted at the columns 0 to 59. The status line has no marks L1 to L3.

## Examples of the guidebook for story 4

Default settings, no functions. "Setup" stands for TABLE SETUP.

| Keys | Screen | Page |
|---|---|---|
| table 1 clear x ( 36 − x ) | f(x)=x(36-x), the cursor behind it | 50 |
| then enter clear enter | Setup; Start=0; Step=1; [Auto] x = ?; CALC | 50 |
| then 15 ▼ 3 ▼ ▼ | Setup; Start=15; Step=3; [Auto] x = ?; on CALC | 50 |
| then enter | x, f(x): ›15, 315; 18, 324; 21, 315; x=15 | 50 |
| table 1 clear 3600 − 450 x | f(x)=3600-450x | 51 |
| then enter clear enter 0 ▼ 1 ▼ ▶ enter | Setup; Start=0; Step=1; Auto [x = ?]; on CALC | 51 |
| then enter 2 enter 7 enter 8 enter | x, f(x): 2, 2700; 7, 450; ›8, 0; x=8 | 51 |
| then 2nd [quit] table | FUNCTION TABLE; 1:Add/Edit Func; 2:f(; 3:g( | 51 |
| then 2 8 ) enter | f(8), result 0 | 51 |
| then table 1 clear (−) 2 x + 5 | f(x)=-2x+5 | 51 |
| then enter clear x − 4 | g(x)=x-4 | 51 |
| then enter 2 enter 1 enter ◀ enter | Setup; Start=2; Step=1; [Auto] x = ?; on CALC | 52 |
| then enter ▼ | x, f(x), g(x): 2, 1, -2; ›3, -1, -1; 4, -3, 0; x=3 | 52 |
| ExpReg of p. 40 with RegEQ→ f(x), enter on CALC; table 1 | f(x)=9.8752598▸ | 40 |
| then enter ▼ 0 enter 1 enter | Setup; Start=0; Step=1; [Auto] x = ?, not on CALC | 40 |
| then enter enter | x, f(x): ›0, 9.87526; 1, 14.81122; 2, 22.21432; x=0 | 40 |

- p. 51 prints one enter more behind `x = ?` than its picture shows: it presses CALC. The picture of the menu there shows 2 chosen, although no ▼ is printed; the menu opens on 1, as all others.
- The values 2 and 7 on p. 51 are read from the picture; the text only says that estimates are typed.

## Own choices of story 4

What no source shows, story 4 chose as follows. A test that relies on one names it as `Own choice`.

- **Menu:** it works as RECALL VAR: ▲ and ▼ stop at its ends, a number takes its item at once, clear goes back, 2nd [quit] goes to the home screen. It opens on 1 from the home screen and from the history.
- **Where f( and g( can be typed:** also in a cell and a formula of the data editor, in a field of OPS and DISTR, in the functions, in Start and Step, and in an x of the table. 1:Add/Edit Func leaves the data editor as mode does, but does nothing on a page of OPS or DISTR. The unfinished entry of the home screen waits.
- **Pages of the functions:** a page opens with the cursor at the start of its text, which can be changed as an entry; a function keeps its text as typed when the page is left with enter, ▲, ▼, 2nd [quit], or the menu. ▲ and ▼ first move inside a template; ▲ on f(x) does nothing. clear never leaves the page. In CLASSIC the keys type the symbols of Classic; a text keeps the form in which it was typed. An operator at the start puts `ans` before it, as in an entry. mode, data, and 2nd [stat-reg/distr] do nothing on these pages, in TABLE SETUP, and in the table.
- **TABLE SETUP:** it opens on Start. The fields work as those of SEQUENCE FILL, in the symbols of Classic. A line under Auto or `x = ?` shows the chosen place, as in the statistics. ▲ on Start goes back to g(x). clear empties a field; on an empty field, in the third row, and on CALC it goes to the home screen. The page keeps its texts and its choice until a reset.
- **x of a function:** x is the number in the parentheses or in the table; the variable x keeps its value. The other variables, `ans`, rand, and the angle unit count as they are at that moment.
- **Value of f( and g(:** as if the text stood there in parentheses, with x in it: exact values stay exact, and a decimal number in the text makes the result decimal. f( takes one argument, otherwise Argument is shown. f(f(2)) and f(g(2)) can be typed, and f(x) can use g(. → and a conversion in a function give Syntax.
- **Order of the errors at CALC:** Invalid function, if both functions are empty; Syntax in f(x), in g(x), and, with Auto, in Start and Step; Invalid function, if one uses an empty function; Memory limit, if they use themselves or each other in a circle; with Auto, the other errors of Start and Step, and `Step size must not be 0.` clear goes back to TABLE SETUP. In an entry, the same messages apply when f( is evaluated. A calculation that is too long gives Break, as in story 14.
- **A value that cannot be calculated:** its cell and its line show `Error`; the others stay, for example 1÷x at 0.
- **Table with Auto:** x is Start + k × Step by the rules of + and ×. ▲ and ▼ highlight a row and move on beyond the three rows without an end, also above Start; where x leaves the range of the calculator, they do nothing. Digits and other keys do nothing.
- **Table with `x = ?`:** it always opens with three empty rows, on the first one. The line below works as that of a cell of the data editor: ▼, ▲, and enter take an x over, enter opens it, delete removes the row's x and values. An x that cannot be calculated shows its error, and clear goes back to the line. clear empties the line first; on an empty line or a highlighted cell it goes back to TABLE SETUP.
- **Columns:** ◀ and ▶ go to the values of the row; the line below then shows `f(x)=315` with up to 10 digits. Nothing can be typed there. If only g(x) has a text, it stands in the second column. A cell shows its value as one of the data editor. ◂▸≈ changes one value or x; a row keeps its values and forms while the table is open.
- **RegEQ→:** the equation is stored when StatVars appears, and replaces the text of the function; if the regression fails, the function stays. It is typed with its coefficients of 13 digits, in the form of the set mode: `a*b^x`, `a*x^b`, `a*e^(b*x)`, `a+b*ln(x)`, `a/x+b`, `a*x+b`, `a*x`, and the polynomials with x² and x³. A negative coefficient behind + gives −; 0 and 1 are written too.
- **History:** the table changes neither `ans` nor the history. 2nd [reset] 2 clears both functions and sets TABLE SETUP to 0, 1, and Auto.
- **Text form:** `<f(x)=x(36-x) ↑↓>`, `<TABLE SETUP ↑; ›Start=15; Step=3; [Auto] x = ?; CALC>`, and for the table its heads, its three rows with `|` between the columns, and the line below: `<x|f(x)|; ›15|315|; 18|324|; 21|315|; x=15>`.

## Keys of story 21

| Key | Function |
|---|---|
| 2nd [set op] | the page `op=` for the stored operation (p. 44) |
| 2nd [op] | applies the stored operation (p. 44) |

## Stored operation (p. 11, 44, 45, 64, 65)

- 2nd [set op] opens the page `op=`. The user types any combination of numbers, operators, and values, and enter stores it (p. 44).
- While the page is empty, two lines at its bottom say `Enter operation.` and `Set op:[enter]`. ↓ stands at the right of the last line, also behind a text; there is no ↑ (p. 44, 45).
- An operator at the start of the page gets no `ans` before it: `op=*2+3`, `op=²`, `op=+35` (p. 44, 45).
- A stored operation is there again when the page opens; clear removes it (p. 44, 45).
- enter shows `Operation set!`, `[2nd][op] pastes`, and `to Home Screen.` Any key goes on (p. 65), and the key works at once: the 4 of `4 2nd [op]` directly after enter is in the entry (p. 44).
- 2nd [op] applies the operation to the entry, or on an empty line to the last result, and evaluates it without enter (p. 44). The last result stands in the line as its number, not as `ans`: `11*2+3` (p. 44).
- The counter `n=1` stands before the result. It goes up by one if 2nd [op] follows directly on a result of 2nd [op], and starts again at 1 with a typed entry: `20²` has `n=1` after `5²` (p. 44, 45).
- Four such lines fill the screen; no empty line for the entry stands below them (p. 45).
- 2nd [reset] 2 clears the stored operation (p. 11).

| Message | Condition |
|---|---|
| [2nd][set op]: / Operation / is not defined. | 2nd [op] is pressed and no operation is stored (p. 64, 65) |

### Measures of the stored operation (measured from the pictures of p. 44 and 45)

Dots of the 192 × 72 of the display, the first one 0.

- The page uses the grid of an entry: `op=` takes the first three of the 16 places of the first line. `Enter operation.` stands in the third line and `Set op:[enter]` in the fourth, both from the first place on. ↓ stands at the columns 185 to 190 down to row 70, as on the pages of the functions.
- `Operation set!` is centred in the first line. The two other lines are centred too and begin at the rows 32 and 48, so half a line stays free above them. They use the characters of an entry.
- The counter uses the characters of the data editor, 8 dots wide. One place of 12 dots stays free between it and the result: with a result of two digits, `n=1` takes the columns 132 to 155. Its characters end in the same row as those of the result.

## Examples of the guidebook for story 21

Default settings, no stored operation, an empty history. `n=1 11` stands for the counter and the result.

| Keys | Screen | Page |
|---|---|---|
| 2nd [set op] | op=; Enter operation.; Set op:[enter] ↓ | 44 |
| then × 2 + 3 | op=*2+3 ↓ | 44 |
| then enter | Operation set!; [2nd][op] pastes; to Home Screen. | 44 |
| then 4 2nd [op] | 4*2+3, n=1 11 | 44 |
| then 2nd [op] | below it 11*2+3, n=2 25 | 44 |
| then 2nd [op] | below it 25*2+3, n=3 53 | 45 |
| then clear 2nd [set op] clear x² | op=² ↓ | 45 |
| then enter 5 2nd [op] 20 2nd [op] | 5², n=1 25; 20², n=1 400 | 45 |
| then 2nd [set op] clear + 35 | op=+35, the cursor behind it ↓ | 45 |
| then enter 0 2nd [op] 2nd [op] 2nd [op] 2nd [op] | 0+35, n=1 35; 35+35, n=2 70; 70+35, n=3 105; 105+35, n=4 140 | 45 |
| then 2nd [op] 2nd [op] 2nd [op] 2nd [op] | 140+35, n=5 175; 175+35, n=6 210; 210+35, n=7 245; 245+35, n=8 280 | 45 |

- On p. 45, enter is printed behind x² and behind + 35, although the pictures beside them show the page before enter.

## Own choices of story 21

What no source shows, story 21 chose as follows. A test that relies on one names it as `Own choice`.

- **Where the keys work:** on the home screen and in the history, which they leave. In the data editor, on the pages, in the table, and in menus, both do nothing. The unfinished entry of the home screen waits while the page `op=` is open.
- **Page:** it opens with the cursor at the start of the text, as the pages of the functions, and edits as an entry. No key puts `ans` first there, also not x□, 1/x, !, and sto→. In CLASSIC the keys type the symbols of Classic; the text keeps the form in which it was typed. ▼ works as enter, but first moves inside a template. clear empties the page and never leaves it. The menus math, RANDOM, FUNCTION TABLE with `f(` and `g(`, and RECALL VAR type into it; 1:Add/Edit Func, mode, data, and 2nd [stat-reg/distr] do nothing. A text that is wider than the line is shown as on the pages of the functions.
- **Storing:** only enter and ▼ store. 2nd [quit] goes to the home screen and keeps the operation of before. enter on the empty page removes the operation and goes to the home screen without a message.
- **No check:** the page takes every text. A wrong one gives its error when it is applied, for example Syntax for `*2+`.
- **Operation set!:** enter, clear, and 2nd [quit] only close it; every other key works as on the home screen, also 2nd and ▲.
- **Applying to an entry:** the text comes behind the end of the whole entry, wherever the cursor stands, and without parentheses: 4 + 5 2nd [op] with `*2+3` gives 4+5*2+3 = 17. Two numbers beside each other become one: 4 2nd [op] with `2` evaluates 42.
- **Applying to the last result:** the line shows the result as it was shown, but the calculation uses the full value of `ans`: after 2÷3 with 0.666666667, `*3` gives 2. Before the first result, it is 0. A negative result gets the sign of an entry. The result gets parentheses only where the text behind it would change its value: (-5)², (1+√2)*2, and (11)2 for a text that starts with a digit or the point.
- **Same as enter:** the line goes into the history and sets `ans` as an evaluated entry does. The text can hold `ans`, rand, variables, `→` and a conversion at its end, and `f(`; → stores each time. Templates come in one line if CLASSIC is set.
- **Counter:** it goes up only if the line is empty and the newest line of the history came from 2nd [op]. So enter, ◂▸≈, and a newly stored operation start it again at 1; clear, the cursor keys, menus, and a change of the mode do not. A line in the history keeps its counter. It has no upper end.
- **Room:** counter, free place, and result count together as the result for the section Room for a result; without two free places behind the entry, they stand in the next line. If they are wider than a line, the counter is not shown, but counts on.
- **Empty line:** directly after 2nd [op], no empty line and no cursor are shown, whatever the number of lines; the next key that changes the entry shows them again. After clear has cleared the screen, the empty line is there.
- **History:** the mark covers the entry or the result, not the counter. A pasted entry has no counter and holds the shown digits of the last result; so does enter on the empty line, which evaluates the line again.
- **Errors:** after an error, clear shows the whole entry with the text of the operation, and with `ans` in the place of the last result. If this entry is then evaluated with enter, it gets no counter. A line that gets too long shows Expression is too long; after it and after `is not defined.`, clear shows the entry as it was.
- **Text form:** `<op=*2+3 ↓>`, `<op=; ; Enter operation.; Set op:[enter] ↓>`, `<Operation set!; [2nd][op] pastes; to Home Screen.>`, and for a line with its counter `[4*2+3|n=1 11]`.

The build added:

- **Parentheses around the last result:** a sum gets them before everything except +, −, →, and a conversion; a product and a negative result before x², x□, and !, a product also before x⁻¹, nCr, and nPr. Before % and a unit sign, a product and a negative result need none, because the value is the same: -5%. The fractions `1⁄2` and the powers `2^3` of Classic follow the order of operations in the same way: (1⁄2)². In CLASSIC, a fraction also gets the parentheses of the section From MathPrint into one line.
- **After i:** `ans` keeps its value (story 2), and the line shows this value and not i: 5+1.
- **CLASSIC:** the whole line comes into one line, so that a power finds its base: x□ 2 ▶ x² as the operation gives (3^2)² behind 3. If the entry still holds a template from MATHPRINT, it comes into one line too.
- **Mixed numbers:** one in the operation gets the parentheses that enter adds; the last result keeps its form without them.
- **Too long:** both lines count, the one with `ans` and the one with the shown digits. This is checked before anything is evaluated. An entry with more than 50 open parentheses stays as it was too.
- **Counter:** storing the same text again also starts it at 1. After an error of 2nd [op] on an empty line, two times clear and 2nd [op] go on counting, because the history has no new line; but a newly stored operation starts at 1 with its first result, also if an error came before it. Beside a fraction, the counter stands in the row of a number.
- **Empty line:** if ▲ marks a result, the empty line is there again, and the screen moves up by it. A removed operation or a visit to a menu does not bring it back.
- **Error message:** `is not defined.` ends insert and puts the cursor at the end of the entry, as every error does.
- **Characters:** [ and ] are drawn in our own font.

## Keys of story 22

| Key | Function |
|---|---|
| 2nd [constants] | menu with the tabs NAMES and UNITS (p. 55) |
| 2nd [convert] | menu CONVERSIONS (p. 56) |

## Constants (p. 55, 56, 63)

- 2nd [constants] shows a menu with the tabs NAMES and UNITS, NAMES open. ◀ and ▶ change the tab, ▲ and ▼ go through the list. Both tabs hold the same 20 constants in the same order: NAMES shows the sign and a short name, UNITS the sign and the unit (p. 55).
- The first three items are `1:c Speed Light`, `2:g GravityAccel`, `3↓h Planck Const`, with the units `m/s`, `m/s²`, `J s` (p. 55).
- A constant is shown rounded, but calculated with the value of the table (p. 55).
- If an entry gets too long by a constant, Expression is too long is shown (p. 63).

The columns Sign and Value come from p. 55 and 56. The names and units of the first three are those of the picture; all others are an own choice. Result is what enter shows for the constant alone.

| Item | Sign | NAMES | UNITS | Value | Result |
|---|---|---|---|---|---|
| 1 | c | Speed Light | m/s | 299792458 | 299792458 |
| 2 | g | GravityAccel | m/s² | 9.80665 | 9.80665 |
| 3 | h | Planck Const | J s | 6.626070040E-34 | 6.62607004E-34 |
| 4 | NA | Avogadro Num | 1/mol | 6.022140857E23 | 6.022140857E23 |
| 5 | R | Gas Constant | J/(mol K) | 8.3144598 | 8.3144598 |
| 6 | me | ElectronMass | kg | 9.10938356E-31 | 9.10938356E-31 |
| 7 | mp | Proton Mass | kg | 1.672621898E-27 | 1.672621898E-27 |
| 8 | mn | Neutron Mass | kg | 1.674927471E-27 | 1.674927471E-27 |
| 9 | mµ | Muon Mass | kg | 1.883531594E-28 | 1.883531594E-28 |
| | G | Gravitation | m³/(kg s²) | 6.67408E-11 | 6.67408E-11 |
| | F | Faraday | C/mol | 96485.33289 | 96485.33289 |
| | a0 | Bohr Radius | m | 5.2917721067E-11 | 5.291772107E-11 |
| | re | Electron Rad | m | 2.8179403227E-15 | 2.817940323E-15 |
| | k | Boltzmann | J/K | 1.38064852E-23 | 1.38064852E-23 |
| | e | Elem Charge | C | 1.6021766208E-19 | 1.602176621E-19 |
| | u | Atomic Mass | kg | 1.66053904E-27 | 1.66053904E-27 |
| | atm | Atmosphere | Pa | 101325 | 101325 |
| | ε0 | Permittivity | F/m | 8.85418781762E-12 | 8.854187818E-12 |
| | µ0 | Permeability | N/A² | 1.256637061436E-6 | 0.000001257 |
| | Cc | Coulomb | m/F | 8.987551787368E9 | 8987551787 |

## Conversions of units (p. 10, 56 to 59)

- 2nd [convert] shows the menu CONVERSIONS. The numbers 1 to 5, or ▲ and ▼ with enter, open one of five pages (p. 56): 2 opens Temperature, ▼ ▼ enter Speed, Length, and ▼ ▼ ▼ ▼ enter Power, Energy (p. 58, 59). So Pressure is 4, although p. 58 lists it last.
- A page has its title inverted and its conversions in two columns, on each row a pair of both directions. ◀, ▶, ▲, and ▼ choose, and enter puts the conversion behind the entry; a second enter evaluates it (p. 58, 59). ↑ stands at the right of the title.
- A conversion stands at the end of the entry and converts the value of the whole entry. It can be stored into a variable (p. 10, 56): →v follows it.
- A free place stands before the units: `(⁻22) °F▸°C` (p. 58, 59). The guidebook asks for parentheses around negative numbers and expressions (p. 58).
- The result is a decimal number: 60 km/h gives `16.66666667`, not 50 over 3 (p. 59).
- The screen writes `km/h` (p. 58, 59), where the table of p. 57 has km/hr.

| Page | Pairs, each in both directions |
|---|---|
| 1:English-Metric | in cm; ft m; yd m; mile km; acre m²; gal US L; gal UK L; oz gm; lb kg |
| 2:Temperature | °F °C; °C K |
| 3:Speed, Length | km/h m/s; LitYr m; pc m; Ang m |
| 4:Pressure | atm Pa; mmHg Pa |
| 5:Power, Energy | J kWh; J cal; hp kW |

### Values of the conversions

The guidebook names no factor. They come from NIST SP 811, Appendix B, with all digits of the definitions behind its rounded values. Four are an own choice among several: cal is that of the International Table and not the thermochemical one of 4.184 J; hp is the mechanical one of 550 ft·lbf/s; mmHg is the conventional one; and acre is 4840 square yards of the yard above, 4046.8564224 m², where NIST names that of the older survey foot, 4046.873 m². The results are an own calculation, rounded to 13 digits.

| Unit | Value | 1 forward | 1 back |
|---|---|---|---|
| in ▸ cm | 2.54 | 2.54 | 0.393700787 |
| ft ▸ m | 0.3048 | 0.3048 | 3.280839895 |
| yd ▸ m | 0.9144 | 0.9144 | 1.093613298 |
| mile ▸ km | 1.609344 | 1.609344 | 0.621371192 |
| acre ▸ m² | 4046.8564224 | 4046.856422 | 0.000247105 |
| gal US ▸ L | 3.785411784 | 3.785411784 | 0.264172052 |
| gal UK ▸ L | 4.54609 | 4.54609 | 0.219969248 |
| oz ▸ gm | 28.349523125 | 28.34952313 | 0.035273962 |
| lb ▸ kg | 0.45359237 | 0.45359237 | 2.204622622 |
| km/h ▸ m/s | 1/3.6 | 0.277777778 | 3.6 |
| LitYr ▸ m | 9460730472580800 | 9.460730473E15 | 1.057000834E-16 |
| pc ▸ m | 648000/π × 149597870700 | 3.085677581E16 | 3.240779289E-17 |
| Ang ▸ m | 1E-10 | 1E-10 | 1E10 |
| atm ▸ Pa | 101325 | 101325 | 0.000009869 |
| mmHg ▸ Pa | 133.322387415 | 133.3223874 | 0.007500616 |
| J ▸ kWh | 1/3600000 | 0.000000278 | 3600000 |
| J ▸ cal | 1/4.1868 | 0.238845897 | 4.1868 |
| hp ▸ kW | 0.45359237 × 9.80665 × 0.3048 × 0.55 | 0.745699872 | 1.34102209 |

| Temperature | Formula | 100 gives |
|---|---|---|
| °F ▸ °C | (x − 32) × 5/9 | 37.77777778 |
| °C ▸ °F | x × 9/5 + 32 | 212 |
| °C ▸ K | x + 273.15 | 373.15 |
| K ▸ °C | x − 273.15 | -173.15 |

### Measures of the constants and conversions (measured from the pictures of p. 55, 58, and 59)

Dots of the 192 × 72 of the display, the first one 0.

- The menu of the constants uses the grid of the menu math. The sign of a constant stands behind the number in the characters of the data editor, 8 dots wide, from the column 24 on; its characters end in the row of the others. Three of them fill the two places up to the column 48, where the name or the unit begins in the characters of an entry. So a name has at most 12 characters.
- A page of the conversions uses the characters of the data editor. Its title is inverted from the column 0, in the rows 8 to 19. The rows of the conversions begin at 20, 32, 44, and 56, 12 dots each.
- The left column begins at the dot 9, the right one at 119; the highlight begins one place before the text and ends one behind it. `K▸°C` stands one place further right, at 128. ↑ stands at the right of the title, at the columns 185 to 190.
- In an entry, the units and ▸ use the characters of the entry, one place each.

## Examples of the guidebook for story 22

Default settings, an empty history.

| Keys | Screen | Page |
|---|---|---|
| 2nd [constants] | [NAMES] UNITS; 1:c Speed Light; 2:g GravityAccel; 3↓h Planck Const | 55 |
| then ▶ | NAMES [UNITS]; 1:c m/s; 2:g m/s²; 3↓h J s | 55 |
| ( (−) 22 ) 2nd [convert] 2 | Temperature ↑; ›°F▸°C, °C▸°F; °C▸K, K▸°C | 58 |
| then enter enter | (⁻22) °F▸°C with -30, in one line | 58 |
| clear ( 60 ) 2nd [convert] ▼ ▼ enter | Speed, Length ↑; ›km/h▸m/s, m/s▸km/h; LitYr▸m, m▸LitYr; pc▸m, m▸pc; Ang▸m, m▸Ang | 58 |
| then enter enter | (60) km/h▸m/s, 16.66666667 in the next line | 59 |
| clear ( 200 ) 2nd [convert] ▼ ▼ ▼ ▼ enter ▶ | Power, Energy ↑; J▸kWh, ›kWh▸J; J▸cal, cal▸J; hp▸kW, kW▸hp | 59 |
| then enter enter | (200) kWh▸J, 720000000 in the next line | 59 |

## Own choices of story 22

What no source shows, story 22 chose as follows. A test that relies on one names it as `Own choice`.

- **Constant in an entry:** the menu puts the sign of the constant into the entry, not its number. It stands there in the small characters of the menu, so that c, e, and a0 differ from the variables c and a and from e of the key π e i. It is a value of one symbol, as a variable is: 2c is 2·c, n/d and 2nd [ⁿ√] take it, delete removes it whole, and `ans` is not put before it.
- **Value of a constant:** it counts as a decimal number with all its digits, also c and atm. So a result with a constant is never a fraction or a root.
- **Menu of the constants:** it works as the menu math: a number from 1 to 9 types its constant at once, the items from the tenth on have no number, ▲ on the first and ▼ on the last item do nothing, a change of the tab goes to the first item, clear and 2nd [quit] go back to the entry as it was. Choosing in UNITS types the same constant.
- **Where the menus open:** wherever the menu math opens, and what they type goes to the same place, also on the pages of f(x), g(x), and `op=`.
- **Menu CONVERSIONS:** it works as RECALL VAR; a number opens its page at once. It opens on 1.
- **Pages of the conversions:** a page opens on its first conversion. The cursor stops at the edges, but ▲ in the first row goes back to CONVERSIONS on the item of the page. English-Metric has nine rows and shows four; ↓ at the right of the last row says that more follow, and the rows move by one. ▲ and ▼ keep the column. clear and 2nd [quit] go back to the entry as it was; digits and all other keys do nothing.
- **Conversion in an entry:** it is one symbol with its free place and types at the cursor. On an empty line, `ans` is put before it, but not on the page `op=`.
- **Value:** the whole entry is converted, with or without parentheses, as p. 10 and 56 say: ⁻22 °F▸°C gives -30 too, and 1+1 in▸cm gives 5.08. The factor works on all digits of the value, and the result is rounded once to 13. It is always a decimal number, also for a fraction or a root. No value is refused: a temperature can lie below the absolute zero.
- **`ans` and →v:** both get the converted value.
- **Place:** only one conversion may stand at the end, just before →v if there is one; this counts ▸f◂▸d, ◂▸, ▸DMS, ▸n/d◂▸Un/d, and ▸Pfactor too. Elsewhere it gives Syntax, as in the texts of f(x) and g(x).
- **Lists:** in a cell, a formula, and a field, a conversion works where ▸f◂▸d works, and converts there each value: L1 °C▸°F as a formula converts the list.
- **Text form:** a constant as its sign, `2c`; a conversion with its free place, `5 in▸cm`. The menus as those of the data editor, the pages with a comma between the columns and `›` before the chosen one: `<Temperature ↑; ›°F▸°C, °C▸°F; °C▸K, K▸°C>`.

The build added:

- **Insert:** it stays on in both menus, as in the menu math. Without it, a constant and a conversion take the place of the character under the cursor, as every symbol does.
- **Full entry:** only a constant shows Expression is too long. A conversion that has no room is refused with the chequered cursor, as every other key. A constant that takes the place of a character needs no room.
- **Small fields:** in a numerator, a denominator, an exponent, and in the edit line of the lists and pages, which have small characters anyway, a constant has the characters of its line and looks like the variable. Its value stays its own.
- **Highlight:** in the column at the right, it ends before the place of ↑ and ↓, so that `L▸gal US` and `L▸gal UK` do not cover ↓.
- **▲ back to CONVERSIONS:** the shown items move only if the item of the page is not one of them. The page then opens on its first conversion again.
- **Unit signs of angles:** the conversion takes the angle in the set unit with its 13 digits.
- **Earlier cases:** two cases of the stories 1 and 3 took 2nd 8 as a key that does nothing yet; they press 2nd 9 now.
- **Characters:** µ and ε are drawn in our own font.

## Keys of story 23

| Key | Function |
|---|---|
| 2nd [expr-eval] | the page `Expr=` for the evaluation of an expression (p. 54) |

## Expression evaluation (p. 54, 55)

- 2nd [expr-eval] opens the page `Expr=`, where the user types an expression with numbers, functions, and variables (p. 54).
- While the page is empty, the third line says `Enter Expression`. ↓ stands at the right of the last line (p. 54).
- If the home screen holds an entry, 2nd [expr-eval] puts it into `Expr=`. If the cursor is in the history, it puts the marked expression there (p. 54).
- Without both, the page shows the expression of the last time: `Expr=2x+z` again (p. 55).
- enter asks for each of the variables x, y, z, t, a, b, c, and d that the expression uses, one after the other: `x=`, then `z=` for 2x+z. The question shows the stored value of the variable; clear empties it, and the user types a new one or keeps it. ↑ stands at the right of the first line and ↓ at the right of the last (p. 54, 55).
- A value is typed as an entry, with templates and functions: `x=1/4` as a stacked fraction, `z=√27` (p. 54).
- The calculator stores each value in its variable (p. 54).
- enter on the last question shows the expression and its result on the home screen, in the form of an entry: `2x+z` with 1+6√3 over 2 (p. 55).
- The small ▸ at the right of the status line in the pictures of p. 54 and 55 is that of a multi-tap of x and of π e i (section Keys of story 10).

### Measures of the expression evaluation (measured from the pictures of p. 54 and 55)

Dots of the 192 × 72 of the display, the first one 0.

- The page uses the grid of an entry: `Expr=` takes the first five of the 16 places of the first line. `Enter Expression` fills the 16 places of the third line. ↓ stands at the columns 185 to 190 down to row 70, as on the page `op=`.
- A question uses the grid of an entry: `x=` takes the first two places of the first line, and the value follows in the characters of an entry. ↑ stands at the top of the first text line in the columns of ↓, and ↓ as on the page.

## Examples of the guidebook for story 23

Default settings, an empty history, all variables 0.

| Keys | Screen | Page |
|---|---|---|
| 2nd [expr-eval] clear | Expr=; ; Enter Expression ↓ | 54 |
| then 2 x + x x x | Expr=2x+z ↓ | 54 |
| then enter clear n/d 1 ▼ 4 | x=1/4 as a stacked fraction ↑ ↓ | 54 |
| then enter clear 2nd [√] 27 | z=√27, the cursor at the end of the root ↑ ↓ | 54 |
| then enter | 2x+z with 1+6√3 over 2 | 55 |
| then 2nd [expr-eval] | Expr=2x+z ↓ | 55 |
| then enter clear 2nd [√] 40 | x=√40 ↑ ↓ | 55 |

- The rest of the example of p. 55 types `z=√45i` and gives 4√10+3√5i. It needs complex numbers and is a case of story 5.

## Own choices of story 23

What no source shows, story 23 chose as follows. A test that relies on one names it as `Own choice`.

- **Where the key works:** on the home screen and in the history, which it leaves. In the data editor, on the pages, in the table, and in menus, it does nothing.
- **Taking the entry:** the unfinished entry moves into `Expr=`, and the home line is empty after the result. 2nd [quit] on the page or on a question gives it back. A marked result comes in with its shown digits, as enter pastes it.
- **Page:** it opens with the cursor at the end of the text and edits as an entry, as the page `op=` does: no key puts `ans` first, and the menus that type into `op=` type into it. clear empties the page and never leaves it. ▼ works as enter, but first moves inside a template.
- **Order of the questions:** that of the variables in RECALL VAR, x, y, z, t, a, b, c, d, each once, whatever their place and number in the expression. An expression without variables gives its result at once.
- **Question:** it edits as an entry and opens with the stored value in its exact form, the cursor at its end. enter and ▼ store and go on; ▲ goes back to the question before, and from the first to the page. Only a confirmed value is stored. enter on an empty question gives Syntax.
- **Value:** it is evaluated when it is confirmed, with the values stored at that moment, and stored as sto→ stores it, also exact. A value with → or a conversion, and until story 5 a value with i, give Syntax.
- **Errors:** an error in a value shows its message; clear goes back to its question as it was. An error of the expression comes after the last question; clear then shows the expression as the entry of the home screen, as after enter. The values confirmed before stay stored.
- **Same as enter:** the expression and its result go into the history and set `ans`, as an evaluated entry does. → gives Syntax, because the page stores only the asked values; a conversion at the end works.
- **Kept expression:** it stays until a new expression is put there or 2nd [reset] 2 clears it. An empty page that is confirmed with enter does nothing.
- **CLASSIC:** the page and the questions type the symbols of Classic; the result follows the rules of Classic.
- **Text form:** `<Expr=2x+z ↓>`, `<Expr=; ; Enter Expression ↓>`, `<x=1/4 ↑ ↓>`.

The build added:

- **Unchanged value:** enter on a value that the question offered and that was not changed keeps the stored value with all of its digits; 2/3 does not become the shown 0.666666667. After clear or delete on the question, the typed value is stored, also if it has the same digits.
- **Value as an entry:** a value is evaluated as an entry of the home screen, so it can hold `ans`, rand, the names of StatVars, `f(`, and `g(`. → or a conversion anywhere in it gives Syntax before it is evaluated; ▸f◂▸d, ◂▸, ▸DMS, ▸n/d◂▸Un/d, and ▸Pfactor count as conversions.
- **Kept expression:** only enter on a page that is not empty keeps its text. 2nd [quit] on the page keeps the expression of before, as on the page `op=`. ▲ on the first question shows the kept expression.
- **History and entry:** if the history is marked, its line goes into `Expr=`, and an unfinished entry of the home screen waits for 2nd [quit] all the same.
- **Errors:** 2nd [quit] at the error of a value or of → on the page gives the entry back too; clear after → goes back to the page with its text.
- **Sums and products:** an x in a sum or a product counts as a variable of the expression, also where it is the running x, and is asked for.
- **Text form:** a question shows its value in the text form of an entry, so `<x={1/4} ↑ ↓>` replaces the form `<x=1/4 ↑ ↓>` of the Text form above.
- **Earlier cases:** a case of an earlier story took 2nd [expr-eval] as a key that does nothing yet; it presses 2nd [complex] now.

## Keys of story 5

| Key | Function |
|---|---|
| 2nd [complex] | the menu of the complex numbers (p. 59, 60) |
| π e i, three times | i, which now calculates (p. 59) |

## Complex numbers (p. 4, 6, 11, 15, 50, 59 to 61, 64)

- The calculator adds, subtracts, multiplies, and divides complex numbers, and calculates their argument, absolute value, reciprocal, square, cube, and conjugate (p. 59).
- The row Complex of the MODE menu sets the format of complex results: REAL, a+bi, or r∠θ (p. 4, 59). The status line has no sign for it (p. 2, 60).
- Complex results are only shown after complex numbers were typed (p. 59). Under REAL, the examples of p. 60 and 61 show their results as a+bi: 5∠π/2 gives `5i`.
- √ of a negative real number gives Domain (p. 63), and under a+bi and r∠θ its complex root (p. 6).
- i is typed by the multi-tap of π e i (p. 59). The variables hold real or complex numbers (p. 11, 59).
- Fractions may hold complex numbers (p. 15). The parts of a result are exact where they can be: 4√10+3√5i (p. 55), 5∠π/2 (p. 60).
- conj(, real(, and imag( take an argument in either form. conj( gives its result in the set format; real( and imag( give real numbers (p. 59, 60).
- Set DEGREE or RADIAN as needed (p. 60): the angle of ∠, angle(, and ▸r∠θ is in the set unit.
- ▸r∠θ and ▸a+bi stand only at the end of an entry (p. 60) and only on the home screen; elsewhere they are ignored (p. 8).
- The table shows only real numbers in DEC; complex functions are evaluated only on the home screen (p. 50).

| Menu item | Types | Result |
|---|---|---|
| 1:∠ | ∠ between the absolute value and the angle, 5∠π | the complex number of this polar form |
| 2:polar angle | angle( | its argument |
| 3:magnitude | abs(, the template of the bars in MATHPRINT | its absolute value |
| 4:▸r∠θ | ▸r∠θ | the result in polar form |
| 5:▸a+bi | ▸a+bi | the result in Cartesian form |
| 6:conjugate | conj( | its conjugate |
| 7:real | real( | its real part |
| 8:imaginary | imag( | its imaginary part |

| Message | Condition |
|---|---|
| Input / must be Real | an input needs a real number (p. 64) |
| Invalid / data type | the argument of a command or function has the wrong type, as sin(i) or min(i,7), whose arguments must be real (p. 64) |

### Measures of the complex numbers (measured from the pictures of p. 54, 55, 60, and 61)

Dots of the 192 × 72 of the display, the first one 0.

- i, ∠, and θ take one place each in the characters of an entry. ▸r∠θ and ▸a+bi take one place for each character, with no free place before them.
- A result of p. 60 and 61 stands beside its entry when two places stay free, as any result: `5∠π/2` with `5i`; `angle(3+4i)` has its result in the next line.

## Examples of the guidebook for story 5

RADIAN set, an empty history, unless a row names others. Fractions stand stacked.

| Keys | Screen | Page |
|---|---|---|
| 5 2nd [complex] enter π n/d 2 enter | 5∠π/2 with 5i | 60 |
| clear 2nd [complex] ▼ enter 3 + 4 π e i π e i π e i ) enter | angle(3+4i), 0.927295218 in the next line | 60 |
| clear 2nd [complex] 3 ( 3 + 4 π e i π e i π e i ) enter | \|(3+4i)\| with 5 | 60 |
| clear 3 + 4 π e i π e i π e i 2nd [complex] 4 enter | 3+4i▸r∠θ, 5∠0.927295218 in the next line | 61 |
| clear 5 2nd [complex] enter 3 π n/d 2 ▶ 2nd [complex] 5 enter | 5∠3π/2▸a+bi with -5i | 61 |
| clear 2nd [complex] 6 5 − 6 π e i π e i π e i ) enter | conj(5-6i) with 5+6i | 61 |
| clear 2nd [complex] 7 5 − 6 π e i π e i π e i ) enter | real(5-6i) with 5 | 61 |
| DEGREE: the first half of the example of story 23, then enter clear 2nd [√] 40 enter clear 2nd [√] 45 ▶ π e i π e i π e i | z=√45i ↑ ↓ | 55 |
| then enter | 2x+z with 4√10+3√5i | 55 |

## Own choices of story 5

What no source shows, story 5 chose as follows. A test that relies on one names it as `Own choice`.

- **REAL:** a result is shown as a+bi if the entry or a variable it uses holds a complex number, also through ans. A real entry whose result would not be real gives Domain, as before.
- **r∠θ:** only results that are not real take the polar form; a real result stays real, also a negative one: −5 stays −5. The angle lies above −π and up to π, or the same in degrees and gradians.
- **Real result:** a result whose imaginary part is 0 is real and is shown as before, in every format: (1+i)(1−i) gives 2.
- **Operations with complex numbers:** +, −, ×, ÷, x², x⁻¹, a power with the exponent 2 or 3, √ of a negative real number under a+bi and r∠θ, n/d, %, abs, angle(, conj(, real(, imag(, ∠, ▸r∠θ, and ▸a+bi. Any other function or power with a complex argument gives Invalid data type: sin(i), ln(i), e^(i), 2^i, i^4, ⁿ√, !, nCr, round(, min(, sum(, prod(, ▸f◂▸d, ▸DMS, ▸Pfactor, and the conversions of units.
- **∠:** it has the level of × and ÷ and stands between the absolute value and the angle: 2∠π/2 is 2i, and 1+2∠0 is 3. A negative absolute value gives Domain.
- **Exact parts:** each part follows the rules of an exact real result on its own: 4√10+3√5i, 1/2−1/2 i with stacked fractions. If one part cannot be exact, the whole result is decimal. In r∠θ, the angle is a multiple of π only in RADIAN.
- **Form of a+bi:** the imaginary part follows with its sign, and i stands behind it; 1 before i is left out, as in `5+i` and `-i`; a real part 0 is left out, as in `5i`.
- **Digits:** FIX, SCI, and ENG apply to each part, as to a real result; ◂▸≈ turns both parts at once. ◂▸≈ on a result that has no other form shows it again, as for 5 (D18).
- **Wide result:** a result wider than the line breaks before the sign of its imaginary part, or before ∠; both lines stand at the right, the first above the second.
- **Variables and ans:** they keep a complex value with its exact parts. RECALL VAR shows it in the set format, as on the home screen; a value wider than its line is cut with ▸.
- **Input must be Real:** a complex value in a cell or a formula of the data editor, in a field of a page of DISTR, STAT, or TABLE SETUP, or as a value of f or g in the table. The table shows such a value as it shows a value that is not defined (story 4); the other places show the message.
- **Pages of the home screen:** `op=` and `Expr=` take complex numbers, as an entry does. A value of a question of `Expr=` may be complex.
- **Menu:** it works as the menu RANDOM, with the title `COMPLEX` and three items below; ↓ stands at the colon of the last one shown while more follow. A number from 1 to 8 types its item at once. Items 4 and 5 on an empty line put `ans` before them. clear and 2nd [quit] go back to the entry as it was. It opens where the menu math opens.
- **Errors:** (1+i)÷0 gives Division by 0; a part outside the range gives Overflow.
- **Earlier cases:** the cases of earlier stories that gave Syntax for i follow the rules above.
- **Text form:** `3+4i`, `5∠0.927295218`; a stacked part as `{1/2}`. The menu as RANDOM, `<COMPLEX; ›1:∠; 2:polar angle; 3↓magnitude>`.

The build added:

- **Exact parts:** a part may be a fraction also after ÷, as `1÷3+i` gives `{1/3}+i`: each part follows the rules of a fraction on its own, not of the entry. A part with a sign before it stands in parentheses, as in `(3√{2}/2)i` of CLASSIC or `-({3√{2}/2})i`. 1 before i is left out in every format, also as a decimal part `1.`.
- **∠:** the angle behind ∠ takes the factors that follow it without a sign: 5∠3π/2 is 5∠(3π/2). ∠ in the stored operation of `op=` binds as ×.
- **Operations with complex numbers:** a complex bound or term of sum( and prod(, a complex degree part of ° ′ ″, a unit sign r or g, logBASE, a mixed number, ▸n/d◂▸Un/d, and storing into rand give Invalid data type. f( and g( take a complex argument and give a complex value. In a cell, where ▸DMS and ▸Pfactor are left out, a complex value gives Input must be Real.
- **Digits:** ◂▸≈ on i, or on any result whose parts have no other form, shows it again with ◂▸.
- **Wide result:** only a result of the history without the counter of `op=` breaks into two lines; a value of a cell, of RECALL VAR, or of `op=` is cut with ▸ as before. CLASSIC breaks in the same way.
- **Variables and ans:** the history, unlike a variable, keeps the text of its line, so a pasted polar line of the history reads its angle in the unit set at the paste. RECALL VAR shows and pastes a complex value in the format and the unit set at that time.
- **Conversion of a real value:** ▸r∠θ shows a real value as r∠θ, 5∠0; ▸a+bi shows it as it is, 5.
- **CLASSIC:** the examples of p. 60 and 61 give the same results in one line.
- **Menu:** ▼ on the last item and ▲ on the first do nothing. The menu shows its items in the text form with `›` before the chosen one, as RANDOM.
- **Earlier cases:** 2nd [π e i] opens the menu, so the case of a key of a later story uses 2nd [−] instead. ln(i), e^(i), and sin(i) give Invalid data type, i in a cell or a formula Input must be Real. A formula of the data editor with i is no syntax error; its value is refused when it is calculated.

## Keys of story 24

| Key | Function |
|---|---|
| 2nd [base n] | the menu of the number bases with the tabs CONVR, TYPE, and LOGIC (p. 52, 53) |
| 2nd [A] to 2nd [F] | the hexadecimal digits A to F, on the keys 1 to 6 (p. 5, 53, D1) |

## Number bases (p. 2, 5, 8, 10, 50, 52 to 54, 62)

- The row Number base of the MODE menu sets the base for calculations: DEC, HEX, BIN, or OCT (p. 5). The status line shows H, B, or O; DEC has no sign (p. 2).
- While a base other than DEC is set, a result stands in this base with its sign behind it: `1010b`, `FEh` (p. 53, 54). The typed numbers need no sign.
- In DEC, a result has no sign, also that of a number with a sign: 200o gives `128` (p. 53).
- A negative whole number is shown as its two's complement with 10 digits: 11111 xnor 10101 gives `1111110101b`, which is -11, and 2's(FF) gives `FFFFFFFF01h`, which is -255 (p. 53, 54). In DEC, it has its negative sign: 192 nand 48 gives `-1` (p. 54).
- and and nand have the level 10, or, xor, and xnor the level 11, below + and − (p. 10).
- The conversions of CONVR stand only at the end of an entry and only on the home screen; elsewhere they are ignored (p. 10).
- The table works only in DEC (p. 50). In HEX, BIN, and OCT, the keys 2nd [expr-eval], table, 2nd [convert], 2nd [stat-reg/distr], and data show an error (p. 62).

| Tab | Items | Meaning |
|---|---|---|
| CONVR | 1:▸Hex, 2:▸Bin, 3:▸Dec, 4:▸Oct | shows a real number in this base (p. 52) |
| TYPE, with ▶ | 1:h, 2:b, 3:d, 4:o | behind a number: its base, whatever base is set; h, b, and o for a whole number, d for a number (p. 52) |
| LOGIC, with ◀ | 1:and, 2:or, 3:xor, 4:xnor, 5:not(, 6:2's(, 7:nand | bitwise operators of two whole numbers; not( and 2's( take one number (p. 53) |

| Message | Condition |
|---|---|
| Change mode / to DEC. | one of the five keys above while HEX, BIN, or OCT is set (p. 62) |

### Measures of the number bases (measured from the pictures of p. 52 to 54)

Dots of the 192 × 72 of the display, the first one 0.

- In the status line, H stands in the columns 41 to 44 and B in 46 to 48, each in the rows 1 to 5. No picture shows O. The places in the drawing are in ti30x-look.md, Display.
- The operators between two numbers have a free place on each side: `1111 and 1010` takes 13 places. Each character of `2's(` and `not(` takes one place, and so does ▸ with each letter behind it.
- A to F are upright and bolder than the variables; the signs h, b, d, and o are light and upright.
- A result stands beside its entry when two places stay free, as any result: `127▸Hex` with `7Fh`; `FFh▸Bin` has its result in the next line.

## Examples of the guidebook for story 24

Default settings and an empty history, unless a row names others.

| Keys | Screen | Page |
|---|---|---|
| clear 127 2nd [base n] 1 enter | 127▸Hex with 7Fh | 52 |
| clear 2nd [F] 2nd [F] 2nd [base n] ▶ 1 2nd [base n] 2 enter | FFh▸Bin, 11111111b in the next line | 53 |
| clear 10000000 2nd [base n] ▶ 2 2nd [base n] 4 enter | 10000000b▸Oct, 200o in the next line | 53 |
| then ▲ enter enter | 200o with 128 | 53 |
| clear mode ▼ ▼ ▼ ▼ ▶ ▶ enter clear 1111 2nd [base n] ◀ 1 1010 enter | 1111 and 1010, 1010b in the next line, status B DEG | 53 |
| then 1111 2nd [base n] ◀ 2 1010 enter | 1111 or 1010, 1111b in the next line | 53 |
| then clear 11111 2nd [base n] ◀ 3 10101 enter | 11111 xor 10101, 1010b in the next line | 53 |
| then 11111 2nd [base n] ◀ 4 10101 enter | 11111 xnor 10101, 1111110101b in the next line | 53, 54 |
| clear mode ▼ ▼ ▼ ▼ ▶ enter clear 2nd [base n] ◀ 6 2nd [F] 2nd [F] ) enter | 2's(FF), FFFFFFFF01h in the next line, status H DEG | 54 |
| then 2nd [base n] ◀ 5 2nd [answer] ) enter | not(ans) with FEh | 54 |
| clear mode ▼ ▼ ▼ ▼ enter clear 192 2nd [base n] ◀ 7 48 enter | 192 nand 48 with -1 | 54 |

The guidebook leaves out the clear that closes the MODE menu before the typing.

## Own choices of story 24

What no source shows, story 24 chose as follows. A test that relies on one names it as `Own choice`.

- **Range:** a number in a base has at most 10 digits; zeros before it do not count. The upper half of the numbers with 10 digits is negative, as the two examples of p. 53 and 54 show:

| Base | Largest | Smallest |
|---|---|---|
| HEX | 2540BE3FFh, which is 9999999999 | FDABF41C01h, which is -9999999999 |
| OCT | 3777777777o, which is 536870911 | 4000000000o, which is -536870912 |
| BIN | 111111111b, which is 511 | 1000000000b, which is -512 |

- **Outside the range:** a typed number or a result outside of it gives Overflow, also a typed hexadecimal number between the two limits. Steps in between are not limited.
- **Result that is not whole:** in HEX, BIN, and OCT, and behind ▸Hex, ▸Bin, and ▸Oct, the decimals of a result are cut off: 7÷2 gives `3h`, −7÷2 `FFFFFFFFFDh`. ans and a variable keep the whole number that is shown. Steps in between keep their decimals.
- **Digits:** a digit that the base does not have gives Syntax at enter: 2 in BIN, A in DEC. A point or E in a number of another base than 10 gives Syntax too. Every number of an entry is read in the set base, also an exponent or a part of a fraction; the keys always type.
- **Signs of TYPE:** a sign belongs to the digits directly before it; without them, it gives Syntax. 2.5d is valid. A negative sign stands before the number: ⁻FFh is -255.
- **▸Dec:** in DEC, it shows the number as it is, without a sign; in another base, with `d`, so that a pasted result keeps its value. Its decimals stay.
- **Logic:** an operand that is not whole gives Domain. In DEC, operands and results have the range of HEX, otherwise Overflow. not(n) is −n−1, 2's(n) is −n. Operators of the same level go from left to right.
- **Complex numbers:** an operand of LOGIC, an argument of CONVR, or a result in HEX, BIN, or OCT that is complex gives Invalid data type.
- **Number formats:** FIX, SCI, and ENG do not change a result in HEX, BIN, or OCT. ◂▸≈ on it shows it again, as for 5 (D18). In DEC, ◂▸≈ on `7Fh` gives the line `7Fh◂▸` with 127.
- **Functions:** all functions of the home screen also work in HEX, BIN, and OCT; only their result is cut. f( and g( read their text in DEC. `op=` is read in the base that is set when it is applied.
- **RECALL VAR:** in HEX, BIN, and OCT, a whole number within the range is shown and pasted in this base with its sign. Any other value is shown as in DEC, and choosing it types the name of the variable, which keeps its value.
- **History:** the lines keep their form when the base changes. A pasted line is read in the base that is set then; numbers with a sign keep their value.
- **Menu:** it works as the menu math: it opens with CONVR, ▶ and ◀ go round its tabs, and a number types its item at once. It opens where the menu math opens. On an empty line, the items of CONVR and the operators between two numbers put `ans` before them; the signs of TYPE, not(, and 2's( do not.
- **Error:** clear goes from `Change mode to DEC.` back to the entry, as from any error.
- **Status line:** O stands right of B (columns in ti30x-look.md, Display).
- **CLASSIC:** the examples give the same results.
- **Text form:** the signs of TYPE are written `ʰ`, `ᵇ`, `ᵈ`, and `ᵒ`, because b and d are also variables: `FFʰ▸Bin`, `200ᵒ`, `1111 and 1010`. The status line is `{H DEG}`.

The build added:

- **Signs of TYPE:** behind a sign, nothing of a further number may follow, neither a digit nor a second sign: `10ᵇ1` gives Syntax. `10ᵇ(3)` is a multiplication. n/d and the other templates take a number with its letters and its sign as one operand.
- **Other conversions:** in HEX, BIN, and OCT, a conversion at the end that is none of CONVR does not change the form of the result: 15▸Pfactor and 15◂▸ give `Fʰ` in HEX. A conversion of units converts first, and its result is cut.
- **Whole numbers:** a result in a base is cut from the 13 digits of the value, not from the 10 that DEC shows, as iPart( does, and an operand of LOGIC must be whole with all of its 13 digits. e^(ln(7)) is 6.999999999998, which DEC shows as `7`: with ▸Hex it gives `6ʰ`, and as an operand of and Domain.
- **Range in a text:** a number outside of its range is no syntax error. In f(x) or g(x), it gives Error in the cells of the table, and in a formula of a list, Syntax comes before its Overflow.
- **▸Dec:** in another base than DEC, a fraction or a root before it is shown as a decimal number, `-3.5ᵈ`. FIX, SCI, and ENG do not change it.
- **Logic:** in HEX, BIN, and OCT, the operands and results of LOGIC are steps in between and have no range; only the result of the entry has one.
- **Variables:** a variable keeps the number without its sign, so that RECALL VAR shows a value stored in HEX as `3` in DEC.
- **Toggle:** in HEX, BIN, and OCT, ◂▸≈ shows a last result that has a sign in its own base again, also after a change of the base. A last result without a sign is shown in the set base and cut, and its line keeps the form of before: `127◂▸` with `7Fʰ`.
- **Stored operation:** the line of 2nd [op] shows the last result as it was shown, also in another base; the calculation uses its value.
- **Five keys:** they also show the error in the history, which then closes, and on the page `op=`, which stays open behind the error. 2nd [quit] leaves an empty entry, as after any other error.
- **Menu:** insert stays on, as for the menu math. In the text form, `›` stands before the chosen item, as in COMPLEX.
- **Status line:** H, B, and O stand in the columns of ti30x-look.md, Display, close to the measured ones.
- **Earlier cases:** 2nd [base n] has a function now, so the two cases of a key of a later story no longer press it.

## Keys of story 6

| Key | Function |
|---|---|
| on | switches the calculator on (p. 1) |
| 2nd [off] | switches the calculator off (p. 1) |

## Power and kept memory (p. 1, 8, 11)

- on switches the calculator on, 2nd [off] switches it off. 2nd [off] clears the display, but the history, the settings, and the memory stay (p. 1).
- The calculator switches itself off when no key was pressed for about 3 minutes (APD). on then brings back the display, the pending operations, the settings, and the memory (p. 1).
- `ans` stays after the calculator is switched off (p. 8).
- The guidebook has no example for it, and its pictures show no screen that is off.

## Own choices of story 6

What no source shows, story 6 chose as follows. A test that relies on one names it as `Own choice`.

- **While it is off:** the display is empty, also its status line. Only on works; every other key does nothing, also 2nd.
- **2nd [off]:** it works wherever 2nd works: on the home screen, in the history, in menus, at an error, in the data editor, on the pages, and in the table. It closes what is open as 2nd [quit] does, so an unfinished cell or field is dropped, and a function keeps its text. After on, the home screen is empty, with an empty entry; ▲ shows the history again, as after clear on an empty line.
- **Three minutes:** exactly 3 minutes after the last key. Every key starts the time again, also one that does nothing. The time also runs while the window of the app is hidden.
- **on after the three minutes:** the screen is as it was: an unfinished entry with its cursor, a menu, a page, the table, or an error. Only 2nd and a multi-tap have ended, as with any other key. on does nothing else then.
- **Closing the app:** it counts as 2nd [off], and so does the change to another model, whatever was open. When the calculator is opened again, it is on, with the empty home screen. An unfinished entry is not kept.
- **What is kept:** all that 2nd [reset] 2 clears: the settings of the MODE menu, the eight variables, `ans`, the last result for ◂▸≈, the history with its counters, the three lists with their formulas, the last statistics or regression, f(x) and g(x), TABLE SETUP, the stored operation, and the kept expression of 2nd [expr-eval]. Exact values stay exact, and decimal ones keep their 13 digits.
- **Random numbers:** the sequence goes on where it was, so a start from `5→rand` still counts after the app was closed. Only a calculator without a kept state starts with a random number.
- **When it is written:** after each key that changes what is kept, so a crash of the app loses only the unfinished entry. A write that fails goes unnoticed, and the next change tries again.
- **Damaged state:** if any part of it cannot be read or does not fit, for example a list with 51 elements or an entry with five levels, none of it is used. The calculator then starts as after 2nd [reset] 2, without the screen MEMORY CLEARED and without a message. The same holds for a missing file and for a state of a later format.
- **Text form:** the screen that is off is `<off>`. Two words in the steps of a case are no keys: `wait` lets the 3 minutes pass, and `reopen` closes the calculator and opens it again from its kept state.

The build added:

- **MEMORY CLEARED:** 2nd does nothing on this screen (story 1), so 2nd [off] does not work there either. After the three minutes, on brings it back; after the app was closed, the home screen is empty.
- **TABLE SETUP:** the text of an open field of TABLE SETUP is kept too, because 2nd [quit] keeps it.
- **insert:** it stays on through the three minutes, as the cursor does.
- **Key after the time:** a key that comes when the three minutes have passed finds the calculator off, also if the display has not been cleared yet.
- **Random list:** the kept values of a formula with rand stay as they are; nothing is calculated again when the state is read. The next change of a list in the formula calculates it again.
- **Limits of the check:** parts that fit each on their own are not compared with each other, except the value of a result with its `ans`. So a file that somebody changed by hand can show a number that differs from its value, or statistics that no calculation gives.
- **Empty start:** the display shows no ▲ after on if the history is empty, and ▲ for hidden lines if it is not.

## Web version

The web model is in the repository `calcseum-models`, in the folder `models/ti-30x-plus`. It passes the same cases and shows the same displays. Only this is different; the owner decided it on 2027-01-01:

| Subject | Desktop | Web |
|---|---|---|
| 2nd on the computer keyboard | Tab | Z; Tab moves the focus, so that the menu stays reachable without a mouse |
| Gap beside a key | nothing | a finger presses the nearest key, the mouse nothing; beside the arrow pad the arrow key of this quarter |
| Kept state | a file | the same text in the storage of the browser, with the name `ti-30x-plus.state` |
| Two windows | – | the last change stays |
| Storage refused | no message | no message; the calculator keeps its values until the page is closed |

- The state is written after each key that changed it. The unfinished entry is not part of it, so a page that is opened again has an empty home screen.
- The three minutes also pass on a hidden page. The page checks them each second, when it is visible again, and before each key, because browsers slow the timers of hidden pages. It reads the time of day, which goes on while the computer or the phone sleeps.
- The limits for Break are those of the desktop, and the longest sums take at most 5 seconds in Chromium on the computer of the owner; the plan of story 8 has the measured times.
- The state is not exchanged with the desktop.

## Readings of the device

Each reading starts with clear and the default settings. Until a reading is entered here, no test may state its result. All readings for story 1 were entered on 2026-12-29; those for story 2 also on 2026-12-29. D27 to D32 for story 10 were entered on 2026-12-29; the owner ended the readings there, and what they leave open is an own choice of story 10. On 2026-12-30, the owner decided to take no more readings at all: later stories rest on the guidebook and on own choices.

| No. | Keys | To read |
|---|---|---|
| D1 | none | entered 2026-12-29 under Keyboard |
| D2 | 2nd [reset], then 2 (clears all variables and lists of the device) | the menu and the screen after it: entered under Clearing |
| D3 | 1234567890 again and again | 2026-12-29: no limit up to 300 digits; no chequered cursor appeared |
| D4 | 1 enter, + 1 enter, then enter 150 times, then ▲ to the top | 2026-12-29: the top is `ans+1` with 116, the last result is 152; the history holds 37 entries |
| D5 | n/d 1 ▼ 9999 ; 1 ▼ 10000 ; 123456 ▼ 7 ; 12345678 ▼ 7 | 2026-12-29: all decimal: 0.00010001 ; 0.0001 ; 17636.57143 ; 1763668.286. The limit of fractions lies lower; see D5b |
| D5b | n/d 1 ▼ 999 ; 1 ▼ 1000 ; 999 ▼ 7 ; 1000 ▼ 7 | 2026-12-29: all fractions |
| D5c | n/d 1 ▼ 1001 ; 1 ▼ 5000 ; 9999 ▼ 7 ; 10000 ▼ 7 | 2026-12-29: all decimal |
| D5d | n/d 1001 ▼ 7 ; 1001 ▼ 1000 ; 2 ▼ 2000 | 2026-12-29: 143 (1001/7 is a whole number) ; fraction ; fraction 1/1000, so the reduced fraction counts |
| D5e | n/d 1002 ▼ 7 ; 9997 ▼ 1000 ; 2000 ▼ 3 | 2026-12-29: all fractions |
| D5f | n/d 9999 ▼ 1000 ; 2999 ▼ 2 ; 6999 ▼ 7 ; 7001 ▼ 7 | 2026-12-29: fraction ; 1499.5 ; fraction ; 1000.142857 |
| D6 | 1 ÷ 2 + n/d 1 ▼ 2 enter | 2026-12-29: 1; and 1 ÷ 2 + n/d 1 ▼ 4 gives the fraction 3/4 |
| D7 | 9999999999 + 1 ; 1 ÷ 1000 ; 1 ÷ 3000 ; 1 ÷ 30000 | 2026-12-29: 1 ÷ 1000 = 0.001 ; 0.000333333 ; 0.000033333; 9999999999 + 1 = 1E10 |
| D8 | 2 ÷ 3 enter, − .6666666666 enter | 2026-12-29: 0.666666667, then 6.67E-11 |
| D9 | 1 ÷ 0 ; 2 + ) ; 2nd [√] (−) 4 ; 10 xⁿ 100 | 2026-12-29: Division by 0 ; Syntax ; Domain ; Overflow, laid out as Errors states; after clear the cursor stands at the end of the entry |
| D10 | 1 EE (−) 99 ÷ 10 | 2026-12-29: 0 |
| D11 | 4 × ( 2 + 3 enter | 2026-12-29: 20; enter closes open parentheses |
| D12 | 200 + 10 2nd [%] enter | 2026-12-29: 200.1; % divides by 100 and does not refer to the sum |
| D13 | 1 + 2 n/d 3 ; ( 1 + 2 ) n/d 3 | 2026-12-29: n/d takes only the 2 as numerator and puts the cursor into the denominator; 1+2/3 = 5/3 ; (1+2)/3 = 1 |
| D14 | 2 xⁿ 2 xⁿ 2 xⁿ 2 xⁿ 2 | 2026-12-29: the fourth xⁿ still raises the 2 one level; enter gives Overflow (2^65536). A fifth xⁿ makes the cursor chequered for a few seconds and adds no level |
| D15 | 12345 enter, ▲ ▲ enter ◀ ◀ 9 | 2026-12-29: 12395; the 9 replaces the 4 |
| D16 | 2 xⁿ 3 ▶ xⁿ 2 enter | 2026-12-29: 64; two templates side by side go from left to right |
| D17 | n/d 5 EE 3 ▼ 2 EE 4 enter ; 1 EE 0 + n/d 1 ▼ 2 enter | 2026-12-29: the fraction 1/4 ; the fraction 3/2. E does not make a number decimal, as p. 18 shows |
| D18 | 2nd [√] 8 enter ◂▸≈ ; then ◂▸≈ again ; then enter. Also n/d 1 ▼ 4 enter ◂▸≈ ; 5 enter ◂▸≈ ; 1.5 enter ◂▸≈ | 2026-12-29: without enter, a new line `2√2◂▸` with `2.828427125` at the right of the next line ; a new line `2.828427125◂▸` with `2√2` ; enter gives a new line `2.828427125◂▸` with the decimal number. 1/4 gives `0.25` ; 5 gives `5` ; 1.5 gives the fraction 3/2 |
| D19 | 2nd [√] 8 ◂▸≈ enter ; 2nd [√] 8 enter ◂▸≈, then × 1 enter ; then ▲ ▲ | 2026-12-29: Syntax (◂▸≈ typed in the root) ; `ans*1` gives `2.828427125` ; the lines with ◂▸ are in the history and are marked like other entries |
| D20 | 2nd [√] 12 ; √50 ; √1000000 ; √999999 ; √2000 ; √ n/d 1 ▼ 2 ; n/d 1 ▼ 2nd [√] 2 | 2026-12-29: `2√3` ; `5√2` ; `1000` ; `999.9995` ; `20√5` ; √2 over 2 ; √2 over 2. √999999 = 3√111111 stays decimal, so a limit lies between; see D20b |
| D20b | 2nd [√] 1009 ; √10007 ; √100003 ; √99999 ; √8000000 | 2026-12-29: all decimal: `31.76476035` ; `100.0349939` ; `316.2325094` ; `316.2261849` ; `2828.427125`. The radicand 1009 is already too large, and so is the factor 2000; see D20c |
| D20c | 2nd [√] 997 ; √1000 ; √1001 ; √1996002 ; √2000000 | 2026-12-29: `√997` ; `10√10` ; `31.63858404` ; `1412.799349` ; `1414.213562`. The simplified radicand may be up to 1000; the factor 999 is already too large; see D20d |
| D20d | 2nd [√] 19602 ; √20000 ; √20402 ; √80000 ; √500000 | 2026-12-29: `99√2` ; `141.4213562` ; `142.8355698` ; `282.8427125` ; `707.1067812`. The factor may be at most 99 |
| D21 | 2nd [√] 9771597 ; √2 ▶ × √3 ; √2 ▶ + √2 ; 1 + √2 ; √2 ▶ + √3 ; √2 ▶ x² ; √2 ▶ × π | 2026-12-29: `99√997` ; `√6` ; `2√2` ; `1+√2` ; `√3+√2` ; `2` ; `4.442882938` |
| D22 | π + 1 ; π x² ; 2nd [1/x] π ; n/d π ▼ 2 ▶ + n/d π ▼ 3 ; 1000 π ; 1001 π ; n/d π ▼ 1000 ; n/d π ▼ 1001 ; π × 0.5 | 2026-12-29: `4.141592654` ; `9.869604401` ; `0.318309886` ; 5π over 6 ; `1000π` ; `1001π` ; π over 1000 ; `0.003138454` ; `1.570796327`. See D22b |
| D22b | 9999 π ; 999999 π ; 9999999999 π ; n/d 999 π ▼ 1000 ; n/d 1001 π ▼ 1000 | 2026-12-29: `9999π` ; `999999π` ; `9999999999π` ; 999π over 1000 ; 1001π over 1000. No limit of the factor up to 10 digits |
| D23 | 3 2nd [ⁿ√] 16 ; 3 2nd [ⁿ√] 2 ; 2nd [√] 8. (with a point) ; 2nd [√] 2 ▶ + 0.5 | 2026-12-29: `2.5198421` ; `1.25992105` (read again; the first try gave Syntax by a wrong key) ; `2.828427125` ; `1.914213562`. Only square roots are exact; a point makes a root decimal |
| D24 | 2nd [√] 8 enter, then 2nd [answer] x² enter ; 2nd [√] 8 2nd [f◂▸d] enter ; 2 π 2nd [f◂▸d] enter | 2026-12-29: `8` ; Syntax (f◂▸d typed in the root) ; `2π`. See D24b |
| D24b | 2nd [√] 8 ▶ 2nd [f◂▸d] enter | 2026-12-29: `2√2`; f◂▸d leaves an exact root as it is |
| D25 | π e i once, twice, three and four times, each with enter ; π ▶ π e i enter | 2026-12-29: `π` ; `2.718281828` ; `i` ; π again after i ; `9.869604401` ; `5.436563657`. e is always decimal |
| D26 | 3 enter, clear, 2nd [1/x] π enter | 2026-12-29: π over 3; 1/x on an empty line puts `ans` before it also after clear |
| D27 | x pressed 1 to 9 times, each with enter ; 5 sto→ x enter, 2 enter, then x enter ; x ▶ x x enter | 2026-12-29: x, y, z, t, a, b, c, d, and x again after d; each gives 0 (`0E0` while ENG was set) ; after a result, x starts a new entry: `x` gives 5 ; `xy` gives 0 |
| D28 | 2nd [√] 8 ▶ sto→ x enter ; then 2nd [recall] ; then enter enter. Also n/d 1 ▼ 3 ▶ sto→ y enter, 2nd [recall] ▼, enter enter ; π sto→ z enter, 2nd [recall] ▼ ▼, enter enter | 2026-12-29: `√8→x` with `2√2` ; the menu shows `1:x=2√2` ; enter pastes `2√2`, and enter gives `2√2`. `1/3→y` with 1/3 ; `2:y=1/3` in one line, not stacked ; pastes 1/3, gives 1/3. `π→z` with `π` ; `3↓z=π` ; pastes `π`, gives `π`. A variable keeps the exact form, and recall pastes it |
| D29 | 2 ÷ 3 sto→ x enter ; 1 EE 50 sto→ y enter ; then 2nd [recall], then ▼ seven times, then clear ; 2nd [recall] 8 | 2026-12-29: the menu shows `1:x=0.666666667` and `2:y=1E50` ; after seven ▼ the item `8:d=0` is chosen ; clear goes back to the home screen with its lines ; 8 pastes the value of d at once, without enter |
| D30 | 2nd [reset] 2 clear, then sto→ x enter ; 2 sto→ enter ; 2 sto→ x + 1 enter ; ( 2 sto→ x ) enter ; n/d 2 sto→ x ▼ 3 enter ; 2 sto→ x sto→ y enter | 2026-12-29: `ans→x` with `0` ; Syntax ; Syntax ; Syntax ; `0`, see D30b ; Syntax |
| D30b | n/d 2 sto→ x ▼ 3 enter | 2026-12-29: sto→ in the numerator types nothing; the entry is 2x over 3, the result `0`, and x stays 0 |
| D31 | 5 sto→ x enter, 7 +, 2nd [clear var] 1 ; then 2nd [recall] ; then clear, 2nd [answer] enter. Also 2nd [clear var] 2 | 2026-12-29: the menu is `CLEAR VAR`, `1:Yes`, `2:No` ; after 1 the home screen is back with `7+` still in the entry ; `1:x=0` ; `ans` is still 5 ; 2 goes back to the home screen as it was |
| D32 | 2 sto→ x enter, then 2nd [recall] 2nd [quit] ; then 2nd [recall] ◀ ▶ clear ; then 2 x enter ; then x x² enter ; then x enter ◂▸≈ | 2026-12-29: quit goes back to the home screen with `2→x` and `2` and an empty entry ; ◀ and ▶ do nothing in the menu ; 2x not read (the owner stopped the readings; the build chooses) ; `4` ; `2◂▸` with `2` |

The build added:

- **Checks in an entry:** the functions that the entry uses, also through each other, are checked before anything in it is evaluated: 1÷0+f(1) with f(x) = f(x) gives Memory limit. A wrong function that the entry does not use has no effect. The steps of a function count for Break also outside of a sum. Parentheses and functions that are open in a text count together with those around its call: more than 50 give Expression is too long. In a table, this comes at CALC, behind Memory limit, and not in the cells.
- **Long calculations in the table:** the limits of story 14 hold for all cells together that one key press calculates: at CALC, at ▲ and ▼ with Auto, and for a typed x. Break is then shown as a message and not as Error in a cell; clear goes back to TABLE SETUP, or to the table and its line as they were.
- **Lists:** a changed function calculates no list whose formula uses f( or g(, as a changed variable does not. The list follows at the next change of the lists in its formula.
- **Menu:** it ends insert, as RECALL VAR. In TABLE SETUP and in the table it opens everywhere, on a page of OPS or DISTR only in a field; there, 1 leaves the menu open. Where nothing can be typed, 2 and 3 only close the menu.
- **Pages of the functions:** 2nd ▲ and 2nd ▼ do nothing. ▸ stands in the last place as long as the text goes on at the right; the cursor stays before it, and the line moves with `f(x)=`. A text that is higher than the screen moves up to the cursor.
- **TABLE SETUP:** clear in the table opens it on Start again; after an error it stays on CALC. An emptied field stays empty when the page is left.
- **Table with Auto:** with a decimal Step, each x is decimal, also the first one, by the rules of + and ×: π with the step 0.5 is 3.141593. A row whose x leaves the range is empty.
- **Table with `x = ?`:** → in an x gives Syntax, because a table stores nothing. An x that was opened and not changed, and an empty line, leave the row as it was. ◀ and ▶ also go to the empty values of an empty row.
- **Highlight of a value:** it covers the columns of a value in the data editor, 64 to 125 or 129 to 190. The text of Auto begins one column behind its highlight. ? is drawn in our own font.
- **RegEQ→:** ÷ stands in `a/x+b`; x² is typed with its key, and x³ and the other powers with xⁿ, so `x^{3}` in MATHPRINT and `x^3` in CLASSIC. A very large or small coefficient has its exponent, `1.5E-12`.
- **Text form:** with one function, the empty third column still has its `|`, also in the heads.
