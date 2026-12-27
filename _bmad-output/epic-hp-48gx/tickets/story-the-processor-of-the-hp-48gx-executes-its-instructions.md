---
id: 11
type: story
title: "The processor of the HP 48GX executes its instructions"
parent: epic-hp-48gx
covers: [REQ-02]
invariants: [INV-1, INV-2, INV-3]
context: [_bmad-output/epic-hp-48gx/hp48gx-processor.md]
after: []
refined: true
hitl: false
risk: high
---

# The processor of the HP 48GX executes its instructions

## Description

A C# library executes programs for the Saturn processor, instruction by instruction. The next story connects it with the memory, the display, and the keys, so that the original program of the HP 48GX runs on it.

## Requirements

All sections are those of hp48gx-processor.md.

- **REQ-02 — Instructions:** The processor shall execute each instruction with the effect, the length, and the carry of the section Opcode map.
- **REQ-02 — Fields:** The processor shall change only the nibbles of the field that the section Fields names.
- **REQ-02 — Decimal mode:** WHILE the mode is DEC, the processor shall calculate as the section Decimal mode describes.
- **REQ-02 — Flags:** The processor shall set and clear the sticky bit and the hardware status as the sections Sticky bit and HST describe.
- **REQ-02 — Return stack:** The processor shall keep eight return addresses as the section Return stack describes.
- **REQ-02 — Known error:** WHEN `r=r±CON` runs on a field of one nibble, the processor shall repeat the error of the section r=r±CON.
- **REQ-02 — Bus:** The processor shall reach memory, keys, and devices only through an interface that the caller supplies.
- **REQ-02 — Shared processor:** The processor shall be a library of its own, `src/Calcseum.Saturn`, that contains nothing that holds only for the HP 48GX.
- **REQ-02 — Interrupts:** WHEN an interrupt is due, the processor shall act as the section Interrupts describes.
- **REQ-02 — Sleep:** WHEN `SHUTDN` runs, the processor shall stop until a wake-up of the section SHUTDN and wake-up.
- **REQ-02 — Start:** WHEN the processor is reset, it shall have the state of the section Start.
- **REQ-02 — Undefined codes:** IF a code is undefined, THEN the processor shall skip it as the section Undefined codes describes and report its address to the caller.
- **REQ-02 — Time:** The processor shall count the time of each instruction in the unit GX of the section Cycles.
- **REQ-02 — Times in one place:** The processor shall keep the times of all instructions in one place, apart from their effects.
- **REQ-02 — Throughput:** The processor shall execute at least 40 million GX units per second on the computer of the user, five times the speed of the original.

## Invariants & Boundaries

- Binding invariants: `INV-1` (No foreign material), `INV-2` (Sourced tests), `INV-3` (Engine without UI)
- Must not change: the app, the plugins, and the other engines.
- Not in this story: other variants of the Saturn, a common layer with the processor of the HP-35, the memory map, the ROM file, the display, the keys, the timers, and a plugin.

## Verification

No test needs a ROM. Each case is a small program of our own, as nibbles, with the state before and after it, and names its source in hp48gx-processor.md. The cases are in a data file of `tests/cases`, so that the TypeScript engine of story 7 can run the same ones.

| Case / ID | Input / Condition | Expected Observable Output | Check Method |
| --- | --- | --- | --- |
| Instructions | At least one case for each row of the opcode map, with other registers filled | The effect; everything else unchanged | Automated test |
| Instructions | Each first part of a code, up to 7 nibbles | Each is executed or reported as undefined, with the length of the map | Automated test |
| Fields | Each field, also WP with P = 0 and 15; LC and LA beyond nibble 15 | Only the named nibbles change | Automated test |
| Decimal mode | 999 + 1, 0 − 1, −r and −r−1, each in HEX and DEC | The results and the carry of the rules | Automated test |
| Flags | Right shifts that lose 0 and not 0; clearing of each status bit | SB and HST as described | Automated test |
| Return stack | Nine pushes, nine pops | The oldest is lost; the ninth pop gives 0 | Automated test |
| Known error | The two examples of the table | The results of the table | Automated test |
| Jumps | Each kind, forward, backward, and across 00000 and FFFFF | The address; the pushed address | Automated test |
| Bus | A transfer across the end of a device | The device is asked for each nibble | Automated test |
| Shared processor | The references and the names of the library | No reference to a model, a plugin, or the app; no address or key of the HP 48GX | Review |
| Times in one place | The code of the library | No time of an instruction outside of this place | Review |
| Interrupts | A key while interrupts are on, off, and in the routine; a held key; RSI | Address 0000F and the return address, or no interrupt | Automated test |
| Sleep | SHUTDN with each source of a wake-up, active before and after it | It goes on with the next instruction | Automated test |
| Undefined codes | Each undefined code | Nothing changes, and the address is reported | Automated test |
| Time | Each group of the cycle tables, at an even and an odd address | The units of the tables | Automated test |
| Throughput | A loop with memory, arithmetic, and jumps for one second | At least 40 million units | Measured once by hand; not in the test run |

Verify: A small program that adds the numbers 1 to 100 in decimal mode ends with 5050 in register A.

## References

- parent — _bmad-output/epic-hp-48gx/epic-hp-48gx.md, sections Requirements and Notes
- processor — _bmad-output/epic-hp-48gx/hp48gx-processor.md
- pattern — _bmad-output/epic-hp35-emulator/epic-hp35-emulator.md

## Notes

- Risk: high, because each later story rests on the processor, and one wrong carry can stop the original program at any place.
- Check beyond the criteria: a second person or agent derives the expected state of at least 60 cases from hp48gx-processor.md without seeing the code. This is part of the review.
- The marked own choices in hp48gx-processor.md have no source. Story 1 shows with ROM revision K whether they are good enough.
- The best source is a specification of HP that is marked as confidential and is public on hpcalc.org. The document cites it and contains only facts in our own words, no copied text or table.
- Decision: 2026-12-27, The user approved this story and hp48gx-processor.md, with its own choices and the citation of the specification of HP.
- Decision: 2026-12-27, The user wants the processor to serve several calculators. So it is a library of its own, with its own tests and cases; the memory map, display, keys, timers, and ROM check belong to the model.
