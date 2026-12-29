---
id: 1
type: story
title: "Users calculate in MathPrint on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-01, REQ-02, REQ-03, REQ-05, REQ-06, REQ-07, REQ-08, REQ-09, REQ-10, REQ-12]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: []
refined: true
hitl: true
risk: high
---

# Users calculate in MathPrint on a TI-30X Plus

## Description

The TI-30X Plus is the seventh plugin, with a plain drawing. The user types fractions, powers, and roots as in a textbook, and gets the results and fractions of the guidebook. The user compares ten examples with the device.

## Requirements

- **REQ-01 — Model:** The desktop app shall offer the TI-30X Plus as the plugin `ti-30x-plus` with the name `TI-30X Plus MathPrint`.
- **REQ-02 — Entry:** WHEN the user types an expression, the TI-30X Plus shall show it in four lines as the section Entry describes.
- **REQ-02 — Result:** WHEN a result has no room beside its entry, the TI-30X Plus shall show it at the right of the next line.
- **REQ-02 — Correcting:** WHEN the user moves the cursor, overwrites, inserts, or deletes, the TI-30X Plus shall change the entry at the cursor.
- **REQ-03 — MathPrint:** The TI-30X Plus shall show fractions, mixed numbers, roots, and powers in textbook form, nested up to four levels.
- **REQ-05 — Order:** WHEN the user presses enter, the TI-30X Plus shall evaluate the expression in the order of the section Order of operations.
- **REQ-06 — Digits:** The TI-30X Plus shall calculate with 13 digits and show at most 10.
- **REQ-07 — History:** WHEN the user moves up through the history and presses enter, the TI-30X Plus shall paste the chosen entry or result.
- **REQ-07 — Last result:** WHEN the user begins an entry with an operator, the TI-30X Plus shall put `ans` before it.
- **REQ-08 — Second function:** WHEN the user presses 2nd and a key, the TI-30X Plus shall choose the second function of this key.
- **REQ-09 — Functions (powers, roots, reciprocal, percent, EE):** WHEN the user uses one of these functions, the TI-30X Plus shall give its result.
- **REQ-10 — Errors:** IF an expression cannot be evaluated, THEN the TI-30X Plus shall show the message of the section Errors.
- **REQ-10 — After the error:** WHEN the user presses clear after an error, the TI-30X Plus shall show the entry again with the cursor at its end (D9).
- **REQ-12 — Exact results (fractions only):** WHEN a result is a fraction, the TI-30X Plus shall show it as the section Fractions describes.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: The other models and the app itself.
- The dot font is an own drawing; no picture of the guidebook is copied into it.
- Not in this story: exact roots, π, e, the toggle key, the MODE menu, Classic, and variables (story 2); scientific functions, probability, and the MATH menus (story 9); switching off (story 6); the look and the computer keyboard (story 7). Keys of later stories do nothing. The mouse presses all keys.

## Verification

"Examples" is the table Examples of the guidebook for story 1. "Dn" is a reading of the device in the same document.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-01 | Start of the app with `--model "TI-30X Plus MathPrint"` | The model with an empty line, the cursor, and DEG | Automated test |
| REQ-02, 03, 05, 09, 12 | Every row of Examples | The listed entry and result | Automated test |
| REQ-02 | 3%*5000, then + 2.3%*7300, then × 280 | Four full lines; 317.9 stands in a line of its own | Automated test |
| REQ-02 | 12345 enter, ▲ ▲ enter, ◀ ◀ 9 | `12395` (D15) | Automated test |
| REQ-02 | An inserted and a deleted character | The entry as the section Entry states | Automated test |
| REQ-02 | 300 digits | All are in the entry, no chequered cursor (D3) | Automated test |
| REQ-02 | 2nd [reset] ; then 2 ; then clear | The menu RESET ; the screen MEMORY CLEARED (D2) ; the empty home screen, history and `ans` empty | Automated test |
| REQ-03 | A fraction in a root in a fraction | Its textbook form, in the dots of the display | Automated test |
| REQ-03 | 2 xⁿ 2 xⁿ 2 xⁿ 2 xⁿ 2 ; then xⁿ | Four levels ; the cursor chequered for a moment, no fifth level (D14) | Automated test |
| REQ-03 | 1 + 2 n/d 3 ; ( 1 + 2 ) n/d 3 | 5 over 3 ; 1 (D13) | Automated test |
| REQ-05 | 2 xⁿ 3 xⁿ 2 ; 3 x² x² ; (−) 3 x² | 512 ; 81 ; -9 | Automated test |
| REQ-05 | 4 × ( 2 + 3 enter ; 200 + 10 2nd [%] enter | 20 (D11) ; 200.1 (D12) | Automated test |
| REQ-06 | 2 ÷ 3, then − .6666666666 | `0.666666667`, then `6.67E-11` (D8) | Automated test |
| REQ-06 | 9999999999 + 1 ; 1 ÷ 1000 ; 1 ÷ 3000 ; 1 ÷ 30000 | `1E10` ; `0.001` ; `0.000333333` ; `0.000033333` (D7) | Automated test |
| REQ-06 | 1 EE (−) 99 ÷ 10 | 0 (D10) | Automated test |
| REQ-07 | 7²−4(3)(1), then 2nd [√] ▲ ▲ enter enter | The pasted entry under the root, and 6.08276253 | Automated test |
| REQ-07 | 2nd ▲ in a denominator, then enter | The chosen entry stands in the denominator | Automated test |
| REQ-07 | 1 enter, + 1 enter, then 150 × enter, then ▲ to the top | The top is `ans+1` with 116; 37 entries are left (D4) | Automated test |
| REQ-08 | 2nd ; 2nd again | 2ND appears ; 2ND goes, and the next key has its first function | Automated test |
| REQ-10 | 1 ÷ 0 ; 2 + ) ; 2nd [√] (−) 4 ; 10 xⁿ 100 | `Division by 0` ; `Syntax` ; `Domain` ; `Overflow`, laid out as the section Errors states; after clear, the entry with the cursor at its end (D9) | Automated test |
| REQ-10 | 2nd [quit] after an error | The home screen with an empty entry | Automated test |
| REQ-12 | n/d 1.2 + 1.3 ▼ 4 | 0.625, not a fraction | Automated test |
| REQ-12 | n/d 1 ▼ 1000 ; 1 ▼ 9999 ; 2 ▼ 2000 ; 6999 ▼ 7 ; 7001 ▼ 7 | Fraction ; `0.00010001` ; 1 over 1000 ; fraction ; `1000.142857` (D5) | Automated test |
| REQ-12 | 1 ÷ 2 + n/d 1 ▼ 2 ; 1 ÷ 2 + n/d 1 ▼ 4 ; 225 ÷ 4 | 1 ; 3 over 4 (D6) ; 56.25 | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |
| INV-3 | The engine | No user interface, clock, or static state | Review |
| High risk | Ten rows of Examples in the packaged app, by mouse, beside the device | The same entry, line, and result as on the device | Once in the app, by a person |

Verify: The user types the quadratic formula of page 17 as a stacked fraction with a root, sees -2, and brings the entry back with ▲ and enter.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md
- pattern — _bmad-output/epic-sharp-el531th/tickets/story-users-calculate-with-equations-on-an-el-531th.md

## Notes

- Risk: high, because every later story builds on the MathPrint editor, its layout, and the history.
- Decision: 2026-12-29, The story is split; story 9 takes the scientific functions, probability, and the MATH menus.
- Decision: 2026-12-29, the readings D1 to D15 of the device are entered in ti30x-behaviour.md. Where the device differs from the guidebook (the cursor after an error), the reading applies.
- Decision: 2026-12-29, The entry is full above 300 digits; the device showed no limit up to 300 (D3). The exact limit is an own choice and no test states it.
- Decision: 2026-12-29, Until story 2, a root that is not rational is shown as a decimal number.
- Decision: 2026-12-29, The history holds 37 entries, whatever their length (D4 used only `ans+1`).
- Decision: 2026-12-29, A negative fraction has the same limits as a positive one; the tests check only positive ones.
- Decision: 2026-12-29, The plain drawing shows 2ND and DEG as text in the status line; its fixed indicators, seen in D2, are a matter of story 7.
