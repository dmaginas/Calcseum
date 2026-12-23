---
id: 2
type: story
title: "Users calculate on an MG-880"
parent: epic-casio-mg880
covers: [REQ-02, REQ-03, REQ-04]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-casio-mg880/mg880-behaviour.md]
after: [1]
refined: true
hitl: false
risk: medium
---

# Users calculate on an MG-880

## Description

The MG-880 calculates with 8 digits, constant, percent, and memory. The manuals of the SL-880, the H-1, and the CQ-1 are the sources, because no manual of the MG-880 was found.

## Requirements

- **REQ-02 — Calculation:** WHEN the user presses the calculator keys, the MG-880 shall calculate as the section Calculator describes.
- **REQ-03 — Eight digits:** The MG-880 shall show numbers with at most 8 digits.
- **REQ-04 — Error:** IF a divisor is zero or a result has more integer digits than the display can show, THEN the MG-880 shall show `E`.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: The rules of the game, the high score, and the other models.
- Not in this story: sound, melody mode, the look true to scale, the switch, and further computer keys. The mouse presses all keys.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-02 | Every row of the table in the section Calculator | The listed displays | Automated test |
| REQ-02 | 23 + + , then 12 = | The sign K from the second + on; it goes out with another operation key, C, or AC | Automated test |
| REQ-02 | 100 × 5 % + , then 7 | 105. , then a new number 7. | Automated test |
| REQ-02 | 2 + 3 C C 4 = | 4. : the second C clears the calculation too | Automated test |
| REQ-02 | 5 M+ , C, MR; then AC, MR | 5. with the sign M; then 0. without it | Automated test |
| REQ-03 | 123456789; 1 . 2 . 3; 007; . 5 | 12345678. ; 1.23 ; 7. ; 0.5 | Automated test |
| REQ-03 | 2 ÷ 3 = ; 1 ÷ 3 × 3 = ; 0 − 2 ÷ 3 = | 0.6666666 ; 0.9999999 ; −0.666666 | Automated test |
| REQ-04 | 6 ÷ 0 = | `E` and 0. | Automated test |
| REQ-04 | 99999999 + 1 = ; 12345678 × 100 = | `E` and 1. ; `E` and 12.34567 | Automated test |
| REQ-04 | 0 − 9999999 − 1 = | `E` and −0.1 | Automated test |
| REQ-04 | 99999999 M+ , then 1 M+ | `E` | Automated test |
| REQ-04 | `E` is shown; each key | Only AC works, and shows 0. | Automated test |
| REQ-02 | 5 M+ , 2 + , GAME | The game starts; AC leads back to 0. | Automated test |
| REQ-02 | . and + during a round | They aim and fire, and do not calculate | Automated test |
| REQ-02 | The manual examples in the packaged app, by mouse | The listed displays, with the signs K and M | Once in the app |
| INV-3 | The engine | No user interface, clock, or static state | Review |
| INV-1 | The files of the story | No picture or text of a manual | Review |

Verify: The examples of the section Calculator show the listed values.

## References

- parent — _bmad-output/epic-casio-mg880/epic-casio-mg880.md
- behaviour — _bmad-output/epic-casio-mg880/mg880-behaviour.md, section Calculator
- game — _bmad-output/epic-casio-mg880/tickets/story-users-play-the-invader-game-of-an-mg-880.md

## Notes

- Risk: medium, because no source shows the calculator of the MG-880 itself.
- If a manual of the MG-880 turns up later, it ranks above the other manuals, and the examples are checked against it.
- Decision: 2026-12-23, AC clears the memory, as on the H-1 with the same keys. The SL-880 keeps it. No source shows it for the MG-880; the user approved it.
- Decision: 2026-12-23, Only AC ends an error, as on the H-1 and the CQ-1. On the SL-880, C continues. No source shows it for the MG-880; the user approved it.
- Decision: 2026-12-23, A negative number has 7 digits, as on the H-1 and the CQ-1. No source shows it for the MG-880; the user approved it.
- Decision: 2026-12-23, The signs K and M appear as on the SL-880. No source shows it for the MG-880; the user approved it.
- Decision: 2026-12-23, The own choices for the calculator in mg880-behaviour.md apply. No source shows it for the MG-880; the user approved it.
