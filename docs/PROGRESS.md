# Progress log

Claude: read this first each session and update it at the end. Keep it short.

## Status

* Current milestone: **M1 done, waiting for Aman's playtest.** Next is M2.
* Unity version: `6000.6.3f1` (Unity 6.6). 2D URP 17.6.0, Input System 1.20.0, uGUI 2.6.0 (TMP included).
* Jam deadline: **plan against Nov 12** (Aman's choice). The jam page says submissions close Sat Nov 14, 12:00 UTC (17:30 IST), no late submissions.
* Jam rules (from the jam page): generative AI allowed if disclosed on the submission page; credit list for all assets; WebGL build required for prizes; team of 1–5; theme counts double in judging.

## Decisions made

* Run length is 2–5 minutes (Inspector field, start at 300 s). The original 20 minutes is dropped.
* Exactly 3 jackpot rewards: full health, critical / heavy damage hit, debuff enemy.
* The Lucky Number mechanic stays, with a weighted die and the Loaded Dice shop upgrade.
* The `reference/` folder stays as a maths reference.
* **Shop access:** a key (E) pauses the game and opens the shop.
* **Art direction:** placeholder shapes (Circle, Square) until M6.
* **Scene wiring:** Claude creates and wires scene objects and prefabs through the live Editor (`unity` CLI), then lists what was wired. No hand-edited YAML.
* **Solo project** (Aman only).
* **Roll and attack are separate** (after the M1 playtest): R rolls the die with a 2 s cooldown shown as a countdown and bar. Left Mouse / Space shoots using the number on the die (0.25 s shot cooldown). No shots before the first roll.
* **Lucky Number doubles damage** while it is the number on the die (`luckyNumberDamageMultiplier` on `DiceManager`).
* Fixed camera (orthographic size 6) over a walled 20 × 11 arena. No Cinemachine.
* Player moves with a Rigidbody2D (`linearVelocity` in `FixedUpdate`) so walls and, later, enemies collide with it.

## Done

* **M0** (`M0: project setup and GameInput`): `SampleScene` renamed to `GameScene`, folders, `Assets/PlayerInputAction.inputactions` (Move, Aim, Attack, Shop, Pause) with generated C# class, `GameInput` singleton.
* **M1** (`M1: player moves, aims and rolls the dice`): `DiceManager` (Lucky Number, weighted roll, cooldown, 3-in-a-row jackpot event), `Player`, `PlayerVisual`, `DiceProjectile`, `DiceReelsUI`. TMP Essentials imported. Circle and Square sprites copied to `Assets/_Assets/Sprites/`.
  * Checked in Play mode: damage is `(10 + 2n) × roll` for n = 0, 1, 3; cooldown blocks a second roll; die is uniform at Loaded Dice level 0 and the Lucky Number comes up 50% at level 5; Console has 0 errors and 0 warnings.

* **M1 playtest changes** (`M1: separate roll button, roll countdown, lucky number bonus`): `Roll` input action (R), `GameInput.OnRollAction`, `DiceManager` now owns the roll input and the current number, `Player` shot cooldown, new `RollCooldownUI`. Checked in Play mode: roll and shot cooldowns block, damage is `10 × roll` and `10 × lucky × 2`, Console clean.

## Next step

* Aman confirms the new roll feel (2 s roll cooldown, 0.25 s shot cooldown are Inspector fields).
* M2: `LuckyDiceGameManager` state machine, `Enemy` / `EnemySO` / `EnemySpawner`, projectile hits, player health and armor, game over and restart.

## Open questions for Aman

* Should holding the attack button keep shooting, instead of one click per shot?
* WebGL default canvas is 960 × 600 (16:10), which cuts off the side walls of the 16:9 arena. Change to 1280 × 720 in M6? (Needs a ProjectSettings change.)
* `companyName` is still `DefaultCompany`.

## Ideas (not approved, do not build)

* Enemies with a "weak number" that takes bonus damage when you roll it.
* A boss when dawn arrives.
* Roll-cooldown bar under the reels (`IHasProgress` + `ProgressBarUI`), built together with the health bar in M2.
