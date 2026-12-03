# Lucky Dice

A 2D top-down survival game made for **Unity Game Jam 2026** (theme: **Lucky Number**).

Roll the die, and the number you roll multiplies your damage. Chase the Lucky Number for a bonus, roll the same number three times in a row for a jackpot, and survive as long as you can.

## How to play

| Input | Action |
|---|---|
| WASD / Arrow keys | Move |
| Mouse | Aim |
| Hold Left Click / Space | Shoot |
| E | Re-roll the die (2 second cooldown). The first roll of a run is automatic |
| B | Open or close the shop |
| X | Use a jackpot bought in the shop |
| Esc / P | Pause |

## Mechanics

- **Dice damage:** `damage = (10 + 2 × weapon upgrades) × number on the die`.
- **Lucky Number:** one face of the die is lucky, and it changes every 60 seconds. While the die shows it, shots deal double damage, or fire 1.5× faster when doubling would go past 60.
- **Jackpot:** three identical rolls in a row let you pick one reward: full regeneration, a critical hit (every shot deals 400 for 8 seconds), or a debuff (enemies are slow and cannot attack for 6 seconds).
- **Jackpot chance:** every kill since your last jackpot makes the die more likely to repeat its number. `repeat chance = (1 + 0.15 × kills) / (6 + 0.15 × kills)`, capped at 40 kills.
- **Shop:** kills pay money. Spend it on weapon, health and armor upgrades, healing, armor repair, faster rolls, Loaded Dice (the Lucky Number comes up more often) or a stored jackpot.
- **Endless run:** enemies get stronger and spawn faster the longer you survive. The run ends when you die, and your high score is saved.

## How it was made

This game is built with **Claude Code using Claude Fable 5.2**, on **Unity 6.6**. It is an **AI-assisted** project: the design, the direction and the playtesting are by Aman Singh, and the code and scene setup were written with the AI assistant, following the code style of his earlier Kitchen Chaos project.

- Engine: Unity 6.6 (`6000.6.3f1`), 2D URP, New Input System, uGUI + TextMeshPro.
- Art: the player character and casino props are built in the Editor from Unity's built-in Circle and Square sprites. The enemies use third-party animated sprite packs, see the credits below.
- Font: Liberation Sans, from Unity's TextMeshPro Essential Resources.
- Sound and music: see the credits below.

## Credits

| Asset | Author | Source | Licence |
|---|---|---|---|
| Casino Audio, Interface Sounds, Impact Sounds | Kenney Vleugels | kenney.nl | CC0 |
| "Game Bonus 02" (jackpot sound) | Universfield | pixabay.com | Pixabay Content License |
| "Las Vegas Casino Music" (background music) | MFCC | pixabay.com | Pixabay Content License |
| "Bringer Of Death" (Brute enemy) | Clembod | clembod.itch.io | Free for personal and commercial use, no redistribution |
| "2D Animated Skeletons" (Runner enemy) | BluBlu Games | Unity Asset Store | Unity Asset Store EULA |
| Swordsman character (Grunt enemy) | Black Hammer | Unity Asset Store | Unity Asset Store EULA |
| Shooting Sound pack (shoot sounds) | B.G.M | Unity Asset Store | Unity Asset Store EULA |
| Liberation Sans font | Red Hat | Unity TextMeshPro Essential Resources | SIL Open Font License |

## Project layout

- `Assets/Scenes/`: `MainMenuScene`, `LoadingScene`, `GameScene`.
- `Assets/Scripts/`: game logic, grouped into `Player/`, `Dice/`, `Enemies/`, `Shop/`, `UI/`, `ScriptableObjects/`.
- `Assets/ScriptableObject/`: enemy, shop item and audio data assets.
- `docs/GDD.md`: the game design. `docs/PROGRESS.md`: the development log.
