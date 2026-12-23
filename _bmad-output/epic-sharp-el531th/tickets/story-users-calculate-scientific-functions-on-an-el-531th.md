---
id: 2
type: story
title: "Users calculate scientific functions on an EL-531TH"
parent: epic-sharp-el531th
covers: [REQ-11, REQ-12, REQ-13, REQ-14, REQ-15, REQ-16, REQ-17]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-sharp-el531th/el531th-behaviour.md]
after: [1]
refined: true
hitl: false
risk: medium
---

# Users calculate scientific functions on an EL-531TH

## Description

The function keys, angular units, memories, chain calculations, the modify function, and random numbers work. After this story, the EL-531TH is a usable scientific calculator.

## Requirements

- **REQ-11 — Functions:** WHEN the user enters a function key, the EL-531TH shall calculate the function in the selected angular unit.
- **REQ-12 — Ranges:** IF an argument lies outside the range in the manual, THEN the EL-531TH shall show Error 2.
- **REQ-13 — Angular units:** WHEN the user converts an angle or coordinates, the EL-531TH shall show the converted values.
- **REQ-14 — Memories:** WHEN the user stores or recalls a value, the EL-531TH shall use the memories A to F, X, Y, M, and ANS.
- **REQ-15 — Chain (functions):** WHEN the user continues after a result with a function, the EL-531TH shall calculate with this result.
- **REQ-16 — Modify:** WHEN the user presses MDF, the EL-531TH shall calculate on with the value as displayed.
- **REQ-17 — Random:** WHEN the user presses RANDOM, the EL-531TH shall offer random numbers, dice, coin, and integers from 0 to 99.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: The results and displays of story 1, the other models, and the app itself.
- Not in this story: fractions, time, number bases, statistics, the look true to scale, and the computer keyboard.

## Verification

"Own choice" is a case of the section Own choices for story 2.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-11 | Every row of the table [4], and the further examples of the guide | The listed displays, with the forms of the upper line | Automated test |
| REQ-11 | +/− 2 x² = ; ( +/− 2 ) x² = | −4. ; 4. (own choice) | Automated test |
| REQ-11 | 100 + 200 + 10 % ; 10 + 200 × 5 % ; 25 % | 330. ; 20. ; 0.25 (own choice) | Automated test |
| REQ-11 | sin π = in RAD | 0. (own choice) | Automated test |
| REQ-12 | Each function of the table [16] in this story, at and just outside each limit | A result ; Error 2 | Automated test |
| REQ-12 | tan 90 = , then ◀ | Error 2 ; the cursor on tan (own choice) | Automated test |
| REQ-13 | Every row of the tables [5] and [11] | The listed displays and the new unit | Automated test |
| REQ-13 | After →rθ or →xy: RCL X, RCL Y | The two values | Automated test |
| REQ-14 | Every row of the table [6] | The listed displays; the sign M only while M is not 0 | Automated test |
| REQ-14 | A value in M, A, and Y, then each row of the clearing table | M, A to F, X, and Y as listed | Automated test |
| REQ-14 | An equation with a memory, then ▲ | The stored equations are gone | Automated test |
| REQ-15 | 8 × 2 = ; x² = and 44 + 37 = ; √ = | 16. ; 256. and 81. ; 9. | Automated test |
| REQ-15 | 44 + 37 = , ON/C, √ = | 9. | Automated test |
| REQ-16 | Every row of the table [12] | The listed displays | Automated test |
| REQ-17 | Each item of RANDOM with the smallest and the largest source number, then ENT | 0 and 0.999 ; 1 and 6 ; 0 and 1 ; 0 and 99 ; the next number, also in Y | Automated test |
| REQ-11 | One function of each kind, a memory, and RANDOM in the packaged app, by mouse | The listed displays | Once in the app |
| INV-3 | The engine | It takes random numbers from outside and has no static state | Review |
| INV-1 | The files of the story | No picture or page of a manual | Review |

Verify: The examples [4] to [7], [11], and [12] show the listed displays; the ranges in [16] end where the table says.

## References

- parent — _bmad-output/epic-sharp-el531th/epic-sharp-el531th.md
- behaviour — _bmad-output/epic-sharp-el531th/el531th-behaviour.md

## Notes

- Risk: medium, because stories 3 and 4 build on the priorities and memories, and no device is there to check the own choices.
- Decision: 2026-12-23, The own choices for story 2 in el531th-behaviour.md apply. No source shows these cases; the user approved them.
