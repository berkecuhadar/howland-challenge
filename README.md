# howland-challenge

My take on Geoff Howland's four game challenge: make four small classics, in order, and finish each one before starting the next. The idea comes from his article [How Do I Make Games? A Path to Game Development](https://www.gamedev.net/articles/programming/general-and-gameplay-programming/how-do-i-make-games-a-path-to-game-development-r892/).

Built with Unity 6 (6000.3.21f1) and played in the browser.

| # | Game | Genre | Status |
|---|------|-------|--------|
| 1 | [Tetrax](docs/01-tetrax.md) | Falling blocks | Done |
| 2 | BrickOut | Brick breaker | Next |
| 3 | Mac-Pan | Maze chase | Planned |
| 4 | ZupperTurkBros | Side-scrolling platformer | Planned |

A game is done when it has a main menu, pause, game over, sound, high scores and a playable build.

## Tetrax

A falling block puzzle in a 10x20 well with a neon look. Its own twist is the Charge meter: every cleared row fills a fifth of it, and a full meter lets you throw away the current piece.

| Key | Action |
|-----|--------|
| Left / Right | Move |
| Up | Rotate |
| Down | Soft drop |
| Space | Hard drop |
| C | Spend the charge |
| Esc | Pause |

## Running the project

1. Run `git lfs install`, then clone the repository.
2. Open a game folder, such as `01-Tetrax`, in Unity Hub. Each folder is its own Unity project.
3. Open the `MainMenu` scene under `Assets/!Tetrax!/Game/Scenes` and press Play.

## Credits

The font is [Oxanium](https://github.com/sevmeyer/oxanium), under the SIL Open Font License.
