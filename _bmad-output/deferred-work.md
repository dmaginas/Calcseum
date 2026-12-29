
- source_plan: `_bmad-output/epic-hp-48gx/tickets/story-users-load-and-save-programs-of-the-hp-48gx-as-files-plan.md`
  summary: A text load presses EVAL; in USER mode a key assignment of the user could run instead of EVAL.
  evidence: medium if true, unverified; settle it by measuring the RAM place of flag −62 on revision K and loading a text with EVAL assigned in USER mode.

- source_plan: `_bmad-output/epic-hp-48gx/tickets/story-users-insert-memory-cards-into-the-hp-48gx-plan.md`
  summary: Find out why port 33 of a 4 MB card in slot 2 gives an error on revision K, although the latch rule "bank n" reaches bank 31.
  evidence: K offers the ports 2 to 32 with a 4 MB card (hardware 1.3); with the latch of the last nibble read, bank 31 is latch 3F. Settle it by tracing the reads of the window and the port check of the ROM for port 33, or with a ROM of revision L or later.
- source_plan: `_bmad-output/epic-hp-48gx/tickets/story-users-see-an-hp-48gx-true-to-the-device-in-the-browser-plan.md`
  summary: The licence text of Arimo in the HP 48GX plugin, and its copy in calcseum-models, says "Copyright 2026", while the font itself says "Copyright 2020 The Arimo Project Authors".
  evidence: Name ID 0 of `src/Calcseum.Hp48gx.Plugin/Assets/Fonts/Arimo-Variable.ttf`; the text came in with commit 3da9df9; take the OFL.txt of googlefonts/arimo again and copy it to `models/hp-48gx/arimo.glyphs.licence.txt`.
- source_plan: `_bmad-output/epic-ti30x-plus/tickets/story-users-calculate-in-mathprint-on-a-ti-30x-plus-plan.md`
  summary: Two xⁿ templates side by side (2 xⁿ 3 ▶ xⁿ 2) are evaluated from left to right (64); the device may give 512. Unverified, medium if true.
  evidence: `Evaluator.Postfix` applies each power to the value so far; section Order says xⁿ goes from right to left, but its example nests the templates. A reading of the device settles it.
