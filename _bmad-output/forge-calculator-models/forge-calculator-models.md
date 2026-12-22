---
idea: "Open-source app that reproduces several real-life calculator models. Each model has its own display, key layout, and calculation behaviour, and the user switches between them. A model is either an emulator, which needs a ROM, or a simulator."
goal: "Test whether the idea holds up as a product, and harden it for a first version"
status: hardened
---

## Locked

- The goal is the product itself. It is for the user first; collectors are a later target group.
- Open source, in its own repository. The name is Calcseum (calculator and museum). It is distributed through emaginasion.com.
- The calculator is the centre, not the platform. The concept paper ([Technisches_Konzept_Universal_Calculator_CEP.md](../../docs/vision/Technisches_Konzept_Universal_Calculator_CEP.md), version 0.1) is the long-term vision. Where it contradicts this file, this file applies.
- Each model has exactly one engine, emulator or simulator, behind a common interface.
- Version 1 contains only the HP-35 from 1972, as a simulator.
- The HP-35 is true to the original in its operation (stack, keys, display format, errors) but calculates with modern mathematics. The last digits may differ.
- The proof of the behaviour comes from the manual and an emulator that runs the original ROM. Each test case names its source. No code of the emulator enters the project.
  - manual: <https://literature.hpcalc.org/items/735>
  - emulators: Nonpareil <https://github.com/brouhaha/nonpareil> (GPL v2, no finished release), simulator after Jacques Laporte <https://archived.hpcalc.org/laporte/sim35test.htm>
- An AI agent writes all of the code. The user reviews, for example before a push.

## Rejected

- Two engines for the same model: double work, and both could calculate differently.
- HP-35 true to every digit in version 1: needs the algorithms of HP or the original ROM.
- HP 48GX in version 1: too large for a simulator, only possible later as an emulator.
- The protocol CEP, worker processes, and manifests in version 1: a protocol with only one user is guessed and delays the first working calculator.
- Learning and portfolio as the main goal: does not fit an agent that writes all of the code.

## Weak points

- With one model, version 1 does not show the core idea, switching between models. The modular structure stays unproven until the second model.
- Collectors notice wrong last digits. For them, "modern mathematics" has to be decided again.
- An emulator runs with a clock. The interface needs key down, key up, and a step forward in time (idea from the concept paper: `session.advance`).
- "True to the original" is only as good as the manual and the emulator, because there is no real device. Nobody has tried yet whether one of the emulators runs on the computer of the user.
- Not decided, needed before the first story: the stack. The concept paper proposes C#/.NET 10 with Avalonia.
- Not decided, needed before the repository is public: names, logos, and case designs of the manufacturers. ROMs never belong into the repository.
- Proposed, not confirmed: the corrected ROM version as the reference; several instances at once not in version 1, but no global state in the code.
