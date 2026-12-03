# Lucky Dice — Game Design (from Aman's notes)

Jam: **Unity Game Jam 2026**. Theme: **Lucky Number**. Platform: PC and WebGL (itch.io). 2D top-down, single player.

## Inspiration

Hakari's Domain (the pachinko machine in JJK) and the dice magic from Black Clover (David Swallow). Aman's reference images are for mood: slot-machine and pachinko visuals, a jackpot that feels like an event.

## Story (Aman's premise)

The main character loves gambling and is at the casino playing a pachinko machine when a monster outbreak hits and the monsters attack the casino. He fights them off with the dice.

**Decided (for the CrazyGames checklist, Dec 3): Play goes straight into the game.** The 30 s intro cutscene plays from the **WATCH INTRO** button on the main menu, with a SKIP button. It plays on the `MainMenuScene` itself and then loads the `GameScene`, so Restart never replays it. Five steps:

1. The hero taps away at his pachinko machine on a busy casino floor (close shot, reels spinning).
2. Two reels lock on 7 and the machine goes hot: sunburst, halo, gold light.
3. The building shakes and a red alarm starts flashing. The hero jumps.
4. The camera pulls back as monsters come in from both sides and attack. The hero looks left and right.
5. The third reel lands on 7 and the machine throws out a golden die, which arcs to the hero's raised hand.

Inside the run the story is told only in short text, never by stopping the action: one line on the main menu, a narration strip in the game (run start, Lucky Number change, jackpot reward) and one line on the game-over screen. The lines are Inspector fields on `NarrationUI`.

## Art bible (written in the M6 polish pass)

1. **Style:** flat-shape neon casino floor at night. Chunky flat shapes with a dark edge, no gradients, no textures.
2. **Palette:** carpet felt green `#14694E` with diamonds `#1A7A5C` / `#0F5A43` (changed from dark purple so the purple Brute stays visible) · frame wine `#7A1F4F` · felt green `#0F5A43` (props) · ivory `#F5EFD6` (cards, dice, text) · red `#E5484D` (danger, enemies) · cyan `#4DD9FF` (the player, info) · ink `#0E0A14` (edges, background) · **accent gold `#FFD633`** (Lucky Number, jackpot, money).
3. **Mood:** gold lamps chase around the frame over a green felt carpet. Floor props are dimmed to 62% so they never compete with enemies.

## Core mechanic: the dice attack

* **Decided (after the M1 playtest): rolling and shooting are separate buttons.** **E rolls the die.** The number stays on the die as the damage multiplier until the next roll. **Hold Left Click / Space to shoot** using that number. **The first roll is free:** the die rolls itself when the start countdown ends, so the first click already shoots (decided for the CrazyGames checklist, Dec 3). A controls hint shows for 8 s at the same moment.
* Damage formula (from the notes):

  `damage = (baseDamage + 2 × baseDamageUpgrades) × diceNumber`

  Example: base 10 and a roll of 6 → `10 × 6 = 60`.
* The dice roll has a **cooldown** (2 s to start), shown on the HUD as a countdown and a bar. Shots have their own short cooldown (0.25 s).
* Re-rolling is the gamble: keep a decent number, or roll again to chase a 6, the Lucky Number or a jackpot.

## Jackpot

If the **same number comes up 3 times in a row**, a jackpot stage triggers and the player picks one reward:

| Reward | Effect |
|---|---|
| **Full regeneration** | Health and armor are fully healed. |
| **Critical hit** | Every shot deals a flat 400 damage for 8 s, whatever is on the die (decided, replaces the earlier ×3). |
| **Debuff enemies** | A short-duration debuff on enemies. Enemy attacks are neglected (ignored) while it lasts. |

**Decided: exactly 3 rewards** (full health, critical / heavy damage hit, debuff enemy). Enemy attacks being neglected is part of the debuff, not a fourth reward.

## Jackpot chance (decided: driven by an equation, not only luck)

* **Jackpot charge** = enemies killed since the last jackpot (capped at 40). A jackpot spends it back to 0.
* The charge adds weight to the number that is already on the die:

  `repeat weight = 1 + jackpotCharge x 0.15`

  `repeat chance = repeat weight / sum of all six face weights`

  With no Loaded Dice upgrade that is `(1 + 0.15c) / (6 + 0.15c)`: 16.7% at 0 kills, 33.3% at 10, 44.4% at 20, 58.3% at 40.
* A jackpot needs 3 identical rolls, so `jackpot chance = repeat chance ^ (rolls still needed)`. The HUD shows it as `JACKPOT CHANCE x%`.
* All values are Inspector fields on `DiceManager`.

## Lucky Number (decided: included)

The theme hook. Each run starts with a random **Lucky Number** (1 to 6), shown on the HUD next to the dice reels.

* **Decided: the Lucky Number changes every 60 s** to a different number (Inspector field on `DiceManager`). The HUD shows a countdown to the next change.

* **Decided: the Lucky Number bonus has two forms** (all three numbers are Inspector fields on `Player`). While the number on the die is the Lucky Number:
  * if the doubled damage is **60 or less**, shots deal `× 2`. Example: Lucky Number 3 → `10 × 3 × 2 = 60`.
  * if the doubled damage would be **more than 60**, damage is not doubled and the **rate of fire is `× 1.5`** instead. Example: Lucky Number 5 → 50 damage at 6 shots per second instead of 4.
* The die is **weighted**: every face has weight 1, and the Lucky Number has `1 + loadedDiceLevel × 0.8`.
* The shop's **Loaded Dice** upgrade raises that level, so the Lucky Number comes up more often. That also makes three-in-a-row jackpots more likely.
* Rolling the Lucky Number gets a distinct highlight (colour, sound, bigger number popup) so the theme is obvious to a judge watching.

## Game loop

* **Decided (after the M4 playtest): the run is endless.** There is no timer to dawn and no win state. The run only ends when the player dies, and the goal is the high score.
* The HUD clock shows the time survived.
* Difficulty is `time survived / difficultyTimerMAX` (300 s, Inspector field on the game manager). It starts at 0 and keeps growing, so enemies spawn stronger and faster the longer the run lasts.

## Shop (decided by Aman for M5)

* **Money** drops from kills: Grunt $3, Runner $2, Brute $12 (`EnemySO.moneyValue`). It resets every run.
* **B opens the shop** and freezes the game. B or the Close button closes it.
* Items are `ShopItemSO` assets. Each purchase raises that item's next price by `costIncreasePerPurchase`.

| Item | Effect | First price | Price increase |
|---|---|---|---|
| Weapon upgrade | +2 base damage (`baseDamageUpgrades` in the formula) | $20 | +$15 |
| Health upgrade | +25 maximum health | $25 | +$15 |
| Heal | Health back to full. Cannot be bought at full health | $15 | +$5 |
| Armor repair | Armor back to full. Cannot be bought at full armor | $12 | +$4 |
| Armor upgrade | +25 maximum armor | $25 | +$15 |
| Jackpot | Holds one jackpot. **Press X during play** to open the reward screen | $300 | +$30 |
| Faster rolls | Roll cooldown -9% per purchase, down to a floor of 0.6 s (13 purchases from 2 s) | $20 | +$12 |
| Loaded Dice | +1 Loaded Dice level, so the Lucky Number weighs `1 + level x 0.8` | $30 | +$20 |


## Decisions made

* The run is endless and ends on death (the earlier 2–5 minute timer to dawn was dropped after the M4 playtest).
* Exactly 3 jackpot rewards: full health, critical / heavy damage hit, debuff enemy.
* The Lucky Number mechanic is included.

## Open decisions (ask Aman before building)

1. **Shop access:** a key that pauses the game, or a shop screen between waves?
2. **Art direction:** placeholder shapes until M6, or a quick pachinko look from the start?
3. **Jam deadline and rules:** AI-assisted work, asset licences, and the submission format.

## Starting values (from a first-pass prototype, untested, tune in play)

Put these in the Inspector or in SOs, not in code:
player HP 100 and armor 50; d6; base damage 10; shop damage upgrade +2; roll cooldown 2 s (−9% per cooldown upgrade, minimum 0.6 s); shot cooldown 0.25 s;
critical: every shot deals 400 for 8 s; debuff 6 s at 35% enemy speed; three enemy types (grunt, runner, brute) with health and speed growing as the run progresses.

## Suggested architecture (Kitchen Chaos pattern)

| Script | Role | Key events / methods |
|---|---|---|
| `LuckyDiceGameManager` | Game state machine: `WaitingToStart → CountdownToStart → GamePlaying → Jackpot → GameOver` (shop pause too) | `OnStateChanged`, `OnGamePaused`, `IsGamePlaying()`, `GetGamePlayingTimerNormalized()` |
| `GameInput` | Wraps `PlayerInputAction` | `OnRollAction` (E), `OnShopAction` (B), `OnJackpotAction` (X), `OnPauseAction` (Esc / P), `IsAttackPressed()`, `GetMovementVectorNormalized()` |
| `Player` | Movement, aim, health and armor | `OnHealthChanged`, `OnDied` (health bar uses `IHasProgress`) |
| `DiceManager` | Weighted roll, Lucky Number, last rolls, jackpot detection, cooldown | `OnDiceRolled`, `OnJackpotTriggered`, `GetLuckyNumber()` |
| `JackpotManager` | Pauses the game, applies the chosen reward | `OnRewardChosen`, `IsCriticalActive()` |
| `EnemySpawner`, `Enemy`, `EnemySO` | Waves, enemy stats and chasing | `OnAnyEnemyKilled` (static, reset via `ResetStaticDataManager`) |
| `ShopManager`, `ShopItemSO` | Currency, purchases, upgrade levels | `OnShopItemBought` |
| `SoundManager`, `AudioClipRefSO` | All sound effects | |
| UI: `DiceReelsUI`, `JackpotUI`, `ShopUI`, `GamePlayingClockUI`, `GameOverUI`, `ProgressBarUI` | Show and hide, subscribe to events | |

## Milestones (one commit each)

| # | Milestone | Done when |
|---|---|---|
| **M0** | Project check: Unity version, packages, `GameScene`, Input Actions, `.gitignore` | Empty scene runs, `GameInput` raises a test event |
| **M1** | Player moves and aims. Attack rolls a weighted die and fires a shot. Damage uses the formula. A random Lucky Number is picked and shown | Shots deal `(10 + 2·n) × roll`, the rolled number shows on screen, and rolling the Lucky Number is highlighted |
| **M2** | Enemies chase the player. Health, armor, death, game-over state | You can die and restart |
| **M3** | Jackpot: 3 in a row pauses the game, shows 3 reward choices, and each reward works | All 3 rewards are testable |
| **M4** | Endless run with a survival clock, wave scaling, score and high score (PlayerPrefs), main menu and loader, jackpot charge | A full run from menu to game over works |
| **M5** | Shop: money from kills, weapon / health / armor upgrades, heal, armor repair, buyable jackpot on X | Upgrades visibly change gameplay |
| **M6** | Polish: pachinko-style visuals, sound, jackpot juice, README (with the AI-assisted line), WebGL build, itch.io page | Submitted before the deadline |

After M1 and M3, stop and let Aman playtest before continuing.
