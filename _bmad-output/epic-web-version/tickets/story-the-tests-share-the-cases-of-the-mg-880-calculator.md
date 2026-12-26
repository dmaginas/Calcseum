---
id: 12
type: story
title: "The tests share the cases of the MG-880 calculator"
parent: epic-web-version
covers: [REQ-11]
invariants: [INV-2, INV-5]
context: [_bmad-output/epic-casio-mg880/mg880-behaviour.md]
after: []
refined: true
hitl: false
risk: low
---

# The tests share the cases of the MG-880 calculator

## Description

The calculator cases of the MG-880 move out of the C# test code into the case file `tests/cases/mg-880.json`, and the C# tests read them from there. Story 4 then tests the web MG-880 with a copy of the same file. Nothing changes for the user.

## Requirements

- **REQ-11 — Case file:** The file `tests/cases/mg-880.json` shall hold each calculator case of the MG-880 that consists only of keys and expected displays.
- **REQ-11 — Format:** Each case in the file shall carry a group, a source, and steps, with the fields of `tests/cases/datamath.json`.
- **REQ-11 — Notation:** The steps shall keep the notation of the C# tests, with the keys `MR`, `M+`, `M-`, `AC`, the signs `K` and `M`, and `E`.
- **REQ-11 — C# reads the file:** The C# tests of the MG-880 shall read these cases from the file, not from the test code.
- **REQ-11 — Nothing lost:** The C# tests shall check the same cases with the same sources and displays as before the move.
- **INV-2 — Source named:** IF a case in the file has no source, THEN the C# tests shall fail.
- **REQ-11 — Broken case:** IF a case in the file names an unknown key or no expected display, THEN the C# tests shall fail.
- **REQ-11 — Case named:** IF a case fails, THEN the failure message shall name this case.

## Invariants & Boundaries

- Binding invariants: `INV-2` (Sourced tests), `INV-5` (Same behaviour)
- Must not change: the MG-880 engine, its plugin, the expected displays, and the other case files in `tests/cases`.
- Stays in the test code: cases that need time, sound, or a check other than a display, for example the game, the melody, and the three `[Fact]` tests of the calculator.

## Verification

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| REQ-11 | `dotnet test tests/Calcseum.CasioMg880.Tests` | Passes; the count of calculator cases is the same as before the move | Automated test, count compared by the reviewer |
| REQ-11 | Search for calculator cases in the C# test code | No `[InlineData]` calculator case is left in the code | Review |
| REQ-11 | One expected display in the file changed | The test fails and names the case | Once by hand |
| REQ-11 | A case with the unknown key `X` | The test fails and names the case | Once by hand |
| INV-2 | One case without a source | The test fails | Automated test |
| — | `dotnet test Calcseum.slnx` | All tests pass | Automated test |

Verify: `dotnet test tests/Calcseum.CasioMg880.Tests` passes, and `tests/cases/mg-880.json` holds every `[InlineData]` case of the calculator tests, each with its source.

## References

- parent — _bmad-output/epic-web-version/epic-web-version.md, section Requirements
- behaviour — _bmad-output/epic-casio-mg880/mg880-behaviour.md, section Calculator
- format — tests/cases/datamath.json

## Notes

- Split from story 4 on 2026-12-26, because it is in Calcseum and works on its own.
- Risk: low, because only tests change, and the count of cases shows whether one is lost.
- The web version reads no file of `tests/cases` but `datamath.json` (CLAUDE.md), so `npm test` in `web` is not needed for this story.
