---
id: 2
type: story
title: "Users get exact results on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-08, REQ-10, REQ-12, REQ-13]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [1]
refined: true
hitl: false
risk: high
---

# Users get exact results on a TI-30X Plus

## Description

Square roots and multiples of π come out exactly, as `2√2` or `144π`, and the toggle key ◂▸≈ shows a result in its other form. This builds the exact values that the stories 9, 10, and 11 use.

## Requirements

- **REQ-08 — Multi-tap (π e i):** WHEN the user presses π e i one to four times, the TI-30X Plus shall type π, e, i, and π again.
- **REQ-08 — End of the multi-tap:** WHEN the user presses ▶ during a multi-tap, the TI-30X Plus shall end it and keep the typed constant.
- **REQ-12 — Exact roots:** WHEN a result is a square root within the limits of Exact results, the TI-30X Plus shall show it simplified.
- **REQ-12 — Exact π:** WHEN a result is a rational multiple of π within the limits of Exact results, the TI-30X Plus shall show it exactly.
- **REQ-12 — Decimal fallback:** IF a result has no exact form of the section Exact results, THEN the TI-30X Plus shall show it as a decimal number.
- **REQ-12 — E in a fraction:** WHEN a number holds E but no point, the TI-30X Plus shall treat it as exact.
- **REQ-12 — Exact ans:** WHEN a result is exact, the TI-30X Plus shall keep its exact value in `ans`.
- **REQ-13 — Toggle:** WHEN the user presses ◂▸≈ on an empty line, the TI-30X Plus shall show the last result in its other form, as Toggle states.
- **REQ-13 — Toggled ans:** WHEN the toggle shows a value, the TI-30X Plus shall keep this value in `ans`.
- **REQ-13 — Toggle in the history:** WHEN the toggle shows a value, the TI-30X Plus shall put its line into the history.
- **REQ-10 — Toggle in an entry:** IF the user types ◂▸≈ or f◂▸d inside a root, THEN the TI-30X Plus shall show Syntax after enter.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the cases of story 1. Only the own choice "E makes a number decimal" changes (D17); no case of story 1 depends on it.
- Not in this story: calculating with i and complex numbers (story 5); variables and sto→ (story 10); the MODE menu, FIX, SCI, ENG, and Classic (story 11); sin, tan⁻¹, abs, and the other functions (story 9).
- What no reading shows, for example a sum of three roots or a factor of π with more than 10 digits, the build chooses and enters under Own choices of story 2.

## Verification

"Examples" is the table Examples of the guidebook for story 2. "Dn" is a reading of the device in the same document.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-12, 13 | Every row of Examples | The listed entry and result | Automated test |
| REQ-08 | π e i, pressed 1, 2, 3, and 4 times, each with enter ; π e i ▶ π e i enter | `π` ; `2.718281828` ; `i` ; `π` ; `9.869604401` (D25) | Automated test |
| REQ-12 | √12 ; √50 ; √2000 ; √1000000 ; √(1/2) ; 1/√2 | `2√3` ; `5√2` ; `20√5` ; `1000` ; √2 over 2 twice (D20) | Automated test |
| REQ-12 | √997 ; √1000 ; √19602 ; √9771597 | `√997` ; `10√10` ; `99√2` ; `99√997` (D20c, D20d, D21) | Automated test |
| REQ-12 | √1001 ; √1009 ; √20000 ; √1996002 ; √999999 | `31.63858404` ; `31.76476035` ; `141.4213562` ; `1412.799349` ; `999.9995` (D20 to D20d) | Automated test |
| REQ-12 | √2 × √3 ; √2 + √2 ; 1 + √2 ; √2 + √3 ; (√2)² ; √2 × π | `√6` ; `2√2` ; `1+√2` ; `√3+√2` ; `2` ; `4.442882938` (D21) | Automated test |
| REQ-12 | π/2 + π/3 ; 1001π ; 9999999999π ; π/1000 ; 1001π/1000 ; π/1001 | 5π over 6 ; `1001π` ; `9999999999π` ; π over 1000 ; 1001π over 1000 ; `0.003138454` (D22, D22b) | Automated test |
| REQ-12 | π + 1 ; π² ; 1/π ; π × 0.5 ; 2e | `4.141592654` ; `9.869604401` ; `0.318309886` ; `1.570796327` ; `5.436563657` (D22, D25) | Automated test |
| REQ-12 | ³√16 ; ³√2 ; √8. ; √2 + 0.5 | `2.5198421` ; `1.25992105` ; `2.828427125` ; `1.914213562` (D23) | Automated test |
| REQ-12 | n/d 5 EE 3 ▼ 2 EE 4 enter ; 1 EE 0 + n/d 1 ▼ 2 enter | 1 over 4 ; 3 over 2 (D17) | Automated test |
| REQ-12 | √8 enter, then 2nd [answer] x² enter ; 2π▸f◂▸d ; √8 ▶ f◂▸d | `8` (D24) ; `2π` (D24) ; `2√2` (D24b) | Automated test |
| REQ-13 | √8 enter, then ◂▸≈, ◂▸≈, enter | `2√2◂▸` with `2.828427125` in the next line ; `2.828427125◂▸` with `2√2` ; `2.828427125◂▸` with the decimal number (D18) | Automated test |
| REQ-13 | 1/4, 5, and 1.5, each enter, then ◂▸≈ | `0.25` ; `5` ; 3 over 2 (D18) | Automated test |
| REQ-13 | √8 enter ◂▸≈, then × 1 enter, then ▲ | `2.828427125` ; the ◂▸ line is marked in the history (D19) | Automated test |
| REQ-10 | √8 ◂▸≈ enter ; √8 2nd [f◂▸d] enter, both typed in the root | Syntax (D19, D24) | Automated test |
| REQ-12 | Every case of story 1 | Unchanged | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |
| High risk | The rows of Examples in the app, by mouse, beside the device | The same entry and result as on the device | Once in the app, by a person |

Verify: The user types π × 12 x² enter, sees `144π`, presses ◂▸≈, and sees `452.3893421`.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Keys of story 2, Exact results, Toggle, Examples of the guidebook for story 2, Readings of the device
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-calculate-in-mathprint-on-a-ti-30x-plus.md

## Notes

- Risk: high, because the exact values change the evaluation of story 1 and every later story uses them.
- Decision: 2026-12-29, Story 2 is split in three; the variables are story 10, the MODE menu and Classic story 11.
- Decision: 2026-12-29, E does not make a number decimal (p. 18, D17); story 2 changes the own choice of story 1.
- Decision: 2026-12-29, the readings D17 to D25 of the device are entered in ti30x-behaviour.md.
- Decision: 2026-12-29, until story 5, π e i types i, and i alone gives `i` (D25); any other entry with i shows Syntax.
