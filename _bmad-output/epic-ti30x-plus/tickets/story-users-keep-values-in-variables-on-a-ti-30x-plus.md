---
id: 10
type: story
title: "Users keep values in variables on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-08, REQ-10, REQ-14]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [2]
refined: true
hitl: false
risk: medium
---

# Users keep values in variables on a TI-30X Plus

## Description

sto→ stores a value into one of the eight variables x, y, z, t, a, b, c, d; the multi-tap x key types them, RECALL VAR pastes their values, and CLEAR VAR sets them to 0. The stories 3, 4, and 9 use these variables.

## Requirements

- **REQ-08 — Multi-tap (x):** WHEN the user presses the x key one to nine times, the TI-30X Plus shall type x, y, z, t, a, b, c, d, and x again.
- **REQ-08 — End of the multi-tap:** WHEN the user presses ▶ during a multi-tap of x, the TI-30X Plus shall end it and keep the typed variable.
- **REQ-08 — New entry:** WHEN the user presses the x key right after a result, the TI-30X Plus shall start a new entry without `ans`.
- **REQ-14 — Store:** WHEN the user presses enter on an entry ending with →v, the TI-30X Plus shall store the value into v.
- **REQ-14 — Store result:** WHEN the TI-30X Plus stores a value, it shall show the value as the result of the line.
- **REQ-14 — Store ans:** WHEN the user presses sto→ on an empty line, the TI-30X Plus shall put `ans` before →.
- **REQ-14 — Exact value:** WHEN the stored value is exact, the TI-30X Plus shall keep it exact in the variable.
- **REQ-14 — Use:** WHEN an entry holds a variable, the TI-30X Plus shall use its value when it evaluates the entry.
- **REQ-14 — Recall menu:** WHEN the user presses 2nd [recall], the TI-30X Plus shall show the menu RECALL VAR with the eight variables and their values.
- **REQ-14 — Recall paste:** WHEN the user chooses a variable in RECALL VAR, the TI-30X Plus shall paste its value in the shown form into the entry.
- **REQ-14 — Clear var:** WHEN the user chooses 1:Yes in CLEAR VAR, the TI-30X Plus shall set all eight variables to 0.
- **REQ-14 — Menus leave:** WHEN the user leaves RECALL VAR or CLEAR VAR, the TI-30X Plus shall show the home screen with the entry as it was.
- **REQ-14 — Reset:** WHEN the user resets the calculator, the TI-30X Plus shall set all eight variables to 0.
- **REQ-10 — Wrong place of →:** IF → is not followed by exactly one variable at the end of the entry, THEN the TI-30X Plus shall show Syntax after enter.
- **REQ-10 — → in a template:** IF the cursor stands in a field of a template, THEN the TI-30X Plus shall ignore sto→.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the cases of the stories 1 and 2.
- Not in this story: the MODE menu and ENG (story 11); iPart, fPart, and rand (story 9); the variables that statistics, the table, and the expression evaluator write (stories 3 and 4); keeping the variables after a restart of the app (story 6).
- What no reading shows, for example 2x, the marks ↑ and ↓ while RECALL VAR scrolls, or a stored value that is too long for its menu line, the build chooses and enters under Own choices of story 10.

## Verification

"Examples" is the table Examples of the guidebook for story 10. "Dn" is a reading of the device in the same document.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-14 | Every row of Examples | The listed entry, result, and menu | Automated test |
| REQ-08 | x pressed 1 to 9 times, each with enter ; 5 sto→ x enter, 2 enter, x enter ; x ▶ x x enter | x, y, z, t, a, b, c, d, x ; `x` gives 5 ; `xy` gives 0 (D27) | Automated test |
| REQ-14 | √8 ▶ sto→ x enter, recall, enter enter ; 1/3 ▶ sto→ y, recall ▼ ; π sto→ z, recall ▼ ▼ | `√8→x` with `2√2`, `1:x=2√2`, pastes and gives `2√2` ; `2:y=1/3`, gives 1/3 ; `3↓z=π`, gives `π` (D28) | Automated test |
| REQ-14 | 2 ÷ 3 sto→ x ; 1 EE 50 sto→ y ; recall, ▼ seven times, clear ; recall 8 | `1:x=0.666666667`, `2:y=1E50` ; `8:d=0` chosen ; the home screen as it was ; d pasted at once (D29) | Automated test |
| REQ-14, 10 | after reset sto→ x enter ; 2 sto→ enter ; 2 sto→ x + 1 ; ( 2 sto→ x ) ; 2 sto→ x sto→ y | `ans→x` with `0` ; Syntax four times (D30) | Automated test |
| REQ-10 | n/d 2 sto→ x ▼ 3 enter | 2x over 3 gives `0`, x stays 0 (D30b) | Automated test |
| REQ-14 | 5 sto→ x enter, 7 +, clear var 1, recall ; ans | `7+` still in the entry, `1:x=0` ; `ans` is 5 ; 2:No leaves the home screen as it was (D31) | Automated test |
| REQ-14 | 2 sto→ x enter, recall quit ; recall ◀ ▶ ; x x² enter ; x enter ◂▸≈ | the home screen with `2→x` and an empty entry ; nothing ; `4` ; `2◂▸` with `2` (D32) | Automated test |
| REQ-14 | 5 sto→ x enter, 2nd [reset] 2, recall | `1:x=0` (p. 11) | Automated test |
| REQ-14 | Every case of the stories 1 and 2 | Unchanged | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user types 15 sto→ x enter, then 2nd [recall] enter x² enter, and sees `15²` with `225`.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Keys of story 10, Variables, Examples of the guidebook for story 10, Readings of the device
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-get-exact-results-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because the stories 3, 4, and 9 use the variables, but the change does not alter how values are calculated.
- Decision: 2026-12-29, the readings D27 to D32 of the device are entered in ti30x-behaviour.md; the owner ended the readings there.
- Decision: 2026-12-29, the owner approved the criteria.
