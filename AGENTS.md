# AGENTS.md — Lucky Dice (Unity Game Jam 2026)

Tool-agnostic instructions for any coding agent working in this repo. Claude Code reads `CLAUDE.md`, which imports this file.

## Project

**Lucky Dice** (working title): a 2D top-down survival game for **Unity Game Jam 2026**, theme **"Lucky Number"**.
Every attack is a dice roll. The number rolled multiplies damage, and three identical rolls in a row trigger a **jackpot**.
Inspired by Hakari's Domain (Jujutsu Kaisen) and the dice magic from Black Clover.

* Full design, formulas, open questions and milestones: `docs/GDD.md`
* Current progress and decisions: `docs/PROGRESS.md` (read first, update last)
* Owner: Aman (GitHub `not-Lucifer`). Solo jam entry. This goes into his portfolio.

## Tech stack

* **Unity 6.7** (`6000.7.1f1`, upgraded from 6.6 by Aman on Jan 1, 2027; the jam build was made on 6.6). Read the exact version from `ProjectSettings/ProjectVersion.txt` and do not upgrade it again without asking.
  Kitchen Chaos was built on an older editor (`6000.3.9f1`) with older packages (Cinemachine 2.10, Input System 1.18).
  Copy its **style**, not its APIs: use the current Unity 6.7 equivalents, and treat any Console obsolete-API warning as something to fix.
  If a camera follow is needed, use the Cinemachine version Package Manager offers for 6.7, not the 2.x API.
* 2D URP template. C#.
* **New Input System** (`com.unity.inputsystem`). Do not use `UnityEngine.Input`.
* uGUI + TextMeshPro for UI. Never `OnGUI`.
* ScriptableObjects for data. PlayerPrefs for high score and settings.
* No third-party assets without asking. Jam rules may require crediting or banning them.

## Folder layout (mirrors Kitchen Chaos)

```
Assets/
  Scenes/            MainMenuScene, GameScene, LoadingScene
  Scripts/           game logic. Subfolders: Player/ Dice/ Enemies/ Shop/ UI/ ScriptableObjects/
  Prefab/
  ScriptableObject/  the .asset files (the scripts live in Scripts/ScriptableObjects/)
  _Assets/           art and audio
  PlayerInputAction.inputactions (+ generated PlayerInputAction.cs)
docs/                GDD.md, PROGRESS.md
reference/           NOT part of the Unity project. See reference/README.md
```

## Code style (copied from Aman's Kitchen Chaos scripts)

Source of truth: https://github.com/not-Lucifer/Kitchen-Chaos (`Assets/Scripts`). When unsure, open the matching file there and imitate it.

### Layout and naming
1. **No namespaces.** One class per file, and the file name equals the class name.
2. **Allman braces, 4-space indent.** Always use braces, even for one-line `if` bodies, except for the early-return guard below.
3. `[SerializeField] private Type name;` for Inspector-wired fields (camelCase). No `_` or `m_` prefixes. Use `this.x = x` in setters.
4. **Constants** are `private const` in `UPPER_SNAKE_CASE`, e.g. `PLAYER_PREFS_SOUND_EFFECTS_VOLUME`. Animator trigger names are constants too.
5. Timer pairs: `fooTimer` plus `fooTimerMAX` (e.g. `gamePlayingTimer` / `gamePlayingTimerMAX`).
6. Classes are named by role and use these suffixes: `*Manager`, `*UI`, `*Visual`, `*Sound`, `*SO` (ScriptableObject), `I*` (interfaces).
   The game manager is prefixed with the game name: `LuckyDiceGameManager`, like `KitchenChaosGameManager`.
7. Short `//` comments explain **what a Unity concept is doing**, e.g. `//to make movement speed independent of fps`.
   Aman must be able to explain every line in an interview, so comment non-obvious "why" and skip comments that restate the code.

### Architecture patterns
8. **Singleton for global managers:** `public static X Instance { get; private set; }`, assigned in `Awake()`.
   Guard duplicates with `Debug.LogError("There is more than one X instance")`, as `Player.cs` does.
9. **Awake vs Start:** set your own state and `Instance` in `Awake()`. **Subscribe to other objects' events in `Start()`**, so their `Instance` already exists.
10. **Events, not polling or direct calls between systems.**
    * `public event EventHandler OnSomething;` or `public event EventHandler<OnSomethingEventArgs> OnSomething;`
    * The args class is nested in the publisher: `public class OnSomethingEventArgs : EventArgs { public int value; }`
    * Raise with **`OnSomething?.Invoke(this, EventArgs.Empty)`**. Always use `?.`.
    * **Handler names:** `PublisherClass_OnSomething(object sender, EventArgs e)`, e.g. `GameInput_OnPauseAction`.
    * Static "any instance" events are named `OnAnySomething`, with a `public static void ResetStaticData()` that sets them to `null`.
      A `ResetStaticDataManager` calls every `ResetStaticData()` in `Awake()`, which matters because scenes reload.
11. **Expose state through methods, not properties.** Use `IsGamePlaying()`, `GetVolume()`, `HasKitchenObject()` and `GetGamePlayingTimerNormalized()`.
    `Instance` is the only auto-property.
    Progress values are **normalized 0–1** (`...Normalized`), and `IHasProgress` carries them to a reusable `ProgressBarUI`.
12. **State machines:** `private enum State { ... }` plus `switch (state)` inside `Update()`, and an `OnStateChanged` event whenever it changes.
    Make the enum `public` only when other scripts need to read it (like `StoveCounter.State`).
13. **Guard input handlers:** `if (!LuckyDiceGameManager.Instance.IsGamePlaying()) return;`
14. **Separate logic from presentation.** Logic scripts never touch sprites, UI or audio.
    `*Visual`, `*UI` and `*Sound` scripts subscribe to the logic script's events. All sound effects go through `SoundManager` using an `AudioClipRefSO`.
15. **UI scripts** hold `[SerializeField]` refs, subscribe in `Start()`, and have private `Show()` / `Hide()` that call `gameObject.SetActive(...)`.
16. **Data in ScriptableObjects:** `[CreateAssetMenu()]`, public fields, `*SO` name. Arrays of SOs are searched with `GetXWithInput(...)` style lookup methods.
17. **Input:** the generated `PlayerInputAction` is wrapped by a `GameInput` singleton. It raises events (`OnInteractAction`, `OnPauseAction`) and exposes `GetMovementVectorNormalized()`. Nothing else reads the input asset.
18. **Pause** is `Time.timeScale = 0f` plus `OnGamePaused` / `OnGameUnpaused` events.
19. **Scenes** load through a static `Loader` class with a `Scene` enum: `MainMenuScene`, `GameScene`, `LoadingScene`.
20. **Settings and high score** use PlayerPrefs with a const key, followed by `PlayerPrefs.Save()`.
21. Dependencies: scene-local objects are wired with `[SerializeField]` references. Global managers are reached through `Instance`.
    Do not build the scene in code (the first-pass prototype in `reference/` did, and Aman does not want that).

### Style reference (this is how a new manager should look)

```csharp
using System;
using UnityEngine;

public class DiceManager : MonoBehaviour
{
    public static DiceManager Instance { get; private set; }

    public event EventHandler<OnDiceRolledEventArgs> OnDiceRolled;
    public class OnDiceRolledEventArgs : EventArgs
    {
        public int diceNumber;
    }
    public event EventHandler OnJackpotTriggered;

    private const int DICE_SIDES = 6;
    private const int JACKPOT_STREAK = 3;

    private int lastDiceNumber;
    private int sameNumberStreak;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one DiceManager instance");
        }
        Instance = this;
    }

    public int RollDice()
    {
        int diceNumber = UnityEngine.Random.Range(1, DICE_SIDES + 1); //UnityEngine.Random because "using System" also has a Random

        if (diceNumber == lastDiceNumber)
        {
            sameNumberStreak++;
        }
        else
        {
            lastDiceNumber = diceNumber;
            sameNumberStreak = 1;
        }

        OnDiceRolled?.Invoke(this, new OnDiceRolledEventArgs
        {
            diceNumber = diceNumber
        });

        if (sameNumberStreak >= JACKPOT_STREAK)
        {
            lastDiceNumber = 0;
            sameNumberStreak = 0;
            OnJackpotTriggered?.Invoke(this, EventArgs.Empty);
        }

        return diceNumber;
    }
}
```

### Things in Kitchen Chaos that are quirks, not style (do NOT copy)
* Typos in identifiers (`GetMovementVectorNoramalized`, `OnrecipeSuccess`, `..._OnStateChnaged`). Spell names correctly.
* Unused `using` lines left by the IDE (`Unity.VisualScripting`, `using static ...`). Keep `using` lists minimal.
* Bare `.Invoke(...)` without `?.` (it throws if nobody subscribed). Use `?.Invoke`.
* `Random.Range(0, array.Length - 1)` on an array. That never picks the last element, so use `Random.Range(0, array.Length)`.
* Empty `OnselectedCounterChangedEventArg`-style leftover files. Delete unused scripts.

## Commands

Unity Editor must be able to open the project. Prefer the Unity CLI (`unity` command, if installed) to compile and run. Otherwise ask Aman to press Play.

* Compile check: open the project and read the Editor Console. Zero errors before every commit.
* Play-test: `GameScene`, with the Game view set to 16:9.
* WebGL build (jam submission): File → Build Profiles → Web → Build. Zip the output folder for itch.io.

## Rules

* **Plan, then build in small milestones** (see `docs/GDD.md`). Commit after each working milestone: `git add -A && git commit -m "M2: jackpot flow"`.
* Never commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `obj/` or `Build/`. Use the standard Unity `.gitignore`. Always commit `.meta` files with their assets.
* Do not hand-edit scene, prefab or `.meta` YAML unless asked. Tell Aman which Inspector references to wire up, with exact object and field names.
* Do not change `ProjectSettings/`, installed packages or the Unity version without asking.
* Keep scope jam-sized. Playable and readable beats feature-rich. Propose extras in `docs/PROGRESS.md` under "Ideas" instead of building them.
* After finishing a change, report what you changed, which Inspector wiring is needed, and how to test it.
