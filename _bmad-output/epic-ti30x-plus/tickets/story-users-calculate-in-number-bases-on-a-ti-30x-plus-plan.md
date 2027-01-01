---
title: 'Users calculate in number bases on a TI-30X Plus'
type: feature
ticket: '24'
created: '2027-01-01'
status: built
baseline_revision: '653c331db6d80b1f657bcbe6b5cf2d9c0d80a926'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-calculate-in-number-bases-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-20, INV-1, INV-2, INV-3

**Problem:** HEX, BIN, and OCT in the MODE menu cannot be set, 2nd [base n] and 2nd [A] to 2nd [F] do nothing, and the calculator has no bitwise operators.

**Approach:** The set base becomes a mode. The evaluator reads each typed number in its base and calculates with the values that exist; only the result of an entry on the home screen takes the form of the base. One menu with three tabs types the conversions, the signs of a base, and the operators.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 24 leaves goes there too, under "The build added".
- INV-3: the engine keeps no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- In DEC, an entry without a symbol of this story calculates and shows as before.
- The range and the two's complement are written in one place, for typed numbers, results, and RECALL VAR.

**Never:**
- The kept state (6), the true look (7), the web model (8).
- Bases in lists, statistics, distributions, the table, and `Expr=`, which work only in DEC.
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-20 | Examples of p. 52 to 54 | every row | the listed screen | none |
| REQ-20 | Digit E beside EE | DEC: 1, 2nd [E], h ; 1 EE 2 | 30 ; 100 | none |
| REQ-20 | Sign beside a variable | b = 3: 10 with the sign b ; 10 with the variable b | 2 ; 30 | none |
| REQ-20 | Zeros before a number | 000000000001b | 1 | none |
| REQ-20 | More than 10 digits | 11111111111b | none | Overflow, the entry after clear |
| REQ-20 | n/d takes a number with its sign | FFh, n/d, 5 enter | 51 | none |
| REQ-20 | Stored result | HEX: 7÷2→x ; then DEC: x | 3h ; 3 | none |
| REQ-20 | Empty line | 255 enter, 2nd [base n] 1 enter | ans▸Hex with FFh | none |
| REQ-20 | Toggle of a converted result | DEC: 127▸Hex enter ◂▸≈ | 7Fh◂▸ with 127 | none |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `ModeMenu.cs` -- `ModeSettings`; the row of the bases is `NotBuilt` (l.43), the last use of it and of `Set: null`
- `MathMenu.cs` -- `MathTab`, `MathItem` with `FollowsAnswer`; the pattern for the three tabs
- `Items.cs` -- `Symbol`: constants, `IsNumberPart` (l.261), `IsConversion` (l.288), `IsChoice`, the table of functions; `ToText`. EE has the text `E`; `StatisticsMark` and `ConstantMark` show how a symbol gets a mark
- `Evaluator.cs` -- `EvaluateRow` (l.342) starts at `Sum`; `StartsOperand` (l.428); `Number` (l.968); `Surroundings` (l.77); the conversions in `Evaluate` (l.111-206); `Function` refuses complex arguments; `ValueOf` (l.767) evaluates the text of f and g
- `Entry.cs` -- `CountOperand` (l.303) decides what n/d and the other templates take
- `ClassicForm.cs` (l.54-151) -- which neighbours need parentheses; nCr and nPr as the pattern for operators with blanks
- `StoredOperation.cs` (l.46, 79, 100) -- binding of an operation, and digits that join
- `Ti30xResult.cs` -- `Parts` as the pattern of a special form; `Choose`, `Toggle`, `In(NumberFormat)`, `DigitRow`
- `Ti30xCalculator.cs` -- `PressSecondForEntry` (l.598) has no case for 2nd + 1 to 6 and 9; `PressInMathMenu` (l.994), `ChooseInTabs` (l.1109); `Recall` (l.825) and its screen (l.2744); `Evaluate` (l.2645), `ToggleLast` (l.2583), `AddToHistory` (l.2610); the five keys: `OpenEditor`, `OpenStatMenu`, `OpenTableMenu`, `OpenExpression`, 2nd + `Digit8`; `PressInHistory` handles 2nd [expr-eval] itself
- `Ti30xScreen.cs`, `Screens.cs` -- signs of the status line; `Error` (l.158), `Menu` with tabs (l.277)
- `Layout.cs` (l.332), `DotFont.cs` -- the characters of a symbol; the glyphs
- `src/Calcseum.Ti30xPlus.Plugin/DotDisplay.cs` (l.118) -- draws the signs of the status line
- `tests/cases/ti-30x-plus.json` -- three cases change: l.186 (bases cannot be set), l.76 and l.448 (2nd [base n] as a key without function); `Keys.cs` holds the names of the keys and the text form

## Tasks & Acceptance

**Execution:**
- [x] `NumberBase.cs` (new), `ModeMenu.cs`, `Items.cs`, `Evaluator.cs`, `Ti30xResult.cs`, `Ti30xCalculator.cs` -- tracer bullet: HEX, BIN, OCT set, digits A to F, numbers read in the base, results with sign and two's complement, Overflow and Syntax -- REQ-20
- [x] `MathMenu.cs`, `Ti30xCalculator.cs`, `Screens.cs`, `Items.cs`, `Evaluator.cs` -- the menu base n; the signs of TYPE, the conversions of CONVR, and the operators of LOGIC with their levels -- REQ-20
- [x] `Ti30xCalculator.cs`, `Ti30xError.cs`, `Screens.cs` -- Change mode to DEC. at the five keys, also from the history; RECALL VAR, ◂▸≈, `op=`, f( and g( -- REQ-20
- [x] `Entry.cs`, `ClassicForm.cs`, `StoredOperation.cs` -- numbers with letters and signs as one operand; the operators beside templates in one line -- REQ-20
- [x] `Ti30xScreen.cs`, `DotFont.cs`, `Layout.cs`, `DotDisplay.cs` of the plugin -- H, B, O, the bold digits A to F, the signs of TYPE -- REQ-20
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples, Verification, and the matrix with its source; the three earlier cases; layout tests with the measures; a click test of `2's(FF)` -- proof
- [x] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices, state of the model -- documentation

**Acceptance Criteria:**
- REQ-20: WHEN the user follows the examples of p. 52 to 54, the TI-30X Plus shall show their printed results.
- INV-3: The engine shall have no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass unchanged, except the three that the Code Map names.

## Implementation Notes

- `NumberBase.cs` holds the enum and `NumberBases` with the range, reading, and writing; `BitwiseLogic.cs` (new, not in the Code Map) holds the operators. The evaluator has the levels `Logic` (11) and `Conjunction` (10) above `Sum`.
- A digit A to F is a symbol whose text is one private character, which the font draws as a bold letter; `ToText` gives the plain letter. A sign of TYPE counts as a part of its number, so that templates, CLASSIC, and the stored operation take it with the digits without rules of their own.
- A result in a base is `IsExact`, so that FIX, SCI, and ENG leave it alone and ◂▸≈ in DEC makes it decimal. A variable stores it without its sign.
- The check of the five keys stands in `Press`, before the home screen and the history. Design Notes say that no open page needs a check; the page `op=` can be opened in HEX, and the same check covers it.
- Further own choices are recorded under "The build added" of story 24.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
| --- | --- | --- | --- |
| `Evaluator.WholeNumber`: a typed number outside its range gives Overflow in the check of the syntax alone | medium | patch | `NumberBases.Read` runs before the test of `IsCheck`, while `DecimalNumber` returns before its range; `TableSetup`, `DataEditor.SetFormula`, and `Functions.Check` then show Overflow in place of Syntax, Formula, or `Error` in a cell |
| `Ti30xResult.InBase` and `BitwiseLogic.Whole` use the 13 digits of a value, not the 10 shown | low | patch | Real, and the same as iPart, which also takes the 13 digits; the rule stays, but ti30x-behaviour.md did not state it and no case showed it |

## Design Notes

- **One place for the bases:** `NumberBase.cs` holds the enum, the digits and the limits of each base, reading (digits to a whole number) and writing (a whole number to digits with its sign). HEX reads and writes modulo 2^40, OCT 2^30, BIN 2^10. HEX is narrower than its 10 digits, so reading checks the limits after the two's complement.
- **Own symbols:** the digits A to F and the signs h, b, d, and o are symbols of their own, apart from EE and the variables b and d. A to F show as `A` to `F`; the signs have the text form `ʰ`, `ᵇ`, `ᵈ`, `ᵒ`, but are drawn as h, b, d, and o.
- **Reading a number:** `Number` first collects the digits and letters, then looks for a sign of TYPE, else takes the set base. A letter starts an operand too. In base 10, a number reads as before, also with E and the point.
- **Levels:** two new levels above `Sum`: and, nand, and over them or, xor, xnor. `EvaluateRow`, parentheses, and arguments start at the top one.
- **Result:** the base comes in after the value of the entry, in `Evaluator.Evaluate` and only for the home screen, so that `ans`, →, and the history get the same whole number. A result in a base holds its base; `In(NumberFormat)` leaves it alone. ◂▸≈ goes to decimal in DEC and keeps the form in another base.
- **f and g:** `ValueOf` evaluates the text with the base DEC in its surroundings.
- **Five keys:** one check before the key opens its application, so that no page opens and the entry stays. A base can be set only on the home screen or after a page has closed, so no open page needs a check.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the example 2's(FF) of p. 54 by mouse, with H in the status line
- `git status` and the diff: no picture or page of the guidebook
