---
id: 3
type: story
title: "Users calculate with fractions and times on an EL-531TH"
parent: epic-sharp-el531th
covers: [REQ-18, REQ-19]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-sharp-el531th/el531th-behaviour.md]
after: [2]
refined: true
hitl: false
risk: medium
---

# Users calculate with fractions and times on an EL-531TH

## Description

The user enters fractions and sexagesimal numbers, calculates with them, and changes a result into the other forms. The keys a b/c, d/c, D°M'S, and ↔DEG work.

## Requirements

- **REQ-18 — Fractions:** WHEN the user enters or converts fractions, the EL-531TH shall show them as mixed, improper, or decimal numbers.
- **REQ-18 — Too long:** IF a fraction needs more than 10 places, THEN the EL-531TH shall show a decimal number.
- **REQ-18 — Denominator:** IF a denominator is 0, THEN the EL-531TH shall show Error 2.
- **REQ-19 — Time:** WHEN the user enters or converts sexagesimal numbers, the EL-531TH shall show degrees, minutes, and seconds.
- **REQ-19 — Range:** IF an entered time or a value for ↔DEG lies outside the range in the manual, THEN the EL-531TH shall show Error 2.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: The results and displays of stories 1 and 2, the other models, and the app itself.
- Not in this story: number bases, statistics, the look true to scale, and the computer keyboard.

## Verification

"Own choice" is a case of the section Own choices for story 3.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-18 | Every row of the table [8] | The listed displays; a fraction ends with a decimal point | Automated test |
| REQ-18 | The rows for p. 19 of the guide | Both lines as listed | Automated test |
| REQ-18 | 7 ab/c 5 yˣ 5 = ; 2ndF d/c ; ab/c ; ab/c | `16807r3125.` ; the same ; 5.37824 ; `16807r3125.` (own choice) | Automated test |
| REQ-18 | 1 ÷ 3 = ; ab/c | 0.333333333 ; `1r3.` (own choice) | Automated test |
| REQ-18 | √ 2 = ; ab/c | 1.414213562 ; the same (own choice) | Automated test |
| REQ-18 | 1 ab/c 2 + 1 ab/c 2 = ; 2 ab/c 4 = ; ON/C 2 ab/c 4 = | `1.` ; `2r4+K=` and `1.` ; `1r2.` (own choice) | Automated test |
| REQ-18 | 1 ab/c 2 STO A ; RCL A ; ab/c ; + 1 ab/c 3 = | `1r2.` ; `1r2.` ; 0.5 ; `5r6.` (own choice) | Automated test |
| REQ-18 | 1 ab/c 2 = ; ab/c ; + 1 ab/c 3 = | `1r2.` ; 0.5 ; 0.833333333 (own choice) | Automated test |
| REQ-18 | 1 ab/c 0 = , then ◀ | Error 2 ; the cursor on `r` (own choice) | Automated test |
| REQ-19 | Every row of the table [10] | The listed displays | Automated test |
| REQ-19 | The rows for p. 18 of the guide | Both lines as listed | Automated test |
| REQ-19 | 3 D°M'S 45 − 1 = ; 3 D°M'S 30 × 1.5 = | 2.75 ; `5°15'0"` (own choice) | Automated test |
| REQ-19 | 0 D°M'S 0 D°M'S 1500 = ; ON/C 1 ÷ 3 = 2ndF ↔DEG | `0°25'0"` ; `0°20'0"` (own choice) | Automated test |
| REQ-19 | 3 D°M'S 45 M+ ; 1 D°M'S 15 M+ ; RCL M | `3°45'0"` ; `1°15'0"` ; `5°0'0"` (own choice) | Automated test |
| REQ-19 | 10000 D°M'S 0 = | Error 2 | Automated test |
| REQ-19 | ↔DEG at and just outside each limit of the table [16], and 0 | A time ; Error 2 ; `0°0'0"` (0 is an own choice) | Automated test |
| REQ-18, REQ-19 | FIX, SCI, and ENG with a fraction and a time | The same display as with NORM1 (own choice) | Automated test |
| REQ-18, REQ-19 | An equation with a fraction, one with a time, then ON/C ▲ ▲ | Both with their answers in the same form | Automated test |
| REQ-18, REQ-19 | Every other rule of Own choices for story 3 | As the rule says | Automated test |
| REQ-18, REQ-19 | One fraction and one time with their conversions, in the packaged app, by mouse | The listed displays | Once in the app |
| INV-1 | The files of the story | No picture or page of a manual | Review |

Verify: The examples [8] and [10] show the listed displays; the range of ↔DEG in [16] ends where the table says.

## References

- parent — _bmad-output/epic-sharp-el531th/epic-sharp-el531th.md
- behaviour — _bmad-output/epic-sharp-el531th/el531th-behaviour.md

## Notes

- Risk: medium, because values get a form that memories, constants, and playback carry along, and no device is there to check the own choices.
- Decision: 2026-12-23, Number bases are a story of their own, after this one.
- Decision: 2026-12-23, A fraction in the lower line ends with a decimal point, as in the guide, although the manual ranks first.
- Decision: 2026-12-23, The own choices for story 3 in el531th-behaviour.md apply.
