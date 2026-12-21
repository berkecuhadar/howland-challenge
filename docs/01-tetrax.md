# 01-Tetrax

## About this repo

I'm following Geoff Howland's [How do I make games? A Path to Game Development](https://www.gamedev.net/articles/programming/general-and-gameplay-programming/how-do-i-make-games-a-path-to-game-development-r892/). Four games, each harder than the last: Tetris, Breakout, Pac-Man, Super Mario Bros. The rule is to finish each one, menus and sound included, before starting the next. My versions are Tetrax, BrickOut, Mac-Pan and ZupperTurkBros.

I also want to practice building from a designer's brief. I don't have a designer, so I asked an AI to be one. It gives me the tasks, I build them in Unity.

## The game

A falling block puzzle played in a 10x20 well. Full rows are cleared, the speed increases over time, and the game ends when a new piece has no room. The signature mechanic is the Charge meter (M9).

- Engine: Unity 6, 2D URP
- Platform: WebGL
- In-game language: English
- Colors, art, sound and music: original

## Technical rules

- The board is a data grid. No rigidbodies, no colliders.
- Sprites only show what the grid says.
- One cell is one Unity unit.
- Milestones are completed in order. No polish before line clearing works.

## M1 - The well

- [x] Draw a centered 10x20 board
- [x] Keep the board state in a grid

Done when: the grid is visible in Play mode.

## M2 - First piece

- [x] Spawn a T at (4, 18)
- [x] Drop it one cell every 0.8 s

Done when: the piece falls on its own and stops at the floor.

## M3 - Movement

- [x] Left, right and down on the arrow keys, up to rotate
- [x] Check every move before making it

Done when: no input can push a piece out of the well.

## M4 - Stacking

- [x] Lock a piece when it can't fall
- [x] Spawn the next one
- [x] Log game over when there's no room

Done when: the well can be filled and the game ends.

## M5 - All pieces

- [ ] I, O, T, S, Z, J, L, each with its own color (not the classic ones)
- [ ] 7-bag: shuffle all seven, deal them, shuffle again
- [ ] O doesn't rotate

Done when: every 14 pieces contain exactly two of each type.

## M6 - Line clear

- [ ] Remove full rows and move everything above down
- [ ] Handle one to four rows at once

Done when: clearing two rows separated by an unfilled row leaves every block in the correct place.

## M7 - Controls

- [ ] Holding a direction repeats: 0.17 s delay, then every 0.05 s
- [ ] Hard drop on Space
- [ ] Lock 0.5 s after touching down
- [ ] Wall kick: shift one or two cells so rotation works next to walls
- [ ] Ghost piece

Done when: no key press feels ignored.

## M8 - Score and speed

- [ ] 100 / 300 / 500 / 800 for one to four rows, times the level
- [ ] Soft drop 1 point per cell, hard drop 2
- [ ] Level up every 10 rows
- [ ] Fall interval 0.8 x 0.85^(level - 1) s, minimum 0.08
- [ ] Show score, level, rows and next piece

Done when: level 1 feels relaxed and level 10 feels tense.

## M9 - Charge

- [ ] Each cleared row fills 20% of the meter
- [ ] When it's full, C throws away the current piece and brings the next
- [ ] Using it empties the meter

Done when: the player has to decide between spending and saving it.

## M10 - Game flow

- [ ] Main menu, game, pause (Esc), game over
- [ ] Restart and back to menu
- [ ] Saved high score

Done when: several rounds can be played without reloading.

## M11 - Sound and feel

- [ ] Sounds for move, rotate, lock, clear, level up and game over
- [ ] Looping music with a mute option
- [ ] Flash on cleared rows
- [ ] Small screen shake on hard drop

Done when: each event is recognizable by sound alone.

## M12 - WebGL

- [ ] Switch the platform to Web early, not at the end
- [ ] 960x600, board never cut off when the window is resized
- [ ] No Quit button
- [ ] "Press any key" screen, since browsers block audio until then
- [ ] High score survives a reload
- [ ] Gzip with Decompression Fallback
- [ ] Build into 01-Tetrax/Build
- [ ] Mark Tetrax as done in the README

Done when: the game is playable start to finish in a browser, arrow keys and Space do not scroll the page, and the console shows no errors.
