---
title: 'Users calculate with functions and memory'
type: feature
ticket: '2'
created: '2026-12-23'
status: built
baseline_revision: '845ec2495a7c4b1e2a8a2a2049578bef1035929a'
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

**Traces:** REQ-02, REQ-06, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-17, INV-1, INV-2, INV-3

**Problem:** The calculator only knows the four basic operations. The function keys, π, STO, and RCL are missing.

**Approach:** Add the 13 missing keys to the engine and the window. The functions calculate with many digits and round once to 10. hp35-behaviour.md is the contract for all details.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM, no scan of the manual, no code of an emulator in the repository.
- INV-2: each behaviour test case names a manual page (M p.) or the ROM v4 emulator (E).
- INV-3: the engine runs without a user interface and without global state.
- Function results are exact, then rounded to 10 significant digits, ties away from zero. This also applies where the original is far off, for example `89.99999999 tan`.
- REQ-08 (as changed in 845ec24): the blinking lasts until the next key. Every key ends it, not only CLx, and arc, STO, RCL, and π too.
- The arithmetic, entry, and stack behaviour of story 1 stays.

**Never:**
- The drawn case, the switch, the computer keyboard, the package (story 3).
- `double`, `float`, or `decimal` in the calculation; a new package in the engine.
- The last digits of E as an expected value.

## I/O & Edge-Case Matrix

`|` separates mantissa and exponent, `*` means blinking. Four values after R↓ are X, Y, Z, T.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-06 | Examples of M p. 8 to 10, 12, 16 to 19, 22, 32, 33, 35 | see hp35-behaviour.md | listed values | none |
| REQ-06 | Both tables of Known deviations | see hp35-behaviour.md | column Calcseum | none |
| REQ-06 | Exact results | `2.02 ln e^x`; `2↑9 x^y`; `180 sin`; `60 cos` | `2.02`; `81.`; `0.`; `.5` | none |
| REQ-06 | Tie | `2↑100005 x^y` | `1.000100003\|10` | none |
| REQ-02 | Trigonometry copies z to T | `1↑2↑3↑30 sin` | `.5` `3.` `2.` `2.` | none |
| REQ-02 | Other functions change only X | `1↑2↑3↑4 √x` | `2.` `3.` `2.` `1.` | none |
| REQ-02 | x^y drops | `1↑2↑3↑4 x^y` | `64.` `2.` `1.` `1.` | none |
| REQ-07 | Memory | `25 STO`, `1 RCL÷`, `3 RCL÷`; `7 STO CLR RCL` | `.04`, `.12`; `0.` | none |
| REQ-11 | Lift of RCL and STO | `1↑2 STO RCL`; `7 STO 1↑2 RCL` | `2.` `1.` `0.` `0.`; `7.` `2.` `1.` `0.` | none |
| REQ-11 | arc is transparent | `.5 arc 3 sin`; `2↑3+ arc 4` | sine of .53; X 4, Y 5 | none |
| REQ-08 | Improper √x, 1/x, ln, log, x^y | `1↑2↑3↑0 x^y` | `*0.` `3.` `2.` `1.` | next number replaces the zero |
| REQ-08 | Improper arcsin, arccos | `1↑2↑3↑1.1 arc sin` | `*0.` `1.1` `3.` `2.` | as above |
| REQ-08 | Every key ends the blinking | `1 CHS √x`, then each of the 35 keys | steady display after the key, unless the key itself is improper on 0 | e.g. `ln` blinks again |
| REQ-09 | Overflow | `100↑10 x^y`; `90 tan`; `270 tan` | `9.999999999\|99`; the same; `-9.999999999\|99` | saturates, no blinking |
| REQ-10 | Underflow | `300 CHS e^x` | `0.` | zero |
| REQ-17 | π | `3↑×π×` | `3.141592654`, `28.27433389` | none |

</frozen-after-approval>

## Code Map

- `_bmad-output/epic-hp35-simulator/hp35-behaviour.md` -- contract; the observations in E for this story are already recorded (sections Keys, Stack, Errors and range, Known deviations, Examples)
- `src/Calcseum.Hp35/Hp35Number.cs` -- `Create(BigInteger, int)` rounds, saturates, and underflows; reuse it for every result. `SignedMantissa` is private
- `src/Calcseum.Hp35/Hp35Calculator.cs` -- `Press` switches over the keys. `SetX(value, liftsStack)` and `PushX` fit most new keys. `Calculate(null)` drops the stack on an error: right for ÷ only. `_isEntryOpen`, `_changedSign` are reset before the second switch: arc must not reach that reset, STO must keep `_entry`
- `src/Calcseum.Hp35/Hp35Key.cs` -- digits come first; add the new keys behind them
- `src/Calcseum.App/MainWindow.axaml.cs` -- `KeyPlaces`: rows 1 to 7 of the original start at row 0, row 2 of the original (√x to tan) has no line yet, so the rows below move down by one. 20 columns: rows of five keys span 4, rows of four span 5
- `tests/Calcseum.Hp35.Tests/Keys.cs` -- key names for the tests; `Hp35CalculatorTests.cs` -- table style with source, `*` and `|`
- `tests/Calcseum.App.Tests/MainWindowTests.cs` -- `WindowShowsEachKeyOnceAndAZero` covers new keys by itself; `EachButtonSendsItsKey` cannot tell arc from a key without effect

## Tasks & Acceptance

**Execution:**
- [x] `src/Calcseum.Hp35/Hp35Functions.cs` (new), `Hp35Number.cs` -- the nine functions and the three inverse ones on `Hp35Number`, null for an improper argument -- exact mathematics
- [x] `src/Calcseum.Hp35/Hp35Key.cs`, `Hp35Calculator.cs` -- 13 keys, memory, arc state, stack effect per key -- the engine
- [x] `tests/Calcseum.Hp35.Tests/` -- matrix, story table, every new "(E)" item, all listed examples; own test class for the functions with ties, tiny and huge arguments, and values from mpmath as the named source -- proof
- [x] `src/Calcseum.App/MainWindow.axaml.cs`, `tests/Calcseum.App.Tests/MainWindowTests.cs` -- all 35 keys at their places; arc checked together with sin; root of -1 blinks until the next key, tested with CLx and with another key -- usable app
- [x] `README.md` -- update the described scope if it names the missing keys -- entry for the user

**Acceptance Criteria:**
- INV-3: The engine project shall reference no package.
- REQ-06: WHEN any function key is pressed with any 10-digit argument, the engine shall answer in less than 100 ms.
- REQ-06: The functions shall agree with mpmath for at least 10,000 random arguments over the whole range; this comparison stays outside the repository.

## Implementation Notes

- Comparison with mpmath 1.3.0 (330 digits), outside the repository: 39,864 arguments over all twelve functions, no difference. The slowest single result took under 5 ms.
- `_liftsStack` is now set when a number entry starts, so that π and RCL lift a number that is still open.
- Running app, 2026-12-23: M p. 33 problem 7a shows `4.330127019` and `2.5`; `1 CHS √x` blinks until `5` or CLx.
- 827 random key sequences of 19 keys gave the same stack, memory, arc, and blinking states in the engine and in the ROM v4 emulator. 14 of them differ by more than the last digits, all after sin, cos, or tan of a large angle or near a zero or a pole, where the original is inaccurate. The comparison is not in the repository.

## Plan Change Log

## Review Triage Log

Pass 1 (quick): high 0, medium 0, low 5, false 1, maybe-false 0.

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| No test for `0↑0 x^y` | low | patch | The code is right; row added with the behaviour observed in E |
| `ImproperArgumentsHaveNoResult` names no valid source | low | patch | Its summary now names M p. 22 |
| `DivisionByZeroBlinksUntilCLx` states the old REQ-08 | low | patch | Renamed to `DivisionByZeroBlinksUntilTheNextKey` |
| `EveryKeyEndsTheBlinking` checks only the blinking | low | patch | It now checks the display after each of the 35 keys |
| The story 1 plan still says "blinks until CLx" | low | reject | The plan is the record of a finished build; the stories and tickets.toml are changed in 08a7047 |
| The timing test leaves out the first key press | false | reject | Measured in a new process for eight keys: the first press takes at most 12 ms, the limit is 100 ms |

## Design Notes

- Fixed-point `BigInteger` with about 160 decimal places is enough: the smallest result, 10^-99, still has about 60 correct digits.
- Round twice: first to about 50 digits, then to 10. Exact results and ties (`100005²`) carry a tiny error, and the first rounding removes it.
- Reduce degrees exactly modulo 360 and by quadrant before the series, so that `180 sin` and `90 cos` are exactly zero.
- e^x and x^y: split off the power of ten, so that small results keep their digits. Decide clear overflow and underflow before the series, because `1 EEX 99` as exponent is allowed.
- Shared constants (π, ln 10) are immutable, so INV-3 holds.

## Verification

**Commands:**
- `dotnet build Calcseum.slnx` -- expected: no warnings, no errors
- `dotnet test --project tests/Calcseum.Hp35.Tests` and `dotnet test --project tests/Calcseum.App.Tests` (or the form the SDK accepts) -- expected: all tests pass; after the build they can run at the same time with `--no-build`

**Manual checks:**
- `dotnet run --project src/Calcseum.App`: M p. 33 problem 7a shows `4.330127019` and `2.5`; `1 CHS √x` blinks until the next key
