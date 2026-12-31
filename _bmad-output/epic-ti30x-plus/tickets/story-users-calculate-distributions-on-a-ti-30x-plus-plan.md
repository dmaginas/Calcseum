---
title: 'Users calculate distributions on a TI-30X Plus'
type: feature
ticket: '19'
created: '2026-12-31'
status: built
review: quick
review_source: pinned
lenses_ran: ['quick']
baseline_revision: '944ba448d1137ec4eb4404cc27448768bc2fe283'
route: 'full'
route_source: 'auto'
risk: 'medium'
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-calculate-distributions-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-17, INV-1, INV-2, INV-3

**Problem:** The tab DISTR of 2nd [stat-reg/distr] shows its seven items, but they do nothing.

**Approach:** Each item opens its pages over the home screen. They work as the pages of OPS. A single value goes to a page with STORE, and LIST and ALL fill a list as one change.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 19 leaves goes there too, under "The build added".
- INV-3: the engine keeps no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- No `double` in the mathematics.
- No distribution changes `ans`, the history, or StatVars; only DONE stores into a variable.
- The cases of the earlier stories pass unchanged, except where they press an item of DISTR.

**Never:**
- f(x) and tables (story 4), the kept state (6), the true look (7).
- Distributions as functions that can be typed into an entry.
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-17 | Example of p. 41 | every row | the listed screen | none |
| REQ-17 | Own calculation | every row of Values | all 13 digits | none |
| REQ-17 | Far tail | Normalcdf 9 to 10 | 1.128512207424E-19 | none |
| REQ-17 | Many trials | Binomialcdf, n 10000, p 0.5, x 10000 | 1, without a noticeable wait | n 10001: Break |
| REQ-17 | Protected list | SAVE TO a list with a formula | list and formula of before | Formula |
| REQ-17 | Several errors | sigma 0 and an empty x | clear shows the page with its texts | Syntax |
| REQ-17 | Wrong element | L1 = 1, 0.5 with LIST into L2 | L2 of before | Input must be non-negative Integer |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `StatMenu.cs` -- the tab DISTR; `Ti30xCalculator.cs:1235` `PressInStatMenu` ignores every tab but the first
- `ListOperation.cs` -- the state of a page of OPS: rows, items, fields, second page, `ShowTotal`, `Target`
- `Ti30xCalculator.cs:66` `_operation`; `:149, 152` `Entry` and `TypesClassic` ask `_isEditorOpen`; `:170, 239, 274` where keys, a typed text, and [quit] go; `:1061-1206` `PressInOperation`, `PressInField`, `KeepField`, `Perform`, `CloseOperation`; `:1370` `OpenStatMenu` closes the editor; `:1390` `OpenEditor` goes to L1(1); `:1471` `EvaluateEditLine`; `:1795` `Store`; `:1869` drawing
- `DataEditor.cs` -- `Replace`: one change of a whole list, with Formula first
- `Screens.cs:144` the messages; `:323` `DrawSetupItem`; `:357-535` `Operation`, `DrawChoice`, `DrawLastLine`, `DrawField`, `DrawTotal`
- `Powers.cs:271, 301` -- `Exp` and `Ln` with far more than 13 digits; `Exp` gives 0 below −231
- `Series.cs` -- `TermCount.Most`, the 10,000 of Break
- `Ti30xError.cs` -- seven new messages
- `tests/cases/ti-30x-plus.json:498` -- presses the items of DISTR
- `tests/Calcseum.Ti30xPlus.Tests/ListOperationTests.cs`, `SharedCaseTests.cs`, `Keys.cs` -- pattern of the unit and layout tests; the count of the examples; the text form

## Tasks & Acceptance

**Execution:**
- [x] `Distributions.cs` (new) with `DistributionTests.cs` (new) -- the seven functions as pure mathematics, against the table Values -- REQ-17
- [x] `DistributionSetup.cs` (new), `ListOperation.cs`, `StatMenu.cs`, `Ti30xCalculator.cs`, `Screens.cs` -- tracer bullet: Normalpdf from the menu to DONE -- REQ-17
- [x] the same files -- Normalcdf, invNormal, and the pages of the Binomial and Poisson functions with SINGLE -- REQ-17
- [x] the same files -- LIST and ALL into SAVE TO, then the editor on L1(1) -- REQ-17
- [x] `Ti30xError.cs`, `Screens.cs` -- the seven messages, in the order of the own choices -- REQ-17
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples, Values, and Verification with its source; layout tests with the measures; a click test of p. 41 -- proof
- [x] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices, state of the model -- documentation

**Acceptance Criteria:**
- REQ-17: WHEN the user follows the example of p. 41 to its end, the TI-30X Plus shall keep 0.07589153353142 in t.
- REQ-17: WHEN the user leaves a distribution, the TI-30X Plus shall show the home screen with the entry of before.
- REQ-17: WHEN a value has more than 50 zeros behind the point, the TI-30X Plus shall still give its 13 digits.
- INV-3: The engine shall have no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass, except for the change named under Always.

## Implementation Notes

- `SetupPages.cs` (new) is the base of `ListOperation` and `DistributionSetup`: a page is a list of rows (items, a field, the row that goes on, or the action), and the base moves over them and shows a single result with STORE. `_operation` is now `_pages`; `UsesEditLine` asks whether the editor or a page is open.
- **Binomial and Poisson:** other than the Design Notes, there is no logarithm of the largest term. The terms start at x = 0 as numbers of 200 bits with their own power of two, which has no lower limit, so 0.5^10000 is no problem and one pass gives every x of a list. All terms are positive; no side is subtracted from 1.
- **Normal distribution:** for bounds very near each other, the difference of the tails would lose digits, with sigma = 1E50 all of them. There, a series of the density around their middle is used.
- `Keys` reads the > of `Enter sigma>0` as part of a check, and `ClassicTests` skips all pages, as they have no MathPrint.
- The layout tests of OPS and DISTR share `PageDots.cs`.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `ti-30x-plus.json`: no case for invNormal with its default values | low | patch, fixed | The case for 1E99 types mu 100 and sigma 15. The code gives 1E99 also for the default values; only the proof was missing. |
| `DistributionTests.cs`: values without a source in the behaviour document | low | patch, fixed | The class comment only said "calculated in the same way". The reviewer calculated them again with mpmath, and all agree. |
| `Distributions.cs`: the comment of `TailSteps` promises more than 50 digits | low | patch, fixed | At 3 deviations, 300 steps give about 42 digits, still far more than the 13 of a result. |
| `SharedCaseTests.cs`: the count does not guard the table Values | low | patch, fixed | The group had 41 cases, 11 of them own choices, and the test asked for 25. |

## Design Notes

- **One story, one agent:** the parts touch the same files.
- **One kind of page:** the pages of OPS and of DISTR share their keys, fields, STORE, and drawing. Take what both need out of `ListOperation` into one base, and let `_operation` hold either. Do not copy `PressInOperation`. What differs, stays with each: the rows of its pages, what CALC does, and where it goes afterwards.
- **Not over the editor:** a page of DISTR opens from the home screen with the editor closed. So the edit line belongs to an open editor or an open page; ask this in one place, not `_isEditorOpen` at each.
- **Row x: of SINGLE, LIST, ALL:** here ◀ and ▶ set the item, elsewhere they only choose it.
- **Binomial and Poisson:** a power such as 0.5^1000 is below the range, the probability is not. Take the logarithm of the largest needed term as a whole, then go from term to term by their ratio with guard digits, and stop when a term no longer counts. Never 1 minus the other side for a small cdf. x of a list uses one pass, not one for each element.
- **Normal distribution:** Φ from a series with positive terms near 0 and from a tail without cancellation far out. With both bounds on one side, subtract their tails; both far to the right are mirrored to the left.
- **invNormal:** Newton steps on the logarithm of the tail, for an area above 0.5 on the other side; 0.5 gives exactly mu.
- **Order of checks:** as in the own choices; Break for more than 10,000 comes after the conditions of the fields.
- **All or nothing:** calculate the whole new list inside `Replace`, then open the editor.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the example of p. 41 by mouse
- `git status` and the diff: no picture or page of the guidebook
