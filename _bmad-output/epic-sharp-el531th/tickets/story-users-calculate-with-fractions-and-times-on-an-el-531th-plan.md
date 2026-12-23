---
title: 'Users calculate with fractions and times on an EL-531TH'
type: feature
ticket: '3'
created: '2026-12-23'
status: built
baseline_revision: 'b72ab83b3a1d8544d8d0d2bb0f577c26174074c0'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-sharp-el531th/el531th-behaviour.md', '_bmad-output/epic-sharp-el531th/tickets/story-users-calculate-with-fractions-and-times-on-an-el-531th.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-18, REQ-19, INV-1, INV-2, INV-3, INV-4

**Problem:** The keys a b/c and D°M'S and their second functions d/c and ↔DEG do nothing on the EL-531TH.

**Approach:** A value gets a form: decimal number, fraction, or time. The entry, the equation, the evaluation, the memories, and the stored answers carry this form along, and the display shows it.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, page, or text of a manual in the repository.
- INV-2: each test case names its source: manual with example number, guide with page, or "own choice".
- INV-3: the engine runs without a user interface, a clock, and static state that changes.
- INV-4: the app and the plugin interface are unchanged.
- Expected values come from el531th-behaviour.md; its Own choices for story 3 apply. If an example contradicts a rule there, the example counts; report it.
- Fractions are exact, with whole numbers for numerator and denominator. The value with 14 digits stays available for everything else.
- All tests of stories 1 and 2 keep their expected displays, except those that show that a key of this story does nothing.

**Never:**
- Number bases (story 6), statistics (story 4), the true look and the computer keyboard (story 5).
- Code shared with, or changes to, the other models.
- A notation in minutes or seconds only.

## I/O & Edge-Case Matrix

"Table" is the one of this name in el531th-behaviour.md. The table Verification of the story has the further rows; all of them become tests.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-18 | Fractions | table [8]; rows of guide p. 19 | the listed displays, fractions with a point at the end | none |
| REQ-18 | Too long | `7r5^5=`, d/c, ab/c, ab/c | `16807r3125.`; the same; 5.37824; `16807r3125.` | none |
| REQ-18 | Number to fraction | `1÷3=` ab/c; `√2=` ab/c | `1r3.`; no effect | none |
| REQ-18 | Going on | `1r2=` ab/c, + 1r3 = | 0.833333333 | none |
| REQ-18 | Denominator 0 | `1r0=`, ◀ | cursor on `r` | Error 2 |
| REQ-19 | Times | table [10]; rows of guide p. 18 | the listed displays, both lines | none |
| REQ-19 | Kinds | `3°45−1=`; `3°30×1.5=` | 2.75; `5°15'0"` | none |
| REQ-19 | Carry | `1÷3=` ↔DEG | `0°20'0"` | none |
| REQ-19 | Range | ↔DEG at and just outside each limit of [16]; 0 | a time; `0°0'0"` | Error 2 |
| REQ-18, REQ-19 | Form is kept | STO, RCL, M+, ANS, K, ▲ | the same form | none |
| REQ-18, REQ-19 | FIX, SCI, ENG | a fraction and a time | as with NORM1 | none |

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-sharp-el531th/el531th-behaviour.md` -- tables [8], [10], [16], Fractions, times, and number bases (guide), Own choices for story 3
- `src/Calcseum.SharpEl531th/El531thNumber.cs` -- 14 digits, `Create`, `FromRatio`; stays the decimal number
- `src/Calcseum.SharpEl531th/Evaluator.cs` -- `_numbers`, `Constant`, and `Evaluation` hold `El531thNumber`; `ReadValue`, `ReadNumber`, `Calculate`, `CalculateFunction`, `CalculatePercent`, `Level` (a fraction ranks above all), `CheckRange`
- `src/Calcseum.SharpEl531th/{Symbol,Equation}.cs` -- new symbols `r` and `°`; `IsPartOfNumber`, `IsOnlyANumber` decide about K; `Symbol.Value` of K
- `src/Calcseum.SharpEl531th/NumberEntry.cs` -- a single number under entry; `Text`, `Symbols`, `DeleteLast`, `ChangeSign`
- `src/Calcseum.SharpEl531th/NumberFormat.cs` -- `Format`, `Modify` (MDF), `Join`
- `src/Calcseum.SharpEl531th/{Calculation,Memories,Playback}.cs` -- value of an answer and of a memory; `Playback` keeps the answer as it was after =
- `src/Calcseum.SharpEl531th/El531thCalculator.cs` -- `HasSecondFunction`, `PressSecondFunction`, `PressInEquation`, `EnterNumberPart`, `Calculate` (constant, stored equations), `Store` (M+), `ShowResult` (sets ANS), `RecallMemory`
- `src/Calcseum.SharpEl531th/{El531thDisplay,El531thKey}.cs` -- documentation of the lower line; comment "do nothing yet"
- `src/Calcseum.SharpEl531th.Plugin/{LiquidCrystalDisplay,DotMatrix}.cs` -- `DrawNumber` and `LitSegments` need `r`, `°`, `'` as minutes, `"`; the upper line needs `°`
- `tests/Calcseum.SharpEl531th.Tests/Keys.cs` -- key names; its count of places in `ReadNumber`
- `tests/Calcseum.SharpEl531th.Plugin.Tests/El531thWindowTests.cs` -- lists of characters

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.SharpEl531th/`, `src/Calcseum.SharpEl531th.Plugin/` -- `1r2+1r3=` and `3°45=` from a click to the display -- the thinnest path through all layers
- [x] `src/Calcseum.SharpEl531th/El531thValue.cs` -- the value with its form, exact fractions, time rules, conversions, tested directly at the limits -- REQ-18, REQ-19
- [x] `src/Calcseum.SharpEl531th/{NumberFormat,NumberEntry}.cs` -- text and entry of fractions and times -- REQ-18, REQ-19
- [x] `src/Calcseum.SharpEl531th/{Symbol,Equation,Evaluator}.cs` -- reading and calculating fractions and times, place of an error -- REQ-18, REQ-19
- [x] `src/Calcseum.SharpEl531th/{El531thCalculator,Calculation,Memories,Playback}.cs` -- the four keys, going on, memories, constant, MDF -- REQ-18, REQ-19
- [x] `tests/Calcseum.SharpEl531th.Tests/` -- each row of the tables, of the story, and each rule of Own choices for story 3, with its source -- proof
- [x] `src/Calcseum.SharpEl531th.Plugin/`, `tests/Calcseum.SharpEl531th.Plugin.Tests/` -- new characters in both lines, each drawn and different; a fraction and a time by click -- the display
- [x] `README.md`, `el531th-behaviour.md` -- use of the four keys; own choices that the build adds -- documentation

**Acceptance Criteria:**
- REQ-18, REQ-19: WHEN the user clicks one fraction and one time with their conversions in the packaged app, the EL-531TH shall show the listed displays.
- INV-4: The folders `src/Calcseum.App` and `src/Calcseum.Plugins` shall have no change in this story.
- INV-2: All earlier tests of the other models shall pass unchanged.

## Implementation Notes

## Plan Change Log

## Review Triage Log

Pass 1, quick: 0 high, 1 medium, 1 low, 1 false, 0 maybe-false.

| # | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| 1 | The constant K loses its exact fraction: after `1r2+1÷3=` (`5r6.`), `1r2=` shows 0.833333333 | medium | patch | True: `Calculate` stored the operand with `ToResult()`, which drops the exact part of a decimal operand. K now keeps the operand as it is; two tests added. |
| 2 | README names only the upper limit of the times for Error 2 | low | patch | True: `Sexagesimal.IsInRange` also rejects values below 0°0'0.00001". |
| 3 | No evidence of the check in the packaged app is recorded | false | rejected | It names no defect in the code. The implementer reported the check: script-sent mouse clicks in the unpacked package, before the patches. |

## Design Notes

- A new type holds the decimal value and the form. `El531thNumber` and `El531thFunctions` stay free of forms, so all functions of story 2 work on the decimal value and give a decimal number.
- An exact fraction is calculated beside the decimal value. If it is lost (a part above 10 digits, a number that is not whole, a function without an exact result), only the decimal value goes on.
- "At least one fraction" is a property of the equation. So a whole number stays usable as an exact part until a fraction joins it: `2×3+1r2` is `6r1r2.`
- The form that is shown (mixed, improper, decimal, time) belongs to the shown answer. ANS takes the shown form; a stored answer keeps its own.
- In the lower line, the high stroke for thousands and the mark for minutes are different characters for the drawing, so that a time cannot be taken for a number.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test Calcseum.slnx` -- expected: all pass
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: the package contains `plugins/sharp-el-531th`

**Manual checks (if no CLI):**
- Unpacked package, by mouse: one fraction and one time with their conversions
- `git status` and the diff: no picture or page of a manual
