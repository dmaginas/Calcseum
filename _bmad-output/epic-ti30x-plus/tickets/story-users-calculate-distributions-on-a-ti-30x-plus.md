---
id: 19
type: story
title: "Users calculate distributions on a TI-30X Plus"
parent: epic-ti30x-plus
covers: [REQ-17]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-ti30x-plus/ti30x-behaviour.md]
after: [16, 20]
refined: true
hitl: false
risk: medium
---

# Users calculate distributions on a TI-30X Plus

## Description

The user calculates the normal, binomial, and Poisson distribution for one value, a list, or all values, from the tab DISTR.

## Requirements

- **REQ-17 — Open a page:** WHEN the user takes an item of DISTR, the TI-30X Plus shall show its first page with the default values.
- **REQ-17 — Normal density:** WHEN the user calculates Normalpdf, the TI-30X Plus shall show the density at x.
- **REQ-17 — Normal probability:** WHEN the user calculates Normalcdf, the TI-30X Plus shall show the probability between the two bounds.
- **REQ-17 — Inverse:** WHEN the user calculates invNormal, the TI-30X Plus shall show the x whose left area is given.
- **REQ-17 — Binomial:** WHEN the user calculates Binomialpdf or Binomialcdf, the TI-30X Plus shall give the probability of exactly or of at most x successes.
- **REQ-17 — Poisson:** WHEN the user calculates Poissonpdf or Poissoncdf, the TI-30X Plus shall give the probability of exactly or of at most x events.
- **REQ-17 — One value:** WHEN a single value was calculated, the TI-30X Plus shall show it with a choice of variables to store it.
- **REQ-17 — Store:** WHEN the user presses enter on DONE with a variable set, the TI-30X Plus shall store the value into it.
- **REQ-17 — List:** WHEN the user calculates with LIST, the TI-30X Plus shall put one value for each element of xLIST into SAVE TO.
- **REQ-17 — All:** WHEN the user calculates with ALL, the TI-30X Plus shall put the values for 0 to n into SAVE TO.
- **REQ-17 — Follow:** WHEN a distribution filled a list, the TI-30X Plus shall calculate every list again whose formula depends on it.
- **REQ-17 — Leave:** WHEN the user leaves a page with clear or 2nd [quit], the TI-30X Plus shall keep all lists.
- **REQ-17 — Wrong input:** IF a field is outside its condition, THEN the TI-30X Plus shall show the message of the section Distributions.
- **REQ-17 — Protected list:** IF the list of SAVE TO has a formula, THEN the TI-30X Plus shall show Formula.
- **REQ-17 — Kept after an error:** IF a distribution gives an error, THEN the TI-30X Plus shall keep all lists.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the other models, the app, and the screens of the stories 1 to 3, 9 to 18, and 20, except that the items of DISTR now open their pages.
- Not in this story: the kept lists after the app is closed (6); the true look (7).

## Verification

"Examples" is the table Examples of the guidebook for story 19. "Values" is the table Values of an own calculation. "Own" is the section Own choices of story 19. "Measures" is the section Measures of the distributions. Default settings and empty lists apply unless a row names others.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-17 | Every row of Examples, then the sum of L2 into t | The listed screens ; SUM OF LIST=0.0758915335… (p. 41) | Automated test |
| REQ-17 | Every row of Values | The listed value, all 13 digits | Automated test |
| REQ-17 | invNormal with area 0 ; with the default values | −1E99 ; 1E99 (Own) | Automated test |
| REQ-17 | Each item of DISTR | Its pages with the default values (p. 32, 33, Own) | Automated test |
| REQ-17 | VALUE with y set, DONE ; with No, DONE | The value is in y ; no variable changes (p. 11, Own) | Automated test |
| REQ-17 | Binomialpdf with ALL, n 49 ; n 50 | 50 elements ; TRIALS: Enter 0≤n≤49 (p. 65) | Automated test |
| REQ-17 | Binomialpdf with SINGLE, n 50 ; n 10001 | A value ; Break (Own) | Automated test |
| REQ-17 | Binomial with x 5, n 4 ; p 0 ; p 1 | 0 and 1 ; all on 0 ; all on n (Own) | Automated test |
| REQ-17 | LOWERbnd 2, UPPERbnd 1 ; both 1 | Bounds: Enter LOWER≤UPPER (p. 62) ; 0 | Automated test |
| REQ-17 | area −0.1 and 1.1 ; sigma 0 and −1 | Enter 0≤area≤1 ; Enter sigma>0 (p. 63) | Automated test |
| REQ-17 | TRIALS 2.5 ; x −1 ; L1 = 1, 0.5 with LIST | Input must be non-negative Integer (p. 64) | Automated test |
| REQ-17 | Poisson with mu 0 ; p 1.1 | Mean: Enter mu>0 (p. 64) ; Probability: Enter 0≤p≤1 (p. 65) | Automated test |
| REQ-17 | An empty field ; several errors at once | Syntax ; the first one of the order (Own) | Automated test |
| REQ-17 | LIST with an empty xLIST | List Dimension 1≤dim(list)≤50 (Own) | Automated test |
| REQ-17 | SAVE TO a list with a formula | Formula ; the list and the formula stay (Own) | Automated test |
| REQ-17 | L3 = 2L2, then LIST into L2 | L3 has the doubled values (p. 46, Own) | Automated test |
| REQ-17 | SAVE TO the list of xLIST | The values replace the elements (Own) | Automated test |
| REQ-17 | An error, then clear | The page with all of its texts ; all lists as before (Own) | Automated test |
| REQ-17 | ▲ and ▼ over all pages ; ◀ ▶ in the row x: | As Own says ; the item is set at once (p. 41) | Automated test |
| REQ-17 | Each page: clear ; 2nd [quit] | The home screen with its entry, all lists as before (Own) | Automated test |
| REQ-17 | A value and a list, then ans, the history, and StatVars | All as before (Own) | Automated test |
| REQ-17 | The pages | As Measures says, in our own font | Automated test |
| REQ-17 | Every case of the stories 1 to 3, 9 to 18, and 20 | Same screens, except that DISTR now works | Automated test |
| INV-1 | The files of the story | No picture, photo, or page of the guidebook | Review |

Verify: The user types 3, 6, and 9 into L1, calculates Binomialpdf with 20 trials and 0.6 into L2, sums L2 into t, and sees the values of page 41.

## References

- parent — _bmad-output/epic-ti30x-plus/epic-ti30x-plus.md, section Requirements
- behaviour — _bmad-output/epic-ti30x-plus/ti30x-behaviour.md, sections Distributions, Examples of the guidebook for story 19, Own choices of story 19
- previous — _bmad-output/epic-ti30x-plus/tickets/story-users-sort-fill-and-sum-lists-on-a-ti-30x-plus.md

## Notes

- Risk: medium, because the guidebook shows only the pages of Binomialpdf with LIST and no page with a single value, and because the tails need more digits than the result.
- Decision: 2026-12-30, the owner takes no readings; the open points are own choices.
- Decision: 2026-12-31, the owner approved this ticket, the own choices of story 19, and that the story is not split.
