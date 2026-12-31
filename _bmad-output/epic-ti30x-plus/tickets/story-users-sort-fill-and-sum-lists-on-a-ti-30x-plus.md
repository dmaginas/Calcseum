---
id: 20
type: story
title: "Users sort, fill, and sum lists on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-16]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [18]
refined: true
hitl: false
risk: medium
---

# Users sort, fill, and sum lists on a TI-30X Plus

## Description

The user sorts a list, fills it with a sequence, or sums it into a variable, all from the menu OPS of the data editor.

## Requirements

- **REQ-16 — Open a page:** WHEN the user takes an item of OPS, the TI-30X Plus shall show the setup page of this item.
- **REQ-16 — Sort up:** WHEN the user presses enter on SORT of 1:Sort Sm-Lg, the TI-30X Plus shall order the list from small to large.
- **REQ-16 — Sort down:** WHEN the user presses enter on SORT of 2:Sort Lg-Sm, the TI-30X Plus shall order the list from large to small.
- **REQ-16 — Exact elements:** WHEN a list is sorted, the TI-30X Plus shall keep the exact form of each element.
- **REQ-16 — Fill:** WHEN the user presses enter on SEQUENCE FILL, the TI-30X Plus shall replace the list by the values of EXPR.
- **REQ-16 — First element:** WHEN a list was sorted or filled, the TI-30X Plus shall highlight its first element.
- **REQ-16 — Variable x:** WHEN a sequence was calculated, the TI-30X Plus shall keep the stored value of x.
- **REQ-16 — Sum:** WHEN the user presses enter on CALC of SUM LIST, the TI-30X Plus shall show the exact sum of the list.
- **REQ-16 — Store the sum:** WHEN the user presses enter on DONE with a variable set, the TI-30X Plus shall store the sum into it.
- **REQ-16 — Follow:** WHEN a list was sorted or filled, the TI-30X Plus shall calculate every list again whose formula depends on it.
- **REQ-16 — Leave:** WHEN the user leaves a page of OPS with clear or 2nd [quit], the TI-30X Plus shall keep all lists.
- **REQ-16 — Length:** IF a sequence has no element or more than 50, THEN the TI-30X Plus shall show List Dimension 1≤dim(list)≤50.
- **REQ-16 — Empty sum:** IF the list of SUM LIST is empty, THEN the TI-30X Plus shall show List Dimension 1≤dim(list)≤50.
- **REQ-16 — Step 0:** IF STEP SIZE is 0, THEN the TI-30X Plus shall show Step size must not be 0.
- **REQ-16 — Protected list:** IF the list to sort or to fill has a formula, THEN the TI-30X Plus shall show Formula.
- **REQ-16 — Kept after an error:** IF a page of OPS gives an error, THEN the TI-30X Plus shall keep the list of before.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the screens of the stories 1 to 3 and 9 to 18, except that the items of OPS now open their pages.
- Not in this story: distributions (19); the kept lists after the app is closed (6).

## Verification

"Examples" is the table Examples of the guidebook for story 20. "Own" is the section Own choices of story 20. "Measures" is the section Measures of OPS. "OPS 1" stands for data ◀ 1 in the editor. Default settings and empty lists apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-16 | Every row of Examples | The listed screens | Automated test |
| REQ-16 | L1 = 3, 1, 2: OPS 1 enter enter ; OPS 2 enter enter | 1, 2, 3 ; 3, 2, 1 ; the element 1 is highlighted (p. 47, Own) | Automated test |
| REQ-16 | L1 = √2, 3⁄2, 1, 1.5: OPS 1 | 1, √2, 3⁄2, 1.5: exact forms and the order of equal values stay (Own) | Automated test |
| REQ-16 | An empty list and a list of one element: OPS 1 | No change, no message (Own) | Automated test |
| REQ-16 | L1 = 3, 1 with L2 = 2L1: OPS 1 on L1 | L2 is 2, 6 (p. 46, Own) | Automated test |
| REQ-16 | L2 with a formula: OPS 1 on L2 ; a sequence into L2 | Formula ; the list and the formula stay (Own) | Automated test |
| REQ-16 | Sequence x² from 5 to 1, step −2 | 25, 9, 1 (Own) | Automated test |
| REQ-16 | Sequence x from 0 to 1, step 1⁄4 ; from 0 to 1, step 0.4 | 0, 1⁄4, 1⁄2, 3⁄4, 1 ; 0, 0.4, 0.8 (Own) | Automated test |
| REQ-16 | Sequence x from 1 to 1, step 1 ; from 1 to 50, step 1 | 1 element ; 50 elements (p. 64, Own) | Automated test |
| REQ-16 | Sequence x from 1 to 51, step 1 ; from 2 to 1, step 1 | List Dimension 1≤dim(list)≤50 (p. 64) | Automated test |
| REQ-16 | STEP SIZE 0 | Step size must not be 0. (p. 65) | Automated test |
| REQ-16 | EXPR empty ; 1÷(x−2) from 1 to 3 | Syntax ; Division by 0 ; the list as before, clear shows the page with its texts (Own) | Automated test |
| REQ-16 | x = 7, then a sequence in x | x is still 7 (Own) | Automated test |
| REQ-16 | A sequence of rand from 1 to 2 | Two different numbers (Own) | Automated test |
| REQ-16 | A sequence of a sum of 1000 terms over 11 elements | Break (Own) | Automated test |
| REQ-16 | A sequence into a list of 4 elements that gives 2 | The list has 2 elements (Own) | Automated test |
| REQ-16 | Page 1 of SEQUENCE FILL: a digit on its last row ; ▲ on EXPR | Page 2 with the digit in EXPR ; page 1 (Own) | Automated test |
| REQ-16 | A field: ▶ and a digit ; clear ; clear | The digit before the text ; an empty field ; the editor (Own) | Automated test |
| REQ-16 | OPS 4 of an empty list | List Dimension 1≤dim(list)≤50 (p. 64) | Automated test |
| REQ-16 | OPS 4 of √2, √2 and of π, π⁄2 | 2√(2) ; the exact multiple of π in one line (Own) | Automated test |
| REQ-16 | OPS 4 with No, then DONE | No variable changes ; the cell of before is highlighted (Own) | Automated test |
| REQ-16 | OPS 4 of a list with a formula, stored into a | The sum of its values is in a (Own) | Automated test |
| REQ-16 | A sum, a sort, and a sequence, then ans and the history | Both as before (Own) | Automated test |
| REQ-16 | Each page of OPS: clear ; 2nd [quit] | The editor ; the home screen, all lists as before (Own) | Automated test |
| REQ-16 | A cell with an unfinished entry, then OPS 1 | The entry is dropped (Own) | Automated test |
| REQ-16 | The pages of OPS | As Measures says, in our own font | Automated test |
| REQ-16 | Every case of the stories 1 to 3 and 9 to 18 | Same screens, except that OPS now works | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user types 1⁄4, 2⁄4, 3⁄4, and 4⁄4 into L1, fills L3 with πx from 1 to 4, sees π, 2π, 3π, and 4π, sums L1, sees 5⁄2, and finds it in z.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections OPS, Examples of the guidebook for story 20, Own choices of story 20
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-fill-lists-by-formulas-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because the guidebook shows no page of the two sorts and no error of a sequence, and because a sort and a sequence replace a whole list at once.
- Decision: 2026-12-30, the owner takes no readings; the open points are own choices.
- Decision: 2026-12-31, the owner split this story off from story 18.
- Decision: 2026-12-31, the owner approved this ticket and the own choices of story 20.
