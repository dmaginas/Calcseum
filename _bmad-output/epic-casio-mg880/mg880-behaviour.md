# Behaviour of the Casio MG-880

Draft of 2026-12-23. Open points are in the last section; nothing there may be guessed in a test.

## Sources, in the order of their rank

1. **Videos A, B, C.** "Video" without a letter is A. **Video A:** a real MG-880, https://www.youtube.com/watch?v=BP3snsh7D5U (158 s: built-in song, scale, game rounds 1 to 4). Read from single pictures every 0.1 s and from the sound. Times are seconds in the video.
   - **Video B:** a real MG-880 beside an SL-880, https://www.youtube.com/shorts/igaKl4gdr5A (48 s: round 1 until the game is over).
   - **Video C:** a real MG-880, https://www.youtube.com/watch?v=bKkvV44yh0w (game from 290 s to 380 s, with rounds 5 and 8).
2. **Photo:** the front of a real MG-880, https://kakakumag.com/houseware/?id=11983.
3. **SL-880 manual:** Casio, 2018, https://www.casio.com/content/dam/casio/global/support/manuals/calculators/pdf/004-ja/s/SL-880_WA_JA.pdf. The successor. Press reports say that its game has the same rules. It has 10 digits, and the keys √, +/−, MC, ▶, and tax, which the MG-880 does not have.
4. **Catalogue:** https://calcuseum.com/SCRAPBOOK/BONUS/15758%5C1.htm (August 1980, 114 × 68 × 7 mm, 23 keys, LCD).

## Keys and switch (photo)

Switch: OFF, melody, CAL (GAME). Keys, from top to bottom:

| 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|
| (switch) | | MR | M− | M+ |
| MELODY / GAME (blue) | 7 Si | 8 Do | 9 Re | ÷ |
| % | 4 Fa | 5 Sol | 6 La | × |
| C | 1 Do | 2 Re | 3 Mi | − |
| AC (ON) | 0 Si | . La (AIM) | = | + (FIRE) |

The display has 8 digits.

## Game

- GAME shows the high score with 6 digits, then `16-30` (invaders and shots), about 2 s each, then the game (video 47 to 50; SL-880 manual).
- The left digit is the sight, the three bars in the second digit are the lives, and the six digits on the right are the field.
- AIM counts the sight up: 0 to 9, `n`, 0. FIRE removes an invader that equals the sight.
- Each step adds a random digit on the right. The invaders stand without gaps: after a hit, those left of the gap move right (video 59, 68).
- After the 16th invader, empty places follow and the rest moves on (video 73 to 77).
- A hit scores by its place, from the left 10, 20, 30, 40, 50, 60 in stage 1 and 20, 40, 60, 80, 100 in stage 2 (SL-880 manual).
- If a step is due at the moment of the shot, the step seems to come first, so the hit scores one place less. See the replays.
- FIRE hits the left one of several equal invaders (video A 61 and 72, video C 358: 05041 becomes 5041).
- When the sum of the digits hit in a round is a multiple of 10, the next invader is a UFO `n`. It scores 300 more, counts as one of the 16, and adds nothing to the sum. None comes after the 16th invader.
- If the field is full and the next step is due, a life is lost. The score is shown for about 2 s. Then the round goes on with an empty field, the sight 0, the invaders that have not come yet, and the same sum (video A 112 to 132: 7 invaders before, 15 after 1 hit; the UFO comes at 3 + 37 = 40).
- So an invader that was in the field at that moment comes again: 16 less the hits.
- The lives: three bars, then the middle and the lower bar, then the middle bar (video B).
- A new round starts with three lives again (video A 140: three bars after a round that ended with two).
- After a round: number of the round, `-`, and the score with 6 digits for about 2 s (`1-000600`).
- The game ends without lives or after 30 shots in a round. The display shows the same with the sign `GAME OVER` at the top left, `1-000220` (video B) and `8-006690` (video C), and stays. The high score stays (SL-880 manual).
- AC leads back to the calculator with `0.` (video C 315).
- Stage 1 and stage 2 have 9 rounds each, faster from round to round. In stage 2, invaders appear one place further left. Stage 1 follows stage 2 (SL-880 manual).
- The display is dark for about 0.1 s at a hit and 0.5 s at a UFO (video A 58, 93).

### Speed

Seconds for one step without a hit:

| Round | Seconds | Source |
|---|---|---|
| 1 | 1.18 | video B, 7 to 13 s: six steps |
| 5 | about 0.75 | video C, 341 to 346 s |
| 8 | about 0.45 | video C, 354 to 358 s |

The three values lie on a line. The other rounds are derived: 1.18 − 0.104 × (round − 1). Stage 2 is assumed to have the same speeds; no source shows it. The device of video A is slower in round 1 (1.3 to 1.4 s), so the devices differ.

### Replays

The place counts from the right, 1 = 60 points, 6 = 10 points.

- **Video B, round 1, lost at the end:** hits 4 at place 3, 9 at 3, 5 at 2, 9 at 1, 3 at 4 give 40 + 40 + 50 + 60 + 30 = 220, as shown. Their sum is 30, and a UFO follows.
- **Video A, round 2:** invaders 7 5 4 8 2 6 n 5 1 0 5 8 9 0 4 8. The hits give 790, and the display goes from 600 to 1390. The UFO follows 5 + 7 + 8 = 20.
- **Video A, round 1:** invaders 3 0 5 1 1 6 2 1 3 9 3 8 0 1 7 0. The hits by their places give 610, the display shows 600. **Round 3:** 980 by their places, 950 shown (1390 to 2340). In 1 and 3 of these hits a step came at the same moment.

## Calculator (SL-880 manual, not yet confirmed for the MG-880)

Only examples whose keys exist on the MG-880:

| Keys | Display |
|---|---|
| 4 − 6 = | −2. |
| 1 + 2 ÷ 3 × 4 − 5 . 5 = | −1.5 |
| 2 + 3 C 4 = | 6. |
| 2 + − 7 = | −5. |
| 23 + + 12 = , then 45 = | 35. , 68. (constant, sign K) |
| 5 − − 7 = , then 2 = | 2. , −3. |
| 12 × × 2 = , then 4 = | 24. , 48. |
| 9 ÷ ÷ 45 = , then 72 = | 5. , 8. |
| 200 × 5 % | 10. |
| 100 × 5 % , then + | 5. , 105. |
| 500 × 20 % , then − | 100. , 400. |
| 30 ÷ 60 % | 50. |
| 12 − 10 % | 20. |
| 120 + 25 % , then − | 160. , 40. |
| 80 × 9 M+ 50 × 6 M− 20 × 3 M+ MR | 720. , 300. , 60. , 480. (sign M, memory empty before) |

- AC does not clear the memory. A division by zero and a result with too many integer digits show `E`; C continues, AC starts anew. On the SL-880 the limit is 10 digits, on the MG-880 it must be 8.

## Sound (video, base pitch, about ±1 %)

- Scale: Do 500, Re 564, Mi 632, Fa 672, Sol 752, La 840, Si 944, Do 1008 Hz.
- The key MELODY plays "When the Saints Go Marching In" (video 12 to 29). Four short notes last 0.27 s each.
- AIM about 300 Hz, FIRE and a hit about 1088 Hz; four tones of 1088 Hz after a round.

## Open

1. Calculator of the MG-880: percent, constant, memory, overflow, and how the memory is cleared without MC. The SL-880 manual shows examples only for its own keys.
2. Melody mode: display, and whether a tone lasts as long as its key is held.
