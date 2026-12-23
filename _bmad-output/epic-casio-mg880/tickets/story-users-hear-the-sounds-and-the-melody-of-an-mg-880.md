---
id: 3
type: story
title: "Users hear the sounds and the melody of an MG-880"
parent: epic-casio-mg880
covers: [REQ-14, REQ-15, REQ-16, REQ-17, REQ-18, REQ-19]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-casio-mg880/mg880-behaviour.md]
after: [1, 2]
refined: true
hitl: true
risk: medium
---

# Users hear the sounds and the melody of an MG-880

## Description

The game has its tones, the switch leads to the melody mode, which plays notes and the built-in song, and the context menu turns the sound off. A person listens at the end.

## Requirements

- **REQ-14 — Game sound:** WHEN the user starts a game, fires, hits, clears a round, or loses a life, the MG-880 shall play the tone of the section Sound.
- **REQ-15 — Melody mode:** WHILE the switch is on melody, the MG-880 shall play the note of each pressed note key.
- **REQ-16 — Song:** WHEN the user presses MELODY in this position, the MG-880 shall play its built-in song.
- **REQ-17 — Mute:** WHERE a model has sound, the app shall offer an entry in the context menu that turns the sound off and on.
- **REQ-18 — No sound device:** IF the computer cannot play sound, THEN the MG-880 shall work without sound and without a message.
- **REQ-19 — Switch:** WHEN the user moves the switch to OFF, melody, or CAL, the MG-880 shall change to this mode.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: the calculator and the game except the two corrections in the Notes, and the HP-35 and the Datamath, which have no sound entry in the menu.
- Not in this story: the look true to scale, also of the switch, and further computer keys (story 4); a volume control and other songs.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-14 | GAME, a hit, a shot without an equal invader, a UFO, a cleared round, a lost life, `GAME OVER` after the last life and after the 30th shot | The tone of each row of the table in the section Sound, with pitch and length | Automated test on the tones that the engine reports |
| REQ-14 | AIM, and calculating in the position CAL | No tone | Automated test |
| Correction | A shot without an equal invader | The display is dark for 0.1 s, and the time for the step stands still | Automated test |
| REQ-15 | Each of the eleven note keys, held and released | Its note of the section Melody mode, until the key goes up | Automated test; by mouse, the point also by a held computer key |
| REQ-15 | A key held for 0.5 s, 0.8 s, and longer | The note fades in steps to 30 % and stays there until the key goes up | Automated test |
| REQ-15 | 1 to 8, one after the other | The scale; the display shows `12345678.` | Automated test |
| REQ-15 | A second note key while the first is held | Only the new note, also after the second key goes up | Automated test |
| REQ-15 | Each other key but MELODY | A blip, and the key calculates | Automated test |
| REQ-15 | `E` in the melody mode, then each key | Notes and blips, MELODY does nothing; only AC and OFF end `E` | Automated test |
| REQ-16 | MELODY | The 64 beats of the section Melody mode, then again from the start; the display shows only three bars at the right end | Automated test with simulated time |
| REQ-16 | MELODY, AC, a note key, or the switch during the song | The song stops, and the display shows `0.`, or the digit of the note key | Automated test |
| REQ-16 | Each other key during the song | Nothing changes | Automated test |
| REQ-14, REQ-16 | AC, the switch, another model, or closing the app during a tone | Silence at once | Automated test |
| REQ-17 | The menu of the MG-880; sound off; a game and the song | The entry `Sound` shows the state; a running tone ends; nothing sounds; the display behaves as with sound | Automated test |
| REQ-17 | The menu of the HP-35 and the Datamath | No entry for sound | Automated test |
| REQ-17 | The file with the setting is missing, damaged, or cannot be written | Sound on, or the last choice; no message | Automated test |
| REQ-17 | Sound off, then another model or a new start of the app | The sound is still off | Automated test |
| REQ-18 | A sound output that fails at the start or while a tone plays | The MG-880 works, without a message | Automated test |
| REQ-19 | OFF, then melody, then CAL | A dark display and no reaction to keys; then `0.`; then CAL with the number kept | Automated test |
| REQ-19 | `2` `+` in one of the positions melody and CAL, then the other, `3` `=` | `5.` | Automated test |
| REQ-19 | `5` M+ , OFF, on again, MR | `0.`; the high score is still there | Automated test |
| Correction | `5` M+ , GAME, then the switch to melody, MR | No sign M from GAME on; `0.` | Automated test |
| REQ-19 | The switch during a game | The game ends without a new high score, and the display shows `0.` | Automated test |
| REQ-14, REQ-15, REQ-16 | A person plays a round, the scale, and the song | It sounds like video A, without clicks, and without a delay that disturbs | Once in the package, by the user |
| INV-3 | The engine | No sound device, clock, or static state; it only reports tones | Review; automated test |
| INV-4 | The app | The entry for sound names no model | Review |
| INV-1 | The files of the story | No recording; tones are calculated | Review |

Verify: The game plays a tone at each shot, the keys play a scale, the blue key plays the song, and the menu silences all of it.

## References

- parent — _bmad-output/epic-casio-mg880/epic-casio-mg880.md
- behaviour — _bmad-output/epic-casio-mg880/mg880-behaviour.md, sections Sound, Melody mode, and Game
- calculator — _bmad-output/epic-casio-mg880/tickets/story-users-calculate-on-an-mg-880.md

## Notes

- A person listens at the end, because no test can judge the sound.
- The test `GameEndsTheCalculationAndAllClearLeadsBack` of story 2 expects the sign M during a game and changes with the correction.
- If the sound needs a new library, its licence goes into the package.
- For story 4: its further computer keys must also hold notes in the melody mode.
- Risk: medium. It is the first sound of the app, and the plugin interface changes for all models.
- Decision: 2026-12-23, Correction of story 1: a shot that hits nothing also darkens the display for 0.1 s (video A 54.3 and 91.7). The user approved it.
- Decision: 2026-12-23, Correction of story 2: the start of a game clears the memory (collector page). The own choice "the memory stays until AC" was wrong. The user approved it.
- Decision: 2026-12-23, The switch moves from story 4 to this one, plainly drawn. Without it, the melody mode cannot be reached. The user approved it.
- Decision: 2026-12-23, The app keeps "sound off" for all models and after a restart. The user approved it.
- Decision: 2026-12-23, MELODY, AC, a note key, and the switch stop the song; a note key then plays its note. No source shows how the song stops; the user approved it.
- Decision: 2026-12-23, In CAL, the calculator keys are silent. The blip of the other keys in the melody mode is 1088 Hz for 0.03 s. No source shows the silence or the pitch; the user approved both.
- Decision: 2026-12-23, After the 30th shot, `GAME OVER` has the same tone as after the last life. No source shows it; the user approved it.
- Decision: 2026-12-23, The own choices for sound and melody mode in mg880-behaviour.md apply. No source shows these cases; the user approved them.
