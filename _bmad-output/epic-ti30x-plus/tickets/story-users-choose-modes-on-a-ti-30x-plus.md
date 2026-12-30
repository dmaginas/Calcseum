---
id: 11
type: story
title: "Users choose modes on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-11]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [2]
refined: true
hitl: false
risk: medium
---

# Users choose modes on a TI-30X Plus

## Description

The MODE menu sets the angle unit, the notation, and the number of decimals; the results and the status line follow it. The stories 5, 9, and 12 build on this menu.

## Requirements

- **REQ-11 — Menu:** WHEN the user presses mode, the TI-30X Plus shall show the MODE menu with DEGREE chosen and set items inverted.
- **REQ-11 — Move:** WHEN the user presses an arrow key in the MODE menu, the TI-30X Plus shall choose the next item in this direction.
- **REQ-11 — Second page:** WHEN the user moves below the row REAL, the TI-30X Plus shall show the second page of the menu.
- **REQ-11 — Set:** WHEN the user presses enter on an item of story 11, the TI-30X Plus shall set it and keep the menu open.
- **REQ-11 — Not built:** WHEN the user presses enter on an item of another story, the TI-30X Plus shall keep the setting.
- **REQ-11 — Leave:** WHEN the user presses clear or 2nd [quit] in the MODE menu, the TI-30X Plus shall show the home screen with the entry as it was.
- **REQ-11 — Status line:** The TI-30X Plus shall show the set angle unit, SCI or ENG, and FIX in the status line.
- **REQ-11 — SCI:** WHILE SCI is set, the TI-30X Plus shall show decimal results with one digit before the point and a power of ten.
- **REQ-11 — ENG:** WHILE ENG is set, the TI-30X Plus shall show decimal results with an exponent that is a multiple of 3.
- **REQ-11 — FIX:** WHILE a number of decimals is set, the TI-30X Plus shall show decimal results with this number of decimals.
- **REQ-11 — Too many digits:** IF a result with FIX needs more than 10 digits, THEN the TI-30X Plus shall show fewer decimals.
- **REQ-11 — Exact:** WHILE any mode is set, the TI-30X Plus shall show fractions, roots, and multiples of π unchanged.
- **REQ-11 — Precision:** WHILE any mode is set, the TI-30X Plus shall calculate with the full value of `ans` and of the variables.
- **REQ-11 — Earlier lines:** WHEN the user changes a mode, the TI-30X Plus shall keep the earlier lines as they were shown.
- **REQ-11 — Recall:** WHILE any mode is set, RECALL VAR shall show decimal values in this mode.
- **REQ-11 — Recall paste:** WHEN the user pastes a decimal value from RECALL VAR, the TI-30X Plus shall paste it as NORMAL and FLOAT show it.
- **REQ-11 — Reset:** WHEN the user resets the calculator, the TI-30X Plus shall set DEGREE, NORMAL, and FLOAT.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the cases of the stories 1, 2, and 10.
- Not in this story: Classic (story 12); the effect of the angle unit (story 9); complex formats and number bases (story 5); keeping the modes after a restart of the app (story 6).

## Verification

"Examples" is the table Examples of the guidebook for story 11. "Own" is the section Own choices of story 11.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-11 | Every row of Examples | The listed entry, result, status line, and menu | Automated test |
| REQ-11 | mode ; mode ▼ ▼ ▼ ▼ | The rows, inverted items, and arrows of p. 4 ; the second page | Automated test |
| REQ-11 | ▲ ◀ on DEGREE ; ▶ ▶ ▶ in the first row ; ▼ on the last row | Nothing ; GRADIAN stays chosen ; nothing (Own) | Automated test |
| REQ-11 | enter on a+bi, r∠θ, HEX, BIN, OCT, CLASSIC | The setting stays (Own) | Automated test |
| REQ-11 | 7 + mode ▶ enter clear ; the same with 2nd [quit] | `7+` in the entry, RAD in the status line (Own) | Automated test |
| REQ-11 | SCI: 5 ; 0 ; 2 ÷ 3 | `5E0` ; `0E0` ; `6.666666667E-1` (Own) | Automated test |
| REQ-11 | ENG: 0 ; 2 ÷ 3 ; 0.00012 ; 999.99999999999 | `0E0` (p. 13) ; `666.6666667E-3` ; `120E-6` ; `1E3` (Own) | Automated test |
| REQ-11 | FIX 2: 5 ; 1 ÷ 1000 ; (−) 1 ÷ 1000 ; 1234567890 ; 1 EE 12. FIX 9: 12345.678 | `5.00` ; `0.00` ; `0.00` ; `1234567890` ; `1.00E12`. `12345.67800` (Own) | Automated test |
| REQ-11 | FIX 2 with SCI, then with ENG: 12345 | `1.23E4` ; `12.35E3` (Own) | Automated test |
| REQ-11 | FIX 2: n/d 1 ▼ 3 enter ◂▸≈ ◂▸≈ | 1/3 ; `0.33` ; `0.33◂▸` with 1/3 (Own) | Automated test |
| REQ-11 | FIX 2: 2 ÷ 3 sto→ x enter, recall, enter ; then FLOAT, x enter | `0.67`, `1:x=0.67`, pastes `0.666666667` ; the old line stays `0.67`, x gives `0.666666667` (Own) | Automated test |
| REQ-11 | RADIAN, ENG, FIX 2, then 2nd [reset] 2 | DEGREE, NORMAL, FLOAT (p. 11) | Automated test |
| REQ-11 | Every case of the stories 1, 2, and 10 | Unchanged | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user presses mode ▼ ▶ ▶ enter clear, types 350 × 560 enter, and sees `196E3` with ENG in the status line.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Modes, Examples of the guidebook for story 11, Own choices of story 11
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-keep-values-in-variables-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because the form of every decimal result changes, but not how values are calculated.
- Decision: 2026-12-30, the owner takes no more readings and left the open choices and the split to the agent.
