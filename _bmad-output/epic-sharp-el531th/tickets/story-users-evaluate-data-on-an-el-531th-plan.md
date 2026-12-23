---
title: 'Users evaluate data on an EL-531TH'
type: feature
ticket: '4'
created: '2026-12-23'
status: built
baseline_revision: '79e67eecdfa31fe867ff2d3371b2a2188fe16272'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-sharp-el531th/el531th-behaviour.md', '_bmad-output/epic-sharp-el531th/tickets/story-users-evaluate-data-on-an-el-531th.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-21, REQ-22, INV-1, INV-2, INV-3, INV-4

**Problem:** MODE 1 and the keys DATA, CD, (x,y), x', y', and those of the statistics values do nothing on the EL-531TH.

**Approach:** The calculator gets a statistics mode with seven sub-modes and a list of data sets. The mode decides what the keys mean. The values are calculated from the data whenever an equation uses them.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, page, or text of a manual in the repository.
- INV-2: each test case names its source: manual with example number, guide with page, mathematics, or "own choice".
- INV-3: the engine runs without a user interface, a clock, and static state that changes.
- INV-4: the app and the plugin interface are unchanged.
- Expected values come from el531th-behaviour.md; its Own choices for story 4 apply. If an example contradicts a rule there, the example counts; report it.
- The normal mode keeps its results and displays. Of the earlier tests, only the row "Own choice: MODE 1" in `MenusAndSecondFunction` changes; `KeysOfLaterStoriesDoNothing` gets a new name and keeps its cases.

**Never:**
- The true look and the computer keyboard (story 5).
- Code shared with, or changes to, the other models.

## I/O & Edge-Case Matrix

The table Verification of the story has further rows; all of them become tests, except the one for the packaged app.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-21, REQ-22 | Examples | tables [13], [14]; rows of guide p. 27 to 32 | the listed displays, lines, and signs | none |
| REQ-21 | Calculated | the data of the calculated table in EXP, LOG, PWR, INV | its values | none |
| REQ-21 | Menu | MODE 1 ; ▼ ; ▼ ; 6 | `SD LINE QUAD` ; `EXP LOG PWR` ; `INV` ; `Stat 6` | none |
| REQ-21 | Two x' | QUAD, data (1,2) (2,3) (3,2): 2 x' ; ←,→ ; 3 x' ; ←,→ | 1. ; 3. ; 2. ; no change | 4 x': Error 2 |
| REQ-21 | Precision | QUAD, data (1,0) (4,3) (−2,3): 0 x' ; ←,→ | 1. ; no change | none |
| REQ-21 | Waiting numbers | 5 ; in QUAD with a, b, or c: 1 | a result | one more: Error 3 |
| REQ-21 | Failed value | SD without data: 1 + RCL x̄ =, ◀ | cursor on `x̄` | Error 2 |
| REQ-22 | Limit | 100 items in SD, 50 pairs in LINE | accepted | one more: Error 3, data unchanged |
| REQ-22 | Unsuitable | LOG: 0 (x,y) 1 DATA ; SD: 5 (x,y) 2.5 DATA | n is 0 | Error 2 |
| REQ-22 | Correction with ANS | `X2=` 40.: + 5 DATA | `X2=` 45. | none |
| REQ-22 | Deletion | SD: 1, 2, 3 DATA ; ▼▼▼ CD ; ▼▼▼ | `DATA SET=` 2. ; `X2=` 3. | none |
| REQ-22 | Other keys | ◀ ▶ DEL = ab/c d/c ↔DEG MDF after DATA, after CD, and at an item | display and selected item unchanged | none |

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-sharp-el531th/el531th-behaviour.md` -- tables [13] to [15], Statistics (guide, manual) with the calculated table, Own choices for story 4
- `src/Calcseum.SharpEl531th/El531thCalculator.cs` -- `Press`, `PressAfterPrefix` (ALPHA, RCL), `PressSecondFunction`, `PressInEquation`, `Choose` (item MODE 1 is ignored today), `StartTyping` (what goes on with ANS), `Calculate`, `Store` (after an ending), `RecallMemory` (value at once or symbol), `ShowError`, `Edit`, `Recall` (playback), `ClearAll` (shared by CA, MODE 0, HOME, OFF, M-CLR 0, RESET), `ShowEntry`, `ShowAnswer`, `State`, `SettingSigns`
- `src/Calcseum.SharpEl531th/KeyMeaning.cs` -- `FindSymbol`, `FindMemory`, `HasMeaning`, `HasUnusedAlphaLabel`; the only place for the meaning of a key in a mode
- `src/Calcseum.SharpEl531th/Symbol.cs` -- `Comma` exists; `Text.Length` is the number of places, so x̄ needs one character, as `⁻` stands for ⁻¹
- `src/Calcseum.SharpEl531th/Equation.cs` -- `FindValueStart`, `ContainsMemory`: a statistics value behaves like a memory
- `src/Calcseum.SharpEl531th/Evaluator.cs` -- `ReadValue`, the implied product in `Run`, `ReadComma` (only one comma), `Finish`, `CheckPending`, `MaxPendingNumbers`
- `src/Calcseum.SharpEl531th/Calculation.cs` -- `EndingKind`, `Ending.TakesPair`, `Calculation.Text`, `Exchange` (←,→ changes the text only for coordinates)
- `src/Calcseum.SharpEl531th/Menu.cs` -- `ShowEarlierScreen` and its comment assume two screens
- `src/Calcseum.SharpEl531th/El531thFunctions.cs` -- fixed-point `Ln`, `Exp`, `ExpInRange`, `SquareRoot(BigInteger)`: private, exact far beyond 14 digits; reuse
- `src/Calcseum.SharpEl531th/Fraction.cs` -- exact arithmetic without a limit of digits (`OrLost` sets it), `FromNumber`, `Number`; reuse for the sums
- `src/Calcseum.SharpEl531th/NumberBase.cs` -- `Cut`: almost whole; reuse for the frequency
- `src/Calcseum.SharpEl531th.Plugin/{LiquidCrystalDisplay,DotMatrix}.cs` -- the row `Signs` is full, STAT needs room; `DotMatrix` lacks Q, U, V, W, b, σ, Σ, x̄, ȳ, and '
- `src/Calcseum.SharpEl531th.Plugin/KeyPlace.cs` -- the labels are there already
- `tests/Calcseum.SharpEl531th.Tests/{Keys,EntryTests}.cs` -- key names, signs; the two tests named above
- `tests/Calcseum.SharpEl531th.Plugin.Tests/El531thWindowTests.cs` -- `AllSigns`, lists of characters, menus

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.SharpEl531th/`, `src/Calcseum.SharpEl531th.Plugin/` -- MODE 1 0, two values with DATA, RCL x̄ from a click to the display, with STAT -- the thinnest path through all layers
- [x] `src/Calcseum.SharpEl531th/Statistics.cs` (split if it gets large) -- new: sub-modes, data sets with items, limit, unsuitable data, correction, deletion, all values, regressions, x' and y'; tested directly -- REQ-21, REQ-22
- [x] `src/Calcseum.SharpEl531th/{KeyMeaning,Symbol,Equation,Menu}.cs` -- meaning of the keys per mode and sub-mode, statistics values as symbols, three screens -- REQ-21
- [x] `src/Calcseum.SharpEl531th/{Evaluator,Calculation}.cs` -- statistics values, up to three values for DATA, limits of waiting numbers, the new endings -- REQ-21, REQ-22
- [x] `src/Calcseum.SharpEl531th/{El531thCalculator,El531thDisplay}.cs` -- mode, DATA, CD, browsing, selected item, ←,→ for x', clearing, signs -- REQ-21, REQ-22
- [x] `tests/Calcseum.SharpEl531th.Tests/` -- each row of the matrix, of the story, and each rule of Own choices for story 4, with its source -- proof
- [x] `src/Calcseum.SharpEl531th.Plugin/`, `tests/Calcseum.SharpEl531th.Plugin.Tests/` -- new characters and STAT, each drawn and different, without overlap; table [14] by click -- the display
- [x] `README.md`, `el531th-behaviour.md` -- use of the statistics; own choices that the build adds -- documentation

**Acceptance Criteria:**
- REQ-21, REQ-22: WHEN the user clicks table [14] and two values with RCL in the packaged app, the EL-531TH shall show the listed displays.
- INV-4: The folders `src/Calcseum.App` and `src/Calcseum.Plugins` shall have no change in this story.
- INV-2: All tests of the other models shall pass unchanged.

## Implementation Notes

- The implementer checked the packaged app before the review patch, which changed only tests and comments: unzipped package, mouse messages sent by a script to the key positions, captured displays. Table [14], then RCL Σx (225.), RCL n (5.), and RCL x̄ (45.) showed the listed displays. No person clicked.

## Plan Change Log

## Review Triage Log

Pass 1, quick: 0 high, 0 medium, 5 low, 1 false, 0 maybe-false.

| # | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| 1 | Three tests in `StatisticsDataTests` name no source (INV-2) | low | patch | True: two have no comment, one names only REQ-22. The rules are own choices for story 4. |
| 2 | The case "→rθ and →xy" presses only →rθ | low | patch | True: no statistics test presses →xy, though `ReadComma` changed for both. |
| 3 | "Other functions" tests neither π nor MDF | low | patch | True: MDF occurs only where it has no effect, π not at all. |
| 4 | The guide examples check the upper line and the signs only for some data sets | low | patch | True: the story asks for both lines and the signs as listed. |
| 5 | No evidence of the check in the packaged app is recorded | false | rejected | It names no defect in the code. The check was done and reported; see Implementation Notes. |
| 6 | The comments on `Evaluation.Other` and `SymbolKind.Comma` name only coordinates | low | patch | True: both now also serve x' in QUAD and the values of DATA. |

## Design Notes

- The statistics are a part of their own: they know data and formulas, but no keys, equations, or displays. The calculator asks them; it does not calculate sums.
- Exact until the end: sums, x̄, a, b, and c are fractions of whole numbers. Only roots, ln, and e^ leave them, with many more digits than 14, also if −b and the root almost cancel each other. This gives one x' at the vertex of a parabola.
- The check for 10¹⁰⁰ belongs to each value, with the sums that its rule names, not to the data.
- One place decides the meaning of a key in a mode, before any key changes the state, as in the number bases.
- The selected item is not a display state: it survives typing. The displays after DATA and CD and of an item are states, because some keys have no effect only there.
- DATA is all or nothing: evaluate, check, then change the data.
- `ClearAll` has to separate leaving the mode (MODE 0, HOME, OFF, RESET, M-CLR 1) from clearing its data (CA, M-CLR 0, choice of a sub-mode).

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test Calcseum.slnx` -- expected: all pass
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: the package contains `plugins/sharp-el-531th`

**Manual checks (if no CLI):**
- Unpacked package, by mouse: table [14], then RCL Σx and RCL n; report how it was checked
- `git status` and the diff: no picture or page of a manual
