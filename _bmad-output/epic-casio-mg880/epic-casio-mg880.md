---
type: epic
status: done
title: "Users calculate, play, and make music on a Casio MG-880"
okrs: []
invariants: ["INV-1", "INV-2", "INV-3", "INV-4"]
sources: ["_bmad-output/forge-calculator-models/forge-calculator-models.md"]
companions: ["_bmad-output/epic-casio-mg880/mg880-behaviour.md"]
after: []
refined: true
risk: medium
---

# Users calculate, play, and make music on a Casio MG-880

## Description

Calcseum gets its third model, the Casio MG-880 from 1980: a calculator with an LCD, the game Digital Invader, and a melody mode. It is a simulator and a plugin like the others, and the first model with sound and a high score.

## Outcome

The user calculates, plays the invader game, and plays melodies on the MG-880 as on the original.

## Invariants

- **INV-1 — No foreign material:** The repository shall contain no ROM, no scan, no photo, no video or sound recording of an original, and no code of a remake.
- **INV-2 — Sourced tests:** Each test case for the behaviour of the MG-880 shall name its source from mg880-behaviour.md.
- **INV-3 — Engine without UI:** The engine shall run without a user interface, a sound device, a clock of its own, and global state.
- **INV-4 — Neutral app:** The app shall contain no code for a specific model, except the name of the start model.

## Requirements

<!-- The details are in mg880-behaviour.md. -->

- **REQ-01 — Model:** The app shall offer the MG-880 as the plugin `casio-mg-880` with the name `Casio MG-880`.
- **REQ-02 — Calculation:** WHEN the user presses the calculator keys, the MG-880 shall calculate as the section Calculator describes.
- **REQ-03 — Eight digits:** The MG-880 shall show numbers with at most 8 digits.
- **REQ-04 — Error:** IF a divisor is zero or a result has more integer digits than the display can show, THEN the MG-880 shall show `E`.
- **REQ-05 — Game start:** WHEN the user presses GAME in the position CAL, the MG-880 shall show the high score, `16-30`, and round 1.
- **REQ-06 — Invaders:** WHILE a round runs, the MG-880 shall let 16 invaders advance as the section Game describes.
- **REQ-07 — Aim and fire:** WHEN the user presses AIM or FIRE, the MG-880 shall change the sight or shoot as the section Game describes.
- **REQ-08 — Score:** WHEN a shot hits, the MG-880 shall add the points for the place, and 300 more for a UFO.
- **REQ-09 — UFO:** WHEN the sum of the digits hit in a round reaches a multiple of 10, the MG-880 shall send a UFO as the next invader.
- **REQ-10 — Lost life:** IF an invader passes the last place, THEN the MG-880 shall take a life, show the score, and continue the round with an empty field.
- **REQ-11 — Game over:** IF no life is left or 30 shots end the round early, THEN the MG-880 shall show the round and the score.
- **REQ-12 — Rounds:** WHEN 16 invaders are gone, the MG-880 shall show round and score, and start the next, faster round.
- **REQ-13 — High score:** WHEN a game ends with a new high score, the MG-880 shall keep it, also after the app is closed.
- **REQ-14 — Game sound:** WHEN the user starts a game, fires, hits, clears a round, or loses a life, the MG-880 shall play the tone of the section Sound.
- **REQ-15 — Melody mode:** WHILE the switch is on melody, the MG-880 shall play the note of each pressed note key.
- **REQ-16 — Song:** WHEN the user presses MELODY in this position, the MG-880 shall play its built-in song.
- **REQ-17 — Mute:** WHERE a model has sound, the app shall offer an entry in the context menu that turns the sound off and on.
- **REQ-18 — No sound device:** IF the computer cannot play sound, THEN the MG-880 shall work without sound and without a message.
- **REQ-19 — Switch:** WHEN the user moves the switch to OFF, melody, or CAL, the MG-880 shall change to this mode.
- **REQ-20 — Computer keyboard:** WHEN the user presses a matching computer key, the app shall press the key of the MG-880.
- **REQ-21 — Look:** The app shall show the MG-880 as a vector drawing true to scale, measured from photos, without the logo of the manufacturer.
- **REQ-22 — Only the calculator:** The MG-880 shall appear and be moved, scaled, minimized, and closed as REQ-19 and REQ-20 of epic-hp35-simulator demand.
- **REQ-23 — Package:** The package script shall include the MG-880 in the zip file.

## Story Coverage Matrix

| Story | Chunky Vertical Slice | Requirements Covered | Binding Invariants | OKRs Moved |
| --- | --- | --- | --- | --- |
| **S1** | The game runs in a plain drawing | REQ-01, REQ-05, REQ-06, REQ-07, REQ-08, REQ-09, REQ-10, REQ-11, REQ-12, REQ-13 | INV-1, INV-2, INV-3, INV-4 | none |
| **S2** | The calculator with constant, percent, and memory | REQ-02, REQ-03, REQ-04 | INV-1, INV-2, INV-3, INV-4 | none |
| **S3** | Tones, switch, melody mode, song, and mute | REQ-14, REQ-15, REQ-16, REQ-17, REQ-18, REQ-19 | INV-1, INV-2, INV-3, INV-4 | none |
| **S4** | Look, computer keyboard, and package | REQ-20, REQ-21, REQ-22, REQ-23 | INV-1, INV-2, INV-4 | none |

## Done when

- Every example and observation in mg880-behaviour.md passes as an automated test with its source.
- The replays of the videos give the points that the original shows: 220 in video B and 790 in round 2 of video A.
- All tests of the other models still pass.
- The user calculates, plays a game, and plays the song in the packaged app.

## Boundaries

- Non-goal: an emulator; no ROM of this model is known.
- Non-goal: the SL-880, the MG-770, and other calculators or watches with this game.
- Non-goal: a volume control, recording of melodies, and other songs.
- Non-goal: the automatic power-off and the battery.
- Non-goal: high scores of several players.

## References

- idea — _bmad-output/forge-calculator-models/forge-calculator-models.md, section Locked
- behaviour — _bmad-output/epic-casio-mg880/mg880-behaviour.md
- window — _bmad-output/epic-hp35-simulator/epic-hp35-simulator.md

## Notes

- Decision: 2026-12-23, The third model is the Casio MG-880, with calculator, game, and melody mode, as a simulator.
- Decision: 2026-12-23, Calcseum gets sound, and the context menu turns it off. The original cannot do that.
- Decision: 2026-12-23, The high score stays after the app is closed.
- Decision: 2026-12-23, The drawing is true to scale without the Casio logo. The name in the menu is `Casio MG-880`; because of the space, `--model` needs it in quotation marks.
- Decision: 2026-12-23, If no source shows the speed of the later rounds, it is estimated and marked as an estimate in mg880-behaviour.md. Tests then check only that each round is faster than the one before.
- Decision: 2026-12-23, The game comes before the calculator, because its sources are complete enough and the manual for the calculator is still missing. The user approved this order.
- Decision: 2026-12-23, REQ-10 and the check of the points are corrected after two more videos: a lost life does not start the round anew, and the hits of round 1 in video A give 610 by their places, not 600.
- Decision: 2026-12-23, REQ-14 names no tone for aiming any more, but one for the start of a game: in video A, none of 13 changes of the sight has a tone. The user approved it.
- Decision: 2026-12-23, The switch (REQ-19) moves from story 4 to story 3, because the melody mode cannot be reached without it. Story 4 draws it true to scale.
- Decision: 2026-12-23, The calculator follows the manuals of the SL-880, the H-1, and the CQ-1, because no manual of the MG-880 was found. Where they contradict each other, the older ones with 8 digits count. The user approved the own choices in mg880-behaviour.md.
- Decision: 2026-12-23, The user checked the packaged app (look, dragging and scaling, a round from the computer keyboard), found everything in order, and the epic was closed. There was no retrospective.
