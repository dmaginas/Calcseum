---
id: 2
type: story
title: "Users calculate on a Datamath"
parent: epic-datamath-plugins
covers: [REQ-10, REQ-11, REQ-12, REQ-13, REQ-14, REQ-15, REQ-16, REQ-17]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-datamath-plugins/datamath-behaviour.md]
after: [1]
refined: false
hitl: false
risk: medium
---

# Users calculate on a Datamath

## Description

The Datamath is the second plugin and calculates like the original, with chain calculation, constant, percent, and overflow. Its drawing is still plain.

## Requirements

- **REQ-10 — Number entry:** WHEN the user presses digit or decimal point keys, the Datamath shall build the number as the section Entry describes.
- **REQ-11 — Chain calculation:** WHEN the user presses +, −, ×, ÷, or =, the Datamath shall calculate in the order of the keys.
- **REQ-12 — Eight digits:** The Datamath shall cut results to 8 digits without rounding.
- **REQ-13 — Constant:** WHEN the user presses = or an operation again, the Datamath shall calculate as the section Constant describes.
- **REQ-14 — Percent:** WHEN the user presses %, the Datamath shall calculate as the section Percent describes.
- **REQ-15 — Clearing:** WHEN the user presses C or CE, the Datamath shall clear what the section Clearing describes.
- **REQ-16 — Overflow:** IF a result has more than 8 integer digits or a divisor is zero, THEN the Datamath shall act as the section Overflow describes.
- **REQ-17 — Display:** The Datamath shall format each number as the section Display describes.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: The app and the HP-35 plugin. If the shared interface for plugins needs a change, the tests of the HP-35 still pass.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-10 | `123456789`; `1.2.3` | `12345678.`; `1.23` | Automated test |
| REQ-11 | `12×13÷14+15-16=` | `12.`, `156.`, `11.142857`, `26.142857`, `10.142857` | Automated test |
| REQ-12 | `20÷3=` | `6.6666666` | Automated test |
| REQ-13 | `2+3++=`; `4×5=6=7=`; `12÷2=20=44=` | `2.` `5.` `8.` `11.`; `20.` `24.` `28.`; `6.` `10.` `22.` | Automated test |
| REQ-14 | `125-10%=+4%=` | `-12.5`, `112.5`, `4.5`, `117.0` | Automated test |
| REQ-15 | `5+4` CE `3=`; `1+2C3=` | `4.` `0.` `8.`; `3.` | Automated test |
| REQ-16 | `85000000+25150000×`, a digit, CE, `12.5=` | Sign with `1.1015000`; unchanged; `1.1015000` without the sign; `13.76875` | Automated test |
| REQ-16 | `1÷0=`; `-1÷0=` | Sign with `0.` | Automated test |
| REQ-17 | `1.273-.203=`; `C-125÷5+3×-4=` | `1.070`; `-125.` `-25.` `-0.` `88.` | Automated test |
| INV-1 | The files of the story | No ROM, scan, photo, or emulator code | Review |
| INV-2 | Every example in datamath-behaviour.md | Each is a test case with its source | Automated test; review |
| INV-3, INV-4 | The engine tests; the project of the app | They run without a user interface; it is unchanged by the Datamath | Automated test; review |

Verify: After switching to the Datamath by the context menu, the examples of manual pages 7 to 18 show the listed values.

## References

- parent — _bmad-output/epic-datamath-plugins/epic-datamath-plugins.md, section Requirements
- behaviour — _bmad-output/epic-datamath-plugins/datamath-behaviour.md
- manual — http://www.datamath.net/Manuals/TI-2500-II_US.pdf

## Notes

- The section Silent of datamath-behaviour.md is settled first: observe the emulator where it is a source, else mark our own choice.
- The plain drawing has all 19 keys and the display, and no switch. Switching the model starts the Datamath with `0.`.
