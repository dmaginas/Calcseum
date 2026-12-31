---
title: 'Users calculate with complex numbers on a TI-30X Plus'
type: feature
ticket: '5'
created: '2026-12-31'
status: ready-for-dev
baseline_revision: ''
route: 'full'
route_source: 'auto'
risk: 'medium'
review: ''
review_source: ''
lenses_ran: []
review_loop_iteration: 0
context: ['_bmad-output/epic-ti30x-plus/ti30x-behaviour.md', '_bmad-output/epic-ti30x-plus/tickets/story-users-calculate-with-complex-numbers-on-a-ti-30x-plus.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-21, INV-1, INV-2, INV-3

**Problem:** i alone gives `i`, and every other entry with i gives Syntax; the row Complex of the MODE menu cannot be set.

**Approach:** A value gets an optional imaginary part, so that the evaluator keeps one value type. The operations of the guidebook calculate with both parts, each part with the exact rules of a real value; every other function refuses a complex argument at one shared place. The MODE menu sets REAL, a+bi, or r∠θ, the menu COMPLEX types its eight items, and the home screen shows a complex result in the set format.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, photo, or page of the guidebook in the repository.
- INV-2: each new case names its source from ti30x-behaviour.md. A gap that Own choices of story 5 leaves goes there too, under "The build added".
- INV-3: the engine keeps no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- A real value calculates and shows as before: the cases of the earlier stories pass, except those that expected Syntax for i, which follow the own choices of story 5.
- A function that is not named under "Operations with complex numbers" refuses a complex argument with Invalid data type, also one added later.

**Never:**
- Number bases and the menu LOGIC (24), the kept state (6), the true look (7).
- Complex values in lists, statistics, distributions, and the table.
- Changes to other models, to `src/Calcseum.App`, or to `src/Calcseum.Plugins`.

## I/O & Edge-Case Matrix

All rows of the table Verification of the story are binding.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-21 | Examples of p. 55, 60, 61 | every row | the listed screen | none |
| REQ-21 | Exact polar form | 3∠π/4 under a+bi, RADIAN | 3√2/2+3√2/2 i, parts stacked | none |
| REQ-21 | Exact part with a decimal part | 1/3+0.5i | 0.333333333+0.5i | none |
| REQ-21 | Complex ans | 2+i, then ans² | 3+4i | none |
| REQ-21 | i through a variable | 3+4i→x, then abs(x) under REAL | 5 | none |
| REQ-21 | Complex through f | f(x)=x², then f(i) on the home screen | −1 | none |
| REQ-21 | Wide in CLASSIC | 1.234567891+9.876543219i in CLASSIC | two lines, as in MATHPRINT | none |
| REQ-21 | Overflow in one part | 1E99+1E99i, then ×10 | Overflow | the entry after clear |

</frozen-after-approval>

## Code Map

Paths without a folder are in `src/Calcseum.Ti30xPlus/`.

- `Value.cs` -- `record struct Value(Rational Number, bool IsDecimal, Form? Form)`; factories `Exact`, `Decimal`, `Of`, `OfPi`; `Check` gives Overflow
- `Forms.cs` -- `Surd` (sums of roots with a rational part) and `PiMultiple`; `ToRow`, `Fits`, `Approximate`
- `Arithmetic.cs`, `Powers.cs` (`SquareRoot` l.84 gives Domain), `Trigonometry.cs` (exact values of angles, `Approximate`), `NumberFunctions.Abs`
- `Evaluator.cs` -- recursive descent: `Sum`, `Product`, `Choice`, `Fraction`, `Negation`, `Power`, `Postfix`, `Primary` (l.597); l.124-129 refuses i; `CheckSyntax` (l.100-108); `Function` (l.692) calls the table of `Items.cs`; the end conversion in `Evaluate` (l.131-178)
- `Items.cs` -- `Symbol.Imaginary`, `IsConstant`, `IsConversion` (l.259); the table of functions (l.166) with `Calculation(IReadOnlyList<Value>, AngleUnit)`; `AbsoluteTemplate` (l.527)
- `Ti30xResult.cs` -- `Imaginary` (l.179), `CanToggle` (false only for i), `Choose`, `Toggle`, `In(NumberFormat)`, `DigitRow`
- `ModeMenu.cs` -- `ModeSettings(Angle, Format, IsClassic)`; the row Complex is `NotBuilt` (l.28)
- `Ti30xCalculator.cs` -- `PressSecondForEntry` has no case for 2nd + `Ti30xKey.Pi`; `Mode.RandomMenu`, `PressInRandomMenu` (l.864), `TypeItem` as the pattern of the menu; `EvaluateEditLine` (l.2282) refuses i for cells, fields, and the table; the question of `Expr=` (l.1816) refuses i; `AddToHistory` and `ToggleLast` treat i apart; `ValueOf` (l.1860) gives null for a cell
- `Screens.cs` -- `Menu` (l.209) without scrolling; `Error` (l.158), three lines centred; `Home`, `AddPair` (l.964); `OneLine` (l.920) for RECALL VAR
- `Layout.cs` -- `Result` (l.145): a result beside or below its entry, cut with ▸ if wider than the screen
- `ClassicForm.cs` -- the line of Classic
- `tests/cases/ti-30x-plus.json` -- 13 cases type i (`π π π`), 10 of them expect Syntax; `FunctionTests.cs:21`, `ListFormulaTests.cs:73`, `ModeTests.cs:85` also do

## Tasks & Acceptance

**Execution:**
- [ ] `Value.cs`, `Arithmetic.cs`, `Powers.cs`, `Evaluator.cs`, `Ti30xResult.cs` -- tracer bullet: the imaginary part, i, + − × ÷, and a+bi with exact parts on the home screen, under REAL -- REQ-21
- [ ] `ModeMenu.cs`, `Ti30xCalculator.cs`, `Ti30xResult.cs` -- the formats a+bi and r∠θ, √ of a negative number, x² x³ x⁻¹, n/d, %, ∠, ▸r∠θ and ▸a+bi at the end, ◂▸≈, FIX, SCI, ENG -- REQ-21
- [ ] `Ti30xCalculator.cs`, `Screens.cs`, `Items.cs`, `MathMenu.cs` -- the menu COMPLEX with angle(, abs, conj(, real(, imag( -- REQ-21
- [ ] `Evaluator.cs`, `Ti30xCalculator.cs`, `Ti30xError.cs`, `Screens.cs` -- Invalid data type at the one place of the functions and powers, Input must be Real for cells and fields, the table as a value that is not defined; variables, RECALL VAR, ans, `op=`, `Expr=` with complex values -- REQ-21
- [ ] `Layout.cs`, `Screens.cs`, `ClassicForm.cs` -- the wide result in two lines, CLASSIC, the text form -- REQ-21
- [ ] `tests/cases/ti-30x-plus.json`, `tests/Calcseum.Ti30xPlus.Tests/`, `tests/Calcseum.Ti30xPlus.Plugin.Tests/` -- each row of Examples, Verification, and the matrix with its source; the earlier cases with i; layout tests with the measures; a click test of the example of p. 61 -- proof
- [ ] `ti30x-behaviour.md`, `CLAUDE.md`, `README.md` -- further own choices, state of the model -- documentation

**Acceptance Criteria:**
- REQ-21: WHEN the user follows the examples of p. 60 and 61 in RADIAN, the TI-30X Plus shall show their printed results.
- INV-3: The engine shall have no Avalonia reference, no timer, no random source of its own, and no static mutable field.
- INV-2: The cases of the earlier stories that type no i shall pass unchanged.

## Implementation Notes

## Plan Change Log

## Review Triage Log

## Design Notes

- **One value type:** `Value` gets an optional imaginary part, a small immutable class that holds a real `Value`, so that the struct stays a struct. Null means real; a result whose imaginary part is 0 becomes real. The evaluator, the variables, `ans`, and the history keep their types.
- **One gate:** `Evaluator.Function` and the templates, powers, and conversions that are not allowed check for an imaginary part before they calculate and throw Invalid data type. The allowed ones are listed in one set, so that a new function is refused by default.
- **Parts:** each part calculates with the real arithmetic that exists, so exact fractions, roots, and π stay. A part that cannot be exact makes the other one decimal too.
- **Polar:** r∠θ is r·cos θ + r·sin θ·i with the exact values of `Trigonometry` where they exist; ▸r∠θ and the format r∠θ give abs and the argument in the set unit, the argument above −π and up to π.
- **REAL:** a complex value may come only from i or ∠ in the entry, a variable, or `ans`; √ of a negative number gives Domain under REAL and an imaginary root otherwise. So real entries keep their results.
- **Shown row:** a complex result becomes one row, `a+bi` or `r∠θ`, built from the shown rows of its parts; FIX, SCI, and ENG apply to each part in `In(NumberFormat)`. `Ti30xResult.Imaginary` and the special `CanToggle` of i go.
- **Edit line:** `EvaluateEditLine` gives Input must be Real for a complex result instead of Syntax; `ValueOf` turns it into the empty cell, as other errors.
- **Wide result:** `Layout.Result` breaks a complex result that is wider than the screen before the sign of its imaginary part or before ∠, both lines at the right; a real result keeps the cut with ▸.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test tests/Calcseum.Ti30xPlus.Tests` and `dotnet test tests/Calcseum.Ti30xPlus.Plugin.Tests` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build`, because its tests read `README.md` -- expected: all pass

**Manual checks (if no CLI):**
- The app with `--model "TI-30X Plus MathPrint"`: the example ▸a+bi of p. 61 by mouse
- `git status` and the diff: no picture or page of the guidebook
