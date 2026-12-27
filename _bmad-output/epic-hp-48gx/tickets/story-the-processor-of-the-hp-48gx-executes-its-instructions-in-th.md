---
id: 13
type: story
title: "The processor of the HP 48GX executes its instructions in the browser"
parent: epic-hp-48gx
covers: [REQ-02]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-hp-48gx/hp48gx-processor.md]
after: [11]
refined: true
hitl: false
risk: high
---

# The processor of the HP 48GX executes its instructions in the browser

## Description

A TypeScript library in `shared/saturn` of calcseum-models executes programs for the Saturn processor, instruction by instruction, with the same results as the C# library of story 11. Story 7 connects it with the memory, the display, and the keys.

## Requirements

All sections are those of hp48gx-processor.md. The C# library `src/Calcseum.Saturn` of story 11 is the reference; where it and the document differ, the build stops and reports it.

- **REQ-02 — Same cases:** The TypeScript processor shall pass each case of `tests/cases/saturn.json` with the state after it that the file names.
- **REQ-02 — Copy of the cases:** calcseum-models shall hold a copy of `saturn.json` beside the library.
- **REQ-02 — Copy checked:** IF the copy differs from the original in Calcseum, THEN the check of the shared cases shall fail and name the file.
- **REQ-02 — Codes:** The TypeScript processor shall execute or report each first part of a code up to 7 nibbles with the length of the section Opcode map.
- **REQ-02 — Undefined codes:** IF a code is undefined, THEN the processor shall skip it as the section Undefined codes describes and report its address to the caller.
- **REQ-02 — Interrupts:** WHEN an interrupt is due, the processor shall act as the section Interrupts describes.
- **REQ-02 — Sleep:** WHEN `SHUTDN` runs, the processor shall stop until a wake-up of the section SHUTDN and wake-up.
- **REQ-02 — Start:** WHEN the processor is reset, it shall have the state of the section Start.
- **REQ-02 — Time:** The processor shall count the time of each instruction in the unit GX of the section Cycles, kept in one place apart from the effects.
- **REQ-02 — Bus:** The processor shall reach memory, keys, and devices only through an interface that the caller supplies.
- **REQ-02 — Shared processor:** The library shall contain nothing that holds only for the HP 48GX.
- **REQ-02 — No model imported:** The library shall import nothing from a model.
- **REQ-02 — Throughput:** In a desktop browser, the processor shall execute at least 16 million GX units per second, twice the speed of the original.
- **REQ-02 — Throughput on a phone:** The build shall measure the units per second on a phone once and write the result into hp48gx-processor.md, section Cycles.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the C# library and its cases, except to correct an error that this port finds, with a test in both; the models HP-35, MG-880, and EL-531TH.
- Not in this story: the memory map, the ROM file, the display, the keys, the timers, and a web model (story 7); other variants of the Saturn; a common layer with the processor of the HP-35.

## Verification

No test needs a ROM. The cases come from `saturn.json`; the tests that C# writes in code (each first part of a code, start, a program) are written again in TypeScript with the same values and the same sources.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| Same cases | Each case of `saturn.json` | The state after it, or the steps it names | Automated test (Vitest) |
| Copy checked | A copy that differs from Calcseum by one character | The check fails and names `saturn.json` | Automated test, tried once by hand |
| Codes | Each first part of a code, up to 7 nibbles | Executed or reported, with the length of the map, as in C# | Automated test |
| Undefined codes | Each undefined code | Nothing changes; the address is reported | Automated test |
| Start | Reset after a run | The state of the section Start | Automated test |
| Program | Add 1 to 100 in decimal mode | 5050 in register A | Automated test |
| Shared processor | The imports and names of `shared/saturn` | No import from `models`, no address or key of the HP 48GX | Review |
| Throughput | A loop with memory, arithmetic, and jumps for one second in Chromium | At least 16 million units | Measured once by hand; not in the test run |
| Throughput on a phone | The same loop on a phone | The measured units in hp48gx-processor.md | Measured once by hand |

Verify: The Vitest run of calcseum-models passes all cases of `saturn.json`, and the program 1 to 100 ends with 5050 in register A.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- processor — _bmad-output/epic-hp-48gx/hp48gx-processor.md
- sibling — _bmad-output/epic-hp-48gx/tickets/story-the-processor-of-the-hp-48gx-executes-its-instructions.md, the C# library and its checks
- cases — tests/cases/saturn.json
- pattern — calcseum-models, tests/shared-cases.test.ts, the check of the copies

## Notes

- Built in the repository calcseum-models. Its check of the shared cases reads only `models/*/cases` today, so it learns the copy in `shared/saturn`.
- Risk: high, because each later web story rests on the processor, and one wrong carry can stop the original program at any place.
- Check beyond the criteria: the review compares the results of both libraries on a few thousand random programs of our own, run in C# and in TypeScript, and reports each difference.
- Decision: 2026-12-27, The user wants at least 16 million GX units per second in a desktop browser, twice the original. On a phone the speed is only measured and written down; story 7 decides what follows from it.
