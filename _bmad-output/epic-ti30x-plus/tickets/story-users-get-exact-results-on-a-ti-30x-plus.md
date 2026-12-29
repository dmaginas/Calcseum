---
id: 2
type: story
title: "Users get exact results on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-08, REQ-12, REQ-13]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [1]
refined: false
hitl: false
risk: high
---

# Users get exact results on a TI-30X Plus

## Description

Square roots and multiples of π come out exactly, as `2√2` or `144π`, and the toggle key ◂▸≈ shows a result in its other form. This builds the exact values that the stories 9, 10, and 11 use.

## Requirements

- **REQ-08 — Multi-tap (π e):** WHEN the user presses π e i once or twice, the TI-30X Plus shall type π or e as the section Keys of story 2 states.
- **REQ-08 — End of the multi-tap:** WHEN the user presses ▶ during a multi-tap, the TI-30X Plus shall end it and keep the typed constant.
- **REQ-12 — Exact roots:** WHEN a result is a square root, the TI-30X Plus shall show it simplified as the section Exact results describes.
- **REQ-12 — Exact π:** WHEN a result is a multiple of π, the TI-30X Plus shall show it as the section Exact results describes.
- **REQ-12 — Decimal fallback:** IF a result has no exact form of the section Exact results, THEN the TI-30X Plus shall show it as a decimal number.
- **REQ-13 — Toggle:** WHEN the user presses ◂▸≈ on an empty line, the TI-30X Plus shall show the last result in its other form, as Toggle states.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the results of story 1, except where a reading of story 2 changes an own choice of story 1.
- Not in this story: i and complex numbers (story 5); variables and sto→ (story 10); the MODE menu, FIX, SCI, ENG, and Classic (story 11); sin, tan⁻¹, abs, and the other functions (story 9).

## Verification

"Examples" is the table Examples of the guidebook for story 2. "Dn" is a reading of the device in the same document.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-12, 13 | Every row of Examples | The listed entry and result | Automated test |
| REQ-08 | π e i ; π e i π e i ; π e i ▶ π e i | `π` ; `e` ; `ππ`, as D25 states | Automated test |
| REQ-12 | The roots of D20 to D20d and D23 | The forms of D20 and D23 | Automated test |
| REQ-12 | The sums and products of D21, D22, and D22b | The exact or decimal forms of D21 and D22 | Automated test |
| REQ-12 | n/d 5 EE 3 ▼ 2 EE 4 enter ; 1 EE 0 + n/d 1 ▼ 2 enter | 1 over 4 ; 3 over 2 (D17) | Automated test |
| REQ-12 | 2nd [√] 8 enter, 2nd [answer] x² enter | The result of D24 | Automated test |
| REQ-13 | ◂▸≈ twice, ◂▸≈ in an entry, on a whole and on a decimal result | The screens of D18 and D19 | Automated test |
| REQ-12 | Every case of story 1 | Unchanged, apart from the rows that a reading of story 2 changes | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |
| High risk | The rows of Examples in the app, by mouse, beside the device | The same entry and result as on the device | Once in the app, by a person |

Verify: The user types π × 12 x² enter, sees `144π`, presses ◂▸≈, and sees `452.3893421`.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Keys of story 2, Exact results, Toggle, Examples of the guidebook for story 2
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-calculate-in-mathprint-on-a-ti-30x-plus.md

## Notes

- Risk: high, because the exact values change the evaluation of story 1 and every later story uses them.
- Decision: 2026-12-29, Story 2 is split in three; the variables are story 10, the MODE menu and Classic story 11.
- Decision: 2026-12-29, E does not make a number decimal (p. 18, D17); story 2 changes the own choice of story 1.
- Unknown: the readings D24b and D25 are open. The story stays unrefined until they are entered in ti30x-behaviour.md.
