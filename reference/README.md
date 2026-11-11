# reference/: first-pass prototype (not part of the Unity project)

An earlier attempt that builds the whole game in code with zero scene wiring. It was **not written in Aman's Kitchen Chaos style**
(it uses a namespace, polling HUD refresh, and everything is built at runtime), and it has never been compiled in Unity.

Keep it out of `Assets/`. It is here only as a reference for the mechanics maths:

* `DiceSystem.cs`: weighted dice (Lucky Number) and 3-in-a-row jackpot detection
* `GameManager.cs`: damage formula, shop cost curves, enemy spawn scaling, night-to-dawn timer
* `GameConfig.cs`: starting values for every tuning number

Re-implement the ideas in the style described in `AGENTS.md`. Delete this folder once the real code replaces it.
