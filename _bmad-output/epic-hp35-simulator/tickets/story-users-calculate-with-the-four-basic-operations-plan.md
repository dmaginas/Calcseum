---
title: 'Users calculate with the four basic operations'
type: feature
ticket: '1'
created: '2026-12-23'
status: built
baseline_revision: 'fabf69b2acefa4cab60eb1b05ace97e96c5b89fa'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-hp35-simulator/hp35-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-01, REQ-02, REQ-03, REQ-04, REQ-05, REQ-08, REQ-09, REQ-10, REQ-11, INV-1, INV-2, INV-3

**Problem:** Calcseum has no code yet. The riskiest part is the operation of the HP-35: number entry, stack, and display have to behave like the original.

**Approach:** Create the .NET solution with an engine for the HP-35 and a simple Avalonia window that passes key presses to it and shows its display. hp35-behaviour.md is the contract for all details.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM, no scan of the manual, no code of an emulator in the repository.
- INV-2: each behaviour test case names a manual page (M p.) or the ROM v4 emulator (E).
- INV-3: the engine runs without a user interface and without global state.
- Decision 2026-12-23: directly after EEX the display shows the exponent 00, as in ROM v4 and unlike the manual (p. 13).
- Results are exact, then rounded to 10 significant digits, ties away from zero.

**Never:**
- Function keys, π, STO, RCL (story 2); the drawn case, the switch, the computer keyboard, the package (story 3). Their keys are not shown.
- Plugin system, protocol, worker process, or an interface for further models.
- `double` or `float` in the calculation.

## I/O & Edge-Case Matrix

`|` separates mantissa and exponent.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-01 | Sign before number | `CLx CHS 3` | `-0.`, `-3.` | none |
| REQ-01 | CHS after ENTER | `3 CHS ↑ CHS 4` | `3.`, then `-4.`; Y is -3 | none |
| REQ-01 | Exponent digits | `15.6 EEX 1 2 3` | `15.6\|00`, `15.6\|01`, `15.6\|12`, `15.6\|23` | none |
| REQ-01 | Eleventh digit | `12345678901` | `1234567890.` | ignored |
| REQ-02 | Roll | `1↑2↑3↑4`, R↓ four times | `3.` `2.` `1.` `4.` | none |
| REQ-02 | Lift after x⇄y, none after CLx | `1↑2 x⇄y 5`; `1↑2 CLx 3` | X 5, Y 1, Z 2; X 3, Y 1 | none |
| REQ-03 | Examples of M p. 1 to 5, 7, 14 | see hp35-behaviour.md | listed values | none |
| REQ-04 | Limits of the fixed form | `1 EEX 10↑1×`; `1↑100÷`; `1↑1000÷` | `1.\|10`; `.01`; `1.\|-03` | none |
| REQ-04 | Cut digits | `2↑30÷`, then `10×` | `.0666666666`, then `.6666666667` | none |
| REQ-05 | Clear | `1↑2↑3↑4 CLR`; `… CLx` | all zero; only X zero | none |
| REQ-08 | Division by zero | `1↑2↑3↑0÷`, then `+` | blinking `0.`, then steady `2.` | any key ends the blinking |
| REQ-09 | Overflow | `1 CHS EEX 99↑10×`; `10 EEX 99` | `-9.999999999\|99`; `9.999999999\|99` | saturates |
| REQ-10 | Underflow | `1 EEX CHS 99↑10÷` | `0.` | zero |

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-hp35-simulator/hp35-behaviour.md` -- contract; sections Display, Stack, Entry, Errors and range, Examples. The observations in E for this story are already recorded there
- `.gitignore` -- has no entries for `bin/` and `obj/`
- `README.md` -- has no build instructions
- The repository has no code; .NET SDK 10.0.203 is installed. Packages: Avalonia, Avalonia.Desktop, Avalonia.Themes.Fluent, Avalonia.Headless.XUnit 12.2.2

## Tasks & Acceptance

**Execution:**
- [x] `.gitignore`, `Directory.Build.props`, `Calcseum.slnx` -- ignore build output; nullable, implicit usings, warnings as errors, net10.0; list the projects -- foundation
- [x] `src/Calcseum.Hp35/Hp35Number.cs` -- immutable value with sign (also for zero), 10-digit mantissa, exponent -99 to 99; add, subtract, multiply, divide through `BigInteger`, with rounding, overflow, and underflow -- exact arithmetic
- [x] `src/Calcseum.Hp35/Hp35Key.cs`, `NumberEntry.cs`, `Hp35DisplayFormat.cs`, `Hp35Calculator.cs` -- keys of this story; number under entry; 15-position display text; stack, lift, and error state -- the engine
- [x] `tests/Calcseum.Hp35.Tests/` -- table-driven tests that press keys and compare displays, each row with its source; matrix, story table, every "(E)" item of this story, examples of M p. 1 to 5, 7, 12 to 14, and two independent calculators -- proof
- [x] `src/Calcseum.App/` -- window with display and the 22 keys of this story in the order of the original; short dark phase per key press, blinking on error -- usable app
- [x] `tests/Calcseum.App.Tests/` -- headless: click keys and read the display; blinking starts and ends -- wiring
- [x] `README.md` -- how to build, test, and run -- entry for the user

**Acceptance Criteria:**
- INV-3: The engine project shall reference no Avalonia package.
- REQ-08: WHILE an error is shown in the app, the display shall alternate about every 200 ms between `0.` and dark.
- REQ-01: WHEN the user clicks keys in the window, the app shall show each display that the engine reports.

## Implementation Notes

- 10,000 random key sequences gave the same displays, blinking, and stack in the engine and in the ROM v4 emulator. The comparison is not in the repository.
- The comparison showed one detail that the notes did not cover: after CHS twice and a digit, Y gets the number with its sign before the last CHS. hp35-behaviour.md now says so.
- `Avalonia.Headless.XUnit` 12.2.2 needs xUnit v3 below 4.0, so both test projects use `xunit.v3` 3.2.2.

## Plan Change Log

## Review Triage Log

Pass 1 (quick): high 0, medium 0, low 4, false 0, maybe-false 0.

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| No test for CHS outside an entry followed by EEX | low | patch | The code is right; row added with the display observed in E on 2026-12-23 (`-1.   00`, then `-1.   04`) |
| `AdditionKeepsDigitsFarBelowTheRoundingPosition` does not test a near tie | low | patch | 1.000000001 - 1E-99 is no near tie; replaced by operands that miss a tie by their last digit |
| hp35-behaviour.md contradicts itself about CHS and exponent digits | low | patch | The manual asks for CHS before the digits, the ROM accepts both; the line now says so |
| REQ-08 in the epic and the story says "until the user presses CLx" | low | patch | The code follows the approved matrix (any key). The wording belongs to the user's tickets, so the change is proposed to the user |

## Design Notes

- Engine surface: `Press(Hp35Key)`, `Display` (15 characters: sign, 11 for digits and point, exponent sign, 2 exponent digits), `IsBlinking`. Time stays in the app: the engine only says that it blinks.
- The forged idea wants engines behind a common interface. With one model it would be guessed, so it is extracted with the second model.
- After ENTER the entered text stays visible although X already holds the value; keep both.
- CHS outside an entry keeps the old X until the next key, because a following number pushes the old value to Y.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: no warnings, no errors
- `dotnet test Calcseum.slnx` -- expected: all tests pass

**Manual checks:**
- `dotnet run --project src/Calcseum.App`: M p. 4 example `2↑3+4÷5+6×` shows `5.` `1.25` `6.25` `37.5`; `1↑0÷` blinks until CLx
