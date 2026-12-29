---
title: 'Users calculate in MathPrint on a TI-30X Plus'
type: feature
ticket: '1'
created: '2026-12-29'
status: built
baseline_revision: 'cb7ffcb4e59f666f6158845d2bb858c2bf2901c8'
route: 'full'
route_source: 'auto'
risk: 'high'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-01, REQ-02, REQ-03, REQ-05, REQ-06, REQ-07, REQ-08, REQ-09, REQ-10, REQ-12, INV-1, INV-2, INV-3, INV-4

**Problem:** Calcseum has no calculator that shows fractions, roots, and powers as in a textbook. The TI-30X Plus MathPrint is the first one, and all later stories of its epic build on its editor, its layout, and its history.

**Approach:** A new engine and a new plugin `ti-30x-plus` with a plain drawing. The engine keeps the entry as a tree of templates, lays it out in its own dot font on 192 × 72 dots, and evaluates it exactly as a fraction where it can, else with 13 digits.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository; the dot font is our own drawing.
- INV-2: each test case names its source from ti30x-behaviour.md: guidebook page (`G p. 16`), reading (`D13`), or `Own choice`. No expected value without a source.
- INV-3: the engine runs without a user interface, a clock, and static state.
- INV-4: `src/Calcseum.App` and `src/Calcseum.Plugins` stay unchanged.
- Exact decimal digits on `BigInteger`, never binary floating point. Where the device differs from the guidebook, the reading applies.

**Never:**
- Exact roots, π, e, the toggle key, MODE, Classic, variables (story 2); scientific functions, probability, the MATH menus (story 9); switching off and the kept state (story 6); the true look and the computer keyboard (story 7); the web model (story 8). Their keys are there and do nothing.
- Code shared with, or changes to, the other models.

## I/O & Edge-Case Matrix

"Examples" and "Dn" are the table and the readings of ti30x-behaviour.md.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-01 | Start | `--model "TI-30X Plus MathPrint"` | empty line, cursor, DEG | none |
| REQ-02, 03, 05, 09, 12 | Examples | every row | the listed entry and result | none |
| REQ-02 | Full screen | 3%*5000, + 2.3%*7300, × 280 | four lines; 317.9 in a line of its own | none |
| REQ-02 | Editing | 12345 enter ▲ ▲ enter ◀ ◀ 9; insert; delete; 300 digits | 12395 (D15); the section Entry; no chequered cursor (D3) | none |
| REQ-02 | Reset | 2nd [reset]; 2; clear | menu RESET; MEMORY CLEARED (D2); empty screen, history and `ans` empty | 1 leaves the menu |
| REQ-03 | Nesting | fraction in root in fraction; 2 xⁿ ×4, then xⁿ; 1+2 n/d 3; (1+2) n/d 3 | textbook form in dots; four levels, chequered cursor, no fifth (D14); 5/3; 1 (D13) | none |
| REQ-05 | Order | 2^3^2; 3 x² x²; (−)3 x²; 4×(2+3 enter; 200+10% | 512; 81; -9; 20 (D11); 200.1 (D12) | none |
| REQ-06 | Digits | 2÷3, − .6666666666; D7; 1 EE (−)99 ÷ 10 | 0.666666667, 6.67E-11 (D8); the D7 values; 0 (D10) | none |
| REQ-07 | History | √ of a pasted entry; 2nd ▲ in a denominator; D4 | 6.08276253; entry in the denominator; top `ans+1`, 116, 37 entries | none |
| REQ-08 | 2nd | 2nd; 2nd 2nd | 2ND on; off, next key first function | none |
| REQ-10 | Errors | D9 rows; 2nd [quit] | the four messages laid out as Errors; after clear the entry, cursor at its end; home screen, empty | clear, quit |
| REQ-12 | Fractions | n/d 1.2+1.3 ▼ 4; D5 row; D6 rows; 225÷4 | 0.625; the D5 results; 1, 3/4; 56.25 | none |

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-ti30x-plus/ti30x-behaviour.md` -- all rules, keys (Keyboard D1), Examples, Errors, Clearing, readings
- `src/Calcseum.SharpEl531th/` (`El531thNumber.cs`, `Equation.cs`, `Evaluator.cs`, `Fraction.cs`, `Playback.cs`, `El531thDisplay.cs`) -- pattern for a BigInteger decimal, an editable entry, an evaluator with priorities, exact fractions, history, a display record; copy the method, not the code (13 digits, other rounding and range)
- `src/Calcseum.SharpEl531th.Plugin/` (`El531thModel`, `El531thView`, `CalculatorKey`, `KeyPlace`, `CaseDrawing`, `Paint`, `DotMatrix`, `LiquidCrystalDisplay`) and its csproj (`PluginFolder`, Avalonia and Plugins with `ExcludeAssets="runtime"`, `AvaloniaResource`) -- pattern for the plugin; `git show dacba05 -- src/Calcseum.SharpEl531th.Plugin/` for its plain drawing
- `src/Calcseum.App/Calcseum.App.csproj`, `scripts/package.ps1` -- take `src/*.Plugin` by themselves; no change
- `tests/Calcseum.SharpEl531th.Tests/` (`Keys.cs`, `SharedCase.cs`, `SharedCaseTests.cs`) and `tests/cases/el-531th.json` -- pattern for steps as text read from a shared file (`group`, `source`, `steps`; csproj `None Include="..\cases\…"`)
- `tests/Calcseum.SharpEl531th.Plugin.Tests/` (`WindowDriver.cs`, csproj with `..\Calcseum.Hp35.Plugin.Tests\TestAppBuilder.cs`) -- pattern for window tests by click
- `tests/Calcseum.App.Tests/StartTests.cs:31-41` and `tests/Calcseum.Datamath.Plugin.Tests/DatamathWindowTests.cs:144` -- lists of plugin files and model names; add `ti-30x-plus` and `TI-30X Plus MathPrint`
- `Calcseum.slnx` -- add the four projects

## Tasks & Acceptance

**Execution:**
- [x] `Calcseum.slnx`, `src/Calcseum.Ti30xPlus/`, `src/Calcseum.Ti30xPlus.Plugin/` -- projects, all 45 keys of D1, and `2 + 3 enter` from a click to the dots -- tracer bullet through all layers; it fixes `Ti30xKey`, `Ti30xScreen`, and the entry tree
- [x] `src/Calcseum.Ti30xPlus/` (part A) -- `Ti30xNumber` with 13 digits and range, exact rationals, evaluation of the tree in the order of the section Order, the four errors, the fraction format, and the result text of the section Digits -- REQ-05, 06, 09, 10, 12
- [x] `src/Calcseum.Ti30xPlus/` (part B) -- entry tree with cursor, overwrite, insert, delete, templates and four levels, 2nd, `ans` before an operator, history of 37 with paste, error screen, quit, reset menu, dot font in two sizes, layout of entries and results on the four lines with scrolling by dot rows and ▲ ▼ -- REQ-02, 03, 07, 08, 10
- [x] `tests/Calcseum.Ti30xPlus.Tests/`, `tests/cases/ti-30x-plus.json` -- each row of Examples and of the matrix, with its source; layout tests on the dots for nesting and the full screen -- proof
- [x] `src/Calcseum.Ti30xPlus.Plugin/` -- plain case with the 45 keys and their second labels after D1, the dots, 2ND and DEG as text, the chequered cursor held for about two seconds by the view -- REQ-01, REQ-02
- [x] `tests/Calcseum.Ti30xPlus.Plugin.Tests/` and the two lists of the Code Map -- each key reaches the engine by click, start with `--model` -- proof
- [x] `README.md`, `BUILD.md`, `CLAUDE.md`, `ti30x-behaviour.md` -- state of the model; own choices that the build adds -- documentation

**Acceptance Criteria:**
- INV-4: The folders `src/Calcseum.App` and `src/Calcseum.Plugins` shall have no change in this story.
- INV-2: All earlier tests shall pass; only the two lists of plugins named in the Code Map change.
- INV-3: The engine shall have no Avalonia reference, no timer, and no static mutable field.

## Implementation Notes

- Built by one agent in one pass; part A and part B were small enough not to split after the tracer bullet.
- The engine keeps values as exact rationals with a flag for decimal; a decimal value is always rounded to 13 digits (`Value`, `Ti30xNumber`). Powers with a non-integer exponent that is not exact use ln and exp on whole numbers with 45 digits (`Powers`), never binary floating point.
- `Ti30xScreen.Dots` holds the four text lines without the cursor; `Ti30xScreen.Cursor` is a pattern that the view turns over, so the view can show the chequered cursor in its place for 2 seconds.
- The test notation adds `[entry]` for the entry line, `<line; line>` for all visible lines, and `{2ND DEG ▲ ▼ FULL}` to the golden examples; `−` subtracts, `⁻` in the text is the negative sign.
- The own choices of the build are in the new section "Own choices of story 1" of ti30x-behaviour.md.

## Plan Change Log

## Review Triage Log

Pass 1, quick: 0 high, 1 medium, 7 low, 2 false, 1 maybe-false (12 findings; one was also found by the orchestrator).

| # | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| 1 | Parentheses around a mixed number double on each repeat or paste | medium | patch | True: `WithParentheses` wraps every `MixedTemplate` at `i > 0`, also one that already stands between `(` and `)`; enter on an empty line and a paste feed the stored entry back. |
| 2 | xⁿ templates side by side go from left to right: `2 xⁿ 3 ▶ xⁿ 2` gives 64 | maybe-false | defer | `Postfix` applies each power to the value so far. No source shows the side-by-side form; a reading of the device would settle it. |
| 3 | The case "Decision of 2026-12-29" checks negative fractions | medium | patch | True: the decision of the story says the tests check only positive ones, and the behaviour document has no source for `-{2/3}`; the regex of `SharedCaseTests` lets "Decision of" through. |
| 4 | Comments cite decisions of 2026-12-29 that do not exist | false | reject | Both decisions are in the Notes of the story: 37 entries whatever their length, full above 300 digits. |
| 5 | Ties away from zero are not documented | low | patch | True: section Digits does not state it, and the section Own choices does not list it, while `NumberTests` relies on it. |
| 6 | The source of the REQ-06 own-choice case says 0.000000001, the document 0.0000000005 | low | patch | True: the text of the case contradicts the documented limit. |
| 7 | `CalculatorsAreIndependent` expects `ans` 0 with only "G p. 8" | low | patch | True: `ans` is 0 at the start is an own choice. |
| 8 | The case "clear removes the entry, the history stays" checks own choices under a guidebook source | low | patch | True: `clear <>` on an empty line and ▲ bringing the history back are under Screen in Own choices. |
| 9 | An empty field shows a plain block, a filled one the block with ▸ | low | patch | True: `Layout.cs:62` and `:95` use `CursorForm.Block` in a field, against the own choice "at the end of a field of a template it is a block with ▸". |
| 10 | `DotFont.Glyphs` is a static mutable collection | low | patch | True: `Dictionary` and `string[]` are mutable; the reflection test skips init-only fields. Never mutated, but the AC says no static mutable field. |
| 11 | delete at the end does not end insert | false | reject | The own choice ends insert when the cursor moves; delete at the end removes the character before it, and the cursor stays at the end of the entry. |
| 12 | No ▲ while clear hides the history | low | patch | True: `Screens.cs:63` sets `MoreAbove` only for `scroll > 0`, although ▲ reaches the hidden pairs. |

## Design Notes

- Names: engine `Calcseum.Ti30xPlus`, plugin `Calcseum.Ti30xPlus.Plugin` with `PluginFolder` `ti-30x-plus`, model name `TI-30X Plus MathPrint`.
- Engine API: `Ti30xCalculator.Press(Ti30xKey)` and `Screen`. `Ti30xScreen` holds `bool[,] Dots` (64 rows × 192 of the four lines, or the whole menu or message), status flags (`Second`, `Deg`, `MoreAbove`, `MoreBelow`), `CursorFull`, and `Lines`, a text form of what is visible, for tests. The font and the layout live in the engine because scrolling by dot rows needs their measures; the plugin only paints dots and keys.
- The chequered cursor: the engine sets `CursorFull` on a refused key and clears it on the next key; the view shows it for about two seconds (own choice, no clock in the engine).
- Entry tree: a row is a list of items; an item is a character or a template (`Fraction(num, den)`, `Mixed(whole, num, den)`, `Root(index?, radicand)`, `Power(exponent)` after its base, `Reciprocal(den)`). The cursor is a path of row and place. Part A evaluates this tree; parts A and B are built by two agents at once after the tracer bullet.
- Values: a result is an exact rational while the entry holds a fraction template and no decimal number and every step stays rational, else a `Ti30xNumber`. A decimal result goes into `ans` rounded to 13 digits; a fraction stays exact. Range: below 1E-99 becomes 0 (D10), 1E100 and above is Overflow (own choice beside D9, D10).
- Case notation, golden examples: `{a/b}` fraction, `w{a/b}` mixed, `√{x}`, `{n}√{x}`, `x^{n}`; a screen line is `[entry|result]`.
  `"2nd √ 25 enter [√{25}|5]"`, `"4 2nd U 5 ▼ 9 enter [4{5/9}|{41/9}]"`, `"2 ÷ 3 enter [2/3|0.666666667] − .6666666666 enter [ans-.6666666666|6.67E-11]"`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- `dotnet test tests/Calcseum.App.Tests` and `dotnet test tests/Calcseum.Datamath.Plugin.Tests` -- expected: all pass with the new lists
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: the package contains `plugins/ti-30x-plus`

**Manual checks (if no CLI):**
- Unpacked package: ten rows of Examples by mouse beside the device; the quadratic formula of p. 17 gives -2 and comes back with ▲ enter
- `git status` and the diff: no picture or page of the guidebook
