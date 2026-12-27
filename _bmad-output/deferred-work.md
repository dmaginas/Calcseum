
- source_plan: `_bmad-output/epic-hp-48gx/tickets/story-users-load-and-save-programs-of-the-hp-48gx-as-files-plan.md`
  summary: A text load presses EVAL; in USER mode a key assignment of the user could run instead of EVAL.
  evidence: medium if true, unverified; settle it by measuring the RAM place of flag −62 on revision K and loading a text with EVAL assigned in USER mode.

- source_plan: `_bmad-output/epic-hp-48gx/tickets/story-users-insert-memory-cards-into-the-hp-48gx-plan.md`
  summary: Find out why port 33 of a 4 MB card in slot 2 gives an error on revision K, although the latch rule "bank n" reaches bank 31.
  evidence: K offers the ports 2 to 32 with a 4 MB card (hardware 1.3); with the latch of the last nibble read, bank 31 is latch 3F. Settle it by tracing the reads of the window and the port check of the ROM for port 33, or with a ROM of revision L or later.
