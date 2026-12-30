---
id: 15
type: story
title: "Users calculate probabilities on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-02, REQ-08, REQ-09, REQ-10]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [9]
refined: true
hitl: false
risk: medium
---

# Users calculate probabilities on a TI-30X Plus

## Description

The key ! nCr nPr and the menu RANDOM work: factorials, combinations, permutations, and random numbers. After a stored start, the random numbers are those that the guidebook prints. A result stands beside its entry only where the guidebook shows it there.

## Requirements

- **REQ-08 — Multi-tap:** WHEN the user presses ! nCr nPr repeatedly, the TI-30X Plus shall type !, nCr, and nPr in turn.
- **REQ-08 — Menu:** WHEN the user presses 2nd [random], the TI-30X Plus shall show the menu RANDOM.
- **REQ-08 — Item:** WHEN the user takes an item of RANDOM, the TI-30X Plus shall type it at the cursor.
- **REQ-09 — Factorial:** WHEN an entry holds !, the TI-30X Plus shall calculate the factorial of the operand before it.
- **REQ-09 — Combinations:** WHEN an entry holds nCr, the TI-30X Plus shall calculate the number of combinations.
- **REQ-09 — Permutations:** WHEN an entry holds nPr, the TI-30X Plus shall calculate the number of permutations.
- **REQ-09 — Order:** WHEN an entry holds nCr or nPr, the TI-30X Plus shall evaluate it after fractions and before ×.
- **REQ-09 — Random number:** WHEN an entry holds rand, the TI-30X Plus shall take the next number of its sequence.
- **REQ-09 — Random whole number:** WHEN an entry holds randint, the TI-30X Plus shall give a whole number from A to B.
- **REQ-09 — Start:** WHEN the user stores a whole number of 0 or more into rand, the TI-30X Plus shall start its sequence there.
- **REQ-10 — Domain:** IF a value is outside of the domain of its function or of rand, THEN the TI-30X Plus shall show Domain.
- **REQ-10 — Overflow:** IF a number of combinations or permutations reaches 1E100, THEN the TI-30X Plus shall show Overflow.
- **REQ-10 — Argument:** IF randint has the wrong number of arguments, THEN the TI-30X Plus shall show Argument.
- **REQ-10 — Syntax:** IF an operand or an argument is missing, THEN the TI-30X Plus shall show Syntax.
- **REQ-02 — Room for a result:** IF fewer than two places stay free beside an entry, THEN the TI-30X Plus shall show the result in the next line.
- **REQ-02 — Toggle sign:** The TI-30X Plus shall draw ◂▸ in one place.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the values of the stories 1, 2, and 9 to 14. Only the line of a result can change.
- Not in this story: statistics and distributions (story 3); random numbers in the lists (story 3); the kept state of the sequence (story 6).

## Verification

"Examples" is the table Examples of the guidebook for story 15. "Own" is the section Own choices of story 15. "Generator" is the section Random numbers. `!` is the key ! nCr nPr. The default settings apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-08, 09 | Every row of Examples | The listed entry, result, and line | Automated test |
| REQ-08 | `!` four times after 4 ; after 3 `!` ▶ `!` | `4!` again ; `3!!` with 720 (Own) | Automated test |
| REQ-08 | `!` once, twice, and three times on an empty line after 5 enter | `ans!` ; `ans nCr ` ; `ans nPr ` (Own) | Automated test |
| REQ-08 | RANDOM: ▼ enter ; clear ; 2nd [quit] ; other keys | `randint(` ; the entry as it was ; the same ; nothing (Own) | Automated test |
| REQ-09 | 0! ; 13! ; 69! | 1 ; 6227020800 ; 1.711224524E98 (p. 42, own calculation) | Automated test |
| REQ-09 | −3! ; 3!² ; 2³! ; 4!2 ; 4.! | -6 ; 36 ; 40320 ; 48 ; 24 (Own) | Automated test |
| REQ-09 | 2×5 nCr 2 ; 3+5 nCr 2 ; 2(5) nCr 2 ; 5 nCr 2 nCr 3 | 20 ; 13 ; 20 ; 120 (p. 10, Own) | Automated test |
| REQ-09 | 6 over 2 nCr 2 ; 3 nCr 5 ; 3 nPr 5 ; 5 nCr 0 ; 0 nCr 0 | 3 ; 0 ; 0 ; 1 ; 1 (Own) | Automated test |
| REQ-09 | 69! over 68! ; 1000 nCr 3 ; 336 nCr 168 | 69 ; 166167000 ; 6.088717586E99 (own calculation) | Automated test |
| REQ-09 | Sum of x! from 1 to 5 ; of 5 nCr x from 0 to 5 | 153 ; 32 (own calculation) | Automated test |
| REQ-09 | 5→rand, then rand three times | 0.000093165 ; 0.727898606 ; 0.134803423 (p. 43 ; Generator) | Automated test |
| REQ-09 | 5→rand, then randint(1,6) six times ; then randint(-3,3) twice after 5→rand | 1, 5, 1, 1, 5, 6 ; -3, 2 (Generator) | Automated test |
| REQ-09 | 5→rand, then the sum of rand from 1 to 3 | 0.862795194 (Generator) | Automated test |
| REQ-09 | 0→rand, then rand ; 2147483568→rand, then rand | 0.230024033 ; 0.000093165 (Own) | Automated test |
| REQ-09 | 5→rand, then rand, then enter on the empty line | 0.727898606 as the last result (Own) | Automated test |
| REQ-09 | 5→rand, then 2nd [reset] 2, then rand | 0.000093165 (Own) | Automated test |
| REQ-09 | 10000 random numbers from a further start | All above 0 and below 1 ; randint(1,6) gives each of 1 to 6 | Automated test |
| REQ-09 | Two calculators of the app | Different first random numbers | Automated test |
| REQ-10 | 70! ; 2.5! ; (−3)! ; 5.5 nCr 2 ; −5 nCr 2 ; 5 nPr (−1) | Domain (p. 63) | Automated test |
| REQ-10 | −1→rand ; 1.5→rand ; randint(1.5,3) ; randint(5,3) | Domain (Own) | Automated test |
| REQ-10 | 337 nCr 168 ; 70 nPr 70 ; 1E10 nCr 5E9 | Overflow, at once (Own) | Automated test |
| REQ-10 | randint(5) ; randint(1,2,3) | Argument (p. 62) | Automated test |
| REQ-10 | 5 nCr ; `!` in an empty parenthesis ; 5→randint( ; 5→rand+1 ; randint(1,) | Syntax (Own) | Automated test |
| REQ-08, 09 | The entries of Examples in CLASSIC ; 2^3! there | The same results ; 64 (Own) | Automated test |
| REQ-08 | 2³! and the fraction 6 over 2 nCr 2, pasted in CLASSIC | `(2^3)!` ; `6⁄2 nCr 2` with the same results (Own) | Automated test |
| REQ-02 | 52 nCr 5 ; 350×560→x in ENG ; 2π◂▸ | Result in the next line ; beside it ; beside it (p. 42, 13, 20) | Automated test |
| REQ-02 | 2√2◂▸ ; √37◂▸ | Result in the next line ; beside it (p. 8) | Automated test |
| REQ-08 | Drawing: `!`, nCr with its blanks, the menu RANDOM | As p. 42 and 43 show, in our own font | Automated test |
| REQ-08 | Every case of the stories 1, 2, and 9 to 14 | Same values ; only lines of results change, by the rule Room for a result, and the case that the key does nothing | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user types 52 `!` `!` 5 enter and sees 2598960 in the next line, then 5 sto→ 2nd [random] 1 enter and 2nd [random] 1 enter, and sees 0.000093165.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Keys of story 15, Probability, Examples of the guidebook for story 15, Own choices of story 15
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-calculate-with-the-math-menus-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because the new rule for the place of a result touches every line of the display; the cases of the earlier stories check it.
- Assumption: After the two printed random numbers, the device goes on with the same generator; the guidebook prints no third one.
- Decision: 2026-12-30, the owner takes no readings; the open points are own choices.
