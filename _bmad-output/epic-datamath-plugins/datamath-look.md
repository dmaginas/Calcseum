# Datamath II look

Measurements for the drawing, in our own words. The photos stay outside the repository.

- **S** = front scan of a TI-2500-II, <http://www.datamath.org/BASIC/DATAMATH/IMAGES/TI-2500-II.jpg>, measured on 2026-12-23; the main source
- **H** = photo of a TI-2500-II by Joe Haupt, <https://commons.wikimedia.org/wiki/File:Vintage_Texas_Instruments_Pocket_LED_Calculator,_Datamath_II,_Model_TI-2500-II,_Made_in_the_USA,_Circa_1974_(9264361016).jpg> (CC BY-SA 2.0): shapes of the labels
- **L** = photo of a TI-2500-II with a lit display, <http://www.datamath.org/BASIC/DATAMATH/IMAGES/3D_TI-2500-II.jpg>: digits, order of the parts
- **V** = front photo of the first Datamath TI-2500, <https://commons.wikimedia.org/wiki/File:TI_DataMath_2500.jpg>: only for the symmetry of the case and the colours, because its light is even
- **M p.** = page of the manual, see datamath-behaviour.md

S is small (3.4 units for each pixel) and shows a little of the right side of the case. The drawing is symmetric and the key grid is evened out, as the original is. A distance can be wrong by about 4 units.

## Drawing area

830 × 1460 units, y goes down, 10 units for each millimetre of the original (139 × 76 mm). Symmetric about x = 415. Pairs are left and right edge.

| Part | Geometry |
|---|---|
| Case, outer edge | y 35–1425; x 65–765 at the top with corner radius 25, 50–780 at y 300, 35–795 from y 800 to 1000, 55–775 at the bottom with corner radius 35; the sides are slightly curved |
| Upper part of the case | y 35–266, plain, slopes away to the top; darker towards both sides |
| Light rim around the faceplate | 25 units wide, from y 266; around the upper corners and down both sides, 25 units high at the bottom (y 1342–1367) |
| Front edge of the case | y 1367–1425, a little darker |
| Black faceplate | y 293–1342; x 120–710 at y 360, 102–728 at y 620, 108–722 at the bottom; upper corner radius 45, lower corners square |
| Red display window | the upper end of the faceplate, y 293–375 |
| Recess below it, almost black | y 375–451 |
| Name strip | y 451–555, a thin lighter line at both edges |
| Key panel | y 555–1342 |

## Name strip

- "Calcseum" at the place of the logo: starts at x 229, baseline y 530, cap height 33. "II" at the right, as on the original: x 648–676, two upright bars joined by a bar at the top and at the bottom, same height.
- Letters are a plain sans serif with an even stroke of about 5 units.

## Keys

Keys are 110 high, corner radius 8. Rows are 143.5 apart, columns 143.

| Row | y of the centre | x of the centres |
|---|---|---|
| C, CE, %, ÷ | 653 | 200.5, 343.5, 486.5, 629.5 |
| 7, 8, 9, × | 796.5 | the same |
| 4, 5, 6, − | 940 | the same |
| 1, 2, 3, + | 1083.5 | the same |
| 0, decimal point, = | 1227 | 236.5, 415, 593.5 |

- Width 110; 0 and = are 182 wide.
- C, CE, %, ÷, ×, −, and + are beige, the digits and the decimal point white, = orange (S, H, L).
- The top face is flat, with a lighter edge at the top and left and a darker one at the bottom and right, about 4 units.
- Labels stand in the centre: cap height 40, digits 30 to 33 wide (0: 36, 1: 22; S and H agree), even stroke of 5 units with round ends, like engraved letters. The 1 has a foot and a small flag, the 4 is closed, the 7 is straight. CE is 68 wide. The signs ÷ − + are 38 wide, × is 31 wide and high; = is 38 wide with 17 between its bars; the point has a diameter of 13.

## Display

- 9 positions, distance 48, centred: first x 223, last x 607. The first one holds only the minus sign or the sign of an overflow.
- Digits are 40 high (y 318–358) and 25 wide, upright, line width 5. The point stands 17 to the right of the centre of its digit, at the bottom, diameter 8. L shows the proportions; the place in the window is our own conclusion, because L is not taken from the front.
- The usual segments: 6 has the upper bar, 9 the lower bar, 7 has three segments, 1 uses the right ones. L is too small to prove it; own choice.
- The sign of an overflow has only three segments: a bar on the left and one bar at each of its ends (M p. 3). It uses the lower half of the position; the half is our own choice. The E has all five segments (T).
- Unlit segments are invisible. A faint red glow surrounds a lit one.

## Switch

M p. 2 puts it on the left side of the case, where it is not visible from the front. No photo shows it closely. Our own choice, so that it can be reached:

- A small dark slot in the left edge of the case, x 66–90, y 110–230, with a grooved beige slider, 54 high and 3 away from the edges of the slot.
- The slider is at the upper end when ON and at the lower end when OFF. There is no label; the display shows the state (M p. 3).
- The area that takes the click is x 56–106, y 110–230; the outline of the case cuts its upper left corner.

## Colours

Taken from S and V, with their light evened out by eye.

| Part | Colour |
|---|---|
| Case | `#B8A078`, towards the sides `#9A8562` |
| Light rim | `#DCC6A0` at the top to `#C5AC80` at the sides |
| Front edge | `#A38D68` |
| Faceplate, key panel | `#252523` |
| Name strip | `#1D1D1C`, its lines `#45443F` |
| Red window | `#3A0A10`, recess `#0A0808` |
| Beige keys | `#C3AE85`, edges `#D8C7A2` and `#9C875F` |
| White keys | `#ECE7DE`, edges `#FFFFFF` and `#B9B4AA` |
| Orange key | `#FF7A1E`, edges `#FFA04F` and `#C95A0C` |
| Labels on the keys | `#26241F` |
| Labels on the name strip | `#D9CDA6` |
| Lit segment | `#FF2A2A` |
