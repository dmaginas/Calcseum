---
id: 14
type: story
title: "Users calculate with the MATH menus on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-08, REQ-09, REQ-10]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [9]
refined: true
hitl: false
risk: medium
---

# Users calculate with the MATH menus on a TI-30X Plus

## Description

The items of the tabs MATH and NUM of the key math work: mixed numbers, lcm, gcd, prime factors, sums, products, and the number functions. They work in MathPrint and in Classic, so the whole menu math is built.

## Requirements

- **REQ-08 — Menu:** WHEN the user takes an item of MATH or NUM, the TI-30X Plus shall type it at the cursor.
- **REQ-08 — Templates:** WHILE MATHPRINT is set, the TI-30X Plus shall type abs, sum, and prod as templates.
- **REQ-08 — Classic:** WHILE CLASSIC is set, the TI-30X Plus shall type abs, sum, and prod as functions in one line.
- **REQ-09 — Mixed number:** WHEN an entry ends with ▸n/d◂▸Un/d, the TI-30X Plus shall change its result between improper fraction and mixed number.
- **REQ-09 — Prime factors:** WHEN an entry ends with ▸Pfactor, the TI-30X Plus shall show the prime factors of its result.
- **REQ-09 — Multiple and divisor:** WHEN an entry holds lcm or gcd, the TI-30X Plus shall calculate the least common multiple or the greatest common divisor.
- **REQ-09 — Sum and product:** WHEN an entry holds sum or prod, the TI-30X Plus shall add or multiply the expression from the lower to the upper bound.
- **REQ-09 — Stored variable:** WHEN a sum or a product is evaluated, the TI-30X Plus shall keep the stored value of its variable.
- **REQ-09 — Number functions:** WHEN an entry holds a function of NUM, the TI-30X Plus shall give its value as the section Menus MATH and NUM describes.
- **REQ-09 — Exact values:** WHEN all values of a function but round are exact, the TI-30X Plus shall give its result exactly.
- **REQ-10 — Domain:** IF a value is outside of the domain of its function, THEN the TI-30X Plus shall show Domain.
- **REQ-10 — Bounds:** IF the lower bound is above the upper one, THEN the TI-30X Plus shall show Argument.
- **REQ-10 — Long sums:** IF an entry needs more than 10000 terms, THEN the TI-30X Plus shall show Break.
- **REQ-10 — Argument:** IF a function has the wrong number of arguments, THEN the TI-30X Plus shall show Argument.
- **REQ-10 — Syntax:** IF a field or an argument is empty, THEN the TI-30X Plus shall show Syntax.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the results of the stories 1, 2, and 9 to 13.
- Not in this story: probability (story 15); Sum List and the statistics (story 3); abs of a complex number (story 5); the table (story 4).

## Verification

"Examples" is the table Examples of the guidebook for story 14. "Own" is the section Own choices of story 14. The default settings apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-08, 09 | Every row of Examples | The listed entry, result, and line | Automated test |
| REQ-08 | math 1 and math 4 on an empty line after 5 enter ; math 2 there | `ans` before them ; no `ans` (Own) | Automated test |
| REQ-08 | abs, sum, and prod inside four templates | Chequered cursor, nothing typed (Own) | Automated test |
| REQ-09 | ▸n/d◂▸Un/d after -17 over 4 ; 4 1/2 ; 3/4 + 1 7/12 ; 3 over 4 ; 4.5 ; 8 over 2 | -4 1/4 ; 9 over 2 ; 2 1/3 ; 3 over 4 ; 4.5 ; 4 (Own) | Automated test |
| REQ-09 | 9 over 2▸n/d◂▸Un/d, then math 1 enter ; ◂▸≈ after the first | 9 over 2 ; 4.5 (Own) | Automated test |
| REQ-09 | ▸Pfactor of 72, 5040, 1, 7, 9999999967 | 2³*3² ; 2⁴*3²*5*7 ; 1 ; 7 ; 9999999967 (own calculation) | Automated test |
| REQ-09 | 6469693230▸Pfactor | Cut off with ▸ ; a paste gives all ten factors, 2 to 29 (own calculation) | Automated test |
| REQ-09 | 72▸Pfactor in CLASSIC ; stored into x, then RECALL VAR ; ◂▸≈ | `2^3*3^2` ; `1:x=2^3*3^2` ; 72 (Own) | Automated test |
| REQ-09 | lcm(12,18), gcd(0,5), gcd(0,0), lcm(0,5) | 36 ; 5 ; 0 ; 0 (Own) | Automated test |
| REQ-09 | Sum of 1 over x from 1 to 4 ; of √x from 1 to 2 ; of x from -3 to 3 | 25 over 12 ; 1+√2 ; 0 (own calculation) | Automated test |
| REQ-09 | Sum of 1÷x and of √x, both from 1 to 1000 ; of x from 1 to 10000 | 7.485470861 ; 21097.45589 ; 50005000 (own calculation) | Automated test |
| REQ-09 | Product of x from 1 to 69 | 1.711224524E98 (own calculation) | Automated test |
| REQ-09 | 7 in x, then the sum of x from 1 to x ; x | 28 ; 7 (Own) | Automated test |
| REQ-09 | Sum from 1 to 3 of the sum of x from 1 to 2 ; in CLASSIC sum(sum(x×y,x,1,2),y,1,3) | 9 ; 18 (own calculation) | Automated test |
| REQ-09 | iPart(-5.6), fPart(-5.6), int(5.6), iPart(7 over 2), fPart(7 over 2), fPart(√5) | -5 ; -0.6 ; 5 ; 3 ; 1 over 2 ; -2+√5 (Own) | Automated test |
| REQ-09 | round(2 over 3,2), round(-2.5,0), round(√2,3), round(1234,0) | 0.67 ; -3 ; 1.414 ; 1234 (Own) | Automated test |
| REQ-09 | mod(-17,12), mod(17,-12), mod(7 over 2,1), mod(5.5,.1) | 7 ; -7 ; 1 over 2 ; 0 (Own) | Automated test |
| REQ-09 | min(1 over 2,.7), max(√2,π), abs(-3 over 4), abs(-π) | 0.5 ; π ; 3 over 4 ; π (Own) | Automated test |
| REQ-10 | ▸Pfactor of 0, -6, 2.5, and 10000000000 ; lcm(2.5,2) ; gcd(-6,9) ; round(1,10) ; round(1,.5) ; a bound of 1.5 | Domain (Own) | Automated test |
| REQ-10 | Sum from 4 to 1 | Argument (p. 62) | Automated test |
| REQ-10 | Sum of x from 1 to 10001 ; from 1 to 200 of a sum from 1 to 200 | Break (Own) | Automated test |
| REQ-10 | Product of x from 1 to 70 ; mod(5,0) | Overflow ; Division by 0 (Own) | Automated test |
| REQ-10 | min(4), abs(1,2) in CLASSIC, sum(x,x,1) ; an empty bound ; sum(x,2,1,4) ; ▸Pfactor in a parenthesis | Argument ; Syntax for the last three (Own) | Automated test |
| REQ-08, 09 | The entries of Examples in CLASSIC | The same values, a fraction as `1/120` (Own) | Automated test |
| REQ-08 | MathPrint entries with abs, sum, and prod pasted in CLASSIC | `abs(…)`, `sum(…,x,1,4)`, `prod(…,x,1,5)` with the same results (Own) | Automated test |
| REQ-08 | Drawing: Σ and Π with their bounds ; bars around √5 and around a fraction ; ▸n/d◂▸Un/d | As p. 21 and 22 show, bars as high as the value, nine places (Own) | Automated test |
| REQ-08 | Every case of the stories 1, 2, and 9 to 13 | Unchanged, but for the case that MATH and NUM do nothing | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user types math 5 1 ▶ 4 ▶ x × 2 enter and sees 20, then 253 math 4 enter and sees 11*23.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Keys of story 14, Menus MATH and NUM, Examples of the guidebook for story 14, Own choices of story 14
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-calculate-logarithms-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because wrong values look right; own calculations check them, and a limit of terms keeps long sums from blocking the app.
- Decision: 2026-12-30, the owner takes no readings; the open points are own choices.
