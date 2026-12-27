# HP 48GX look

Measurements for the drawing, in our own words. The scan, the photos, and the PDF file stay outside the repository. Measured on 2026-12-27.

- **S** = scan of the front with a flatbed scanner, 1200 dpi, <https://commons.wikimedia.org/wiki/File:HP48GX_Calculator.jpg>: all places, sizes, and colours
- **P** = photo of another device, ROM R, <https://commons.wikimedia.org/wiki/File:HP-48GX_calculator_(23588938468).jpg>: check of the labels
- **Q** = photo of a third device, <https://commons.wikimedia.org/wiki/File:Hewlett-Packard_48GX_Scientific_Graphing_Calculator.jpg>: check of the labels
- **D** = drawing of the display, User's Guide, p. 1-2: the six annunciators. No scan or photo shows them lit.

All labels are the same in S, P, and Q. S was turned by 0.63° and slightly slanted; both are removed. It was also stretched: the pixels of the display are 4.636 units apart from left to right, but 4.707 from top to bottom. We take them as square (our reading), so all heights are divided by 1.0153. The case is then 80.8 × 179.7 mm; Wikipedia gives 79 × 179 mm for the series. "Own choice" marks what no source shows.

## Drawing area

808 × 1797 units, y goes down, 10 units for each millimetre of the original. Height at the start: 775. Then each pixel of the display covers 2 × 2 units of the screen (own choice).

The window has whole pixels, so it becomes 348 × 775, and a pixel of the display would be 1.997 instead of 2 wide: the picture would be a little blurred. So if a pixel is within 1 % of a whole number of screen pixels, the display draws it with this number, and the picture begins at a whole screen pixel. In all other sizes, it is drawn as measured (own choice).

| Part | Geometry |
|---|---|
| Case, outer edge | the whole area; corners about 45 at the top and 80 at the bottom; the lower edge is slightly arched. The surface is dark and rough; the app draws it smooth (own choice) |
| Notch at the top | a small dark triangle, x 293–316, y 12–32 |
| Front | x 45–772, y 36–1727; corners about 15 at the top and 50 at the bottom. Around it a dark groove: 5 wide at the left, 8 at the right and at the bottom, 3 at the top. At the bottom, light falls on it: a grey line, 3 thick |
| Light upper part | y 36–643, a step (darker line, 5 high) at y 643, then the light band of the menu keys down to y 765 |
| Dark lower part | from y 765 to the lower edge of the front, with a darker line of 5 at y 765 |
| Recess around the display | x 75–745, y 157–570; dark at the top, y 157–173, with soft edges. Light slope at the bottom: a trapezoid from x 90–722 at y 532 to x 78–742 at y 572, with round lower corners |
| Display | x 87–725, y 175–532, corner radius 8; a dark shadow, 7 high at the top and 12 wide at the right |

## Display

- The first pixel begins at x 100, y 216; 131 × 64 pixels of 4.636 × 4.636. In S a thin light line separates them. The app draws none, because it would flicker in other sizes (own choice).
- The annunciators stand above the pixels, y 186–208. D gives their order, shapes, and x, but it is only a sketch: with its heights they would touch the edge of the display (y is our own choice).

| Annunciator | x | Shape |
|---|---|---|
| Left shift | 111–154 | light arrow in a dark rectangle, as on the key |
| Right shift | 237–280 | light arrow in a dark rectangle, as on the key |
| Alpha | 338–375 | α |
| Alert | 436–484 | a dot between two arcs on each side: ((·)) |
| Busy | 558–593 | hourglass between two lines |
| Transmitting | 655–710 | arrow to the right that leaves a rhombus open at the left |

## Keys

Each key is a dark cap in a darker opening. The numbers are the openings.

| Rows | y | x | Size | Corner radius |
|---|---|---|---|---|
| 1, menu keys | 690 | 72, 189, 306.5, 424, 541, 658.5 | 86 × 58 | 18 |
| 2 to 5 | 806.5, 923, 1036, 1151.5 | as row 1 | 86 × 67 | 18 |
| ENTER | 1151.5 | 72 | 204 × 67 | 18 |
| 6 to 9, first column | 1266.5, 1382, 1496.5, 1612 | 72 | 86 × 67 | 18 |
| 6 to 9, other columns | as before | 205.5, 348, 490.5, 632.5 | 111 × 67 | 18 |

- The cap leaves about 7 of the opening free at the left, 10 at the top, 3 at the right, and 3 at the bottom. Its corners have a radius of about 14. A light line, 3 thick, runs along its upper edge.
- A small grey notch, 16 × 7, stands in the middle of the upper edge of each opening.
- The menu keys have a light field, 60 × 30, corner radius 5: x 86.5, 205, 324, 443, 561, 679; y 704.5. Its place on the cap changes from key to key only in the scan, because the light falls from one side; the app puts it into the middle of the cap.
- Light fields surround the keys of the digits: x 191–330, 337–472, 478–617; y 1232–1341, 1347–1459, 1464.5–1574. A field of the same kind surrounds the right shift key: x 59–185, y 1464.5–1574. Only the outer corners are round, radius 6.
- A pressed key moves down by 3 and gets darker (own choice).
- Only the shape of a key takes a click, not its corners (own choice).

## Labels

Fonts: Arimo for the straight letters and Tinos Italic for the formulas, both with the SIL Open Font License and already used by the HP-35 (own choice). Each label is stretched to its measured box, because the letters of the original are narrower. The 1 is drawn, because that of the original has no foot. Arrows, roots, the signs of the operations, π, ∫, and ∠ are drawn. The numbers are left–right and top–baseline.

### Front

| Label | x | y |
|---|---|---|
| "Calcseum" in place of the logo and the name of the manufacturer | 87–279 | 66–97 |
| 48GX, bold, slanted | 301–380 | 69.5–97.5 |
| 128K RAM, bold, slanted | 635–733 | 124–141.5 |

The small picture above 128K RAM, x 634–730, y 56–115, shows a curve in front of two turquoise sheets.

### On the keys

| Label | x | y |
|---|---|---|
| MTH, PRG, CST, VAR, NXT | 88–144.5, 210–260, 328–381, 446.5–498.5, 684–737 | 829–851 |
| ▲ ◀ ▼ ▶ | 575.5–604.5; 455.5–487.5; 578–606.5; 693.5–726.5 | 823.5–855; 942.5–970.5; 941–973; 941.5–969.5 |
| ' , STO, EVAL | 114–118.5, 210–260, 325.5–383.5 | 946–959.5, 945–967 |
| SIN, COS, TAN | 94–137, 208–262.5, 328.5–377.5 | 1060–1082 |
| √x, yˣ, 1/x | 451.5–492.5, 572–612, 689–730 | 1059–1082.5, 1054.5–1085, 1055–1086.5 |
| ENTER | 116–235.5 | 1174.5–1199.5 |
| +/−, EEX, DEL, ⬅ | 328.5–379, 448.5–498.5, 569–616.5, 692.5–724 | 1175–1197; the stroke of +/− ends at 1200; arrow 1173–1198.5 |
| α | 107–129 | 1291.5–1312.5 |
| 7 8 9 | 253.5–275.5, 396.5–420.5, 541.5–564 | 1286.5–1317.5 |
| 4 5 6 | 250–277.5, 396.5–419.5, 542.5–565 | 1401.5–1432.5 |
| 1 2 3 | 257–268, 397–420.5, 541–564 | 1517–1547.5 |
| 0, . | 252–276, 404–414 (a round dot) | 1632.5–1663.5, 1643–1653 |
| ÷ × − + | 682.5–711, + 680.5–711.5 | 1287–1316.5, 1404–1430.5, 1527.5–1534, 1632–1663.5 |
| ON, SPC | 96.5–135, 526–579.5 | 1636.5–1659.5 |
| Left shift ↰ | purple field 88–146 | 1398.5–1437.5; the dark arrow points to the left, its stem leaves the field at the lower right |
| Right shift ↱ | turquoise field 87–146 | 1512–1552.5; mirror image |

### Beside the keys

The white letters for α stand to the right of the lower corner of their key. Each is 17.5 high. The numbers are left–right.

| Row, baseline | Letters |
|---|---|
| 749.5 | A 165.5–177.5, B 283.5–294, C 401.5–412, D 519–530, E 636–645, F 752.5–762 |
| 874.5 | G 164.5–175.5, H 283–294, I 402–405, J 517.5–526, K 634–644.5, L 750.5–760 |
| 989.5 | M 164–179, N 283–294, O 400.5–412, P 518–528.5, Q 634–646, R 750.5–762 |
| 1104.5 | S 165–175.5, T 282.5–293, U 400.5–411.5, V 518–529, W 634.5–652, X 751.5–762.5 |
| 1220.5 | Y 401–412, Z 518–528 |

CANCEL stands below ON: x 78–155, y 1683–1701.5, white.

Above the keys, purple is for the left shift key and turquoise for the right one. Capitals are 18 high.

| Row, baseline | Purple, x | Turquoise, x |
|---|---|---|
| 796.5 | RAD 59.5–98.5, PREV 646.5–696 | POLAR 110–174, CHARS 201.5–267.5, MODES 317–387, MEMORY 426.5–513, STACK 556–617, MENU 707–760 |
| 912 | UP 70.5–94.5, DEF 192.5–229, →NUM 289.5–347.5, PICTURE 428–512, VIEW 563.5–610.5, SWAP 676.5–730.5 | HOME 107–163.5, RCL 239.5–277.5, UNDO 358–413.5 |
| 1026.5 | ASIN 80–124.5, ACOS 196–248, ATAN 313.5–362.5, x² 426.5–454.5, 10ˣ 542–580.5, eˣ 674–702; the raised signs from y 998 | ∂ 143–153.5, y 1007–1026.5; ∫ 259.5–273, y 1006–1026.5; Σ 374.5–391, ˣ√y 468–512 from y 998, LOG 591.5–628.5, LN 712–735 |
| 1142 | EQUATION 82–181.5, EDIT 304.5–347, PURG 418.5–472, CLEAR 555–620, DROP 678.5–730 | MATRIX 197.5–271, CMD 356.5–400.5, ARG 480.5–520.5 |
| 1257.5 | USER 61–110; ( 654–661.5 and ) 689.5–697.5, y 1235–1258 | ENTRY 122–185.5, SOLVE 232.5–293, PLOT 381.5–431, SYMBOLIC 497–599, # 712–728.5, y 1237.5–1258.5 |
| 1373 | [ 651.5–660.5 and ] 674–683, y 1349–1373.5 | TIME 239–286, STAT 381.5–430, UNITS 520–576.5, _ 702.5–728.5 at y 1369.5–1373.5 |
| 1488 | « 637.5–662 and » 671.5–696, y 1473–1486 | I/O 248.5–277.5, LIBRARY 365–447, EQ LIB 515.5–540 and 552–581, " 709–720 and 730–740.5, y 1468.5–1479 |
| 1603 | CONT 66.5–121; = 232.5–249.5, y 1590–1601; , 375.5–382, y 1591.5–1603.5; π 517.5–537.5, y 1585–1602; { 646.5–657.5 and } 679–690.5, y 1579–1603 | OFF 131.5–168, → 264–308, y 1587.5–1603.5; ↵ 404.5–448, y 1584.5–1603; ∠ 556–583, y 1582.5–1603; the two signs ":" 705–709.5 and 728–732.5, both y 1588–1600.5 |

## Colours

From S. P is darker and Q lighter, because of their light.

| Part | Colour |
|---|---|
| Case | `#4C4E51` |
| Light upper part, band of the menu keys | `#707978` |
| Dark lower part | `#4F5555` |
| Dark lines at the steps | `#545B5D` at y 643, `#4C5354` at y 765 |
| Groove around the front | `#393636`, grey line at the bottom `#6A6866` |
| Notch at the top | `#3B3D42` |
| Dark top of the recess | `#42484B` |
| Light fields around the digits | `#6D7474`, around the right shift key `#717877` |
| Cap | `#3A3A3E`, light line at its upper edge `#C5BEB0` |
| Opening | `#2C2926`, its notch `#5C5D5C` |
| Fields of the menu keys | `#E9E1D6` |
| Labels on the keys | `#DDD6CD` |
| Letters for α, CANCEL | `#D8CEC2` |
| Purple | `#C0B3DD`, field of the left shift key `#B5ABD4` |
| Turquoise | `#8FD5D7`, field of the right shift key `#8EC7C9` |
| "Calcseum", 48GX | `#E6EAEB` |
| 128K RAM | `#E2D7CB` |
| Display | from `#798C7B` at the left to `#758275` at the right |
| Shadow in the display | `#25231F`; the upper one stays dark over its 7 units and gets only a little weaker, to 38 % opacity; the right one fades out to the inside |
| Slope below the display | `#B1A493` in the middle, from `#A4998B` at the top to `#CDBEA9` near the bottom |
| Lit pixels and annunciators | `#4A4D72`, the middle value in the menu line of S |
