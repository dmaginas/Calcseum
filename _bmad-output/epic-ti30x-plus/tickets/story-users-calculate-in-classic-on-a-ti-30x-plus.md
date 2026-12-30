---
id: 12
type: story
title: "Users calculate in Classic on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-04, REQ-05, REQ-11]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [11]
refined: true
hitl: false
risk: medium
---

# Users calculate in Classic on a TI-30X Plus

## Description

CLASSIC in the MODE menu shows entries and results in one line each. Fractions, powers, and roots are typed as symbols instead of templates, and powers go from left to right.

## Requirements

- **REQ-11 — Set:** WHEN the user presses enter on CLASSIC or MATHPRINT in the MODE menu, the TI-30X Plus shall set this format.
- **REQ-04 — Symbols:** WHILE CLASSIC is set, the TI-30X Plus shall type fractions, mixed numbers, powers, roots, and reciprocals as symbols in one line.
- **REQ-04 — Result:** WHILE CLASSIC is set, the TI-30X Plus shall show each result in one line.
- **REQ-04 — Exact:** WHILE CLASSIC is set, the TI-30X Plus shall give the same exact results as in MATHPRINT.
- **REQ-04 — Toggle:** WHEN an entry in Classic ends with ◂▸, the TI-30X Plus shall show the other form of its result.
- **REQ-04 — ans:** WHEN the user types `⁄`, `^`, `ˣ√`, or `⁻¹` on an empty line, the TI-30X Plus shall put `ans` before it.
- **REQ-05 — Powers:** WHEN an entry holds several `^`, the TI-30X Plus shall evaluate them from left to right.
- **REQ-05 — Fractions:** WHEN an entry holds `⁄`, the TI-30X Plus shall evaluate it after the negative sign and before ×.
- **REQ-04 — Wrong mixed number:** IF `␣` has no operand before it or no fraction after it, THEN the TI-30X Plus shall show Syntax after enter.
- **REQ-11 — Earlier lines:** WHEN the user changes the format, the TI-30X Plus shall keep the earlier lines as they were shown.
- **REQ-11 — Entry:** WHEN the user sets CLASSIC with an unfinished entry, the TI-30X Plus shall write this entry in one line.
- **REQ-04 — Paste in Classic:** WHILE CLASSIC is set, the TI-30X Plus shall paste a MathPrint entry or result in one line with the same value.
- **REQ-04 — Paste in MathPrint:** WHILE MATHPRINT is set, the TI-30X Plus shall evaluate a pasted classic entry by the rules of Classic.
- **REQ-11 — Reset:** WHEN the user resets the calculator, the TI-30X Plus shall set MATHPRINT.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the behaviour in MATHPRINT.
- Not in this story: math 1 (▸n/d◂▸Un/d) and the functions (story 9); keeping the mode after a restart of the app (story 6).

## Verification

"Examples" is the table Examples of the guidebook for story 12. "Own" is the section Own choices of story 12. All rows but the last three are in CLASSIC.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-04, 05 | Every row of Examples | The listed entry and result, in the listed line | Automated test |
| REQ-05 | 2^3² ; 3ˣ√8² ; 2^⁻2 ; 2^3⁄4 ; 1⁄2⁄3 ; 6÷1⁄2 ; ⁻4␣1⁄2 | 512 ; 4 ; `1⁄4` ; 2 ; `1⁄6` ; 12 ; `⁻9⁄2` (Own) | Automated test |
| REQ-04 | √(8 ; then ◂▸≈ ; √(9)+16 ; 1⁄√(2) ; (1+√(2))⁄2 ; π⁄2+π⁄3 | `2√(2)` ; `2√(2)◂▸` with 2.828427125 ; 19 ; `√(2)⁄2` ; `(1+√(2))⁄2` ; `(5π)⁄6` (Own) | Automated test |
| REQ-04 | 3 enter, then each of n/d 4, xⁿ 2, 2nd [ⁿ√] 8, 2nd [1/x], on an empty line | `ans⁄4`, `ans^2`, `ansˣ√8`, `ans⁻¹` (Own) | Automated test |
| REQ-04 | 4␣5 ; ␣1⁄2 ; 1⁄ ; √(2→x | Syntax (Own) | Automated test |
| REQ-04 | delete and typing over `√(`, `ˣ√`, `⁻¹` | The whole symbol goes (Own) | Automated test |
| REQ-11 | MathPrint: 1/8 enter, then an unfinished 2 with exponent 3 with exponent 2 ; set CLASSIC | The line 1/8 stays stacked ; the entry `2^(3^2)` gives 512 (Own) | Automated test |
| REQ-04 | MathPrint entries pasted in CLASSIC: 2 before the template 1/2 ; template 1/2 squared ; 2 with exponent 3, then x² ; mixed number with a sum before it | `2(1⁄2)` ; `(1⁄2)²` ; `(2^3)²` ; the same values as in MathPrint (Own) | Automated test |
| REQ-04 | Many MathPrint entries of the shared file, pasted in CLASSIC and evaluated | The same value as in MathPrint | Automated test |
| REQ-04 | CLASSIC 2^3^2, set MATHPRINT, paste it | `2^3^2` gives 64 ; new keys make templates again (Own) | Automated test |
| REQ-11 | CLASSIC, 2nd [reset] 2, 1 n/d 8 enter | The stacked fraction (p. 11) | Automated test |
| REQ-04 | Every case of the stories 1, 2, 10, and 11 | Unchanged, but for the case that calls CLASSIC not built | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user sets CLASSIC, types 3 n/d 4 + 1 2nd [U n/d] 7 n/d 12 enter, and sees `3⁄4+1␣7⁄12` with `7⁄3` in one line.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Classic, Examples of the guidebook for story 12, Own choices of story 12
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-choose-modes-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because the order of operations gets a second set of rules, but MATHPRINT keeps its own.
- Decision: 2026-12-30, the owner takes no readings; the open points are own choices.
