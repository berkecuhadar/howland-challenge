# 02-BrickOut

## The game

A brick breaker. Keep the ball in play with the paddle and clear every brick to reach the next level. Five levels, three lives. The signature mechanic is the Smash (M9).

- Engine: Unity 6, 2D URP
- Platform: WebGL
- In-game language: English
- Colors, art, sound and music: original

## Technical rules

- The ball's velocity is set by your code. No bounce materials, no gravity, no forces.
- Colliders only answer "what did I hit". Cast the ball along its path so it can't pass through anything.
- Levels are data. A new level needs no new code.
- Milestones are completed in order. No polish before the levels work.

## Layout

| Thing | Value |
|-------|-------|
| Camera | Orthographic, size 5, 16:10 |
| Side walls (inner face) | x = -7.8 and 7.8 |
| Top wall (inner face) | y = 4.0, the strip above is for the HUD |
| Paddle | 2.4 x 0.35, center at y = -4.4 |
| Ball | 0.3 across |
| Brick | 1.2 x 0.5, 0.1 gap, 12 per row |
| Brick rows | First row at y = 3.0, then every 0.6 down |

## M1 - The field

- [x] Switch the platform to Web
- [x] Put everything under `Assets/!BrickOut!/Game`, same folders as Tetrax
- [x] A `Game` scene with the camera, the left, right and top walls, and an open bottom

Done when: the field looks as in the table and fills a 960x600 Game view.

## M2 - Paddle

- [x] Move with Left and Right or A and D at 14 units per second
- [x] Follow the mouse when it moves
- [x] Stop at the walls

Done when: the paddle never overlaps a wall, with keys or mouse.

## M3 - Ball

- [x] The ball sits on the paddle and follows it
- [x] Space or left click launches it up, 30 degrees off vertical
- [x] It moves at 7 units per second and reflects off the walls and the paddle
- [x] Below the screen, it goes back to the paddle

Done when: at 30 units per second (test value) it still never leaves through a wall.

## M4 - Aiming

- [ ] The hit point on the paddle sets the angle: center goes straight up, the edges go 60 degrees off vertical
- [ ] A side hit on the paddle doesn't save the ball
- [ ] The ball never travels flatter than 20 degrees from horizontal
- [ ] Speed stays constant after every bounce

Done when: you can aim at a chosen corner on purpose.

## M5 - Bricks

- [ ] Build a level from text rows, 12 characters each
- [ ] A hit brick breaks and the ball bounces off the side it struck
- [ ] One bounce per contact, also when touching two bricks at once
- [ ] When no breakable brick is left, load the next level

Done when: a full wall can be cleared with no brick skipped or passed through.

## M6 - Lives

- [ ] Start with 3 lives
- [ ] Losing the ball costs one and puts a new ball on the paddle
- [ ] At zero, log game over

Done when: a game can be lost, and cleared bricks stay cleared between lives.

## M7 - Levels and brick types

- [ ] `.` empty
- [ ] `1` breaks in one hit
- [ ] `2` takes two hits and looks cracked after the first
- [ ] `S` steel, never breaks and doesn't count toward clearing
- [ ] After level 5, log a win

```
Level 1        Level 2        Level 3

111111111111   .....11.....   11.22..22.11
111111111111   ....1111....   11.22..22.11
111111111111   ...111111...   11.22..22.11
111111111111   ..11111111..   11.22..22.11
               .1111111111.   11.22..22.11
               222222222222   11.22..22.11

Level 4        Level 5

222222222222   111111111111
111111111111   1SSSS..SSSS1
111111111111   1S22222222S1
............   1S22222222S1
SSS..SS..SSS   1S11111111S1
               1..........1
```

Done when: all five levels can be finished and the ball never gets stuck in a loop between steel bricks.

## M8 - Score and speed

- [ ] 50 points for a `1`, 150 for a `2`
- [ ] Each brick broken since the last paddle touch raises the multiplier by 1, up to 5
- [ ] Ball speed is 7 + 0.5 per level, plus 0.2 for every 10 bricks in the level, maximum 12
- [ ] Losing a life resets the speed bonus
- [ ] 1000 bonus for each life left after level 5
- [ ] Show score, lives, level and multiplier

Done when: sending the ball above the bricks feels like a reward.

## M9 - Smash

- [ ] Every broken brick fills 5% of the meter
- [ ] With a full meter, press Space just before the ball hits the paddle (0.15 s window)
- [ ] The ball then goes through bricks, including `2`, until it touches the paddle again
- [ ] Steel still bounces it
- [ ] A mistimed press empties half the meter

Done when: landing it takes attention and feels strong.

## M10 - Power-ups

A broken brick drops a capsule 12% of the time. Catch it with the paddle.

- [ ] Wide: paddle 3.6 wide for 12 s
- [ ] Multi: the ball splits into three, a life is lost only with the last one
- [ ] Slow: ball speed x 0.7 for 8 s
- [ ] Life: +1, maximum 5, much rarer than the others
- [ ] At most two capsules falling at once
- [ ] Losing a life or finishing a level clears all effects

Done when: you move differently because a capsule is falling.

## M11 - Game flow

- [ ] Main menu, game, pause (Esc or P), game over, win
- [ ] How to play on the main menu: controls and the Smash
- [ ] Level name on screen before each level
- [ ] Restart and back to menu
- [ ] Saved high score

Done when: several rounds can be played without reloading.

## M12 - Sound and feel

- [ ] Sounds for paddle, wall, brick, steel, power-up, smash, lost ball and level clear
- [ ] Brick pitch rises with the multiplier
- [ ] Looping music with a mute option
- [ ] Particles when a brick breaks, a trail behind the ball, a small shake on smash hits

Done when: you can follow a rally with your eyes closed.

## M13 - WebGL

- [ ] 960x600, field never cut off when the window is resized
- [ ] No Quit button
- [ ] "Press any key" screen
- [ ] High score survives a reload
- [ ] Gzip with Decompression Fallback
- [ ] Build into `02-BrickOut/Build`
- [ ] Mark BrickOut as done in the README

Done when: the game is playable start to finish in a browser, Space and arrow keys do not scroll the page, and the console shows no errors.
