---
title: 'Users hear a Casio CFX-400 in the browser'
type: feature
ticket: '8'
created: '2026-12-29'
status: built
baseline_revision: '0e9ff21e3df04d884d9d908b1887af4ddb53374b'
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-casio-cfx400/cfx400-behaviour.md', '_bmad-output/epic-casio-cfx400/tickets/story-users-hear-a-casio-cfx-400-in-the-browser.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-11, REQ-12, REQ-13, REQ-15, REQ-19, REQ-24, REQ-26, INV-1, INV-2, INV-3, INV-4

**Problem:** The engine of the web CFX-400 reports its tones, but the page plays none, and the menu has no entry for the sound.

**Approach:** The page plays the tones with the shared sound output, also when an alarm comes long after the last key or before the browser allows sound. The menu gets the entry `Sound`. In Calcseum, only documents change.

## Boundaries & Constraints

**Always:**
- INV-1: calculated tones, no recording.
- INV-2: each test names its source, the manual or an own choice of cfx400-behaviour.md.
- INV-3: the engine knows no page and no sound device; it stays unchanged.
- INV-4: no code for the CFX-400 in `web/src`.
- A hidden page and a sound that is off play nothing. The displays are the same with and without sound.
- The choice is the common one, `calcseum-models.sound`.

**Never:**
- Changes to what the MG-880 and the HP 48GX play, to existing methods of `SoundOutput`, to the messages, the kept state, the desktop app, or `tests/cases`.
- A volume control, a notification, a hint about blocked sound, a sound on a hidden page, a screen kept on.

## I/O & Edge-Case Matrix

The time starts at 10:00; the alarm is at 10:01 and on, unless the row says otherwise.

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-11, REQ-24 | Alarm | run to 10:01:20 | 80 beeps of 2048 Hz, 0.125 s each, in 20 s; then silence | none |
| REQ-11 | After silence | last key and tone 60 s before | the alarm from its start | none |
| REQ-11 | Stop | `5` in the scientific mode during the alarm | silence at once; same display | none |
| REQ-11 | Allowed meanwhile | refused; allowed by a click on the case 5 s after the start | only the rest of 15 s | no message |
| REQ-11 | Ended unheard | refused; a key ends the alarm and lets the browser allow sound | nothing of it is played | none |
| REQ-12 | Signal | on; 9:59:59 to 10:00:00 | one beep of 0.1 s | none |
| REQ-12 | Signal and alarm | both at 10:00 | only the alarm | none |
| REQ-13 | Missed | hidden from 10:00:50 to 10:01:10 | silence, also after the return | none |
| REQ-13 | Hidden in the alarm | from 5 s after its start, for 5 s; for 30 s | silence, then the rest of 10 s; silence | none |
| REQ-15 | Demonstration | A held 3 s in the alarm mode: mouse, touch, computer key | the alarm for 3 s, then silence | none |
| REQ-15 | Stopwatch | A, A, L | 0.05 s, 0.05 s, nothing | none |
| REQ-19 | Off and on | off during the alarm; on 5 s later | silence at once; the rest | none |
| REQ-19 | Kept choice | off; reload; change to the MG-880 | no check mark in both; nothing is played | none |
| REQ-26 | No output | no `AudioContext`; a constructor that throws | same displays | no message, no error |

</frozen-after-approval>

## Code Map

All in `../calcseum-models` unless noted. `M` = `models/cfx-400`.

- `M/Cfx400.svelte` -- the page: `new Cfx400Watch(…)` gets no `onTone` yet; `followVisibility`, `passTime`, `advance` (each frame), `press`, `release`, and the pointer and computer key handlers are the places to connect
- `M/cfx400-watch.ts` -- read only: `onTone(tone)` reports each new tone, `silence` when a key, a release, or a jump ends one, nothing at a natural end; `currentTone` is the rest of the alarm or the demonstration, else `silence`
- `M/cfx400-tones.ts` -- read only: the tones
- `shared/sound/sound-output.ts` -- `play`, `stop` (also discards a waiting tone), `open` (asks the browser again, without a tone). It suspends after 30 s of silence; `play` resumes it. A waiting tone starts from its beginning
- `shared/sound/{sound-choice,fake-audio}.ts` -- the choice; a fake that records, with `isAllowed`, `isBroken`, `sounds`, `hear()`
- `models/mg-880/{main.ts,Mg880.svelte,sound.e2e.ts}` -- the pattern for the menu entry, `turnSound`, and the browser tests, among them refused, missing, and broken output
- `M/page.ts` -- `openWithClock`, `setHidden`, `holdButton`, `clickAt`, `focusModel`; `M/operation.e2e.ts:23` expects version 1.0.0 and no `Sound`
- Calcseum: `README.md` lines 9, 354, 402, 412–420; `cfx400-behaviour.md`, Web version. The unit tests of `web` read this README

## Tasks & Acceptance

**Execution:**
- [x] 1. `shared/sound/sound-output.ts`, its test -- a read-only `isRunning`: the browser plays now -- the only change in `shared`
- [x] 2. `M/watch-sound.ts`, `M/watch-sound.test.ts` -- the class of the Design Notes -- the rules of the waiting alarm, testable without a page
- [x] 3. `M/Cfx400.svelte`, `M/main.ts` -- connect it; entry `Sound`; version 1.1.0; remove "no sound yet" -- the model
- [x] 4. `M/page.ts`, `M/sound.e2e.ts`, `M/operation.e2e.ts` -- one browser test for each row of the matrix; label, version, and menu of the existing test -- proof
- [x] 5. `M/README.md` (section Sound, limits, file table), `README.md` (lines 15 and 20), `docs/guide.md` (Sound: the CFX-400 as an example, and what to do with a tone that comes without a key) -- documents
- [x] 6. Calcseum: `README.md`, `cfx400-behaviour.md` (Web version, with the own choices below) -- documents

**Acceptance Criteria:**
- REQ-24: The documents shall name the limits: after loading, silence is possible until the first click, touch, or key on the watch; a phone with its screen off and a window that counts as hidden sound nothing; an iPhone set to silent stays silent.
- REQ-24: `grep -ri "no sound yet\|without sound for now"` shall find nothing about the CFX-400 in either repository, outside of `_bmad-output/**/tickets`.
- MG-880, HP 48GX: Their sound tests shall pass unchanged.
- INV-4: `git diff` of Calcseum shall show only documents.

## Implementation Notes

- Baseline of `calcseum-models`: bfbf8b9812bc37143eb2730b3034f2283253acc1.
- `WatchSound.open()` calls `update()` first: after a stall without frames, a click would else start a waiting alarm from its beginning.

## Plan Change Log

## Review Triage Log

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| `watch-sound.ts`: an output that the browser interrupts during an alarm goes on later where it stopped, past the 20 s | medium | patch | Read: `update()` forgot the waiting once the output ran. Fixed: it watches the output during the whole alarm; a test covers it. REQ-11. |
| `watch-sound.ts`: an alarm that starts up to 0.5 s late ends that much later, and a key in this tail acts as usual | low | reject | Real, but only a fraction of a second at the end of an alarm that nobody stopped; the fix needs a state of its own. |
| `page.ts`: `setAlarm` has a parameter that no caller uses, and a looser check | low | patch | Read: all calls are without it. Removed; the exact check is back. |

## Design Notes

`WatchSound(output, getRest)`, where `getRest` is `() => watch.currentTone`:

- `play(tone)`: from `onTone`. Not audible: nothing. `silence`: `output.stop()`, so nothing of a waiting tone is heard later. Else `output.play(tone)`.
- `setAudible(isAudible)`: audible means sound on and page visible. A change to false stops at once; a change to true plays `getRest()`. The menu and `visibilitychange` both use it. At the return, the page passes the absence with `passTime(false)` first.
- `open()`: after each action of the user on the watch had its effect (key down, key up, pointer down, pointer up, also on the case): `output.open()`. So the output is unlocked before an alarm that comes without a key. Not audible: nothing.
- `update()`: in each frame. If an alarm or a demonstration has waited 0.5 s for the browser (own choice), its waiting tone is taken back with `output.stop()`; once `output.isRunning`, `getRest()` is played. A shorter wait is only the opening of the device, and the alarm keeps its start. A signal or a beep keeps the rule of the shared output: heard up to 1 s late, else not at all.

A new `play`, a `silence`, and "not audible" forget the waiting. `performance.now()` gives the time.

The 80 beeps are one oscillator in the fake, so the browser test records the changes of `hear()` in the page, with a timer that `page.clock` drives.

Not settled here: whether an iPhone resumes a suspended output without a touch. If the person's check fails, the output has to stay open while an alarm or the signal is on; that is a change of the plan.

## Verification

**Commands:**
- in `../calcseum-models`: `npm run check`, `npm run test:unit`, `npm run build`, `npm run test:browser -- models/cfx-400 models/mg-880/sound.e2e.ts models/hp-48gx/sound.e2e.ts tests --project=chromium` -- expected: all pass
- in `web`: `npm run check`, `npm run test:unit`, `npm run build` -- expected: all pass; only documents change
- no C# tests: no code there changes, and no C# test reads the changed documents

**Manual checks (a person):**
- Computer and phone: the alarm for 20 s, also after at least a minute without a touch and with the screen on; the signal, the demonstration, and the beeps; silence in a hidden tab and with `Sound` off.
- Order: push Calcseum first, then `calcseum-models`, and watch its run on GitHub.
