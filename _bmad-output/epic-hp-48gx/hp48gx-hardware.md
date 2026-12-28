# HP 48GX hardware without the instruction set

What the emulator has to reproduce around the Saturn processor, in our own words. Addresses are nibble addresses in hexadecimal; `10B.3` is bit 3 of the nibble at #0010B. "Read" and "write" are seen from the processor.

## Sources, best first

| Letter | Source | Weight |
|---|---|---|
| **C** | HP, *1LT8 Clarke External Reference Specification*, revision A, 1990: <https://literature.hpcalc.org/community/clarke-spec.pdf> (company confidential in 1990, published by hpcalc.org) | HP's own document of the chip, but of the HP 48SX. The Yorke chip of the GX is functionally equivalent for the processor and has the same six controllers (J), so C applies where nothing below says otherwise |
| **J** | *Hewlett-Packard Journal*, August 1994, pp. 6–22: <https://www.hpcalc.org/hp48/docs/misc/hpj-48gx.zip> | HP on the GX itself: controllers, banks, speed |
| **D** | Posts of Dave Arnett, HP, hardware of the G series: <https://www.hpcalc.org/hp48/docs/misc/pinport2.txt>, <https://www.hpcalc.org/hp48/docs/misc/jumpers.txt>, and FAQ 4.6 | HP engineer, about the GX |
| **A** | Fernandes, Rechlin, *Introduction to Saturn Assembly Language*, 3rd edition; chapters 50, 66, 68 by C. Gießelink: <https://www.hpcalc.org/contents/1693/asmtut.pdf> | Measured on a GX |
| **V** | Courbis, Lalande, *Voyage au centre de la HP48 G/GX*: <https://literature.hpcalc.org/community/hp48gx-voyage.pdf> (printed pages) | Book about the GX |
| **M** | Mastracci, *Guide to the Saturn Processor*, 1.0b: <https://grack.com/writing/saturn/saturn.txt> | Compilation, with circuit diagram of the GX |
| **E** | Ervin, *HP48SX Keyboard Input*: <https://www.hpcalc.org/hp48/docs/programming/input.zip> | SX, keyboard and interrupts |
| **F** | HP48 FAQ: <https://www.hpcalc.org/hp48/docs/faq/48faq-3.html>, `-4`, `-8` | Users, partly HP |
| **R** | RAM variables, Heiskanen and HP: <https://www.hpcalc.org/hp48/docs/programming/ramvars.txt>, `ramptrs.txt` | Names and addresses in RAM |
| **T** | Taplin, `hdwreg.txt` (SX) | Superseded by C |
| **S** | Documentation pages of Saturnus: <https://ractive.ch/saturnus/docs/saturn/memory/> | Tertiary, used only as a cross-check |
| **X** | Seen only as an excerpt in a search result, page not read | Weak |
| **K** | Our own observation: ROM revision K run on a throwaway machine written only from the documents above | See below |

**What K means.** On 2026-12-27 a small probe machine with the rules of this document ran the user's file. It starts, asks "Try To Recover Memory?", shows "Memory Clear", calculates `2 ENTER 3 +` = 5 and √2 = 1.41421356237, switches off and on, and passes the calculator's own ROM test ("IROM OK"). K therefore shows that the program *accepts* a rule, not that the chip behaves so in every detail. The probe used a flat 9 cycles for each instruction, so times from K are rough. An entry that names the speed of section 6, such as the tones in 4.2, was measured later on our own emulator instead, and its times are exact for that speed.

No source code of an emulator was opened.

## 1. Memory

### 1.1 Address space

- 20 bits, 2^20 nibbles = 512 KB. A byte is two nibbles, the lower nibble at the even address (A).
- ROM 512 KB, RAM 128 KB, up to 128 KB in port 1 and up to 4 MB in port 2 (J).
- Six controllers decide which device answers. All but the ROM can be moved (C, J, A).

Normal map of a GX without cards (A, V p. 187, K):

| Range | Device | Hides |
|---|---|---|
| 00000–FFFFF | ROM, wherever nothing else answers | |
| 00100–0013F | hardware registers | 64 nibbles of ROM |
| 7E000–7EFFF | empty port 1, over empty port 2 (2 KB each) | 2 KB of ROM |
| 7F000–7FFFF | bank switcher (2 KB) | 2 KB of ROM |
| 80000–BFFFF | RAM, 128 KB | 128 KB of ROM |
| C0000–FFFFF | ROM; with cards: port 1 and/or port 2, each 32 KB or 128 KB from C0000 | |

The program reaches hidden ROM by moving, shrinking, or unconfiguring what covers it: it moves the RAM to C0000, configures it with 2 KB or 32 KB, or unconfigures the ports (V p. 185, J figs. 8–10). The emulator must decide on each access, or rebuild its page table after each CONFIG, UNCNFG, RESET, and change of DA19.

### 1.2 Upper half of the ROM: DA19

The highest ROM address line and the select line NCE3 of port 2 share one pin. Bit `129.3` (DA19) decides (C 7.2, J, A 66.7):

| DA19 | Pin carries | ROM at 80000–FFFFF | Port 2 |
|---|---|---|---|
| 0 (reset) | NCE3 | the lower half again, address AND 7FFFF | selectable |
| 1 | the address line | the upper half | not selectable |

K: with reversed polarity the program runs into invalid code; with the table it runs. After the start, DA19 is 1 without cards and 0 with a card in port 1 or 2.

### 1.3 Bank switcher and port 2

- CE1 selects a latch (74HC174) and no memory. A **read** anywhere in its window stores address bits 6–1 (A, M 5.3):

| Address bit | Meaning |
|---|---|
| 1–5 | bank 0–31 of port 2, 128 KB each |
| 6 | BEN: 1 = port 2 enabled, 0 = port 2 off |

- Read 7F040 + 2n to select bank n, 7F000 to switch port 2 off (A, V p. 205, M 4.4). The nibbles read are meaningless; 0 is accepted (K).
- Port 2 answers only if NCE3 is configured and selected, DA19 = 0, and BEN = 1 (A, M 5.4).
- One nibble too many is read on the real machine, so the *next* bank is latched, and bank 31 of a 4 MB card clears BEN (A 66.7.3, measured). See section 11.
- K, measured on 2026-12-27 with a card of 512 KB: revision K reads the window only through D0 or D1, mostly two nibbles at 7F000 or 7F040 + 2n, sometimes four at 7F040. With the latch of the last nibble read, port 2 + n lies in bank n: the ports 2 to 5 each keep their variables, also after the state was kept, and the card holds them in the order of the ports. With 1 MB the program offers the ports 2 to 9, with 2 MB 2 to 17, with 4 MB 2 to 32; port 33 of a 4 MB card gives an error. With bank n the latch 3F reaches bank 31, so the latch itself does not explain it; whether it comes from revision K or from the latch rule is open. A new card of zeros gives no `Invalid Card Data`.
- K, measured on 2026-12-28: after a card with a variable was removed from slot 1 and ON was pressed, recalling it gives `RCL Error:` and `Port Not Available`. With random bytes as the content of both cards, the program was busy for more than 170 s after ON.
- Writes to the window: A 66.7.3 describes a change of the latch that depends on the write protection of the card in **port 2**. The program uses only reads (V, A); treat writes as without effect.

### 1.4 Controllers

| | HDW | NCE2 | CE1 | CE2 | NCE3 | NCE1 |
|---|---|---|---|---|---|---|
| Device on the GX (A, V p. 131, J) | registers | RAM | bank switcher | port 1 | port 2 | ROM |
| Order in the chain | 1 | 2 | 3 | 4 | 5 | always configured |
| Priority on overlap (C 6.1, A 66.1) | 1 highest | 2 | 4 | 3 | 5 | 6 lowest |
| CONFIG calls | address | size, address | size, address | size, address | size, address | none |
| Size | 64 nibbles, fixed | 1000–100000 | same | same | same | whole space |

On the SX, CE1 was port 1, CE2 port 2, and NCE3 unused. That is the main difference to documents of the SX.

### 1.5 The four instructions

All use field A of C.

**RESET** unconfigures all but the ROM. The hardware registers keep their contents: C 14 recommends the scratch pad for this moment (inference, but K agrees).

**CONFIG** goes to the first device in the chain that is not completely configured (C 4.2.1, A 66.1).

- HDW: base = C AND FFFC0. Configured at once.
- Others, first call: mask = C AND FF000. The program passes 100000 − size, but the value is really a mask: 1 = compare this address bit, 0 = ignore it (C 7.1, A 66.3.2).
- Others, second call: base = C AND mask.
- A device answers if (address AND mask) = base. If a chip is smaller than its window, it repeats.
- The chip sees the untranslated low address bits: RAM cell = address AND 3FFFF. A window smaller than the chip shows the part that the address selects, not the start of the chip (A 66.3.2.2).
- A half-configured device answers no access, and the chain does not go on behind it (C 4.2.1).
- All configured: CONFIG has no effect (C).

**UNCNFG** unconfigures the device that is selected at address C, so the one with the highest priority there (A 66.2). Both size and address must be given again. The ROM ignores it. K: with both empty ports at 7E000, two UNCNFG with 7E000 remove first CE2, then NCE3.

**C=ID** names what the next CONFIG will set (V p. 131, A 66.3.4, C 6.1):

| Next device | Expects size | Expects address |
|---|---|---|
| HDW | – | `aaaaa` OR 19 |
| NCE2, RAM | `sss03` | `aaaF4` |
| CE1, bank switcher | `sss05` | `aaaF6` |
| CE2, port 1 | `sss07` | `aaaF8` |
| NCE3, port 2 | `sss01` | `aaaF2` |
| all configured | 00000 | |

`sss` and `aaa` are the upper three nibbles of the last size or address. After UNCNFG the old values are still there, so the program can restore a device with C=ID, clear the low byte, CONFIG, twice. For HDW the base has steps of 40, so only the low six bits are the ID; normal is 00119. After power-on the old values are undefined; use 0. Bit 7 of the result tells address (1) from size (0), except for HDW.

**After a reset**: only the ROM is configured, DA19 = 0, so the lower ROM half is visible twice (C 7.1, 8.2.3).

### 1.6 Access without a device

- Data reads give 0 if nothing drives the bus (C 4.3, 5.5.7.2). On the GX this happens only in windows without a chip, because the ROM fills the rest. The real bus of an empty port is not described; K: the program starts the same with 0 and with F.
- Writes to ROM are ignored (C 7.4).
- Writes to a card are blocked by its write bit in 10F (C 13.1); on the GX only port 1, since the card in port 2 has to protect itself (A). For the user both are the same: a protected card does not change.

## 2. Hardware registers

Base 00100 after the start. Reset values are from C; "–" = not stated. RW = readable and writable. Everything is C unless marked.

| Address | Name | 3 | 2 | 1 | 0 | Access | Reset |
|---|---|---|---|---|---|---|---|
| 100 | BITOFFSET | DON display on | OFF2 | OFF1 | OFF0 | RW | – |
| 101 | CONTRAST | CON3 | CON2 | CON1 | CON0 | RW | – |
| 102 | display test | VDIG | LID | TRIM | CON4 | RW | 0 |
| 103 | display test | LRT | LRTD | LRTC | BIN (read only, 0) | see note | 0 |
| 104–107 | CRC | 16 bits, lowest nibble first | | | | RW | – |
| 108 | low power | LB2 | LB1 | LB0 | VLBI | R | live |
| 109 | low power control | ELBI | EVLBI | GRAM | RST | RW | RST = 1 after a hardware reset |
| 10A | mode of the chip | mode | | | | R | 0 |
| 10B | annunciators | LA4 | LA3 | LA2 | LA1 | RW | 0 |
| 10C | annunciators | AON | XTRA | LA6 | LA5 | RW | 0 |
| 10D | baud rate | UCK clock, read only | BD2 | BD1 | BD0 | RW | 0 |
| 10E | card detect | ECDT | RCDT | SMP | SWINT | RW | 0 |
| 10F | card status | write port 1 | write port 2 | card in port 1 | card in port 2 | R | 0 |
| 110 | IOC serial control | SON | ETBE | ERBF | ERBZ | RW | 0 |
| 111 | RCS receive status | RX, read only | RER error | RBZ busy | RBF full | RW | x000 |
| 112 | TCS transmit status | BRK | LPB | TBZ busy | TBF full | RW | 0 |
| 113 | CRER | any write clears RER | | | | W | |
| 114–115 | RBR receive buffer | reading clears RBF | | | | RW | 0 |
| 116–117 | TBR transmit buffer | writing sets TBF | | | | RW | 0 |
| 118 | service request | ISRQ infrared | TSRQ timer | USRQ serial | VSRQ very low battery | R | 0 |
| 119 | service request | KDN key | NINT2 | NINT | LSRQ LED | R | 0 |
| 11A | IRC infrared | IRI, read only | EIRU | EIRI | IRE event | RW | x000 |
| 11B | not described | | | | | store | – |
| 11C | LCR LED control | LED on | ELBE | LBZ busy | LBF full | RW | 0 |
| 11D | LBR LED buffer | 0 | 0 | 0 | half bit | RW | 0 |
| 11E–11F | scratch pad | free | | | | RW | – |
| 120–124 | DISP1CTL, start of the main picture | 20 bits, lowest nibble first | | | | W | – |
| 125–127 | LINENIBS, line offset | 12 bits, signed | | | | W | – |
| 128 | LINECOUNT | LC3 | LC2 | LC1 | LC0 | W: height, R: counter | – |
| 129 | LINECOUNT | DA19 | M32 | LC5 | LC4 | as 128; DA19, M32 RW | DA19 = M32 = 0 |
| 12A–12D | not described | | | | | store | – |
| 12E | TIMER1 control | SRQ | WKE | INT | XTRA | RW, SRQ R | 0 |
| 12F | TIMER2 control | SRQ | WKE | INT | RUN | RW, SRQ R | 0 |
| 130–134 | DISP2CTL, start of the menu picture | 20 bits | | | | W | – |
| 135–136 | not described | | | | | store | – |
| 137 | TIMER1 | 4 bits | | | | RW | – |
| 138–13F | TIMER2 | 32 bits, lowest nibble first | | | | RW | – |

- 103: C calls the bits read/write apart from BIN, A calls it write-only. Store and return.
- Write-only registers: the read value means nothing (V p. 201). Return the stored value or 0. The program reads its copies in RAM: 8068D (120), 80692 (125), 80695 (130), 8069A (128) (V p. 202, A 68.2).
- For reserved nibbles we recommend: store and return. K: 11B is read again and again, with 0 accepted.
- 11E is the scratch nibble of the interrupt routine. 11F holds the first nibble of the RAM address, 8 or C on the GX (7 on the SX). It is memory only: writing it moves nothing (V p. 199, R).
- A value that changes while several nibbles are read (TIMER2, LINECOUNT) is not latched by any description. Freeze it for the duration of one instruction (our choice).

### 2.1 Annunciators

Address and bit; visible only if `10C.3` (AON) **and** `12F.0` (RUN) are set. They do not depend on DON (C 11, A 68.5, V p. 192).

| Left shift | Right shift | Alpha | Alert | Busy | Transmitting |
|---|---|---|---|---|---|
| 10B.0 | 10B.1 | 10B.2 | 10B.3 | 10C.0 | 10C.1 |

### 2.2 CRC

16 bits, polynomial x^16 + x^12 + x^5 + 1, bits of a nibble lowest first (C 12, M 2.6). For each nibble n:

`crc = (crc >> 4) ^ (((crc ^ n) & 0xF) * 0x1081)`

- Only reads **through D0 or D1** count, not the fetching of instructions, and not reads of the hardware registers (C 12, V p. 194). C names one exception: the last register nibble, 13F, can be counted. We recommend to leave it out.
- Order: the nibbles in rising address order.
- Writing 104–107 sets the value. The program writes 0, reads the data, reads 104–107.
- Check values from C: the bytes of `A` give 538D, of `Preston Brown` F577. Both were recalculated on 2026-12-27.
- Whether `PC=(A)` and `PC=(C)` count is not described. Recommended: yes, since they read data through a pointer. No effect was seen in K.

### 2.3 Batteries

108 is live and read-only: bit 0 very low, bit 1 system battery low, bit 2 card in port 1, bit 3 card in port 2 (C 16.3, V p. 195). Always return 0. K: with bit 1 set a warning appears; with all bits set the program goes to deep sleep. The tests run only with ELBI/EVLBI set, but a constant 0 is right in both cases. A very low battery would raise NINT2 and VSRQ.

109: RST is set by a hardware reset; it can be read and cleared by the program. K: the program clears 109 to 4 and starts correctly with RST = 1 and with 0. Recommended: 1 after a cold start of the emulator.

### 2.4 Card detection

- ECDT (`10E.3`) and RUN (`12F.0`) set: 10F is updated every 1 ms; with RCDT also set every 122 µs. ECDT clear: 10F reads 0 (C 13.1).
- If a card appears or disappears, SMP is set. While SMP is set, NINT is low: interrupt, and the hardware status bit MP (bit 3) is set. The program clears SMP. (C 5.4.1, 13.1)
- SWINT, written by the program, causes an interrupt until it is cleared (C 13.1). C does not say on which line. Recommended: NINT, the same as SMP. K never saw it used; the program wrote only C (running) and 8 (sleeping) to 10E.
- After deep sleep the write bits return only after a moment (C 13.3); an emulator may give them at once.
- On the GX, bits 0 and 2 mean port 2, bits 1 and 3 port 1 (V p. 196, M 4.3). C numbers them the other way round, because the wires were changed. K: with bits 1 and 3 the program finds a card at CE2.

### 2.5 Serial port and infrared with nothing connected

| Address | Answer |
|---|---|
| 110 | what was written |
| 111 | bit 3 = 1 (line idle), others 0. K: 0 is accepted too |
| 112 | 0. After a write to 116/117: TBF at once, then TBZ, then 0. If the port is not emulated, drop the byte and return 0 |
| 114–115 | 0 |
| 118 | bit 2 while a timer requests, else 0 |
| 11A | 0; IRI is 0 without light |
| 11C | LBF and LBZ 0 after a write to 11D, or after 14 periods of 32768 Hz (427 µs) as in the original |

- SON = 0 clears 111, 112, 114–117, and the rest of 110 (C 9.1.7).
- If ETBE is set and the buffer is empty, an interrupt must come, or a program that sends waits for ever (C 9.1.10). The same holds for ELBE and the printer (C 9.2.4).
- Baud rates for 10D bits 2–0: 1200, 1920, 2400, 3840, 4800, 7680, 9600, 15360.
- A frame to send takes 11.375 bit times (C 9.1.10).

### 2.6 Timers

| | TIMER1 | TIMER2 |
|---|---|---|
| Size | 4 bits | 32 bits |
| Counts down | 16 times a second | 8192 times a second |
| Runs if | `12F.0` = 1 | `12F.0` = 1 |

- TIMER1 is clocked by bit 8 of TIMER2: one step in 512 steps of TIMER2 (C 10.2). `12E.0` has no function (C).
- Both wrap from 0 to all ones.
- The event is the **highest bit** of the timer, not the value zero. It is a state, not an edge (C 10.1):
  - highest bit 1 and INT: NINT2 is low while the processor is awake: interrupt.
  - highest bit 1 and WKE: the processor wakes from SHUTDN. WKE is cleared by the first data transfer after the wake-up.
  - SRQ reads 1 while the highest bit is 1 and INT or WKE is set. Writing bit 3 has no effect.
- So 7 in TIMER1 fires after 8 steps, 0.5 s. K: without TIMER1 the start hangs in SHUTDN; without TIMER2 in a loop that reads 138.
- TIMER2 with RUN = 0 also stops the key scan, the annunciators, and the card detection (C 7.8, 11, 13). Only coma mode does this. An interrupt routine that finds TIMER2 stopped restarts the machine (V p. 203).

## 3. Display

131 × 64 pixels, one bit each, 1 = dark, read from RAM (or any other memory) at each refresh (C 8.1).

- Refresh: 64 pictures a second, one row in 1/4096 s = 244 µs, 32768 Hz / 8 (C, A 68.1). For each row the processor stands still for 22–23 µs.
- Bit order: the first nibble of a row holds pixels 0–3, bit 0 is the leftmost (C 8.1, K: text appears upright and not mirrored).
- DON (`100.3`) = 0: display dark, no memory access, processor faster by about 13 % (V p. 193).

### 3.1 Main picture

- Row 0 starts at DISP1CTL AND FFFFE. Pixel x is bit x + OFF, with OFF = `100` bits 2–0 (A 68.3, V p. 193, C 8.2.1, 8.3.1).
- Next row (A 68.3), with LINENIBS signed from 12 bits:

  `next = current + ((34 + LINENIBS + (OFF >= 4 ? 2 : 0)) AND ~1)`

  The addition for OFF ≥ 4 comes from the extra byte that the chip then reads (C 8.3.1). A negative offset draws the picture upside down (V p. 201).

### 3.2 Menu picture

- LINECOUNT bits 5–0 = v: the main picture has v + 1 rows; the rest shows the menu picture. Normal: 37 hex = 55, so 56 rows and 8 rows of menu. 3F = no menu (A 68.2, C 8.2.3).
- v = 0 or 1 behaves like 3F (A 68.2).
- The menu starts at DISP2CTL AND FFFFE, always 34 nibbles for each row, without OFF and without LINENIBS (A 68.4). For OFF, C says only that the *line offset* is off there; A and V p. 193 limit OFF to the main picture.

### 3.3 When values take effect

- DISP1CTL and LINECOUNT are loaded at the start of each picture; DISP2CTL is loaded when the counter reaches the menu; LINENIBS is added at the end of each row (C 8.2). OFF and DON are not latched by any description.
- An emulator that draws once for each picture can read all registers at the start of a picture. Programs with grey levels change DISP1CTL once for each picture (M 6.1), so 64 samples a second are enough.

### 3.4 Line counter

Reading 128/129 bits 5–0 gives the row that is being refreshed, counting down (C, A, V). Recommended: 63 − (row number 0–63), one step each 1/4096 s. Bits 7 and 6 return DA19 and M32. K: the program itself did not read it in the start, in calculations, or in the ROM test; a constant 0 changed nothing.

### 3.5 Contrast

5 bits, CON4 in `102.0`, higher is darker (C 8.3.2). ON with + and − stays in 3–13 hex (V p. 193). K: revision K sets 0B when it finds 0.

M32 = 1 would drive only 32 rows. It is never needed.

## 4. Keyboard

### 4.1 Matrix

Row = bit in OUT, column = bit in IN, in hexadecimal. Sources: M 5.8 (circuit board of the G series), E, A. K: all 48 keys were pressed one by one, and each gave the key code of V p. 231.

| OUT | IN 20 | IN 10 | IN 08 | IN 04 | IN 02 | IN 01 |
|---|---|---|---|---|---|---|
| 001 | | ' | 0 | . | SPC | + |
| 002 | right shift | A | 1 | 2 | 3 | − |
| 004 | left shift | MTH | 4 | 5 | 6 | × |
| 008 | α | SIN | 7 | 8 | 9 | ÷ |
| 010 | | ENTER | +/− | EEX | DEL | ⇐ |
| 020 | | COS | TAN | √x | y^x | 1/x |
| 040 | | STO | EVAL | ◀ | ▼ | ▶ |
| 080 | | PRG | CST | VAR | ▲ | NXT |
| 100 | | B | C | D | E | F |

ON has its own line: IN bit 15 = 8000, independent of OUT. A–F are the six menu keys. 48 + ON = 49 keys.

### 4.2 Reading

- OUT has 12 bits: 0–8 rows, 9 and 10 unused, 11 the beeper. `OUT=C` sets all 12, `OUT=CS` only bits 0–3. It cannot be read (C 5.5.6). A tone is bit 11 going up and down, with immediate effect (C 7.7, M 4.8).
- How revision K makes a tone, K, measured on 2026-12-27 on our emulator with the speed of section 6 (display on). The program switches bit 11 with `OUT=C` in a loop of equal halves, so the tone is a square wave:

  | Tone | Half period | Frequency | Length |
  |---|---|---|---|
  | `440 1 BEEP` | 1.1400 ms, all 875 halves within 0.0001 ms | 438.6 Hz | 997.5 ms |
  | `1000 .5 BEEP` | 0.5013 ms, the last half 0.494 ms | 997.4 Hz | 499.8 ms |
  | error beep, `1 ENTER +` (`Too Few Arguments`) | 0.3545 ms | 1410 Hz | 73.4 ms |

  With flag −56 set, the error beep and `BEEP` make no change of bit 11 at all. Between two tones the bit stays low. The frequencies lie within 0.4 % of the requested ones, so the speed of section 6 needs no correction for the sound.
- IN = OR of the columns of all pressed keys in the rows whose OUT bit is 1, plus 8000 for ON. Bits 6–14 are 0 (C 5.5.6, 5.6; E).
- Several keys: the ORs simply combine (E, M 4.9). Phantom keys through three pressed keys are possible in a matrix without diodes, but no source describes them: leave them out.
- In the original, a change of OUT reaches the rows only at the next key poll. Reading IN starts a poll itself (C 7.7), so the program sees the new state at once.
- Error of the chip: `A=IN` and `C=IN` at an odd address corrupt the first nibble of the next instruction (C 7.8). The ROM avoids it. Do not emulate it.

### 4.3 Key interrupt

- Every 1 ms the chip polls the lines selected by OUT (C 7.7). In idle the program keeps OUT = 1FF (K), so each key is seen.
- Going down causes one interrupt. Holding and releasing cause none; the program uses TIMER1 for that, 16 times a second (E, V p. 204).
- The program samples the keyboard every 2 ms until five samples agree (E), so a key must stay down for more than 10 ms. K: 12 ms was lost, 15 ms was found. Recommended: at least 30 ms, and the same between two presses of one key plus one step of TIMER1, so about 70 ms.
- INTOFF masks only the keys, not ON (C 5.4, E).

## 5. Interrupts and sleep

### 5.1 Taking an interrupt

At the end of an instruction, if no interrupt is in service: push PC on the return stack, PC = 0000F, set "in service" (C 5.4). RTI pops PC and clears it. There is only one level. The interrupt changes no other register.

| Source | Line | Kind | Maskable by INTOFF |
|---|---|---|---|
| card moved (SMP), SWINT | NINT, sets MP | state | no |
| TIMER1, TIMER2, serial, infrared, LED, very low battery | NINT2 | state | no |
| ON | IR15X | see 5.2 | no |
| other keys | KDN | edge, latched | yes |

A state that is still active after RTI interrupts again at once (C 5.4.1).

### 5.2 Key logic

Three states (C 5.4.4, figure 5.2). "High" = any selected key or ON is down.

| State | Goes to |
|---|---|
| A, waiting | B when high, outside the interrupt routine |
| B, request | C when the interrupt is taken; A if all lines go low before |
| C, served | A when all lines are low outside the routine, or by RSI |

- INTOFF does not change the state. It only blocks the request in B; if the key is still down at INTON, the interrupt comes.
- Changes inside the routine are ignored, so it can scan the matrix.
- RSI puts the state to A. If a key is down and interrupts are possible, a new interrupt follows at once. `RSI` before `RTI` finds a key that went down in between.
- ON: C 5.4.3 calls it level sensitive and says that it repeats after RTI. K: the program works with ON as a level and with ON as one interrupt for each press; it waits in its routine for the release. Recommended: level, as C says.

The program has its own switch above this: ST bit 15 = 0 makes its routine return with RTN instead of RTI, so everything stays blocked until it executes RTI (E, A 50.1). The emulator needs nothing for it.

### 5.3 SHUTDN

SHUTDN stops the processor. Registers, RAM, timers, and display go on. It wakes by (C 5.5.2, 10.1, A 51.6):

| Cause | Condition | Kind |
|---|---|---|
| key | a selected line is high | level: with a key down it wakes at once |
| ON | | rising edge |
| timer | highest bit 1 and WKE | level |
| NINT2 | serial, infrared, LED, battery | level |

NINT alone does not wake the Clarke (C 5.5.8).

After waking, the next instruction runs, or first an interrupt if one is pending and allowed. INTOFF does not stop a key from waking.

States seen in K:

| State | OUT | 100 | 10C | 12E | 12F | Woken by |
|---|---|---|---|---|---|---|
| idle | 1FF | 8 | 8 | 0 | 7 (or 5) | key, ON, TIMER2 |
| off | 000, INTOFF | 0 | 8 | 0 | 5 | ON, TIMER2 (alarm) |
| coma, ON-SPC | 000, INTOFF | 0 | 0 | 0 | 0 | ON |

With the calculator off, other keys do nothing because OUT is 0. For REQ-12, "dark" is DON = 0.

### 5.4 Power-on and reset

C 5.5.1, 5.5.2: PC = 0, HEX mode, hardware status 0, return stack pointer 0, interrupts possible, INTON, key logic in state A, bus RESET. Recommended for the rest, without a source: all registers, OUT, RAM, and hardware registers 0, `109.0` = 1. K: the start is the same with RAM filled with 0, F, or random values.

The reset button does the same, but RAM keeps its contents.

## 6. Speed

- Time base: crystal with 32768 Hz (C 16.2).
- GX: "4 MHz bus rate", twice the SX (J). C gives the SX 1.97 MHz strobe rate = 60 × 32768 = 1,966,080 Hz. Twice that is 120 × 32768 = **3,932,160 Hz**. The doubling to exactly this value is our conclusion; Wikipedia reports "3.93–3.94 MHz" from D, marked there as unsourced.
- One cycle of the published cycle counts is one strobe, so 480 cycles are one step of TIMER2 and 960 one row of the display.
- The display takes 22–23 µs of each 244 µs, about 9 %, on the Clarke (C 8.1). V p. 193 measures 13 % more speed with the display off, which means about 11.5 % taken. Recommended for story 2: take 11 % while DON = 1, then compare with a known run time.
- Memory with 8 bits: reads at even and odd addresses take different time (C 7.5). No figures for the Yorke.
- The clock must come from TIMER2 in real time, not from counted cycles, if the emulator falls behind.

**Speed for story 2:** 7,868,000 quarter cycles a second while DON = 0 and 7,083,000 while DON = 1, as measured in hp48gx-processor.md, Cycles. This replaces the 11 % above, which only estimates the same difference. Compared on 2026-12-27 with run times that users published for a real HP 48GX (weight as F):

| Program | Real device | Emulator, display on | Source |
|---|---|---|---|
| `« 1 10000 FOR I NEXT »` | "less than 28 seconds" | 27.0 s | <https://ticalc.org/archives/oldmail/calc-ti/1998_October/msg00168.html> |
| `« 1 1 2499 START √ SQ LN EXP ATAN TAN 1 + NEXT »` in RAD | 117 s, revision R | 109.4 s | <https://groups.google.com/g/comp.sys.hp48/c/Y9mNtjmYqA0> |

So the emulator can be up to about 7 % too fast. The device, its revision, and its temperature differ too, so no correction is made. The original of the second program also reads TICKS before and after the loop.

### 6.1 Setting date and time (for REQ-11)

- 80058, 13 nibbles: time of the next TIMER2 event, in 1/8192 s. 80065, 4 nibbles: its CRC (V p. 214, R).
- Time now = [80058] − TIMER2, TIMER2 read as signed (K: advances 5.00 s in 5 s).
- Zero is 1 January of the year **0**, Gregorian calendar backwards: 1970-01-01 is day 719528. K: with the year 1, as V p. 212 says, DATE is 366 days wrong.
- To set the clock: only while the processor sleeps in SHUTDN and no interrupt is in service. While the calculator is off, an interrupt in service does not matter (12.3). Write now + TIMER2 to 80058 and the CRC (start value 0) to 80065. A wrong CRC makes the program restart ("system time corrupt", F 8.13).
- 80069, 13 nibbles, is the time of the automatic switch-off in the same unit (V p. 214). After a jump of the clock it can be in the past, so that the calculator switches off. Alarms that have passed become due.
- K, measured on 2026-12-27 with the clock set as below, but 80069 left as it was: a calculator that was on goes dark in less than 0.5 s after a jump of 1 hour or 2 days. After a jump back by one year it does not switch off after 10 minutes, until a key sets 80069 anew. If 80069 moves by the same amount as the clock, the calculator stays on, and the 10 minutes go on where they were (12.3).
- K: at the first start the clock begins at 1991-01-01 00:00. A time that is set while the program asks "Try To Recover Memory?" stays after NO.
- **Setting the clock is not enough for alarms.** The program looks at them only when TIMER2 fires, and it has set TIMER2 for the old time: up to 10 minutes ahead while the display is on, up to 72 hours while it is off. K: with an alarm 10 s after the new time, nothing happened in 40 s.
- So also write a small value to TIMER2, and compute 80058 with this value. The program then sets TIMER2 anew. K, with 16 steps: an alarm 10 s ahead came after 10.0 s, one 120 s ahead after 120.0 s, and one that had passed at once, with the calculator on and off. Without an alarm, a calculator that is off switches its display on for about 0.1 s and off again.

## 7. Ports without a card

- 10F = 0. The program then configures CE2 and NCE3 with 2 KB at 7E000 (V p. 184, A 66.6.3, K).
- Reading there gives no useful value; return 0. Writing has no effect.
- DA19 stays 1 and BEN 0, so the upper ROM half is visible at C0000–FFFFF.
- The program still has to be able to configure all controllers: its interrupt routine checks that none is unconfigured and restarts otherwise (V p. 185).

What the program notes at 8052B: 4 nibbles of checksum, 2 for port 1, 4 for port 2, 1 for the occupation (V p. 223). Seen in K, the 7 nibbles in address order:

| Cards | 8052F–80535 |
|---|---|
| none | 000000F |
| port 1, 32 KB | C100001 |
| port 1, 128 KB | C200002 |
| port 1, 128 KB, protected | 8200002 |
| port 2, 128 KB | 00C2108 |
| port 1, 128 KB, and port 2, 512 KB | C2C240A |

First nibble: bit 3 card, bit 2 writable, bit 1 merged. Second: 1 = 32 KB, 2 = 128 KB. Then for port 2 also two nibbles with the number of banks, lower one first.

## 8. Minimum for the start

Observed in K with a flat 9 cycles for each instruction:

1. From 00000 the program writes 128/129 and so sets DA19 = 1, within the first 25 instructions.
2. RESET, CONFIG HDW 00100, CONFIG RAM C0000, 80000. (80000 holds a test word of 5 nibbles by which the program recognises intact memory, R.)
3. It switches the timers on (`12F` = 1), checks with the CRC register, sets contrast, annunciators, display addresses, 10E.
4. SHUTDN with `12E` = 5 and a small value in TIMER1: **TIMER1 must count and wake**. This happens twice.
5. UNCNFG of all three port controllers (nothing answers yet), then C=ID and CONFIG in a loop; it reads 10F and shrinks CE2 and NCE3 to 7E000.
6. It moves the RAM to C0000 with 32 KB to read the ROM below, and back.
7. After about 27,000 instructions it shows "Try To Recover Memory?" with YES (key A) and NO (key F), and sleeps with OUT = 1FF.
8. After NO: a tone and "Memory Clear", less than 500,000 instructions in all. ON leads to the empty stack.

| Needed | Not needed for the start |
|---|---|
| ROM, RAM, controllers with C=ID, DA19 | CRC register with a right value |
| TIMER1, TIMER2, both with WKE | line counter |
| SHUTDN with timer and key | priority of CE1 against CE2 |
| 10F = 0, 108 = 0 | answers of the serial and infrared registers |
| matrix, key interrupt | sound |

The right CRC is needed later: libraries, BYTES, the clock, and the ROM test use it. Without the key interrupt the start works, but keys are lost.

For tests of the engine: `ON-D`, then menu key C, runs the internal ROM test and shows "IROM OK" (F 4.7, K).

## 9. ROM file

### 9.1 Revisions

G series: K, L, M, P, R (F 3.5, S). K was the first and was built only into the HP 48G, because it has errors with the ports (F 3.5). L fixed them. R is the last, also in the G+ (F 3.3). So **a GX with revision K never existed as a product**; ports and cards in stories 6 and 10 can show errors of the program that are not errors of the emulator.

### 9.2 Recognising a file

| Check | Value | Source |
|---|---|---|
| size | 524288 bytes, two nibbles in each byte | K |
| text | `Version HP48-` and a letter at nibble 7FFAF, `Copyright HP 1993` at 7FFD5 | K, revision K |
| second text | the same version, with `Copyright HP 1989`, at 8194D and 8196B | K, revision K |
| checksum | see 9.3 | K |

The texts start at **odd** nibble addresses, so a search for them in the bytes of the file fails. Search in the unpacked nibbles: a character is n[i] + 16 · n[i+1]. For other revisions the place can differ: search, do not expect an address. The command VERSION shows the text (F 3.4).

### 9.3 Checksum in the ROM

Found by watching the ROM test of revision K; no document describes it. Each half of 256 KB has its own check:

```
for base in 00000, 80000:
  crc = 0
  for a = 0 to 3FFF0 step 10 (hex):
    16 nibbles from base + a
    16 nibbles from base + a + 40000
  valid if crc = FFFF
```

The formula is that of 2.2. The program moves the hardware registers to B0000 for the lower half, so the 64 nibbles at 00100 come from the ROM; in the user's file they are such that zeros there give the same result.

**The user's file passes for both halves**, so it is a complete and correct revision K. This answers the open note of the epic.

Checked on 2026-12-27 with files of the revisions L, M, P, and R: the same scheme holds. Their nibbles 00100–0013F are not zero but hold values of hardware registers, because the files were read out of a calculator, where the registers lie over the ROM there. With zeros in their place, both halves of each file give FFFF, as in K. The reader therefore sets these 64 nibbles to zero before the check; the program sees the registers there anyway. The file of P has the upper nibble first (9.4).

Recommended: accept a file if the text is found and both halves give FFFF; if only the checksum fails, name this as the reason.

### 9.4 Other forms of files

| Form | Size | How to see it | Source |
|---|---|---|---|
| packed, lower nibble first | 524288 | text found as in 9.2 | K |
| packed, upper nibble first | 524288 | text found after exchanging the nibbles of each byte | X: a published revision P has this form |
| one nibble in each byte | 1048576 | all bytes 0–F | X: internal form of a known emulator |

The files of the HP 48S/SX have 256 KB and revisions A–F and J; refuse them with a reason (F 3.2, 3.5).

## 10. Details that a port of an SX document gets wrong

| Point | SX | GX |
|---|---|---|
| RAM | 32 KB at 70000 | 128 KB at 80000 |
| CE1, CE2, NCE3 | port 1, port 2, unused | bank switcher, port 1, port 2 |
| DA19 | not used | upper ROM or port 2 |
| 10F bits 0/2, 1/3 | port 1, port 2 | port 2, port 1 |
| 11F | 7 | 8 |
| clock | 1.97 MHz | about 3.93 MHz |
| RAM variables | 7xxxx | 8xxxx, partly moved (R) |

## 11. Disagreements and gaps

### Disagreements

| Point | Sources | Recommended | Reason |
|---|---|---|---|
| Meaning of DA19 | M 4.4 and V p. 202: 0 = upper ROM. C, A: 1 = upper ROM | 1 = upper ROM | HP's document; K fails with the opposite |
| CE1 against CE2 | C, A, M: CE2 (port 1) wins. V p. 187 draws the bank switcher higher | CE2 wins | HP's document; the program never overlaps them, K sees no difference |
| Place of ports in HP's figures | J figs. 7–12 draw layers without numbers | as above | the figures do not decide it |
| Shift keys | M 4.9: left shift in row 002, right shift in row 004. M 5.8, E, A, V: the reverse | left = 004, right = 002 | four sources, K |
| ON in the matrix | M 4.9 shows it at 010/20 | only IN bit 15 | C, E, M 5.8 |
| Timer event | V, M: at zero. C: highest bit = 1 | highest bit | HP's document; one step apart |
| Wake through NINT2 | C 5.5.2 calls it an option, C 5.5.8 lists "yes" | yes | the timers and the serial port need it |
| Maskable interrupts | A 50 and M 2.3 count timer and serial port as maskable. C, E: only keys | only keys | HP's document |
| CRC width | M: "8-bit", 104–105. C, V: 16 bits, 104–107 | 16 bits | HP's document, K |
| CRC and registers | M: every read. C, V: not registers, not instructions | C | HP's document |
| CRC and INTOFF | V p. 194: INTOFF is enough. C: timers still interrupt | no action | matters only for programs |
| Bank that is latched | V, M: bank n. A: bank n + 1 | bank n, decided in story 6 | K with 512 KB (1.3): each port reaches its own bank, in the order of the ports, so card files stay in that order. With a 4 MB card, K offers the ports 2 to 32 and port 33 gives an error, where A reports "Invalid Card Data" for the original; whether this comes from revision K or from the latch rule is open |
| Line counter | A: always 3F to 0. C, V: starts with the written height | 63 − row | simple, and equal for 3F. Programs that wait for 0 at the end of the main picture would need C |
| Zero of the clock | V: year 1. K: year 0 | year 0 | checked with DATE |
| ON as interrupt | C: level. S: not stated | level | K works with both |
| Minimum of HDW steps | M: #100. C, A: 40 | 40 | size is 64 nibbles |
| Speed | F: 4 MHz. J: "4MHz". M 5.2: 4 or 2.4 MHz by a jumper. D: 1X or 2X | 3,932,160 Hz | derived in 6 |

### Gaps

1. **No document of the Yorke chip was found.** All bit descriptions come from the Clarke. J says that the processor is functionally equivalent, V and A confirm the registers on the GX, and K runs with them.
2. The exact clock and the share of the display on the Yorke are derived, not documented. Measure in the story about speed.
3. The reset values of 100, 101, 104–107, 11E–11F, 120–128, 130–137 are not stated. The program sets all it needs.
4. The value on the bus of an empty port is not known.
5. What a read of 11B, 12A–12D, 135–136 and of the write-only registers returns is not known.
6. The duration of a key poll, and the line on which SWINT works, are not described.
7. Checksum and place of the text for L, M, P, and R were not checked; only the user's revision K was available.
8. The document of R. Duchesne about the interrupts of the G series was found only by name, behind a download service, and was not read.
9. Pages of hpmuseum.org refuse automated reading, so what comes from there is marked X.
10. The text layer of C is damaged in places. The scan itself was read for the device IDs, priorities, register list, timers, card detection, service requests, and wake-up options (C pp. 49, 52–54, 79, 83–86, 89); the rest comes from the text layer.
11. RAM cards merged with the memory, write-protected cards, and the serial port were not tried in K. The bank switcher with content in several banks was tried in story 6 (1.3).

## 12. Own choices of the emulator

No source describes these points. The emulator needs a rule for them, so we chose one. The tests of the engine check it.

### 12.1 Key queue

A click is shorter than a press on a real key, and the program needs time to see a key (4.3). So presses and releases wait in a queue and take effect in their order. The next one waits

- after a press: until the interrupt of this key was taken, or another key is already served (5.2, state C), and then 30 ms;
- after a release: 70 ms. The program follows a held key with TIMER1, one step in 62.5 ms, so it can miss a shorter release and lose the second press of the same key. Measured with ten equal digits from 16 start moments: with 40 ms, 6 runs were complete; with 45 to 80 ms, all.

A press while the processor sleeps and OUT does not select the key is dropped together with its release, because nothing would ever look at it, and it would block ON. If the program goes to sleep in this way after the press, the queue no longer waits for the interrupt. ON is never dropped. Limit: the buffer of the original program holds only some keys, so more can be lost while it calculates. As on the device, ON during a calculation stops it and clears this buffer. K: after NO at the first start, the program clears it too, so keys in the first 1.4 s are lost. The interrupts work normally then, so the queue is not the cause; later keys all arrive.

ON needs three more rules, because an interrupt can be in service for a long time while the calculator is off. K: when TIMER2 fires then, for an alarm or because the clock was set (6.1), the program takes that interrupt with its own switch off (5.2), works for about 0.15 s or longer, and goes back to sleep without RTI. ON gets no interrupt of its own in this time. Without these rules it would stay down for ever, and the calculator dark or busy.

- ON goes down during that sleep (OUT = 0, INTOFF, asleep, interrupt in service): it wakes the program, which reads the keys itself. So the queue waits only the 30 ms after the press.
- ON went down before that sleep, and the program did not see it: ON wakes only when it goes down (5.3), so the queue lets it go up for one step and down again.
- ON went down, and the program waits for its release with the interrupt in service, as K does after an alarm: the queue lets ON go up when the interrupt has been in service for 500 ms since the press.

A press of ON is not held back until the interrupt ends, because a program that never leaves its interrupt would then never see it. Other keys still wait for their interrupt, so that a long calculation loses none.

### 12.2 Hardware

| Point | Choice |
|---|---|
| Window of port 2 without a card | DA19 = 1: the ROM answers there. DA19 = 0: reads give 0. UNCNFG finds the controller in both cases. The same holds with a card while BEN = 0 |
| Bank switcher | Reads give 0. Each data read in its window, through D0, D1, A, or C, sets the latch to bits 6–1 of the address; a fetch of code or of the display does not. Writes do nothing |
| UNCNFG and RESET | Both keep the last size and address for C=ID |
| Half-configured controller and UNCNFG | UNCNFG does not find it; only RESET or the second CONFIG ends this state |
| `SREQ?` | 0. K does not use it at the start, in a calculation, or when it switches off |
| Step of TIMER1 | when the lower 9 bits of TIMER2 pass from 0 to 1FF. A write to TIMER2 is no step |
| WKE after a wake-up | cleared only in the timer that woke the processor, at the end of the first instruction that moves data. A write to the control nibble before that keeps its new value |
| INT without WKE while asleep | no interrupt and no wake-up; it comes when something else wakes the processor |
| ETBE, ELBE | request at once and as long as they are set, because the buffer is always empty. They show in USRQ and LSRQ |
| 112 | BRK and LPB are kept while SON = 1; all else is 0 |
| 113–117 | read as 0 |
| 11A | EIRU and EIRI are kept; IRI and IRE are 0 |
| 11D | only bit 0 is kept |
| Speed | the two speeds of section 6. DON counts as it is before the instruction, so the instruction that writes DON still has the old speed |
| Slow read of 00138 | 5 quarter cycles more (hp48gx-processor.md, Memory on the GX) for each data read that includes this nibble, also if it begins before it |
| RUN = 0 and the keys | the keys still work, unlike 2.6, because 4.2 says that reading IN starts a poll itself. K sets RUN = 0 only in coma mode, with OUT = 0, where it makes no difference |
| Asleep | the time goes on in steps of TIMER2, 1/8192 s |
| Beeper | each change of bit 11 of OUT is reported with the time at the start of its instruction. At most 65,536 changes wait; the oldest go first. They are not part of the kept state, and a restored state is no change |

### 12.3 Setting the clock

Section 6.1 describes how the clock is set. These points are our own:

| Point | Choice |
|---|---|
| Moment | a new time or a difference only waits at first. It is written as soon as the processor sleeps, no interrupt is in service (or the calculator is off, see below), RUN of TIMER2 is 1, and the CRC at 80065 fits a time at 80058 that is not 0. So nothing is written before the program has set up its clock |
| Interrupt in service while off | it does not hold the change back if OUT = 0 and INTOFF, the sleep of a calculator that is off (5.3). K: after an event of TIMER2, and so after each change of the clock, the program goes back to this sleep without RTI (12.1). Without this rule, only the first change after switching off would take effect, and an alarm would not come after the second one until ON. K: with it, both come right |
| While it waits | the emulated time that passes counts. A new time replaces what waits, a difference is added to it |
| Value of TIMER2 | 16 steps, as measured in 6.1 |
| Automatic switch-off | 80069 moves by the same amount as the clock, if it is not 0. So the calculator stays on, and the 10 minutes go on where they were, also after sleep of the computer |
| Below one step of TIMER2 | the rest of a difference is kept for the next one |
| Limits | a time below 1 or above 13 nibbles becomes the nearest possible one |

### 12.4 Kept state

| Point | Choice |
|---|---|
| Form | a mark of 8 bytes, the version 2 in one byte, the SHA-256 of the ROM file, the content, and the SHA-256 of everything before it; about 131 KB without cards, up to 4.3 MB with both slots full. A state with a wrong hash, an unknown version, or another ROM is not used |
| Content | the processor, the registers and timers with the part of the next step, the controllers, the RAM, a change of the clock that waits, and the rest of the time that was let pass. No part of the ROM. Then the card part: the latch of the bank switcher and the card bits that the detection saw last, one byte each, and for slot 1 and slot 2 the size in bytes (4 bytes, 0 = empty) and the bytes of the card |
| Version 1 | the state before story 6: the same without the card part. It still opens, with both slots empty, and is written again as version 2. A state without cards differs from version 1 only in the version byte, the card part with empty slots, and the hash |
| Keys | no held and no waiting key is kept. The first key after a return waits 70 ms, as after a release (12.1), because one could have been down when the state was taken |

### 12.5 Time and file of the desktop plugin

| Point | Choice |
|---|---|
| Elapsed time | the difference of the UTC time of day, because the other clock stands still on some systems while the computer sleeps |
| Long step | at most 100 ms are emulated at once; the rest only moves the clock (12.3) |
| Step back | less than 1 s is waited for; a larger one moves the clock |
| Tones | in each step the changes of the beeper (4.2) become a tone: each time between two changes is a half period, and half periods within 1 % form one part. A tone whose last change is younger than two half periods stays open until the next step. A level that stays longer than 50 ms, or longer than twice the half period before it, is silence |
| Files | `hp-48gx-state.bin` has the state (12.4). It is written to `hp-48gx-state.tmp` first, which then replaces it |
| When | each minute, and when the view goes away |
| Unusable file | a file that is unusable or cannot be read becomes `hp-48gx-state.unusable-N.bin`, with the first free number N from 1, before a new one is written. If that fails, nothing is written |

### 12.6 Cards

| Point | Choice |
|---|---|
| Sizes | slot 1 (port 1, CE2) 32 KB or 128 KB; slot 2 (port 2, NCE3) also 512 KB, 1 MB, 2 MB, and 4 MB (1.1 and the story) |
| Content | bytes with the lower nibble first, as the ROM file. A new card holds zeros; K needs nothing else (1.3) |
| Port 1 | nibble = address AND (size − 1), so a small card repeats in a larger window |
| Port 2 | only with DA19 = 0 and BEN = 1: nibble = (bank · 40000 + (address AND 3FFFF)) AND (size − 1), so a bank beyond the card repeats a lower one |
| 10F | with ECDT set, the card bit and the write bit of each slot with a card (2.4, numbering of the GX); each card is writable. Without ECDT, 0. 108 stays 0 |
| SMP | the detection runs at each step of the clock while ECDT and RUN of TIMER2 are set; if the card bits differ from those it saw last, it sets SMP once and keeps the new ones |
| When | a card goes in or out only while the calculator is off (5.3); otherwise the engine refuses with a reason, as for a used slot, an empty slot, or a size that the slot does not take |

### 12.7 Kept state of the web model

The engine of the web model in calcseum-models uses the form of 12.4. It reads a state of the C# engine, also with cards, and writes it back byte for byte the same. The cards, the latch of the bank switcher, and the seen card bits follow the rules of 12.2 and 12.6. The versions of the model before 1.4.0 had no cards: they wrote empty slots, kept the latch and the seen card bits of the state that they had read, and cannot read a state with a card. Their states open with both slots empty.

| Point | Choice |
|---|---|
| Place | the database `hp-48gx` in the IndexedDB of the origin of the model, with one state for each ROM under its SHA-256. This is the hash of the state, so the content of the hardware registers in a ROM file (9.3) makes no difference. A transaction replaces a state completely or not at all |
| When | 0.5 s after the last work, as soon as the program sleeps, no key is down, and none waits (12.1); each 55 s while the page is shown; when the page becomes hidden; and before another ROM or none runs. Work is a key, or a program that is awake for 250 ms, longer than the blinking cursor needs |
| Cards | a card that goes in or out counts as work, so the change is stored 0.5 s later without a key |
| Objects as files | while the engine parses a text or presses its own keys (hp48gx-objects.md, 9), nothing is stored, because the stack then holds the text and the helper. If the page becomes hidden or the ROM changes then, the emulator first runs on until that is over, for at most 5 s of its time, and its clock does not count this time. If it is still not over then, nothing is stored, so the state before stays; after hiding, the exchange goes on at the return. A load that is done counts as work |
| Time limit | 2 s for a read and for a write. The calculator then starts with an empty memory, or goes on. A change of the ROM waits at most 2 s for a write that hangs; as long as it hangs, a read counts as failed at once and does not wait again |
| Damaged state | a wrong hash at the end: the memory is empty, and the next state replaces it |
| Unknown state | a right hash, but another mark or version, or a content that does not fit, such as a card of a size that its slot does not take: the memory is empty, and the state stays |
| Nothing is stored | after a read that failed or came late, and for an unknown state, until the file of the ROM arrives again; also without `crypto.subtle`, so without HTTPS, except on `localhost` |
| Two pages | the one that stores last decides |

### 12.8 Sound of the web model

The engine of the web model reports the changes of the beeper as in 12.2, with their time in seconds since the start. The page makes tones of them in each frame, with the rules for half periods and silence of 12.5. These points differ, or are new:

| Point | Choice |
|---|---|
| Open tone | goes on in the sound output while its pitch stays within 1 %. At its end the output gets its whole length and ends it then, or at once if that is over. So nothing clicks between the frames |
| Delay | a new tone starts 40 ms later in the output, because the page notices the end of a tone only in the next frame, 2 half periods after it or later. So this end is still ahead in the output, and the length is exact. The limit: if that frame comes more than 40 ms after the end, the tone gets longer by the rest. A tone still starts at most 100 ms after its instructions |
| Another pitch, or a pause and another tone in the same frame | follows in the same wave, as part of the same tone |
| Tone that ends early | when the page is hidden, the ROM is removed or changed, or the sound is turned off, the tone ends at once. The rest that the program still makes is not heard, until a silence of the rules above |
| Kept state | if the program does not sleep in it, it can be in the middle of a tone. So nothing is heard until a silence, at most 50 ms if there is no tone |
| Opening the output | when a key goes down, and once more when it goes up, because a phone allows sound only then, and the program makes its tone later. Not while the sound is off. After 30 s of silence, the output closes |
| Sound not allowed yet | the newest tone waits, and is dropped 1 s after its end |

Apart from section 12, no rule in this document rests on memory alone, and section 12 marks each of its rules as a choice.
