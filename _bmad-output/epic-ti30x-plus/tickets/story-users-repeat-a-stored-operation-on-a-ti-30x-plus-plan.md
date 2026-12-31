---
title: 'Users repeat a stored operation on a TI-30X Plus'
type: feature
ticket: '21'
created: '2026-12-31'
status: built
review: quick
review_source: pinned
lenses_ran: ['quick']
baseline_revision: 'bf5a6ad04461154f9782e4e589a8c4cec80e7198'
route: 'full'
route_source: 'auto'
risk: 'low'
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-repeat-a-stored-operation-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-19, INV-1, INV-2, INV-3

**Problem:** 2nd [set op] and 2nd [op] do nothing.

**Approach:** 2nd [set op] opens the page `op=`, which works as the pages of the functions. 2nd [op] puts the stored text behind the entry, or behind the last result, evaluates it as enter does, and adds a counter to its line of the history.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 21 leaves goes there too, under "The build added".
- INV-3: the engine keeps no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- The last result counts with its full value, although the line shows its digits.
- The cases of the earlier stories pass unchanged.

**Never:**
- Constants and conversions (22), 2nd [expr-eval] (23), number bases and complex numbers (5), the kept state (6), the true look (7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-19 | Example of p. 44 and 45 | every row | the listed screen | none |
| REQ-19 | Full value | `*3` after 2÷3 | 0.666666667*3 with 2 | none |
| REQ-19 | Fraction | `²` after the fraction 1/2 | the fraction, then ², with 1/4 | none |
| REQ-19 | Mixed result | `*2` after 1 1/2 as a mixed number | the form that `ans*2` gives | none |
| REQ-19 | History is full | 37 lines, then 2nd [op] | the oldest line goes, the counter goes on | none |
| REQ-19 | Too long | an entry of 299 symbols and `*2+3` | the entry of before after clear | Expression is too long |
| REQ-19 | Nothing stored | 2nd [op] behind 12+ | 12+ after clear | [2nd][set op]: Operation is not defined. |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `Ti30xCalculator.cs` -- `Mode`, `Opened`, `Typed`; `UsesEditLine`, `Entry`, `TypesClassic` (not on the page of a function); `Press` with 2nd [quit]; `PressWithoutMenu`; `PressAtHome`; `PressSecondForEntry`; `PressInHistory`, which hands other keys to `PressAtHome`; `PutAnswerFirst`, the only place that puts `ans` first; `OpenFunction`, `PressInFunction`, `CloseEditor` as the pattern of the page; `PressInTableMenu` for 1:Add/Edit Func; `Evaluate`, `AddToHistory`, `WithParentheses`, `InSetFormat`; `ToggleLast`; `PressAtError`; `Reset`; `BuildScreen`; `HistoryPair` at the end
- `Screens.cs` -- `Home` adds the line of the entry always; `AddPair` with `ResultSpace`; `Error` with the messages
- `ScreensOfTable.cs` -- `Function` draws a page with its name, ▸, and the arrows ↑ and ↓
- `ClassicForm.cs` -- `Of(row, target, place)` and its test for parentheses beside other items
- `DotFont.cs` -- `[` and `]` are missing; `Editor` is the font of the counter
- `Ti30xError.cs` -- one new message
- `Entry.cs` -- `Paste`, `LargestSize`
- `tests/Calcseum.Ti30xPlus.Tests/Keys.cs` -- `ReadNewestPair` expects the line of the entry below the newest pair; the names of the keys; `SharedCaseTests.cs` counts the examples; `FunctionTablePageTests.cs` and `PageDots.cs` as the pattern for the measures

## Tasks & Acceptance

**Execution:**
- [x] `Ti30xCalculator.cs`, `Screens.cs`, `ScreensOfTable.cs`, `Ti30xError.cs`, `DotFont.cs` -- tracer bullet: the page `op=`, the message, and `4 2nd [op]` with `n=1` -- REQ-19
- [x] the same files -- the last result with its full value and its parentheses, the counter with its rules, and the screen without an empty line -- REQ-19
- [x] the same files -- CLASSIC, the menus on the page, the errors, reset -- REQ-19
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples, Verification, and the matrix with its source; layout tests with the measures; a click test of the problem of p. 45 -- proof
- [x] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices, state of the model -- documentation

**Acceptance Criteria:**
- REQ-19: WHEN the user follows the problem of p. 45 to its end, the TI-30X Plus shall show 245+35 with n=8 and 280 in the last line.
- INV-3: The engine shall have no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass unchanged.

## Implementation Notes

- `StoredOperation.cs` is new: it joins the texts and decides the parentheses of the last result, from how firmly the result holds together and what the first item needs. `StoredOperationTests.ShownResultKeepsTheValue` compares each kind of result with each kind of first item, in both notations and in DEGREE and RADIAN; it also finds parentheses that are not needed.
- `ClassicForm.cs` did not change: the entry and the operation are joined first and then brought into one line, so that a power at the start of the operation finds its base.
- `HeavyEntriesEnd` (× 69 prb) exceeds its 10 seconds in full runs on this computer, also at the baseline revision; alone it passes.
- `Evaluate` has a second form with the entry, its line, and the counter; enter and 2nd [op] share it.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `Ti30xCalculator.cs`: a newly stored operation goes on with the old count after an error | medium | patch, fixed | The flag was cleared before the evaluation. It is now cleared only by a result of 2nd [op]; a new case proves it. |
| `README.md`: the list of what is lost on closing leaves out the stored operation | low | patch, fixed | Story 6 keeps it; the list now names it. |
| `Screens.cs`: double blank line in `Home` | low | patch, fixed | Formatting only. |

## Design Notes

- **One evaluation:** 2nd [op] and enter share the code from the evaluator to the history; 2nd [op] only prepares the entry before it.
- **The last result:** evaluate the entry with the symbol `ans` in front. Only the line for the history gets the shown result in the place of this one `ans`; an `ans` inside the operation stays. So the value is complete, and an error shows the entry with `ans`.
- **Parentheses:** they belong to the shown line alone, because `ans` needs none. In MATHPRINT, decide them in one place from the kind of the result and the first item behind it; do not turn templates into one line for that.
- **Counter:** `HistoryPair` keeps it, null for all other lines. Whether 2nd [op] goes on counting follows from the newest pair and one flag that a newly stored operation clears; do not reset it in each key.
- **Page:** share the drawing and the keys with the pages of the functions, with the name and the ↑ as parameters; `op=` is a third value of `Opened`. `PutAnswerFirst` does nothing on it. The page of a function keeps its behaviour, also with `ans` first.
- **Operation set!:** a `Mode` of its own. A key closes it and then goes through `Press` as on the home screen, except enter, clear, and 2nd [quit]. 2nd itself must arrive as 2nd.
- **No empty line:** `Home` leaves the line of the entry out if it is empty, nothing is marked, and the newest line shown has a counter. The text form of the tests must then read the newest pair from the last line.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the problem of p. 45 by mouse
- `git status` and the diff: no picture or page of the guidebook
