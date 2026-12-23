---
title: 'Users calculate with number bases on an EL-531TH'
type: feature
ticket: '6'
created: '2026-12-23'
status: built
baseline_revision: '81a2cea2fea280ca768241f812a32e726d2feb2d'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-sharp-el531th/el531th-behaviour.md', '_bmad-output/epic-sharp-el531th/tickets/story-users-calculate-with-number-bases-on-an-el-531th.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-20, INV-1, INV-2, INV-3, INV-4

**Problem:** The keys ▶BIN, ▶PEN, ▶OCT, ▶HEX, ▶DEC, NOT, AND, OR, XOR, XNOR, and NEG do nothing on the EL-531TH.

**Approach:** The calculator gets a selected base. It decides which keys work, how numbers are read and shown, and what is checked and cut at the end of a calculation. The five keys convert the shown value.

## Boundaries & Constraints

**Always:**
- INV-1: no picture, page, or text of a manual in the repository.
- INV-2: each test case names its source: manual with example number, guide with page, or "own choice".
- INV-3: the engine runs without a user interface, a clock, and static state that changes.
- INV-4: the app and the plugin interface are unchanged.
- Expected values come from el531th-behaviour.md; its Own choices for story 6 apply. If an example contradicts a rule there, the example counts; report it.
- Tests of stories 1 to 3 keep their expected displays. Only `KeysOfLaterStoriesDoNothing` changes: the five base keys leave its list.

**Never:**
- Statistics (story 4), the true look and the computer keyboard (story 5).
- Code shared with, or changes to, the other models.

## I/O & Edge-Case Matrix

"Table" is the one of this name in el531th-behaviour.md. The table Verification of the story has the further rows; all of them become tests, except the one for the packaged app.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-20 | Examples | table [9] in one run; rows of guide p. 26 | the listed displays, both lines | none |
| REQ-20 | Limits | each base, NOT, and NEG at the limits of [16] | a result | one beyond: Error 2 |
| REQ-20 | Entry | HEX: 2540BE400 =, ◀ | cursor on the first digit | Error 2 |
| REQ-20 | Cut at the end | BIN: 111 ÷ 10 × 10 = ; 1 ÷ 11 × 11 = | `111` ; `1` | none |
| REQ-20 | Conversion in an entry | BIN: 1010 + 11 ▶HEX | `1010+11▶HEX`, `d` | `1010+` : Error 1 |
| REQ-20 | Failed conversion | DEC: 512 ▶BIN, ◀ | cursor at the end, still decimal | Error 2 |
| REQ-20 | NEG in an entry | BIN: 111 NEG ; NEG | `1111111001` ; `111` | none |
| REQ-20 | Priority | BIN: 1011 OR 100 AND 110 = ; 11 + 1 AND 1 = | `1111` ; `0` | none |
| REQ-20 | Memory | 1.5 in A; BIN: RCL A ; × 10 = ; ▶DEC RCL A | `1` ; `11` ; 1.5 | value outside the base: Error 2 |
| REQ-20 | Other keys | each key without a meaning, in each base, in an entry and after a result | display and later results unchanged | none |

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-sharp-el531th/el531th-behaviour.md` -- tables [9], [16], Priority, Fractions, times, and number bases (guide), Own choices for story 6
- `src/Calcseum.SharpEl531th/El531thCalculator.cs` -- `Press`, `HasSecondFunction`, `PressSecondFunction`, `PressInEquation`, `EnterNumberPart`, `Calculate`, `Store`, `ShowResult` (sets ANS), `RecallMemory`, `ClearAll` (CA, MODE 0, HOME, OFF, M-CLR, RESET), `ClearEquation` (ON/C), `SettingSigns`, `ShowEntry` (`0.` without an entry), `ShowAnswer`
- `src/Calcseum.SharpEl531th/KeyMeaning.cs` -- `FindSymbol`, `FindMemory`, `HasUnusedAlphaLabel` (also blocks ALPHA before hyp to π, in decimal only)
- `src/Calcseum.SharpEl531th/Symbol.cs` -- `Digit`, `IsOperation`, `NeedsValueBefore`; `IsFunctionBeforeArgument` is every kind from `SquareRoot` on
- `src/Calcseum.SharpEl531th/Evaluator.cs` -- `Level`, `Run`, `Finish`, `ReadNumber`, `ReadDigits`, `CloseParenthesis` (goes down to `Level.Sum`), `Calculate` (sets `_lastOperation` from `IsOperation`)
- `src/Calcseum.SharpEl531th/NumberEntry.cs` -- `Mantissa` is text; `Symbols` reads `E` as Exp and `r` as a fraction
- `src/Calcseum.SharpEl531th/NumberFormat.cs` -- `Format`, `Modify` (the displayed value)
- `src/Calcseum.SharpEl531th/Calculation.cs` -- `Ending`, `Calculation.Text` is made from its equation
- `src/Calcseum.SharpEl531th/El531thDisplay.cs` -- `DisplaySigns`, documentation of both lines
- `src/Calcseum.SharpEl531th.Plugin/{LiquidCrystalDisplay,DotMatrix}.cs` -- `Signs` row is full; `LitSegments` lacks A to F; `DotMatrix` lacks `H`
- `tests/Calcseum.SharpEl531th.Tests/{Keys,EntryTests}.cs` -- key names, signs in braces; `KeysOfLaterStoriesDoNothing`
- `tests/Calcseum.SharpEl531th.Plugin.Tests/El531thWindowTests.cs` -- `AllSigns`, lists of characters

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.SharpEl531th/`, `src/Calcseum.SharpEl531th.Plugin/` -- 25 ▶BIN and 1010 + 11 = from a click to the display -- the thinnest path through all layers
- [x] `src/Calcseum.SharpEl531th/NumberBase.cs` -- new: digits, range, complement, reading, text, cut with tolerance, bit operations; tested directly at the limits -- REQ-20
- [x] `src/Calcseum.SharpEl531th/{KeyMeaning,NumberEntry,Symbol}.cs` -- meaning of the keys in a base, digits A to F, NEG in an entry -- REQ-20
- [x] `src/Calcseum.SharpEl531th/Evaluator.cs` -- numbers of the base, the levels AND and OR/XOR/XNOR below the sum, NOT and NEG, ranges, cut -- REQ-20
- [x] `src/Calcseum.SharpEl531th/{El531thCalculator,Calculation,NumberFormat}.cs` -- the five keys, going on after them, memories, clearing, signs -- REQ-20
- [x] `tests/Calcseum.SharpEl531th.Tests/` -- each row of the matrix, of the story, and each rule of Own choices for story 6, with its source -- proof
- [x] `src/Calcseum.SharpEl531th.Plugin/`, `tests/Calcseum.SharpEl531th.Plugin.Tests/` -- new characters and signs, each drawn and different; conversions and one logical operation by click -- the display
- [x] `README.md`, `el531th-behaviour.md` -- use of the keys; own choices that the build adds -- documentation

**Acceptance Criteria:**
- REQ-20: WHEN the user clicks 1AC through all five bases and one logical operation in the packaged app, the EL-531TH shall show the displays of guide p. 26.
- INV-4: The folders `src/Calcseum.App` and `src/Calcseum.Plugins` shall have no change in this story.
- INV-2: All earlier tests of the other models shall pass unchanged.

## Implementation Notes

- The implementer checked the packaged app before the review patch, which changed only a test: unzipped package, mouse messages sent by a script to the key positions, screenshots. 1AC through BIN, PEN, OCT, and DEC, then 1011 AND 101 =, showed the displays of guide p. 26. No person clicked.

## Plan Change Log

## Review Triage Log

Pass 1, quick: 0 high, 0 medium, 1 low, 1 false, 0 maybe-false.

| # | Finding | Verdict | Route | Evidence |
|---|---|---|---|---|
| 1 | `KeysWithoutMeaning` lacks 2ndF ALPHA and ALPHA before ÷, ), Exp, ab/c, and D°M'S | low | patch | True: the list did not press them, though the matrix asks for each key. Six entries added; they passed without a change of the engine. |
| 2 | No evidence of the check in the packaged app is recorded | false | rejected | It names no defect in the code. The check was done and reported; see Implementation Notes. |

## Design Notes

- The base is a state of the calculator, not a form of the value: a memory keeps 1.5 while BIN shows `1`. Conversions clear the stored equations, so every equation that can be shown belongs to the selected base.
- One place decides whether a key has a meaning in the base, before any key changes the state. Otherwise a key without a meaning could still leave a result or close an entry.
- In a base the shown value is whole already. SET UP must not round it, neither in the display nor before the next conversion.
- After a conversion, the upper line (`1AC▶BIN`) is not the text of the equation, which holds only the new number. Its symbols must evaluate to ANS exactly, also with SCI and few places: 428 stays 428.
- AND, OR, XOR, and XNOR replace each other like + − × ÷, but never become the constant.
- A closing parenthesis has to calculate down to the lowest logical level.
- The sign of the base stands in the lower line at the right, where a base needs no exponent.
- The angular sign stays lit in a base, because no source shows it dark (own choice of the build).

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: 0 warnings
- `dotnet test Calcseum.slnx` -- expected: all pass
- `powershell -ExecutionPolicy Bypass -File scripts/package.ps1` -- expected: the package contains `plugins/sharp-el-531th`

**Manual checks (if no CLI):**
- Unpacked package, by mouse: 1AC through all five bases and one logical operation; report how it was checked
- `git status` and the diff: no picture or page of a manual
