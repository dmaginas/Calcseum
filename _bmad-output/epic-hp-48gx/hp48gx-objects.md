# HP 48GX objects in files, without the serial port

What the emulator needs to load a file onto level 1 of the stack and to save level 1 into a file, in our own words. Addresses are nibble addresses in hexadecimal. A nibble sequence is written lowest address first, as in a memory dump: the prologue 02A2C appears as `C2A20`.

## Sources, best first

| Letter | Source | Weight |
|---|---|---|
| **M** | Measured on revision K, 2026-12-27, with a throwaway program: the engine of the repository with `roms/gxrom-k`, driven by keys, with RAM and registers read and written from outside by reflection (section 8) | The ROM itself; holds for revision K only |
| **P** | HP, *RPL: An Implementation Manual* (RPLMAN.DOC), 1991: <https://www.hpcalc.org/hp48/docs/programming/rplman.zip>, chapters 2.4–2.5, 3.1 | HP's own description of the object structures and of memory management. Written for the 48S; object structures did not change in the G series |
| **U** | HP, *HP 48G Series User's Guide*, chapter 27 "Transmitting and Printing Data", pp. 27-7 to 27-17: <https://literature.hpcalc.org/community/hp48g-ug-en.pdf> | HP, about the G series. The table on p. 27-16 was read from the scanned image, because the text layer is damaged |
| **H** | HP, *HP 48G Series Advanced User's Reference*, entries KGET, RECN, RECV, SEND, SERVER, TRANSIO: <https://literature.hpcalc.org/community/hp48g-aur-en.pdf> | HP, about the G series; damaged text layer, read where legible |
| **A** | Fernandes, Rechlin, *Introduction to Saturn Assembly Language*, 3rd ed., chapters 35, 56, 64: <https://www.hpcalc.org/contents/1693/asmtut.pdf> | Examples that run on a GX, with addresses |
| **R** | Heiskanen, Horn: *GX RAM variables* (`ramvars.txt`); HP: *Supported Ram Entry Access* (`ramptrs.txt`), 1993: <https://www.hpcalc.org/hp48/docs/programming/ramvars.txt>, `ramptrs.txt` | Names from HP, GX addresses by users; ramptrs is HP |
| **N** | Nickel, *HP 48SX Internals*, 1990: <https://www.hpcalc.org/hp48/docs/programming/derek.zip> | Object layouts by ROM analysis, SX |
| **V** | Courbis, Lalande, *Voyage au centre de la HP48 G/GX*, chapters 4 and 8: <https://literature.hpcalc.org/community/hp48gx-voyage.pdf> | Book about the GX. Its text layer is badly scrambled; only the hex examples, the field names, and the addresses could be read |
| **B** | Kalinowski, Dominik, *Programming in System RPL*, 1st ed., 1998: <https://literature.hpcalc.org/community/prog-sysrpl-ed1.pdf> | Entry points of the 48G series. Its text was extracted with pdftotext for this version (chapters 15, 20.3, index) |
| **F** | HP48 FAQ, sections 3.4, 4.9, 6.11, 6.12, 8.12, 8.14, 8.15: <https://www.hpcalc.org/hp48/docs/faq/48faq-3.html>, `-4`, `-6`, `-8` | Users, partly HP staff |
| **E** | Gießelink, *Emu48* user documentation, sections 9.1, 9.2: <https://hp.giesselink.com/Emu48/Emu48.htm> | Documentation of another emulator, read for the file format only. No code was opened |
| **X** | Seen only in a search result or a forum excerpt, not read in full | Weak |
| **I** | Inferred by us from the sources above; not stated by any of them | Needs a check on the ROM |

No source code of an emulator was opened. The measurements (M) used only the engine of this repository and the user's ROM file; no ROM content is copied here beyond single addresses and a few nibble values.

## 1. Binary object file

### 1.1 Header

- 8 bytes: the ASCII text `HPHP48-` and one letter (E, F 6.11).
- The letter is the ROM revision of the sending calculator. The supported entry VERSTRING, 30794, `( -> "HPHP48-?" )` (F 3.4, F 8.15) is a primitive code object (its first 5 nibbles are its address + 5); evaluated on revision K it pushes the 8-character string `HPHP48-K` (M). The text `HPHP48-` does not stand in the ROM as ASCII; the code builds it (M: no match of the 7 characters at any nibble address). A revision K calculator therefore writes `HPHP48-K`.
- E accepts any alphanumeric character as the eighth byte. What the calculator itself does with a different letter is not documented (gap 1).
- A file that does not start with the header is loaded by E as a string. On the calculator, a binary file damaged in transfer also arrives as a string that starts with `HPHP48-` (F 6.11).
- HP 49 files start with `HPHP49-` (E). They are not HP 48 objects; refuse them (I).

### 1.2 Body

- After the header comes one object: its prologue, then its body (P 3.1, E).
- Two nibbles in each byte, lower address in the lower half of the byte (I, from E and from the packing of the ROM file in hardware 9.2, and from the FAQ fix in F 6.11, which turns the string back into an object without reordering).
- The object has no separate length field in the file. Its size follows from its prologue (1.3).
- An odd nibble count leaves half a byte at the end. Its value is not documented (gap 2). Recommended: write 0; on load, compute the size from the prologue and ignore at most one nibble after it (I).
- No checksum follows the object in the file (I: none of the sources names one). Do not confuse it with →ASC strings, which carry a 4-nibble checksum (N).

### 1.3 Size of an object

All numbers are 5-nibble values (BIN5) unless named otherwise. "size field" means: the body starts with a 5-nibble field that counts itself and everything after it, but not the prologue (N "number of nibbles remaining", V "longueur totale hors-prologue"). Total = 5 + size field.

Prologue addresses: N, B; the same in V where its scan is legible. **M:** each of the 27 prologue addresses of the table starts with the same 5 nibbles, the address 028FC, which marks it as a prologue; 0312B (SEMI) is a primitive code object (first 5 nibbles = 03130). So all addresses of the table are prologues in revision K. The layouts of real, string, list, program, global name, and directory were also measured on objects that the calculator made (M, last column).

| Object | Prologue | Layout after the prologue | Total size in nibbles | Source |
|---|---|---|---|---|
| system binary | 02911 | 5 nibbles | 10 | N, V |
| real | 02933 | exponent 3, mantissa 12, sign 1 | 21 | P 3.1.5, N, V; M: 42.5 = `33920 100 000000000524 0` |
| long real | 02955 | exponent 5, mantissa 15, sign 1 | 26 | P 3.1.6, N |
| complex | 02977 | two reals without prologue | 37 | P 3.1.7, N, V |
| long complex | 0299D | two long reals without prologue | 47 | N, V |
| character | 029BF | 2 nibbles | 7 | N, V |
| array | 029E8 | size field, element prologue, dimension count, dimensions, element bodies | 5 + size field | P 3.1.9, N, V |
| linked array | 02A0A | size field, then as array plus a table of offsets | 5 + size field | P 3.1.10, N, V |
| string | 02A2C | size field, 2 nibbles per character | 5 + size field | N, V; M: `"HI"` = `C2A20 90000 8494` |
| binary integer (hex string) | 02A4E | size field, digits | 5 + size field | N, V: `#12345678h` = `E4A20 51000` + 16 nibbles |
| list | 02A74 | elements, then SEMI | walk (1.4) | P 3.1.18, N, V; M: `{ 1 "A" }` = `47A20 9C2A2 C2A20 70000 14 B2130` |
| directory | 02A96 | see 1.5 | walk (1.5) | N, V, M |
| algebraic | 02AB8 | elements, then SEMI | walk | P 3.1.19, N, V |
| unit | 02ADA | elements, then SEMI | walk | P 3.1.14, N, V |
| tagged | 02AFC | tag: count (2 nibbles) and characters (2 each), then one object | 7 + 2·count + size of the object | N "ASCIC", V: `CFA20 40` + "REEL" + real |
| graphics (grob) | 02B1E | size field, height, width, pixel rows | 5 + size field | P 3.1.21, N, V: GROB 8 1 FF = `E1B20 11000 10000 80000 FF` |
| library | 02B40 | size field, name, number, offsets, contents, checksum | 5 + size field | N, V |
| backup | 02B62 | size field, name (ASCIX), object(s) | 5 + size field | N, V |
| library data | 02B88 | size field, … | 5 + size field | N (layout partly unreadable in N; the size field is named) |
| access pointer (GX only) | 02BAA | two addresses | 15 | V, B (name only) |
| external 2, 3, 4 | 02BCC, 02BEE, 02C10 | size field, contents | 5 + size field | V ("Reserved 1, 2, 3"); weak, its scan is poor |
| program | 02D9D | elements, then SEMI | walk | P 3.1.17, N, V; M: `« 2 * »` = `D9D20 E1632 ED2A2 EEDA1 93632 B2130` |
| code | 02DCC | size field, machine code | 5 + size field | P 3.1.15, N, V |
| global name | 02E48 | count (2 nibbles), characters | 7 + 2·count | P 3.1.1, N, V; M: `'HELLO'` = `84E20 50 8454C4C4F4` |
| local name | 02E6D | count (2 nibbles), characters | 7 + 2·count | P 3.1.2, N, V |
| XLIB name (ROM pointer) | 02E92 | library number (3 nibbles), command number (3 nibbles) | 11 | P 3.1.3 ("a pair of 12 bit fields"), N |

- **Primitive code objects** exist only in ROM. An object is one exactly when its first 5 nibbles equal its own address + 5 (P 3.1.16). Such an object cannot be skipped, so it cannot be saved. Refuse to save it (I). M: TRUE (03A81) and FALSE (03AC0) are such objects; a stack level can hold them.
- **Other prologues.** N lists "Unknown prolog" as type 27. An object with an unknown prologue has no known size: refuse to load it, and refuse to save it (I).
- The table holds for every revision: P describes the structures, N measured an SX, V a GX, and the prologues are supported entries (F 8.14). M confirms the addresses for revision K.
- **User programs (M).** A program typed on revision K starts with a pointer to 2361E and ends with a pointer to 23639 before SEMI: the words for `«` and `»`. Small integers typed by the user (1, 2, 3, 4) are not stored as reals but as pointers to real constants in ROM (2A2C9, 2A2DE, 2A2F3, 2A308); `*` is a pointer to 1ADEE, `+` to 1AB67, STR→ to 1CB26. So even a plain user program saved from revision K holds many ROM pointers (1.6).

### 1.4 Walking a composite

List, program, algebraic, and unit have no length. They end with a pointer to SEMI, address **0312B** (P 2.4.5, P 3.1.17–3.1.19; V; N; M: every composite the calculator made ends with `B2130`).

Each element is either an embedded object or a 5-nibble pointer to an object elsewhere, normally in ROM (P 3.1.17). Rule (I, the usual reading of P): read 5 nibbles.

- 0312B: the end; the composite ends after these 5 nibbles.
- One of the prologue addresses of 1.3: an embedded object; skip its size.
- Anything else: a pointer; skip 5 nibbles.

M: this rule gave the right size for each object the calculator made in the measurements (real, string, two programs, list, name, directory with one variable, the results of palparse), and a read-back of five pushed objects was equal nibble by nibble.

P forbids pointers to RAM inside a composite (P 2.5). So a pointer element in a loaded file points into ROM; its target depends on the ROM revision (1.6).

V's example of a program is `D9D20 E1632 84E20 1014 84E20 1024 76BA1 93632 B2130`: prologue, a pointer, the global names A and B, two pointers, SEMI. The pointers E1632 and 93632 are the same as in revision K (M), so V's GX had the same addresses for `«` and `»`.

### 1.5 Walking a directory

Layout (N, V; M confirms it on revision K):

```
prologue 02A96
attachments          3 nibbles   (7FF in a subdirectory without a library)
offset to last name  5 nibbles   (self-relative; 0 = empty)
end marker           5 nibbles   00000
then for each variable, from the newest to the oldest:
  name (ASCIX)       count 2, characters 2·count, count 2 again
  object
  offset back        5 nibbles   (not after the last one)
```

V: a directory that holds only `D = "3"` is `69A20 FF7 A0000 00000 10 44 10 C2A20 70000 33`. The offset A (10) leads from its own field to the count of the last name.

M: `CRDIR` of `D` in HOME makes `69A20 FF7 00000 00000`: **18 nibbles**, with the end marker. After storing `X = 7` in it, it is `69A20 FF7 A0000 00000 10 85 10` + the real 7, 45 nibbles, and the rule below gives 45. Gap 3 is closed: V's 13 nibbles was the poor scan.

Size (I, from N and V; M for one variable): if the offset is 0, the directory has 18 nibbles. Otherwise go to (address of the offset field + offset), skip the name (2 + 2·count + 2), skip that object; the directory ends there.

M: HOME (USEROB, 1.3 of section 3) is a directory object too: it starts with `69A20` at the address in 80711.

### 1.6 Files from another ROM revision

- An object holds pointers into ROM: in composites (1.4) and as element prologues. Supported entries are the same in all versions of the HP 48 (F 8.14). User RPL commands compile to such pointers (P 2.4, V's example, M), so user programs from another revision should work (I).
- M adds a doubt: revision K also compiles small integers to pointers to ROM constants (1.3). Whether these constants are supported entries, and so at the same address in all revisions, was not checked (gap 16).
- System RPL and machine code may use unsupported entries. These "will not be the same on all versions" (F 8.14). Programs from the SX "crash the GX" when they use RAM addresses of the SX (R, note by J. Horn).
- Recommended: accept any letter, as E does, and show it (I). The calculator, not the emulator, then decides what works, as on a real device.

## 2. Text (ASCII) transfer file

### 2.1 Header

`%%HP: T(t)A(a)F(f);` — written by the calculator when it sends in ASCII mode, and read when it receives (F 6.12, H "When an HP 48 sends an object, it automatically appends a header").

| Field | Values | Meaning | Source |
|---|---|---|---|
| T | 0, 1, 2, 3 | translation mode, as TRANSIO | F 6.12, H TRANSIO, U p. 27-16 |
| A | D, R, G | angle mode: degrees, radians, grads | F 6.12 |
| F | `.` or `,` | fraction mark | F 6.12 |

- Fields can be left out: F 5 shows a file with `%%HP: T(3);` only.
- F 6.12 writes the header once as `%HPHP: T(3)A(D)F(.);`. All examples and H write `%%HP:`. Taken as a typo (Disagreements).
- The header affects only ASCII transfers, not binary ones (F 6.12).

### 2.2 Translation modes

From U p. 27-16, H TRANSIO, F 6.12:

| T | Sent by the HP 48 | Received by the HP 48 |
|---|---|---|
| 0 | nothing changed | nothing changed |
| 1 (default) | LF → CR LF | CR LF → LF |
| 2 | as 1; `\` → `\\`; codes 128–159 → trigraphs | as 1; `\\` → `\`; trigraphs and `\000`–`\159` → character |
| 3 | as 1; `\` → `\\`; codes 128–255 → trigraphs | as 1; `\\` → `\`; trigraphs and `\000`–`\255` → character |

`\nnn` is a backslash and three decimal digits (U). F 6.12: with mode 0, received line ends stay in the object and show as black squares.

### 2.3 Trigraphs for codes 128–255

From the scanned table of U p. 27-16. A code in the range of the mode that is not listed is written as `\nnn` (U: "nnn other \nnn").

| Code | Text | Code | Text | Code | Text |
|---|---|---|---|---|---|
| 128 | `\<)` | 142 | `\<-` | 156 | `\PI` |
| 129 | `\x-` | 143 | `\\|v` | 157 | `\GW` |
| 130 | `\.V` | 144 | `\\|^` | 158 | `\[]` |
| 131 | `\v/` | 145 | `\Gg` | 159 | `\oo` |
| 132 | `\.S` | 146 | `\Gd` | 171 | `\<<` |
| 133 | `\GS` | 147 | `\Ge` | 176 | `\^o` |
| 134 | `\\|>` | 148 | `\Gn` | 181 | `\Gm` |
| 135 | `\pi` | 149 | `\Gh` | 187 | `\>>` |
| 136 | `\.d` | 150 | `\Gl` | 215 | `\.x` |
| 137 | `\<=` | 151 | `\Gr` | 216 | `\O/` |
| 138 | `\>=` | 152 | `\Gs` | 223 | `\Gb` |
| 139 | `\=/` | 153 | `\Gt` | 247 | `\:-` |
| 140 | `\Ga` | 154 | `\Gw` | | |
| 141 | `\->` | 155 | `\GD` | | |

In the cells with `\\|`, the first backslash only escapes the table bar of Markdown: the text is backslash, bar, letter. For 216, the scan does not show whether the second character is the letter O or the digit 0 (gap 4). F 5 confirms `\->`, `\v/`, `\GS`, `\<<`, `\>>` in real files.

M: in the character set of revision K, « is code 171 and » is code 187: strings with these codes, put into RAM, were parsed as program delimiters (2.4).

### 2.4 How the calculator turns received text into an object

- RECV, RECN, KGET, and SERVER look at the start of the file. A `%%HP:` header means ASCII, `HPHP48-` means binary. Flag −35 (I/O data format) matters only when there is no header (H RECN, RECV).
- Without a header, flag −35 tells the calculator "whether to attempt parsing the incoming data" (H KGET). With −35 clear (ASCII) it parses; with −35 set (binary) it stores the bytes as a string (I, from H and F 6.11).
- The settings of the header are used while the text is read (F 6.12). Whether the calculator changes its own modes for good, or only for the parse, is not documented (gap 5).
- With the wrong fraction mark in the header, the transfer stops with "Invalid Syntax" (F 6.12).
- Without a header, `3,4` read with the dot setting becomes an object that holds the two reals 3 and 4 like a program without `« »` (F 6.12). So several objects in one file become one program-like object, and the text is **parsed, not evaluated** (I, from F 6.12). STR→ instead parses and evaluates.
- SERVER also accepts Kermit host commands: up to 89 characters typed into the command line and executed (H SERVER).

**The two parsers of the ROM, measured (M).** A string was put on level 1 by the RAM path of 3.7, then a secondary `D9D20` + one pointer + `B2130` on top of it, and EVAL was pressed. Both words are in B (20.3): `palparse` 238A4 `( $ -> ob TRUE )` or `( $ -> $ #pos $' FALSE )`, and STR→. For STR→, B's index gives `xSTR>` as 1CE33; on revision K that address is wrong (EVAL gave an error); the pointer that revision K compiles for the typed command `STR→` is **1CB26**, and it worked.

| Text | palparse 238A4 (parses only) | STR→ 1CB26 (parses and evaluates) |
|---|---|---|
| `« 2 * »` | TRUE, and a secondary `:: 2349C « 2 * » ;` that shows as `« 2 * »`; EVAL of it pushes the bare program | the bare program `« 2 * »`, equal to a typed one |
| `1 2 +` | a secondary `:: 1 2 + ;`, shown as `1 2 +` without `« »` | 3 |
| `3 4` | a secondary `:: 3 4 ;`, shown as `3 4` | 3 and 4 on two levels |
| `42.5` | the bare real | the real |
| `{ 1 "A" }` | the bare list, equal to a typed one | the list |
| `HELLO` | the bare global name `'HELLO'` | `'HELLO'` (no such variable; an existing variable would be evaluated) |
| `« 2` | `« 2 »`: the parser closes the program, as the command line does | `« 2 »` |
| empty | an empty secondary | nothing |
| `{ 1 ]`, `)`, `1 2 }` | FALSE, the position as a system binary (6, 2, 6), the bad token as a string, the original string below | error "Invalid Syntax"; the string stays on the stack |

- palparse gives exactly what F 6.12 says of Kermit for several objects: one program-like secondary that is shown without `« »`. So Kermit ASCII receive probably uses palparse or the same parser (I, strong). Whether Kermit unwraps the `:: 2349C ob ;` around a single program, as EVAL does, is not known (gap 6).
- palparse evaluates nothing: no variable is recalled and no command runs. It leaves its result in the temporary area (it is reachable by the stack only).
- A bare name such as `HELLO` stays a name; STR→ would run a program stored under that name.

### 2.5 What the calculator writes in ASCII mode

- The header with the current TRANSIO mode, angle mode, and fraction mark (F 6.12, H).
- Then the object as text, as it is edited: the example in F 10 shows `DIR` … `END` with indented programs over several lines (F 10, F 5). The exact rules for line breaks, indentation, and the number format are not documented (gap 7). B 20.3 names the internal words `DO>STR` 14088 (→STR) and `EDITDECOMP$` 15A0E (text for editing); not measured.
- Line ends CR LF for T ≥ 1, trigraphs for T = 2 and 3 (2.2).
- HP recommends ASCII mode when the object is to be edited on the computer, binary otherwise (U p. 27-10). ARCHIVE always sends binary (U p. 27-12).

## 3. RAM layout that matters for the stack

### 3.1 Pointers kept in RAM (GX)

| Address | HP name | Meaning | Source |
|---|---|---|---|
| 806E9 | TEMPOB | start of the temporary object area | R, V; M (815A2 after a memory reset, unchanged by all tests) |
| 806EE | TEMPTOP | top of the temporary object area = start of the RPL return stack | R, V; M |
| 806F3 | RSKTOP | top of the RPL return stack; saved register B | R, A 64.2.2; M |
| 806F8 | DSKTOP | level 1 of the data stack; saved register D1 | R, A 64.2.2; M |
| 806FD | EDITLINE | R: pointer to the command line. M: it points right behind the 00000 that ends the data stack, also while a command line is open; the 5 nibbles there stay 00000. It is the bottom of the data stack, not the text of the command line | R, V, M |
| 80702 | TEMPENV | temporary (local variable) environments | R; M: 30 (hex) nibbles above EDITLINE in all measured states |
| 80711 | USEROB | HOME directory | R; M: points to a directory object (BFF42 after a reset) |
| 8072F | INTRPPTR | saved register D0, the RPL instruction pointer | R, A 64.2.2; M: 048A4 at every key wait, 041C0 while off |
| 807E8 | RAMEND | end of RAM | R; M: C0000 |
| 807ED | AVMEM | free memory without garbage collection; saved register D | R, A 64.2.2; M: see 3.4 |
| 80669 | KEYBUFFER | key buffer, 34 nibbles, at most 15 keys | R, V |
| 806D0, 806D5, 806DA | VDISP2, ADISP, VDISP | menu grob, stack grob, shown grob | R; M: 80CE6, 80E0A, 80E0A |
| 8084F | — | system flag −51 (fraction mark) is bit 2 (value 4) of this nibble: set = comma, clear = dot | M (below) |

**Flag −51 (M, 2026-12-27).** `-51 CF` and `-51 SF` were entered five times in turn on an empty stack, and the RAM was compared after each: only three nibbles followed the flag every time, 8084F (0 when clear, 4 when set), 805F7 (3 / D), and 805F9 (2 / 0). `-52 SF` after `-51 CF` changed 805F7 and 805F9 in the same way (to D and 0), so these two follow the command SF or CF, not the flag; 8084F is the flag. `-52 SF` then set bit 3 of the same nibble (0 → 8). So the system flags lie bit by bit from 80843 on, flag −n in nibble 80843 + ⌊(n − 1)/4⌋, bit (n − 1) mod 4 (I for flags other than −51 and −52). With −51 set, `1.5` showed as `1,5`.

R and A agree on these GX values, and M confirms them for revision K (all pointers changed as expected while objects were typed, pushed, and collected).

The order in RAM, from low to high addresses, after V chapter 8: reserved RAM from 80000, display grobs, temporary objects, return stack (growing up), **free memory**, data stack (growing down), command line, undo stack and local variables, loop data, user variables (HOME), port 0 backups. M agrees for the measured part: TEMPOB < TEMPTOP < RSKTOP < free < DSKTOP < EDITLINE < TEMPENV < USEROB < RAMEND.

### 3.2 Data stack

- The stack holds 5-nibble addresses of objects, not objects (P 2.5, A 35). DSKTOP points to the address of level 1; level 2 lies 5 nibbles higher (A 35, V, M).
- The last level is followed by 00000, and EDITLINE points right behind it (M). So the depth is (EDITLINE − DSKTOP) / 5 − 1, and an empty stack shows 00000 at DSKTOP (M).
- A push is: DSKTOP − 5, write the address (A 56, M).
- Typed reals 1, 2, 3, 4 are on the stack as addresses in ROM (M, 1.3): a level may point into ROM; a save must read the object there.

### 3.3 Temporary object area

- New, unnamed objects live in the temporary object area. An object stays there as long as any pointer refers to it (P 2.5).
- No memory is freed until the system runs out (M = 0). Then garbage collection deletes all unreferenced temporary objects (P 2.5). M: the user command MEM ran a garbage collection that moved TEMPTOP from 89CC6 down to 81BAA; objects pushed by the RAM path survived it and still showed right.
- **Entry layout (M, closes gap 8):** the area starts at TEMPOB with 00000. Each entry is a flag nibble 0, then the object, then a 5-nibble length of the whole entry = size of the object + 6. Example after `1 ENTER` and the start: `0` `47A20 FEF30 B2130` `51000` (a list of 15 nibbles, length 21). The order of V is right.
- **GETTEMP 039BE (M):** called with C(A) = size of the object. It writes the flag 0 at the old TEMPTOP and the length n + 6 at old TEMPTOP + 1 + n, moves the RPL return stack up by n + 6 (TEMPTOP and RSKTOP both + n + 6), and returns with D0 = old TEMPTOP + 1 (where the caller writes the object) and D1 = the address of the length field. Seen in four calls while `"AB"` was typed and entered.
- The return stack starts right at TEMPTOP (V, R, M). Growing the temporary area therefore means moving the whole return stack up.

### 3.4 Free memory

- **M, closes the disagreement:** at every key wait, AVMEM = ⌊(DSKTOP − RSKTOP) / 5⌋, so it counts **5-nibble units**, as A says. Checked in three states (0BBC4, 0BAFD, 0B9F5). R's "nibs" is wrong.
- The user command MEM forces a garbage collection; the internal MEM entry does not (B). M: MEM did so.
- Error 001 is "Insufficient memory" (B, SETMEMERR at 04FB6).

### 3.5 Entry points

| Address | Name | Does | Source |
|---|---|---|---|
| 039BE | GETTEMP | allocates C(A) nibbles in the temporary area (3.3) | A 56, B; M |
| 05B7D | MAKE$N | reserves a string of C(A) characters | A 64.2.4 |
| 0679B | SAVPTR | saves D0, D1, B, D to RAM | A 64.2.2; the code of VERSTRING starts with a call to it (M) |
| 067D2 | GETPTR | loads them back | A 64.2.6 |
| 05143 | GETPTRLOOP | loads them and continues RPL | A, N |
| 03019 | SKIPOB | D0 → after the object at D0 | A 64.2.3 |
| 0670C, 066B9 | MOVEDOWN, MOVEUP | copy C(A) nibbles | A 64.2.5 |
| 05F42 | GARBAGE | forces garbage collection, `( -> )` | B, N, F 8.15 (supported) |
| 6385D, 6384E | D1=DSKTOP, D0=DSKTOP | load the stack pointer | B, R |
| 30794 | VERSTRING | `( -> "HPHP48-?" )`, a primitive code object | F 8.15; M |
| 238A4 | palparse | `( $ -> ob TRUE )` / `( $ -> $ #pos $' FALSE )` | B 20.3; M |
| 1CB26 | STR→ (user command) | parses and evaluates | M (B's 1CE33 fails on K) |
| 14137 | DOSTR> | internal STR→ | B 20.3; not measured |
| 03A81, 03AC0 | TRUE, FALSE | primitive code objects | M |
| 39144 | ClrDAsOK | "Redraws the whole display" | B 15; not measured |
| 3947B | SetDA1Bad | marks the status area for a redraw | B index; not measured |
| 39BAD | DispStack | `( -> )`, unsupported-static | F 8.15; not measured |
| 04714 | GETTOUCH | pops a key from the buffer | B |
| 41F65 | WaitForKey | waits for a full key press, in low power | B, P, F 8.15 |
| 04912 | LiteSlp | light sleep; unsupported | B |
| 53A4A | EditLExists? | true if a command line exists; a primitive code object on K | B (index), M (form only) |
| 4488A | NoEditLine? | a secondary on K | B (index), M (form only) |

**Danger:** GETTEMP and MAKE$N jump to the RPL error handler when memory is short (A 64.2.4). Called from outside the RPL loop, that would leave the machine in an unknown state. The RAM path of 3.7 calls no entry, and checks the free memory itself.

### 3.6 Registers at the key wait (M, closes gap 9)

At the key wait of the stack the processor sleeps (SHUTDN) with:

- PC = 0497F, OUT = 1FF, key interrupts on, not in an interrupt; the hardware return stack starts with 04922, 42096, 42091 (3.8).
- D0 = 807ED and D1 = 0010E: not the RPL pointers. The RPL registers are in RAM: D1 in DSKTOP, D0 in INTRPPTR (048A4).
- B(A) = RSKTOP and D(A) = AVMEM still hold the same values as RAM, but the program loads them again from RAM when it wakes: in a run that changed only RAM (TEMPTOP, RSKTOP, DSKTOP, AVMEM), B(A) followed the new RSKTOP after the next key, and everything worked. Updating B and D as well also worked. Recommended: update both, it costs nothing.
- Each timer tick wakes the processor, and it sleeps again at the same place with the same registers.
- Off (OFF, RS ON): PC = 04376, OUT = 000, key interrupts off; INTRPPTR = 041C0.
- A running program does not sleep: during `4 WAIT` the processor ran without SHUTDN for the whole time, with the busy annunciator on.

### 3.7 Push an object by RAM (M, with the measured layout)

Measured in two runs (with and without updating B and D): a real, a string, the program `« 2 * »`, the list `{ 1 "A" }`, and the program `« 1 2 3 »`, made by a calculator and pushed into a fresh one at the key wait of the stack:

1. n = size of the object; entry = n + 6. Check DSKTOP − RSKTOP ≥ entry + 10 (free for the entry, one stack level, and a margin; the exact margin of the ROM is not known).
2. Move the nibbles TEMPTOP … RSKTOP − 1 up by `entry`, from the top down.
3. Write 0 at the old TEMPTOP, the object at old TEMPTOP + 1, the 5-nibble length `entry` behind it.
4. TEMPTOP += entry, RSKTOP += entry.
5. DSKTOP −= 5; write old TEMPTOP + 1 there.
6. AVMEM = ⌊(DSKTOP − RSKTOP) / 5⌋; set B(A) = RSKTOP and D(A) = AVMEM.

Result: the stack showed `42.5`, `"HI"`, `« 2 * »`, `{ 1 "A" }`, `« 1 2 3 »` after ON (3.9); the objects read back equal nibble by nibble; EVAL, +, ENTER (DUP), DROP, SWAP, ×, EVAL of the pushed program with 5 (gave 10), MEM with a garbage collection, and three more pushes of a program followed by MEM all worked without a crash or a wrong value.

### 3.8 What a load must check (M, closes gaps 10 and 11 for revision K)

The RPL return stack (TEMPTOP … RSKTOP, 5 nibbles each, from the bottom) and two nibbles of reserved RAM tell the states apart. Measured states:

| State | Asleep, OUT 1FF | RPL return stack, from the bottom | 80805 bit 1 / 8080A bit 0 |
|---|---|---|---|
| stack, any menu (MTH, PRG, VAR), shift or alpha pending, error message shown, after ON, after CONT | yes | exactly 8 entries: 00000, 38598, 385B6, 385CA, 4204B, 420AF, 42190, 421C2 | clear / clear |
| command line open (digits, alpha text, quotes; also in the VAR menu and in a halted program) | yes | as above (8, or as the halted state) | **set / set** |
| program halted by HALT or PROMPT | yes | 16 entries; the 4th is 385D4, and the top six are again 385B6, 385CA, 4204B, 420AF, 42190, 421C2 | clear / clear |
| MODES input form, choose box of SOLVE, TIME form, MatrixWriter, PICTURE, interactive stack, `0 WAIT` key wait | yes | 14 to 20 entries; the 4th is 385D4, and the entry below 4204B is not 385CA (38B22 in the measured cases) | 80800 … 8080F differ widely |
| program running (`4 WAIT`, any computation) | **no** | — | — |
| off | asleep, **OUT 000**, key interrupts off | 5 entries ending with 3E100 | — |

Rule recommended for the story (revision K):

1. The processor is asleep, not in an interrupt, OUT = 1FF, and key interrupts are on. This excludes a running program and the calculator switched off.
2. The top six entries of the RPL return stack (RSKTOP − 30 … RSKTOP − 1) are 385B6, 385CA, 4204B, 420AF, 42190, 421C2: the key wait of the stack. This excludes input forms, choose boxes, the MatrixWriter, the PICTURE screen, the interactive stack, and key waits of programs.
3. No command line: bit 1 of nibble 80805 and bit 0 of nibble 8080A are clear (both were set in every measured command line, clear in every other state). An alternative is the depth: refuse if not exactly 8 entries, which also refuses a halted program.
4. A halted program passes rules 1–3. At a halt the user may type and enter objects on a real calculator, so a load is as safe as an ENTER. Refuse it only if the story wants that: then require exactly 8 entries.
5. Free memory as in 3.7, step 1. If it is short, refuse with "Insufficient memory" and suggest MEM or deleting objects.

The hardware return stack is a weaker sign: its 4th and 5th entries change with the last menu or key (3F054/3F04F at the plain stack, 3BF03/4109E in VAR, 3A30F/3A30A after a program, 39872/39862 after other menus), and with a command line its second entry is 42091 instead of 42096.

These addresses hold for revision K only; the epic guarantees no other revision. For another revision letter, refuse the load with a reason (I).

## 4. Knowing that the program waits for a key

- Idle, as seen in the hardware document (hardware 5.3, K): SHUTDN with OUT = 1FF, 12F = 7 (or 5), display on. Off: OUT = 000, INTOFF, display off. M agrees (3.6).
- RPL programs wait for keys with WaitForKey, which keeps the calculator "in a low-power state until a key is pressed" (P 21.2, B). M: such a key wait (`0 WAIT`) sleeps at the same PC as the stack, but its RPL return stack differs (3.8).
- **Command line.** M: see 3.8, rule 3. EDITLINE does not show it (3.1).
- **Other environments** (input forms, choose boxes, the matrix writer, the plot screens, the interactive stack): M, see 3.8, rule 2.
- **Display (M, closes gap 12).** After a push by RAM, the stack area is not redrawn: not after 2 s, not after LS LS, not after RS RS. **ON** (CANCEL) redraws it, and changes nothing else in the measured cases: no menu change, no change of the stack; in a halted program it keeps the halt. So the plugin should press ON after a load (or include ClrDAsOK, 39144, in a helper secondary; not measured).
- E only warns "Be sure that the emulator isn't busy before doing this", and has an optional "Load Object Warning" box (E).

## 5. Ways to load and save

| Way | Load binary | Load text | Save | For | Against |
|---|---|---|---|---|---|
| **Direct RAM** | yes | only as a string | yes | M: works (3.7); no keys but ON, fast, works for every object, also those without a text form (code, library, backup) | The emulator keeps five pointers and the temporary area right by itself; the state check (3.8) holds for revision K only |
| **Entry points** (emulator sets registers, runs GETTEMP, returns) | yes | only as a string | not needed | The ROM keeps its own bookkeeping | Not needed: the RAM path is measured. An error inside jumps into RPL error handling (3.5) |
| **Typed keys** | no | yes, short texts | no | Uses only what a user can do | Slow, alpha mode, menus; trigraphs; the command line evaluates |
| **Push a string, then a helper secondary, then EVAL** | no | yes | no | M: the ROM's own parser, full character set, one key. With palparse 238A4 nothing is evaluated | The emulator converts the header (trigraphs, line ends; A and F, gap 5). The result for a single program is wrapped (2.4) |
| **Serial port with Kermit** | yes | yes | yes | The standard way on the real device | Out of scope in this epic |

### Recommendation (M where measured, else I)

- **Load binary:** direct RAM by 3.7 after the checks of 3.8, then press ON to redraw. Measured to work, including garbage collection.
- **Save:** direct RAM, read only. Read DSKTOP, the address on level 1 (it may point into ROM), the size by 1.3, and write `HPHP48-` and the revision letter of the loaded ROM (`K`; VERSTRING agrees). Refuse an empty stack (depth 0, 3.2), a primitive code object, and an unknown prologue. Saving needs no state check beyond "asleep at a key wait", because nothing changes; refusing while a command line is open is still wise, because the user sees the command line and not level 1.
- **Load text:** convert in the emulator (header, CR LF, trigraphs by 2.2 and 2.3), push the text as a string by 3.7, push the helper secondary `D9D20 4A832 B2130` (palparse), and press EVAL. Then, by RAM: if level 1 is FALSE (03AC0), drop four levels and refuse with "Invalid syntax" and the position from level 3; if it is TRUE (03A81), drop it. The parsed object stays on level 1, not evaluated, as Kermit would leave it for several objects. A single program comes wrapped as `:: 2349C prog ;`; it shows and evaluates as the program, but its bytes differ, so a save would write the wrapper. Either unwrap it (pointer to the inner object, which is allowed in the temporary area by P 2.5; not measured) or replace palparse by STR→ 1CB26 and document that STR→ evaluates bare commands and names (2.4).
- **Save as text** (a later option): needs the decompiler of the calculator (→STR, `DO>STR` 14088 by B); the exact format of 2.5 is not documented.

## 6. Disagreements and gaps

### Disagreements

| Point | Sources | Settled | Reason |
|---|---|---|---|
| Unit of AVMEM / D | A: 5-nibble units. R: nibbles | **5-nibble units** | M: AVMEM = ⌊(DSKTOP − RSKTOP)/5⌋ |
| Header text | F 6.12 once `%HPHP:`; all examples, H: `%%HP:` | `%%HP:` | typo |
| Empty directory | V: 13 nibbles. N's layout: 18 | **18** | M: `69A20 FF7 00000 00000` |
| Prologue of the real | V's scan reads 02983 | **02933** | M |
| Prologue of array in N | N's header 029E8, its field line 029EB | 029E8 | M: 029E8 is a prologue |
| Field sizes of the XLIB name | V's scan: 5 nibbles each. P, N: 3 each | 3 | P is HP; V's example `29E20 200 361` has 3; not measured |
| Address of STR→ | B's index: xSTR> 1CE33 | **1CB26** on K | M: 1CE33 fails, 1CB26 is what K compiles |
| Meaning of EDITLINE | R: pointer to the command line | bottom of the data stack | M (3.1) |

### Gaps

Closed by M: 3 (empty directory), 8 (entry layout), 9 (registers at the key wait), 10 and 11 (for revision K, 3.8), 12 (ON redraws), 13 (RAM addresses and the measured entries for K), 14 (STR→ 1CB26; palparse 238A4 parses without evaluating). Still open:

1. What the calculator does with a binary header whose letter is not its own revision.
2. The value of the pad nibble when the object has an odd nibble count, and what the calculator does with trailing bytes.
4. Code 216: `\O/` with the letter O or `\0/` with the digit 0.
5. Whether a received `A(…)` and `F(…)` change the calculator's modes for good.
6. What Kermit receive does exactly: whether it uses palparse, whether it unwraps a single program, and what it does with text that does not parse (palparse returns FALSE with the position; 2.4).
7. The text format the calculator writes in ASCII mode (line breaks, indentation, numbers).
15. Voyage's chapter on memory (V ch. 8) has a scrambled text layer (no longer needed for gaps 3 and 8).
16. Whether the ROM constants that revision K compiles for small integers (2A2C9 …) are at the same address in other revisions.
17. The exact minimum of free memory the ROM keeps for a push; 3.7 uses a margin of one level plus 5 nibbles.
18. Whether a pointer to an object inside a temporary object (to unwrap palparse's result) survives garbage collection on the GX; P 2.5 suggests yes.
19. The meaning of the other nibbles of 80800 … 8080F, and of 80801 (4 at the stack, 0 in forms and the interactive stack).

## 7. What was measured (revision K)

All with the throwaway program of section 8, 2026-12-27:

1. The 5 nibbles at each prologue address of 1.3 and at 0312B: all prologues start with 028FC; SEMI is a primitive code object.
2. VERSTRING: a primitive code object that pushes `HPHP48-K`.
3. Registers and RAM pointers at the key wait in 20 states: stack with and without objects, menus, shift and alpha pending, error message, command line in several forms, MODES form, choose box, TIME form, MatrixWriter, PICTURE, interactive stack, HALT and PROMPT, CONT, `0 WAIT` key wait, `4 WAIT` running, off, on again (3.6, 3.8).
4. GETTEMP while `"AB"` was typed and entered: entry layout and pointer changes (3.3); AVMEM unit (3.4).
5. CRDIR of an empty directory and of one with a variable (1.5).
6. Keys after a push by RAM: none, LS LS, RS RS, ON (4).
7. A full round trip of five objects by RAM, with operations and garbage collection (3.7).
8. Text into objects with palparse and STR→ for 11 texts (2.4).
9. The RAM place of system flag −51 (3.1), with `-51 CF`, `-51 SF`, and `-52 SF`, in the same way with the engine of the repository and a throwaway test, not kept.

## 8. The throwaway program

A test project outside the repository, written on 2026-12-27 and not kept. It used the engine of the repository with the internal classes made visible, stepped the machine itself, and read and wrote nibbles of the memory and registers of the processor from outside. The engine offers none of this today. Story 4 therefore needs:

- reading and writing a nibble at an address of the processor;
- reading whether the processor sleeps, is in an interrupt, its OUT register, and whether key interrupts are on, and writing B and D;
- an action that runs at the next sleep at the key wait, as the setting of the clock already waits for it (hardware 12.3), followed by a key such as ON or EVAL.

## 9. Own choices of story 4

Choices of the story *Users load and save programs of the HP 48GX as files*, where no source decides (I, or the user's decision):

- **Header letter:** any eighth byte after `HPHP48-` is accepted (gap 1); a file that starts with `HPHP49-` is refused. Only the calculator must have revision K (3.8).
- **Bytes after the object** in a binary file are ignored, however many there are, so that files padded by other tools load (decision of the user, 2026-12-27, gap 2). **Pad nibble on save:** 0.
- **Damaged objects:** an object whose size walk (1.3–1.5) reaches the end of the file, holds an unknown prologue, or nests deeper than 256 levels is refused. A pointer element of 80000 or higher inside a loaded composite is refused as damaged (P 2.5). A save does not check this.
- **Text header:** it ends at its first `;`, or at the end of its first line if it has none. A missing T counts as 1, a missing F as the calculator's own mark (flag −51, 3.1); A is ignored. An unknown T or F is refused. T(2) translates only `\nnn` and trigraphs up to code 159, T(3) up to 255; code 216 is read as `\O/` and as `\0/` (gap 4).
- **Fraction mark:** when F differs from flag −51, `.` and `,` are swapped outside of strings (between `"` and `"`) before the parse.
- **Text load:** the engine first presses ON, so that no pending shift or alpha (which 3.8 counts as the stack) changes the next key, and waits for the key wait of the stack again. Then it pushes the text as a string and the helper `:: palparse ;` (2.4), with room for both entries, two stack levels, and the margin of 3.7, and presses EVAL; the keys of the user wait until it is done. TRUE: the object stays; `:: 2349C program ;` is replaced by a copy of the program (avoids gap 18); an empty secondary is refused as "no object". FALSE or anything else: the stack goes back to its old depth, and the text is refused; for FALSE with the line and the column in the file of the bad token (position on level 3 minus the length of the token on level 2). If the program is not at the key wait of the stack after EVAL, the engine presses ON and waits for it before it puts the stack back; if it still is not there, the stack stays as it is. Only the stack goes back: the string and the helper stay in the temporary area until the next garbage collection, and LAST ARG may hold the helper. Then ON.
- **Text with only spaces and line ends** is refused before the parse.
- **Files over 512 KB** are refused before they are read.
- **Display:** after each load, also a refused text parse, the engine presses ON (4).
- **A cancel** ends a transfer that waits; during a text parse, the parse is finished first and the stack goes back to its old depth.

## 10. Own choices of the web model

The web model in calcseum-models follows the sections 1 to 4 and 9, with the same reasons and the same bytes. These points are its own (story *Users load and save programs of the HP 48GX in the browser*):

| Point | Choice |
|---|---|
| Entries | only while a program runs; the desktop plugin always has them and gives a reason without a ROM |
| Name of the file | always `object.hp`; the browser adds a number if the name exists |
| Longest wait of a save | 4 s after the choice, in the time of the device, because the web app takes a file only for 5 s. Then the save is cancelled, and a message says that nothing was saved. A timer and each frame check it, so that a frame after a pause cannot save late. A load waits without a limit |
| Start of a parse | the limit of 2 s for EVAL counts in the time of the machine. The web engine moves the origin of this time back by whole seconds, and the start of the parse with it |
| Message | over the calculator, until its button, Enter, or Esc closes it. All held keys go up when it appears, and no key reaches the calculator while it is shown. A key that the system repeats does not close it. The calculator runs on. A new reason replaces the one before |
| File that cannot be read | `The browser cannot read the file.`, without the reason of the browser |
| Change of the ROM | ends a load or a save that waits, and a load whose file is still being read, without a message. A started parse is finished first, and the stack goes back to its old depth (9) |
| Hidden page | a load that waits goes on at the return, a save only within its 4 s. A started exchange is finished first; hp48gx-hardware.md, 12.7, says when the memory is stored |
