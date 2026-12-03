# Progress log

Claude: read this first each session and update it at the end. Keep it short.

## Status

* Current milestone: **M6 done** (jam build and itch.io page made). Now preparing a CrazyGames Basic launch (see "CrazyGames prep" below).
* Unity version: `6000.6.3f1` (Unity 6.6). 2D URP 17.6.0, Input System 1.20.0, uGUI 2.6.0 (TMP included). Web Build Support installed.
* Jam deadline: **plan against Nov 12** (Aman's choice). The jam page says submissions close Sat Nov 14, 12:00 UTC (17:30 IST), no late submissions.
* Jam rules (from the jam page): generative AI allowed if disclosed on the submission page; credit list for all assets; WebGL build required for prizes; team of 1–5; theme counts double in judging.

## Decisions made

* **Endless run** (after the M4 playtest): no timer to dawn and no win state, the run ends on death. Difficulty = time survived / `difficultyTimerMAX` (300 s) and keeps growing.
* **Jackpot charge:** kills since the last jackpot (max 40) add `0.15` weight each to the number on the die. HUD shows `JACKPOT CHANCE x%`. Aman asked for "a mathematical equation" and left the design to Claude, so the exact rule is Claude's choice and open to change.
* Exactly 3 jackpot rewards: full health, critical / heavy damage hit, debuff enemy.
* The Lucky Number mechanic stays, with a weighted die and the Loaded Dice shop upgrade.
* The `reference/` folder stays as a maths reference.
* **Solo project** (Aman only).
* **Controls:** WASD / arrows move, mouse aims, **E rolls the die**, **hold Left Mouse / Space to shoot**, B opens the shop (M5), Esc / P pauses (M4).
* **Roll and attack are separate:** the roll has a 2 s cooldown shown as a countdown and bar. Shots use the number on the die (0.25 s shot cooldown). No shots before the first roll.
* **Lucky Number bonus** while it is the number on the die: damage ×2 if the doubled damage is 60 or less, otherwise rate of fire ×1.5 with normal damage (fields on `Player`). Exactly 60 counts as "double". It **changes to a different number every 60 s** (HUD shows the countdown).
* **Shop access:** a key (B) pauses the game and opens the shop. Items: weapon upgrade, health upgrade, heal, armor repair, armor upgrade, jackpot (used with X). Faster rolls and Loaded Dice were added afterwards at Aman's request. Jackpot starts at $300.
* **Art direction:** placeholder shapes (Circle, Square) until M6.
* **Scene wiring:** Claude creates and wires scene objects and prefabs through the live Editor (`unity` CLI), then lists what was wired. No hand-edited YAML.
* Fixed camera (orthographic size 6) over a walled 20 × 11 arena. No Cinemachine.
* Player and enemies move with a Rigidbody2D (`linearVelocity` in `FixedUpdate`), so they collide with walls and each other.
* Health and armor use one `Player.OnHealthChanged` event carrying both normalized values and a `PlayerHealthUI` with two fill bars, instead of `IHasProgress` (one interface cannot carry two bars).
* `Loader` loads scenes directly for now. The `LoadingScene` step comes in M4.

## Done

* **M0** (`M0: project setup and GameInput`): `GameScene`, folders, `PlayerInputAction` input asset with generated C# class, `GameInput` singleton.
* **M1** (two commits): `DiceManager` (Lucky Number, weighted roll, cooldown, 3-in-a-row jackpot event), `Player`, `PlayerVisual`, `DiceProjectile`, `DiceReelsUI`, `RollCooldownUI`.
* **M1 playtest round 2 + M2** (`M2: enemies, health and armor, game over and restart`):
  * Roll on E, hold to shoot (`GameInput.IsAttackPressed()`), Lucky Number changes every 60 s (`OnLuckyNumberChanged`, `LuckyNumberUI`).
  * `LuckyDiceGameManager` (CountdownToStart → GamePlaying → GameOver), `Loader`.
  * `EnemySO` + three assets (Grunt, Runner, Brute), `Enemy`, `EnemyVisual` (white flash when hit), `EnemySpawner` (8 spawn points, every 1.5 s).
  * Projectiles hit enemies through a trigger collider. Player has health 100 and armor 50, armor absorbs damage first.
  * `PlayerHealthUI`, `GameStartCountdownUI`, `GameOverUI` with a Restart button.
  * Checked in Play mode: countdown blocks rolls and spawns; enemies chase; a 7-damage shot takes exactly 7 health; armor-first maths (100/50 → 100/20 → 80/0); death shows the game over screen and freezes enemies; Restart resets health, enemies and the die; the Lucky Number changes and the HUD follows; Console clean.

* **M2 playtest changes** (`M2: lucky number rapid fire rule, more enemy health`): Lucky Number bonus rule above, HUD shows `RAPID FIRE` under the damage. Enemy health raised: Grunt 30 → 50, Runner 14 → 24, Brute 140 → 220. Checked all 24 roll / lucky / upgrade cases in Play mode.

* **M3** (`M3: jackpot with three rewards`): `LuckyDiceGameManager` gets a `Jackpot` state that sets `Time.timeScale = 0`. `JackpotManager` applies the chosen reward and raises `OnRewardChosen`, which resumes the game. `JackpotUI` (three buttons), `JackpotStatusUI` (time left on critical and debuff). `Player.HealFull()`. Enemies move at 35% speed, cannot attack and turn grey while debuffed.
  * Checked in Play mode: three identical rolls open the jackpot screen and freeze time; rolling is blocked while it is open; full regeneration 60/0 → 100/50; critical (was ×3, now a flat 400 per shot) for 8 s; debuff slows enemies to 35% and they deal no damage for 6 s, then attacks resume; Console clean.

* **M4** (`M4: timer to dawn, scaling, score, menu, pause`):
  * `LuckyDiceGameManager`: run timer (`gamePlayingTimerMAX`, 300 s), dawn = run won, pause (Esc / P) with `OnGamePaused` / `OnGameUnpaused`. `IsGamePlaying()` is false while paused.
  * Difficulty is `GetGamePlayingTimerNormalized()` (0 at start, 1 at dawn). Enemies read it when they spawn and scale health, speed and damage by the growth values in their `EnemySO` (2.2 / 0.35 / 0.8). Spawn interval goes from 1.5 s to 0.4 s.
  * `ScoreManager` (score per kill from `EnemySO.scoreValue`, high score in PlayerPrefs), static `Enemy.OnAnyEnemyKilled` + `ResetStaticDataManager`.
  * `MainMenuScene` (`MainMenuUI`), `LoadingScene` (`LoaderCallback`), `Loader` now goes through the loading scene. Build settings order: MainMenuScene, LoadingScene, GameScene.
  * `GamePlayingClockUI`, `ScoreUI`, `GamePauseUI`; `GameOverUI` shows won / lost title, score, high score, Restart and Main Menu.
  * Checked in Play mode starting from the menu: Play loads the game; grunt health 50 / 105 / 160 at start / half / dawn; 2 kills = +20 score; pause and resume; timer end shows "DAWN! YOU SURVIVED" and saves the high score; Main Menu returns with the high score shown; Console clean.

* **M4 playtest changes** (`M4: endless run, jackpot charge`): timer counts up (`TIME m:ss`), `IsRunWon` and the dawn screen removed, `GetDifficulty()` replaces the normalized timer, `spawnTimerFastestMAX`. `DiceManager` jackpot charge with `GetRepeatChanceNormalized()` / `GetJackpotChanceNormalized()`, new `JackpotChanceUI`. Checked: at 600 s the game is still playing and a grunt has 270 health; measured repeat rate matches the equation at charge 0 / 10 / 20 / 40; a kill adds 1 charge; a jackpot resets it.

* **M5** (`M5: shop, money and buyable jackpot`): `ShopItemSO` + 6 assets, `ShopManager` (money from `Enemy.OnAnyEnemyKilled`, price per purchase, `BuyShopItem`), `Shop` state in `LuckyDiceGameManager` (`ToggleShop`, `IsShopOpen`), `ShopUI` + `ShopItemSingleUI` (template copied per item), `MoneyUI`. `Player` gets `AddBaseDamageUpgrade`, `IncreaseHealthMax`, `IncreaseArmorMax`, `HealHealth`, `RepairArmor`. `Jackpot` input action on X, `JackpotManager` holds jackpot tokens and calls `DiceManager.TriggerBoughtJackpot()`.
  * Checked in Play mode: kills pay money; buying is refused with the shop closed; B opens the shop and freezes time; all six items apply their effect and raise their price; heal / repair are blocked when full; X is ignored in the shop and with no tokens, and opens the jackpot screen otherwise without touching the jackpot charge; Console clean.

* **M5 follow-up** (`M5: faster rolls, loaded dice, jackpot price 300`): two more `ItemType` values and assets, `DiceManager.UpgradeRollCooldown()` / `IsRollCooldownFastest()` / `AddLoadedDiceLevel()`, shop grid now 4 columns. Checked: cooldown 2.0 → 1.82 → 1.656 … floor 0.6 after 13 purchases and then not buyable; Lucky Number rate 16.7 / 26.5 / 34.2 / 40.5% at Loaded Dice level 0–3 matches the equation; jackpot costs $300 then $330.

* **M6 part 1** (`M6: pachinko visuals, player character, sound manager, README`):
  * Arena: magenta frame, 88 pachinko pins, 60 chasing lamps (`ArenaLightsVisual`, faster during a jackpot). Enemies and shots look like pachinko balls (rim + shine). Gold frame behind the reels, newest reel pops in (`DiceReelsUI`), pulsing jackpot and menu titles (`PulseVisual`).
  * Player: an **original** chibi character built from Circle / Square sprites (Aman's reference image was manga artwork and cannot be used). `PlayerVisual` mirrors the body toward the aim, turns the baton arm, and swings the legs with a small hop while `Player.IsWalking()`.
  * `SoundManager` + `AudioClipRefSO` asset wired to dice roll, lucky roll, jackpot, shoot, enemy killed, shop purchase and game over. **No clips assigned yet**, so the game is silent.
  * `README.md` with controls, mechanics and the AI-assisted line.
  * Checked in Play mode: character faces and aims correctly, lamps animate, a roll with no clips assigned raises no errors, Console clean. The `craft-game-floors` skill was not loaded, to keep usage down.

* **M6 sound** (`M6: sound effects and music`): 26 effect clips and 1 music track copied from Aman's downloads into `Assets/_Assets/Sounds/` and assigned on the `AudioClipRefSO` asset. `MusicManager` object (looping AudioSource, volume 0.2) in `MainMenuScene` and `GameScene`. Credits table in the README. Checked: music playing, effects source playing after a roll and after a kill, Console clean. Nobody has listened to the mix yet.
  * **Left out on purpose:** freesound 541655 "jackpot alarm" (Timbre) and 118240 "slot maching major 9" (pierrecartoons1979) are **Attribution NonCommercial**. Not used, because the jam has prizes and the game is a portfolio piece.

* **M6 sound rework** (`M6: quieter sound effects, no shot sound`): Aman found every effect annoying and only liked the music. Shot sound removed (empty array), kill sound swapped from glass to `impactSoft_medium` at 0.4, the long freesound dice recording dropped from the roll sounds, all effects at volume 0.5. Aman set the music to 0.15 himself. Not heard by Claude, so this is a guess at the cause.

* **M6 polish pass** (`M6: casino floor, props, prefab structure`), using the `craft-game-floors` skill (references read: art-direction, visual-scorecard):
  * Art bible added to the GDD. Floor is now a diamond carpet with gold trim, the yellow dots are gone. Six casino prop prefabs in `Assets/Prefab/Decor/` (poker chips, playing cards, dice, gold coins, slot machine, roulette wheel) placed at random every run by `ArenaDecorSpawner` (16 props, no colliders).
  * Player: cyan floor marker, lighter jacket with gold hem and collar, idle breathing in `PlayerVisual`.
  * Camera pulled back (size 6.9, y 0.85) and the dice HUD scaled to 0.72, so the HUD sits in a strip above the arena.
  * **Structure (Aman's request):** scene roots are now `Managers`, `Player`, `Arena`, `EnemySpawner` prefab instances plus `Canvas` with 11 UI prefabs in `Assets/Prefab/UI/`. Every script sits on its own empty object with visuals as children: `GamePlayingClockUI`, `ScoreUI`, `MoneyUI`, `JackpotChanceUI` got a parent object, `DiceProjectile` got a `DiceProjectileVisual` child.
  * Checked in Play mode after the restructure: all singletons present, roll / kill / score / money / shop / pause work, 16 props spawned, Console clean.
  * Not done: Asset Store enemies (Aman has to pick and import a pack, Claude cannot download from the store). The skill's 2D look floor does not exist yet, so lighting depth was not graded.

* **M6 animated enemies** (`M6: animated enemies from asset packs`). Aman imported three packs and chose the mapping:
  * Grunt = swordsman (`Assets/Low_Swordman`), Runner = skeleton (`Assets/BluBlu Games/2D Animated Skeletons`), Brute = Bringer Of Death (`Assets/Bringer Of Death`, by Clembod).
  * Each enemy prefab: logic, Rigidbody2D and collider on the root (root scale is now 1, the collider radius carries the size), art under `EnemyVisual`, which also holds `EnemyAnimator` and a Sorting Group.
  * New `EnemyAnimator` drives an Animator with an `IsWalking` bool and an `Attack` trigger. `Enemy` got `OnAttacked` and `IsWalking()`. One controller per enemy in `Assets/Animation/Enemies/` (Idle, Walk, Attack) built from the packs' clips.
  * `EnemyVisual` now tints an array of sprites, flashes red on a hit (white does nothing on real art) and mirrors the art to face the player.
  * The skeleton's bones were recoloured from the pack's dark grey to ivory so it reads on the dark carpet.
  * Checked in Play mode: all three walk, face the player, play the attack clip when they hit, Console clean.
  * **Not committed:** the three pack folders and `Assets/ShootingSound` (plus Aman's own shoot-sound wiring in `AudioClipRefSO`). Asset Store packs and Bringer Of Death may not be redistributed, so they should not go into a public repo. Aman decides.
  * Not done: death and hurt clips are unused (enemies are destroyed the moment they die).

* **M6 dice HUD and green carpet** (`M6: dice faces with roll animation, green carpet`), all requested by Aman:
  * Carpet changed from dark purple to green felt (colours in the GDD art bible), so the purple Brute is visible.
  * New `DiceFaceUI`: a die built from UI Images with the number as text on its face (Aman asked for numerals after trying pips). `RollToDiceNumber()` tumbles it (random faces, two spins, a hop) for 0.45 s on unscaled time, then shows the number.
  * `DiceReelsUI` uses three `DiceFaceUI` instead of text. The newest die tumbles on every roll, older rolls slide left, a Lucky Number roll is a gold die, empty reels are blank grey dice.
  * `LuckyNumberUI` shows a gold die that tumbles at the start of the run and on every Lucky Number change (every 60 s).
  * Checked in Play mode: the dice show the rolled numbers, Console clean. The 60 s lucky change itself was not waited for (same code path as the start-of-run roll).
  * Aman decided the asset pack folders stay out of git (nobody else clones the repo).

* **M6 narrative** (`M6: story text and narration strip`). Aman's premise is in the GDD ("Story").
  * New `NarrationUI` (prefab `Assets/Prefab/UI/NarrationUI.prefab`, on the GameScene Canvas): a strip at the bottom centre that shows one line for 4 s at the run start, on `OnLuckyNumberChanged` and on `OnRewardChosen`. Lines are string fields in the Inspector.
  * Main menu tagline now starts with the premise. Game-over panel has a story line under the title.
  * Checked in Play mode: intro, Lucky Number and jackpot lines appear, game-over line shows, Console clean. The main menu text was not looked at in Play mode.
  * `M6: shoot sounds` committed Aman's shoot-sound wiring and `Assets/ShootingSound` (source of the clips still to be credited).

* **Submission prep** (`M6: ignore asset packs, itch.io page text`):
  * The three enemy pack folders are in `.gitignore` (Aman's decision). A fresh clone shows the enemies without art.
  * `docs/ITCH_PAGE.md` holds the itch.io page text: pitch, controls, the **Generative AI disclosure the jam rules require** (missing it disqualifies the entry from prizes) and the credits. Two TODOs in the credits: the swordsman pack's author and the source of the shoot sounds.
  * Jam judging: Theme counts double (10 of 25 points), then Design Implementation, Art & Audio Coherence, Concept & Cohesion (5 each).

* **M6 intro cutscene** (`M6: intro cutscene`), requested by Aman:
  * `IntroCutsceneManager` (singleton in `MainMenuScene`): steps on a timer, each step switches on one more object of `IntroCutsceneStage`, raises `OnStepChanged`, loads `GameScene` at the end or on skip. `IntroCutsceneUI` shows the caption for the step and the SKIP button. `MainMenuUI`'s Play button now starts the cutscene.
  * Helpers: `CutsceneWalkVisual` (moves an actor and sets the `IsWalking` animator bool), `CutsceneShakeVisual` (camera shake).
  * The stage reuses the Arena floor, the slot machine prop, the player art and the enemy art with game logic and physics removed. Captions are Inspector text on `Canvas/IntroCutsceneUI`.
  * Checked in Play mode: Play starts it, steps 0 to 3 seen in captures, `GameScene` loads after 30 s, Console clean. The golden die step and the SKIP button were not seen or clicked.

* **M6 cutscene rework** (`M6: rework intro cutscene`), after Aman's feedback (empty casino, dull glow, static machine, die did not pop out, hero looked T-posed):
  * Scripts moved to `Assets/Scripts/Cutscene/`. `IntroCutsceneManager` now has one duration per step (`stepTimerMAXArray`: 6, 6.5, 3.5, 7.5, 7 s).
  * New small visuals: `CutsceneHeroVisual` (state per step: playing, startled, looking around, holding the die), `CutsceneReelVisual` (spinning number reels that stop on a timer), `CutsceneBlinkVisual` (chasing bulbs, alarm flash), `CutsceneSpinVisual` (sunburst), `CutscenePopVisual` (die arcs out of the tray), `CutsceneCameraVisual` (zoom per step). `CutsceneWalkVisual` got a start delay, animator speed and repeating attacks.
  * Stage: back wall with lamps, five more machines, roulette tables and props, 2D point lights for the glow, 12 monsters.
  * Checked in Play mode with captures of steps 1, 2, 4 and 5, the SKIP button, and the load into `GameScene`. Console clean at runtime.

* **WebGL build** (`M6: WebGL build settings`), settings approved by Aman:
  * Web canvas 1280 x 720 and company name `Aman Singh`. Both live in the active build profile `Assets/Settings/Build Profiles/Web.asset`, which overrides `ProjectSettings` for the Web target (`ProjectSettings.asset` itself still has the old values).
  * Build succeeded in 12.5 min: `Build/WebGL` (14 MB, Brotli) and `Build/LuckyDice-WebGL.zip`, both ignored by git. The two URP assets in `Assets/Settings` were rewritten by Unity during the build.
  * The build report has one error message, "More than one global light on layer Default", logged while Unity processed the scenes. At runtime only one scene is loaded at a time, and Play mode shows no such error.
  * Not tested in a browser.

* **CrazyGames prep** (`M6: straight-to-game Play, free first roll, controls hint, CrazyGames web template`, Dec 3), approved by Aman:
  * CrazyGames findings:
    * A **Basic launch** (no SDK, no ads) is possible.
    * **Monetization needs Full Launch.** CrazyGames picks games for it after the Basic launch, and the game then needs their SDK (gameplayStart/stop), SDK-only ads (pause and mute while one plays), their mute setting, and to land in gameplay within one click.
    * Their checklist also asks for gameplay within 20 s, a clear first minute, desktop-only marking, and an outside tester.
  * Play now loads `GameScene` directly. The cutscene moved to a new `WATCH INTRO` button (top right of the main menu). Menu controls text now says "E re-roll" and "B shop".
  * `DiceManager` rolls once when the countdown ends (`OnStateChanged`, guarded by `!HasDiceNumber()`), so the first click shoots.
  * `NarrationUI` shows `controlsHintLine` for 8 s at the same moment.
  * New web template `Assets/WebGLTemplates/LuckyDice`: game fills the frame at 16:9 with black bars, gold loading bar, no Unity footer or fullscreen button (CrazyGames forbids custom fullscreen buttons). Selected in the Web build profile.
  * Checked in Play mode:
    * Play → `GameScene`, die rolled and hint shown after the countdown.
    * Shop open/close does not roll again.
    * WATCH INTRO → SKIP → `GameScene`.
    * Console clean.
    * Real mouse firing not simulated.
  * Rebuilt and tested in headless Chrome:
    * Build: 14.6 MB in 5 files, zipped as `Build/LuckyDice-WebGL-CrazyGames.zip`. The old jam zip is kept.
    * Loads in about 5 s from a local server (`node tools/serve-webgl.js Build/WebGL 8080`, which sends the Brotli headers). Headless Chrome uses software rendering and nobody listened to the audio, so a real-browser check is still Aman's. No footer or fullscreen button.
    * Letterboxed correctly at 1280×720, 1000×700 and 1600×700.
    * Play → game. The first roll and the hint appear, holding the mouse shoots, D moves.
    * Harmless log lines: URP's default volume profile Bloom shader is stripped (no camera uses post-processing), a 404 for the missing favicon, and "sound not loaded yet" notes.
    * The build still logs the two "More than one global light" messages.

## Next step

* Rebuild for the web, test it in the CrazyGames Developer Portal QA tool, mark it desktop only, have a friend play a full run, then submit as a Basic launch.
* SDK, ads and mute only if CrazyGames picks it for Full Launch.

## Open questions for Aman

* Enemy balance is a first pass: an idle player dies in roughly 10 s. Enemy stats are in `Assets/ScriptableObject/EnemySO/`, spawn rate on `EnemySpawner`.
* Do not replace the itch.io jam build with the CrazyGames build while jam judging runs, unless the jam rules allow updates.
* The endless difficulty curve is untested by a human. Speed of the ramp is `Difficulty Timer MAX` on LuckyDiceGameManager.
* The reward descriptions on the jackpot buttons ("x3 for 8 seconds", "6 seconds") are typed text. If the values on `JackpotManager` are tuned, edit the button texts too.

## Ideas (not approved, do not build)

* Enemies with a "weak number" that takes bonus damage when you roll it.
* A boss when dawn arrives.
* Enemy health bars and floating damage numbers (M6 polish).
* When the Lucky Number changes to the number already on the die, recolour that reel gold.
