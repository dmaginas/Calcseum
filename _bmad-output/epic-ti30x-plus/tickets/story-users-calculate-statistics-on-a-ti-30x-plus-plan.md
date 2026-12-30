---
title: 'Users calculate statistics on a TI-30X Plus'
type: feature
ticket: '16'
created: '2026-12-30'
status: built
baseline_revision: 'c12e8405da4ffb8212813c4d6b8eece9aa05d5ca'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-calculate-statistics-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-15, INV-1, INV-2, INV-3

**Problem:** The lists of the data editor hold data, but nothing calculates with them.

**Approach:** The menu STAT-REG, DISTR, a setup screen for the lists, and StatVars with the values. The statistics are a class of their own that calculates with exact fractions. A value goes into an entry as a symbol that the evaluator looks up. Menu, setup screen, and StatVars are built so that story 17 adds regressions as further rows.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 16 leaves goes there too.
- INV-3: the engine keeps no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- No `double` in the mathematics.
- A calculation changes neither `ans` nor the history nor the lists.
- The cases of the earlier stories pass unchanged, except that "Other keys" of the data editor loses `2nd data`.

**Never:**
- Regressions but the line of 2-VAR STATS (story 17), list formulas (18), distributions (19), the kept state (6), the true look (7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-15 | Examples of story 16 | every row | the listed screen | none |
| REQ-15 | Cut digits | b and r of p. 38 | `-18.66637320`, `0.9634117172` | none |
| REQ-15 | Decimal weights | p. 37 | `n=3`, `x̄=11.333333333`, `Sx=Error` | none |
| REQ-15 | Estimate | y′(55) after p. 38 | 18.58651222 | none |
| REQ-15 | Different lengths | 2-Var of 2 and 3 elements | the values of before stay | Dimension mismatch |
| REQ-15 | Nothing calculated | STAT-REG 1 after a start | the message | Calculate 1-Var,2-Var Stat or a regression. |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `DataEditor.cs` -- `Lists` with the elements; `Ti30xResult.Answer.Number` is the value of an element
- `Rational.cs`, `Ti30xNumber.cs`, `Value.cs` -- exact fractions, 13 digits, Overflow in `Value.Decimal`
- `Powers.cs:229` -- `ApproximateRoot` for S, σ, and r
- `Ti30xCalculator.cs` -- `Mode`, `Press`, `ChooseInTabs`, `CloseEditor`, `OpenModeMenu` as the pattern for leaving the editor; `PressForEntry` and `PressSecondForEntry` for 2nd data, also from the history; `Evaluate` and `TakeOver` call the evaluator; `Reset`; `ShowError` and `PressInError`, which goes home after the editor is closed; `BuildScreen`
- `ListChoice.cs` -- `Up` and `Down` stop at the ends; the new menus go round
- `Screens.cs` -- `TabMenu`, `Items` (numbers up to 9, ▸ at the end of a cut line), `Error` (one or two words), `Mode` with the line under the chosen place, `DotFont.Editor`
- `DataMenu.cs` -- `MenuTab`, the pattern for the tabs STAT-REG and DISTR
- `Items.cs` -- `Symbol`: `IsConstant`, `IsOpen`, `IsFunction`, `IsVariable`; `ToText`
- `Entry.cs:350`, `Evaluator.cs:329, 520-600` -- operands, `Primary`, `Function`; `Surroundings` carries `Answer` and `Variables`
- `Layout.cs`, `ClassicForm.cs` -- draw and convert symbols by their text
- `DotFont.cs` -- needs x̄, ȳ, σ, and ≥
- `Ti30xError.cs`, `NumberFormat.cs`, `Ti30xResult.cs:266` -- messages; the form of a result with 10 digits
- `tests/Calcseum.Ti30xPlus.Tests/Keys.cs`, `SharedCaseTests.cs` -- text forms; the count of the examples of each story
- `tests/cases/ti-30x-plus.json:448` -- the case that loses `2nd data`

## Tasks & Acceptance

**Execution:**
- [x] `StatMenu.cs`, `StatSetup.cs`, `Statistics.cs` (new), `Ti30xCalculator.cs`, `Screens.cs`, `ListChoice.cs` -- tracer bullet: p. 35 from the menu to `x̄=52.5` in StatVars -- REQ-15
- [x] `Statistics.cs` -- all values of 1-Var and 2-Var, frequencies, quartiles, errors -- REQ-15
- [x] `StatFormat.cs` (new) -- 13 digits cut at the end of the line, S and σ with 10, the modes -- REQ-15
- [x] `Items.cs`, `Evaluator.cs`, `Entry.cs`, `DotFont.cs`, `Layout.cs`, `ClassicForm.cs` -- the names in an entry, x′( and y′(, their errors -- REQ-15
- [x] `Ti30xCalculator.cs`, `Screens.cs`, `Ti30xError.cs` -- setup screen with frequencies, leaving the editor, messages, reset -- REQ-15
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples and of Verification with its source; unit tests of `Statistics` and `StatFormat`; layout test with the measures; a click test -- proof
- [x] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices, state of the model -- documentation

**Acceptance Criteria:**
- REQ-15: WHEN the user calculates 1-VAR STATS of 45, 55, 55, 55, the TI-30X Plus shall show `n=4`, `x̄=52.5`, and `Sx=5`.
- REQ-15: WHEN the user takes y′( after the example of p. 38 and types 55 ), the TI-30X Plus shall give 18.58651222.
- REQ-15: IF a frequency is negative, THEN the TI-30X Plus shall show Frequency: Enter FREQ≥0.
- INV-3: The engine shall have no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass, except for the change named under Always.

## Implementation Notes

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
| --- | --- | --- | --- |
| `SharedCaseTests.cs`: the comment says 14 rows of the examples | low | patch, done | The table has 15 rows; the four cases cover them all, only the comment was wrong. |
| `README.md`, Reset: the statistics are missing from what is not kept | low | patch, done | `_statistics` lives only in memory; keeping it is story 6. |

## Design Notes

- **One story, one agent:** the parts touch the same files.
- **Statistics:** a class without keys and screens. It takes the lists and gives a list of values in their order: name, number or Error, and whether it is shown with 10 digits. StatVars, the evaluator, and later story 17 read this list; no second table of names.
- **Exact until the end:** sums, a, b, and r² are fractions; only S, σ, and r take a root. Each value is rounded to 13 digits once.
- **Quartiles without expanding:** a frequency can be 1E9. Count with the sums of the sorted frequencies, do not build a list.
- **Names:** the text of a symbol must be unique, but a and b look like the variables. Give the symbols of the statistics a text of their own, and let `ToText` and the layout show the letter. x̄ and ȳ are one character in the font.
- **After the editor:** opening the menu calls `CloseEditor`; then paste, errors, clear, and 2nd [quit] lead home without further cases.
- **Going round:** a second pair of methods or a parameter in `ListChoice`; RECALL VAR, math, and the menu of the editor keep their ends.
- **Setup screen:** rows as data, label, items, set item, so that story 17 adds RegEQ→ as a fifth row, which scrolls the title away (p. 39).
- **Error messages:** give the lines of a message, not a text that is split at its blank.
- Golden: `"data 45 ▼ 55 ▼ 55 ▼ 55 enter 2nd quit 2nd data 2 ▼ ▼ enter <1-Var:L1,1; ›1:n=4; 2:x̄=52.5; 3↓Sx=5> 2 enter [x̄|52.5]"`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the rows of Examples of story 16 by mouse
- `git status` and the diff: no picture or page of the guidebook
