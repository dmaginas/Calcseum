---
id: 17
type: story
title: "Users calculate regressions on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-15]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [16]
refined: true
hitl: false
risk: medium
---

# Users calculate regressions on a TI-30X Plus

## Description

The user fits one of nine equations to two lists, also with frequencies, and reads its coefficients and its correlation in StatVars. y′( and x′( estimate with this equation. RegEQ→ is shown and can be set; story 4 makes it store.

## Requirements

- **REQ-15 — Setup:** WHEN the user takes an item from 4 to 12 of STAT-REG, the TI-30X Plus shall show its setup screen with the default lists.
- **REQ-15 — Equation:** The setup screen of a regression shall show the equation of this regression beside CALC.
- **REQ-15 — RegEQ→:** WHEN the user presses enter on an item of RegEQ→, the TI-30X Plus shall set it and go to CALC.
- **REQ-15 — Calculate:** WHEN the user presses enter on CALC, the TI-30X Plus shall show the values of the regression in StatVars.
- **REQ-15 — Coefficients:** WHEN a regression was calculated, StatVars shall hold its values in the order of the section Regressions.
- **REQ-15 — Statistics:** WHEN a regression was calculated, StatVars shall hold the values of 2-Var behind those of the regression.
- **REQ-15 — Title:** WHEN a regression was calculated, StatVars shall show its equation and its lists in the title.
- **REQ-15 — Frequencies:** WHERE a list is chosen for FREQ, the regression shall count each point with its frequency.
- **REQ-15 — Digits:** The TI-30X Plus shall calculate the regressions with logarithms in the steps of the section Digits of the regressions.
- **REQ-15 — Estimate y:** WHEN the user evaluates y′( after a regression, the TI-30X Plus shall give the y of its equation.
- **REQ-15 — Estimate x:** WHEN the user evaluates x′( after a regression with one x for each y, the TI-30X Plus shall give this x.
- **REQ-15 — Take a value:** WHEN the user takes c, d, or R² of StatVars, the TI-30X Plus shall put its name into the entry.
- **REQ-15 — Replaced values:** WHEN the user calculates a regression or statistics, the TI-30X Plus shall replace all values of the calculation before.
- **REQ-15 — Too few points:** IF the points do not determine the equation, THEN the TI-30X Plus shall show Statistics.
- **REQ-15 — No logarithm:** IF a value has no logarithm that the regression needs, THEN the TI-30X Plus shall show Domain.
- **REQ-15 — Zero:** IF an x is 0 in RecipReg, THEN the TI-30X Plus shall show Division by 0.
- **REQ-15 — Values kept after an error:** IF a regression fails, THEN the TI-30X Plus shall keep the values of the calculation before.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the screens of the stories 1 to 3 and 9 to 16, except that the items 4 to 12 now open a screen and that LinReg gets its second blank.
- Not in this story: storing into f(x) or g(x) and the table (4); distributions (19); the values kept after the app is closed (6).

## Verification

"Examples" is the table Examples of the guidebook for story 17. "Own" is the section Own choices of story 17. "Measures" is the section Measures of the regression setup screen. "Calculated" is an own calculation in the steps of the behaviour document. A value stands here with its 13 digits; StatVars cuts it off. Default settings apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-15 | Every row of Examples | The listed screens | Automated test |
| REQ-15 | ExpReg of p. 40: r ; all other values | 0.9973980205762 ; those of 2-Var of these lists, without its a, b, r², r (Calculated, Own) | Automated test |
| REQ-15 | then y′(5) ; x′(48) | 74.94795299 ; 3.900726728 (Calculated) | Automated test |
| REQ-15 | ExpReg of p. 40 with FREQ 2, 1, 1, 1, 3 | a 9.966570062063, b 1.488081675176, r² 0.9970432139491, r 0.9985205125330 (Calculated) | Automated test |
| REQ-15 | ExpReg of x = 0, 1, 2, y = 8, 5, 2 | a 8.617738760125, b 0.5000000000002, r² 0.9666076686914, r −0.9831620765120 (Calculated) | Automated test |
| REQ-15 | expReg of the lists of p. 40 ; y′(5) | a 9.875259892315, b 0.405352256769, r² and r as ExpReg ; 74.94795299 (Calculated) | Automated test |
| REQ-15 | LnReg of x = 1 to 5, y = 2, 5, 9, 15, 22 ; y′(6) ; x′(10) | a −0.54740957914, b 11.64222329568, r² 0.8513436222083, r 0.9226828394461 ; 20.31265425 ; 2.474310572 (Calculated) | Automated test |
| REQ-15 | PwrReg of these lists ; y′(6) ; x′(10) | a 1.894415293099, b 1.483940132776, r² 0.9956040070590, r 0.9977995826112 ; 27.05235394 ; 3.068288541 (Calculated) | Automated test |
| REQ-15 | QuadraticReg of these lists ; y′(6) | a 0.7142857142857, b 0.7142857142857, c 0.6, R² 0.9997778271495 ; 30.6 (Calculated) | Automated test |
| REQ-15 | QuadraticReg of x = 1 to 4, y = 2, 5, 9, 15, FREQ 1, 2, 1, 3 | a 0.7359550561798, b 0.6235955056180, c 0.7078651685393, R² 0.9996408598840 (Calculated) | Automated test |
| REQ-15 | QuadraticReg of x = 0, 1, 2, y = 1, 3, 9 | a 2, b 0, c 1, R² 1 (p. 31, Calculated) | Automated test |
| REQ-15 | CubicReg of x = 0 to 4, y = 1, 2, 9, 30, 60 | a 0.25, b 3.642857142857, c −3.821428571429, d 1.185714285714, R² 0.9990362902306 (Calculated) | Automated test |
| REQ-15 | CubicReg of x = 0 to 3, y = 1, 2, 9, 28 ; y′(4) | a 1, b 0, c 0, d 1, R² 1 ; 65 (p. 31, Calculated) | Automated test |
| REQ-15 | RecipReg of x = 1, 2, 4, y = 6, 3, 2 | a 5.428571428571, b 0.5, r² 0.9917582417582, r 0.9958705948858 (Calculated) | Automated test |
| REQ-15 | PropReg of x = 1, 2, 3, y = 2, 4, 7 | a 2.214285714286, then n = 3 at 2 (Calculated, Own) | Automated test |
| REQ-15 | PropReg of x = 2, 2, y = 3, 5 ; of one point 2, 6 ; of x = 0, 0 | a 2 ; a 3 ; Statistics (p. 31, Own) | Automated test |
| REQ-15 | LinReg of the lists of p. 38 | a, b, r², r as in 2-Var of p. 38 (Own) | Automated test |
| REQ-15 | PwrReg of x = 1, 2, 3, 4, y = 3, 12, 27, 48 | `a=2.9999999999`, `b=2.0000000000`, `r²=1`, `r=1` (Own) | Automated test |
| REQ-15 | y = 5, 5, 5: LinReg ; QuadraticReg ; ExpReg | a 0, b 5 ; a 0, b 0, c 5 ; a 5, b 1 ; r², r, and R² Error (Own) | Automated test |
| REQ-15 | All x equal: LinReg, LnReg ; QuadraticReg with 2 and CubicReg with 3 different x, also in 5 points | Statistics (p. 31, Own) | Automated test |
| REQ-15 | x = 0: LnReg, PwrReg, RecipReg ; y = −1: PwrReg, ExpReg, expReg ; the same with the frequency 0 | Domain, Domain, Division by 0 ; Domain ; calculated (p. 63, Own) | Automated test |
| REQ-15 | Lists of different length ; empty lists ; FREQ −1 | Dimension mismatch ; Statistics ; Frequency: Enter FREQ≥0 (p. 62 to 65) | Automated test |
| REQ-15 | An error of CALC, clear, then StatVars | Home screen with its entry ; the values of before (Own) | Automated test |
| REQ-15 | After QuadraticReg: x′( in StatVars ; an older x′(1 in the entry ; r in an entry | Missing ; the message Calculate… ; the message Calculate… (Own) | Automated test |
| REQ-15 | After RecipReg: y′(0) ; after LnReg: y′(0) ; after LinReg with a = 0: x′(1) ; after ExpReg: x′(−1) | Division by 0 ; Domain ; Division by 0 ; Domain (Own) | Automated test |
| REQ-15 | c, d, and R² taken into an entry, 2 c, in MATHPRINT and CLASSIC | The name without a mark, and its value (Own) | Automated test |
| REQ-15 | A regression, then 2-VAR STATS of the same lists, StatVars | a, b, r², r of the line behind Σxy, title `2-Var:` (p. 41) | Automated test |
| REQ-15 | Each of the 9 items: setup screen and title | Equation below and title of Own, also with FREQ L3 inside the 16 places | Automated test |
| REQ-15 | RegEQ→ on f(x), CALC ; the setup screen opened again | The values as with NO ; NO is set (p. 40, Own) | Automated test |
| REQ-15 | FIX 2 after ExpReg of p. 40 | `a=9.88` (Own) | Automated test |
| REQ-15 | Setup screen: rows, inverted items, equation, CALC, ↑ | As Measures says, in our own font | Automated test |
| REQ-15 | Every case of the stories 1 to 3 and 9 to 16 | Same screens, except the changes named under Boundaries | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user types the lists of page 40, calculates ExpReg, sees the three printed values, and gets 74.94795299 for y′(5).

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Regressions, Examples of the guidebook for story 17, Own choices of story 17
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-calculate-statistics-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because the guidebook prints digits for only two of the nine regressions; all others come from an own calculation.
- Assumption: The device calculates with 13 digits in each step; this follows from the printed a of p. 40, not from a text.
- Decision: 2026-12-30, the owner takes no readings; the open points are own choices.
- Decision: 2026-12-30, storing into f(x) or g(x) belongs to story 4.
