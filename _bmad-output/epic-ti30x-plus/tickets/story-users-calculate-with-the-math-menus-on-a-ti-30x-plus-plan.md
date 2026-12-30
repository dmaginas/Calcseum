---
title: 'Users calculate with the MATH menus on a TI-30X Plus'
type: feature
ticket: '14'
created: '2026-12-30'
status: built
baseline_revision: '4fd5c3c0c4ad4fc682027f2fe13ad3d44f3b4871'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: quick
review_source: pinned
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-calculate-with-the-math-menus-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-08, REQ-09, REQ-10, INV-1, INV-2, INV-3

**Problem:** The tabs MATH and NUM of the menu math show their items, but none of them does anything.

**Approach:** The number functions, lcm, and gcd become rows of the function table. abs, sum, and prod become templates in MathPrint and functions in Classic. ▸n/d◂▸Un/d and ▸Pfactor become conversions at the end of an entry, like ▸DMS.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 14 leaves goes there too.
- INV-3: the engine keeps no Avalonia reference, no timer, and no static mutable field.
- No `double` in the mathematics.
- No entry blocks the app: one with 10000 terms ends within about 2 seconds.
- The cases of the stories 1, 2, and 9 to 13 stay unchanged, except the case "MATH and NUM: enter and the numbers do nothing until story 14", which goes away.

**Never:**
- Probability (story 15), statistics and Sum List (story 3), the table (story 4), complex numbers (story 5), the true look (story 7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-08, 09 | Examples of story 14 | every row | the listed entry, result, and line | none |
| REQ-09 | Mixed number | 9 over 2 with ▸n/d◂▸Un/d, then the same after `ans` | 4 1/2 ; 9 over 2 | none |
| REQ-09 | Stored variable | 7 in x, sum of x from 1 to x, then x | 28 ; 7 | none |
| REQ-09 | Exact terms | sum of 1 over x from 1 to 4 | 25 over 12 | none |
| REQ-10 | Bounds | lower above upper ; a bound of 1.5 | none | Argument ; Domain |
| REQ-10 | Long sums | sum of x from 1 to 10001 | none | Break |
| REQ-10 | Prime factors | ▸Pfactor of 2.5 and of 10000000000 | none | Domain |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `MathMenu.cs` -- `NotBuilt` and the null `Text` go away; `MathItem.Text` is a symbol only, but abs, sum, and prod type a template in MathPrint
- `Ti30xCalculator.cs` -- `TypeItem`, `TypeAfterAnswer`; `Cycle` shows how a key chooses template or symbol by `_settings.IsClassic`, `_entry.Put` types both; `Evaluate` passes `_answer`; `_last` is the last result
- `Items.cs` -- `Symbol.Functions` with `Calculation`: one row for each function; `IsConversion`; `LogarithmTemplate` is the pattern for the templates
- `Evaluator.cs` -- the conversions in `Evaluate`; `Function` takes evaluated arguments, so sum( and prod( need their own case in `Primary`; `Field` and `EvaluateRow` pass `_variables`; each field gets a new `Evaluator`
- `Ti30xResult.cs` -- `ToDms` is the pattern for a form with the same value and `ans`; `Exact`, `DigitRow`
- `Arithmetic.cs`, `Forms.cs`, `Trigonometry.Approximate` -- comparison and whole parts of roots and π need their digits; `Value.Decimal` rounds to 13 digits
- `ClassicForm.cs` -- the case of `LogarithmTemplate` is the pattern; `MixedTemplate` and `PowerTemplate` already have one
- `Screens.cs` -- `Error` (Break); `OneLine` throws for `MixedTemplate` and `PowerTemplate`; `AddPair` cuts only entries, not results
- `Layout.cs` -- `Logarithm`, `Parenthesis`, `Raised`, `Shown`; `DotFont.cs` -- Σ and Π are missing; `ToggleInOnePlace` is for ◂▸ in one place
- `Ti30xError.cs` -- Break is missing
- `tests/cases/ti-30x-plus.json:255` -- the case that goes away

## Tasks & Acceptance

**Execution:**
- [x] `MathMenu.cs`, `Items.cs`, `Ti30xCalculator.cs`, `NumberFunctions.cs` (new) -- tracer bullet: math 2 6 2nd [,] 9 ) enter gives 18 -- REQ-08, REQ-09
- [x] `NumberFunctions.cs`, `Items.cs` -- lcm, gcd, abs, round, iPart, fPart, int, min, max, mod, and their domains -- REQ-09, REQ-10
- [x] `Items.cs`, `Entry.cs`, `Evaluator.cs`, `Ti30xCalculator.cs`, `Ti30xError.cs` -- the templates abs, sum, and prod, their Classic functions, the running variable, the limit of terms -- REQ-08, REQ-09, REQ-10
- [x] `Evaluator.cs`, `Ti30xResult.cs`, `Screens.cs` -- ▸n/d◂▸Un/d and ▸Pfactor, their forms in RECALL VAR, wide results, Break -- REQ-09, REQ-10
- [x] `ClassicForm.cs` -- the templates in one line -- REQ-08
- [x] `Layout.cs`, `DotFont.cs` -- bars, Σ and Π with their bounds, ▸n/d◂▸Un/d in nine places -- REQ-08
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples and of Verification with its source; unit tests of `NumberFunctions`; layout tests; the random entries of `ClassicTests` also with the new forms; a click test with the menu -- proof
- [x] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices, the lines of story 9 on MATH and NUM, state of the model -- documentation

**Acceptance Criteria:**
- REQ-09: WHEN the user types math 5 1 ▶ 4 ▶ x × 2 enter, the TI-30X Plus shall show `20`.
- INV-3: The engine shall have no Avalonia reference, no timer, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass, except the one named under Always.

## Implementation Notes

- `Series.cs` (new, beside `NumberFunctions.cs`) holds the loop of sum and prod and `TermCount`, the limit of terms.
- 10000 terms alone did not keep an entry short: (1+√2) to the power −200 took 24 s, √(1E99+x) 22 s. `TermCount` therefore also adds up an estimate of the work of each step inside a loop, without a clock, and gives Break.
- `Surd.SplitSquare` in `Forms.cs` divides only by primes and in 64 bits where it can; its results are the same.
- After the review, `Surd.IsTooLong` also limits the different roots to 50, and `Powers.ExactPower` squares, so that no power of a long sum of roots blocks the app.
- `Keys.ReadNewestPair` of the tests knows the bars of abs; the entry line with bars is checked with `< >`.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
| --- | --- | --- | --- |
| A power or product of a long sum of roots blocks the app | high | patch | Measured: the sum of √x from 1 to 50 to the power 1000, and that from 1 to 80 with x² three times, ran longer than 25 s. |
| Steps in a term that are not counted as work | medium | patch | Measured: 74 and more times % in 10000 terms took 7.8 s, a chain of ⁄ in Classic 4.1 s, both without Break. |
| Break for cheap terms, and late Break | medium | patch | Measured: x²+x³ over 10000 terms gives Break after 0.1 s of work; √x+√(x+1) gives it only after 6.2 s. |
| mod with π beside another kind of value is decimal although the quotient is 0 | medium | patch | mod(π,4) gives 3.141592654; REQ-09 (Exact values) asks for π. |
| Wrong digits of large multiples of π | false | reject | fPart(1E45π) gives 0.375105821, the value that the reviewer calls the true one; fPart(1E50π) is not 0. |
| A fraction in a part of a mixed number in Classic | low | patch | 4␣(1⁄2)⁄2▸n/d◂▸Un/d shows 4␣1⁄4; a direct correction of the search. |
| The comment of Break is incomplete | low | patch | It names only the number of terms. |
| No test checks the time | medium | patch | The first two rows went unnoticed. |

## Design Notes

- **One story, one agent:** the parts touch the same files. A split into MATH and NUM would save little, because NUM is mostly rows of the table.
- **One template for Σ and Π** with a flag, as e□ and 10□ have, with the fields lower, upper, and expression in this order. The variable is always x and is no field.
- **sum( in Classic:** the expression stands first, but the bounds are needed before it. Find the commas of the own level first, then evaluate the bounds, then the expression once for each value. Template and function share this loop.
- **Running variable:** wrap `_variables` for the expression, so that nothing is stored and an inner sum hides an outer one.
- **Limit of terms:** count in one object for each evaluation, which the evaluators of all fields share. Count before a loop starts, so that Break comes at once. The Nesting limit stays.
- **Running total:** keep the exact value while it is exact and short. Once decimal, keep more than 13 digits and round at the end. Test the range at each step, as every step of an entry does.
- **Mixed after ans:** the evaluator learns whether the last result is shown as a mixed number; the calculator knows it from `_last`.
- **Prime factors:** trial division up to 100000 is enough for 10 digits.
- **Whole parts and comparison** of roots and π use `Trigonometry.Approximate`, not the 13 digits of `Value.Number`.
- Golden: `"253 math 4 enter <253▸Pfactor; |11*23; > math 5 1 ▶ 4 ▶ x × 2 enter [Σ_{1}^{4}(x*2)|20]"`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the rows of Examples of story 14 by mouse
- `git status` and the diff: no picture or page of the guidebook
