# HP-35 look

Measurements for the drawing, in our own words. The photos stay outside the repository.

- **R** = front photo, <https://commons.wikimedia.org/wiki/File:HP-35_Red_Dot.jpg> (first production run, 1972; CC BY-SA 4.0), measured on 2026-12-23
- **T** = front photo of a later unit, <https://thimet.de/CalcCollection/Calculators/HP-35/Contents.htm>
- **M cover** = cover of the operating manual, see hp35-behaviour.md

R has a slight perspective: distances grow by about 3 % from top to bottom. The key grid below is evened out, because the original has equal distances. The original is about 8.3 cm wide and 14.9 cm high (Smithsonian, <https://si.edu/object/calculator-pocket-electronic-hp-35%3Anasm_A19850582000>).

## Drawing area

1490 × 2470 units, y goes down. The device is symmetric about x = 745. Pairs are left and right edge.

| Part | Geometry |
|---|---|
| Case, outer edge | top y 62, bottom y 2400; x 205–1285 at the top with corner radius 25, 160–1330 at y 150, 120–1370 at y 600, 95–1395 from y 1500 down; the lowest 200 units form two dark feet left and right of the frame |
| Raised rim of the case | between the outer edge and the frame, a dark bevel with a light line at its outer edge |
| Display window, red-black plastic | x 240–1250 at the top, 230–1260 at the bottom, y 112–385 |
| Dark pane behind it | x 275–1215, y 155–325, corner radius 12 |
| Silver bar | the width of the window, y 392–420 |
| Silver frame around the keys and the plate, line width 12 | x 232–1258 at y 430, 175–1315 at y 2370, corner radius 20 |
| Key panel, grained dark brown-grey | inside the frame, down to y 2285, with a soft bevel |
| Name plate, black | x 230–1260, y 2295–2365 |

## Switch

| Part | Geometry |
|---|---|
| Slot | x 392–545, y 487–540 |
| Slider with 7 vertical grooves | width 105; at the right end when ON, at the left end when OFF |
| Labels, cap height 24 | OFF ends at x 375, ON starts at x 552, baseline y 523 |

## Keys

Centre of each key opening. The key cap is about 8 units smaller on each side, has a bright top face, a darker lower front edge, and a light reflection at the lower and right edge of the top face. Opening corner radius 14.

| Row | y | x of the centres |
|---|---|---|
| x^y, log, ln, e^x, CLR | 682 | 329, 537, 745, 953, 1161 |
| √x, arc, sin, cos, tan | 888 | the same |
| 1/x, x⇄y, R↓, STO, RCL | 1094 | the same |
| ENTER↑, CHS, EEX, CLx | 1300 | 431, 745, 953, 1161 |
| −, 7, 8, 9 | 1506 | 318, 555, 846, 1137 |
| +, 4, 5, 6 | 1712 | the same |
| ×, 1, 2, 3 | 1918 | the same |
| ÷, 0, decimal point, π | 2124 | the same |

| Key | Opening, width × height |
|---|---|
| Function and control keys, − + × ÷ | 112 × 100 |
| ENTER↑ | 315 × 100 |
| Digits, decimal point, π | 164 × 100 |

- The labels of the first four rows stand on the panel above their key, baseline 16 units above the opening: `x^y` and `e^x` with a raised exponent, `√x` with the bar over the x, `CH S`, `E EX`, and `CL x` with a gap. Only ENTER↑, the operations, the digits, the decimal point, and π are labelled on the key.
- Letters are a sans serif like Helvetica, cap height 35 on the panel and 42 on the keys. The x, y, e, and π of the formulas are an italic serif with about the same stroke as the sans serif, not bold (compared with R on 2026-12-23).

## Display digits

- 15 positions, distance 61, first centre x 337 (sign), last x 1191.
- Digits are 48 high (y 211–259), 28 wide, slanted by about 5°, line width 5, with rounded ends. The decimal point is a dot of diameter 11 at y 255 in the middle of its position.
- 6 has the upper bar and 9 the lower bar. 7 has no upper left segment. 1 uses the right segments. Unlit segments are invisible.

## Colours

Sampled from R, reflections removed by eye where noted.

| Part | Colour |
|---|---|
| Panel | `#4E473D` in R under warm light, black-brown in T; use `#3B3731` |
| Case | `#32312D`, rim `#1E1B18` |
| Silver | `#E2DAC5` to `#A79F8C` |
| Labels on the panel | `#E6DFC4` |
| Blue keys | top `#5DAAD2`, lower edge `#32758F`, label `#F2EFE2` |
| Black keys | `#141213` |
| Grey keys (arc, sin, cos, tan) | `#5B5650` |
| Light keys | top `#EDE6D6`, lower edge `#AA9A81`, label `#4A443C` |
| Display window | `#2B1919`, dark pane `#100202` |
| Lit segment | `#FF2A3C` with a faint red glow |

## Versions of the original

- The first production run (R) has a red dot beside ON that is visible when the switch is on, a small raised point on the 5 key, and a name plate without "35".
- Later units (T) have none of these, and the name plate ends with "35". The corrected ROM v4 belongs to later units.
