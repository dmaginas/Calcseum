---
title: 'Users sort, fill, and sum lists on a TI-30X Plus'
type: feature
ticket: '20'
created: '2026-12-31'
status: built
review: quick
review_source: pinned
lenses_ran: ['quick']
baseline_revision: '6bbe42028d2dacbad071c11dfd08c1f6d92a9668'
route: 'full'
route_source: 'auto'
risk: 'medium'
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-sort-fill-and-sum-lists-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-16, INV-1, INV-2, INV-3

**Problem:** The menu OPS of the data editor shows its four items, but they do nothing.

**Approach:** Each item opens a page of its own over the data editor: SORT, SEQUENCE FILL, or SUM LIST. A sort and a sequence replace one list at once, through the one place that also calculates the dependent lists.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 20 leaves goes there too, under "The build added".
- INV-3: the engine keeps no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- No `double` in the mathematics.
- Nothing in OPS changes `ans`, the history, or the stored x; only DONE stores into a variable.
- The cases of the earlier stories pass unchanged, except where they press an item of OPS.

**Never:**
- Distributions (story 19), the kept state (6), the true look (7).
- Lists that are sorted together.
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-16 | Examples of story 20 | every row | the listed screen | none |
| REQ-16 | Dependent list | L2 = 2L1, sort L1 = 3, 1 | L1 is 1, 3 and L2 is 2, 6 | none |
| REQ-16 | Protected list | sort or fill a list with a formula | list and formula of before | Formula |
| REQ-16 | Several errors | STEP SIZE 0 and EXPR `1+` | list of before | Syntax |
| REQ-16 | Error in a term | 1÷(x−2) from 1 to 3 | list of before; clear shows the page with its texts | Division by 0 |
| REQ-16 | Too many elements | x from 1 to 51 | list of before, no term evaluated | List Dimension |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `Ti30xCalculator.cs:982` -- `PressInDataMenu`: the tab OPS has no case yet
- `Ti30xCalculator.cs:141` -- `Entry`, the entry that keys and menus type into; `:229-276` `StartCell` and `PressWithoutMenu`; menus and errors return with `_mode = Mode.Home`
- `Ti30xCalculator.cs:1089` -- `PressInStatSetup`: how a setup screen takes keys; `:1292` `EvaluateEditLine`; `:1362-1376` `EndEditing`, `CloseEditor`; `:1616` `Store`; `:1669` `BuildScreen`
- `StatSetup.cs` -- `SetupRow` (reuse); its rows and CALC belong to the statistics and stay
- `Screens.cs:221` -- `Setup`, with the inverted set item and the line under the chosen one; `:298` `SetupItemPlace`; `:334` `Data` with the edit line; `:637` `DrawCut` ends a cut text with ▸; `:112` the messages
- `DataEditor.cs:140-178` -- `SetFormula` and `Follow`; a method that replaces a whole list is new
- `Evaluator.cs:91, 97` -- `Evaluate` takes the variables as a function and one `TermCount` for several evaluations; `CheckSyntax` also lets → pass
- `Series.cs:24` -- `Series.Evaluate` adds terms exactly, and rounds decimal ones once
- `Ti30xError.cs`, `DataMenu.cs`, `DotFont.cs` -- two new messages; the comment on OPS; the characters ≤ and …, if they are missing
- `tests/cases/ti-30x-plus.json:472` -- presses the items of OPS
- `tests/Calcseum.Ti30xPlus.Tests/ListFormulaTests.cs`, `SharedCaseTests.cs`, `Keys.cs` -- pattern of the unit and layout tests; the count of the examples; the text form

## Tasks & Acceptance

**Execution:**
- [x] `ListOperation.cs` (new), `DataEditor.cs`, `DataMenu.cs`, `Ti30xCalculator.cs`, `Screens.cs` -- tracer bullet: both sorts, from the menu to the sorted list -- REQ-16
- [x] `ListOperation.cs`, `Ti30xCalculator.cs`, `Screens.cs`, `DotFont.cs` -- SUM LIST with its second page, STORE, and DONE -- REQ-16
- [x] `ListOperation.cs`, `Evaluator.cs`, `Ti30xCalculator.cs`, `Screens.cs` -- SEQUENCE FILL with its two pages and four fields -- REQ-16
- [x] `Ti30xError.cs`, `Screens.cs` -- List Dimension and Step size, in the order of the own choices -- REQ-16
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples and of Verification with its source; unit tests of the sort, the sequence, and the sum; layout tests with the measures; a click test -- proof
- [x] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices, state of the model -- documentation

**Acceptance Criteria:**
- REQ-16: WHEN the user fills L3 with πx from 1 to 4, the TI-30X Plus shall show π, 2π, 3π, and 4π.
- REQ-16: WHEN the user sums 1⁄4, 1⁄2, 3⁄4, and 1 and stores into z, the TI-30X Plus shall keep 5⁄2 in z.
- REQ-16: WHEN the user takes an item of OPS, the TI-30X Plus shall drop an unfinished entry of a cell.
- INV-3: The engine shall have no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass, except for the changes named under Always.

## Implementation Notes

- The page is `_operation` in `Ti30xCalculator`; `CloseEditor` drops it. An opened field is the edit line with `Typed.Field`, so `Entry` stayed as it was.
- The number of elements is `Floor((END − START) ÷ STEP)` by `Arithmetic`, so that π and roots divide exactly.
- `ClassicTests.EntriesOfTheSharedCasesKeepTheirValueInOneLine` skips the fields of OPS, as it skips the data editor: neither has MathPrint.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `Screens.DrawTotal`: a sum such as -6.5E-10 is cut to `-0.000000000…` | low | patch, fixed | `AllDigits` gives such a negative value without an exponent, and the cut removed all of its digits other than 0. It takes an exponent now, as in StatVars; two cases cover it. |

## Design Notes

- **One story, one agent:** the parts touch the same files.
- **A page is no `Mode`:** the menus return to `Mode.Home`, and a field of a sequence uses them. So the open page is a state of the editor beside `_typed`, null without one, and `Entry` gives its field. Whatever closes the editor or resets drops it.
- **A field is like a cell:** the chosen field shows its text with the cursor at its start until something is typed, ◀ or ▶ opens it, or clear empties it. Only then its text is replaced, so that enter and ▼ over an untouched field keep it.
- **All or nothing:** calculate the whole new list, then replace the old one and follow once. The numbers that rand has given are not taken back, as for a formula.
- **Order of checks:** protection; the syntax of all four fields, where → counts as Syntax; START, END, STEP SIZE; the step; the number of elements by division, before any term; the terms with one `TermCount`.
- **x of a term:** pass it over the function of the variables; nothing is stored. START + k × STEP by the rules of + and ×, so that π and roots stay exact.
- **Sum:** `Series.Evaluate` over the places 1 to n of the list, not a second addition.
- **Sort:** stable in both directions, by the 13 digits of the values; Lg-Sm is no reversed Sm-Lg.
- **Drawing:** share the inverted item with its line between `Setup` and the new pages; the places differ and stay in their own constants.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the rows of Examples of story 20 by mouse
- `git status` and the diff: no picture or page of the guidebook
