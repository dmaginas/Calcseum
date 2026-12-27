# HP 48GX processor

What the emulator has to reproduce, in our own words: the Saturn processor of the HP 48GX. HP calls the core 1LT8; the chip around it is Clarke in the HP 48SX and Yorke in the HP 48GX. No source code of an emulator was read. All sources were read on 2026-12-27.

## Sources, best first

| | Source | Use |
|---|---|---|
| **C** | HP, 1LT8 specification A-1LT8-0601-1 ("Clarke"), chapters 4 to 7 and 16: <https://literature.hpcalc.org/community/clarke-spec.pdf>. The text layer of the instruction tables is damaged; read the scan, printed pages 22 to 39 and 51 | Best source: HP's own description of this core, with all instructions, flags, cycles, and don't-care bits |
| **S** | HP, SASM.DOC, manual of the Saturn assembler: <https://www.hpcalc.org/contents/4263/Hptools/doc/SASM.DOC> | Exact effect of each instruction, carry, sticky bit, jump origins. Its cycles are those of older chips |
| **I** | HP, HP-71 Hardware IDS (1LF2, the first Saturn): <https://literature.hpcalc.org/community/hp71-ids-hardware.pdf> | Origin of S; no instructions of later chips |
| **T** | Telchar, "Les cycles du Saturn", 2001: <https://www.hpcalc.org/details/4923> | Measured times for the HP 48G/GX, with memory and odd addresses |
| **K** | Dan Kirkland and Mika Heiskanen, "HP48GX Cycle Counts", 1996: <https://www.hpcalc.org/details/1707> | Second measurement for the HP 48GX |
| **B** | Dan Kirkland, note on `r=r+CON`, 1994: <https://www.hpcalc.org/details/6722> | The error of this instruction |
| **G** | Alonzo Gariepy, HP28S Processor Notes, 1989: <https://www.hpcalc.org/hp28/docs/procnotes.txt> | Second opcode map, with other mnemonics |
| **M** | HP 48SX MLDL manual, 1991: <https://literature.hpcalc.org/community/hp48sx-mldl.pdf> | Which operations follow the decimal mode |
| **A** | HP, 49g+/48gII Advanced User's Reference, section 4.2: <https://literature.hpcalc.org/official/hp49gplus48gii-aur-en.pdf> | Cross-check; describes an emulated Saturn with extra instructions |
| **N** | Derek Nickel, Saturn Instruction Set: <https://www.hpcalc.org/details/6856> | Third opcode map |
| **X** | Matthew Mastracci, Guide to the Saturn Processor: <https://grack.com/writing/saturn/>; hpcalc.org 1753 offers a file of the same size | Overview; its instruction part is unfinished |
| **J** | Courbis and Lalande, HP 48S/SX Machine Language: <https://literature.hpcalc.org/community/hp48-ml.pdf>, damaged text | Key masks of IN and OUT |
| **F** | Fernandes and Rechlin, Introduction to Saturn Assembly Language: <https://hpcalc.org/contents/1693/asmtut.pdf> | Cross-check |

The Advanced User's Reference of the HP 48G series has no chapter about the processor.

A letter in brackets names the source of a statement. **Own choice** marks a decision without a source. No source describes the core of the Yorke chip itself; X says that it is the 1LT8, and T and K measured it.

## Registers (C, S)

Nibble 0 is the lowest. Bits of a nibble count from 0, the lowest.

| Name | Bits | Purpose |
|---|---|---|
| A, B, C, D | 64 each | Working registers. Only A and C reach memory, R0 to R4, D0, D1, and PC |
| R0 to R4 | 64 each | Scratch registers: copy and exchange only |
| D0, D1 | 20 each | Addresses of data. A transfer does not change them (C) |
| P | 4 | Pointer to a nibble of a working register |
| PC | 20 | Address of the next instruction, in nibbles |
| RSTK | 8 × 20 | Return stack |
| ST | 16 | Program status bits. Bits 0 to 11 also as one register; bits 12 to 15 only one by one |
| HST | 4 | Hardware status: bit 0 XM (module missing), 1 SB (sticky bit), 2 SR (service request), 3 MP (module pulled) |
| Carry | 1 | |
| Mode | 1 | HEX or DEC. A program cannot read it |
| IN | 16 | Read only. Bits 0 to 8 keyboard, 15 ON. Bits 9 to 14 always read 0 (C) |
| OUT | 12 | Write only. Bits 0 to 8 keyboard, 11 beeper. Bits 9 and 10 have no effect (C) |
| Interrupt state | | "In the interrupt routine", keyboard interrupts masked or not, and the keyboard state machine; see below |

- An address counts nibbles, 0 to FFFFF. All address arithmetic is modulo 2^20 (own choice for PC and for a transfer that passes FFFFF; for D0 and D1: C).
- Memory order: the lowest address holds the lowest nibble of the field. The same holds for constants, addresses, and offsets inside an instruction (C, S). Example: `LCHEX 9876` is stored as `3 3 6 7 8 9`, and with P = 0 gives C nibbles 3 to 0 = 9 8 7 6.
- Memory without a device reads as 0. An instruction there is `00`, RTNSXM (C).

### Start (C, section 5.5)

| After a hardware reset | Value |
|---|---|
| PC | 00000 |
| Mode | HEX |
| HST | 0 |
| RSTK | Pointer to its start; emulate as eight zeros |
| Interrupts | Not in the interrupt routine, keyboard interrupts on (as INTON), state machine at its start |
| Bus | RESET is sent to all devices |
| A to D, R0 to R4, D0, D1, P, ST, Carry, OUT | Not stated. Own choice: 0 |

The specification states PC, HEX, and the RESET for a reset during standby; since a reset also stops a running processor, this covers every reset (own reading).

## Fields (C, S)

`a` and `b` are two forms of the same table. `f` includes the A field.

| Field | a | b | f | Nibbles | d |
|---|---|---|---|---|---|
| P | 0 | 8 | 0 | P | 1 |
| WP | 1 | 9 | 1 | 0 to P | P + 1 |
| XS | 2 | A | 2 | 2 | 1 |
| X | 3 | B | 3 | 0 to 2 | 3 |
| S | 4 | C | 4 | 15 | 1 |
| M | 5 | D | 5 | 3 to 14 | 12 |
| B | 6 | E | 6 | 0 and 1 | 2 |
| W | 7 | F | 7 | 0 to 15 | 16 |
| A | – | – | F | 0 to 4 | 5 |

- The b form is a + 8. For `f`, bit 3 is a don't-care except in 7 and F: 8 to E mean the same as 0 to 6 (C). HP's assembler never produces them.
- WP never wraps: with P = 15 it is the whole register. Only LC and LA wrap from nibble 15 to nibble 0 (C, S).
- An operation leaves all nibbles outside the field as they are (C).
- `d` is the number of nibbles, used for the cycles.

## Opcode map

How to read the tables:

- Upper-case digits and digits 0 to 9 are fixed nibbles, in the order of rising addresses. Lower-case letters are variables: `a` is 0 to 7, `b` is 8 to F, `[..]` lists the allowed nibbles, and each other letter is 0 to F.
- `yy`, `aa`, `aaa`, `aaaa` are offsets in two's complement, lowest nibble first. `hh..` are constants or addresses, lowest nibble first.
- **Cy** = Carry: `–` unchanged, `0`, `1`, `±` set or cleared by the result.
- **HP** = cycles of the 1LT8 from C; `10/3` = taken/not taken.
- **GX** = time measured by T, in quarter cycles. `!` adds 5 if the instruction starts at an odd address. `j` adds 19 if the jump or return is taken. `?` = not measured, see the section about cycles.
- Unless a row says otherwise: sources C and S, the sticky bit does not change, and the length is the number of nibbles in the code.

### Returns, modes, status: 0

| Code | Mnemonic | Effect | Cy | HP | GX |
|---|---|---|---|---|---|
| `00` | RTNSXM | PC = pop, XM = 1 | – | 9 | 28 |
| `01` | RTN | PC = pop | – | 9 | 28 |
| `02` | RTNSC | PC = pop | 1 | 9 | 28 |
| `03` | RTNCC | PC = pop | 0 | 9 | 28 |
| `04` | SETHEX | Mode = HEX | – | 3 | 11 |
| `05` | SETDEC | Mode = DEC | – | 3 | 11 |
| `06` | RSTK=C | Push C(A) | – | 8 | 21 |
| `07` | C=RSTK | C(A) = pop | – | 8 | 21 |
| `08` | CLRST | ST bits 0 to 11 = 0 | – | 5 | 15 |
| `09` | C=ST | C(X) = ST bits 0 to 11 | – | 5 | 15 |
| `0A` | ST=C | ST bits 0 to 11 = C(X) | – | 5 | 15 |
| `0B` | CSTEX | Exchange ST bits 0 to 11 and C(X) | – | 5 | 15 |
| `0C` | P=P+1 | Hexadecimal; F becomes 0 | 1 at F→0, else 0 | 3 | 11 |
| `0D` | P=P-1 | Hexadecimal; 0 becomes F | 1 at 0→F, else 0 | 3 | 11 |
| `0F` | RTI | PC = pop, leave the interrupt routine | – | 9 | 28 |

AND and OR, 4 nibbles, on field f. Carry unchanged; HP 4 + d, GX 18 + 2d.

| t | `0Eft` | t | `0Eft` |
|---|---|---|---|
| 0 | A=A&B | 8 | A=A!B |
| 1 | B=B&C | 9 | B=B!C |
| 2 | C=C&A | A | C=C!A |
| 3 | D=D&C | B | D=D!C |
| 4 | B=B&A | C | B=B!A |
| 5 | C=C&B | D | C=C!B |
| 6 | A=A&C | E | A=A!C |
| 7 | C=C&D | F | C=C!D |

### Scratch registers, pointers, memory: 1

| Code | Mnemonic | Effect | Cy | HP | GX |
|---|---|---|---|---|---|
| `10[0-7]` | Rn=A | Rn(W) = A(W) | – | 19 | 43! |
| `10[8-F]` | Rn=C | Rn(W) = C(W) | – | 19 | 43! |
| `11[0-7]` | A=Rn | A(W) = Rn(W) | – | 19 | 43! |
| `11[8-F]` | C=Rn | C(W) = Rn(W) | – | 19 | 43! |
| `12[0-7]` | ARnEX | Exchange A(W) and Rn(W) | – | 19 | 43! |
| `12[8-F]` | CRnEX | Exchange C(W) and Rn(W) | – | 19 | 43! |
| `16n` | D0=D0+ n+1 | Hexadecimal, 20 bits | ± overflow | 7 | 19! |
| `17n` | D1=D1+ n+1 | Hexadecimal, 20 bits | ± overflow | 7 | 19! |
| `18n` | D0=D0- n+1 | Hexadecimal, 20 bits | ± borrow | 7 | 19! |
| `19hh` | D0=(2) hh | D0 nibbles 0 and 1; the rest stays | – | 4 | 18 |
| `1Ahhhh` | D0=(4) hhhh | D0 nibbles 0 to 3; nibble 4 stays | – | 6 | 27 |
| `1Bhhhhh` | D0=(5) hhhhh | All of D0 | – | 7 | 29! |
| `1Cn` | D1=D1- n+1 | Hexadecimal, 20 bits | ± borrow | 7 | 19! |
| `1Dhh` | D1=(2) hh | As `19` for D1 | – | 4 | 18 |
| `1Ehhhh` | D1=(4) hhhh | As `1A` for D1 | – | 6 | 27 |
| `1Fhhhhh` | D1=(5) hhhhh | As `1B` for D1 | – | 7 | 29! |

The lower three bits of the last nibble of `10`, `11`, `12`, and `81Af` choose the scratch register: 0 = R0, 1 = R1, 2 = R2, 3 = R3, 4 = R4, and also 5 = R1, 6 = R2, 7 = R3 (C). HP's assembler uses only 0 to 4.

Exchange and copy with D0 and D1, 3 nibbles, carry unchanged. The A field (left): HP 8, GX 21!. The short form (right) touches only nibbles 0 to 3 of both registers: HP 7, GX 19!.

| t | `13t` | t | `13t` |
|---|---|---|---|
| 0 | D0=A | 8 | D0=AS |
| 1 | D1=A | 9 | D1=AS |
| 2 | AD0EX | A | AD0XS |
| 3 | AD1EX | B | AD1XS |
| 4 | D0=C | C | D0=CS |
| 5 | D1=C | D | D1=CS |
| 6 | CD0EX | E | CD0XS |
| 7 | CD1EX | F | CD1XS |

Memory, carry unchanged. DAT0 is the memory at D0, DAT1 at D1. `14t` moves the field in the column title; `15tx` moves the field a = x, where bit 3 of x is a don't-care (C); `15ux` with u = t + 8 moves the nibbles 0 to x, so x + 1 nibbles.

| t | `14t` A | `14u` B | `15tx` field | `15ux` x + 1 nibbles |
|---|---|---|---|---|
| 0 | DAT0=A | DAT0=A | DAT0=A | DAT0=A |
| 1 | DAT1=A | DAT1=A | DAT1=A | DAT1=A |
| 2 | A=DAT0 | A=DAT0 | A=DAT0 | A=DAT0 |
| 3 | A=DAT1 | A=DAT1 | A=DAT1 | A=DAT1 |
| 4 | DAT0=C | DAT0=C | DAT0=C | DAT0=C |
| 5 | DAT1=C | DAT1=C | DAT1=C | DAT1=C |
| 6 | C=DAT0 | C=DAT0 | C=DAT0 | C=DAT0 |
| 7 | C=DAT1 | C=DAT1 | C=DAT1 | C=DAT1 |

HP cycles: read A 18, B 15, field 17 + d, n nibbles 17 + n; write A 17, B 14, field 16 + d, n nibbles 16 + n. GX: see the section about cycles.

### Constants and short jumps: 2 to 7

| Code | Mnemonic | Effect | Cy | HP | GX |
|---|---|---|---|---|---|
| `2n` | P= n | P = n | – | 2 | 9 |
| `3mh..` | LC(m+1) h.. | m + 1 nibbles follow; the first goes to C nibble P, the next to P + 1, and so on, after 15 to 0. P stays. Length m + 3 | – | 3 + m | table |
| `400` | RTNC | If Carry: PC = pop | – | 10/3 | 11! j |
| `4aa` | GOC | If Carry: PC = start + 1 + aa | – | 10/3 | 11! j |
| `500` | RTNNC | If not Carry: PC = pop | – | 10/3 | 11! j |
| `5aa` | GONC | If not Carry: PC = start + 1 + aa | – | 10/3 | 11! j |
| `6aaa` | GOTO | PC = start + 1 + aaa | – | 11 | 37 |
| `7aaa` | GOSUB | Push start + 4; PC = start + 4 + aaa | – | 12 | 39 |

`420` (NOP3), `6300` (NOP4), and `64000` (NOP5) are ordinary jumps to the next instruction. `400` and `500` are returns (C, S); `6000` and `7000` have no such special meaning.

### System: 80

| Code | Mnemonic | Effect | Cy | HP | GX |
|---|---|---|---|---|---|
| `800` | OUT=CS | OUT nibble 0 = C nibble 0; the rest of OUT stays | – | 4 | 13! |
| `801` | OUT=C | OUT = C(X) | – | 6 | 17! |
| `802` | A=IN | A nibbles 0 to 3 = IN | – | 7 | 186 |
| `803` | C=IN | C nibbles 0 to 3 = IN | – | 7 | 186 |
| `804` | UNCNFG | The device at the address C(A) loses its configuration. D0 and D1 of the processor stay | – | 12 | 34! |
| `805` | CONFIG | The next device without a configuration takes C(A) | – | 11 | ? |
| `806` | C=ID | C(A) = identity of the next device without a configuration; 00000 if there is none | – | 11 | 32! |
| `807` | SHUTDN | Stop until a wake-up; see below | – | 6 | ? |
| `8080` | INTON | Unmask the keyboard interrupts | – | 5 | 20 |
| `80810` | RSI | Reset the keyboard interrupt state machine; see below | – | 6 | 22! |
| `8081[1-F]` | undefined | | | | |
| `8082mh..` | LA(m+1) h.. | As LC, but into A. Length m + 6 | – | 6 + m | table |
| `8083` | BUSCB | Bus command without an effect in the calculator | – | 7 | 29 |
| `8084n` | ABIT=0 n | Bit n of A = 0, n from 0 to 15 | – | 6 | 22! |
| `8085n` | ABIT=1 n | Bit n of A = 1 | – | 6 | 22! |
| `8086nyy` | ?ABIT=0 n | Test, see below | ± | 16/9 | 33! j |
| `8087nyy` | ?ABIT=1 n | Test | ± | 16/9 | 33! j |
| `8088n` | CBIT=0 n | Bit n of C = 0 | – | 6 | 22! |
| `8089n` | CBIT=1 n | Bit n of C = 1 | – | 6 | 22! |
| `808Anyy` | ?CBIT=0 n | Test | ± | 16/9 | 33! j |
| `808Bnyy` | ?CBIT=1 n | Test | ± | 16/9 | 33! j |
| `808C` | PC=(A) | PC = the 5 nibbles in memory at A(A) | – | 23 | table |
| `808D` | BUSCD | Bus command without an effect in the calculator | – | 7 | 29 |
| `808E` | PC=(C) | PC = the 5 nibbles in memory at C(A) | – | 23 | table |
| `808F` | INTOFF | Mask the keyboard interrupts | – | 5 | 20 |
| `809` | C+P+1 | C(A) = C(A) + P + 1, always hexadecimal | ± overflow | 8 | 21! |
| `80A` | RESET | All devices lose their configuration and reset themselves. The registers of the processor stay | – | 6 | ? |
| `80B` | BUSCC | Bus command without an effect in the calculator | – | 6 | 22! |
| `80Cn` | C=P n | C nibble n = P | – | 6 | 22 |
| `80Dn` | P=C n | P = C nibble n | – | 6 | 22 |
| `80E` | SREQ? | C nibble 0 = answers of the devices, combined by OR. SR = 1 if it is not 0; otherwise SR stays | – | 7 | 24! |
| `80Fn` | CPEX n | Exchange P and C nibble n | – | 6 | 22 |

The HP 49g+ has further instructions that start with `80B` (A, <https://www.hpcalc.org/details/6259>). The HP 48GX does not have them: there `80B` is complete after three nibbles.

### Shifts, constants, fields of scratch registers: 81

| Code | Mnemonic | Effect | Cy | HP | GX |
|---|---|---|---|---|---|
| `810` | ASLC | A(W) one nibble left; nibble 15 goes to 0 | – | 21 | 47! |
| `811` | BSLC | Same for B | – | 21 | 47! |
| `812` | CSLC | Same for C | – | 21 | 47! |
| `813` | DSLC | Same for D | – | 21 | 47! |
| `814` | ASRC | A(W) one nibble right; nibble 0 goes to 15. SB = 1 if it was not 0 | – | 21 | 47! |
| `815` | BSRC | Same for B | – | 21 | 47! |
| `816` | CSRC | Same for C | – | 21 | 47! |
| `817` | DSRC | Same for D | – | 21 | 47! |
| `818f[048C]n` | A=A±CON f,n+1 | See below; the register nibble is 0 or 4 for +, 8 or C for − | ± | 5 + d | 25 + 2d |
| `818f[159D]n` | B=B±CON f,n+1 | 1 or 5 for +, 9 or D for − | ± | 5 + d | 25 + 2d |
| `818f[26AE]n` | C=C±CON f,n+1 | 2 or 6 for +, A or E for − | ± | 5 + d | 25 + 2d |
| `818f[37BF]n` | D=D±CON f,n+1 | 3 or 7 for +, B or F for − | ± | 5 + d | 25 + 2d |
| `819f[048C]` | ASRB.F f | A(f) one bit right, a 0 comes in at the top of the field. SB = 1 if the lost bit was 1 | – | 6 + d | 22 + 2d! |
| `819f[159D]` | BSRB.F f | Same for B | – | 6 + d | 22 + 2d! |
| `819f[26AE]` | CSRB.F f | Same for C | – | 6 + d | 22 + 2d! |
| `819f[37BF]` | DSRB.F f | Same for D | – | 6 + d | 22 + 2d! |
| `81Af0[0-7]` | Rn=A.F f | Rn(f) = A(f) | – | 6 + d | 27 + 2d |
| `81Af0[8-F]` | Rn=C.F f | Rn(f) = C(f) | – | 6 + d | 27 + 2d |
| `81Af1[0-7]` | A=Rn.F f | A(f) = Rn(f) | – | 6 + d | 27 + 2d |
| `81Af1[8-F]` | C=Rn.F f | C(f) = Rn(f) | – | 6 + d | 27 + 2d |
| `81Af2[0-7]` | ARnEX.F f | Exchange A(f) and Rn(f) | – | 6 + d | 27 + 2d |
| `81Af2[8-F]` | CRnEX.F f | Exchange C(f) and Rn(f) | – | 6 + d | 27 + 2d |
| `81Af[3-F]n` | undefined | | | | |
| `81B[01]` | undefined | | | | |
| `81B2` | PC=A | PC = A(A) | – | 16 | 47 |
| `81B3` | PC=C | PC = C(A) | – | 16 | 47 |
| `81B4` | A=PC | A(A) = start + 4, the address of the next instruction | – | 9 | 28 |
| `81B5` | C=PC | C(A) = start + 4 | – | 9 | 28 |
| `81B6` | APCEX | A(A) = start + 4 and PC = the old A(A) | – | 16 | 47 |
| `81B7` | CPCEX | C(A) = start + 4 and PC = the old C(A) | – | 16 | 47 |
| `81B[8-F]` | undefined | | | | |
| `81C` | ASRB | A(W) one bit right, a 0 comes in. SB = 1 if the lost bit was 1 | – | 20 | 45! |
| `81D` | BSRB | Same for B | – | 20 | 45! |
| `81E` | CSRB | Same for C | – | 20 | 45! |
| `81F` | DSRB | Same for D | – | 20 | 45! |

The second forms of the register nibble in `818` and `819` are don't-care bits in C; HP's assembler uses 0 to 3 and 8 to B in `818`, and 0 to 3 in `819`.

### Status, tests, long jumps: 82 to 8F

| Code | Mnemonic | Effect | Cy | HP | GX |
|---|---|---|---|---|---|
| `82n` | HS=0 n | Clear each HST bit whose bit in n is 1. 1 XM=0, 2 SB=0, 4 SR=0, 8 MP=0, F CLRHST; 0 does nothing | – | 3 | 11! |
| `83nyy` | ?HS=0 n | True if all HST bits chosen by n are 0. With n = 0 always true (own reading) | ± | 13/6 | 22! j |
| `84n` | ST=0 n | ST bit n = 0, n from 0 to 15 | – | 4 | 13! |
| `85n` | ST=1 n | ST bit n = 1 | – | 4 | 13! |
| `86nyy` | ?ST=0 n | True if ST bit n is 0 | ± | 14/7 | 24! j |
| `87nyy` | ?ST=1 n | True if ST bit n is 1 | ± | 14/7 | 24! j |
| `88nyy` | ?P# n | True if P is not n | ± | 13/6 | 22! j |
| `89nyy` | ?P= n | True if P is n | ± | 13/6 | 22! j |
| `8Caaaa` | GOLONG | PC = start + 2 + aaaa | – | 14 | 46 |
| `8Dhhhhh` | GOVLNG | PC = hhhhh | – | 14 | 48! |
| `8Eaaaa` | GOSUBL | Push start + 6; PC = start + 6 + aaaa | – | 14 | 48 |
| `8Fhhhhh` | GOSBVL | Push start + 7; PC = hhhhh | – | 15 | 50! |

Every test:

- True: Carry = 1. If yy is 00, it is RTNYES: PC = pop. Otherwise it is GOYES: PC = address of the first nibble of yy + yy. That is start + 3 + yy for the tests with 5 nibbles, and start + 5 + yy for `8086`, `8087`, `808A`, `808B` with 7 nibbles.
- False: Carry = 0, and the next instruction follows.

### Register tests: 8A, 8B, 9

5 nibbles. The A field uses `8A` and `8B`; the other fields use `9a` and `9b`. All comparisons are without a sign and do not depend on the mode (S). HP: 13 + d taken, 6 + d not taken, so 18/11 for A. GX: 22 + 2d! j, for A too.

| t | `8Atyy` `9atyy` | `8Btyy` `9btyy` |
|---|---|---|
| 0 | ?A=B | ?A>B |
| 1 | ?B=C | ?B>C |
| 2 | ?C=A | ?C>A |
| 3 | ?D=C | ?D>C |
| 4 | ?A#B | ?A<B |
| 5 | ?B#C | ?B<C |
| 6 | ?C#A | ?C<A |
| 7 | ?D#C | ?D<C |
| 8 | ?A=0 | ?A>=B |
| 9 | ?B=0 | ?B>=C |
| A | ?C=0 | ?C>=A |
| B | ?D=0 | ?D>=C |
| C | ?A#0 | ?A<=B |
| D | ?B#0 | ?B<=C |
| E | ?C#0 | ?C<=A |
| F | ?D#0 | ?D<=C |

### Arithmetic: A to F

The A field has the short codes with 2 nibbles, the other fields the codes with 3 nibbles.

| t | `Ct` `Aat` | `Dt` `Abt` | `Et` `Bat` | `Ft` `Bbt` |
|---|---|---|---|---|
| 0 | A=A+B | A=0 | A=A-B | ASL |
| 1 | B=B+C | B=0 | B=B-C | BSL |
| 2 | C=C+A | C=0 | C=C-A | CSL |
| 3 | D=D+C | D=0 | D=D-C | DSL |
| 4 | A=A+A | A=B | A=A+1 | ASR |
| 5 | B=B+B | B=C | B=B+1 | BSR |
| 6 | C=C+C | C=A | C=C+1 | CSR |
| 7 | D=D+D | D=C | D=D+1 | DSR |
| 8 | B=B+A | B=A | B=B-A | A=-A |
| 9 | C=C+B | C=B | C=C-B | B=-B |
| A | A=A+C | A=C | A=A-C | C=-C |
| B | C=C+D | C=D | C=C-D | D=-D |
| C | A=A-1 | ABEX | A=B-A | A=-A-1 |
| D | B=B-1 | BCEX | B=C-B | B=-B-1 |
| E | C=C-1 | ACEX | C=A-C | C=-C-1 |
| F | D=D-1 | CDEX | D=C-D | D=-D-1 |

| Group | Carry | SB | HP: A, else | GX: A, else |
|---|---|---|---|---|
| `C`, `Aa`: add, decrement | Overflow or borrow out of the field | – | 7, 3 + d | 19, 11 + 2d! |
| `D`, `Ab`: clear, copy, exchange | – | – | 7, 3 + d | 19, 11 + 2d! |
| `E`, `Ba`: subtract, increment | Borrow or overflow out of the field | – | 7, 3 + d | 19, 11 + 2d! |
| `F`, `Bb`, t 0 to 3: one nibble left, 0 comes in below | – | – | 8, 4 + d | 21, 13 + 2d! |
| t 4 to 7: one nibble right, 0 comes in above | – | 1 if the lost nibble was not 0 | 8, 4 + d | 21, 13 + 2d! |
| t 8 to B: negative | 0 if the field was 0, otherwise 1 | – | 7, 3 + d | 19, 11 + 2d!, own choice: as add |
| t C to F: complement | 0 | – | 7, 3 + d | 19, 11 + 2d!, own choice: as add |

## Exact behaviour

### Decimal mode

- DEC changes only these operations on A, B, C, and D: add, subtract, increment, decrement, negative, and complement (C). Negative is the tens complement, and `-r-1` the nines complement (C, S).
- Always hexadecimal: `P=P±1`, `C+P+1`, `D0=D0±n`, `D1=D1±n`, and `r=r±CON` (C, S).
- Shifts, AND, OR, tests, copies, and LC do not depend on the mode.
- Mode test from S: `LC(1) 9`, `C=C+1 P` sets the carry only in DEC. So an increment is decimal too.
- **Digits A to F in DEC: no source describes them.** Own choice, so that the result is always defined:

| Step for each digit, from the lowest | HEX | DEC |
|---|---|---|
| Add | s = x + y + c; result s mod 16; c = s > 15 | s = x + y + c; if s > 9: result (s − 10) mod 16, c = 1; otherwise s, c = 0 |
| Subtract | s = x − y − c; result s mod 16; c = s < 0 | s = x − y − c; if s < 0: result (s + 10) mod 16, c = 1; otherwise s, c = 0 |

- Start with c = 0; for `r=r+1` and `r=r-1`, y = 0 and c = 1. `-r` is 0 − r, and `-r-1` is 0 − r with c = 1 at the start, but its carry is always 0 in the end. For the digits 0 to 9 this gives exactly the documented results.

### Carry

- Carry changes only in the instructions whose column Cy or group says so. Shifts, copies, memory, LC, LA, `OUT`, `IN`, jumps, and calls leave it (C).
- For a subtraction, Carry = 1 means borrow: the first operand was smaller (C, S).

### Sticky bit

SB is only set, never cleared, by the right shifts: `rSR`, `rSRC`, `rSRB`, and `rSRB.F`. A shift that loses only zeros leaves it. `SB=0`, `CLRHST`, and `HS=0` with bit 1 clear it (C, S). Left shifts never change it, also not `rSLC`.

### Return stack (C, S)

- Push: all levels move one down, and the oldest of the 8 is lost. Pop: all levels move one up, and a 0 comes in at the bottom.
- So more pops than pushes give 0, and a return then jumps to address 00000. No error is raised.
- Calls, interrupts, and `RSTK=C` push; returns, RTI, RTNYES, and `C=RSTK` pop.

### r=r±CON

- With the fields X, M, B, W, A, and WP with P > 0, the register field changes by n + 1, always hexadecimal, and Carry shows overflow or borrow out of the field (C, S). B says that "no carry" leaves the field; we read this as: nothing reaches the next nibble.
- With a field of one nibble (P, XS, S, and WP with P = 0) the hardware has an error (B, G). HP does not document these fields, and SASM refuses them. The addition does not stop at the end of the field: it runs through all 16 nibbles, starting at the field, from 15 on to 0, and the carry at the end is added to the first nibble again. T: it processes 17 nibbles. Examples of B:

| Before | Instruction | After |
|---|---|---|
| A = FFFFFFFFFFFFFFFF | A=A+CON P,5 with P = 0 | A = 0000000000000005 |
| A = FFFFFFFFFFFFFFFF | A=A+CON XS,5 | A = 0000000000000500 |

- Subtraction works in the same way: 0…00 becomes F…FE for n + 1 = 1 (B). The carry after this error is not documented; own choice: the carry out of the 17th nibble.
- Time with this error: d = 17 (T).

### Memory transfer

- A read places the nibble at D0 or D1 in the lowest nibble of the field, and the following addresses above it; a write is the reverse (S). For the field S one nibble moves, at D0 itself, not at D0 + 15.
- `15` with x + 1 nibbles always starts at nibble 0 of the register.
- A transfer may cross from one device into the next (C). So decide on the device for each nibble.
- Writes to ROM are ignored (C).

### HST

- MP is set when the line NINTX goes low, even if no interrupt follows. XM is set only by RTNSXM, SR only by `SREQ?` (C, S).
- Own choice: this is the moment at which NINTX becomes active. A cleared MP stays 0 while the line stays active.

### OUT and IN

- `A=IN` or `C=IN` at an odd address damages the first nibble of the next instruction (C, section 7.8). The ROM therefore calls them at an even address. Own choice: do not reproduce the error.
- IN shows the keys for the OUT that the last key scan used; reading IN starts a scan (C, 7.7). Own choice: IN is calculated from OUT and the pressed keys at the moment of the read.

### Interrupts (C, 5.4)

- Sources: the lines NINTX and NINT2X, ON (IN bit 15), and the keyboard (KDN). NINTX, NINT2X, and ON cannot be masked and act as long as they are active; only the keyboard follows INTON and INTOFF.
- The processor finishes the running instruction, pushes PC, sets PC = 0000F, and is then in the interrupt routine. There, no further interrupt is accepted until RTI. An interrupt costs one level of the return stack.
- RTI: return and accept interrupts again. If NINTX, NINT2X, or ON is still active, the next interrupt follows immediately. RTN from the routine does not end it.
- Mode, Carry, P, and all registers stay as they were; the routine has to save them.
- Keyboard state machine: A = waits for a key line outside of the routine; B = a line went high, an interrupt is due; C = served, waits until all lines are low outside of the routine. A key that is held therefore interrupts only once. Changes inside the routine are not remembered.
- B goes back to A if all lines go low outside of the routine before the interrupt is taken, for example after INTOFF (hp48gx-hardware.md, 5.2, from C, 5.4.4).
- RSI puts C back to A: if a line is high, the next interrupt comes at once, or, inside the routine or after INTOFF, as soon as it is allowed again.
- Own choice: in the state machine, ON counts as a key line, as hp48gx-hardware.md, 5.2, describes it.
- Own choice: B becomes C only if the taken interrupt has the keyboard as a source, that is, if ON is active or the keyboard interrupts are unmasked. A timer interrupt after INTOFF therefore loses no key.
- Own choice: taking an interrupt costs no time, because no source names one.

### SHUTDN and wake-up (C, 5.5.2)

- All registers are kept. After a wake-up, execution goes on with the instruction after SHUTDN; an interrupt that is due comes first.
- Wake-up: the keyboard (KDN high), NINT2X, and a bus device (NCD low) by their level; ON only by its rising edge. NINTX does not wake the 1LT8 (C, 5.5.8).
- If a level source is active already, SHUTDN ends immediately.
- With OUT = 0, S and I describe another behaviour; see the disagreements.

### Undefined codes

`8081` with a last nibble other than 0, `81Af` with a third nibble of 3 to F, `81B0`, `81B1`, and `81B8` to `81BF` are in no source. Own choice: consume the length in the table, change nothing, take 22 GX units, and report it to the test log, because the ROM should never reach them.

Defined by C, but never produced by HP's assembler: the scratch registers 5 to 7, the field codes 8 to E in `0E`, `15`, `818`, `819`, and `81A`, and the second register codes in `818` and `819`.

## Cycles

### Unit

- C counts strobes. The Clarke has a processor clock of 7.86 MHz and 1.97 million strobes per second (C, 16.2). A device can lengthen a strobe with its WAIT line (C, 4.4); the counts of C do not mention such waits.
- T counts a finer unit for the HP 48GX, with a measured frequency of **7,868,000 per second with the display off and 7,083,000 with the display on**. The difference is the time in which the display reads the memory. The unit is a quarter of the cycle in K: `A=A+1 A` is 19 in T and 4.75 in K.
- Recommended for the HP 48GX: the column GX with 7,868,000 units per second, and with the display on 7,083,000. X only says "about 4 MHz, depends on the temperature".
- C is the only source with HP's authority, but its counts belong to the HP 48SX: with them, `A=A+1 A` would take 7 cycles = 3.6 µs; the 19 units of T are 2.4 µs. Do not use C for the speed of the HP 48GX.

### LC and LA on the GX (T)

n = number of nibbles loaded, m + 1.

| | n odd | n even |
|---|---|---|
| LC | 11 + 9 (n − 1)/2, ! | 18 + 9 (n − 2)/2 |
| LA | 27 + 9 (n − 1)/2 | 29 + 9 (n − 2)/2, ! |

### Memory on the GX (T)

n = number of nibbles; for a field n = d. The parity is that of the address in D0, D1, A, or C. "I/O" is the memory of the hardware registers. T gives rows only for n nibbles; that a field costs the same as the same number of nibbles comes from K.

| Instruction | Even | Odd | I/O |
|---|---|---|---|
| Read `15`, n odd | 61 + 9 (n − 1)/2 | 66 + 9 (n − 1)/2 | 54 + 2n |
| Read `15`, n even | 68 + 9 (n − 2)/2 | same | 54 + 2n |
| Write `15`, n odd | 66 + 5 (n − 1) | same | 52 + 2n |
| Write `15`, n even | 62 + 5 (n − 2) | 80 + 5 (n − 2) | 52 + 2n |
| Read `14` A | 61! | 66! | 46! |
| Read `14` B | 50! | 50! | 40! |
| Write `14` A | 68! | 68! | 44! |
| Write `14` B | 44! | 62! | 38! |
| `808C`, `808E` | 76 | 81 | 61 |

- Own choice: the first address of a transfer decides its parity and whether it counts as I/O, also if the transfer leaves the hardware registers or enters them.
- Reading the address 00138 costs 5 more. The writes hold for RAM. The counts hold for programs in RAM or ROM, not in the memory of the hardware registers (T).
- `A=IN` and `C=IN` take 186, because the processor waits for the key scan (T; the reason: C, 7.7).

### Not measured

| Instruction | Recommended GX value | Reason |
|---|---|---|
| CONFIG | 34! | K: 8.5 cycles even, 10 odd |
| RESET, SHUTDN | 22! | Own choice: 6 cycles in C, as BUSCC |
| `-r`, `-r-1` | As add | Own choice: same count as add in C |

### Speed of the emulation

The loop of `ThroughputTests.cs` in GX units per second; the real HP 48GX needs 7,868,000. The web version needs at least 16 million, the desktop at least 40 million. The page `shared/saturn/throughput` of calcseum-models measures the web version for one second after a warm-up.

| Where | Measured | Date |
|---|---|---|
| Web, desktop Chromium 161 (Playwright, Windows 11) | 573 to 615 million, five runs | 2026-12-27 |
| Web, iPhone of the user, Safari | 40.7 million, one run | 2026-12-27 |

## Disagreements

| Subject | Sources | Use | Reason |
|---|---|---|---|
| CLRST, C=ST, ST=C, CSTEX | S 6; C 5 | C | C names them as changed since the 1LK7 |
| LC | S 4 + m; C 3 + m | C | Same |
| GOSUBL | S 15; C 14 | C | Same |
| rSL, rSR | S 7 and 3 + d; C 8 and 4 + d | C | T and K also measure more for a shift than for an add |
| Memory with n nibbles | S 16 + n read, 15 + n write; C 17 + n, 16 + n | C | Newer chip; equal to the count for fields |
| SHUTDN | S 5; C 6 | C | Newer chip |
| Speed of the GX | T and K differ by up to about 11 %: GOTO 37 = 9.25 against 10; `P= n` 9 = 2.25 against 2.5; read A 61 = 15.25 against 16.5 | T | Newer, one formula for each group, with frequencies, and written because the older tables gave wrong totals. Check it with a program of known duration |
| Jump taken | K + 5 cycles, T + 19 quarters = 4.75 | T | Same |
| E0 to E3, Ba0 to Ba3 | N: A=A+B and so on; C, S, G: A=A-B | C | Error in N |
| D=C-D | S (description): ED, BaD; C, I, G, N: EF, BaF | C | Error in S; ED is B=C-B |
| NOP3 | S (description), G, X: 420; S (list): 820 | Both work | 820 clears no bit, 420 jumps to the next instruction |
| Carry after GOSUB, GOSUBL, GOSBVL | S (list): "affects carry"; C: not | C | The description in S does not mention a carry either |
| Carry after rSL | A: set if bits are lost; C: not altered | C | A describes an emulated processor; S does not mention a carry |
| `-r-1` in DEC | M: one's complement in both modes; S: ones or nines; C: the unit has a nines complement | Nines complement | Two sources of HP |
| A=PC, C=PC | M: address of this instruction; C, G, A: of the next | C | |
| Error of r=r±CON | F: only in DEC; B, G, A: always | Always | C and S: these instructions ignore the mode; B measured it |
| SHUTDN with OUT = 0 | I: PC = 0 and wake up at once; S: "or a system halt in the HP 48"; C: nothing | Sleep, PC stays | C describes this core, and expects this use: with OUT = 0 only ON can wake the calculator (C, 5.5.6) |
| Levels of the stack for an interrupt | S: two in one place, one in another; C: one | One | The second level is used by the routine in the ROM |
| Keyboard lines that INTOFF masks | C: IR 0 to 6 in one place, 0 to 8 in another | All but ON | The HP 48 has keys only on 0 to 5 (J), so both mean the same |
| Order of RSTK | X: "FIFO"; C: LIFO | LIFO | |

Silent in all sources: digits A to F in DEC, the carry of `r=r±CON` with one nibble, the registers after a reset, the undefined codes, and the core of the Yorke chip itself. A run of ROM revision K will show whether the choices above are good enough.

## Check of the map

A script read the tables of this file on 2026-12-27 and followed every nibble prefix. Each one leads to exactly one row, or to a row marked undefined; the only double codes are `400` and `500`, which are the case `aa` = 00 of `4aa` and `5aa`. The script also looked up each instruction of the alphabetic list in S: name and length agree with this map, apart from NOP3 (see the disagreements) and other names for the same code.
