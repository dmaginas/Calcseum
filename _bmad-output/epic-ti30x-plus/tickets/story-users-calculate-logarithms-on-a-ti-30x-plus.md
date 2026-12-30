---
id: 13
type: story
title: "Users calculate logarithms on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-08, REQ-09, REQ-10]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [9]
refined: true
hitl: false
risk: medium
---

# Users calculate logarithms on a TI-30X Plus

## Description

The key ln log gives the natural logarithm, the logarithm to base 10, and logBASE for any base. The key e□ 10□ gives the powers of e and 10. Both work in MathPrint and in Classic.

## Requirements

- **REQ-08 — Logarithm key:** WHEN the user presses ln log again, the TI-30X Plus shall put the next of ln, log, and logBASE in its place.
- **REQ-08 — Power key:** WHEN the user presses e□ 10□ again, the TI-30X Plus shall change between the power of e and the power of 10.
- **REQ-08 — Templates:** WHILE MATHPRINT is set, the TI-30X Plus shall type logBASE, e□, and 10□ as templates.
- **REQ-08 — Classic:** WHILE CLASSIC is set, the TI-30X Plus shall type logBASE, e□, and 10□ as functions in one line.
- **REQ-09 — Logarithm:** WHEN an entry holds ln, log, or logBASE, the TI-30X Plus shall calculate the logarithm to the base e, 10, or the given one.
- **REQ-09 — Whole logarithm:** WHEN an exact value is a whole power of its exact base, the TI-30X Plus shall give the logarithm exactly.
- **REQ-09 — Power of e:** WHEN an entry holds e□, the TI-30X Plus shall calculate e to the power of the exponent.
- **REQ-09 — Power of 10:** WHEN an entry holds 10□, the TI-30X Plus shall give the value of 10 xⁿ with the same exponent.
- **REQ-10 — Domain:** IF the value of a logarithm is 0 or less, THEN the TI-30X Plus shall show Domain.
- **REQ-10 — Base:** IF the base of logBASE is 1, 0, or less, THEN the TI-30X Plus shall show Domain.
- **REQ-10 — Overflow:** IF a power of e or 10 is 1E100 or more, THEN the TI-30X Plus shall show Overflow.
- **REQ-10 — Argument:** IF a function of Classic has the wrong number of arguments, THEN the TI-30X Plus shall show Argument.
- **REQ-10 — Syntax:** IF a field or an argument is empty, THEN the TI-30X Plus shall show Syntax.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the results of the stories 1, 2, and 9 to 12.
- Not in this story: the menus MATH and NUM (story 14); logarithmic and exponential regressions (story 3); logarithms and powers with i (story 5).

## Verification

"Examples" is the table Examples of the guidebook for story 13. "Own" is the section Own choices of story 13. The default settings apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-08, 09 | Every row of Examples | The listed entry, result, and line | Automated test |
| REQ-08 | ln pressed 1 to 4 times ; ln ▶ ln | `ln(` `log(` logBASE with the cursor in its base, `ln(` ; `ln(ln(` (Own) | Automated test |
| REQ-08 | e□ pressed 1 to 3 times ; e□ 5 e□ | e□, 10□, e□, each with an empty exponent ; e□ inside the exponent behind the 5 (Own) | Automated test |
| REQ-08 | e□ inside four templates ; ln ln ln there | Chequered cursor, nothing typed ; `log(` stays, chequered cursor (Own) | Automated test |
| REQ-08 | 5 enter, then ln, then e□ in a new entry | No `ans` before them (Own) | Automated test |
| REQ-09 | ln(2), log(2), log to base 2 of 5, to base .5 of 10 | 0.693147181 ; 0.301029996 ; 2.321928095 ; -3.321928095 (own calculation) | Automated test |
| REQ-09 | log to base 2 of 8, base 1/2 of 8, base 4 of 8 ; ◂▸≈ after the last | 3 ; -3 ; 1.5 ; 3 over 2 (Own) | Automated test |
| REQ-09 | 1 over log(100) ; 1 over log(100.) | 1 over 2 ; 0.5 (Own) | Automated test |
| REQ-09 | e to 1, -1, 0, 230, -228 | 2.718281828 ; 0.367879441 ; 1 ; 7.7220185E99 ; 0 (own calculation) | Automated test |
| REQ-09 | 10 to -2, 1/2, .5 ; 2, then 10 to 3 | 1 over 100 ; 3.16227766 ; 3.16227766 ; 2000 (Own) | Automated test |
| REQ-09 | ln((1E50+1) over 1E50) ; log to this base of 2 | 1E-50 ; 6.931471806E49 (Own) | Automated test |
| REQ-09 | log(1E-99) ; ln(e²), typed with e□ | -99 ; 2 (own calculation) | Automated test |
| REQ-10 | ln(0), log(-1), log to base 2 of 0, to base 1, 0, and -2 of 5 | Domain | Automated test |
| REQ-10 | e to 231 ; 10 to 100 | Overflow | Automated test |
| REQ-10 | ln() ; e□ with an empty exponent ; logBASE with an empty base or value | Syntax (Own) | Automated test |
| REQ-10 | ln(5,2) ; in CLASSIC logBASE(8) and logBASE(8,2,3) | Argument (Own) | Automated test |
| REQ-08, 09 | The entries of Examples in CLASSIC ; logBASE(8,2) ; e^(2)² | The same results ; 3 ; 54.59815003 (Own) | Automated test |
| REQ-08 | MathPrint entries with the three templates pasted in CLASSIC | `e^(…)`, `⏨^(…)`, `logBASE(value,base)` with the same results (Own) | Automated test |
| REQ-08 | Drawing: log(10⁵) ; log to base 2 of 8 ; 10 | Parentheses as high as the power ; base low and small, a line of 16 rows ; one place (p. 29, Own) | Automated test |
| REQ-08 | Every case of the stories 1, 2, and 9 to 12 | Unchanged, but for the case of the keys not built | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user types ln 5 ) × 2 enter and sees `3.218875825`, then clear e□ e□ ln ln 2 ) enter and sees 2.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Keys of story 13, Logarithms and powers of e and 10, Examples of the guidebook for story 13, Own choices of story 13
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-calculate-with-angles-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because wrong digits give wrong results that look right; own calculations with high precision check them.
- Decision: 2026-12-30, the owner takes no readings; the open points are own choices.
