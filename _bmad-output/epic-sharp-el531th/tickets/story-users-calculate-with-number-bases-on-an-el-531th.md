---
id: 6
type: story
title: "Users calculate with number bases on an EL-531TH"
parent: epic-sharp-el531th
covers: [REQ-20]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-sharp-el531th/el531th-behaviour.md]
after: [3]
refined: true
hitl: false
risk: medium
---

# Users calculate with number bases on an EL-531TH

## Description

The user calculates with binary, pental, octal, and hexadecimal numbers, converts them into each other and into decimal numbers, and applies logical operations. The keys ▶BIN, ▶PEN, ▶OCT, ▶HEX, ▶DEC, NOT, AND, OR, XOR, XNOR, and NEG work.

## Requirements

- **REQ-20 — Conversion:** WHEN the user presses the key of a base, the EL-531TH shall convert the value and show the sign of the base.
- **REQ-20 — Calculation:** WHILE a base is selected, the EL-531TH shall calculate with whole numbers in this base.
- **REQ-20 — Negative numbers:** WHILE a base is selected, the EL-531TH shall show a negative number as a complement with 10 digits.
- **REQ-20 — Fractional part:** IF a result in a base or a value converted into it has a fractional part, THEN the EL-531TH shall cut it off.
- **REQ-20 — Logic:** WHILE a base is selected, the EL-531TH shall calculate NOT, AND, OR, XOR, XNOR, and NEG.
- **REQ-20 — Range:** IF an entered number, a logical operand, or a result lies outside the range of the base, THEN the EL-531TH shall show Error 2.
- **REQ-20 — Other keys:** IF the user presses a key without a meaning in the selected base, THEN the EL-531TH shall change nothing.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: The results and displays of stories 1 to 3 with decimal numbers, the other models, and the app itself.
- Not in this story: statistics, the look true to scale, and the computer keyboard.

## Verification

"Own choice" is a case of the section Own choices for story 6.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-20 | All rows of the table [9] in one run, on one calculator | The listed displays | Automated test |
| REQ-20 | The rows for p. 26 of the guide | Both lines as listed | Automated test |
| REQ-20 | Smallest and largest value of each base in the table [16], converted from DEC, and one beyond | The limits of the table ; Error 2 | Automated test |
| REQ-20 | NOT and NEG at each limit of the table [16], and just outside, where needed with a calculated operand | A result ; Error 2 | Automated test |
| REQ-20 | HEX: 2540BE400 = ; FDABF41C00 = | Error 2 (own choice: entry) | Automated test |
| REQ-20 | BIN: 111 ÷ 10 = ; 111 ÷ 10 × 10 = ; NEG 111 ÷ 10 = | `11` ; `111` ; `1111111101` (own choice) | Automated test |
| REQ-20 | BIN: 1010 + 11 ▶HEX ; 1010 + ▶HEX | `1010+11▶HEX` and `d` ; Error 1 (own choice) | Automated test |
| REQ-20 | BIN: 111 NEG ; NEG ; 1000000000 NEG | `1111111001` ; `111` ; no change (own choice) | Automated test |
| REQ-20 | BIN: 11 + 1 AND 1 = ; 1011 OR 100 AND 110 = ; NOT 1011 AND 1101 = | `0` ; `1111` (manual, Priority) ; `100` (own choice) | Automated test |
| REQ-20 | BIN: 1 ÷ 11 × 11 = ; NEG ( 111 ÷ 10 ) × 10 = | `1` ; `1111111001` (own choice) | Automated test |
| REQ-20 | DEC: 2.5 ▶DEC ; 1 Exp 10 ▶DEC | 2.5 (own choice) ; Error 2 (manual [16]) | Automated test |
| REQ-20 | BIN: 11 + 1 = ; 101 ▶HEX | `100` ; `101▶HEX` and `5` (own choice: without K) | Automated test |
| REQ-20 | DEC with FIX and TAB 0: 2.7 ▶BIN ; 2.7 = ▶BIN | `11` ; `11` (own choice) | Automated test |
| REQ-20 | PEN: 13 XOR 4 = ; 2222222222 OR 1 = | `22` ; Error 2 (own choice) | Automated test |
| REQ-20 | BIN: 111111111 + 1 = ; 111111111 + 1 − 1 = | Error 2 ; `111111111` (own choice) | Automated test |
| REQ-20 | DEC: 2.5 = ▶BIN ; ▶DEC | `2.5▶BIN` and `10` ; `10▶DEC` and `2.` (upper line: own choice) | Automated test |
| REQ-20 | DEC: 1.5 STO A, ON/C ▶BIN, RCL A ; × 10 = ; ▶DEC RCL A | `1` ; `11` ; 1.5 (own choice) | Automated test |
| REQ-20 | 512 ▶BIN, then ◀ | Error 2 ; the cursor at the end, still decimal (own choice) | Automated test |
| REQ-20 | ON/C in HEX ; then CA, MODE 0, HOME, OFF, M-CLR, RESET, each in HEX | Still HEX ; decimal (own choice) | Automated test |
| REQ-20 | Each key without a meaning, in each base, during an entry and after a result | No change (RANDOM: manual; others: own choice) | Automated test |
| REQ-20 | FIX, SCI, and ENG with a number in HEX | The same number as with NORM1 (own choice) | Automated test |
| REQ-20 | An equation in BIN with =, then ON/C ▲ ; ▶HEX, then ON/C ▲ | The equation with its answer ; nothing stored (manual, Playback) | Automated test |
| REQ-20 | Every other rule of Own choices for story 6 | As the rule says | Automated test |
| REQ-20 | 1AC through all five bases and one logical operation, in the packaged app, by mouse | The displays of p. 26 | Once in the app |
| INV-1 | The files of the story | No picture or page of a manual | Review |

Verify: The examples [9] show the listed displays; the ranges of the bases in [16] end where the table says.

## References

- parent — _bmad-output/epic-sharp-el531th/epic-sharp-el531th.md
- behaviour — _bmad-output/epic-sharp-el531th/el531th-behaviour.md

## Notes

- Risk: medium, because the same keys get another meaning in a base, and no device is there to check the own choices.
- Decision: 2026-12-23, Fractional parts are cut off only at the end of a calculation.
- Decision: 2026-12-23, A conversion during an entry calculates the whole equation.
- Decision: 2026-12-23, NEG during the entry of a number changes its sign at once.
- Decision: 2026-12-23, The own choices for story 6 in el531th-behaviour.md apply.
