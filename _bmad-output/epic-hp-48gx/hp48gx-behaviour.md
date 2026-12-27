# HP 48GX: keys and behaviour cases from the guides of HP

Sources (both read as page images; the text layer is badly damaged):

- **UG** = HP 48G Series User's Guide, Edition 8, December 1994, part 00048-90126. PDF page = see image; for example UG 1-1 = PDF 15, UG 5-1 = PDF 59, UG A-1 = PDF 437. <https://literature.hpcalc.org/community/hp48g-ug-en.pdf>
- **QSG** = HP 48G Series Quick Start Guide, Edition 5, January 1994. QSG 1-1 = PDF 11, QSG 2-1 = PDF 15, QSG 3-1 = PDF 31. <https://literature.hpcalc.org/community/hp48g-qsg-en.pdf>

Notation: `LS` = left shift (purple), `RS` = right shift (green), `α` = alpha. `LS(EVAL)` = press LS, then the key EVAL. `[A]`..`[F]` = menu key; `[E:REAL]` = menu key E, label REAL. `[?:X]` = press the menu key with the label X; no menu line that proves its position was found. Digits are typed key by key.

## 1. The 49 keys

Six keys in rows 1 to 4, five keys in rows 5 to 9 (ENTER is double width). Layout: UG 1-9 (rows 1, 2), UG 1-5 (rows 3 to 7), UG 2-3 and 3-9 (whole keyboard). Alpha letters: UG 2-3.

**No page shows a photo or drawing with all shifted labels.** The table is put together from the pages named in the last column. Column "Proof": **P** = a page ties the label to this key (text or small key diagram); **S** = the page proves only the label and its shift, and the place on this key comes from general knowledge of the device: check it against a photo.

**Checked on 2026-12-27:** a scan and two photos of the front (hp48gx-look.md) show all labels at the places of this table, also those marked S. The label for RS(+) is `: :`. CANCEL stands below ON.

"(menu)" = no left-shift label is described: the label is printed in green only, and LS opens the command menu of the same application (UG 1-6, 1-7).

| Row.Col | Key | Left shift | Right shift | Alpha | Proof, pages |
|---|---|---|---|---|---|
| 1.1 | blank (menu A) | - | - | A | P UG 1-9 |
| 1.2 | blank (menu B) | - | - | B | P UG 1-9 |
| 1.3 | blank (menu C) | - | - | C | P UG 1-9 |
| 1.4 | blank (menu D) | - | - | D | P UG 1-9 |
| 1.5 | blank (menu E) | - | - | E | P UG 1-9 |
| 1.6 | blank (menu F) | - | - | F | P UG 1-9 |
| 2.1 | MTH | RAD | POLAR | G | RAD S UG 4-4; POLAR P QSG 3-11 |
| 2.2 | PRG | (menu) | CHARS | H | P QSG 2-8 |
| 2.3 | CST | (menu) | MODES | I | P QSG 2-15 |
| 2.4 | VAR | (menu) | MEMORY | J | P QSG 2-15 |
| 2.5 | ▲ | (menu) | STACK | K | P UG 1-8, QSG 2-15 |
| 2.6 | NXT | PREV | MENU | L | PREV P UG 3-9; MENU S UG 1-10 |
| 3.1 | ' (tick) | UP | HOME | M | S UG 5-12 |
| 3.2 | STO | DEF | RCL | N | S UG 5-13, 2-11 |
| 3.3 | EVAL | →NUM | UNDO | O | →NUM S UG 12-8; UNDO P QSG 9-2 |
| 3.4 | ◀ | PICTURE | - | P | P UG 1-8, QSG 2-12 |
| 3.5 | ▼ | VIEW | - (RS shows the menu keywords, UG G-51) | Q | P UG 1-8, G-51 |
| 3.6 | ▶ | SWAP | - | R | P UG 1-8, 3-4 |
| 4.1 | SIN | ASIN | ∂ | S | ASIN P UG 1-4; ∂ S UG 7-5 |
| 4.2 | COS | ACOS | ∫ | T | S UG 12-2, 7-5 |
| 4.3 | TAN | ATAN | Σ | U | S UG 12-2, 7-5 |
| 4.4 | √x | x² | ˣ√y | V | S UG 3-3, 12-1 |
| 4.5 | yˣ | 10ˣ | LOG | W | S UG 12-2 |
| 4.6 | 1/x | eˣ | LN | X | P UG 1-5 (enlarged key) |
| 5.1 | ENTER | EQUATION | MATRIX | none | P QSG 2-10, 2-11 |
| 5.2 | +/- | EDIT | CMD | Y | P QSG 2-14, UG 2-10 |
| 5.3 | EEX | PURG | ARG | Z | PURG S UG 5-12; ARG P UG 3-5 |
| 5.4 | DEL | CLEAR | - | none | P UG 1-8, 3-5 |
| 5.5 | ← (backspace) | DROP | - | none | P UG 1-8, 3-5 |
| 6.1 | α | USER | ENTRY | none | S UG 30-5, 2-9 |
| 6.2 | 7 | (menu) | SOLVE | 7 | P QSG 2-12 |
| 6.3 | 8 | (menu) | PLOT | 8 | P QSG 2-13 |
| 6.4 | 9 | (menu) | SYMBOLIC | 9 | P QSG 2-13 |
| 6.5 | ÷ | ( ) | # | / | P (via alpha sheet) UG 2-3; shifts UG 2-6, 15-2 |
| 7.1 | LS (left shift) | - | - | none | P QSG 2-10, UG 3-9 |
| 7.2 | 4 | (menu) | TIME | 4 | P QSG 2-13 |
| 7.3 | 5 | (menu) | STAT | 5 | P QSG 2-13 |
| 7.4 | 6 | (menu) | UNITS | 6 | P QSG 2-13 |
| 7.5 | × | [ ] | _ | × | P (alpha sheet) UG 2-3; UG 2-6 |
| 8.1 | RS (right shift) | - | - | none | P QSG 2-11, UG 3-9 |
| 8.2 | 1 | (menu) | I/O | 1 | P QSG 2-14 |
| 8.3 | 2 | (menu) | LIBRARY | 2 | P QSG 2-14 |
| 8.4 | 3 | (menu) | EQ LIB | 3 | P QSG 2-14 |
| 8.5 | − | « » | " " | − | P (alpha sheet) UG 2-3; UG 2-6 |
| 9.1 | ON (CANCEL when on) | CONT | OFF | none | P UG 2-3, 1-8, QSG 1-3 |
| 9.2 | 0 | = | → | 0 | P (alpha sheet) UG 2-3 |
| 9.3 | . | , | ↵ (new line) | . | P (alpha sheet) UG 2-3 |
| 9.4 | SPC | π | ∠ | space | P UG 2-3; ∠ also QSG 3-10 |
| 9.5 | + | { } | `: :` (tag) | + | P (alpha sheet) UG 2-3 |

Total: 4×6 + 5×5 = 49 (UG A-11 and QSG 2-9 also say 49 keys).

Alpha with shifts, UG 2-3: `α LS letter` = lowercase letter (A to Z). `α RS letter`: A α, B β, C Δ, D δ, E ε, F θ, G γ, H η, I ∞, J |, K ↑, L λ, M ', N μ, O Ω, P ←, Q ↓, R ρ, S σ, T τ, U %, V ~, W ω, X x̄, Y ±, Z Π. Other keys, LS / RS: ENTER & / @, DEL ! / ¡, ← ? / ¿, 4 $ / ¢, 5 £ / ¥, 6 ¤ / °, 1 == / ≠, 2 < / >, 3 ≤ / ≥, α lowercase lock / insert-replace.

Number of a key for user keys (UG 30-5): row, column, `.`, plane; plane 1 = unshifted, 2 = LS, 3 = RS, 4 = α, 5 = α LS, 6 = α RS.

## 2. Cases

Start state for each case unless noted: empty stack, STD, Degrees, rectangular, base DEC, MTH menu, HOME without variables. **★ = proposed for the first story (15 cases).** "Printed" quotes the display of the guide. Results are right-aligned on the stack line. The menu line of a printed screen sometimes comes from an earlier example or from a TEACH-loaded calculator; compare it only where the column "Menu line" is filled.

`MTH-1` = `VECTR MATR LIST HYP REAL BASE`, each with a tab (submenu).

### Start, stack, arithmetic

| ID | ★ | Keys | Printed display | Menu line | Page |
|---|---|---|---|---|---|
| C01 | ★ | none (empty stack) | `{ HOME }` / `4:` `3:` `2:` `1:` | MTH-1 | QSG 2-9, 2-6 |
| C02 | ★ | 123 . 4; then +/-; then ON | command line `123.4`, then `-123.4◆` (◆ = cursor); ON deletes it | MTH-1 | UG 2-2 |
| C03 | ★ | 85 ENTER 31 − | `1: 54` | MTH-1 | UG 3-2 |
| C04 | ★ | 3.7 RS(1/x) 1/x | `1: .764331510286` | MTH-1 | UG 3-2 |
| C05 | ★ | 45 √x 12 × | `1: 80.49844719` | MTH-1 | UG 3-2 |
| C06 | ★ | 4.7 ENTER 2.1 yˣ | `1: 25.7872779682` | MTH-1 | UG 3-2 |
| C07 | ★ | 2401 SPC 4 RS(√x) | `1: 7` | MTH-1 | UG 3-2, 3-3 |
| C08 | ★ | 12 ENTER 3 + 7 ENTER 9 +; then × | `2: 15` `1: 16`; then `1: 240` | MTH-1 | UG 3-3 |
| C09 | ★ | 23 LS(√x) 13 ENTER 9 ×; − 5 ENTER 7 ÷; + | `2: 529` `1: 117`; `2: 412` `1: .714285714286`; `1: 412.714285714` | MTH-1 | UG 3-3 |
| C10 | ★ | 13 ENTER 8 + √x; 9 LS(▶); ÷ | `1: 4.58257569496`; `2: 9` `1: 4.58257569496`; `1: 1.96396101212` | MTH-1 | UG 3-4 |
| C11 | ★ | 47.5 1/x ENTER; 4 yˣ; + | `2:` and `1:` `2.10526315789E-2`; `1: 1.96438026103E-7`; `1: 2.10528280169E-2` | MTH-1 | UG 3-4, 3-5 |
| C12 | ★ | 2.3031 RS(1/x) RS(EEX); + | `2: .83425604152` `1: 2.3031`; `1: 3.13735604152` | MTH-1 | UG 3-5, 3-6 |
| C13 | | 12 SPC 100 RS(α) RS(yˣ); ENTER − | command line `12 100 LOG ◆`; `1: 10` | MTH-1 | UG 2-9, 2-10 |
| C14 | ★ | 39.3 ENTER, LS(+) 1 SPC 2 SPC 4 SPC 8 ENTER, LS(÷) 4 SPC 5 ENTER, 7 ENTER, .99479 ENTER; ←; DEL; RS(EVAL) | `4: { 1 2 4 8 }` `3: (4,5)` `2: 7` `1: .99479`; after ← `4: 39.3` `3: { 1 2 4 8 }` `2: (4,5)` `1: 7`; after DEL empty; after UNDO as before DEL | MTH-1 | QSG 2-4, 2-6 |
| C15 | | 62.5 1/x | `1: .016` | MTH-1 | QSG 3-3 |
| C16 | | 20 ENTER 2 +/- yˣ | `1: .0025` | MTH-1 | QSG 3-3 |
| C17 | | 4 ENTER 2 ENTER 5 √x × LS(1/x) × | `1: 350.174049835` | MTH-1 | QSG 3-3 |

C14 has about 29 presses with all steps; the first four stack levels need 24. It can be split.

### Menus, scientific functions, angles, display modes

| ID | ★ | Keys | Printed display | Menu line | Page |
|---|---|---|---|---|---|
| C18 | | 145 ENTER 15 MTH [E:REAL] [A:%] | `15◆` stays in the command line when MTH is pressed; then `1: 21.75` | `% %CH %T MIN MAX MOD` | QSG 3-7 |
| C19 | | 6 MTH NXT [?:PROB] [C:!] | `1: 720` | `COMB PERM ! RAND RDZ` + blank | QSG 3-7 |
| C20 | | 1.79 ENTER LS(SPC) ×; MTH [E:REAL] NXT NXT [F:R→D]; LS(EVAL) | `'1.79*π'`; `'R→D(1.79*π)'`; `322.2` | `RND TRNC FLOOR CEIL D→R R→D` | UG 12-8 |
| C21 | | 25.2589 LS(4) NXT [C:→HMS] | `1: 25.153204` | `DATE+ DDAYS →HMS HMS→ HMS+ HMS-` | UG 12-8 |
| C22 | | .5 LS(SIN) (Degrees; keys derived) | text: 30 degrees | - | UG 20-16 |
| C23 | | LS(MTH), .5 LS(SIN) (Radians; keys derived) | annunciator `RAD` (UG 1-3); text: 0.524 radians, **rounded**, compare 3 digits only | - | UG 20-16, 4-4 |
| C24 | | LS(SPC) SIN; LS(EVAL) (Degrees; keys derived) | `'SIN(π)'`; then `.0548...`, only 4 digits printed | - | UG A-2 |
| C25 | | RS(CST) α F ▶ 2 ENTER [F:OK]; RS(7) ▼ ▼ [F:OK]; LS(×) 1 SPC 1 SPC 2 SPC 5 +/- SPC 3 SPC 6 +/- ENTER; [F:SOLVE]; ON | form shows `[ (.138588719273,.9…` (forms ignore FIX); stack in **2 FIX**: `1: Roots:` / `[ (0.14,1.00) (0.1…` | - | QSG 5-9, 5-10 |
| C26 | | RS(CST) | title `CALCULATOR MODES`; `Std`, `Degrees`, `Rectangular`; BEEP checked, CLOCK and `FM,` not | blank, `CHOOS`, blank, `FLAG CANCL OK` | UG 4-1 |

C25 has about 32 presses, but it is the only printed FIX result with a full key sequence. A short FIX test (`2 ENTER LS(CST) [?:FMT] [?:FIX]`, UG 4-10) has no printed result; UG 4-2 only says that FIX rounds and groups by commas.

### Complex numbers, symbolic, fractions

| ID | ★ | Keys | Printed display | Menu line | Page |
|---|---|---|---|---|---|
| C27 | | 4 +/- √x | `1: (0,2)` | - | QSG 3-10 |
| C28 | | ' SIN LS(÷) .6 LS(.) 2 EVAL | `1: (2.12429548041,` / `2.9933770649)` | - | QSG 3-12 |
| C29 | | ' 1 ÷ 62.5 ENTER; EVAL | `'1/62.5'`; `.016` | MTH-1 | QSG 3-4 |
| C30 | | 7.896 LS(9) NXT [C:→Q] | `1: '987/125'` | `↑MAT ↓MAT →Q →Qπ` `\|` `APPLY` | UG 16-6 |
| C31 | | ' LS(÷) α X + α Y ▶ yˣ 2 LS(9) [B:EXPA] (keys derived) | `'X^2+2*X*Y+Y^2'` | `COLCT EXPA ISOL QUAD SHOW TAYLR` (UG 20-27) | UG 20-18 |
| C32 | | LS(MTH) ' α Y LS(0) SIN α X yˣ 2 ENTER ' α X LS(9) [C:ISOL] (**Radians**; keys derived) | general solution (default): `'X=s1*√(ASIN(Y)*(-1)^n1+π*n1)'` | as C31 | UG 20-16 |

C32 is the closest printed case to "solve an equation with X^2". The guides explain QUAD (UG 20-15), but no worked example with a printed result was found.

### Units

| ID | ★ | Keys | Printed display | Menu line | Page |
|---|---|---|---|---|---|
| C33 | | RS(6) [A:LENG] 4 [E:FT] 39 [F:IN] − | `1: 9_in` | `M CM MM YD FT IN` | UG 10-8 |
| C34 | | RS(6) NXT [?:PRESS] 10 [B:ATM]; LS [F:MMH] | `1: 10_atm`; `1: 7600_mmHg` | `PA ATM BAR PSI TORR MMH` | QSG 3-14 |

UNITS menu, page 1: `LENG AREA VOL TIME SPEED MASS` (QSG 2-13).

### Binary integers, lists, arrays

| ID | ★ | Keys | Printed display | Menu line | Page |
|---|---|---|---|---|---|
| C35 | | MTH [F:BASE] [?:BIN] RS(÷) 1100 ENTER RS(÷) 1010 ENTER MTH [F:BASE] NXT [?:LOGIC] [?:AND] (**base BIN**; keys derived) | `1: # 1000b` (OR `# 1110b`) | - | UG 15-1, 15-4 |
| C36 | | LS(+) 3 SPC 2 SPC 1 ENTER LS(+) 4 SPC 5 SPC 6 ENTER; + | `2: { 3 2 1 }` `1: { 4 5 6 }`; `1: { 3 2 1 4 5 6 }` | MTH-1 | UG 17-4 |
| C37 | | as C36, but instead of +: MTH [C:LIST] [F:ADD] | `1: { 7 7 7 }` | `OBJ→ SORT REVLI ΠLIST ΣLIST ADD` | UG 17-3 |
| C38 | | LS(×) 2 SPC 3 +/- SPC 4 ENTER LS(×) 1 +/- SPC 2 SPC 8 ENTER MTH [A:VECTR] [B:DOT] (keys derived) | `1: 24` | `ABS DOT CROSS V→ →V2 →V3` (UG 13-6) | UG 13-4 |

C35: UG 15-4 assumes wordsize 24; AND and OR of these values do not depend on it, NOT does.
Matrix with a printed result: QSG 7-14, `[[ -2 2 -3 ][ 2 1 -6 ][ -1 -2 0 ]]`, MTH [B:MATR] NXT [B:EGV] gives level 1 `[ -3 5 -3 ]`; about 30 presses in the MatrixWriter.

### Variables, program, errors

| ID | ★ | Keys | Printed display | Menu line | Page |
|---|---|---|---|---|---|
| C39 | | 6.05 ENTER ' α α O P T I O N α STO VAR; [A]; ' [A] ENTER; 6.15 LS [A] [A] | after VAR empty stack; `1: 6.05`; `1: 'OPTION'`; `3: 6.05` `2: 'OPTION'` `1: 6.15` | `OPTIO` + 5 blank | UG 5-12 |
| C40 | | 3 ENTER ' α L STO 5 ENTER ' α W STO VAR; [B:L] [A:W]; × | `2: 3` `1: 5`; `1: 15` | `W L` + blank (the guide also shows `EXAM`, made by TEACH) | QSG 4-10 |
| C41 | | LS(−) 3 yˣ LS(SPC) × 4 × 3 ÷ RS(.) LS(EVAL) ENTER; ' α α V O L α STO 4 VAR [A:VOL] | `1: « 3 ^ π * 4 * 3 /` / `→NUM »`; `1: 268.082573107` | `VOL` first (the guide also shows variables of earlier examples) | UG 29-7 |
| C42 | ★ | 1 ENTER + (keys derived) | message `Too Few Arguments` (error 201), beep | - | UG A-3, B-9, QSG 9-1 |
| C43 | ★ | 1 ENTER 0 ÷ (keys derived) | message `Infinite Result` (error 305) | - | UG B-2; flag -22 clear, D-2 |
| C44 | | ' 4 + 5 RS(×) α LS F α LS T EVAL (keys derived) | `+ Error: Inconsistent Units` (error B02) | - | UG 10-9, B-2 |

- C39 has 28 presses in all steps, C41 has 27 (25 without the new line RS(.)).
- C41: the second program on UG 29-8 (`« → r '4/3*π*r^3' →NUM »`) prints `268.082573106`. The last digit differs because the order of the operations differs (true value 268.0825731063...). Both values are read clearly.
- C42 to C44: only C44 shows the form `<command> Error: <message>`. The guides print no screen picture of an error, so the split into two lines and the name before `Error:` are **not** proved for C42 and C43. ON or any other key clears the message (QSG 9-1).

The starred cases: C01 to C12, C14, C42, C43.

### Check of the numbers

C04 to C06, C10 to C12, C17, C20, C21, C24, C28, C34 and C41 were compared with a double-precision or hand calculation; all agree within the printed digits, except the known last digit of C41.

## 3. First start and resets

| Topic | What the guides say | Page |
|---|---|---|
| First switch-on | Only: the current directory path is `{ HOME }`. HOME is the only directory. No message is described. | UG 1-1, 5-4 |
| `Memory Clear` | Only in the message list: error 005, "HP 48 memory was cleared." The guides do not say when it appears (first start, after NO, or both), where it stands on the display, or what clears it. Check with the original ROM. | UG B-5 |
| `Try To Recover Memory?` | Shown at the top of the display after a memory reset, after a beep. Menu line: `YES` on key A, `NO` on key F, the other four empty. YES tries to recover the variables of HOME and port 0; NO does the full reset to the factory state. What is shown after YES or NO is not printed. | UG 5-18, A-10 |
| Empty stack | `{ HOME }` in the second line of the status area, a line below it, then `4:` `3:` `2:` `1:`, menu line `VECTR MATR LIST HYP REAL BASE`. With a one-line command line: `3:` `2:` `1:` + the command line. | QSG 2-6, 2-9; UG 1-1 |
| ON-C (system halt) | Hold ON, press C, release both. Clears the stack, local variables, the three LAST variables, PICTURE; clears flag -62; HOME becomes current; **MTH menu active**; stored objects in HOME and port 0 stay. "The empty stack display should appear." | UG 5-16, A-9 |
| ON-A-F (memory reset) | Hold ON, A, F together; release A and F; release ON to continue, or press B and then release ON to cancel. | UG 5-17 |
| ON + / ON − | Contrast darker / lighter (hold ON). | QSG 1-3 |
| ON-E | Self-test, repeats until ON-C; shows `IROM OK` and `IRAM OK` when good. | UG A-10, A-11 |
| ON-D, then E | Keyboard test: `KBD1`; press the 49 keys from the upper left, row by row; after the last key (+) `KBD1 OK`. Useful as a test of the key matrix. | UG A-11 |
| Power loss | Message `Power Lost` (error 006): switched on after a power loss. | UG B-8 |
| Free memory | LS(VAR) [?:MEM], empty HP 48GX: approximately `127000` bytes, without cards. | UG A-1 |
| New RAM card | `Invalid Card Data` can appear if a RAM card has ports that were never used. | QSG 9-1 |
| Switch-off | RS(ON); automatic after 10 minutes. | QSG 1-3 |

## 4. Default modes after a memory reset

UG D-1: all system flags are clear by default, except the wordsize flags -5 to -10. UG 5-18: NO restores the factory-default state. From these two:

| Mode | Default | Flags | Page |
|---|---|---|---|
| Number format | Standard | -49, -50 clear | UG D-5, 4-1 |
| Angle | Degrees, no annunciator | -17, -18 clear | UG D-2, 4-1 |
| Coordinates | Rectangular | -16 clear | UG D-2, 4-1 |
| Error beep | on | -56 clear | UG D-5, 4-6 |
| Clock display | off | -40 clear | UG D-4 |
| Clock format, date format | 12-hour, month/day/year | -41, -42 clear | UG D-4 |
| Fraction mark | period | -51 clear | UG D-5 |
| Level 1 | multi-line, up to four lines | -52 clear | UG D-5 |
| Binary base | DEC | -11, -12 clear | UG D-2 |
| Wordsize | not clear; the **value is not printed** (64 is likely, unproved) | -5 to -10 | UG D-1 |
| Symbolic results and constants | symbolic | -2, -3 clear | UG D-1 |
| ISOL, QUAD | general solution | -1 clear | UG D-1 |
| Infinite result | error | -22 clear | UG D-2 |
| Overflow, underflow | no error: ±9.99999999999E499, 0 | -21, -20 clear | UG D-2 |
| Last arguments | saved | -55 clear | UG D-5 |
| Alpha lock | α twice | -60 clear | UG D-6 |
| User mode | off | -62 clear | UG D-6 |
| Entry mode | immediate | - | UG 2-8 |
| Directory, menu | HOME; MTH menu (stated for the system halt only) | - | UG 5-16 |

Reset of the flags without loss of memory: LS(CST) [?:FLAG] NXT [?:RESET] (UG 4-9, QSG 9-2). Useful before each case.

## 5. Doubtful or contradictory in the guides

1. QSG 2-10 shows the MTH menu as `VECTR MATR HYP PROB REAL BASE`. All other pages show `VECTR MATR LIST HYP REAL BASE`. Probably an early ROM: use the second.
2. QSG 2-15 shows `BEEPER` in the MODES form; UG 4-1 and QSG 1-4 show `BEEP`. Check in ROM revision K before testing this label.
3. UG D-2 names a key `RS(2D)`; no such label was found on the keyboard pages. Probably left over from the HP 48SX.
4. UG 13-4 prints ABS of `[ 2 -3 4 ]` as `5.3851648`, too short for STD (full value 5.38516480713). Not used as a case.
5. UG 10-9 writes RS(UNITS) for UFACT; QSG 3-15 uses LS(UNITS), which fits the command menu.
6. The guides are older than ROM revision K may be: screens can differ in small details.
7. In the C25 form the guide does not show the full roots; the ellipsis hides them.

## 6. Computer keyboard

Our own choice. One rule covers all letters: a letter presses the key beside which it stands in white. So after α the computer keyboard types text.

| Computer keyboard | Calculator key |
|---|---|
| 0 to 9, also on the number pad | the digit |
| . or , | . |
| + − * / | + − × ÷ |
| A to F | the six menu keys |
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

- The character counts, not the place on the keyboard, and upper and lower case are the same.
- A computer key holds its calculator key as long as it is down, so Esc and C together are ON-C.
- With Ctrl, Alt, or the Windows key, nothing happens.
- Tab stays free, because in the browser it moves the focus (epic-web-version, decision of 2026-12-26). So the same keys can work in the web version.
