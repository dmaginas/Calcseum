---
id: 18
type: story
title: "Users fill lists by formulas on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-16]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [3]
refined: true
hitl: false
risk: medium
---

# Users fill lists by formulas on a TI-30X Plus

## Description

The user gives a list a formula of other lists. The calculator fills the list with it, calculates it again when those lists change, and protects it until the formula is cleared.

## Requirements

- **REQ-16 — Open a formula:** WHEN the user takes 1:Add/Edit Frmla, the TI-30X Plus shall open the formula of the highlighted column.
- **REQ-16 — Open with sto→:** WHEN the user presses sto→ on a highlighted cell, the TI-30X Plus shall open the formula of its column.
- **REQ-16 — Names:** WHEN the user presses data while typing a formula, the TI-30X Plus shall show the menu NAMES.
- **REQ-16 — Take a name:** WHEN the user takes an item of NAMES, the TI-30X Plus shall put this list into the formula.
- **REQ-16 — Calculate:** WHEN the user presses enter on a formula, the TI-30X Plus shall fill the list with one value for each row.
- **REQ-16 — Follow:** WHEN a list changes, the TI-30X Plus shall calculate every list again whose formula depends on it.
- **REQ-16 — Mark:** WHILE a list has a formula, the TI-30X Plus shall invert the name of its highlighted cell in the edit line.
- **REQ-16 — Store the last element:** WHEN a formula with → is calculated, the TI-30X Plus shall store its last element into the variable.
- **REQ-16 — Store an element:** WHEN the user adds → and a variable to an opened element, the TI-30X Plus shall store this element.
- **REQ-16 — Protect:** WHILE a list has a formula, the TI-30X Plus shall not let the user type, delete, or clear its elements.
- **REQ-16 — Clear a formula:** WHEN the user takes an item from 2 to 5 of FORMULA, the TI-30X Plus shall delete the formulas that it names.
- **REQ-16 — Values stay:** WHEN a formula is deleted, the TI-30X Plus shall keep the values of its list.
- **REQ-16 — Formula error:** IF a formula has no name of a list or leads back to its own list, THEN the TI-30X Plus shall show Formula.
- **REQ-16 — Different lengths:** IF the lists of an entered formula have different lengths, THEN the TI-30X Plus shall show Dimension mismatch.
- **REQ-16 — Kept after an error:** IF an entered formula gives an error, THEN the TI-30X Plus shall keep the formula and the list of before.
- **REQ-16 — No longer calculable:** IF a changed list makes a formula fail, THEN the TI-30X Plus shall empty its list until it can be calculated again.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the screens of the stories 1 to 3 and 9 to 17, except that FORMULA 1 and sto→ on a highlighted cell now open the formula.
- Not in this story: the menu OPS (20); distributions (19); the kept formulas after the app is closed (6).

## Verification

"Examples" is the table Examples of the guidebook for story 18. "Own" is the section Own choices of story 18. "Measures" is the section Measures of the list formulas. Default settings and empty lists apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-16 | Every row of Examples | The listed screens | Automated test |
| REQ-16 | L1 = 1, 2: L2 = 2L1 ; L3 = L1×L2 | 2, 4 ; 2, 8 (p. 47, Own) | Automated test |
| REQ-16 | then the element 2 of L1 becomes 5 ; delete on L1(1) | L2 2, 10 and L3 2, 50 ; L2 10 and L3 50 (p. 46, Own) | Automated test |
| REQ-16 | L1 = 1⁄4 with L2 = L1, then ◂▸≈ on L1(1) | L2 shows 0.25 (Own) | Automated test |
| REQ-16 | L1 = 4, 9: L2 = √(L1)→z | 2, 3 ; z is 3 (p. 46) | Automated test |
| REQ-16 | x = 2: L2 = x L1, then 5→x, then a new element of L1 | L2 keeps its values after 5→x ; then all with 5 (Own) | Automated test |
| REQ-16 | rand×L1 over 1, 1 | Two different numbers (Own) | Automated test |
| REQ-16 | L2 = 5 ; L2 = L2+1 ; L1 = L2 with L2 = L1 | Formula (p. 64, Own) | Automated test |
| REQ-16 | L3 = L1+L2 with 2 and 3 elements ; L2 = L1+ | Dimension mismatch ; Syntax (p. 63, 65) | Automated test |
| REQ-16 | L2 = 1÷L1 with L1 = 1, 0 ; clear | Division by 0 ; the typed formula, the list as before (Own) | Automated test |
| REQ-16 | L3 = L1+L2 of 1, 2 and 3, 4: a third element in L1 ; then one in L2 | L3 is empty, without a message ; L3 has 3 elements (Own) | Automated test |
| REQ-16 | L2 = 1÷L1 of 1, 2: L1(2) becomes 0 ; then 4 | L2 is empty ; 1, 0.25 (Own) | Automated test |
| REQ-16 | Add/Edit on a list with a formula ; clear enter | The formula with the cursor at its end ; no formula, the values stay (Own) | Automated test |
| REQ-16 | FORMULA 2, 3, 4 ; 5 | One formula is gone ; all are gone ; the values stay (p. 46, Own) | Automated test |
| REQ-16 | L2 with a formula: 7, delete, CLR 2 | Nothing changes (p. 46, Own) | Automated test |
| REQ-16 | L2 with a formula: enter, + 1, enter | The element stays (Own) | Automated test |
| REQ-16 | Clear ALL while L2 has a formula ; then 3 in L1(1) | All lists empty ; L2 is calculated again (Own) | Automated test |
| REQ-16 | A cell with an unfinished entry, then FORMULA 1 | The entry is dropped (Own) | Automated test |
| REQ-16 | sto→ on a highlighted cell | The formula of its column (p. 46) | Automated test |
| REQ-16 | NAMES: 3 ; clear | L3 in the formula ; the formula as before (p. 46, Own) | Automated test |
| REQ-16 | While typing a formula: ▲, ▼ ; 2nd [quit] | Nothing changes ; home screen, the formula is as before (Own) | Automated test |
| REQ-16 | L1 of 50 elements: L2 = L1² | 50 elements, L2(50) highlightable (p. 45) | Automated test |
| REQ-16 | A formula with a sum of 1000 terms over 11 elements | Break (Own) | Automated test |
| REQ-16 | 1-VAR STATS of a list with a formula | The statistics of its values (p. 35) | Automated test |
| REQ-16 | 2nd [reset] 2, then L1 = 1 | L2 stays empty | Automated test |
| REQ-16 | The inverted column, the lock, and the inverted name | As Measures says, in our own font | Automated test |
| REQ-16 | Every case of the stories 1 to 3 and 9 to 17 | Same screens, except the changes named under Boundaries | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user types 8, −1, and 4 into L1, gives L2 the formula 9/5*L1+32, sees 46.4, 30.2, and 39.2, adds 21 to L1, and sees 69.8 in L2.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections List formulas, Examples of the guidebook for story 18, Own choices of story 18
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-keep-data-in-lists-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because the lists feed the statistics, and the guidebook does not say what happens when a formula can no longer be calculated.
- Decision: 2026-12-30, the owner takes no readings; the open points are own choices.
- Decision: 2026-12-31, the owner split the menu OPS off into story 20.
