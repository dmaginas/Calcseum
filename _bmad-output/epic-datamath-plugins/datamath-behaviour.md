# Datamath II behaviour

The behaviour that the simulator has to reproduce, in our own words. Sources in order of rank; where they differ, the higher one counts:

1. **M p.** = Texas Instruments TI-2500-II manual, 1974, with the printed page (<http://www.datamath.net/Manuals/TI-2500-II_US.pdf>; read as a scan on 2026-12-23)
2. **T** = Datamath Calculator Museum, features of the chip TMS0803 (<http://www.datamath.org/Chips/TMS0800.htm>, read on 2026-12-23)
3. **E** = emulator with the program from patent US3934233, <https://static.righto.com/calculator/TI_calculator_simulator.html>, observed on 2026-12-23

E is a relative of the TI-2500 II and not the same program. It has no %, takes the second factor of × as the constant, does not repeat + and −, drops trailing zeros, and leaves an overflow only with C. In these areas it is no source. Where M and T are silent, E counts if it is a source there; the rest is in the section Our own choices.

## Keys (photos, M p. 2, 3)

| Row | Keys |
|---|---|
| Switch | on the left side of the case (M p. 2) |
| 1 | C, CE, %, ÷ |
| 2 | 7, 8, 9, × |
| 3 | 4, 5, 6, − |
| 4 | 1, 2, 3, + |
| 5 | 0 (wide), decimal point, = (wide) |

## Computer keyboard

Our own choice, close to that of the HP-35:

| Key | Calculator key |
|---|---|
| 0 to 9, also on the number pad | the digit |
| . or , | decimal point |
| + − * / | + − × ÷ |
| % | % |
| Enter or = | = |
| Backspace | CE |
| Delete | C |

A key counts when it goes down, and a key that is held down counts once, as on the HP-35. The calculator key stays down as long as one of its computer keys, and goes up when the window loses the focus.

## Display

- 8 digits, right-justified, without leading zeros (T). The minus sign stands directly left of the number (M p. 3, T).
- After C (M p. 7) and after switching on (T): `0.`. An integer ends with a point, and a zero stands before the point of a decimal number (M p. 3). This zero counts as one of the 8 digits: `1.2÷42=` shows `0.0285714` (M p. 15).
- Results of × and ÷ have no zeros at the end: `4×7.3÷2=` shows `14.6` (M p. 9), and `1.1015000×12.5=` after an overflow shows `13.76875` (M p. 10).
- Results are cut, not rounded: `20÷3=` shows `6.6666666` (T), `12÷5.2=` shows `2.3076923` (M p. 8).
- The display does not switch itself off. The chip could do it after 20 seconds, but the TI-2500 II does not use it (museum, <http://www.datamath.org/BASIC/DATAMATH/TI-2500-II.htm>).

## Entry

- At most 8 digits; a ninth is ignored: `123456789` shows `12345678.` (M p. 2, T).
- Only the first decimal point counts: `1.2.3` shows `1.23` (M p. 2, T).
- Zeros at the start do not count: `007` shows `7.`. The zero before the point is one of the 8 digits: `.12345678` shows `0.1234567`. A point after 8 digits changes nothing: `12345678.9` shows `12345678.` (E).
- − at the start subtracts from zero: `-5=` shows `0.`, `5.`, `-5.` (E).
- − after × or ÷ begins a negative number and shows `-0.` (M p. 2, 11, 12): `C-125÷5+3×-4=` shows `-125.`, `-25.`, `-0.`, `88.` The manual prints `-0.` in the line of `×-`. `-2×3=` shows `-6.`, `-2×-3=` shows `6.` (T).

## Calculation

- In the order of the keys: `2×3+4×5=` shows `50.` (T). `12×13÷14+15-16=` shows `12.`, `156.`, `11.142857`, `26.142857`, `10.142857` (M p. 12).
- Of two different operations in a row, the last one counts: `2+×3=` shows `6.`, `2×+3=` and `5+-2=` show `5.` and `3.` (E). − after × or ÷ is the exception, see Entry.
- `-0.` after `×-` is a number like any other: `5×-=` shows `0.`, `5×-+3=` shows `3.`, `5×--4=` shows `-4.` (E).
- Decimal alignment: + and − show as many places as the entry with the most places, until C or a problem with more places: `1.273-.203=` shows `1.070` (M p. 4), `0.45+0.55=` shows `1.00` (T).
- After =, an operation continues with the result (M p. 12, 13, 18); a digit starts a new number (M p. 10, 11, 18).
- `4.23+4=` shows `8.23`; `6-1.854=` shows `4.146`; `12.324-7+1.6=` shows `12.324`, `5.324`, `6.924` (M p. 7). `27.2×18=` shows `489.6` (M p. 8). `4×7.3÷2=` shows `4.`, `29.2`, `14.6` (M p. 9).
- How long the places last: until C, also after = and in the next problem. The manual never says it, but prints C before exactly those problems that would else show more places: `C 85-8%=` after `68.25`, and `C 22689-22532` after `64.05` (M p. 13, 16). A result of × or ÷ sets the places anew: `26÷5+5` shows `10.2`, although `0.0625` came before it (M p. 17, 18). Only a result of zero leaves them; this explains the next line.
- Known quirk: `1÷10000=` shows `0.0001`, `=` shows `0.`, then `+1=` shows `1.0000` (T).

## Constant

- Repeated + and −: `2+3++=` shows `2.`, `5.`, `8.`, `11.`; `21-4---=` shows `21.`, `17.`, `13.`, `9.`, `5.` (M p. 8).
- Without a second number, + and − take the last number entered (M p. 2, 8), × and ÷ the number in the display (M p. 17, 18). So `2×3+=` shows `9.`; this example is our own conclusion.
- × or ÷ pressed twice counts once: `4××3=` shows `12.` (E). The manual gives the repetition only to + and − (M p. 2).
- ×: the first number is the constant: `4×5=6=7=` shows `20.`, `24.`, `28.` (M p. 10). `3×2==` shows `18.` (T).
- ÷: the second: `12÷2=20=44=` shows `6.`, `10.`, `22.` (M p. 11). `3÷2==` shows `0.75` (T).
- +: the second: `3+5=9=91=` shows `8.`, `14.`, `96.` (M p. 11). `3+2==` shows `7.`, `4+==` shows `12.` (T).
- −: the second: `8-6=25=3=` shows `2.`, `19.`, `-3.` (M p. 11). `3-2==` shows `-1.`, `4-==` shows `-4.` (T).
- Without a second number: `25×=` shows `625.`; `5+3÷==` shows `5.`, `8.`, `1.`, `0.125`; `16÷==` shows `0.0625` (M p. 17). `4×==` shows `64.` (T).

## Percent

- `1250×6%` shows `75.`; `65+5%=` shows `3.25`, `68.25`; `85-8%=` shows `-6.8`, `78.2`; `125-10%=+4%=` shows `-12.5`, `112.5`, `4.5`, `117.0` (M p. 13). `125÷500%` shows `25.` (M p. 3).
- After × with %, = adds the percentage to the first number. After ÷ with %, = divides the percentage by the second number again, as = after = does; that rule is our own choice, because T fits two rules: `20×5%=` shows `1.`, `21.`; `5÷20%=` shows `25.`, `1.25` (T).

## Clearing

- C clears everything (M p. 3): `1+2C3=` shows `3.` (T).
- CE clears the last entry unless +, −, ×, ÷, or % followed it (M p. 3): `5+4` CE `3=` shows `4.`, `0.`, `8.` (M p. 9).

## Overflow

- A result of more than 8 digits before the point shows its first 8 digits with the point 8 places too far left, and a sign like a low, square C at the left end. Only C and CE work then (M p. 3).
- CE removes only the sign; the number stays for further calculation (M p. 3, 4): `85000000+25150000×` shows the sign and `1.1015000`, CE shows `1.1015000`, `12.5=` shows `13.76875` (M p. 9, 10). `12345×12345=` shows the sign and `1.5239902` (T).
- A negative overflow shows E in place of the sign (T).
- A division by zero shows the sign and `0.`, also for a negative number: `1÷0=` and `-1÷0=` (T).

## Longer examples

- Prices: `1.76÷4=` `0.44`, `1.2÷2.5=` `0.48` (M p. 14); `1.76÷64=` `0.0275`, `1.2÷42=` `0.0285714` (M p. 15).
- Account: `17.33+55-8.28=` shows `17.33`, `72.33`, `64.05`; consumption: `22689-22532÷11.2=` shows `22689.`, `157.`, `14.017857` (M p. 16).
- Square root of 26: `26÷5+5÷2=` shows `26.`, `5.2`, `10.2`, `5.1`; `26÷5.1+5.1÷2=` shows `26.`, `5.0980392`, `10.198039`, `5.0990195`; `×=` shows `25.999999` (M p. 18).

## Our own choices

M and T do not fully decide these cases, and E is no source for them or has no such key:

- An operation after % first completes the total as = does for +, −, and ×, because M p. 3 names × together with + for totals: `65+5%×2=` shows `3.25`, `68.25`, `136.5`; `20×5%+1=` shows `1.`, `21.`, `22.`. After ÷ it continues with the percentage: `5÷20%+1=` shows `25.`, `25.`, `26.`.
- A further = after such a total adds the percentage again: `65+5%==` shows `68.25`, `71.50`; `20×5%==` shows `21.`, `22.`. A new number gets it too: `20×5%=6=` shows `21.`, `7.`.
- A digit after % starts a new number, as after =. M p. 13 supports it: `65+` follows `1250×6%` without C.
- % without an operation before it divides by 100: `5%` shows `0.05`. % without a second number takes the number that = would take: `5+%` shows `0.25`.
- An operation after CE takes the cleared entry as zero: `5+4` CE `+1=` shows `5.`, `6.`.
- CE after =, %, or an operation changes nothing. For % and the operations this follows from M p. 3, for = from E. CE after `×-` or `×-4` clears the number with its sign (E).
- A percentage of a division that is too large even with the point 8 places to the left shows its first 8 digits and no places.
- After a negative overflow, CE shows the minus sign again: `-99999999-1=` CE shows `-1.0000000`. M p. 3 says only that the number stays.
- A sum with too many digits for its decimal places is cut to 8 digits and goes on as this shorter number: `10.198039÷2` shows `5.0990195`, not `5.0990196` (M p. 18). The places in force stay, so `99.5+1.1234567-100=` shows `100.62345`, `0.6234500`; this last part is our own choice.
