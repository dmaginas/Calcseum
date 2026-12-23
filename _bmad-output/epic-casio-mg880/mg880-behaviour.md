# Behaviour of the Casio MG-880

As of 2026-12-23. Where no source shows a case, it is listed under own choices.

## Sources, in the order of their rank

1. **Videos A, B, C.** "Video" without a letter is A. **Video A:** a real MG-880, https://www.youtube.com/watch?v=BP3snsh7D5U (158 s: built-in song, scale, game rounds 1 to 4). Read from single pictures every 0.1 s and from the sound. Times are seconds in the video.
   - **Video B:** a real MG-880 beside an SL-880, https://www.youtube.com/shorts/igaKl4gdr5A (48 s: round 1 until the game is over).
   - **Video C:** a real MG-880, https://www.youtube.com/watch?v=bKkvV44yh0w (game from 290 s to 380 s, with rounds 5 and 8).
2. **Photo:** the front of a real MG-880, https://kakakumag.com/houseware/?id=11983.
3. **SL-880 manual:** Casio, 2018, https://www.casio.com/content/dam/casio/global/support/manuals/calculators/pdf/004-ja/s/SL-880_WA_JA.pdf. The successor. Press reports say that its game has the same rules. It has 10 digits, and the keys √, +/−, MC, ▶, and tax, which the MG-880 does not have.
4. **H-1 manual:** Casio, undated, with a vacuum fluorescent display, https://www.wass.net/manuals/Casio%20H-1.pdf. 8 digits; it mentions no sign for the constant. The scan contains the English text, but not the pages with the examples.
5. **CQ-1 manual:** Casio, about 1977 (its examples are from June 1977), https://www.wass.net/manuals/Casio%20CQ-1.pdf. A clock with a calculator with 8 digits, without percent and memory.
6. **Collector page:** http://weltenschule.de/TableHooters/Casio_MG-880.html, a technical description of an opened MG-880. For sound, melody mode, and memory it ranks directly after the videos. It confirms that AC also clears the memory, and that an error is shown with a digit of the display.
7. **Catalogue:** https://calcuseum.com/SCRAPBOOK/BONUS/15758%5C1.htm (August 1980, 114 × 68 × 7 mm, 23 keys, LCD).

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

## Computer keyboard

Our own choice, close to that of the Datamath:

| Key | Calculator key |
|---|---|
| 0 to 9, also on the number pad | the digit |
| . or , | decimal point, AIM in the game |
| + | +, FIRE in the game |
| − * / | − × ÷ |
| % | % |
| Enter or = | = |
| Backspace | C |
| Delete | AC |
| G | the blue key: GAME, MELODY |
| R | MR |
| M | M+ |
| N | M− |

A key that is held down counts once. In the melody mode, its note lasts as long as it is held. The switch needs the mouse.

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
- The display is dark for about 0.1 s at a hit and at a shot that hits nothing, and 0.5 s at a UFO (video A 58, 54.3, 93).

### Own choices

No source shows these cases. Tests name them "own choice".

- The time for a step stands still while the display is dark after a hit.
- AIM and FIRE do nothing while a score or `16-30` is shown.
- GAME does nothing during a game, also not while the high score or `16-30` is shown before round 1.
- Only `GAME OVER` can set a new high score, not AC during a game.
- Stage 2 shows its rounds as 1 to 9 again.
- The score stops at 999999.
- If a step is due at the moment of the shot, the step comes first.
- After the 30th shot, the game ends only if invaders are left.
- After a lost life, the score stands alone, without the round. Then the field stays empty for one step before the first invader comes. At the start of a round, the first invader is there at once.
- A round starts with the sight 0.
- A sum of 0 brings no UFO. A hit that does not change the sum, a 0 or a UFO, brings none either.
- Once the sum has reached a multiple of 10, the UFO comes, also if another hit changes the sum before the next step. If it is due after the 16th invader, it comes only when a lost life brings invaders again.
- AIM and FIRE also work while the display is dark after a shot. Each shot counts. A shot that hits nothing counts like a hit for the dark time: the step stands still, and the 0.5 s after a UFO are not shortened.
- After the last shot of a round or a game, the display is dark first, and then the score appears, with its tone.
- The high score and `16-30` stand at the right end of the display.
- A damaged or locked file with the high score counts as 000000. If the file cannot be written, the high score stays in memory only. A higher score in the file stays there.
- The high score outlives the app; each start and each change of the model begins with `0.`.
- A computer key that is held down counts once. The comma works like the point, because some number pads have one.
- The game stands still while the model is not in the window. If the app stood still, the game makes up at most 0.1 s.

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

## Calculator

No manual of the MG-880 was found. The examples come from the SL-880, H-1, and CQ-1 manuals. Where they contradict each other, the older ones count: like the MG-880, both have 8 digits, and the H-1 has the same keys for memory and clearing (MR, M−, M+, C, AC, no MC).

| Keys | Display | Source |
|---|---|---|
| 4 − 6 = | −2. | SL-880 |
| 1 + 2 ÷ 3 × 4 − 5 . 5 = | −1.5 | SL-880 |
| 12 + 3 − 45.6 × 89 ÷ 7 = | −389.0571 | CQ-1 p. 14 |
| 2 + 3 C 4 = | 6. | SL-880 |
| 2 + − 7 = | −5. | SL-880 |
| 23 + + 12 = , then 45 = | 35. , 68. (sign K) | SL-880 |
| 5 − − 7 = , then 2 = | 2. , −3. (sign K) | SL-880 |
| 12 × × 2 = , then 4 = | 24. , 48. (sign K) | SL-880 |
| 9 ÷ ÷ 45 = , then 72 = | 5. , 8. (sign K) | SL-880 |
| 3.3 × × 23 = , then 116 = | 75.9 , 382.8 | CQ-1 p. 15 |
| 12 ÷ ÷ 963 = , then 2580 = | 80.25 , 215. | CQ-1 p. 15 |
| 200 × 5 % | 10. | SL-880 |
| 100 × 5 % , then + | 5. , 105. | SL-880 |
| 500 × 20 % , then − | 100. , 400. | SL-880 |
| 30 ÷ 60 % | 50. | SL-880 |
| 12 − 10 % | 20. | SL-880 |
| 120 + 25 % , then − | 160. , 40. | SL-880 |
| 80 × 9 M+ 50 × 6 M− 20 × 3 M+ MR | 720. , 300. , 60. , 480. (sign M, memory empty before) | SL-880 |

### Rules

- The keys work in the order in which they are pressed, without precedence (SL-880). A wrong operation key is replaced by the next one (SL-880, H-1 p. 2).
- The display has 8 positions, and a minus sign takes one of them. So a negative number has 7 digits (H-1 p. 6 and 7, CQ-1 p. 14).
- Digits after the decimal point that do not fit are dropped, "underflow" (H-1 p. 4, CQ-1 p. 20).
- An operation key pressed twice keeps the number as a constant for the second place: 5 − − 7 = is 7 − 5 (SL-880, CQ-1 p. 15).
- `a × b %` is a × b ÷ 100, and + or − then adds it to a or takes it from a. `a ÷ b %` is a ÷ b × 100. `a − b %` is (a − b) ÷ b × 100. `a + b %` is a ÷ (1 − b ÷ 100), and − then shows the difference to a (all SL-880, derived from the examples).
- M+ and M− finish the calculation and add the result to the memory or take it away. MR shows the memory without clearing it (H-1 p. 3).
- C clears the number just entered. After an operation key, it clears everything but the memory (H-1 p. 3).
- AC clears everything, also the memory, and ends an error (H-1 p. 4). On the SL-880, AC keeps the memory, but that one has the key MC.
- A division by zero and a result, an intermediate result, or a memory with more than 8 integer digits, 7 if negative, show `E` in the first position and lock the calculator. Only AC ends that (H-1 p. 6, CQ-1 p. 14). On the SL-880, C continues.
- With `E`, the display also shows the result divided by 100 000 000 (H-1 p. 6; the SL-880 does the same for its 10 digits).

### Own choices for the calculator

No source shows these cases. Tests name them "own choice".

- Digits that do not fit are cut and not rounded, and the calculation goes on with the cut number: 2 ÷ 3 = shows 0.6666666, and 1 ÷ 3 × 3 = shows 0.9999999. The zero before the point takes a position, so −2 ÷ 3 = shows −0.666666.
- Zeros at the end of the decimals are not shown in a result, but in an entry they are. −0 does not appear.
- An entry has at most 8 digits; further digits and a second point do nothing. A first point enters `0.`.
- = after an operation key without a second number drops the operation, and the number stays. A further = without a constant does nothing. A digit after = starts a new calculation, an operation key goes on with the result.
- With a constant, a further = calculates with the result: 23 + + 12 = = shows 58. The same operation key pressed a third time changes nothing. Another operation key, C after an operation key or =, and AC end the constant.
- With a constant, = always calculates with the number in the display, also directly after the second press: 23 + + = shows 46.
- With a constant, an operation key after a typed number or after = starts a new calculation with the number in the display, also the same key: 23 + + 12 + 5 = shows 17. Directly after the constant, another operation key takes over its number: 23 + + × 2 = shows 46.
- After C, the calculator waits for the second number again. = then shows the first number, as without a second number. An operation key replaces the pending one and shows the first number again; also the same key makes no constant.
- With a constant, M+ and M− calculate only after a new number. Else they take the number in the display, so the result of = counts once.
- C after = clears like C after an operation key.
- After `× %`, only the first + or − has the special meaning, after `+ %` only the first −. It shows a finished result; the key does not wait for another number. Every other key goes on as after =.
- This + or − calculates with the shown, already cut number: 10 + 30 % shows 14.285714, and − then shows 4.285714.
- % without a pending operation, without a second number, or with a constant does nothing.
- MR counts like an entered number. A digit after it starts a new number.
- The signs K and M stand at the top of the display, as on the SL-880. M is lit while the memory is not 0.
- With `E`, the number stands at the right end: 99999999 + 1 = shows `E` and 1. , 12345678 × 100 = shows `E` and 12.34567 (7 positions are left). A division by zero shows `E` and 0.
- With `E`, a number that has too many integer digits even after the division by 100 000 000 shows its first digits: 99999999 × 99999999 = shows `E` and 9999999.
- K stays lit while `E` is shown. If the memory overflows, it keeps its old value, so M stays lit with `E` too.
- GAME ends the open calculation and clears the memory (collector page). AC leads back from the game. With `E`, GAME does nothing.
- During the game, K and M are out.
- Outside the game, the point, the comma, and + of the computer press the same keys as in the game, so they calculate.

## Sound (video A, about ±1 %, and collector page)

The device plays one tone at a time, a square wave with equal halves. The tones of the game keep their volume (video A 77.4 to 79.3 and 113.2 to 115.2). Notes start at full volume and fade in 7 steps (collector page).

| Event | Tone | Source |
|---|---|---|
| GAME starts the game | 1088 Hz, 0.03 s | video A 46.2 |
| AIM | none | video A 51 to 57: 13 changes of the sight without a tone |
| FIRE hits a digit | 1088 Hz, 0.05 s | video A 52.4, 55.6, 58.2 |
| FIRE hits no invader | 495 Hz, 0.03 s; the display is dark for about 0.1 s | video A 54.3, 91.6, 135.4 (dark: 54.3 and 91.7) |
| FIRE hits a UFO | falls evenly from 2060 to 1540 Hz in 0.4 s | video A 92.9, 131.8 |
| A round is cleared | four tones of 1088 Hz: 0.21, 0.43, 0.43, 0.21 s, with gaps of 0.22 s, while the score is shown | video A 77.4, 103.7, 138.2 |
| A life is lost | 736 Hz for 1.95 s, while the score is shown | video A 113.2; video B 14.0 and 30.7 |
| The last life is lost, `GAME OVER` | the same tone | video B 39.7 to 41.7, partly covered by the SL-880 beside it |

The device of video B sounds about 6 % higher (hit 1156, lost life 780 Hz), so the devices differ. The values of video A count.

## Melody mode

- The switch has the positions OFF, melody, and CAL, from left to right (photo, video A 14).
- Eleven keys play notes: `.` La 420, `0` Si 472, `1` Do 500, `2` Re 564, `3` Mi 632, `4` Fa 672, `5` Sol 752, `6` La 840, `7` Si 944, `8` Do 1008, `9` Re 1128 Hz. Do to Do is measured (video A 35.8 to 41); `.`, `0`, and `9` are derived by the octave (labels on the photo; collector page: 11 notes).
- A note lasts as long as its key is held: the notes of the scale last 0.47 to 0.87 s, and each fades to about 70 % in 0.5 s and 40 % in 0.8 s (video A). This gives one step of 10 % each 0.11 s.
- The keys also calculate: after the scale, the display shows `12345678.` (video A 38 to 42).
- The other keys play a short blip (collector page).
- MELODY plays "When the Saints Go Marching In", a traditional song. Meanwhile the display shows only three bars in the last position (video A 14 to 30, collector page).
- The song has 64 beats of 0.273 s and starts again without a pause (video A 12.33 to 33.4). Notes with their beats, `–` is a rest:
  Do 1, Mi 1, Fa 1, Sol 2, – 3; Do 1, Mi 1, Fa 1, Sol 2, – 3; Do 1, Mi 1, Fa 1, Sol 2, Mi 2, Do 2, Mi 2, Re 5; Mi 1, Mi 1, Re 1, Do 4, Mi 2, Sol 2, Sol 1, Fa 5; Mi 1, Fa 1, Sol 2, Mi 2, Do 2, Re 2, Do 5.
- In the song, the same 7 steps, down to 30 %, are spread evenly over the length of each note (video A). Do and Re are the lower ones, 500 and 564 Hz. One pass lasts 17.5 s.
- After the song, the display shows `0.` (video A 34).
- Moving the switch from melody to CAL keeps the number in the display (video A 42 to 46).
- Switching off clears the memory, and so does the start of the game (collector page).

### Own choices for sound and melody mode

No source shows these cases. Tests name them "own choice".

- In the position CAL, the calculator keys are silent. The blip of the other keys in the melody mode is 1088 Hz for 0.03 s.
- A held note stays at 30 % after the 7th step until the key goes up.
- MELODY, AC, a note key, and the switch stop the song, MELODY and AC without a blip. A note key then plays its note and enters its digit. The other keys do nothing during the song.
- MELODY clears the open calculation and the constant, but not the memory; the sign M stays lit. After the song stops, the display shows `0.`. AC also clears the memory, as always.
- With `E`, note keys sound and other keys blip, but only AC and OFF end the error. MELODY does nothing.
- If a second note key goes down, only its note sounds. The first one stays silent when the second goes up. A blip also ends a held note.
- The switch keeps the whole calculation and the memory between melody and CAL, in both directions. After a game it leads to `0.`. OFF clears everything but the high score.
- A click on a position moves the switch there directly.
- AC, the switch, another model, and closing the app end each tone at once. Minimizing does not.
- "Sound off" ends a tone at once. The song goes on silently, and "sound on" lets it be heard from its current beat.
- If the app stood still, the song makes up at most 0.1 s, like the game.
- After the 30th shot, `GAME OVER` has the same tone as after the last life.
- A new tone ends the one before.
- "Sound on" does not bring back a tone of the game or a note that "sound off" has ended, only the song.
- In the song, each of the 8 volumes of a note, 100 % to 30 %, lasts one eighth of the note.
- AC or a new game during the dark time after the last shot also ends the tone that would come with the score.
- MELODY ends a held note. A key that the mouse and the computer keyboard hold together goes up with the last of them.
- A click on the current position of the switch changes nothing.
- If the computer cannot play sound, the MG-880 is silent without a message, and the next tone tries again.
- The sound output closes after 30 s of silence. The next tone opens it again.
- Moving the switch to melody opens the sound output without a sound, so that the first note is not late.
- A note whose key goes up while the sound output still opens is heard for 0.05 s as soon as it is open. The same applies to every other tone that is ended meanwhile.
- The entry in the menu is `Sound` with a check mark, on at the first start. "Sound off" is kept for all models, also after a restart of the app. If its file is missing or damaged, the sound is on; if it cannot be written, there is no message. Everything else behaves as with sound.
- The app starts in the position CAL. The switch ends a running game without a new high score.
