---
id: 1
type: story
title: "Users calculate with equations on an EL-531TH"
parent: epic-sharp-el531th
covers: [REQ-01, REQ-02, REQ-03, REQ-04, REQ-05, REQ-06, REQ-07, REQ-08, REQ-09, REQ-10, REQ-15, REQ-23]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-sharp-el531th/el531th-behaviour.md]
after: []
refined: true
hitl: false
risk: medium
---

# Users calculate with equations on an EL-531TH

## Description

The EL-531TH is the fourth plugin, with a plain drawing. The user enters, corrects, and recalls equations with the four operations and parentheses, and chooses the notation of the result.

## Requirements

- **REQ-01 — Model:** The app shall offer the EL-531TH as the plugin `sharp-el-531th` with the name `Sharp EL-531TH`.
- **REQ-02 — Two lines:** The EL-531TH shall show the equation in the upper line and the result with up to 10 digits and a 2-digit exponent below.
- **REQ-03 — Arithmetic:** WHEN the user completes an equation, the EL-531TH shall calculate it by the priority levels of the manual.
- **REQ-04 — Constant:** WHEN the user enters only a number after a result, the EL-531TH shall repeat the last operation with its constant.
- **REQ-05 — Editing:** WHEN the user moves the cursor, inserts, overwrites, or deletes, the EL-531TH shall change the equation at the cursor.
- **REQ-06 — Playback:** WHEN the user presses the up or down key in normal mode, the EL-531TH shall show the earlier equations and their answers.
- **REQ-07 — Notation:** WHEN the user selects FIX, SCI, ENG, NORM1, or NORM2 in SET UP, the EL-531TH shall show results in this notation.
- **REQ-08 — Precision:** The EL-531TH shall calculate internally with 14 digits of mantissa.
- **REQ-09 — Errors:** IF an equation breaks a rule or limit of the manual, THEN the EL-531TH shall show Error 1, 2, 3, or 4.
- **REQ-10 — Place of the error:** WHEN the user presses the left or right key after an error, the EL-531TH shall put the cursor on its place.
- **REQ-15 — Chain (operators only):** WHEN the user continues after a result with an operator, the EL-531TH shall calculate with this result.
- **REQ-23 — Clearing (entry, ANS, settings):** WHEN the user clears, changes the mode, or resets, the EL-531TH shall clear what the table of the manual names.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: The other models and the app itself.
- Not in this story: functions, angular units, memories, fractions, time, number bases, statistics, the look true to scale, and the computer keyboard. The mouse presses all keys.

## Verification

"Own choice" is a case of the section Own choices for story 1.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-01 | Start of the app with `--model "Sharp EL-531TH"` | The model with `0.` and DEG | Automated test |
| REQ-02 | 0.32 ÷ ; 1.6 Exp 19 ; = | `0.32÷_` and 0. ; `0.32÷_` and 1.6 with 19 ; `0.32÷1.6E19=` and 2. with −20 | Automated test |
| REQ-02 | An equation with more than 12 characters | An arrow on the side that hides a part | Automated test |
| REQ-03 | Every row of the tables [1] and [2] | The listed displays | Automated test |
| REQ-03 | 6 ÷ 2 ( 1 + 2 ) = | 1. (own choice) | Automated test |
| REQ-04 | Every row of the table [3] | The listed displays, with K in the equation | Automated test |
| REQ-05 | 3 × 5 + 2 = , ◀ to the 5, DEL, 6, = | 20. | Automated test |
| REQ-05 | The same with 2ndF INS, 6 on the 5 | 20. ; the overwrite mode stays after ON/C and ends with RESET | Automated test |
| REQ-05 | DEL at the right end | The last character goes | Automated test |
| REQ-06 | Every row of the table [1] | The listed displays and equations | Automated test |
| REQ-06 | Equations with more than 142 characters together | The oldest ones are gone | Automated test |
| REQ-07 | Every row of the table SET UP | The listed displays, with FIX, SCI, or ENG | Automated test |
| REQ-08 | 24 ÷ 7 = ; 1 ÷ 6 = | 3.428571429 ; 0.166666666 (cut off below 1) | Automated test |
| REQ-08 | 1 ÷ 3 × 3 = ; then − 1 = | 1. (own choice) ; −1. with −14 | Automated test |
| REQ-09 | 5 ÷ 0 = ; 9 Exp 99 × 10 = | Error 2 | Automated test |
| REQ-09 | 2 + ) = | Error 1 | Automated test |
| REQ-09 | 24 and 25 pending operations | A result ; Error 3 | Automated test |
| REQ-09 | 142 and 143 characters | Accepted ; Error 4 | Automated test |
| REQ-10 | 1 + 5 ÷ 0 = , then ◀ | The equation with the cursor on ÷ (own choice) | Automated test |
| REQ-15 | 6 + 4 = ; + 5 = | 10. ; 15. | Automated test |
| REQ-23 | Each row of the clearing table | Entry, ANS, stored equations, and settings as listed | Automated test |
| REQ-03 | The examples [1] to [3] in the packaged app, by mouse | The listed displays | Once in the app |
| INV-3 | The engine | No user interface, clock, or static state | Review |
| INV-1 | The files of the story | No picture or page of a manual | Review |

Verify: The examples [1] to [3] and those of SET UP show the listed displays; each of the four errors appears, and the cursor goes to its place.

## References

- parent — _bmad-output/epic-sharp-el531th/epic-sharp-el531th.md
- behaviour — _bmad-output/epic-sharp-el531th/el531th-behaviour.md
- window — _bmad-output/epic-hp35-simulator/epic-hp35-simulator.md

## Notes

- Risk: medium, because all later stories build on the equation editor, and no device is there to check the own choices.
- Decision: 2026-12-23, The own choices for story 1 in el531th-behaviour.md apply. No source shows these cases; the user approved them.
- Decision: 2026-12-23, Chain calculation with operators (REQ-15) comes in this story, because the key after a result must do something. The functions of example [7] stay in story 2.
