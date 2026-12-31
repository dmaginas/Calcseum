---
id: 4
type: story
title: "Users make function tables on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-15, REQ-18]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [17, 20]
refined: true
hitl: false
risk: medium
---

# Users make function tables on a TI-30X Plus

## Description

The user defines f(x) and g(x), reads their values in a table or in an entry, and stores the equation of a regression into them.

## Requirements

- **REQ-18 — Menu:** WHEN the user presses table, the TI-30X Plus shall show the menu FUNCTION TABLE.
- **REQ-18 — Define:** WHEN the user leaves the page of f(x) or g(x), the TI-30X Plus shall keep its text as this function.
- **REQ-18 — Setup:** WHEN the user goes on from g(x), the TI-30X Plus shall show TABLE SETUP with its last settings.
- **REQ-18 — Auto:** WHEN the user calculates with Auto, the TI-30X Plus shall show the values for Start and the following steps.
- **REQ-18 — Move on:** WHEN the user moves beyond the visible rows with Auto, the TI-30X Plus shall show the next x in that direction.
- **REQ-18 — Ask-x:** WHEN the user types an x with `x = ?`, the TI-30X Plus shall show the values of the functions for it.
- **REQ-18 — Columns:** The table shall have one column for each function that has a text.
- **REQ-18 — Form:** WHEN the user presses ◂▸≈ on a value of the table, the TI-30X Plus shall change its form.
- **REQ-18 — Value in an entry:** WHEN the user evaluates f( or g(, the TI-30X Plus shall give the value of the function at its argument.
- **REQ-18 — Kept x:** WHEN a function is evaluated, the TI-30X Plus shall keep the variable x.
- **REQ-15 — RegEQ→:** WHEN a regression was calculated with RegEQ→ on a function, the TI-30X Plus shall store its equation into this function.
- **REQ-15 — Failed regression:** IF a regression fails, THEN the TI-30X Plus shall keep the functions.
- **REQ-18 — Back:** WHEN the user presses clear on a highlighted cell, the TI-30X Plus shall show TABLE SETUP.
- **REQ-18 — Leave:** WHEN the user presses 2nd [quit], the TI-30X Plus shall show the home screen with its waiting entry.
- **REQ-18 — Reset:** WHEN the user resets the calculator, the TI-30X Plus shall clear both functions and the settings of the table.
- **REQ-18 — No function:** IF a function without a text is evaluated, THEN the TI-30X Plus shall show Invalid function.
- **REQ-18 — Circle:** IF functions refer to each other in a circle, THEN the TI-30X Plus shall show Memory limit reached.
- **REQ-18 — Wrong text:** IF a function or a field has a wrong syntax at CALC, THEN the TI-30X Plus shall show Syntax.
- **REQ-18 — No value:** IF a function has no value at an x, THEN the table shall show Error in this cell.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the screens of the earlier stories, except that table now works and RegEQ→ stores.
- Not in this story: the stored operation (21); constants and conversions (22); the evaluation of expressions (23); complex functions and other number bases (5); the functions kept after the app is closed (6); the true look (7).

## Verification

"Examples" is the table Examples of the guidebook for story 4. "Own" is the section Own choices of story 4. "Measures" is the section Measures of the function table. Default settings and no functions apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-18 | Every row of Examples | The listed screens (p. 40, 50 to 52) | Automated test |
| REQ-18 | f(x) = x², Start 0, Step −1 | x 0, −1, −2 ; 0, 1, 4 (p. 50) | Automated test |
| REQ-18 | f(x) = x(36−x) from 15 by 3: ▲ ; ▼ ▼ ▼ | 12 with 288 above 15 ; 24 with 288 as the last row (Own) | Automated test |
| REQ-18 | `x = ?`: a fourth x after three ; delete ; an x of 1÷0 | It replaces the third ; an empty row ; Division by 0 (p. 50, Own) | Automated test |
| REQ-18 | Only g(x) has a text | Its values stand in the second column under g(x) (Own) | Automated test |
| REQ-18 | f(x) = 1÷x, Start 0 | Error at 0, 1 at 1, 0.5 at 2 (Own) | Automated test |
| REQ-18 | f(x) = √x at 8: ▶, then ◂▸≈ | f(x)=2√2, then its decimal (p. 49, Own) | Automated test |
| REQ-18 | 5→x, f(x) = x²: f(3), then x | 9 ; 5 (Own) | Automated test |
| REQ-18 | f(x) = g(x)+1, g(x) = 2x: f(3) ; f(f(1)) | 7 ; 7 (Own) | Automated test |
| REQ-18 | f( in a cell, a formula of a list, a field of OPS, and Start | The value of the function (Own) | Automated test |
| REQ-18 | f(2) without functions ; CALC without functions | Invalid function (p. 64) | Automated test |
| REQ-18 | f(x) = g(x), g(x) = f(x) ; f(x) = f(x) | Memory limit reached, in an entry and at CALC (p. 64) | Automated test |
| REQ-18 | f(x) = 2+ ; f(x) = x→y ; an empty Step ; Step 0 | Syntax ; Syntax ; Syntax ; Step size must not be 0. (Own) | Automated test |
| REQ-18 | f(1,2) ; several errors at once | Argument ; the first one of the order (Own) | Automated test |
| REQ-15 | Each of the nine regressions with RegEQ→ g(x) | g( gives the same as y′( to 10 digits ; its text as Own says | Automated test |
| REQ-15 | A regression that fails, with RegEQ→ f(x) ; one with NO | f(x) of before (Own) | Automated test |
| REQ-18 | CLASSIC: the example of p. 50 | The same table, the function in one line (Own) | Automated test |
| REQ-18 | Leave each page and table with clear and 2nd [quit] | As the section and Own say ; the entry waits | Automated test |
| REQ-18 | 2nd [reset] 2, then table 1 | f(x)= empty, Start 0, Step 1, Auto (Own) | Automated test |
| REQ-18 | A table, then ans, the history, the lists, and StatVars | All as before (Own) | Automated test |
| REQ-18 | The pages and the table | As Measures says, in our own font | Automated test |
| REQ-18 | Every case of the earlier stories | Same screens, except where table is pressed | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user types x(36−x) as f(x), sets Start 15 and Step 3, and sees 315, 324, and 315. ExpReg of page 40 stored into f(x) shows the printed table.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Function table, Examples of the guidebook for story 4, Own choices of story 4
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-calculate-regressions-on-a-ti-30x-plus.md
- pattern — _bmad-output/epic-ti30x-plus/tickets/story-users-sort-fill-and-sum-lists-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because a function is evaluated inside every other entry, and because two functions can refer to each other.
- Decision: 2026-12-30, the owner takes no readings; the open points are own choices.
- Decision: 2026-12-31, the owner split the stored operation (21) and the constants and conversions (22) off from this story.
- Decision: 2026-12-31, the owner approved this ticket and the own choices of story 4.
