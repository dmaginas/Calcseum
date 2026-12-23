---
id: 1
type: story
title: "Users calculate with the four basic operations"
parent: epic-hp35-simulator
covers: [REQ-01, REQ-02, REQ-03, REQ-04, REQ-05, REQ-08, REQ-09, REQ-10, REQ-11]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-hp35-simulator/hp35-behaviour.md]
after: []
refined: true
hitl: false
risk: medium
---

# Users calculate with the four basic operations

## Description

The user enters numbers in a first simple window and calculates with the stack, and the display reads like the original; R↓, x⇄y, CLx, and CLR work too. This story also creates the solution and the test project.

## Requirements

- **REQ-01 — Number entry:** WHEN the user presses digit, decimal point, CHS, or EEX keys, the HP-35 shall build the number as the section Entry describes.
- **REQ-02 — Stack:** WHEN the user presses ENTER, R↓, x⇄y, or an operation, the HP-35 shall move the stack as the section Stack describes.
- **REQ-03 — Arithmetic:** WHEN the user presses +, −, ×, or ÷, the HP-35 shall show the exact result rounded to 10 significant digits.
- **REQ-04 — Display format:** The HP-35 shall format each number as the section Display describes.
- **REQ-05 — Clearing:** WHEN the user presses CLx or CLR, the HP-35 shall clear the same registers as the ROM v4 emulator.
- **REQ-08 — Improper operation:** IF an operation is improper, THEN the HP-35 shall show a blinking zero until the user presses the next key.
- **REQ-09 — Overflow:** IF the magnitude of a result or entry reaches 10^100, THEN the HP-35 shall show the magnitude `9.999999999   99`.
- **REQ-10 — Underflow:** IF the magnitude of a result or entry is below 10^-99, THEN the HP-35 shall show zero.
- **REQ-11 — Silent manual:** WHERE the manual is silent, the HP-35 shall behave like the ROM v4 emulator, except for the last digits of results.

## Invariants & Boundaries

- Binding invariants: `INV-1` (no foreign material), `INV-2` (sourced tests), `INV-3` (engine without UI)
- Out of this story: function keys, π, STO, RCL, the look of the case, the switch, and the computer keyboard. Their keys are not shown yet.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-01 | `CLx CHS 3` | `-0.`, then `-3.` (M p. 14) | Automated test |
| REQ-01 | `3 CHS ↑ CHS 4` | `3.` after the second CHS, then `-4.` (M p. 14) | Automated test |
| REQ-01 | `15.6 EEX 1 2` | `15.6   00` (E), `15.6   01`, `15.6   12` (M p. 13) | Automated test |
| REQ-01 | `EEX 6` | `1.   00` (E), then `1.   06` (M p. 13) | Automated test |
| REQ-01 | `9.109 EEX CHS 3 1` | `9.109   -00`, `9.109   -03`, `9.109   -31` (M p. 13) | Automated test |
| REQ-02 | `1↑2↑3↑4`, then R↓ four times | `3.`, `2.`, `1.`, `4.` (M p. 16) | Automated test |
| REQ-02 | `3↑12 x⇄y −` | `9.` (rule: M p. 16; values: E) | Automated test |
| REQ-03, REQ-04 | Examples of M p. 1 to 5, 7, and 14 | The values listed in hp35-behaviour.md | Automated test |
| REQ-04 | `987654↑×` | `9.754604237   11` (M p. 12) | Automated test |
| REQ-04 | `1↑25÷` | `.04`, without leading zero (format: M p. 8) | Automated test |
| REQ-05 | A filled stack, then CLx or CLR, then R↓ four times | The same displays as E | Automated test |
| REQ-08 | `1↑0÷`, wait, then CLx | A blinking zero, then a steady `0.` (M p. 22) | Automated test; blinking also in the running app |
| REQ-09 | `1 EEX 99↑10×` | `9.999999999   99` (M p. 22) | Automated test |
| REQ-10 | `1 EEX CHS 99↑10÷` | `0.` (M p. 22) | Automated test |
| REQ-11 | Each "Silent" item for entry, display, and stack, and an error's stack | The behaviour observed in E and recorded in hp35-behaviour.md | Automated test |
| INV-3 | The tests of the engine | They run without a window, and two calculators at once do not affect each other | Automated test |

Verify: In the running app, the examples of manual pages 1 to 5, 7, 12 (first result), 13, and 14 show the listed values, and 1 ENTER 0 ÷ blinks until the next key.

## References

- parent — _bmad-output/epic-hp35-simulator/epic-hp35-simulator.md
- behaviour — _bmad-output/epic-hp35-simulator/hp35-behaviour.md

## Notes

- Decision: 2026-12-23, the division by zero blinks already in this story, because ÷ is part of it.
- Decision: 2026-12-23, directly after EEX the display shows the exponent 00 as in ROM v4, although the manual (p. 13) shows it only from the next key on.
