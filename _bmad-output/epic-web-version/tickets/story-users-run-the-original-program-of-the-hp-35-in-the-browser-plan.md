---
title: 'Users run the original program of the HP-35 in the browser'
type: feature
ticket: '3'
created: '2026-12-26'
status: built
baseline_revision: '0d3348bc7207648f85ece1ec52d96c4c91090ac8' # calcseum-models: f92888069f96c53cb4d6c624759fbf2a3f22a440
route: 'full'
route_source: 'auto'
risk: 'medium'
review: 'quick'
review_source: 'pinned'
lenses_ran: ['quick']
review_loop_iteration: 0
context: ['_bmad-output/epic-web-version/tickets/story-users-run-the-original-program-of-the-hp-35-in-the-browser.md', '_bmad-output/epic-hp35-emulator/hp35-processor.md', '_bmad-output/epic-hp35-simulator/hp35-behaviour.md']
---

<frozen-after-approval reason="human-owned intent — do not modify unless human renegotiates">

## Intent

**Traces:** REQ-11, REQ-14, REQ-15, REQ-16, REQ-17, REQ-25, REQ-44, REQ-49, REQ-50, INV-1, INV-2, INV-3, INV-4, INV-5, INV-6, INV-7

**Problem:** The web HP-35 is always the simulator. The user cannot run the original program there, as the desktop app can.

**Approach:** Port the C# emulator to TypeScript in `calcseum-models`. A menu entry takes the ROM file, another one removes it. The C# cases with a ROM move into a data file that both repositories read.

## Boundaries & Constraints

**Always:**
- INV-1: no ROM in either repository; a file `*.rom` in `models` stops the build. INV-2: each case keeps its source. INV-3: the emulator has no clock and no access to the page. INV-4: no change in `web`. INV-5: same cases for C# and TypeScript. INV-6, INV-7: the file is sent nowhere and stored nowhere.
- The texts of the menu are exactly those of the table in the story.
- Each document that describes the file says that the user needs the right to use it, and names no place to download one.
- Decision (user, 2026-12-26): an invalid file is not dropped from the web app. `forget` is sent only when the user removes the file.
- Ask before each push. Push Calcseum first.

**Never:**
- Changes to the simulator, the look, the desktop app, the existing case files, `shared/calcseum.js`, or the web app.
- Other ROM formats, a selectable speed, a choice between versions. Code from foreign emulators.

## I/O & Edge-Case Matrix

| ID | Scenario | Input / State | Expected Output / Behavior | Error Handling |
|----|----------|--------------|---------------------------|----------------|
| REQ-14 | Start | valid file, switch ON or OFF | program runs at once, switch ON | none |
| REQ-14 | Switch | OFF, then ON | program starts anew; menu keeps line and entries at OFF | none |
| REQ-14 | Keys | held key; quick keys during a calculation | counts once; all count in order | none |
| REQ-14 | Standstill | page stood still for 5 s | makes up at most 100 ms | none |
| REQ-16 | Invalid | 767, 769, or 0 words; word 2000; digit 8; no colon; address not ascending; picture | simulator, `0.`, switch ON | line of the story's table |
| REQ-16 | Unreadable | `file.text()` fails | simulator | `… cannot be read` |
| REQ-16 | While a ROM runs | invalid file | simulator, entry to remove is gone | line names the reason |
| REQ-16 | OFF, ON after it; Datamath and back | invalid file | simulator, line keeps the reason both times | none |
| REQ-49 | Return | program, Datamath, HP-35 | program runs, no earlier numbers | none |
| REQ-50 | Remove | entry chosen, also at OFF | simulator, switch ON, line `Simulator`; also after a return | none |
| REQ-14 | Overlap | second file or removal while the first is still read | the last action counts | none |

</frozen-after-approval>

## Code Map

Calcseum:
- `src/Calcseum.Hp35/Emulator/*.cs` -- source of the port: processor, emulator, register display, key codes, ROM, ROM file. Do not change
- `src/Calcseum.Hp35.Plugin/Hp35View.cs` -- operation to copy: tick, 100 ms limit, `ReleaseKeyIfUp`, engine line of the last start
- `tests/Calcseum.Hp35.Tests/Hp35OriginalProgramTests.cs` -- 90 `InlineData` rows in five theories of key cases, and the facts `BugOfTheExponentialIsThere` and `StackAndMemoryAreEmptyAtTheStart`: 92 cases to move. `HeldKeyCountsOnce`, `QuickKeysAllCountInTheirOrder`, `SineTakesAboutHalfASecond` stay as code
- `tests/Calcseum.Hp35.Tests/{SharedCases.cs,Calcseum.Hp35.Tests.csproj}` -- `DisplayCase`, `CaseFile.Read`, copied files
- `tests/Calcseum.Hp35.Tests/{Hp35ProcessorTests,Hp35EmulatorTests,Hp35RomFileTests,OwnProgram}.cs` -- tests to port by hand
- `README.md` (ROM file, line 254), `BUILD.md` (table of case files, line 51, ROM for the tests) -- no C# test reads them

`../calcseum-models`:
- `models/hp-35/Hp35.svelte` -- `hold`, `release`, `releaseHeldKeys`, `toggle`, timer of the simulator; `main.ts` -- `connect`, version, line
- `shared/calcseum.js` -- `receiveFile`, `choose`, update function with `forgetFile`; use as it is
- `models/hp-35/calculator.test.ts` -- `parse`, `readDisplay` for shared cases; move into a helper that both tests use
- `models/hp-35/{page.ts,operation.e2e.ts}` -- browser helpers, version in the label test; `tests/showcase.e2e.ts` line 117 shows how to pass a file through the menu
- `tests/shared-cases.test.ts` -- finds `hp-35-*.json` by itself; `tests/calcseum.ts` -- folder of Calcseum, for `roms/hp-35-v2.rom`
- `vite.config.ts`, `licences.ts` -- build plugins; pattern for the new check
- PHP for the tests: `~/.config/herd/bin/php85/php.exe`

## Tasks & Acceptance

**Execution (Calcseum):**
- [x] `tests/cases/hp-35-rom.json`, `tests/Calcseum.Hp35.Tests/{Hp35OriginalProgramTests,SharedCases}.cs`, `*.csproj` -- move the 92 cases without changing keys, displays, or sources; guard the count; comments go into `group` or stay in the code -- REQ-11
- [x] `README.md`, `BUILD.md` -- ROM file in the web version, new case file -- REQ-25

**Execution (`../calcseum-models`):**
- [x] `models/hp-35/{rom,rom-file,processor,register-display,key-code,emulator}.ts` -- port -- REQ-14, REQ-16
- [x] `models/hp-35/own-program.ts`, `{processor,emulator,rom-file}.test.ts` -- port of the C# tests; the rows of the story without a ROM -- REQ-14, REQ-16
- [x] `models/hp-35/cases/hp-35-rom.json`, `original-program.test.ts` -- copy, shared cases, held and quick keys, sine; skipped without the ROM -- REQ-11, REQ-44
- [x] `models/hp-35/{Hp35.svelte,main.ts}` -- engine by ROM, file, menu, version `1.1.0` -- REQ-14 to REQ-17, REQ-49, REQ-50
- [x] `models/hp-35/rom.e2e.ts` -- browser rows of the matrix and the network log and storage of REQ-15, with a program of our own -- REQ-14 to REQ-17, REQ-49, REQ-50
- [x] `no-roms.ts`, `no-roms.test.ts`, `vite.config.ts`, `.gitignore` -- stop the build, ignore `*.rom` -- INV-1
- [x] `README.md`, `models/hp-35/README.md` -- entries, form of the file, each line, tests with a ROM -- REQ-25

**Acceptance Criteria:**
- REQ-11: WHEN the ROM v2 is present, the 92 cases shall pass in C# and in TypeScript; IF it is missing, THEN both shall report them as skipped.
- REQ-44: IF `hp-35-rom.json` differs between the repositories, THEN `npm run test:unit` shall fail and name the file (tried once by hand).
- REQ-14: The earlier tests of the web HP-35 shall pass with only the expected version changed.

## Implementation Notes

- Built by two subagents at the same time, one for each repository.
- `hp-35-rom.json` has the names of the former C# tests as its groups. A comparison with the old rows shows no difference.
- `models/hp-35/shared-cases.ts` holds the helpers of `calculator.test.ts` that two tests need now.
- Tried once by hand: a changed copy of `hp-35-rom.json` fails `npm run test:unit` with its name (REQ-44), and an invented `own.rom` in `models/hp-35` stops the build (INV-1).
- Open: the check by the user with ROM v2 on a computer and a phone.

## Plan Change Log

## Review Triage Log

### Pass 1 (quick, 2026-12-26): high 0, medium 0, low 3, false 0, maybe-false 0

| Finding | Verdict | Route | Evidence |
|---|---|---|---|
| Git does not ignore `*.ROM` in capitals on Linux | low | patch | True; the build check already covers it. The pattern in `.gitignore` now takes any case, with a test. |
| A very large wrong file is read completely before line 1 is checked | low | rejected | True, but nobody chooses a film as a ROM file in everyday use, and the fix needs a limit of its own. |
| Tasks not ticked, notes empty | low | rejected | Concerns only the plan; filled in at the end of the build. |

## Design Notes

- **Component:** `Hp35.svelte` holds the chosen ROM and exports one function `start(rom?)`: it sets the ROM and starts the engine, switched on. The switch uses the same start. `main.ts` reads the file and keeps line and entries; there a counter lets the last action win.
- **Time:** `requestAnimationFrame` drives the emulator with the elapsed time, at most 100 ms. It stops at OFF and when the component goes. The remainder below 280 µs is kept, in whole microseconds or so that rounding does not cost an instruction per second.
- **Keys:** as in `ReleaseKeyIfUp`: `press` at each hold, `release` when nothing holds the calculator key any more, also in `releaseHeldKeys`.
- **Two parts at the same time:** Calcseum and `calcseum-models` meet only in `hp-35-rom.json`, with the form of `hp-35.json` (`group`, `source`, `keys`, `displays`).

## Verification

**Commands:**
- `dotnet test tests/Calcseum.Hp35.Tests` -- expected: all pass, none skipped here
- `npm test` in `web` -- expected: all pass, once at the end, because `tests/cases` changes
- `npm test` in `../calcseum-models` with `PHP` set -- expected: all pass, once at the end, none skipped here

**Manual checks:**
- By the user, on a computer and a phone: select ROM v2, cancel really, select the same file again after its removal, `2.02 ln e^x` shows `2.`, speed as on the desktop.
