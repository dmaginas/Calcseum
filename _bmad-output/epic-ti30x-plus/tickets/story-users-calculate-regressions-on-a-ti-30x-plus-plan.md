---
title: 'Users calculate regressions on a TI-30X Plus'
type: feature
ticket: '17'
created: '2026-12-31'
status: built
review: quick
review_source: pinned
lenses_ran: ['quick']
baseline_revision: '822c33a33462b72be070d674127c1ea88d50e9c3'
route: 'full'
route_source: 'auto'
risk: 'medium'
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-calculate-regressions-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-15, INV-1, INV-2, INV-3

**Problem:** The menu STAT-REG shows nine regressions, but they do nothing.

**Approach:** The setup screen of story 16 gets the row RegEQ→ and the equation. A new class fits the nine equations: exactly where no logarithm is needed, else in steps of 13 digits, which give the printed digits of p. 40. The result puts its values before those of 2-Var, so that StatVars, the names in an entry, and the errors work as they are. y′( and x′( follow the equation of the last calculation.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 17 leaves goes there too.
- INV-3: the engine keeps no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- No `double` in the mathematics.
- A calculation changes neither `ans` nor the history nor the lists.
- The cases of the earlier stories pass unchanged, except the two of the menu that name LinReg or its idle items.

**Never:**
- Storing into f(x) or g(x) and the table (story 4), distributions (19), the kept state (6), the true look (7).
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-15 | Examples of story 17 | every row | the listed screen | none |
| REQ-15 | Steps of 13 digits | ExpReg of p. 40 | `a=9.8752598923`, not `…922` | none |
| REQ-15 | Estimate | y′(5) after it | 74.94795299 | none |
| REQ-15 | Exact fit | QuadraticReg of 3 points | R² = 1 | none |
| REQ-15 | Too few points | CubicReg with 3 different x | the values of before stay | Statistics |
| REQ-15 | No logarithm | LnReg with x = 0 | the values of before stay | Domain |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `Statistics.cs` -- `OfTwo` builds the list of 2-Var: split it, so that a regression takes the values before Σxy and behind r without the line; `Points`, `Sums`, `Exact`, `Root`, `Deviations` are reused; `Estimate` reads a and b and must follow the equation
- `StatSetup.cs` -- `_hasTwoVariables`, `Title`, `ResultTitle` (joins all rows; RegEQ→ must not go in), `Calculate`; the row RegEQ→ and the equation are new
- `StatMenu.cs` -- item indexes and labels; `LinReg  ax+b` gets its second blank
- `Ti30xCalculator.cs:943-1016` -- `PressInStatMenu` opens the setup screen; `CalculateStatistics` keeps the values of before
- `Screens.cs:199-262` -- `Setup`: draws the title at row 0 and the rows from 1 on; items at fixed places from the column 72, g(x) needs 134
- `Ti30xNumber.cs` -- `RoundTo(value, 13)` rounds without the range: the step of a regression
- `Powers.cs:271, 301` -- `Exp`, `Ln` with 45 places; `Powers.Power` and `Logarithms.Natural` for the estimates, with their errors
- `Rational.cs` -- exact fractions for the polynomials
- `StatFormat.cs`, `Items.cs`, `Evaluator.cs:551-556` -- work by the name of a value and need no change
- `DotFont.cs` -- has no ³
- `tests/cases/ti-30x-plus.json:497, 498` -- the cases of the menu; 498 has LinReg with one blank and the idle items 4 to 12
- `tests/Calcseum.Ti30xPlus.Tests/StatisticsTests.cs`, `SharedCaseTests.cs` -- pattern of the unit tests; the count of the examples of each story

## Tasks & Acceptance

**Execution:**
- [x] `StatMenu.cs`, `StatSetup.cs`, `Regression.cs` (new), `Statistics.cs`, `Ti30xCalculator.cs`, `Screens.cs` -- tracer bullet: p. 39 from the menu to `a=3` in StatVars -- REQ-15
- [x] `Regression.cs` -- the nine equations, frequencies, the steps of 13 digits, errors -- REQ-15
- [x] `Regression.cs`, `Statistics.cs` -- y′( and x′( of each equation -- REQ-15
- [x] `StatSetup.cs`, `Screens.cs`, `DotFont.cs` -- RegEQ→, the equations, the titles, ³ -- REQ-15
- [x] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples and of Verification with its source; unit tests of `Regression`; layout test with the measures; a click test -- proof
- [x] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices, state of the model -- documentation

**Acceptance Criteria:**
- REQ-15: WHEN the user calculates ExpReg of the lists of p. 40, the TI-30X Plus shall show `a=9.8752598923`, `b=1.4998307325`, and `r²=0.994802811`.
- REQ-15: WHEN the user evaluates y′(5) after it, the TI-30X Plus shall give 74.94795299.
- REQ-15: IF CubicReg gets 3 different x, THEN the TI-30X Plus shall show Statistics.
- INV-3: The engine shall have no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- INV-2: The cases of the earlier stories shall pass, except for the changes named under Always.

## Implementation Notes

- 2-VAR STATS takes its line from the same fit as LinReg, so that both always give the same values.
- R² and r² of the exact fits come from the sums (Σy² − Σ c·Σxⁿy), not from the single distances; without rounding, both are the same.
- The further own choices (x′( after PwrReg and after a flat curve, the highlights of RegEQ→) stand in ti30x-behaviour.md under "The build added".

## Plan Change Log

## Review Triage Log

| Lens | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| quick | README still lists regressions as a later story | low | patch | The last sentence of the section contradicted the new bullet; corrected. |
| quick | Estimates: a power out of the range gives Overflow or 0 before the product with a; a itself can be 0 | low | patch | It follows from the rule Range of ti30x-behaviour.md (from 1E100 on an overflow, also in the middle of an entry; below 1E-99 it is 0), but was not written down for the estimates; own choice and two tests added. |
| quick | Source of the case about ans and the history lacks the own choice | low | patch | The case of story 16 names both; corrected. |
| quick | Two cases lack the marker (own calculation) | low | patch | The behaviour document lists none of these digits as printed; marker added. |
| quick | d is not taken into an entry in CLASSIC | low | patch | The story asks for c, d, and R² in both; case added. |

## Design Notes

- **One story, one agent:** the parts touch the same files.
- **Three ways to fit, not nine:** a polynomial of degree 1, 2, or 3 with exact fractions (LinReg, RecipReg with 1/x, QuadraticReg, CubicReg); PropReg as Σxy ÷ Σx²; a line in the steps of 13 digits for the four with logarithms. The normal equations are at most 4 × 4; elimination with `Rational` needs no pivot rule but "not 0".
- **An equation as data:** its label, title, text below CALC, the names of its values, and the two estimates in one record for each item. No `switch` in four places.
- **Steps:** one small helper that rounds after each operation. Keep the order of the behaviour document; another order changes the last digit and the tests.
- **Noise:** decide "all equal" and the count of different x on the values of the lists, before any logarithm. r² is capped at 1.
- **Estimates:** the statistics carry their equation, 2-Var that of a line, 1-Var none. x′( is simply not in the list of values after the polynomials of degree 2 and 3, so `Find` gives the message.
- **RegEQ→:** only the setup screen knows it; story 4 reads it.
- Golden: `"… 2nd data ▲ ▲ enter ▼ ▼ ▼ ▶ enter enter <ab^x:L1,L2,1; ›1:a=9.8752598923; 2:b=1.4998307325; 3↓r²=0.994802811>"`.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the rows of Examples of story 17 by mouse
- `git status` and the diff: no picture or page of the guidebook
