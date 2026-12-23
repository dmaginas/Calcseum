---
id: 2
type: story
title: "Users calculate with functions and memory"
parent: epic-hp35-simulator
covers: [REQ-02, REQ-06, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-17]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-hp35-simulator/hp35-behaviour.md]
after: [1]
refined: true
hitl: false
risk: medium
---

# Users calculate with functions and memory

## Description

The function keys, π, STO, and RCL work with modern mathematics. Improper functions blink like the division by zero.

## Requirements

- **REQ-02 — Stack:** WHEN the user presses ENTER, R↓, x⇄y, or an operation, the HP-35 shall move the stack as the section Stack describes.
- **REQ-06 — Functions:** WHEN the user presses a function key other than arc, the HP-35 shall show the exact result rounded to 10 significant digits.
- **REQ-07 — Memory:** WHEN the user presses RCL, the HP-35 shall show the number that STO saved last.
- **REQ-08 — Improper operation:** IF an operation is improper, THEN the HP-35 shall show a blinking zero until the user presses the next key.
- **REQ-09 — Overflow:** IF the magnitude of a result or entry reaches 10^100, THEN the HP-35 shall show the magnitude `9.999999999   99`.
- **REQ-10 — Underflow:** IF the magnitude of a result or entry is below 10^-99, THEN the HP-35 shall show zero.
- **REQ-11 — Silent manual:** WHERE the manual is silent, the HP-35 shall behave like the ROM v4 emulator, except for the last digits of results.
- **REQ-17 — π:** WHEN the user presses π, the HP-35 shall show 3.141592654.

## Invariants & Boundaries

- Binding invariants: `INV-1` (no foreign material), `INV-2` (sourced tests), `INV-3` (engine without UI)
- Must not change: the arithmetic, entry, and stack behaviour of story 1.
- Out of this story: the look of the case, the switch, and the computer keyboard.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-06 | Examples of M p. 8 to 10, 16 to 19, 22, 32, 33, and 35 | The values listed in hp35-behaviour.md | Automated test |
| REQ-06 | Each case of the section Known deviations | The value in the column Calcseum | Automated test |
| REQ-06 | `2.02 ln e^x` | `2.02` (E) | Automated test |
| REQ-06 | `2↑9 x^y` | `81.`, where E shows 80.99999994 | Automated test |
| REQ-06 | `180 sin` | `0.` (E) | Automated test |
| REQ-02 | `1↑2↑3↑30 sin`, then R↓ three times | `.5`, then `3.`, `2.`, `2.`: z is copied to T (M p. 17) | Automated test |
| REQ-02 | `1↑2↑3↑4 √x`, then R↓ three times | `2.`, then `3.`, `2.`, `1.`: only X changes (M p. 17) | Automated test |
| REQ-07 | `25 STO`, then `1 RCL÷` and `3 RCL÷` | `.04` and `.12` (M p. 15) | Automated test |
| REQ-08 | √ of -1; ln, log, and x^y with x = 0 and x = -1; arcsin and arccos of 1.1 | A blinking zero until the next key (M p. 22, any key: E) | Automated test |
| REQ-09 | `100↑10 x^y` | `9.999999999   99` (M p. 22) | Automated test |
| REQ-10 | `300 CHS e^x` | `0.` (M p. 22) | Automated test |
| REQ-11 | Each "Silent" item for functions, memory, arc, and errors | The behaviour observed in E and recorded in hp35-behaviour.md | Automated test |
| REQ-17 | `3↑×π×` | `3.141592654` after π, then `28.27433389` (M p. 9) | Automated test |

Verify: In the running app, the examples of manual pages 8 to 19, 32, and 33 show the listed values or the listed deviation, and the root of -1 blinks until the next key.

## References

- parent — _bmad-output/epic-hp35-simulator/epic-hp35-simulator.md
- behaviour — _bmad-output/epic-hp35-simulator/hp35-behaviour.md

## Notes

- Decision: 2026-12-23, function results use modern mathematics, so tests never take the last digits of E as the expected value.
