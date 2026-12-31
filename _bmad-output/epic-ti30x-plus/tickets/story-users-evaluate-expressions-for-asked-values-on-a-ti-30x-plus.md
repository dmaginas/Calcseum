---
id: 23
type: story
title: "Users evaluate expressions for asked values on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-33]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [10]
refined: true
hitl: false
risk: low
---

# Users evaluate expressions for asked values on a TI-30X Plus

## Description

The user types an expression with variables once, then evaluates it again and again: the TI-30X Plus asks for the value of each variable, stores it, and shows the result.

## Requirements

- **REQ-33 — Page:** WHEN the user presses 2nd [expr-eval], the TI-30X Plus shall show the page `Expr=`.
- **REQ-33 — Empty page:** WHILE the page `Expr=` is empty, the TI-30X Plus shall show the hint `Enter Expression`.
- **REQ-33 — Entry taken:** WHEN the home screen holds an entry, 2nd [expr-eval] shall put this entry into `Expr=`.
- **REQ-33 — History taken:** WHEN the history is marked, 2nd [expr-eval] shall put the marked entry or result into `Expr=`.
- **REQ-33 — Expression kept:** WHEN the entry and the history give nothing, 2nd [expr-eval] shall show the expression of the last time.
- **REQ-33 — Ask:** WHEN the user presses enter on `Expr=`, the TI-30X Plus shall ask for each variable of the expression once.
- **REQ-33 — Stored value offered:** WHEN the TI-30X Plus asks for a variable, it shall show the stored value of this variable.
- **REQ-33 — Store:** WHEN the user confirms a value with enter, the TI-30X Plus shall store it in its variable.
- **REQ-33 — Result:** WHEN the last value is confirmed, the TI-30X Plus shall show the expression and its result on the home screen.
- **REQ-33 — Without variables:** WHEN the expression has no variable, enter on `Expr=` shall show its result at once.
- **REQ-33 — Error in a value:** IF a value cannot be evaluated, THEN the TI-30X Plus shall show its error.
- **REQ-33 — Leave:** WHEN the user presses 2nd [quit] on the page or on a question, the TI-30X Plus shall show the home screen as it was.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the screens of the earlier stories.
- Not in this story: complex numbers, also the second half of the example of p. 55 with `√45 i` (5); the kept state (6); the true look (7).

## Verification

"Examples" is the table Examples of the guidebook for story 23. "Own" is the section Own choices of story 23. "Measures" is the section Measures of the expression evaluation. Default settings, an empty history, and all variables 0 apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-33 | Every row of Examples | The listed screens (p. 54, 55) | Automated test |
| REQ-33 | After the example: 2nd [recall] | `1:x=1/4` and `3↓z=3√3` (p. 54, D28) | Automated test |
| REQ-33 | 3x+1 typed, then 2nd [expr-eval] | `Expr=3x+1` ; the home line empty after enter (p. 54, Own) | Automated test |
| REQ-33 | 5 enter, ▲ ▲, then 2nd [expr-eval] ; ▲, then 2nd [expr-eval] | `Expr=5` each time (p. 54) | Automated test |
| REQ-33 | `Expr=y+x+y` with x = 2, y = 3, enter enter enter | Questions x, then y, each once ; 8 (Own) | Automated test |
| REQ-33 | `Expr=x` with x = 7: enter enter | `x=7` ; result 7, x stays 7 (Own) | Automated test |
| REQ-33 | `Expr=2+3` enter | 2+3 with 5 on the home screen (Own) | Automated test |
| REQ-33 | `Expr=x+1`, value 1÷0 ; value y+1 with y = 2 | Division by 0, then clear: the question again ; x = 3 (Own) | Automated test |
| REQ-33 | `Expr=x+y`, x = 5 confirmed, then 2nd [quit] on y | x = 5 stored, home screen as it was (Own) | Automated test |
| REQ-33 | `Expr=x÷0` with x = 1 | Division by 0 after the last value ; clear: `x/0` on the home line (Own) | Automated test |
| REQ-33 | A value with i ; `Expr=x+i` | Syntax ; Syntax, until story 5 (Own) | Automated test |
| REQ-33 | ▲ on the question of y ; ▲ on the question of x | The question of x ; the page `Expr=` (Own) | Automated test |
| REQ-33 | clear on the page ; clear on a question | Empty page with its hint ; empty value (p. 54) | Automated test |
| REQ-33 | `Expr=x→y` ; `Expr=x in▸cm` with x = 1 | Syntax ; 2.54 (Own) | Automated test |
| REQ-33 | The result, then ▲ ; then enter | The result marked ; the result pasted (Own) | Automated test |
| REQ-33 | CLASSIC: the example of p. 54 | `2x+z` with the result in one line (Own) | Automated test |
| REQ-33 | 2nd [expr-eval] in the data editor, the table, a menu, and the page `op=` | Nothing happens (Own) | Automated test |
| REQ-33 | 2nd [reset] 2 after the example, then 2nd [expr-eval] | The empty page with its hint (Own) | Automated test |
| REQ-33 | The page, a question, and the hint | As Measures says, in our own font | Automated test |
| REQ-33 | Every case of the earlier stories | Same screens | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user presses 2nd [expr-eval] clear 2 x + x x x enter clear n/d 1 ▼ 4 enter clear 2nd [√] 27 enter and sees `2x+z` with 1+6√3 over 2.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Expression evaluation, Examples of the guidebook for story 23, Own choices of story 23
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-take-constants-and-convert-units-on-a-ti-30x-plus.md

## Notes

- Risk: low, because the page only feeds the entry and the variables, which earlier stories already have.
- Added on 2026-12-31: the guidebook describes it on page 54, and no story had it.
- Decision: 2026-12-31, story 23 tests the first half of the example of p. 54 and 55; story 5 adds its second half, with `√45 i` and the complex result, to its cases.
- Decision: 2026-12-31, the owner approved this ticket and the own choices of story 23.
