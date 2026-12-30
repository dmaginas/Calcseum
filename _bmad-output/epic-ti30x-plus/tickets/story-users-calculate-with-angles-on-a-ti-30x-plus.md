---
id: 9
type: story
title: "Users calculate with angles on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-03, REQ-08, REQ-09, REQ-10]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [2, 10, 11, 12]
refined: true
hitl: false
risk: medium
---

# Users calculate with angles on a TI-30X Plus

## Description

The keys sin, cos, and tan give the trigonometric and hyperbolic functions with their inverses, in the set angle unit. The key math opens its menu, whose tabs DMS and R◂▸P give the unit signs, ▸DMS, and the change between polar and rectangular coordinates.

## Requirements

- **REQ-08 — Function keys:** WHEN the user presses sin, cos, or tan again, the TI-30X Plus shall put the next function of this key in its place.
- **REQ-08 — Menu:** WHEN the user presses math, the TI-30X Plus shall show the menu with the tabs MATH, NUM, DMS, and R◂▸P.
- **REQ-08 — Item:** WHEN the user takes an item of DMS or R◂▸P, the TI-30X Plus shall type it at the cursor.
- **REQ-08 — Not built:** WHEN the user takes an item of MATH or NUM, the TI-30X Plus shall keep the menu open.
- **REQ-08 — Comma:** WHEN the user presses 2nd [,], the TI-30X Plus shall type a comma.
- **REQ-09 — Angle unit:** WHEN an entry holds a trigonometric function, the TI-30X Plus shall calculate it in the set angle unit.
- **REQ-09 — Unit sign:** WHEN a unit sign stands behind an angle, the TI-30X Plus shall convert this angle from that unit into the set one.
- **REQ-09 — Exact:** WHEN an exact angle is a multiple of 30° or 45°, the TI-30X Plus shall give the exact value of sin, cos, and tan.
- **REQ-09 — Exact inverse:** WHEN the inverse function has such an angle as its value, the TI-30X Plus shall give this angle exactly.
- **REQ-09 — Hyperbolic:** WHEN an entry holds a hyperbolic function, the TI-30X Plus shall calculate it without regard to the angle unit.
- **REQ-09 — ▸DMS:** WHEN an entry ends with ▸DMS, the TI-30X Plus shall show the result in degrees, minutes, and seconds.
- **REQ-09 — Coordinates:** WHEN an entry holds a function of R◂▸P, the TI-30X Plus shall give x, y, r, or θ.
- **REQ-10 — Domain:** IF an argument lies outside the domain of its function, THEN the TI-30X Plus shall show Domain.
- **REQ-10 — Argument:** IF a function has the wrong number of arguments, THEN the TI-30X Plus shall show Argument.
- **REQ-10 — Syntax:** IF an argument is empty or a comma stands outside of a function, THEN the TI-30X Plus shall show Syntax.
- **REQ-03 — Parentheses:** WHILE a parenthesis encloses a template, the TI-30X Plus shall draw it as high as its contents.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the results of the stories 1, 2, and 10 to 12.
- Not in this story: logarithms (story 13); the functions of MATH and NUM (story 14); complex numbers, also sin(i) (story 5).

## Verification

"Examples" is the table Examples of the guidebook for story 9. "Own" is the section Own choices of story 9. DEG is set unless a row names another unit.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-08, 09 | Every row of Examples | The listed entry, result, line, and status | Automated test |
| REQ-08 | sin, cos, and tan pressed 1 to 5 times ; sin ▶ sin | `sin(` `sin⁻¹(` `sinh(` `sinh⁻¹(` `sin(`, the same for cos and tan ; `sin(sin(` (Own) | Automated test |
| REQ-08 | math, then ▶ four times, ◀, ▼ to the last item, clear | The tabs go round ; the items of the table, with ↑ and ↓ ; the entry as it was (Own) | Automated test |
| REQ-08 | math 2 ; math ▶ enter | The menu stays open (Own) | Automated test |
| REQ-09 | sin(60), cos(120), tan(60), tan(30) ; RAD: sin(π/3) ; GRAD: sin(50), sin⁻¹(1) | √3 over 2, -1 over 2, √3, √3 over 3 ; √3 over 2 ; √2 over 2, 100 (Own) | Automated test |
| REQ-09 | sin(15) ; RAD: sin(1), sin(1E20), sin⁻¹(0.5), sin⁻¹(1/2) | 0.258819045 ; 0.841470985, -0.645251285, 0.523598776, π over 6 (own calculation) | Automated test |
| REQ-09 | RAD: 30° ; cos(π÷2) ; cos(π×0.5) | π over 6 ; 0 ; 0 (Own) | Automated test |
| REQ-09 | 1°30′ ; 2°3 ; -1°30′ ; 90′ ; 50ᵍ ; 1ʳ | 1.5 ; 6 ; -1.5 ; 1.5 ; 45 ; 57.29577951 (Own) | Automated test |
| REQ-09 | 1.23456▸DMS ; -1.5▸DMS ; RAD: π▸DMS ; then ◂▸≈ | 1°14′4.416″ ; -1°30′0″ ; 180°0′0″ ; 3.141592654 (Own) | Automated test |
| REQ-09 | cosh(1), tanh(1), cosh⁻¹(2), tanh⁻¹(.5), in each unit | 1.543080635, 0.761594156, 1.316957897, 0.549306144 (own calculation) | Automated test |
| REQ-09 | R▸Pr(1,1) ; R▸Pθ(-1,-1) ; R▸Pθ(0,0) ; R▸Pr(3E60,4E60) | √2 ; -135 ; 0 ; 5E60 (Own) | Automated test |
| REQ-10 | tan(90), tan(-270) ; RAD: tan(π/2) ; sin⁻¹(2), cos⁻¹(-1.1), cosh⁻¹(0), tanh⁻¹(1) | Domain | Automated test |
| REQ-10 | sin(30,2), P▸Rx(5) ; sin(), (1,2), 1.5▸DMS+1 | Argument ; Syntax (Own) | Automated test |
| REQ-09 | Entries of Examples in CLASSIC, and MathPrint entries with functions pasted there | The same values ; `(2^3)°` (Own) | Automated test |
| REQ-03 | sin(π/6) in MathPrint ; sin(30) | Parentheses as high as the fraction ; a line of 16 rows | Automated test |
| REQ-08 | Every case of the stories 1, 2, and 10 to 12 | Unchanged, but for the case of the keys not built | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user types sin 30 ) enter and sees 1 over 2, then 1.5 math ▶ ▶ 6 enter and sees `1°30′0″`.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Keys of story 9, Angles and trigonometry, Examples of the guidebook for story 9, Own choices of story 9
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-calculate-in-classic-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because wrong digits or a wrong angle unit give wrong results that look right; own calculations with high precision check them.
- Decision: 2026-12-30, the owner takes no readings; the open points are own choices.
- The menu of math comes whole in this story, because DMS and R◂▸P are its tabs; story 14 fills MATH and NUM.
