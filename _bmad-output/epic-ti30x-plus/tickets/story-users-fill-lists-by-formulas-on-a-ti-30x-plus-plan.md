---
title: 'Users fill lists by formulas on a TI-30X Plus'
type: feature
ticket: '18'
created: '2026-12-31'
status: built
review: quick
review_source: pinned
lenses_ran: ['quick']
baseline_revision: 'fa59cd05f017f4ece9610de929d23faedd9de3e0'
route: 'full'
route_source: 'auto'
risk: 'medium'
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-fill-lists-by-formulas-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-16, INV-1, INV-2, INV-3

**Problem:** The menu FORMULA of the data editor shows Add/Edit Frmla, but it does nothing, and a list cannot follow another one.

**Approach:** Each list can keep a formula. It is typed in the edit line, with L1, L2, and L3 from the menu NAMES, and evaluated once for each row by the evaluator of the entries. Every change of a list goes through one place, which calculates the dependent lists again.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 18 leaves goes there too.
- INV-3: the engine keeps no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- No `double` in the mathematics.
- A formula changes neither `ans` nor the history.
- The cases of the earlier stories pass unchanged, except where they take FORMULA 1 or press sto→ on a highlighted cell.

**Never:**
- The menu OPS (story 20), distributions (19), the kept state (6), the true look (7).
- L1, L2, or L3 in an entry of the home screen or of a cell.
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-16 | Examples of story 18 | every row | the listed screen | none |
| REQ-16 | Follow over two lists | L2 = 2L1, L3 = L1×L2, L1(2) becomes 5 | L2 and L3 follow | none |
| REQ-16 | Circle | L1 = L2 while L2 = L1 | formula and list of before | Formula |
| REQ-16 | Second list still too short | L3 = L1+L2, a new element in L1 | L3 empty, filled again later | none |
| REQ-16 | Protected list | a digit, delete, or CLR on L2 with a formula | nothing changes | none |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `DataEditor.cs` -- the lists; `Put`, `Delete`, `Clear`, and `ClearAll` are the only changes of a list, so the formulas and their calculation belong behind them
- `Ti30xCalculator.cs:792-945` -- `PressOnCell` (sto→ does nothing yet), `PressInEditLine`, `PressInEditor` (data opens the menu), `PressInDataMenu`
- `Ti30xCalculator.cs:1100-1195` -- `OpenEditor`, `OpenCell`, `ToggleCell`, `TakeOver` (only →v added to an opened value), `EndEditing`, `CloseEditor`; the reset is at 1236
- `Ti30xCalculator.cs:104, 1460-1515` -- `Mode` and `BuildScreen`; NAMES is a new mode on `Screens.Menu`, as RANDOM
- `Evaluator.cs:65-140` -- `Surroundings` and `Evaluate`; the values of L1 to L3 in the row, and one `TermCount` for all rows, are new; `Evaluator.cs:535-560` reads a symbol
- `Series.cs:93` -- `TermCount`, the limits behind Break
- `Items.cs` -- `Symbol`; a name of a list is a constant as `ans` (`IsConstant`)
- `Screens.cs:325-380` -- `Data`: the name of the cell, the edit line, the highlight; `DataMenu.cs`
- `DotFont.cs` -- has no lock
- `Ti30xError.cs`, `Screens.cs:112` -- the message Formula; Dimension mismatch is there
- `tests/cases/ti-30x-plus.json:437, 472` -- sto→ on a cell; FORMULA 1 in the menu
- `tests/Calcseum.Ti30xPlus.Tests/DataEditorTests.cs`, `SharedCaseTests.cs` -- pattern of the unit and layout tests; the count of the examples of each story

## Tasks & Acceptance

**Execution:**
- [x] `Items.cs`, `Evaluator.cs`, `ListFormula.cs` (new), `DataEditor.cs`, `DataMenu.cs`, `Ti30xCalculator.cs`, `Screens.cs` -- tracer bullet: p. 49 from the menu to 46.4, 30.2, 39.2 -- REQ-16
- [x] `ListFormula.cs`, `DataEditor.cs`, `Ti30xError.cs` -- follow, circles, lengths, errors, → -- REQ-16
- [x] `Ti30xCalculator.cs` -- protection, clearing a formula, sto→, reset -- REQ-16
- [x] `Screens.cs`, `DotFont.cs` -- the inverted column, the lock, the inverted name, NAMES -- REQ-16
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples and of Verification with its source; unit tests of the formulas; layout test with the measures; a click test -- proof
- [x] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices, state of the model -- documentation

**Acceptance Criteria:**
- REQ-16: WHEN the user gives L2 the formula 9/5*L1+32 of 8, −1, 4, the TI-30X Plus shall show 46.4, 30.2, 39.2.
- REQ-16: WHEN the user then adds 21 to L1, the TI-30X Plus shall show 69.8 as the fourth element of L2.
- REQ-16: IF a formula has no name of a list, THEN the TI-30X Plus shall show Formula.
- INV-3: The engine shall have no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass, except for the changes named under Always.

## Implementation Notes

- NAMES uses `Screens.TabMenu` with one tab, not `Screens.Menu`: the example asks for `[NAMES]` and `›`, and `Screens.Menu` has room for two items only.
- Syntax comes before Formula and Dimension mismatch, but the evaluator found it only while it calculated. `Evaluator.CheckSyntax` therefore runs the same code with 1 for every value and without functions, so that no step can fail.
- The measured name of 44 columns fits only with parentheses of 6 columns. The inverted name has them; plain names keep the places of story 3.
- The further own choices stand in ti30x-behaviour.md under "The build added".

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `Evaluator.SeriesOfClassic`: the syntax check skips the arguments of a `sum(` or `prod(` with a wrong number of them | low | patch, fixed | The branch returned 1 before any argument was read, so `sum(1+,x,3)*L1` over empty lists was accepted. The check now reads each argument; a test covers it. |

## Design Notes

- **One story, one agent:** the parts touch the same files.
- **One way to change a list:** each change calls one method that calculates the dependent lists in the order of their dependence. With three lists and no circles, at most two follow.
- **All or nothing:** calculate a list completely, then put it in and store →. An error leaves nothing half done; the numbers that rand has given are not taken back, as for an entry.
- **Entered or followed:** the same calculation, but an entered formula shows its error, and a following one empties its list.
- **The values of a row:** pass them as the variables are passed; the evaluator then needs no list. A name without a value gives Syntax, so that a name can never work outside a formula.
- **Edit line:** say what is typed, a cell or a formula, in one field, not in a second flag beside `_isEditing`.
- Golden: `"data 8 ▼ (−) 1 ▼ 4 ▼ ▶ data ▶ 1 9 ÷ 5 × data 1 + 32 enter <8|›46.4|-------; -1|30.2|; 4|39.2|; -------|-------|; [L2(1)=]46.4>"`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the rows of Examples of story 18 by mouse
- `git status` and the diff: no picture or page of the guidebook
