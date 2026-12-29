---
id: 8
type: story
title: "Users hear a Casio CFX-400 in the browser"
parent: epic-casio-cfx400
covers: [REQ-11, REQ-12, REQ-13, REQ-15, REQ-19, REQ-24, REQ-26]
invariants: [INV-1, INV-2, INV-3, INV-4]
context: [_bmad-output/epic-casio-cfx400/cfx400-behaviour.md]
after: [6]
refined: true
hitl: true
risk: medium
---

# Users hear a Casio CFX-400 in the browser

## Description

The web CFX-400 sounds its alarm, its hourly signal, its demonstration, and the beeps of its stopwatch while its page is visible. The menu entry `Sound` mutes it. A person listens on a computer and on a phone.

## Requirements

- **REQ-24 — Same tones:** The web CFX-400 shall play the tones of cfx400-behaviour.md, section Alarm and sounds, with the pitch and lengths of the desktop app.
- **REQ-11 — Alarm:** WHEN the shown time runs into the alarm minute with the alarm on, the web CFX-400 shall sound the alarm for 20 s.
- **REQ-11 — After silence:** WHEN an alarm begins more than 30 s after the last tone or key, the web CFX-400 shall sound it from its start.
- **REQ-11 — Stop:** WHEN the user presses a key or button while the alarm sounds, the web CFX-400 shall end the alarm at once.
- **REQ-11 — Before the first action:** IF the browser allows no sound when an alarm begins, THEN the web CFX-400 shall show no message.
- **REQ-11 — Allowed meanwhile:** WHEN the browser allows sound during a running alarm, the web CFX-400 shall sound only the rest of its 20 s.
- **REQ-11 — Ended unheard:** IF a key ends an alarm that the browser kept silent, THEN the web CFX-400 shall play nothing of it later.
- **REQ-12 — Signal:** WHEN the shown time runs into a full hour with the signal on, the web CFX-400 shall sound one beep of 0.1 s.
- **REQ-13 — Page hidden:** WHEN the page becomes hidden, the web CFX-400 shall end its sound at once.
- **REQ-13 — Missed:** IF an alarm or a full hour falls into the time of a hidden page, THEN the web CFX-400 shall sound neither, also not later.
- **REQ-13 — Page visible again:** WHEN the page is visible again within the 20 s of an alarm that began before, the web CFX-400 shall sound its rest.
- **REQ-15 — Demonstration:** WHILE the user holds A in the alarm mode by mouse, touch, or computer keyboard, the web CFX-400 shall sound the alarm.
- **REQ-15 — Stopwatch:** WHEN the user starts or stops the stopwatch, the web CFX-400 shall beep for 0.05 s.
- **REQ-19 — Menu entry:** WHILE the CFX-400 is shown, the menu shall offer the entry `Sound` with a check mark that shows its state.
- **REQ-19 — Sound off:** WHEN the user turns the sound off, the web CFX-400 shall end its sound at once.
- **REQ-19 — Same displays:** WHILE the sound is off, the web CFX-400 shall show the same displays as with sound.
- **REQ-19 — Sound on:** WHEN the user turns the sound on during an alarm, the web CFX-400 shall sound its rest.
- **REQ-19 — Common choice:** The web CFX-400 shall use and store the choice for the sound that all models of `calcseum-models` share.
- **REQ-26 — No sound output:** IF the browser cannot play sound, THEN the web CFX-400 shall work silently, without a message.
- **REQ-24 — Documents:** The documents of both repositories shall describe the sound of the web CFX-400 and its limits, in place of "no sound yet".

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI), `INV-4` (Neutral app)
- Must not change: the displays and the kept state of the web CFX-400, what the MG-880 and the HP 48GX play, the messages between app and model, the web app of Calcseum except its documents, the desktop app, and `tests/cases`.
- Not in this story: a volume control, a notification of the system, sound on a hidden page, and keeping the screen of a phone on.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-11, REQ-24 | Alarm 10:01 on; time runs from 10:00 to 10:01:20 | 80 beeps of 2048 Hz, 0.125 s each, in 20 s; then silence | Browser test with a recording output, source manual p. 3 and own choice |
| REQ-11 | The same, the last key 60 s before the alarm | The alarm from its start | Browser test, source own choice |
| REQ-11 | `5` in the scientific mode while the alarm sounds | Silence at once; display unchanged | Browser test, source manual and own choice |
| REQ-11 | Sound refused until 5 s after the start of the alarm | No message; then the rest of 15 s | Browser test, source own choice |
| REQ-11 | Sound refused; a key ends the alarm and lets the browser allow sound | Nothing of the alarm is played | Browser test, source own choice |
| REQ-12 | Signal on; 9:59:59 to 10:00:00; the same with an alarm at 10:00 | One beep of 0.1 s; only the alarm | Browser test, source manual and own choice |
| REQ-13 | Page hidden from 10:00:50 to 10:01:10 with an alarm at 10:01 | Silence, also after the return | Browser test, source own choice |
| REQ-13 | Page hidden 5 s after the start of the alarm, for 5 s; for 30 s | Silence, then the rest of 10 s; silence | Browser test, source own choice |
| REQ-15 | A held for 3 s in the alarm mode, by mouse, touch, and computer keyboard | The alarm for 3 s, then silence | Browser test, source manual p. 3 |
| REQ-15 | A twice, then L in the stopwatch mode | A beep of 0.05 s each; none | Browser test, source manual and own choice |
| REQ-19 | `Sound` off during the alarm; on again after 5 s | Silence at once; the rest | Browser test, source own choice |
| REQ-19 | `Sound` off; reload; change to the MG-880 | No check mark in both; nothing is played | Browser test |
| REQ-26 | No Web Audio API; an output that fails | The same displays; no message and no error | Browser test |
| MG-880, HP 48GX | Their sound tests | Pass with unchanged expectations | Existing tests |
| REQ-24 | READMEs of both repositories, the guide, cfx400-behaviour.md | They describe the sound and the limits below; "no sound yet" is gone | Review |
| INV-1, INV-3, INV-4 | The files of the story | No recording; the engine only reports tones; no CFX-400 code in the web app | Review |

Verify: On a computer and a phone, a person hears the alarm at its time for 20 s, also after a minute without a key or a tone; in a hidden tab and muted, it is silent.

## References

- parent — _bmad-output/epic-casio-cfx400/epic-casio-cfx400.md, section Requirements
- behaviour — _bmad-output/epic-casio-cfx400/cfx400-behaviour.md, sections Daily alarm and hourly signal, Alarm and sounds, Stopwatch and light, Web version
- desktop — _bmad-output/epic-casio-cfx400/tickets/story-users-wake-to-the-alarm-of-a-casio-cfx-400.md
- sound of a web model — <https://github.com/dmaginas/calcseum-models/blob/main/docs/guide.md>, section Sound
- pattern — _bmad-output/epic-hp-48gx/tickets/story-users-hear-the-hp-48gx-in-the-browser.md

## Notes

- Built in `calcseum-models`; in Calcseum, only documents change. Push Calcseum first, as before.
- The person's steps: hear the alarm, the signal, the demonstration, and the beeps on a computer and a phone. On the phone, set the alarm, wait at least a minute without touching it, and keep the screen on.
- Risk: medium, because a missed alarm is what the user notices, and browsers differ in when they allow sound.
- From the code: the engine already reports all its tones and the rest of a running alarm. The page does not play them yet.
- From the code: the shared output pauses after 30 s of silence, and a tone that waits for the browser starts from its beginning. An alarm comes without a key, so both cases need care. A change of `shared/sound` must leave the other models as they are.
- Unproven: whether an iPhone lets a paused output start again without a new touch. The person's check on a phone decides it.
- Limits for the documents: after loading, the alarm can stay silent until the first click, touch, or key; a phone that turns its screen off, and a window that the browser counts as hidden, sound nothing; an iPhone set to silent stays silent.
- Decision: 2026-12-29, An alarm that the browser keeps silent after a reload shows no hint; only the documents explain it. The user decided it.
- Decision: 2026-12-29, At the return to the page within the 20 s of an alarm that began before, its rest is heard. The user decided it.
