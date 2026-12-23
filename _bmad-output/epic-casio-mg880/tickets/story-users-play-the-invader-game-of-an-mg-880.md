---
id: 1
type: story
title: "Users play the invader game of an MG-880"
parent: epic-casio-mg880
covers: [REQ-01, REQ-05, REQ-06, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-12, REQ-13]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-casio-mg880/mg880-behaviour.md]
after: []
refined: true
hitl: false
risk: medium
---

# Users play the invader game of an MG-880

## Description

The MG-880 is the third plugin, with a plain drawing, and plays its game with rounds, UFOs, lives, and a high score that stays.

## Requirements

- **REQ-01 — Model:** The app shall offer the MG-880 as the plugin `casio-mg-880` with the name `Casio MG-880`.
- **REQ-05 — Game start:** WHEN the user presses GAME in the position CAL, the MG-880 shall show the high score, `16-30`, and round 1.
- **REQ-06 — Invaders:** WHILE a round runs, the MG-880 shall let 16 invaders advance as the section Game describes.
- **REQ-07 — Aim and fire:** WHEN the user presses AIM or FIRE, the MG-880 shall change the sight or shoot as the section Game describes.
- **REQ-08 — Score:** WHEN a shot hits, the MG-880 shall add the points for the place, and 300 more for a UFO.
- **REQ-09 — UFO:** WHEN the sum of the digits hit in a round reaches a multiple of 10, the MG-880 shall send a UFO as the next invader.
- **REQ-10 — Lost life:** IF an invader passes the last place, THEN the MG-880 shall take a life, show the score, and continue the round with an empty field.
- **REQ-11 — Game over:** IF no life is left or 30 shots end the round early, THEN the MG-880 shall show the round and the score.
- **REQ-12 — Rounds:** WHEN 16 invaders are gone, the MG-880 shall show round and score, and start the next, faster round.
- **REQ-13 — High score:** WHEN a game ends with a new high score, the MG-880 shall keep it, also after the app is closed.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: Look and behaviour of the HP-35 and the Datamath.
- Not in this story: calculating, sound, melody mode, the look true to scale, and the switch. The calculator keys do nothing yet, and the display shows `0.` before GAME.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-01 | The app with three plugins | The menu and `--model "Casio MG-880"` offer the MG-880; its files lie in `plugins/casio-mg-880` | Automated test; start of the app |
| REQ-05 | GAME, no high score yet | `000000`, then `16-30`, about 2 s each, then sight 0, three bars, and one invader | Automated test |
| REQ-06 | Round 1, no key pressed | A new invader on the right every 1.18 s; the field moves left | Automated test with simulated time |
| REQ-06 | The 16th invader has come | Empty places follow and the rest moves on | Automated test |
| REQ-07 | AIM eleven times | The sight shows 1 to 9, `n`, 0 | Automated test |
| REQ-07 | FIRE with 05041 in the field and sight 0 | 5041: the left one goes, and the field closes | Automated test |
| REQ-07 | FIRE without an equal invader | Nothing goes; the shot counts | Automated test |
| REQ-08 | Replay of video B | 220 points | Automated test |
| REQ-08, REQ-09 | Replay of round 2 of video A | 790 points; the UFO comes after 5, 7, 8 | Automated test |
| REQ-08 | The same place in stage 2 | 20 to 100 points | Automated test |
| REQ-09 | The sum is a multiple of 10 after the 16th invader | No UFO | Automated test |
| REQ-10 | The field is full and the next step is due | The score for 2 s, one bar less, an empty field; the invaders not hit yet still come; the sum stays | Automated test |
| REQ-11 | The third life is lost, or the 30th shot is fired with invaders left | `GAME OVER` and `1-000220`, until AC or GAME | Automated test |
| REQ-12 | Round 1 is cleared | `1-` and the score for 2 s, then round 2 with three lives, 16 invaders, 30 shots | Automated test |
| REQ-12 | Rounds 1 to 9 of both stages | The steps have the times of the section Speed; stage 2 has 5 places; stage 1 follows stage 2 | Automated test |
| REQ-13 | A game ends with a new high score; the app is closed and started | GAME shows it first; a lower score does not replace it | Automated test; once in the app |
| REQ-13 | The file with the high score is missing, damaged, or cannot be written | The game runs, with the high score 000000 or the last one known | Automated test |
| INV-3 | The engine | No user interface, clock, or static state; invaders come from a source of random digits that tests replace | Review; automated test |
| INV-1 | The files of the story | No picture, recording, manual, or code of a remake | Review |

Verify: The start shows 000000, 16-30, and round 1; the replays of the videos give 220 points and, from 600 on, 1390; the high score is there after a restart of the app.

## References

- parent — _bmad-output/epic-casio-mg880/epic-casio-mg880.md
- behaviour — _bmad-output/epic-casio-mg880/mg880-behaviour.md, sections Game, Speed, and Replays
- plugin folder — _bmad-output/epic-datamath-plugins/tickets/story-users-find-each-plugin-in-its-own-folder.md

## Notes

- The drawing is plain but has all 23 keys at their places, so that the game can be played with the mouse. The computer keys `.` and `+` already work as AIM and FIRE.
- Decision: 2026-12-23, A step that is due at the moment of a shot comes before the shot. No source shows it; the user approved it.
- Decision: 2026-12-23, Stage 2 has the same speeds as stage 1. No source shows it; the user approved it.
- Decision: 2026-12-23, After the 30th shot the game ends only if invaders are left. No source shows it; the user approved it.
- Decision: 2026-12-23, The high score lies in a small file in the user's profile, beside the file with the last model. No source shows it; the user approved it.
