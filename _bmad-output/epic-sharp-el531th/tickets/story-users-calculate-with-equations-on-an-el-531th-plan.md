---
title: 'Users calculate with equations on an EL-531TH'
type: feature
ticket: '1'
created: '2026-12-23'
status: built
baseline_revision: '0170765575e3ca1b55bd0a14227fd726f26958bb'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-sharp-el531th/el531th-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-01, REQ-02, REQ-03, REQ-04, REQ-05, REQ-06, REQ-07, REQ-08, REQ-09, REQ-10, REQ-15, REQ-23, INV-1, INV-2, INV-3, INV-4

**Problem:** Calcseum has no calculator that takes a whole equation. The Sharp EL-531TH is the first one, and all later stories of the epic build on its equation editor.

**Approach:** A new engine and a new plugin with a plain drawing. The engine keeps the equation as a list of symbols that the user can edit, and calculates it when = is pressed.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, page, or text of a manual in the repository.
- INV-2: each test case names its source: manual with example number, guide with page, or "own choice".
- INV-3: the engine runs without a user interface, a clock, and static state.
- INV-4: the app and the plugin interface are unchanged.
- Exact decimal digits, never binary floating point.
- Expected values come from el531th-behaviour.md. If an example contradicts a rule there, the example counts; report it.

**Never:**
- Functions, angular units, memories, the ANS key, % and MDF (story 2); fractions, time, number bases (story 3); statistics (story 4); the true look and the computer keyboard (story 5). Their keys are there and do nothing.
- Code shared with, or changes to, the other models.

## I/O & Edge-Case Matrix

"Table" is the one of this name in el531th-behaviour.md. `_` is the cursor.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-02 | Two lines | `0.32÷`; `1.6 Exp 19`; `=` | `0.32÷_` and `0.`; `0.32÷_` and `1.6 19`; `0.32÷1.6E19=` and `2. −20` | none |
| REQ-02 | Long equation | more than 12 characters: entering, after =, cursor in the middle | the end, the beginning, the part with the cursor; an arrow on each side that hides something | none |
| REQ-03 | Arithmetic | tables [1] and [2]; `6÷2(1+2)=` | the listed displays; `1.` | none |
| REQ-04 | Constant | table [3] | the listed displays, `45+K=`, `K×40=` | none |
| REQ-05 | Editing | `3×5+2=`, ◀ to the 5, then DEL 6 =, or 2ndF INS 6 = | `20.` | none |
| REQ-05 | DEL at the end; INS, then ON/C; INS, then RESET | — | the last character goes; still overwriting; inserting again | none |
| REQ-06 | Playback | table [1]; more than 142 characters together | the listed equations and answers; the oldest are gone | none |
| REQ-07 | Notation | table SET UP, by digit and by ◀ ▶ ENT | the listed displays with FIX, SCI, or ENG | ON/C leaves the menu |
| REQ-08 | Digits | `24÷7=`; `1÷6=`; `1÷3×3=`, then `−1=` | `3.428571429`; `0.166666666`; `1.`, then `−1. −14` | none |
| REQ-09 | Error 1, 2 | `2+)=`; `5÷0=`; `9 Exp 99×10=` | Error 1; Error 2; Error 2 | lower line empty |
| REQ-09 | Error 3, 4 | 24 and 25 pending operations, 10 and 11 pending numbers; 142 and 143 characters with = | a result and Error 3; accepted and Error 4 | as above |
| REQ-10 | Place | `1+5÷0=`, then ◀ or ▶ | the equation with the cursor on ÷ | ON/C clears instead |
| REQ-15 | Chain | `6+4=`; `+5=` | `10.`; `ANS+5=` and `15.` | none |
| REQ-23 | Clearing | each row of the clearing table, OFF, HOME | entry, ANS, stored equations, and settings as listed | none |

## Decisions

The user decided these on 2026-12-23, because no source shows the cases. Tests name them "own choice".

- **Cursor:** After a result or a recalled equation, ◀ goes to the end and ▶ to the beginning. Typing at once after a recall goes on at the end.
- **Operation with a cleared display:** The equation begins with `ANS`. After the start, ANS is 0.
- **Constant:** K repeats the operation that was calculated last: `45+285÷3=`, then `4=` shows `99.` ON/C ends the constant.
- **Implied multiplication:** `(1+2)(3+4)` and `(1+2)3` multiply like `2(1+2)`.
- **Length:** The = counts as one of the 142 characters, and `ANS` as three. So 141 characters and = are accepted.
- **Playback:** An equation with `ANS` clears the stored ones and is not stored itself. ▲ or ▼ during an entry shows the stored equation; the entry is lost.
- **Digits:** The 14th digit is rounded.
- **HOME** clears the same as MODE 0.

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-sharp-el531th/el531th-behaviour.md` -- keys, display, rules, tables, and the section Own choices for story 1
- `src/Calcseum.Hp35/Hp35Number.cs` -- pattern for a decimal floating-point number on `BigInteger` with exact results rounded once; here 14 digits and an error instead of a limit
- `src/Calcseum.Datamath/DatamathKey.cs`, `DatamathCalculator.cs` -- pattern for the key enum (digits first) and an engine with `Press` and a display
- `src/Calcseum.Datamath.Plugin/{DatamathModel,DatamathView,CalculatorKey,KeyPlace,CaseDrawing,Paint}.cs` and the project file with `PluginFolder` -- pattern for a plugin
- `git show f03255e:src/Calcseum.CasioMg880.Plugin/` -- precedent for a plain drawing: `Paint.DrawLabel` with system font, `CaseDrawing`, `CalculatorKey`
- `src/Calcseum.CasioMg880.Plugin/LiquidCrystalDisplay.cs` -- pattern for LCD segments and signs
- `src/Calcseum.App/Calcseum.App.csproj` and `scripts/package.ps1` -- find `src/*.Plugin` on their own; do not change
- `tests/Calcseum.Datamath.Tests/Keys.cs`, `tests/Calcseum.Datamath.Plugin.Tests/{WindowDriver,DatamathWindowTests}.cs` -- patterns for key sequences as text and for tests in the window
- `tests/Calcseum.App.Tests/StartTests.cs` (`BuildPutsEachPluginIntoItsOwnFolder`), `DatamathWindowTests.cs` (`AppFindsAndStartsTheModel`) -- list all plugins; add the new one

## Tasks & Acceptance

**Execution:**
- [x] `Calcseum.slnx`, `src/Calcseum.SharpEl531th/`, `src/Calcseum.SharpEl531th.Plugin/` -- projects, all 49 keys, and `2+3=` from a click to the display -- the thinnest path through all layers
- [x] `src/Calcseum.SharpEl531th/` -- number with 14 digits, and its display in NORM1, NORM2, FIX, SCI, and ENG -- REQ-07, REQ-08
- [x] `src/Calcseum.SharpEl531th/` -- equation of symbols, and its evaluation with priorities, limits, and the place of an error -- REQ-03, REQ-09
- [x] `src/Calcseum.SharpEl531th/` -- entry, cursor, INS, DEL, visible part, constant, chain, playback, menus, clearing, OFF -- the other requirements
- [x] `tests/Calcseum.SharpEl531th.Tests/` -- each row of the tables, of the clearing table, and of the matrix, with its source -- proof
- [x] `src/Calcseum.SharpEl531th.Plugin/` -- plain case with all keys and their second labels, both lines, exponent, high strokes, arrows, signs, and both cursors -- REQ-02
- [x] `tests/Calcseum.SharpEl531th.Plugin.Tests/`, the two tests named in the Code Map -- clicks, each key reaches the engine, each sign and character is drawn, start with `--model` -- proof
- [x] `README.md`, `el531th-behaviour.md` -- state and use of the model; the decisions above and own choices that the build adds -- documentation

**Acceptance Criteria:**
- REQ-01: WHEN the app starts with `--model "Sharp EL-531TH"`, the app shall show the model with `0.` and DEG.
- INV-4: The folders `src/Calcseum.App` and `src/Calcseum.Plugins` shall have no change in this story.
- INV-2: All earlier tests shall pass; only the two lists of plugins named in the Code Map change.

## Implementation Notes

## Plan Change Log

## Review Triage Log

Pass 1, quick: 0 high, 0 medium, 6 low, 0 false, 0 maybe-false.

| # | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| 1 | Error 4 in a constant calculation changes the equation | low | patch | True: `Calculate` assigns the completed equation before the length check, so ◀ shows a `+K` that nobody typed. The behaviour document says that the equation stays as it is. |
| 2 | The rectangle surrounds one character, not all of `ANS` or a menu item | low | patch | True: `DrawCursor` has the fixed width of one place. The cursor of a dot display covers one place, and only our own text promises more. The text and the comments change, not the display. |
| 3 | Two operations in a row are merged only to the left of the cursor; with overwriting, `3+5` with the cursor on 5 and × changes the + | low | patch | True: `Equation.Enter` looks only at `BeforeCursor`. The second case contradicts the manual, which overwrites the data under the cursor: fix it. The first case, an operation inserted before another one, gives Error 1 at its place: document and test it. |
| 4 | Three tests name the manual for own choices or for cases without a source | low | patch | True: zero in SCI and ENG and the sign of a number rounded to zero are in no rule; ▲ after ON/C and the display after an error are own choices. Breaks INV-2. |
| 5 | README and comments put the 2ndF label at the top left | low | patch | True: `CaseDrawing` centres a label that stands alone, for example OFF, CA, and INS. |
| 6 | No test shows that RESET sets TAB back | low | patch | True: `Clearing` checks only NORM1, which ignores TAB. The code is right. |

All six are patched. The patch of row 4 showed one more test with the wrong source (◀ stops at the beginning); it is corrected too.

## Design Notes

- One symbol of the equation is what the cursor steps over: a digit, `.`, `E`, the sign, an operation, a parenthesis, `ANS`, `K`. `ANS` is one symbol of three characters.
- The sign from +/− and the operation − are different symbols. `42×-5` needs that.
- `K` carries its value, so a recalled equation shows and gives the same answer.
- A pending number or operation is counted in the evaluation, so Error 3 and its place come from one pass.
- The engine gives the plugin one display value: the 12 visible places, the cursor and its form, arrows, the lower line, exponent, and signs. The plugin contains no rules.
- The menus are small states in the engine that use the same two lines.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test Calcseum.slnx` -- expected: all pass
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: the package contains `plugins/sharp-el-531th`

**Manual checks (if no CLI):**
- Unpacked package: tables [1] to [3] by mouse; an error, then ◀
- `git status` and the diff: no picture or page of a manual
