---
id: 3
type: story
title: "Users keep data in lists on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-08, REQ-10, REQ-16]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [12, 15]
refined: true
hitl: false
risk: medium
---

# Users keep data in lists on a TI-30X Plus

## Description

The key data opens the data editor with the three lists L1, L2, and L3. The user types values, changes and deletes them, stores them into variables, and clears the lists. Statistics, regressions, list formulas, and distributions build on these lists in the stories 16 to 19.

## Requirements

- **REQ-16 — Editor:** WHEN the user presses data on the home screen, the TI-30X Plus shall show the data editor with L1(1) highlighted.
- **REQ-16 — Take over:** WHEN the user presses ▼ or enter after typing a value, the TI-30X Plus shall put it into the highlighted cell.
- **REQ-16 — Next cell:** WHEN a value was taken over with ▼ or enter, the TI-30X Plus shall highlight the cell below.
- **REQ-16 — Move:** WHEN the user presses an arrow key without typing, the TI-30X Plus shall highlight the next cell in its direction.
- **REQ-16 — Ends:** WHEN the user presses 2nd ▲ or 2nd ▼, the TI-30X Plus shall highlight the start or the end of the list.
- **REQ-16 — Length:** The TI-30X Plus shall keep at most 50 elements in each list.
- **REQ-16 — Exact values:** WHEN a value is a fraction, a root, or a multiple of π, the TI-30X Plus shall keep it exact in its cell.
- **REQ-16 — Shown value:** The TI-30X Plus shall show the value of a cell in at most seven characters besides the point.
- **REQ-16 — Modes:** WHILE FIX, SCI, or ENG is set, the TI-30X Plus shall show the cells in this form.
- **REQ-16 — Store:** WHEN the entry of a cell ends with → and a variable, the TI-30X Plus shall store the value into this variable.
- **REQ-16 — Toggle:** WHEN the user presses ◂▸≈ on a highlighted cell, the TI-30X Plus shall switch it between exact and decimal.
- **REQ-16 — Delete:** WHEN the user presses delete on a highlighted element, the TI-30X Plus shall remove it from its list.
- **REQ-16 — Leave:** WHEN the user presses 2nd [quit] in the data editor, the TI-30X Plus shall show the home screen.
- **REQ-16 — Kept lists:** WHEN the user opens the data editor again, the TI-30X Plus shall show the lists of before.
- **REQ-16 — Reset:** WHEN the user resets the calculator, the TI-30X Plus shall clear all three lists.
- **REQ-08 — Menu:** WHEN the user presses data in the data editor, the TI-30X Plus shall show the menu CLR, FORMULA, OPS.
- **REQ-08 — Clear:** WHEN the user takes an item of CLR, the TI-30X Plus shall clear the list that it names, or all lists.
- **REQ-10 — Error:** IF the entry of a cell cannot be evaluated, THEN the TI-30X Plus shall show the message of the section Errors.
- **REQ-10 — List kept:** IF the entry of a cell cannot be evaluated, THEN the TI-30X Plus shall leave the list as it was.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the screens of the stories 1, 2, and 9 to 15 except for the place of GRAD in the status line.
- Not in this story: statistics (16); regressions (17); list formulas and OPS (18); distributions (19); the kept lists after the app is closed (6).

## Verification

"Examples" is the table Examples of the guidebook for story 3. "Own" is the section Own choices of story 3. "Measures" is the section Measures of the data editor. Default settings and empty lists apply unless a row names others. The screens stand in the text form of Own.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-16, 08 | Every row of Examples | The listed lists, edit line, and menu | Automated test |
| REQ-16 | data on empty lists | `›-------\|-------\|-------`, edit line `L1(1)=` (p. 41, 45) | Automated test |
| REQ-16 | L1 = 1, 2, 3: data ▼ ; data 2nd ▼ ; then 2nd ▲ | `L1(2)=2` ; `L1(4)=` ; `L1(1)=1` (p. 46, Own) | Automated test |
| REQ-16 | ▲ on L1(1), ◀ in L1, ▶ in L3, ▼ on the dashes | Nothing changes (Own) | Automated test |
| REQ-16 | L1 = 3: data enter clear 7 enter ; data enter clear clear | Element 7 ; element 3 stays (p. 46, Own) | Automated test |
| REQ-16 | L1 = 2 ÷ 3: data enter enter, then ▲ sto→ | Nothing is lost: the cell keeps 13 digits ; sto→ does nothing (Own) | Automated test |
| REQ-16 | L1 = 1, 2, 3: data ▼ delete ; delete on the dashes | 1, 3 ; nothing (p. 46, Own) | Automated test |
| REQ-16 | 50 values, then enter on L1(50) | `L1(50)=` with its value stays highlighted ; no element 51 (p. 45, Own) | Automated test |
| REQ-16 | 2nd √ 8 ) ; 2 π ; 5 π n/d 6 ; 1.5 2nd [f◂▸d] | `2√2` ; `2π` ; `5π⁄6` ; `3⁄2` (p. 46, Own) | Automated test |
| REQ-16 | 123 n/d 1000 | `123⁄10▸` in the cell, `123⁄1000` in the edit line (Own) | Automated test |
| REQ-16 | 2 ÷ 3 ; its negative ; 1 ÷ 3000 ; 12345678 ; 12000000 | `0.666667` ; `-0.66667` ; `3.333E-4` ; `1.2346E7` ; `1.2E7` (Own) | Automated test |
| REQ-16 | 0.0048542 ; 0.0709950 ; 0.0000423037 | `0.004854` ; `0.070995` ; `4.230E-5` (p. 41) | Automated test |
| REQ-16 | 2 ÷ 3 and 5 in FIX 2 ; SCI ; ENG | `0.67`, `5.00` ; `6.667E-1`, `5E0` ; `666.7E-3`, `5E0` (Own) | Automated test |
| REQ-16 | 3 sto→ x enter ; data enter sto→ y enter, then 2nd [recall] | Cell 3 ; `1:x=3`, `2:y=3` (p. 12, 46) | Automated test |
| REQ-16 | L1 = 1 n/d 4: data ◂▸≈, and again | `0.25` ; `1⁄4` (p. 8, 46) | Automated test |
| REQ-16 | 1.5 with ▸DMS ; 12 with ▸Pfactor | `1.5` ; `12` (p. 10) | Automated test |
| REQ-16 | + 1 in a cell after 5 enter at home ; then ans at home | `ans+1` gives 6 ; ans is still 5 (Own) | Automated test |
| REQ-16 | 2nd [recall], math, 2nd [random], and the multi-tap x in the edit line | Each types into the edit line (Own) | Automated test |
| REQ-16 | 2nd [quit] while typing, then data | The list is as before, without the entry (Own) | Automated test |
| REQ-16 | 2nd [reset] 2, clear, data ; 2nd [clear var] 1 | Empty lists ; the lists stay (p. 11, Own) | Automated test |
| REQ-16 | mode in the editor, FIX 2, clear, data | The home screen, then the cells with 2 decimals (Own) | Automated test |
| REQ-08 | data data 1 ; 2 ; 3 with three filled lists | The named list alone is empty (p. 46) | Automated test |
| REQ-08 | Menu: clear ; 2nd [quit] ; FORMULA 1 ; OPS 1 to 4 ; FORMULA 5 | Back to the editor ; home ; nothing ; nothing ; back to the editor (Own) | Automated test |
| REQ-10 | 1 ÷ 0 enter ; clear ; 2nd [quit] | Division by 0 ; `L1(1)=1/0` with the cursor at its end ; home (p. 62, Own) | Automated test |
| REQ-10 | 2 + enter ; i enter | Syntax ; Syntax (Own) | Automated test |
| REQ-16 | Drawing: lines, rows, dashes, highlighted value, edit line | As Measures says, in our own font | Automated test |
| REQ-16 | Status line of the view with GRAD, FIX, SCI, 2ND, and the marks L1 to L3 | No sign covers another one | Automated test |
| REQ-08 | Every case of the stories 1, 2, and 9 to 15 | Same screens, except that the case of the keys of later stories loses data | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user presses data, types 45 ▼ 55 ▼ ▶ 30 ▼ 25 ▼, sees both lists beside each other, leaves with 2nd [quit], and finds the lists again with data.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Keys of story 3, Data editor, Examples of the guidebook for story 3, Own choices of story 3
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-calculate-probabilities-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because the menus and errors, which always went back to the home screen, now also go back to the editor; the cases of the earlier stories check it.
- Assumption: The key data after Clear ALL on page 47 of the guidebook is a misprint; the behaviour document says why.
- Decision: 2026-12-30, the owner split the old story 3 in five; this one keeps the data editor.
- Decision: 2026-12-30, the owner takes no readings; the open points are own choices.
