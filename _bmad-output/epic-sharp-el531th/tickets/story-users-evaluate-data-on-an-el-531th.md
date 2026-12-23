---
id: 4
type: story
title: "Users evaluate data on an EL-531TH"
parent: epic-sharp-el531th
covers: [REQ-21, REQ-22]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-sharp-el531th/el531th-behaviour.md]
after: [6]
refined: true
hitl: false
risk: medium
---

# Users evaluate data on an EL-531TH

## Description

The user enters up to 100 data items in the statistics mode, corrects them, and reads mean, deviations, sums, and the coefficients of six regressions. The keys DATA, CD, (x,y), x', y', and those of the statistics values work.

## Requirements

- **REQ-21 — Mode:** WHEN the user chooses a sub-mode with MODE 1, the EL-531TH shall start it with empty data.
- **REQ-21 — Sign:** WHILE a statistics mode is on, the EL-531TH shall show the sign STAT.
- **REQ-21 — Values:** WHILE a statistics mode is on, the EL-531TH shall calculate the values of the manual from the entered data.
- **REQ-21 — Regressions:** WHILE a regression mode is on, the EL-531TH shall calculate its coefficients by the formulas of the manual.
- **REQ-21 — Estimates:** WHEN the user presses x' or y' in a regression mode, the EL-531TH shall show the estimated value.
- **REQ-21 — Second value:** WHEN the user presses ←,→ after two solutions of x', the EL-531TH shall show the other one.
- **REQ-21 — No result:** IF a formula has a denominator of 0, no solution, or a number from 10¹⁰⁰ on, THEN the EL-531TH shall show Error 2.
- **REQ-21 — Depth:** IF more numbers wait than the statistics mode allows, THEN the EL-531TH shall show Error 3.
- **REQ-22 — Entry:** WHEN the user presses DATA, the EL-531TH shall store the data set.
- **REQ-22 — Number:** WHEN the EL-531TH has stored a data set, it shall show the number of sets.
- **REQ-22 — Browsing down:** WHEN the user presses the down key in a statistics mode, the EL-531TH shall show the next item of the data.
- **REQ-22 — Browsing up:** WHEN the user presses the up key in a statistics mode, the EL-531TH shall show the item before.
- **REQ-22 — Correction:** WHEN the user enters a value for a shown item with DATA, the EL-531TH shall replace this item.
- **REQ-22 — Deletion:** WHEN the user presses CD at a shown item, the EL-531TH shall delete its data set.
- **REQ-22 — Too many:** IF a data set would lead above 100 data items, THEN the EL-531TH shall show Error 3.
- **REQ-22 — Unsuitable data:** IF a value does not suit the formula or the frequency, THEN the EL-531TH shall show Error 2.
- **REQ-22 — Data after an error:** IF DATA leads to an error, THEN the EL-531TH shall keep the data unchanged.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: The results and displays of the normal mode, the other models, and the app itself. The key MODE 1, which had no effect until now, is the exception.
- Not in this story: the look true to scale and the computer keyboard.

## Verification

"Own choice" is a case of the section Own choices for story 4. "Test data" are those of the calculated table in the section Statistics.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-21, REQ-22 | Every row of the tables [13] and [14] | The listed displays | Automated test |
| REQ-21, REQ-22 | The rows for p. 27 to 32 of the guide | Both lines and the signs as listed | Automated test |
| REQ-21 | Test data in EXP, LOG, PWR, and INV | The values of the calculated table (mathematics) | Automated test |
| REQ-21 | QUAD: 1 (x,y) 2 ; 2 (x,y) 3 ; 3 (x,y) 2 ; then 2 x' ; ←,→ ; 3 x' ; ←,→ ; 4 x' | 1. ; 3. ; 2. ; no change ; Error 2 (mathematics; order: own choice) | Automated test |
| REQ-21 | RCL x̄ without data ; RCL sx with one value ; RCL b with equal x ; QUAD with two different x | Error 2 each | Automated test |
| REQ-21 | SD: 1 Exp 60 DATA ; RCL Σx² | Error 2 | Automated test |
| REQ-21 | SD: 1 Exp 60 DATA ; 2 Exp 60 DATA ; RCL sx ; RCL x̄ | Error 2 ; 1.5 ×10 60 (own choice) | Automated test |
| REQ-21 | HEX, then MODE 1 0 | Decimal numbers (own choice) | Automated test |
| REQ-21 | An equation with 5 and one with 6 waiting numbers | A result ; Error 3 | Automated test |
| REQ-21 | QUAD with the same data: 1 + 2 × ALPHA a = ; 1 + 2 × ALPHA a x² = | −1. ; Error 3 (own choice) | Automated test |
| REQ-21 | MODE 1 0, 5 DATA, then MODE 1 0 | `Stat 0` ; ▼ without effect | Automated test |
| REQ-21 | 5 STO M, MODE 1 0, 7 DATA, then CA ; HOME ; RCL M | Still STAT, no data (own choice) ; no STAT ; 5. | Automated test |
| REQ-22 | 100 sets in SD, 50 in LINE, 33 with a frequency in LINE ; one more | Accepted ; Error 3, and n is unchanged | Automated test |
| REQ-22 | SD: 5 (x,y) 0 DATA ; 5 (x,y) 2.5 DATA ; LOG: 0 (x,y) 1 DATA | Error 2 each, and n is 0 (own choice) | Automated test |
| REQ-22 | LINE: 2 DATA ; SD: 1 (x,y) 2 (x,y) 3 DATA | Error 1 each (own choice) | Automated test |
| REQ-22 | SD: 75 (x,y) 3 DATA ; DATA ; RCL n | 1. ; 2. ; 6. (own choice) | Automated test |
| REQ-22 | Table [14], then ON/C and RCL Σx ; RCL n | 225. ; 5. (from the corrected data of guide p. 29) | Automated test |
| REQ-22 | SD: 1, 2, 3 with DATA ; ▼ ▼ ▼ CD ; RCL Σx ; ▼ ▼ ▼ | `DATA SET=` and 2. ; 4. ; `X2=` and 3. (display after CD: own choice) | Automated test |
| REQ-22 | SD: 1 DATA, 2 DATA, ▲ ; ▲ ; ▼ ; ▼ | `N2=` ; `X2=` ; `N2=` ; no change (own choice) | Automated test |
| REQ-21 | The five base keys in each statistics mode | No change (own choice) | Automated test |
| REQ-21 | x', y', and ALPHA with a statistics value in the normal mode; RCL and ALPHA with each value that a sub-mode does not have | No change (own choice) | Automated test |
| REQ-21, REQ-22 | Every other rule of Own choices for story 4 | As the rule says | Automated test |
| REQ-21, REQ-22 | Table [14] and two values with RCL, in the packaged app, by mouse | The listed displays | Once in the app |
| INV-1 | The files of the story | No picture or page of a manual | Review |

Verify: The examples [13] and [14] show the listed displays.

## References

- parent — _bmad-output/epic-sharp-el531th/epic-sharp-el531th.md
- behaviour — _bmad-output/epic-sharp-el531th/el531th-behaviour.md

## Notes

- Risk: medium instead of low, because keys get a third meaning, four regressions have no example in the sources, and no device is there to check the own choices.
- Decision: 2026-12-23, The keys of the number bases have no effect in the statistics mode.
- Decision: 2026-12-23, With a, b, or c in a QUAD equation, only one number can wait, as the manual says.
- Decision: 2026-12-23, Data that do not suit the formula are rejected at DATA, not at the evaluation.
- Decision: 2026-12-23, A frequency is a whole number from 1 on.
- Decision: 2026-12-23, The own choices for story 4 in el531th-behaviour.md and the risk medium apply.
