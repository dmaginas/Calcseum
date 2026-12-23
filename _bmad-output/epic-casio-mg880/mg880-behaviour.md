# Behaviour of the Casio MG-880

Draft of 2026-12-23. Open points are in the last section; nothing there may be guessed in a test.

## Sources, in the order of their rank

1. **Video:** a real MG-880, https://www.youtube.com/watch?v=BP3snsh7D5U (158 s: built-in song, scale, game rounds 1 to 4). Read from single pictures every 0.1 s and from the sound. Times are seconds in the video.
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
- A hit scores by its place, from the left 10, 20, 30, 40, 50, 60 in stage 1 and 20, 40, 60, 80, 100 in stage 2 (SL-880 manual). Round 1 of the video confirms stage 1: its first 14 hits give 550, and the display shows 600 after the last two.
- When the sum of the digits hit in a round is a multiple of 10, the next invader is a UFO `n` (video 86: 5 + 7 + 8 = 20). It scores 300 more. None comes after the 16th invader (video 75: sum 50).
- If the field is full and the next step is due, a life is lost. The score is shown for about 2 s, and the round starts again (video 112 to 115).
- After a round: number of the round, `-`, and the score with 6 digits for about 2 s (`1-000600`, video 77; `2-001390`, 103; `3-002340`, 138).
- The game ends without lives or after 30 shots in a round. The display shows the round and the score. The high score stays (SL-880 manual).
- Stage 1 and stage 2 have 9 rounds each, faster from round to round. In stage 2, invaders appear one place further left. Stage 1 follows stage 2 (SL-880 manual).
- The display is dark for about 0.1 s at a hit and 0.5 s at a UFO (video 58, 93).
- Steps without a hit last about 1.3 to 1.4 s in round 1 and 1.0 to 1.1 s in rounds 2 and 3. To be measured again in the plan.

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
2. Speed of rounds 4 to 9 and of stage 2.
3. Which of several equal invaders is hit first: the video shows the left one (61, 72). Two cases only.
4. Whether a new round gives back lost lives. Round 4 of the video seems to show three bars after round 3 with two.
5. Melody mode: display, and whether a tone lasts as long as its key is held.
