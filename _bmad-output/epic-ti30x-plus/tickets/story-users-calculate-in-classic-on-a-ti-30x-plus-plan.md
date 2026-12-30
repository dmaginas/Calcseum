---
title: 'Users calculate in Classic on a TI-30X Plus'
type: feature
ticket: '12'
created: '2026-12-30'
status: built
baseline_revision: 'd881739f40a8eb6f686830ccc38bc3730ab97dc0'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-calculate-in-classic-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-04, REQ-05, REQ-11, INV-1, INV-2, INV-3

**Problem:** CLASSIC stands in the MODE menu but cannot be set. The calculator knows only the templates of MathPrint.

**Approach:** In CLASSIC, the keys of the templates type symbols into the one row of the entry, and the evaluator gets rules for these symbols. Results, and MathPrint content that is pasted, are written in one line with the same value.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 12 leaves goes there too.
- INV-3: the engine keeps no Avalonia reference, no timer, and no static mutable field.
- The behaviour in MATHPRINT stays. The cases of the stories 1, 2, 10, and 11 stay unchanged, except that CLASSIC leaves the case of the items not built.

**Never:**
- math 1 and the functions (story 9); number bases and complex numbers (story 5); keeping the mode after a restart (story 6); the true look (story 7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-04, 05 | Examples of story 12 | every row | the listed entry, result, and line | none |
| REQ-05 | Order | 2^3², 3ˣ√8², 2^3⁄4, 1⁄2⁄3, 6÷1⁄2 | 512, 4, 2, 1⁄6, 12 | none |
| REQ-04 | Exact results | √(8, 1⁄√(2), π⁄2+π⁄3 | `2√(2)`, `√(2)⁄2`, `(5π)⁄6` | none |
| REQ-04 | Wrong entries | `4␣5`, `␣1⁄2`, `1⁄`, `√(2→x` | none | Syntax |
| REQ-11 | Change of the format | lines and an unfinished entry | lines stay; the entry in one line | none |
| REQ-04 | Paste across the formats | each way | the same value | Expression is too long above 300 symbols |

</frozen-after-approval>

## Code Map

- `src/Calcseum.Ti30xPlus/ModeMenu.cs` -- `ModeSettings`, `NotBuilt("MATHPRINT", "CLASSIC")`: the new setting and its two setters
- `src/Calcseum.Ti30xPlus/Items.cs` -- `Symbol`: the new symbols; `Row.Clone`
- `src/Calcseum.Ti30xPlus/Ti30xCalculator.cs` -- `PressAtHome` (Power, Fraction), `PressSecondAtHome` (Power, Fraction, Square, Digit7), `PressInModeMenu`, `Paste`, `Recall`, `ToggleLast`, `Evaluate` (repeat on an empty line), `AddToHistory` (the one place where a result takes its form), `HistoryPair`, `Reset`
- `src/Calcseum.Ti30xPlus/Evaluator.cs` -- `Product` → `Negation` → `Postfix` → `Primary`; `FindStore` counts open parentheses; `hasFraction` in `Evaluate`; `StartsOperand`
- `src/Calcseum.Ti30xPlus/Entry.cs` -- `CountOperand` (counts parentheses; tells whether a row is one operand), `Set`, `Paste`
- `src/Calcseum.Ti30xPlus/Layout.cs` -- `Item`: `²` is raised in MathPrint and makes its line higher
- `src/Calcseum.Ti30xPlus/DotFont.cs` -- glyphs missing for `⁄ ␣ ^ ˣ ¹ ²`; `/`, `√`, `⁻` exist
- `src/Calcseum.Ti30xPlus/Screens.cs` -- `AddPair` and `EntryLine` build the layouts; `OneLine` is only for RECALL VAR and stays
- `tests/cases/ti-30x-plus.json` -- the case "Items not yet built" of story 11

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.Ti30xPlus/ModeMenu.cs`, `Items.cs`, `Ti30xCalculator.cs`, `Evaluator.cs`, `DotFont.cs` -- tracer bullet: CLASSIC can be set, and 1 n/d 8 enter gives `1⁄8` with `1⁄8` -- REQ-04, REQ-11
- [x] `src/Calcseum.Ti30xPlus/Evaluator.cs`, `Entry.cs` -- the order of Classic, mixed numbers, `√(`, `ˣ√`, `⁻¹`, and their errors -- REQ-05
- [x] `src/Calcseum.Ti30xPlus/ClassicForm.cs` (new), `Ti30xCalculator.cs` -- MathPrint rows in one line, for results, pastes, repeat, toggle, and the unfinished entry -- REQ-04, REQ-11
- [x] `src/Calcseum.Ti30xPlus/Layout.cs`, `Screens.cs` -- classic lines of 16 rows -- REQ-04
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples and of Verification with its source; the entries of the shared MathPrint cases evaluated in both forms with equal values; a layout test (16 rows, thick slash unlike ÷); a click test -- proof
- [x] `_bmad-output/epic-ti30x-plus/ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices; state of the model -- documentation

**Acceptance Criteria:**
- REQ-04: WHEN the user types 3 n/d 4 + 1 2nd [U n/d] 7 n/d 12 enter in CLASSIC, the TI-30X Plus shall show `3⁄4+1␣7⁄12` with `7⁄3` in one line.
- INV-3: The engine shall have no Avalonia reference, no timer, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass, except the one change named under Always.

## Implementation Notes

- `ClassicForm.Of` also gets the row and the place of the cursor for a paste, so that a fraction pasted beside a number keeps its value. The further own choices are in the behaviour document, "The build added" of story 12.
- A test evaluates 5000 random entries of a fixed sequence, templates mixed with classic symbols, in both forms, beside the entries of the shared cases.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| A fraction behind `E⁻` gets a value in one line | low | patch | `CanStandFree` took the sign of the exponent for a negation; E is now excluded, with a shared case. Patched by the main session. |
| An empty exponent takes the next operand in one line | low | reject | Real, but only for an unfinished template with something behind it; a guard adds complexity. The behaviour document names it. |
| "Items not yet built" still lists CLASSIC | low | patch | The line in the behaviour document is corrected. |
| A power pasted behind the exponent of `^` changes its value (reported by the builder) | low | reject | Needs a paste right behind a number without an operator; the behaviour document names it. |

## Design Notes

- **One evaluator:** the rules follow from the symbols, not from the mode, because classic and MathPrint parts can stand in one entry. `Product` calls a new level for `⁄` and `␣`, which calls `Negation`. Below it, `^` and `ˣ√` form a level from left to right over operands with their x², `⁻¹`, and %. An xⁿ template keeps its place in the postfix loop, so MathPrint does not change.
- **Exact and fraction:** `⁄`, `␣`, and `⁻¹` count as a fraction template for `mayBeFraction`.
- **ClassicForm:** a pure function from a row to a row without templates, after "From MathPrint into one line" of the behaviour document. `Entry.CountOperand` tells whether a field is one operand. It works from the inside out; a row without templates comes back unchanged.
- **Lines keep their form:** the result is converted once in `AddToHistory`, and `HistoryPair` remembers whether the line is classic, for the flat `²`.
- **Text form for tests:** the symbols as they are: `3⁄4+1␣7⁄12`, `√(2)`, `3ˣ√64`, `3⁻¹`, `2^5`; the braces of MathPrint never appear in a classic line.
- Golden: `"mode ▼ ▼ ▼ ▼ ▼ ▶ enter clear ( 2 x² − 1 ) n/d ( 2 x² + 1 ) enter <(2²-1)⁄(2²+1); |3⁄5; >"`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the rows of Examples of story 12 by mouse
- `git status` and the diff: no picture or page of the guidebook
