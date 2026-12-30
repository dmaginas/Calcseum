---
title: 'Users calculate logarithms on a TI-30X Plus'
type: feature
ticket: '13'
created: '2026-12-30'
status: built
baseline_revision: 'a3442e9a98e50dfeddd4c86f827b14223fdf8cc6'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-calculate-logarithms-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-08, REQ-09, REQ-10, INV-1, INV-2, INV-3

**Problem:** The keys ln log and e□ 10□ do nothing, so the calculator has no logarithms and no powers of e.

**Approach:** ln and log become functions like sin. logBASE, e□, and 10□ become templates in MathPrint and functions in Classic. The multi-tap learns to exchange templates. The mathematics uses the logarithm and the exponential function that `Powers` already has.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 13 leaves goes there too.
- INV-3: the engine keeps no Avalonia reference, no timer, and no static mutable field.
- No `double` in the mathematics.
- The cases of the stories 1, 2, and 9 to 12 stay unchanged, except that ln and e□ leave the case "keys of later stories do nothing".

**Never:**
- The functions of MATH and NUM (story 14), regressions (story 3), complex numbers (story 5), the true look (story 7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-08, 09 | Examples of story 13 | every row | the listed entry, result, and line | none |
| REQ-08 | Multi-tap over a template | ln ×4 ; e□ ×3 | `ln(` again ; e□ again, no rest of a template | none |
| REQ-09 | Whole logarithm | 1 over log(100) ; log to base 4 of 8 | 1 over 2 ; 1.5 | none |
| REQ-09 | Base very near 1 | base (1E50+1) over 1E50, value 2 | 6.931471806E49 | none |
| REQ-10 | Outside the domain | ln(0) ; base 1 | none | Domain |
| REQ-10 | Too large | e to 231 | none | Overflow |
| REQ-10 | Wrong arguments | logBASE(8) in CLASSIC ; e□ empty | none | Argument ; Syntax |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `Items.cs` -- `Symbol.Functions` maps a text to `AngleFunction` and the number of arguments; `IsOpen` and `IsFunction` follow it; `Template` and its subclasses
- `Evaluator.cs` -- `Function` calls `Trigonometry.Evaluate`; `Primary` handles templates; `StartsOperand` already takes every template but `PowerTemplate`
- `Powers.cs` -- `Exp`, `Ln` (45 fixed places, internal), and `Power`: reuse; `Exp` already gives Overflow and 0 at the ends of the range
- `Entry.cs` -- `InsertEmpty` puts the cursor into the last field; `ReplaceBefore` exchanges symbols only; `CountOperand` needs no change
- `Ti30xCalculator.cs` -- `PressAtHome` (multi-tap keys), `Cycle` (texts), `Tap` (finds the typed symbol with `_entry.Before`)
- `ClassicForm.cs` -- `Of(Row, Row, int)`: the case of `√(` is the pattern for forms with their own parentheses
- `Layout.cs` -- `Item`, `Raised`, `Parenthesis`, `GrowParentheses`; `DotFont.cs` -- ⏨ is missing
- `Screens.cs:279` -- templates of results only; no change
- `tests/Calcseum.Ti30xPlus.Tests/Keys.cs` -- knows the keys `ln` and `e□`; its comment lists the text forms
- `tests/cases/ti-30x-plus.json:76` -- the keys that do nothing

## Tasks & Acceptance

**Execution:**
- [x] `Items.cs`, `Evaluator.cs`, `Logarithms.cs` (new), `Ti30xCalculator.cs` -- tracer bullet: ln 5 ) × 2 enter gives 3.218875825 -- REQ-08, REQ-09
- [x] `Logarithms.cs` -- logarithm to any base, exact whole results, values near 1, domains; e□ -- REQ-09, REQ-10
- [x] `Items.cs`, `Evaluator.cs` -- templates for e□ and 10□ and for logBASE; `e^(`, `⏨^(`, and `logBASE(` for Classic -- REQ-08, REQ-09
- [x] `Entry.cs`, `Ti30xCalculator.cs` -- the multi-tap with templates, refused templates -- REQ-08
- [x] `ClassicForm.cs` -- the three templates in one line -- REQ-08
- [x] `Layout.cs`, `DotFont.cs` -- the low base, the value in its parentheses, the narrow 10 -- REQ-08
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples and of Verification with its source; unit tests of `Logarithms` against digits calculated outside of the engine; layout tests; the random entries of `ClassicTests` also with the new forms; a click test with ln and e□ -- proof
- [x] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices; state of the model -- documentation

**Acceptance Criteria:**
- REQ-09: WHEN the user types ln 5 ) × 2 enter, the TI-30X Plus shall show `3.218875825`.
- INV-3: The engine shall have no Avalonia reference, no timer, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass, except the one change named under Always.

## Implementation Notes

- `Logarithms.cs` holds ln, log, logBASE, e□, and 10□; `Powers.ExactPower` was split off from the power of a sum of roots, so that both use it.
- The steps of a multi-tap are items, compared by their text form; `Entry.JustTyped` finds the symbol or the empty template, and `Entry.ReplaceJustTyped` exchanges it.
- The helpers of the tests of the mathematics moved from `TrigonometryTests.cs` to `Values.cs`.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `ClassicForm.Balanced`: a field with crossed parentheses, `1)+(2`, changes its meaning in one line | low | reject | True, but only for entries that already give Syntax; `√(` of story 12 has the same pattern, and the fix needs more than a direct correction |
| `Logarithms.IsPower`: a base that is a long sum of roots blocks the calculator | medium | patch | Measured: 7 roots 1.1 s, 9 roots 2.6 s for the value 1E99, growing with each root; xⁿ had this cost before |
| Own choices of the build without a test: comma in a field, order of the errors, full entry in Classic, drawing in a small field | low | patch | No case or unit test holds them; the fix only adds tests |

## Design Notes

- **One agent:** the mathematics is small, and the other parts touch the same files; two agents would wait for each other.
- **Functions:** the table in `Symbol` gives each function its number of arguments and its calculation (arguments and angle unit to value), instead of an `AngleFunction`. The evaluator then calls it without asking for the kind, and story 14 only adds rows.
- **Two templates:** one class for e□ and 10□ with a flag for the base, one for logBASE with the fields base and value in this order. The Classic function has them the other way round, value first.
- **Multi-tap:** the cycle holds steps that type a symbol or insert a template, by the set mode. `Entry` gets one operation that removes the item just typed, a symbol before the cursor or the owner of the empty field, and leaves the cursor there. Test the room and the level before the removal, so that a refused logBASE leaves `log(`.
- **Whole logarithm:** round ln(value) ÷ ln(base) to the nearest whole number k and check base^k = value exactly. Skip the check for a k so large that the power gets long; then the result is decimal.
- **Near 1:** `Ln` has 45 fixed places. If value − 1 is below 1E-20 in size, ln(value) is value − 1 to more than 13 digits; use it, so that no base but 1 gives a division by 0.
- **10□** calls `Powers.Power` with an exact 10, so that both ways to type it agree. e□ calls `Powers.Exp`.
- Golden: `"ln ln ln 2 ▶ 8 ▶ enter [log_{2}(8)|3] e□ e□ ln ln 2 ) enter [⏨^{log(2)}|2]"`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the rows of Examples of story 13 by mouse
- `git status` and the diff: no picture or page of the guidebook
