# Behaviour of the Sharp EL-531TH

As of 2026-12-23. The user owns no EL-531TH. Where no source shows a case, it is listed under own choices.

## Sources, in the order of their rank

1. **Manual:** Sharp, operation manual EL-531TG/TH, https://www.sharp-calculators.com/wp-content/uploads/manuals/1136-el531tg-el531th_om_en.pdf (4 large pages, file of May 2021). The examples [1] to [14], the formulas [15], and the ranges [16] are on pages 3 and 4.
2. **Guide:** Sharp, operation guide EL-531TH series, September 2017, https://global.sharp/contents/calculator/support/guidebook/documents/OperationGuide_EL531TH.pdf (33 pages, with drawings of keys and displays).
3. **Product page:** Sharp, https://global.sharp/products/calculators/sc_calculator/el-531th_531tg/index.html. Upper line 12 digits, lower line 10 + 2 digits, 273 functions.
4. **Mathematics:** calculated with mpmath, https://mpmath.org, with far more than 14 digits, and rounded to 14. Only for the digits of a function that no other source shows; it follows from the 14 digits of mantissa in the manual (Specifications).

In the tables, "2ndF x" is the key with the second label x.

## Keys (guide p. 3)

48 keys and the RESET switch. In brackets: the label for 2ndF, then the one for ALPHA.

| Row | Keys |
|---|---|
| Top | HOME, ON/C [OFF], ◀ ▶ ▲ ▼, 2ndF, MODE [CA] |
| 2 | ALPHA [STAT VAR], SET UP, DEL [INS], RESET |
| 3 | hyp [arc hyp, NOT], sin [sin⁻¹, AND], cos [cos⁻¹, OR], tan [tan⁻¹, XOR], π [DRG▶, XNOR], DRG |
| 4 | yˣ [ˣ√, A], √ [–, B], x² [x⁻¹, C], x³ [³√, D], log [10ˣ, E], ln [eˣ, F] |
| 5 | Exp [←,→], a b/c [d/c], D°M'S [↔DEG], RCL [–, X], STO [`,`, Y] and (x,y), M+ [M−, M] and DATA [CD] |
| 6 | 7 [RANDOM, ȳ], 8 [→rθ, sy], 9 [→xy, σy], ( [x', a], ) [y', b] |
| 7 | 4 [n!, x̄], 5 [nCr, sx], 6 [nPr, σx], × [▶HEX, c], ÷ [▶BIN, r] |
| 8 | 1 [%, Σxy], 2 [–, Σy], 3 [–, Σy²], + [▶PEN], − [▶OCT] |
| 9 | 0 [MDF, n], . [–, Σx], +/− (NEG) [M-CLR, Σx²], = (ENT) [▶DEC, ANS] |

## Display

- The upper line shows the equation with 12 places of dots, the lower one a sign, 10 digits with a decimal point, and a small exponent with `×10` (guide p. 4, product page).
- Three digits before the decimal point are set apart by a high stroke: `1'250'000.` The digits after the point are not (manual [2], guide p. 4). In this document it is `'`.
- A whole number has the decimal point at its end: `21.` After the start, the display is empty but for `0.` and DEG (manual, Replacement Procedure).
- An arrow ← or → appears if a part of the equation is hidden on this side, ▲ or ▼ if there is more above or below (manual, Display).
- Signs: 2ndF, HYP, ALPHA, FIX, SCI, ENG, DEG, RAD, GRAD, STAT, M.
- A number that is being entered stands only in the lower line. The next operation moves it into the equation: 0.32 ÷ shows `0.32÷_` and `0.`, then 1.6 Exp 19 shows `0.32÷_` and `1.6 19`, then = shows `0.32÷1.6E19=` and `2. −20` (guide p. 5).
- The exponent has two digits, in the lower line and in the equation: `1.496E08` (guide p. 8).

## Computer keyboard

Our own choice, close to that of the other models; tests name this section. A letter presses the key that has it as its green label, or the function that begins with it.

| Key | Calculator key |
|---|---|
| 0 to 9, also on the number pad | the digit |
| . or , | decimal point |
| + − * / ( ) | + − × ÷ ( ) |
| Enter or = | = |
| Arrow keys | ◀ ▶ ▲ ▼ |
| Backspace | DEL |
| Delete | ON/C |
| Home | HOME |
| Tab | 2ndF |
| Space | ALPHA |
| A, B, C, D, F | yˣ, √, x², x³, ln: the keys of A, B, C, D, and F |
| E | Exp; in HEX and while ALPHA is lit, log: the key of E |
| X, Y, M | RCL, STO, M+: the keys of X, Y, and M |
| S, O, T, H | sin, cos, tan, hyp |
| L | log |
| P | π |
| N | +/− |

A key that is held down counts once. Upper and lower case are the same. MODE, SET UP, DRG, ab/c, D°M'S, and RESET need the mouse.

In the web version, Z presses 2ndF, and Tab presses no key: there it moves the focus, for example to the menu (decision of the user on 2026-12-26).

## Digits of the result

- The EL-531TH calculates with 14 digits of mantissa (manual, Specifications).
- From 1 on, a result is rounded to 10 digits. Below 1, only 9 places after the point fit beside the 0, and the rest is cut off, not rounded: sin 60° is 0.86602540378… and shows `0.866025403`. All 37 results of the manual and the guide with more digits than the display follow this rule (calculated anew on 2026-12-23).
- With FIX, SCI, and ENG, the display rounds: 5 ÷ 9 with FIX and TAB 1 shows `0.6` (manual [12]).
- NORM1 shows a number as a decimal number from 0.000000001 to 9999999999, NORM2 from 0.01 to 9999999999, otherwise with an exponent.
- The range is ±10⁻⁹⁹ to ±9.999999999 × 10⁹⁹ and 0. An absolute value below 10⁻⁹⁹ is 0.

## Entering, correcting, clearing

- ◀ and ▶ move the cursor. After a result they lead back into the equation.
- 2ndF INS changes between insert (default, triangle as cursor) and overwrite (rectangle). It stays until RESET.
- DEL deletes at the cursor, and before it if the cursor is at the right end.
- ▲ shows the equation before and its answer, ▼ the one after, 2ndF ▲ the oldest one. All stored equations together have at most 142 characters; the oldest ones go first.
- The stored equations are cleared by CA, OFF, a change of the mode, M-CLR, RESET, RANDOM, ANS, calculation with a memory, chain calculation, conversion of angles, coordinates, or bases, storing a value, and statistical data.
- A `)` just before = or M+ may be left out.
- HOME leads back to the normal mode, like MODE 0; the entry disappears.

What is cleared (manual, Clearing the Entry and Memories):

| Operation | Entry | M | A–F, X, Y, ANS | Statistics |
|---|---|---|---|---|
| ON/C | yes | no | no | no |
| 2ndF CA | yes | no | yes | yes |
| MODE 0, MODE 1 | yes | no | yes | yes |
| 2ndF M-CLR 0 0, or 0 ENT | yes | yes | yes | yes |
| 2ndF M-CLR 1 0, or 1 ENT; RESET | yes | yes | yes | yes, and all settings |

## Priority (manual)

1. Fractions
2. Functions after their argument: x⁻¹, x², n! …
3. yˣ, ˣ√
4. Implied multiplication of a memory value: 2Y
5. Functions before their argument: sin, cos …
6. Implied multiplication of a function: 2sin30
7. nCr, nPr
8. ×, ÷
9. +, −
10. AND
11. OR, XOR, XNOR
12. =, M+, M−, STO, the conversions, DATA, CD

Equal levels are calculated from left to right, also yˣ: 12 yˣ 3 yˣ 4 x⁻¹ is (12³)^¼ (manual [4]). Parentheses come first.

## Errors (manual)

| Error | Cause |
|---|---|
| Error 1 | An invalid operation, for example 2 2ndF →rθ |
| Error 2 | A result from 10¹⁰⁰ on, a division by 0, or an argument outside its range |
| Error 3 | More than 10 pending numbers (5 in statistics) or 24 pending operations, or more than 100 data items |
| Error 4 | An equation with more than 142 characters |

◀ or ▶ puts the cursor on the place of the error. ON/C clears the equation.

## Menus (manual)

- SET UP: `FSE TAB` with 0 and 1. 0 leads to `FIX SCI ENG` (0, 1, 2) and, with ▼, `NORM1 NORM2` (3, 4). 1 and a digit from 0 to 9 set the places after the point (TAB).
- M-CLR: `MEM RESET` with 0 and 1.
- An item is chosen by its digit, or with ◀ ▶ and ENT. A digit also works if its item is on the other screen. ON/C leaves the menu.
- DRG changes DEG, RAD, GRAD, DEG.

## Examples of the manual

A row begins with ON/C unless it says "then".

### SET UP (manual p. 1, guide p. 4)

| Keys | Display |
|---|---|
| 100000 ÷ 3 = | 33'333.33333 |
| then SET UP 0 0 | 33'333.33333 with FIX |
| then SET UP 1 2 | 33'333.33 |
| then SET UP 0 1 | 3.33 ×10 04 |
| then SET UP 0 2 | 33.33 ×10 03 |
| then SET UP 0 3 | 33'333.33333 |
| 3 ÷ 1000 = | 0.003 |
| then SET UP 0 4 | 3. ×10 −03 |
| then SET UP 0 3 | 0.003 |
| 10000 ÷ 8.1 = | 1'234.567901 |
| then SET UP 0 0, SET UP 1 3 | 1'234.568 |
| then SET UP 0 1 | 1.235 ×10 03 |
| then SET UP 0 2 | 1.235 ×10 03 |

The manual prints 3 ÷ 100 and the keys of the first example for 0.003. This is a misprint: only 3 ÷ 1000 gives 0.003.

### [1] Playback

| Keys | Display |
|---|---|
| 3 ( 5 + 2 ) = | 21. |
| then 3 × 5 + 2 = | 17. |
| then 3 × 5 + 3 × 2 = | 21. |
| then 2ndF ▲ | 21. (the first equation) |
| then ▼ | 17. |
| then ▼ | 21. (the third equation) |
| then ▲ | 17. |

### [2] Arithmetic

| Keys | Display |
|---|---|
| 45 + 285 ÷ 3 = | 140. |
| ( 18 + 6 ) ÷ ( 15 − 8 = | 3.428571429 |
| 42 × +/− 5 + 120 = | −90. |
| 42 × 5 +/− + 120 = | −90. |
| 5 Exp 3 ÷ 4 Exp +/− 3 = | 1'250'000. |

### [3] Constant

The second number of +, −, ÷ and the first one of × stay. In the equation, the constant is shown as K.

| Keys | Display |
|---|---|
| 34 + 57 = ; 45 = | 91. ; 102. |
| 79 − 59 = ; 56 = | 20. ; −3. |
| 56 ÷ 8 = ; 92 = | 7. ; 11.5 |
| 68 × 25 = ; 40 = | 1'700. ; 2'720. |

### [4] Functions

| Keys | Display |
|---|---|
| sin 60 = (DEG) | 0.866025403 |
| cos ( π ÷ 4 ) = (RAD) | 0.707106781 |
| 2ndF tan⁻¹ 1 = (GRAD) | 50. |
| ( hyp cos 1.5 + hyp sin 1.5 ) x² = | 20.08553692 |
| 2ndF arc hyp tan ( 5 ÷ 7 ) = | 0.895879734 |
| ln 20 = | 2.995732274 |
| log 50 = | 1.698970004 |
| 2ndF eˣ 3 = | 20.08553692 |
| 2ndF 10ˣ 1.7 = | 50.11872336 |
| 6 2ndF x⁻¹ + 7 2ndF x⁻¹ = | 0.309523809 |
| 8 yˣ +/− 2 − 3 yˣ 4 × 5 x² = | −2'024.984375 |
| 12 yˣ 3 yˣ 4 2ndF x⁻¹ = | 6.447419591 |
| 8 x³ = | 512. |
| √ 49 − 4 2ndF ˣ√ 81 = | 4. |
| 2ndF ³√ 27 = | 3. |
| 4 2ndF n! = | 24. |
| 10 2ndF nPr 3 = | 720. |
| 5 2ndF nCr 2 = | 10. |
| 500 × 25 2ndF % | 125. |
| 120 ÷ 400 2ndF % | 30. |
| 500 + 25 2ndF % | 625. |
| 400 − 30 2ndF % | 280. |
| 125 + 10 2ndF % (guide p. 12) | 137.5 |
| 125 − 20 2ndF % (guide p. 12) | 100. |
| 125 × 15 2ndF % (guide p. 12) | 18.75 |
| 125 ÷ 5 2ndF % (guide p. 12) | 2'500. |
| 1.496 Exp 8 × 2 × π = (guide p. 8) | 939'964'522. , above it `1.496E08×2×π` and → |

Results of sin⁻¹ and tan⁻¹ lie from −90 to 90 (DEG), −π/2 to π/2 (RAD), and −100 to 100 (GRAD); those of cos⁻¹ from 0 to 180, π, and 200.

### [5] Angular units

| Keys | Display |
|---|---|
| 90 2ndF DRG▶ | 1.570796327 (RAD), above it `90▶RAD` |
| then 2ndF DRG▶ | 100. (GRAD), above it `ANS▶GRAD` |
| then 2ndF DRG▶ | 90. (DEG), above it `ANS▶DEG` |
| 2ndF sin⁻¹ 0.8 = | 53.13010235 |
| then 2ndF DRG▶, three times | 0.927295218 ; 59.03344706 ; 53.13010235 |

### [6] Memories

| Keys | Display |
|---|---|
| 56 STO A ; 68 STO B | 56. ; 68. |
| then ALPHA A ÷ 2 + ALPHA B × 4 = | 300. |
| 8 × 2 STO M | 16. |
| then 24 ÷ ALPHA M = ; ALPHA M × 5 = | 1.5 ; 80. |
| ON/C STO M | 0. (clears M) |
| then 150 × 3 M+ ; 250 M+ | 450. ; 250. |
| then RCL M × 5 2ndF % ; 2ndF M− RCL M | 35. ; 665. |
| 110 STO Y | 110. |
| then 26510 ÷ RCL Y = ; 2750 × RCL Y = | 241. ; 302'500. |
| 3 STO Y ; π ALPHA Y x² = | 3. ; 28.27433388 |
| 24 ÷ ( 4 + 6 ) = | 2.4 |
| then 3 × ALPHA ANS + 60 ÷ ALPHA ANS = | 32.2 |

### [7] Chain

| Keys | Display |
|---|---|
| 6 + 4 = ; + 5 = | 10. ; 15. |
| 8 × 2 = ; x² = | 16. ; 256. |
| 44 + 37 = ; √ = | 81. ; 9. |

### [8] Fractions

`r` is the sign between the parts: 4r5r6 is 4 5/6. A fraction with more than 10 digits becomes a decimal number. In the display, a fraction ends with a decimal point, which this table leaves out as the manual does (own choices for story 3).

| Keys | Display |
|---|---|
| 3 ab/c 1 ab/c 2 + 4 ab/c 3 = | 4r5r6 |
| then ab/c ; 2ndF d/c | 4.833333333 ; 29r6 |
| 2ndF 10ˣ 2 ab/c 3 = | 4.641588834 |
| 7 ab/c 5 yˣ 5 = | 16807r3125 |
| 1 ab/c 8 yˣ 1 ab/c 3 = | 1r2 |
| √ 64 ab/c 225 = | 8r15 |
| ( 2 yˣ 3 ) ab/c ( 3 yˣ 4 ) = | 8r81 |
| 1.2 ab/c 2.3 = | 12r23 |
| 1 D°M'S 2 D°M'S 3 ab/c 2 = | 0°31'1.5" |
| 1 Exp 3 ab/c 2 Exp 3 = | 1r2 |
| 7 STO A ; 4 ab/c ALPHA A = | 7. ; 4r7 |
| 1.25 + 2 ab/c 5 = ; ab/c | 1.65 ; 1r13r20 |
| 1.65 = ; ab/c ; 2ndF d/c ; ab/c | 1.65 ; 1r13r20 ; 33r20 ; 1.65 |
| 3 ab/c 1 ab/c 2 + 5 ab/c 7 = (guide p. 19) | 4r3r14 |
| then ab/c ; ab/c ; 2ndF d/c ; 2ndF d/c (guide p. 19) | 4.214285714 ; 4r3r14 ; 59r14 ; 4r3r14 |

### [9] Number bases

The sign of the base stands at the right: b, P, o, H.

| Keys | Display |
|---|---|
| 2ndF ▶DEC 25 2ndF ▶BIN | 11001 b |
| 2ndF ▶HEX 1AC 2ndF ▶BIN ; ▶PEN ; ▶OCT ; ▶DEC | 110101100 b ; 3203 P ; 654 o ; 428. |
| 2ndF ▶BIN ( 1010 − 100 ) × 11 = | 10010 b |
| then NEG 111 = | 1111111001 b |
| 2ndF ▶HEX 1FF 2ndF ▶OCT + 512 = ; 2ndF ▶HEX | 1511 o ; 349 H |
| STO M 2ndF ▶HEX 2FEC − 2C9E M+ | 34E H |
| then 2000 − 1901 M+ ; RCL M | 6FF H ; A4d H |
| 2ndF ▶BIN 1011 AND 101 = | 1 b |
| 2ndF ▶HEX 5A OR C3 = | db H |
| 2ndF ▶BIN NOT 10110 = | 1111101001 b |
| 2ndF ▶OCT 24 XOR 4 = | 20 o |
| 2ndF ▶HEX B3 XNOR 2D = ; 2ndF ▶DEC | FFFFFFFF61 H ; −159. |

Fractional parts are cut off. Negative numbers are complements with 10 digits.

### [10] Time

| Keys | Display |
|---|---|
| 12 D°M'S 39 D°M'S 18.05 2ndF ↔DEG | 12.65501389 |
| 123.678 2ndF ↔DEG | 123°40'40.8" |
| 3 D°M'S 30 D°M'S 45 + 6 D°M'S 45 D°M'S 36 = | 10°16'21" |
| 1234 D°M'S 56 D°M'S 12 + 0 D°M'S 0 D°M'S 34.567 = | 1234°56'47" |
| 3 D°M'S 45 − 1.69 = 2ndF ↔DEG | 2°3'36" |
| sin 62 D°M'S 12 D°M'S 24 = | 0.884635235 |

### [11] Coordinates

| Keys | Display |
|---|---|
| 6 2ndF , 4 2ndF →rθ ; 2ndF ←,→ ; 2ndF ←,→ | 7.211102551 ; 33.69006753 ; 7.211102551 |
| 14 2ndF , 36 2ndF →xy ; 2ndF ←,→ ; 2ndF ←,→ | 11.32623792 ; 8.228993532 ; 11.32623792 |

### [12] Modify (FIX, TAB 1)

| Keys | Display |
|---|---|
| 5 ÷ 9 = ; × 9 = | 0.6 ; 5.0 |
| 5 ÷ 9 = 2ndF MDF ; × 9 = | 0.6 ; 5.4 |

### [13] Statistics

| Keys | Display |
|---|---|
| MODE 1 0 ; 95 DATA ; 80 DATA ; DATA ; 75 (x,y) 3 DATA ; 50 DATA | 0. ; 1. ; 2. ; 3. ; 4. ; 5. |
| RCL x̄ ; σx ; n ; Σx ; Σx² ; sx | 75.71428571 ; 12.37179148 ; 7. ; 530. ; 41'200. ; 13.3630621 |
| then x² = | 178.5714286 |
| then ( 95 − ALPHA x̄ ) ÷ ALPHA sx × 10 + 50 = | 64.43210706 |
| MODE 1 1 ; 2 (x,y) 5 DATA ; DATA ; 12 (x,y) 24 DATA ; 21 (x,y) 40 (x,y) 3 DATA ; 15 (x,y) 25 DATA | 0. ; 1. ; 2. ; 3. ; 4. ; 5. |
| RCL a ; b ; r ; sx ; sy | 1.050261097 ; 1.826044386 ; 0.995176343 ; 8.541216597 ; 15.67223812 |
| then 3 2ndF y' ; 46 2ndF x' | 6.528394256 ; 24.61590706 |
| MODE 1 2 ; 12 (x,y) 41 DATA ; 8 (x,y) 13 DATA ; 5 (x,y) 2 DATA ; 23 (x,y) 200 DATA ; 15 (x,y) 71 DATA | 0. ; 1. ; 2. ; 3. ; 4. ; 5. |
| RCL a ; b ; c | 5.357506761 ; −3.120289663 ; 0.503334057 |
| then 10 2ndF y' ; 22 2ndF x' ; 2ndF ←,→ ; 2ndF ←,→ | 24.4880159 ; 9.63201409 ; −3.432772026 ; 9.63201409 |

### [14] Data

| Keys | Display |
|---|---|
| MODE 1 0 ; 30 DATA ; 40 (x,y) 2 DATA ; 50 DATA | 0. ; 1. ; 2. ; 3. |
| then ▼ ▼ ▼ 45 (x,y) 3 DATA ; ▼ | X2= 45. ; N2= 3. |
| then ▼ 60 DATA | X3= 60. |

### [15] Formulas

x̄ = Σx/n; sx = √((Σx² − n·x̄²)/(n−1)); σx = √((Σx² − n·x̄²)/n); the same for y.

| Mode | Regression |
|---|---|
| 1 LINE | y = a + bx |
| 2 QUAD | y = a + bx + cx² |
| 3 EXP | y = a·e^(bx) |
| 4 LOG | y = a + b·ln x |
| 5 PWR | y = a·x^b (the manual prints a + x^b, a misprint: it says that this mode is made linear, which works only for a·x^b) |
| 6 INV | y = a + b/x |

### [16] Ranges

Outside them, Error 2 appears. n is an integer.

| Function | Range |
|---|---|
| sin, cos, tan | DEG: \|x\| < 10¹⁰; RAD: \|x\| < π/180 × 10¹⁰; GRAD: \|x\| < 10/9 × 10¹⁰; tan not at odd multiples of 90°, π/2, 100 |
| sin⁻¹, cos⁻¹ | \|x\| ≤ 1 |
| tan⁻¹, ³√ | \|x\| < 10¹⁰⁰ |
| ln, log | 10⁻⁹⁹ ≤ x < 10¹⁰⁰ |
| yˣ | y > 0: −10¹⁰⁰ < x·log y < 100; y = 0: 0 < x < 10¹⁰⁰; y < 0: x = n, or 0 < \|x\| < 1 with 1/x = 2n−1, and −10¹⁰⁰ < x·log\|y\| < 100 |
| ˣ√y | y > 0: −10¹⁰⁰ < (1/x)·log y < 100, x ≠ 0; y = 0: 0 < x < 10¹⁰⁰; y < 0: x = 2n−1, or 0 < \|x\| < 1 with 1/x = n, and −10¹⁰⁰ < (1/x)·log\|y\| < 100 |
| eˣ | −10¹⁰⁰ < x ≤ 230.2585092 |
| 10ˣ | −10¹⁰⁰ < x < 100 |
| sinh, cosh, tanh | \|x\| ≤ 230.2585092 |
| sinh⁻¹ | \|x\| < 10⁵⁰ |
| cosh⁻¹ | 1 ≤ x < 10⁵⁰ |
| tanh⁻¹ | \|x\| < 1 |
| x² | \|x\| < 10⁵⁰ |
| x³ | \|x\| < 2.15443469 × 10³³ |
| √ | 0 ≤ x < 10¹⁰⁰ |
| x⁻¹ | \|x\| < 10¹⁰⁰, x ≠ 0 |
| n! | 0 ≤ n ≤ 69 |
| nPr | 0 ≤ r ≤ n ≤ 9999999999, n!/(n−r)! < 10¹⁰⁰ |
| nCr | as nPr, and r ≤ 69 |
| ↔DEG, D°M'S | 0°0'0.00001" ≤ \|x\| < 10000° |
| x, y → r, θ | √(x² + y²) < 10¹⁰⁰ |
| r, θ → x, y | 0 ≤ r < 10¹⁰⁰; θ as for sin |
| DRG▶ | DEG→RAD, GRAD→DEG: \|x\| < 10¹⁰⁰; RAD→GRAD: \|x\| < π/2 × 10⁹⁸ |
| ▶DEC | \|x\| ≤ 9999999999 |
| ▶BIN, AND, OR, XOR, XNOR | 1000000000 to 1111111111, 0 to 111111111 |
| the same in PEN | 2222222223 to 4444444444, 0 to 2222222222 |
| the same in OCT | 4000000000 to 7777777777, 0 to 3777777777 |
| the same in HEX | FDABF41C01 to FFFFFFFFFF, 0 to 2540BE3FF |
| NOT | as above, but PEN only up to 2222222221 and HEX up to 2540BE3FE |
| NEG | as above, but BIN from 1000000001 and OCT from 4000000001 |

## Functions and memories in the display (guide)

The upper line shows each function in this form. A form takes as many of the 12 places and of the 142 characters as it has signs; `⁻¹` is one sign, as `tan⁻¹(80÷100)` shows.

| Function | Form | Source |
|---|---|---|
| sin, cos, tan, ln, log | `sin`, `cos`, `tan`, `ln`, `log` | guide p. 14, 15, 22; manual, Display |
| sin⁻¹, cos⁻¹, tan⁻¹ | `sin⁻¹`, `cos⁻¹`, `tan⁻¹` | guide p. 23 |
| yˣ, 10ˣ, eˣ | `^`, `10^`, `e^` | guide p. 13 to 15 |
| √, ˣ√ | `√`, `x√` | guide p. 13, 21 |
| n!, nPr, nCr | `!`, `P`, `C` | guide p. 16, 17 |
| % | `125+10%` without = | guide p. 12 |
| STO, M+, RCL | `110⇒Y`, `25×27M+`, `M=` | guide p. 20 |
| ALPHA or RCL inside an equation | `26510÷Y=`, `4÷ANS=` | guide p. 20, 21 |
| DRG▶ | `90▶RAD`, `ANS▶GRAD` | guide p. 6 |
| →rθ, →xy | `r=`, after ←,→ `θ=`; `x=`, `y=` | guide p. 25 |

- DRG▶ also changes the angular unit of the calculator (guide p. 6).
- The sign M is lit while M is not 0 (guide p. 20: after 0 STO M it is out).
- =, %, STO, M+, M−, DRG▶, →rθ, and →xy end a calculation. The result goes into ANS (manual, Last answer memory).
- STO, M+, and M− first calculate the equation, and then use the result (manual [6]).
- →rθ and →xy also store r or x in X, and θ or y in Y (manual, Memory Calculations).
- RANDOM stores its number in Y. The menu has the items 0 to 3; the digit and ENT give the first number, each further ENT the next one, and ON/C ends it (manual, Random Function). The numbers have three places, 0 to 0.999.
- RCL and ALPHA recall a memory with all 14 digits (manual, Memory Calculations).
- After ON/C, a function still continues with the last result (manual, Chain Calculations).

### Further examples (guide)

| Keys | Display |
|---|---|
| 2 yˣ 4 = ; 4 2ndF ˣ√ 16 = (p. 13) | 16. ; 2. |
| 2ndF 10ˣ 3 = ; log 1000 = (p. 14) | 1'000. ; 3. |
| 2ndF eˣ 5 = ; ln 10 = (p. 15) | 148.4131591 ; 2.302585093 |
| 7 2ndF n! = (p. 16) | 5'040. |
| 6 2ndF nPr 4 = ; 6 2ndF nCr 4 = (p. 17) | 360. ; 15. |
| 0 STO M ; 25 × 27 M+ ; 7 × 3 M+ ; RCL M (p. 20) | 0. ; 675. ; 21. ; 696. |
| √ 2 + 3 = ; 4 ÷ ALPHA ANS = (p. 21) | 4.414213562 ; 0.906163678 |
| tan 45 × 15 + 1.5 = (p. 22) | 16.5 |
| 2ndF tan⁻¹ ( 80 ÷ 100 ) = (p. 23) | 38.65980825 |
| 7 2ndF , 3 2ndF →rθ ; 2ndF ←,→ (p. 25) | 7.615773106 ; 23.19859051 |
| 7.6 2ndF , 23.2 2ndF →xy ; 2ndF ←,→ (p. 25) | 6.985428578 ; 2.993958513 |

### Fractions, times, and number bases (guide)

| Keys | Upper line | Lower line |
|---|---|---|
| 3 ab/c 1 ab/c 2 + 5 ab/c 7 = (p. 19) | `3r1r2+5r7=` | 4r3r14. |
| then ab/c ; ab/c | the same | 4.214285714 ; 4r3r14. |
| then 2ndF d/c ; 2ndF d/c | the same | 59r14. ; 4r3r14. |
| 24 D°M'S 28 D°M'S 35 (p. 18) | empty | 24°28'35" |
| then 2ndF ↔DEG | `24°28°35°=` | 24.47638889 |
| then 2ndF ↔DEG | the same | 24°28'35" |
| 2ndF ▶HEX 1AC (p. 26) | empty | 1AC H |
| then 2ndF ▶BIN | `1AC▶BIN` | 110101100 b |
| then 2ndF ▶PEN | `110101100▶PE` and → | 3203 P |
| then 2ndF ▶OCT | `3203▶OCT` | 654 o |
| then 2ndF ▶DEC | `654▶DEC` | 428. |
| ON/C 2ndF ▶BIN 1011 AND (p. 26) | `1011AND_` | 0 b |
| then 101 = | `1011AND101=` | 1 b |
| then 2ndF ▶DEC | `1▶DEC` | 1. |

- A time is shown as a whole in the lower line while it is entered, and with ° after each part in the upper one (p. 18).
- ab/c and d/c after a result change only the lower line, and pressed again they lead back (p. 19). So does ↔DEG (p. 18).
- A conversion to a base shows the value in the old base before `▶`, not `ANS` (p. 26).
- In a base, numbers have no decimal point (p. 26) and no high strokes (manual [9]).
- The manual [9] shows A to F, NOT, AND, OR, XOR, XNOR, and NEG as keys without ALPHA before them. RANDOM cannot be selected in a base (manual, Random Function).
- "Conversion to seconds and minutes notation" is possible with sexagesimal numbers (manual, Time, Decimal and Sexagesimal Calculations). No example shows it.

### Statistics (guide, manual)

| Keys | Upper line | Lower line |
|---|---|---|
| MODE 1 0 (p. 27) | `Stat 0` | 0. |
| 30 (x,y) 2 DATA | `DATA SET=` | 1. |
| 40 (x,y) 4 DATA ; 50 (x,y) 5 DATA ; 60 (x,y) 7 DATA ; 70 (x,y) 12 DATA ; 80 (x,y) 10 DATA ; 90 (x,y) 8 DATA ; 100 (x,y) 2 DATA | `DATA SET=` | 2. to 8. |
| RCL x̄ ; sx ; σx ; n ; Σx (p. 28) | not shown | 69. ; 17.75686128 ; 17.57839583 ; 50. ; 3'450. |
| MODE 1 0 ; 30 DATA ; 40 (x,y) 2 DATA ; 50 DATA (p. 29) | `Stat 0` ; `DATA SET=` | 0. ; 1. ; 2. ; 3. |
| then ▼ ▼ ▼ (p. 30) | `X2=` with ▲ and ▼ | 40. |
| then 45 (x,y) 3 DATA ; ▼ | `X2=` ; `N2=`, both with ▲ and ▼ | 45. ; 3. |
| then ▼ 60 DATA | `X3=` with ▲ and ▼ | 60. |
| MODE 1 1 ; 6.2 (x,y) 13 DATA ; 7 (x,y) 9 DATA ; 6.8 (x,y) 11 DATA ; 8.7 (x,y) 5 DATA ; 7.9 (x,y) 7 DATA ; 6.5 (x,y) 12 DATA ; 6.1 (x,y) 15 DATA ; 8.2 (x,y) 7 DATA (p. 31) | `Stat 1` ; `DATA SET=` | 0. ; 1. to 8. |
| RCL x̄ ; sx ; σx (p. 32) | not shown | 7.175 ; 0.973579551 ; 0.91070028 |
| RCL ȳ ; sy ; σy | not shown | 9.875 ; 3.440826313 ; 3.218598297 |
| RCL n ; Σx ; Σx² ; Σxy ; Σy ; Σy² | not shown | 8. ; 57.4 ; 418.48 ; 544.1 ; 79. ; 863. |

All numbers of the tables [13] and [14] and of these pages were calculated anew on 2026-12-23 and agree.

- STAT is lit in the statistics mode (guide p. 27).
- The sub-modes are 0 SD, 1 LINE, 2 QUAD, 3 EXP, 4 LOG, 5 PWR, and 6 INV. Another one is chosen with MODE 1 again. A choice clears the data, A to F, X, Y, and ANS, also if it is the same mode (manual, Mode Selection).
- In the statistics mode, the key STO is (x,y), M+ is DATA, and 2ndF M+ is CD (guide p. 3). A to F, X, Y, and M are only available in the normal mode (manual, Memory Calculations). RANDOM works in both modes.
- The sums and all other values except a and b come from the converted data in EXP, LOG, PWR, and INV, for example from ln x (manual, Statistical Calculations). QUAD has no r.
- If there are two values x' in QUAD, 2ndF ←,→ changes between them. Only one number can wait in a calculation with a, b, and c (manual, Quadratic regression).
- DATA without a new entry enters the last data set again (manual [13]).
- A data set without a frequency counts as 1 data item in SD and 2 in the other modes, one with a frequency as 2 and 3. Up to 100 items fit (manual, Data Entry).
- ▼ shows the oldest item first, ▲ goes back. Three times ▼ leads to X2, so N1 is shown too, although 30 was entered without a frequency.
- DATA with an item in the display corrects this item, and with (x,y) the following ones of its set too. The corrected item stays in the display. CD deletes the whole set of the item. ON/C and new values add a set (manual, Data Correction).
- An error occurs from 10¹⁰⁰ on, also in between, for a denominator of 0, for the root of a negative number, and if QUAD has no solution (manual, Statistical Calculation Formulas).

No source has an example for EXP, LOG, PWR, and INV. These values are calculated (mathematics) with the formulas [15] from the data 1 (x,y) 2.5 ; 2 (x,y) 4 ; 3 (x,y) 7 (x,y) 2 ; 5 (x,y) 18:

| Mode | a | b | r | 4 y' | 10 x' | x̄ | Σxy |
|---|---|---|---|---|---|---|---|
| 3 EXP | 1.527593357 | 0.497593536 | 0.999249763 | 11.1793427 | 3.775956534 | 2.8 | 29.81619914 |
| 4 LOG | −0.123490477 | 8.693134877 | 0.856569719 | 11.92775338 | 3.204443775 | 0.899961934 | 47.12304319 |
| 5 PWR | 2.102216408 | 1.193342928 | 0.967713429 | 10.99363855 | 3.694742613 | 0.899961934 | 9.888381521 |
| 6 INV | 14.2888322 | −13.92006803 | −0.716881171 | 10.80881519 | 3.245654616 | 0.473333333 | 12.76666667 |

## Own choices for story 1

No source shows these cases. Tests name them "own choice".

- **Digits:** A result is first rounded to 10 digits of mantissa and then cut to the places of the display. So 1 ÷ 3 × 3 shows `1.`
- **Implied multiplication before a parenthesis** ranks like that of a memory value, above × and ÷: 6 ÷ 2 ( 1 + 2 ) = shows `1.` The manual ranks the other implied multiplications above ÷ too.
- **Error display:** `Error 1` to `Error 4` stands in the upper line, and the lower one is empty. Only ON/C, ◀, ▶, CA, M-CLR, MODE, HOME, OFF, and RESET work then.
- **Place of the error:** Error 2 points to the operation that failed, Error 1 to the first character that does not fit, Error 3 to the operation that was one too many, Error 4 to the end.
- **Error 3:** A pending number or operation is one that waits because a parenthesis or a higher level comes first. An open parenthesis counts as an operation.
- **Error 4** appears at the entry of the character that is one too many.
- **Entering a number:** Further digits after the 10th and a second decimal point have no effect. After Exp, each further digit pushes the exponent to the left, so the last two count. Exp without a number enters 1.
- **+/−** changes the sign of the number or exponent that is being entered. Without a number it enters a minus sign.
- **Two operations in a row:** The later one of + − × ÷ replaces the earlier one. The sign from +/− is not an operation: 42 × +/− 5 stays as it is.
- **= without an entry** repeats the result and changes nothing.
- **A digit after a result** begins a new equation. An operation continues with the result; the equation begins with `ANS`.
- **After playback or ◀ ▶,** a digit is entered at the cursor.
- **The cursor** does not flash, because the engine has no clock.
- **Hidden parts:** While entering, the end of the equation is visible; after =, its beginning.
- **Overflow of the notation:** If a number does not fit into FIX, it is shown as with SCI. TAB is 9 after RESET.
- **SET UP during an entry** keeps the entry.
- **OFF** makes the display empty. Only ON/C works then; M and the settings stay.
- **Keys of the later stories** have no effect in story 1, and so do MODE 1 and the signs of these functions.

The user decided these on 2026-12-23:

- **Cursor after a result or a recalled equation:** ◀ goes to the end and ▶ to the beginning. Typing at once after a recall goes on at the end.
- **An operation with a cleared display** begins the equation with `ANS`. After the start, ANS is 0.
- **Constant:** K repeats the operation that was calculated last: after 45 + 285 ÷ 3 =, 4 = shows `99.` ON/C ends the constant.
- **Implied multiplication:** (1 + 2)(3 + 4) and (1 + 2) 3 multiply like 2 (1 + 2).
- **Length:** The = counts as one of the 142 characters, and `ANS` as three. So 141 characters and = are accepted.
- **Playback:** An equation with `ANS` clears the stored ones and is not stored itself. ▲ or ▼ during an entry shows the stored equation; the entry is lost.
- **Digits:** The 14th digit is rounded.
- **HOME** clears the same as MODE 0.

The build added these:

- **Lower line while editing:** It shows `0.` while the user edits the equation. A digit goes into the equation if the cursor is inside it or right behind a number, otherwise into the lower line. ◀ moves a number from the lower line into the equation; ▶ at the end changes nothing.
- **Cursor:** It steps over `ANS` at once. ◀ stops at the beginning. With the cleared display there is none. The triangle stands below a place, the rectangle around it. Both cover only one place: the first character of `ANS` or of a menu item.
- **Exponent under entry:** It has two digits from the start: 2 Exp shows `2. 00`. DEL takes away its digits, its sign, and then the Exp.
- **DEL after a result or a recall** deletes the last character of the equation.
- **( ) Exp . and +/− after a result** begin a new equation, like a digit.
- **+/− inside the equation** enters a minus sign. It is allowed before a number, a parenthesis, ANS, and K; after a value it is Error 1.
- **Edited numbers** count as they stand, also with more than 10 digits or an exponent with more than 2. A second decimal point is Error 1.
- **Constant:** An error ends it too. It also counts for a number that is the rest of an edited equation.
- **▲ and ▼ during an entry** show the newest equation, also after ON/C. The sign ▲ is lit then. ▲ at the oldest and ▼ at the newest equation have no effect.
- **An operation directly before another one:** While inserting, it stands beside the operation at the cursor, and = gives Error 1 at the second one. Only an operation before the cursor is replaced. While overwriting, the symbol at the cursor is overwritten, as the manual says.
- **Zero in SCI and ENG** has as many places as TAB sets, and the exponent 00: with TAB 2 `0.00 00`.
- **A negative number that FIX rounds to zero** is shown without a minus sign.
- **Error 3:** An operation without a parenthesis or a higher level after it does not wait: 1 + 2 has no pending number.
- **Error 4:** The character that is one too many is not entered. If = is the 143rd one, the equation stays as it is. This also counts the operation and K of a constant calculation; they are not added then.
- **The largest numbers:** From 9.9999999995 × 10⁹⁹ on, the display cuts the number, because it has no exponent for 10¹⁰⁰.
- **OFF** clears ANS too, because only M and the settings stay.
- **2ndF** pressed twice has no effect, and neither has 2ndF before a key without a second label: the key works as usual.
- **Menus:** They show their items above and the digits below, with the rectangle on the first character of the item for ENT. The words `NORMAL STAT`, `TAB 0-9`, `CLEAR MEM?`, and `RESET?` are our own. TAB is chosen only by its digit. HOME, MODE, SET UP, CA, M-CLR, OFF, and RESET also work inside a menu.

## Own choices for story 2

No source shows these cases. The user approved them on 2026-12-23. Tests name them "own choice".

- **Minus sign and power:** The sign from +/− ranks below the powers and the functions after their argument, and above ×: `-2²` is −4, `(-2)²` is 4. In an exponent it belongs to the exponent: `8^-2`.
- **Percent:** % works on the last operation outside all parentheses. With + and −, it takes the percentage of everything before: 100 + 200 + 10 % is 330. With × and ÷, only this product: 10 + 200 × 5 % is 20. Without an operation, it divides by 100.
- **Function without an argument:** If the equation is only a function before its argument, = fills in ANS: √ = shows `√ANS=`. Anywhere else a missing argument is Error 1.
- **Function after a result:** x², x³, x⁻¹, n!, yˣ, ˣ√, nPr, and nCr continue with `ANS`, also with a cleared display. The functions before their argument, π, and memories begin a new equation.
- **Function names:** hyp shows `sinh`, `cosh`, `tanh`, and with 2ndF `sinh⁻¹` and so on. x², x³, and x⁻¹ show `²`, `³`, and `⁻¹`, and ³√ shows `³√`. M− shows `M-`.
- **Cursor:** It steps over a function or a memory at once, and DEL deletes it as a whole.
- **Exact angles:** An argument in RAD counts as a multiple of π/2 other than 0 if it differs from this multiple, rounded to 14 digits, by at most 2 units of the 14th digit: sin π and sin 17π are 0, and tan of π ÷ 2 and of 7π ÷ 2 is Error 2. The key π has 14 digits, and each step of the calculation rounds again. The user decided the tolerance on 2026-12-23.
- **Roots of negative numbers:** An exponent that equals 1 ÷ n, rounded to 14 digits, counts as 1/n: ( +/− 8 ) yˣ ( 1 ÷ 3 ) is −2.
- **Limits:** The table [16] decides, also where mathematics allows more.
- **Constant:** Only + − × ÷ are repeated. An equation with another operation or function last does not change the constant.
- **Place of the error:** Error 2 of a function points to the function. A conversion without `,` is Error 1.
- **STO, RCL, and ALPHA** wait for a memory key and light ALPHA. Another key cancels them and works as usual. ALPHA before a statistics value has no effect in story 2.
- **RCL** with a cleared display or after a result shows the value at once, `M=`. Inside an equation it does the same as ALPHA.
- **hyp** waits for sin, cos, or tan and lights HYP, arc hyp lights 2ndF and HYP (manual, Display). Another key cancels it.
- **DRG** during an entry or after a result changes only the unit, not the number.
- **MDF** changes ANS and the result to the number that the display shows, also where it was cut. Without a result it has no effect.
- **←,→** works only directly after a conversion.
- **RANDOM** shows `RAN DICE` with 0 and 1 and, with ▼, `COIN INT` with 2 and 3. The item is chosen with its digit or ◀ ▶, then ENT. The number does not go into ANS. While a number is shown, only ENT, ON/C, and the keys that clear everything work.

The user decided these on 2026-12-23:

- **After ←,→:** The value in the display goes into ANS, so the calculation goes on with it.
- **After RCL:** The equation goes on with the memory: `M×5%`. ANS stays as it is.
- **Cleared display:** STO, M+, and M− use 0 (STO: manual). DRG▶ and % use ANS, like the functions after their argument.
- **RANDOM:** The upper line shows the name of the item: `RAN`, `DICE`, `COIN`, or `INT`.

The build added these:

- **Endings after a result:** %, STO, M+, M−, and DRG▶ continue with `ANS`, for example `ANS⇒A`, and after RCL with the memory, `A⇒B`. After a recalled equation they calculate this equation anew, without its %.
- **Missing argument:** All keys that end a calculation fill in ANS after a single function: `√ANS%`.
- **Constant:** M+, M−, and STO change it like =. %, DRG▶, →rθ, and →xy do not.
- **Length:** An ending counts as many characters as it shows: `▶GRAD` five, `⇒A` two. →rθ and →xy count as one, like =.
- **Implied multiplication:** A number, a parenthesis, π, or a memory after a function after its argument multiplies like a memory value: `2²3` is 12.
- **π** multiplies without × like a memory value: `6÷2π` is 6 ÷ (2π), and `cos2π` is cos(2π).
- **Playback of %:** An equation that ends with % is stored too, and ▲ shows it with its %. ◀ leads into the equation without it.
- **Minus sign after ˣ√** belongs to the number there, as in an exponent: `3x√-8` is −2.
- **Percent** closes the open parentheses first: `200×(5+5%` is 20.
- **Error 3:** A function before its argument waits only if another function, a parenthesis, or a higher level follows it.
- **Place of the error:** If a conversion fails, or if M gets too large, the cursor goes to the end. Then neither the unit nor a memory changes.
- **`,`** continues with `ANS` like an operation. It is Error 1 inside a parenthesis, a second time, and with every key but →rθ and →xy.
- **θ of →rθ** is above −180° and at most 180°, also in the other units. The origin has θ = 0.
- **RCL ANS** shows `ANS=`. Nothing can be stored in ANS.
- **RCL** keeps the stored equations until a calculation uses the memory. = after RCL has no effect.
- **ALPHA and hyp** pressed twice have no effect. ALPHA before a logical operation has none either, as before a statistics value.
- **MDF** has no effect after RCL and after a recalled equation. After a conversion of coordinates it changes only the value in the display.
- **RANDOM:** In its menu, a digit only selects the item. MODE and M-CLR also work while a number is shown; ON/C then leads from their menu back to the number.
- **DRG** has no effect in a menu, after an error, and while RANDOM shows a number.
- **CA, HOME, MODE 0, and OFF** keep the angular unit. RESET and M-CLR 1 set DEG.

## Own choices for story 3

No source shows these cases. Tests name them "own choice".

The user decided these on 2026-12-23:

- **Decimal point of a fraction:** The lower line ends with a decimal point, `4r3r14.`, as the guide draws it. The manual prints it without one. Here the guide ranks first, because it draws the display itself.
- **Decimal number to fraction:** ab/c after 1 ÷ 3 = shows `1r3.` It looks for the simplest fraction that equals the value, rounded to 14 digits, and fits into the display. If there is none, as for √2, the key has no effect.
- **Time and number:** Time ± time is a time, time ± number a decimal number. Time × or ÷ number is a time, time ÷ time a decimal number: 3°45 − 1 is 2.75, and 3°30 × 1.5 is 5°15'0".

Fractions:

- **Places:** Each digit and each `r` takes one of the 10 places. A result is a mixed number if this fits, otherwise an improper fraction, otherwise a decimal number. So (7/5)⁵ is `16807r3125.`, because 5r1182r3125 needs 11 places (manual [8]).
- **Result as a fraction:** The equation needs at least one fraction; a memory or ANS in the form of a fraction counts. All other numbers have a whole value, also `2E03`, and + − × ÷, the sign, x², x³, x⁻¹, yˣ, √, ³√, and ˣ√ give an exact fraction. A number that is not whole outside a fraction, π, %, or another function makes the result decimal: 1.25 + 2r5 is 1.65 (manual [8]). Inside a fraction, each part can be a decimal number, also from a memory or a parenthesis.
- **Lowest terms:** A result is always reduced. If it is whole, it is a whole number: 1r2 + 1r2 is `1.`
- **Large fractions:** If a numerator or a denominator gets more than 10 digits during the calculation, it goes on with decimal numbers.
- **Entry of a fraction:** A fraction of whole numbers is shown as a whole in the lower line while it is entered, as a time is: `1r.`, then `1r2.` A digit or `r` that does not fit into the 10 places has no effect, and neither has D°M'S. After a number with a decimal point, an Exp, or a time, ab/c moves this number into the equation: `1.2r_`. A decimal point or Exp in the last part moves the parts before it there: `3r_` above and `1.` below.
- **ab/c in the equation:** After a parenthesis, π, or a memory it enters `r`. After a function after its argument, where no value stands before it, and as the third one of a number, it has no effect. A third `r` in an edited equation is Error 1.
- **After `r`** follows a number, π, a memory, or a parenthesis. A function or a minus sign there is Error 1.
- **Mixed numbers:** 3r1r2 is 3 + 1/2, and −3r1r2 is −3.5. The numerator can be larger than the denominator. A denominator of 0 is Error 2, with the cursor on its `r`.
- **+/−** changes the sign of the whole fraction that is being entered.
- **ab/c and d/c after a result:** From a mixed number or an improper fraction, ab/c leads to the decimal number, and from there to the mixed number, or to the improper fraction if only this one fits: `16807r3125.`, 5.37824, `16807r3125.` d/c leads from a mixed or a decimal number to the improper fraction, and from there to the mixed number. If the other form does not fit, or the value is whole, the key has no effect. During an entry d/c has none.

Times:

- **Places:** A time has at most 8 digits. The seconds are rounded to the places that are left, without zeros at their end; minutes and seconds have no zero before them. This follows from 1234°56'46.567" as `1234°56'47"` (manual [10]) and from the smallest time 0°0'0.00001" (manual [16]).
- **Carry:** Seconds that are rounded to 60 carry into the minutes, and 60 minutes into the degrees: 1 ÷ 3 = and ↔DEG show `0°20'0"`, not 0°19'60". Only just below 10000° the seconds are cut instead: `9999°59'59"`.
- **Entry of a time:** The marks appear with the digits: `24°`, `24°28'`, `24°28'35"`. The seconds, or minutes and seconds, may be left out. Only the last part can have a decimal point. A ninth digit and Exp have no effect. D°M'S has no effect for a fourth part, after a decimal point or an Exp, after more than 8 digits, and without a number.
- **Times in an edited equation:** Digits behind a ° that have no ° of their own are the next part. A fourth part is Error 1. D°M'S enters ° only directly behind a digit; behind a number with a decimal point in its degrees or minutes, or with an Exp, = gives Error 1.
- **Large parts:** Minutes and seconds can be 60 or more: 0°0'1500" = shows `0°25'0"`.
- **Ranges:** A time that is entered, or a value for ↔DEG, outside the range of the table [16] is Error 2. 0 is allowed and is `0°0'0"`, also as a result. A calculated time outside the range is shown as a decimal number.
- **Kinds of calculation:** For +, −, and ×, the order does not matter. Number ÷ time, time × time, %, and functions give a decimal number. A sign keeps the time, and +/− changes the sign of the whole time that is being entered. A fraction counts as a number: 1°2'3" r 2 is a time (manual [8]).
- **↔DEG during an entry** calculates the equation as = does, but without the constant K, which it does not change either. Then it shows the other form: a time as a decimal number, everything else as a time. The equation is stored as with =; with ANS or a memory, the stored ones are cleared. With a cleared display it uses ANS, and the upper line shows `ANS=`.
- **ab/c and d/c** have no effect while a time is shown. ↔DEG changes a fraction into a time.
- **Only minutes or seconds:** The app offers no such notation for results, because no source names a key for it.

Both:

- **Going on:** ANS keeps the form in the display. After ab/c, d/c, or ↔DEG, the calculation goes on with the form that is shown, but with all digits.
- **After RCL and after a recalled equation,** ab/c, d/c, and ↔DEG change only the display. The memory, ANS, and the stored answer keep their form.
- **Memories** keep the form of a value. M+ and M− follow the rules for + and −, but M takes the form of the first value while it is 0: 3°45 M+, 1°15 M+, RCL M shows `5°0'0"`.
- **Playback** shows an answer in the form that it had after =.
- **FIX, SCI, and ENG** do not change fractions and times.
- **MDF** changes a time to the value that is shown. A fraction stays as it is.
- **Constant:** A fraction or a time alone counts as a number, and K can be one: after 1r2 + 1r2 =, 2r4 = shows `2r4+K=` and `1.`
- **DRG▶, →rθ, and →xy** give decimal numbers.
- **Cursor and DEL:** Each `r` and each ° is one character. DEL takes the last one of the entry away.

The build added these:

- **Minutes with a decimal point** are possible as the last part: 3 D°M'S 45.5 = is `3°45'30"`. In the equation they have no °, `3°45.5=`, because a ° there gives Error 1.
- **Form of a single value:** Only a calculation makes a mixed number. A memory, ANS, or K alone keeps the form of an improper fraction: 1.65 =, 2ndF d/c, STO A shows `33r20.`, and so does RCL A.
- **Fraction with a time:** Only time ÷ number is a time. Any other fraction with a time, also a mixed number, is a decimal number.
- **ab/c behind an `r` in the equation** moves the number from the lower line into the equation: after `1.2r_`, 5 ab/c shows `1.2r5r_`. +/− there belongs to this number and gives Error 1.
- **D°M'S** has no effect after a result or RCL. After a recalled equation it goes on at its end, like a digit.
- **Error of ↔DEG:** The cursor goes to the end. During an entry, the equation is not stored then, and ANS stays.
- **Playback after ↔DEG** shows the answer that = would show: 1 ÷ 4 2ndF ↔DEG, ON/C, ▲ shows `0.25`.
- **M− with M = 0** takes the form of the value too, with the other sign.
- **Constant:** A fraction as the last thing that is calculated, like `(1+2)r3`, does not change the constant, like a function.
- **Exact constant:** K is the same operand as in the calculation before, with its exact fraction: after 1r2 + 1 ÷ 3 =, 1r2 = shows `5r6.` again.
- **Error 3:** The parts of a fraction wait only for a parenthesis. The whole number and the numerator count as one.
- **Marks in the lower line:** °, ', and " stand behind their digit, like a decimal point, and `r` has a place of its own. The mark for minutes is drawn longer than the high stroke.

## Own choices for story 6 (number bases)

No source shows these cases. The user approved them on 2026-12-23. Tests name them "own choice".

The user decided these on 2026-12-23:

- **Fractional parts** are cut off only at the end of the calculation, toward 0: 111 ÷ 10 × 10 in BIN is `111`, and NEG 111 ÷ 10 is `1111111101` (−3). ANS and the memories get the cut value.
- **Almost whole:** Before a cut, a value that differs from a whole number by at most 2 units of the 14th digit counts as this number, as exact angles do in story 2. So 1 ÷ 11 × 11 in BIN is `1`, not `0`.
- **▶HEX and the others during an entry** calculate the equation as = does, but without the constant K, which they do not change either, and convert the result: 1010 + 11 ▶HEX in BIN shows `1010+11▶HEX` and `d`. An equation that is not complete is Error 1.
- **NEG while a number is entered** changes its sign at once: 111 NEG in BIN shows `1111111001`, NEG again `111`. If the other sign is outside the range, as for 1000000000 in BIN, it has no effect, and neither has it on 0. The complement then counts as typed: a further digit has no effect, and DEL takes its last digit away.

Bases:

- **Changing the base:** The five keys change the base, also with a cleared display: then there is no conversion, and the upper line stays empty. ON/C keeps the base; this follows from the keys of the manual [9]. CA, MODE 0, HOME, OFF, M-CLR, and RESET lead back to decimal numbers.
- **Displayed value:** The number in the display is converted, as after MDF, and then cut: with FIX and TAB 0, 2.7 = shows `3.`, and ▶BIN makes `11` of it. During an entry, the result is rounded in the same way first, so 2.7 ▶BIN is `11` too. A fraction or a time counts with its value.
- **The key of the selected base** works like the others: 111 ▶BIN in BIN shows `111▶BIN`. With decimal numbers, ▶DEC cuts nothing, because the manual names the cut only for the other bases: 2.5 ▶DEC is `2.5`. From 10000000000 on, it is Error 2 (manual [16]).
- **The sign b, P, o, or H** is lit as long as the base is selected, also with a cleared display, in a menu, and after an error.
- **Upper line of a conversion:** After a result, a recalled equation, or RCL it shows the number as it was displayed, without high strokes and without a decimal point at its end: `428▶BIN`, `-159▶HEX`, `2.5▶BIN`. A time has ° after each part, a fraction `r`, and an exponent E: `2°30°0°▶BIN`, `2r1r2▶BIN`, `1.5E05▶HEX`.
- **Going on:** After a conversion, a digit begins a new equation, and an operation continues with `ANS`. ◀, ▶, and DEL lead into an equation that consists only of the new number, because the old digits can be invalid in the new base: 1AC ▶OCT, then ◀ shows `654`. The constant stays.
- **Failed conversion:** If the value is outside the range of the new base, Error 2 appears, the cursor goes to the end, and the base stays.
- **Stored equations:** Each of the five keys clears them. Equations that end with = in a base are stored as usual.

Entering:

- **Digits** that the base does not have, have no effect. Menus take all digits in every base. In HEX, the keys yˣ, √, x², x³, log, and ln enter A to F. After STO, RCL, and ALPHA they mean the memories. A digit A and the memory A look the same in the upper line.
- **Display:** The lower line shows `A`, `b`, `C`, `d`, `E`, `F` (manual, N-Base), the upper one capital letters. The lower line shows no high strokes and no decimal point, also while the user types; the notation of SET UP has no influence.
- **Edited numbers:** Zeros at the beginning do not count. A number with more than 10 other digits is Error 2.
- **Negative numbers** are entered as complements too: 1111111001 in BIN is −7. A number from the gap of HEX, from 2540BE400 to FDABF41C00, is Error 2.
- **Keys without a meaning in a base** have no effect: the decimal point, Exp, ab/c, D°M'S, DRG, MDF, RANDOM (manual), %, `,`, ←,→, and all functions, conversions, and π of the stories 2 and 3. In BIN, PEN, and OCT the keys of A to F have none either. The keys hyp, sin, cos, tan, and π are NOT, AND, OR, XOR, and XNOR; ALPHA before them changes nothing; after 2ndF they have no effect, because sin⁻¹ and the others have none. With decimal numbers, they keep their functions.

Logical operations:

- **Form:** `AND`, `OR`, `XOR`, `XNOR`, `NOT`, and `NEG` in the upper line. Each is one symbol for the cursor and DEL.
- **NOT and NEG** are functions before their argument: they rank like sin, a result before them is not continued, and a missing argument is ANS or Error 1 as for sin. NOT 1011 AND 1101 in BIN is (NOT 1011) AND 1101 = `100`. Without a number under entry, NEG goes into the equation. After a value, NOT and NEG multiply without × like sin: 10 NOT 0 is 10 × NOT 0.
- **AND, OR, XOR, and XNOR** continue with `ANS`, after RCL with the memory: `AAND`. Of two operations in a row, the later one replaces the earlier one, also with + − × ÷. They do not change the constant.
- **Calculation:** NOT, AND, OR, XOR, and XNOR work on the bits of the two's complement in all bases, also in PEN. NOT x is −x − 1; the limits of NOT in the table [16] show this. Only these five cut their operands before the end of the calculation. NEG changes the sign and cuts nothing: NEG ( 111 ÷ 10 ) × 10 is −7, `1111111001`.
- **Ranges:** Entered numbers, operands and results of logical operations, and the end result must be in the range of the base, the operands of NOT and NEG in their own ranges in the table [16]. Otherwise Error 2 appears: at the first digit of an entered number, at the logical operation or NEG, and at the end for the end result, a conversion, and RCL. NEG 1000000000 − 1 in BIN is Error 2 at NEG. Results of + − × ÷ in between can be larger: 111111111 + 1 − 1 in BIN is `111111111`.

Memories:

- **A memory, ANS, or K** counts in a base with all its digits, and the result is cut: with 1.5 in A, A × 10 in BIN is `11`. RCL shows the cut value, but the memory stays as it is. If RCL cannot show the value in the base, Error 2 appears.
- **STO, M+, and M−** store and add the value of the display.

The build added these:

- **Angular unit:** The sign DEG, RAD, or GRAD stays lit in a base.
- **Prefixes:** A key without a meaning ends 2ndF, STO, RCL, and ALPHA, as another key does with decimal numbers.
- **Almost whole:** The unit is that of the 14th digit of the whole number: 0.9999999999998 counts as 1.
- **Digits after ▶DEC:** The equation that ◀ leads into has all digits of the new number, also if the notation shows fewer: with SCI and TAB 0, 1AC ▶DEC shows `4. 02`, and ◀ shows `428`. A fraction or a time that ▶DEC converts keeps its 14 digits.
- **Failed conversion after a result:** ◀ leads into the equation of the result, not to its number. ANS stays.
- **Constant:** A number whose sign NEG changed during its entry counts as a number, so K joins it. NEG in the equation is a function, so K does not.

## Own choices for story 4 (statistics)

No source shows these cases. The user approved them on 2026-12-23. Tests name them "own choice".

The user decided these on 2026-12-23:

- **Number bases:** ▶BIN, ▶PEN, ▶OCT, ▶HEX, and ▶DEC have no effect in the statistics mode.
- **One number in QUAD:** If an equation in QUAD contains a, b, or c, only one number can wait: 1 + 2 × a x² is Error 3. In all other equations of the statistics mode, 5 numbers can wait.
- **Unsuitable data:** A value that the formula cannot convert is Error 2 at DATA, and the data set is not stored: x ≤ 0 in LOG and PWR, y ≤ 0 in EXP and PWR, x = 0 in INV. This also counts for a correction.
- **Frequency:** Only whole numbers from 1 on. Everything else is Error 2 at DATA. A calculated value that is almost whole counts as whole, as in the number bases.

Mode and clearing:

- **Menu:** MODE 1 shows `SD LINE QUAD` with 0 to 2, ▼ leads to `EXP LOG PWR` with 3 to 5, and to `INV` with 6. Only the choice of a sub-mode clears; ON/C leaves the menu, and everything stays. The choice also leads back to decimal numbers and ends the constant.
- **After the choice,** `Stat 0` to `Stat 6` stands in the upper line until the next entry or ON/C.
- **CA and M-CLR 0** clear the data and keep the statistics mode. MODE 0, HOME, OFF, RESET, and M-CLR 1 lead back to the normal mode.
- **M** keeps its value in the statistics mode, and its sign stays lit. MODE and the statistics do not change it.

Entering data:

- **Upper line:** (x,y) is shown as a comma: 75 (x,y) 3 shows `75,_` and `3.` 2ndF `,` is the same symbol, and →rθ and →xy work as in the normal mode.
- **Each value can be an equation:** 2 + 3 DATA enters 5. A fraction or a time is entered as a decimal number. After a result, DATA enters this result, and (x,y) and operations continue with `ANS`.
- **Number of values:** In SD, one value and a frequency; in the other modes, x and y, and a frequency. Too few or too many values are Error 1, as is = with a comma.
- **DATA again** enters the last data set with its frequency directly after DATA. With a cleared display and directly after CD, it has no effect.
- **Too many items:** The data set that would lead above 100 items is Error 3 and is not stored. A frequency of 1 that is typed counts as an item too.
- **An error at DATA** changes no data. ◀ and ▶ lead into the entry: for Error 2 and 3 to its end, unless the calculation of a value failed. If DATA repeats a set, they lead to the cleared display. A selected item stays selected after an error.
- **ANS** gets the number in the display after DATA, while browsing, and after CD, so an operation continues with it: with `X2=` 40 in the display, + 5 DATA corrects X2 to 45.
- **The constant K** stays as it is, and a value for DATA does not use it.
- **FIX, SCI, and ENG** count for all numbers of the statistics too, also for `DATA SET=`.

Browsing and correcting:

- **▲ and ▼** browse the data, except in a menu, after an error, and while RANDOM shows a number; an entry is lost. The first ▼ shows X1, the first ▲ the last item, and 2ndF ▲ always X1. At the ends they have no effect. Without data they have none either. Equations cannot be recalled in this mode, as the manual names the playback only for the normal mode.
- **The signs ▲ and ▼** are lit only while an item is shown, if there is another one above or below.
- **Order:** X1, N1, X2 … in SD, and X1, Y1, N1, X2 … in the other modes. N shows 1 for a set without a frequency.
- **Selected item:** It stays selected while the user types. ON/C, a choice in the menu MODE, and = or another ending of a calculation, but not DATA, end this. RCL ends it only where it shows a value at once; inside an equation it does the same as ALPHA.
- **Correcting:** Values that are not typed stay as they are: 60 DATA at X3 keeps N3. More values than the set has from this item on are Error 1. A frequency that is typed for a set without one counts as an item from then on. DATA without a new entry has no effect.
- **CD** deletes the set, shows `DATA SET=` and the number of sets that are left, and the later sets move up. Without an item in the display, it has no effect.
- **◀, ▶, DEL, =, ab/c, d/c, ↔DEG, and MDF** have no effect directly after DATA and CD, and while an item is shown; the item stays selected.

Values:

- **RCL and ALPHA** work as with the memories: RCL x̄ shows `x̄=`, and the equation goes on with this symbol: `sx²=`. ANS stays. Each value is one symbol for the cursor and DEL. It multiplies without × like a memory value.
- **Forms:** `x̄`, `sx`, `σx`, `n`, `Σx`, `Σx²`, `ȳ`, `sy`, `σy`, `Σy`, `Σy²`, `Σxy`, `r`, `a`, `b`, `c`. x̄ and ȳ take one place.
- **Available values:** SD has only those of x. The other modes have all but c, QUAD has c but not r. RCL and ALPHA with a value that the mode does not have have no effect. In the normal mode, ALPHA with them has no effect, and RCL is cancelled and the key works as usual, as in story 2.
- **Memories:** After RCL and ALPHA, only ANS and the statistics values work. The keys of A to F, X, Y, and M cancel RCL and ALPHA and work as usual.
- **Precision:** Each value is calculated exactly from the data and then rounded to 14 digits. In EXP, LOG, PWR, and INV, the converted data have 14 digits. x' and y' use a, b, and c before their rounding, so QUAD with 1 (x,y) 0 ; 4 (x,y) 3 ; −2 (x,y) 3 has only one value 0 x', `1.`
- **Too large in between:** If n or a sum in the formula of a value is 10¹⁰⁰ or more, the value is Error 2: sx of 1E60 and 2E60, but not x̄. x̄ uses n and Σx, sx and σx also Σx², and those of y in the same way. a and b use n, Σx, Σx², Σy, and Σxy, r also Σy², and a, b, and c in QUAD also Σx³, Σx⁴, and Σx²y. x' and y' use the sums of the coefficients.
- **Missing data:** n and the sums are 0 without data. A value whose denominator is 0 is Error 2: x̄ without data, sx with n = 1, a, b, x', and y' without data or if all x are equal, r also if all y are equal. QUAD needs three different x.
- **x' and y'** end a calculation, as DRG▶ does. The upper line shows `3y'` and `46x'`, and ANS gets the result. With a cleared display they use ANS. In SD they have no effect. They do not change the constant.
- **Two values x' in QUAD:** The first one is (−b + √(b² − 4c(a − y))) ÷ (2c), so that the example [13] fits. ←,→ shows the other one, which goes into ANS; the upper line stays `22x'`. With one value it has no effect. If c is 0, x' is that of the line. If there is none, Error 2 appears.
- **Place of the error:** If a statistics value fails, the cursor goes to its symbol, also after RCL. If x' or y' fails, it goes to the end.
- **Limits of x' and y':** Error 2 appears for y' with x ≤ 0 in LOG and PWR and x = 0 in INV, and for x' with y ≤ 0 in EXP and PWR and y = a in INV. If b is 0, x' is Error 2, except in QUAD with c.
- **Other functions,** fractions, times, π, DRG, MDF, and RANDOM work as in the normal mode. The label STAT VAR of the key ALPHA has no effect, because no source explains it.

The build added these:

- **Length:** DATA counts as one character for Error 4, like =. `x'` and `y'` count as two.
- **Place of Error 1 at DATA:** With too many values, the cursor goes to the comma that is one too many, with too few values to the end.
- **End of the selection:** = and the other endings end it also if they fail, and so does RCL that shows a value at once. ON/C ends it too when it leaves an error or RANDOM.
- **DATA after RCL** enters the value that is shown, as after a result.
- **DATA while Stat 0 to Stat 6 is shown,** and every other key that has no effect with a cleared display, keep this text.
- **CD** works only while the item itself is in the display, not while the user types a new value for it.
- **Going on after DATA, CD, and at an item:** Digits begin a new equation, and all operations and endings that continue with a result continue with the number in the display: `ANS`.
