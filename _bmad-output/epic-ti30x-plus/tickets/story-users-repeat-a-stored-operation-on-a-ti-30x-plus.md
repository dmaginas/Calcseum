---
id: 21
type: story
title: "Users repeat a stored operation on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-19]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [10]
refined: true
hitl: false
risk: low
---

# Users repeat a stored operation on a TI-30X Plus

## Description

The user stores an operation such as `*2+3` and applies it with 2nd [op] to an entry or, again and again, to the last result, while the calculator counts.

## Requirements

- **REQ-19 — Page:** WHEN the user presses 2nd [set op] on the home screen, the TI-30X Plus shall show the page `op=` with the stored operation.
- **REQ-19 — Hint:** WHILE the page is empty, the TI-30X Plus shall show the two lines about entering and setting an operation.
- **REQ-19 — No ans:** WHEN the user types an operator at the start of the page, the TI-30X Plus shall type it without `ans`.
- **REQ-19 — Store:** WHEN the user presses enter behind a text, the TI-30X Plus shall store it as the operation.
- **REQ-19 — Message:** WHEN an operation was stored, the TI-30X Plus shall show `Operation set!` until the next key.
- **REQ-19 — Remove:** WHEN the user presses enter on the empty page, the TI-30X Plus shall remove the stored operation.
- **REQ-19 — Leave:** WHEN the user presses 2nd [quit] on the page, the TI-30X Plus shall keep the operation of before.
- **REQ-19 — Apply to an entry:** WHEN the user presses 2nd [op] behind an entry, the TI-30X Plus shall evaluate the entry with the operation behind it.
- **REQ-19 — Apply to a result:** WHEN the user presses 2nd [op] on an empty line, the TI-30X Plus shall apply the operation to the last result.
- **REQ-19 — Full value:** WHEN the operation is applied to the last result, the TI-30X Plus shall calculate with all its digits.
- **REQ-19 — Start of the count:** WHEN 2nd [op] was applied to an entry, the TI-30X Plus shall show the counter `n=1` before the result.
- **REQ-19 — Count:** WHEN 2nd [op] follows directly on a result of 2nd [op], the TI-30X Plus shall raise the counter by one.
- **REQ-19 — Reset:** WHEN the user resets the calculator, the TI-30X Plus shall remove the stored operation.
- **REQ-19 — Not defined:** IF no operation is stored, THEN 2nd [op] shall show the message that the operation is not defined.
- **REQ-19 — Wrong operation:** IF the entry with the operation cannot be evaluated, THEN the TI-30X Plus shall show the error of the entry.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the screens of the earlier stories.
- Not in this story: constants and conversions (22); the evaluation of expressions (23); number bases and complex numbers (5); the operation kept after the app is closed (6); the true look (7).

## Verification

"Examples" is the table Examples of the guidebook for story 21. "Own" is the section Own choices of story 21. "Measures" is the section Measures of the stored operation. Default settings and no operation apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-19 | Every row of Examples | The listed screens (p. 44, 45) | Automated test |
| REQ-19 | `*2+3`: 4+5 2nd [op] ; the cursor in the middle | 4+5*2+3 with 17 and n=1 ; the same (Own) | Automated test |
| REQ-19 | `*3` after 2÷3 = 0.666666667 | 0.666666667*3 with 2 (Own) | Automated test |
| REQ-19 | `²` after -5 ; `*2` after 1+√2 ; `2` after 11 | (-5)² = 25 ; (1+√2)*2 = 2+2√2 ; (11)2 = 22 (Own) | Automated test |
| REQ-19 | `+1` before the first result | 0+1 with 1 and n=1 (Own) | Automated test |
| REQ-19 | 2nd [op] twice ; then in turn enter, ◂▸≈, a new operation, and an entry, each before 2nd [op] | n=2 ; each time n=1 (p. 45, Own) | Automated test |
| REQ-19 | 2nd [op], then clear or mode clear, then 2nd [op] | n=2 (Own) | Automated test |
| REQ-19 | `+1→x`: 2nd [op] twice from 0, then x | 2 (Own) | Automated test |
| REQ-19 | A result with counter that has no room beside the entry ; one wider than a line with its counter | In the next line ; without counter (Own) | Automated test |
| REQ-19 | Four lines with counters ; then a digit | No empty line ; three lines and the digit (p. 45, Own) | Automated test |
| REQ-19 | ▲ after 2nd [op], then enter ; ▲ ▲ enter | The result, then the entry are pasted, both without counter (Own) | Automated test |
| REQ-19 | x□, 1/x, !, and sto→ at the start of the page | No `ans` before them (Own) | Automated test |
| REQ-19 | A stored text changed, then 2nd [quit] ; clear enter, then 2nd [op] | The text of before ; not defined (Own) | Automated test |
| REQ-19 | 2nd [op] without an operation, with 12+ on the line ; clear | [2nd][set op]: Operation is not defined. ; 12+ (p. 64, Own) | Automated test |
| REQ-19 | `*2+` applied to 4 ; `÷0` on an empty line after 5 ; clear | Syntax ; Division by 0 ; ans÷0 (Own) | Automated test |
| REQ-19 | Operation set!, then enter, clear, 2nd [quit], a digit, ▲ | The first three only close it ; the others work (p. 44, Own) | Automated test |
| REQ-19 | CLASSIC: an operation with a power from MATHPRINT | The line in one line, the same result (Own) | Automated test |
| REQ-19 | 2nd [set op] and 2nd [op] in the data editor, on f(x)=, and in the table | Nothing happens (Own) | Automated test |
| REQ-19 | 2nd [reset] 2, clear, 2nd [op] | The message not defined (p. 11) | Automated test |
| REQ-19 | The page, the message, and a line with a counter | As Measures says, in our own font | Automated test |
| REQ-19 | Every case of the earlier stories | Same screens | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user stores `+35`, types 0, and presses 2nd [op] eight times. The last line shows 245+35, n=8, and 280.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Stored operation, Examples of the guidebook for story 21, Own choices of story 21
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-make-function-tables-on-a-ti-30x-plus.md

## Notes

- Risk: low, because the operation is evaluated as an entry; only the line with the counter changes the home screen.
- Decision: 2026-12-30, the owner takes no readings; the open points are own choices.
- Decision: 2026-12-31, the owner split this story off from story 4.
- Decision: 2026-12-31, the owner approved this ticket and the own choices of story 21.
