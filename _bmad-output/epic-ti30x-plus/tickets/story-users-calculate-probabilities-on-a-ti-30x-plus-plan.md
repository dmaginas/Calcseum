---
title: 'Users calculate probabilities on a TI-30X Plus'
type: feature
ticket: '15'
created: '2026-12-30'
status: built
baseline_revision: '20e611e6ae77127ce3fd785a2fc1324da90d8cbc'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: [quick]
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-calculate-probabilities-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-02, REQ-08, REQ-09, REQ-10, INV-1, INV-2, INV-3

**Problem:** The key ! nCr nPr and 2nd [random] do nothing. The result of 52 nCr 5 would stand beside its entry, while the guidebook shows it in the next line.

**Approach:** The key becomes one more multi-tap. `!` is a sign after its operand like x², nCr and nPr get their own level between fractions and ×. The random numbers come from one small generator that the calculator owns and that gives the two printed numbers of the guidebook. A result needs two free places beside its entry, and ◂▸ takes one.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 15 leaves goes there too.
- INV-3: the engine keeps no Avalonia reference, no timer, no static mutable field, and no random source of its own; the plugin gives it the start.
- No `double` in the mathematics.
- No entry blocks the app: 1E10 nCr 5E9 ends at once, and 10000 terms with nCr end within about 2 seconds or with Break.
- The cases of the stories 1, 2, and 9 to 14 keep their values. Only these change: the line of a result by the rule Room for a result, and the case "keys of later stories do nothing", which loses `prb`.

**Never:**
- Statistics and distributions (story 3), the table (story 4), the kept state (story 6), the true look (story 7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-08, 09 | Examples of story 15 | every row | the listed entry, result, and line | none |
| REQ-09 | Order | 2×5 nCr 2 ; −3! ; 2³! | 20 ; -6 ; 40320 | none |
| REQ-09 | Sequence | 5→rand, then rand three times | 0.000093165 ; 0.727898606 ; 0.134803423 | none |
| REQ-10 | Factorial | 70! ; 2.5! | none | Domain |
| REQ-10 | Large numbers | 337 nCr 168 ; 1E10 nCr 5E9 | none | Overflow, at once |
| REQ-10 | Start | −1→rand ; 5→rand+1 | none | Domain ; Syntax |
| REQ-02 | Place of the result | 52 nCr 5 ; 2π◂▸ | next line ; beside the entry | none |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `Items.cs` -- `Symbol`: the new constants; `Functions` for randint(; `IsConstant` for rand; a group for `!`, nCr, and nPr
- `Ti30xCalculator.cs` -- `Cycle`, `Tap`, and the multi-tap case of `PressAtHome`, which puts no `ans` first today; `PressSecondAtHome`; `PressInClearVarMenu` is the pattern for RANDOM, but `PressInMathMenu` for keys after 2nd; `Evaluate` stores by `char`; `Reset` leaves the generator alone
- `Evaluator.cs` -- `Postfix` for `!`; `Product` calls `Fraction`, the new level stands between them; `Primary` for rand; `FindStore` takes only a variable after →; `Surroundings` carries the generator; `Spend` counts the work
- `NumberFunctions.cs` -- `WholeOf` and `Natural` give whole values and Domain
- `Entry.cs` -- `CountOperand`: `!` belongs to its operand like x²
- `ClassicForm.cs` -- `CanStandFree` (nCr and nPr beside a template) and `CanPowerStandFree` (`!` after a power)
- `Screens.cs` -- `Menu` draws RANDOM; `ResultSpace` in `AddPair`
- `Layout.cs`, `DotFont.cs` -- `Shown` puts ◂▸ in one place only for ▸n/d◂▸Un/d; the sign `!` is missing in the font
- `src/Calcseum.Ti30xPlus.Plugin/Ti30xView.cs` -- creates the engine
- `tests/Calcseum.Ti30xPlus.Tests/Keys.cs` -- `prb` is the key; `random` is missing
- `tests/cases/ti-30x-plus.json:76` -- the case with `prb`
- `tests/Calcseum.Ti30xPlus.Tests/LayoutTests.cs:117` -- `ToggleSignTakesTwoPlaces`

## Tasks & Acceptance

**Execution:**
- [x] `Items.cs`, `Ti30xCalculator.cs`, `Evaluator.cs`, `Probability.cs` (new), `DotFont.cs` -- tracer bullet: 4 `!` enter gives 24, 52 `!` `!` 5 enter gives 2598960 -- REQ-08, REQ-09
- [x] `Screens.cs`, `Layout.cs` -- two free places beside an entry, ◂▸ in one place -- REQ-02
- [x] `Probability.cs`, `Evaluator.cs`, `Entry.cs` -- domains, order, Overflow without a long loop, work of a term -- REQ-09, REQ-10
- [x] `RandomSequence.cs` (new), `Items.cs`, `Evaluator.cs`, `Ti30xCalculator.cs` -- rand, randint(, →rand -- REQ-09, REQ-10
- [x] `Ti30xCalculator.cs`, `Screens.cs` -- the menu RANDOM -- REQ-08
- [x] `src/Calcseum.Ti30xPlus.Plugin/Ti30xView.cs` -- a random start for each calculator -- REQ-09
- [x] `ClassicForm.cs` -- the parentheses of the new signs -- REQ-08
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples and of Verification with its source; unit tests of `Probability` and `RandomSequence`; layout tests; the random entries of `ClassicTests` also with the new signs; a click test with the menu -- proof
- [x] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices, state of the model -- documentation

**Acceptance Criteria:**
- REQ-09: WHEN the user types 5 sto→ 2nd [random] 1 enter, then 2nd [random] 1 enter, the TI-30X Plus shall show `0.000093165`.
- REQ-02: WHEN the user types 52 `!` `!` 5 enter, the TI-30X Plus shall show `2598960` in the next line.
- INV-3: The engine shall have no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass, except for the changes named under Always.

## Implementation Notes

- randint( is no entry of `Symbol.Functions`, because its calculation needs the random numbers of the calculator; the evaluator handles it beside `sum(` and `prod(`.
- The work of nCr and nPr is counted by their steps: measured, 336 nCr 168 takes as long as a sine or more, 5 nCr 2 far less. 10000 terms with 336 nCr 168 take about 1 second in a Release build.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
| --- | --- | --- | --- |
| Wrong comma in the README, "statistics, and the kept state" | low | patch | The list has only two items since probability left it; the comma is gone. |

## Design Notes

- **One story, one agent:** the parts touch the same files.
- **Generator:** a small class with one `long` as its state; 40014 × s fits into 64 bits, so TypeScript can use the same numbers in story 8 (the product stays below 2^53). It returns the state as a whole number; rand and randint build a `Rational` from it.
- **Start:** an optional parameter of the constructor of `Ti30xCalculator`. Without it, the engine starts at 12345, so that all tests stay repeatable. The plugin passes a number from `Random.Shared`.
- **Store:** `Evaluator.Evaluate` returns the target of → as its symbol in place of a `char`. The start is checked before anything is stored or added to the history.
- **nCr:** multiply and divide step by step with the smaller of r and n − r, and stop with Overflow as soon as the value reaches 1E100. Since it only grows up to there, no loop is longer than about 340 steps; nPr ends the same way after at most 70.
- **Blanks of nCr:** the constant holds them, ` nCr `, so that font, text form, and width need no special case.
- **Toggle sign:** `Shown` replaces ◂▸ in every symbol. The menu math already does this in `InMenuPlaces`.
- **Known effects of the new rule**, measured with two free places alone: the test `ToggleSignTakesTwoPlaces` and the case "REQ-11 Full value, Pasting", whose line `0.666666667` with `0.67` takes two lines now. 2√2◂▸ still has its result in the next line (p. 8), 2π◂▸ beside it (p. 20).
- Golden: `"4 prb enter [4!|24] 52 prb prb 5 enter <4!|24; 52 nCr 5; |2598960; >"`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the rows of Examples of story 15 by mouse
- `git status` and the diff: no picture or page of the guidebook
