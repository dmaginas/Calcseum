# HP-35 processor

What the emulator has to reproduce, in our own words. Sources, best first:

- **P** = US patent 4,001,569 (HP-45, same family of circuits), with the printed column: <https://patents.google.com/patent/US4001569>. The text on that page is damaged in the tables; read the scan.
- **L** = Jacques Laporte on the HP-35: [ROM](https://archived.hpcalc.org/laporte/HP35%20ROM.htm), [key codes](https://archived.hpcalc.org/laporte/ROM0%20mapping.htm), [hardware](https://archived.hpcalc.org/laporte/HP35%20Hardware%20basic%20design.htm)
- **E** = emulator with the original ROM, `https://ashleyf.github.io/HP35/?v=2` and `?v=4`. Only its behaviour is a source, never its code.
- **ROM v2** = our own processor with the original program, observed on 2026-12-23: a rule counts if the program reproduces the examples of the manual with it and not without it.

P describes the HP-45. The codes were compared with the 22 usable example lines of the HP-35 in L on 2026-12-23: all agree.

## Parts

- Registers A, B, C, D, E, F, and M with 14 decimal digits each. C is X, D is Y, E is Z, F is T, and M is the memory (P 22, 26).
- Digits 13 to 0: 13 sign of the mantissa, 12 to 3 mantissa, 2 sign of the exponent, 1 and 0 exponent. A negative sign is 9, a positive one 0. The exponent is in tens complement (L, P 20).
- Pointer 0 to 13, see also below, 12 status bits S0 to S11, one carry, one return address (P 17, 21).
- ROM: 3 banks of 256 words of 10 bits, 768 words in all (L).

## Instructions (P 15 to 24)

Bits 9 to 0, the lowest bit on the right.

| Bits | Instruction |
|---|---|
| `aaaaaaaa 01` | Call the subroutine at a in the same bank; the next address becomes the return address |
| `aaaaaaaa 11` | Go to a if the carry is not set |
| `ooooo fff 10` | Arithmetic operation o on the field f |
| `nnnn 00 0100` | Set status bit n |
| `nnnn 01 0100` | Carry = status bit n |
| `nnnn 10 0100` | Reset status bit n |
| `0000 11 0100` | Reset all status bits |
| `pppp 00 1100` | Pointer = p |
| `pppp 10 1100` | Carry = pointer is at p |
| `xxxx 01 1100` | Pointer − 1 |
| `xxxx 11 1100` | Pointer + 1 |
| `nnnn 01 1000` | Load the digit n into C at the pointer, then pointer − 1 |
| `0000 1x 1000` | Toggle the display |
| `0010 1x 1000` | Exchange C and M |
| `0100 1x 1000` | Stack up: E to F, D to E, C to D |
| `0110 1x 1000` | Stack down: D to A, E to D, F to E; F stays |
| `1000 1x 1000` | Display off |
| `1010 1x 1000` | M to C |
| `1100 1x 1000` | Rotate down: D to C, E to D, F to E, C to F |
| `1110 1x 1000` | Clear all registers |
| `bbb 00 10000` | Select bank b; the address goes on with the next word |
| `xxx 01 10000` | Return from the subroutine |
| `xx1 10 10000` | Go to the address that is the key code |
| `0000000000` | No operation |

Every instruction resets the carry, except those that set it (P 18).

### Arithmetic operations

| Code | Operation | Code | Operation |
|---|---|---|---|
| 00000 | 0 − B, compare only | 10000 | A − B, compare only |
| 00001 | 0 to B | 10001 | exchange B and C |
| 00010 | A − C, compare only | 10010 | shift C right |
| 00011 | C − 1, compare only | 10011 | A − 1, compare only |
| 00100 | B to C | 10100 | shift B right |
| 00101 | 0 − C to C | 10101 | C + C to C |
| 00110 | 0 to C | 10110 | shift A right |
| 00111 | 0 − C − 1 to C | 10111 | 0 to A |
| 01000 | shift A left | 11000 | A − B to A |
| 01001 | A to B | 11001 | exchange A and B |
| 01010 | A − C to C | 11010 | A − C to A |
| 01011 | C − 1 to C | 11011 | A − 1 to A |
| 01100 | C to A | 11100 | A + B to A |
| 01101 | 0 − C, compare only | 11101 | exchange A and C |
| 01110 | A + C to C | 11110 | A + C to A |
| 01111 | C + 1 to C | 11111 | A + 1 to A |

The pointer counts from 0 down to 15, not to 13, and a digit that the program loads at 15 or 14 is lost (ROM v2: with 13, `100 log` shows `42.78633198` instead of `2.`). In the examples the program often does this, but it never uses the fields P and WP there.

A carry or borrow out of the highest digit of the field sets the carry (P 17, 20).

### Fields

| Code | Field | Digits | Source |
|---|---|---|---|
| 000 | P | the digit at the pointer | L |
| 001 | M | 12 to 3 | L |
| 010 | X | 2 to 0 | ROM v2 |
| 011 | W | 13 to 0 | L |
| 100 | WP | pointer to 0 | L |
| 101 | MS | 13 to 3 | ROM v2 |
| 110 | XS | 2 | ROM v2 |
| 111 | S | 13 | L |

L has no example line with the codes 010, 101, and 110. Of the six possible assignments, only this one lets the program calculate: with each other one, `12↑3+` does not show `15.` (ROM v2).

## Keys

A key that goes down stores its code and sets S0. S0 is set again with every instruction while the key is down (P 21). The program itself waits out the bouncing and serves each key once (P 25, L).

Codes in octal (L):

| | | | | |
|---|---|---|---|---|
| x^y 06 | log 04 | ln 03 | e^x 02 | CLR 00 |
| √x 56 | arc 54 | sin 53 | cos 52 | tan 50 |
| 1/x 16 | x⇄y 14 | R↓ 13 | STO 12 | RCL 10 |
| ENTER↑ 76 | CHS 73 | EEX 72 | CLx 70 | |
| − 66 | 7 64 | 8 63 | 9 62 | |
| + 26 | 4 24 | 5 23 | 6 22 | |
| × 36 | 1 34 | 2 33 | 3 32 | |
| ÷ 46 | 0 44 | point 43 | π 42 | |

## Display (P 11)

- A holds the digits, B the mask. A 9 in B darkens the position; a 2 in B puts the decimal point after the digit.
- A 9 in A at position 13 or 2 is a minus sign, a 0 there is dark.
- The digit and its decimal point share one digit time, but the point has a place of its own in the display of the HP-35 (hp35-behaviour.md, section Display).
- The display is dark while the program calculates; the blinking of an error also comes from the program.
- While a key is held, the program switches the display off for 3 instructions about every 15 ms, too short to be seen; the other dark phases that were measured take at least 68 instructions (measured only in our own processor). Our own choice: the emulator does not show dark moments shorter than 10 instructions.

## Time and start

- One instruction takes 280 µs, at a clock of 200 kHz (L). So 3571 instructions make a second; sine takes about half a second (L).
- At power-on the program starts at address 0 of bank 0 (L, P 13). Our own choice without a source: all registers, status bits, pointer, and carry start with zero.

## ROM file

Known versions: v2 with bugs, `2.02 ln e^x` shows `2.`, and v4, where it shows `2.02` (E). Whether a v3 exists is unknown.

Where the entry of ROM v2 differs from the rows with source E in hp35-behaviour.md, which are from v4 (E v2 and our own processor agree, observed on 2026-12-23):

- EEX shows no exponent until a digit or CHS follows: `15.6 EEX` shows `15.6`, as the manual prints it (M p. 13).
- CHS after the digits of an exponent does nothing.
- The decimal point after EEX does not reset the exponent: `5 EEX CHS 1 .` shows `5.   -10`, then 2 shows `5.   -02`.
- With ten zeros, EEX is not ignored: `.0000000000 EEX 5` shows the exponent `05`.
- x⇄y twice, R↓ four times, and STO with RCL lose the sign of a negative zero.

The file is text with one word per line: address, colon, word, both octal. An invented example: `00003:1017`. The addresses ascend, and the order of the lines decides the place of a word, 256 words for each bank. Empty lines do not count. The published file of v2 has this form (checked on 2026-12-23): 768 lines with addresses of four digits that count on from 0000 to 1377 without a gap between the banks. No source gives a checksum or a permission of HP.
