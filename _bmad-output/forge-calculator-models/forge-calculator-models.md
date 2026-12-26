---
idea: "Open-source app that reproduces several real-life calculator models. Each model has its own display, key layout, and calculation behaviour, and the user switches between them. A model is either an emulator, which needs a ROM, or a simulator."
goal: "Test whether the idea holds up as a product, and harden it for a first version"
status: hardened
---

## Locked

- The goal is the product itself. It is for the user first; collectors are a later target group.
- Open source, in its own repository. The name is Calcseum (calculator and museum). It is distributed through emaginasion.com.
- The calculator is the centre, not the platform. The concept paper ([Technical_Concept_Universal_Calculator_CEP.md](../../docs/vision/Technical_Concept_Universal_Calculator_CEP.md), version 0.1) is the long-term vision. Where it contradicts this file, this file applies.
- Each model has one engine, emulator or simulator, behind a common interface. The HP-35 is the exception (2026-12-23): if the user puts a ROM file into its plugin folder, an emulator runs the original program, otherwise the simulator runs. It is done and tested with ROM v2.
- Version 1 contains only the HP-35 from 1972, as a simulator. It is done.
- The second model is the Texas Instruments Datamath II, TI-2500 II, from 1974, as a simulator (2026-12-23). Because of its quirks it calculates with 8 digits and cuts them like the original. It is done.
- The third model is the Casio MG-880 from 1980, as a simulator with calculator, game, and melody mode (2026-12-23). It is the first model with sound, which the context menu turns off, and with a high score that stays. It is done.
- The fourth model is the Sharp EL-531TH, a scientific school calculator of the 2010s, as a simulator (2026-12-23). It is the first model with whole equations, fractions, number bases, and statistics. It is done.
- The fifth model is the HP 48GX from 1993, only as an emulator that needs a ROM file of the user (2026-12-26). It becomes a desktop plugin and a web model, after the open stories of the web version. Details: [its epic](../epic-hp-48gx/epic-hp-48gx.md).
- The plugin system comes with the second model (2026-12-23): each model is a .NET library in its own subfolder of `plugins` beside the app, for example `plugins/hp-35`, loaded in the same process. The subfolder has the name of the model in lower case. The user switches the model in the context menu or starts it with `--model`.
- The HP-35 is true to the original in its operation (stack, keys, display format, errors) but calculates with modern mathematics. The last digits may differ.
- The proof of the behaviour comes from the manual and an emulator that runs the original ROM. Each test case names its source. No code of the emulator enters the project.
  - manual: <https://literature.hpcalc.org/items/735>
  - emulators: Nonpareil <https://github.com/brouhaha/nonpareil> (GPL v2, no finished release), simulator after Jacques Laporte <https://archived.hpcalc.org/laporte/sim35test.htm>
  - The emulator in use is AshleyF/HP35 <https://ashleyf.github.io/HP35/?v=4>, tried on 2026-12-23: it runs in the browser with the original ROM. The repository has no license, so no code from it enters the project. The simulator after Laporte is a Java applet that current browsers do not run, and Nonpareil has no Windows release.
- The corrected ROM version v4 is the reference (2026-12-23). `2.02 LN e^x` shows 2.02 there, and 2 in v2.
- "Modern mathematics" is confirmed for version 1 (2026-12-23), knowing that 9 to the power of 2 shows 80.99999994 with ROM v4 and 81 in Calcseum.
- The stack is C#/.NET 10 with Avalonia (2026-12-23). A web version in TypeScript is not part of version 1.
- The web version is built now (2026-12-25), with Svelte 5 and Vite, without SvelteKit. It offers the same four models, each as a module of its own that the build finds, drawn like the real device in a museum showcase. The user publishes it by hand on emaginasion.com. Details: [its epic](../epic-web-version/epic-web-version.md). External models come next (2026-12-26): they run in a sandboxed frame from another server and appear only after the owner has entered them. The public repository [calcseum-models](https://github.com/dmaginas/calcseum-models) holds the web versions of the HP-35, the MG-880, and the EL-531TH, and all future calculators; the Datamath stays built in. Other authors may open pull requests there, or keep a model on their own server.
- Every calculator model appears as only the calculator on the desktop: no title bar, no frame, and no background, cut to the outline of its case (2026-12-23). The HP-35 is the pattern: requirements REQ-19 and REQ-20 in [its epic](../epic-hp35-simulator/epic-hp35-simulator.md).
- An AI agent writes all of the code. The user reviews, for example before a push.

## Rejected

- Two engines for the same model: double work, and both could calculate differently. Since 2026-12-23 the HP-35 is allowed both, because the simulator works without a ROM and the emulator shows the original digits.
- HP-35 true to every digit in version 1: needs the algorithms of HP or the original ROM.
- HP 48GX in version 1: too large for a simulator, only possible later as an emulator.
- The protocol CEP, worker processes, and manifests in version 1, and with the second model too: a protocol with only one user is guessed and delays the first working calculator.
- Learning and portfolio as the main goal: does not fit an agent that writes all of the code.

## Weak points

- A plugin in the same process can take the whole app down with it, and it runs with the rights of the app. Emulators from others need more isolation later.
- Collectors notice wrong last digits. For them, "modern mathematics" has to be decided again.
- An emulator runs with a clock. The interface needs key down, key up, and a step forward in time (idea from the concept paper: `session.advance`).
- "True to the original" is only as good as the manual and the emulator, because there is no real device.
- The web version in TypeScript is a second implementation of the calculation. Decided on 2026-12-25: test cases made of keys and expected displays are shared as data files that both read; tests that depend on time are ported by hand.
- Decided on 2026-12-24: the name Calcseum, the names of the four models, and their drawings stay, without logos of the manufacturers. ROMs never belong into the repository.
- Proposed, not confirmed: several instances at once not in version 1, but no global state in the code.
