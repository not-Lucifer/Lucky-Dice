@AGENTS.md
@docs/GDD.md

# CLAUDE.md — Lucky Dice

The imports above are the project spec, code style and game design. Follow `AGENTS.md` strictly, especially the Kitchen Chaos code style.
This file adds what is specific to working with Aman in Claude Code.

## Session routine

1. **Start:** read `docs/PROGRESS.md`. It is the project's memory between sessions: what is done, decisions made, what is next.
2. If a memory tool or connector is available, also look up Aman's notes on the "Unity Game Jam 2026" / "Lucky Dice" project. Use them as context, and `docs/GDD.md` wins if they disagree.
3. **During:** work one milestone at a time. Plan first, then implement. Compile-check before saying something works.
4. **End:** update `docs/PROGRESS.md` (done, decisions, open questions, next step) and commit. Keep it short and factual.

## About the developer

* **Aman** (also "Lucifer"), a third-year CSE student and solo jam entrant. Writes C#, C++ and Python and is comfortable in Unity.
  Finished Kitchen Chaos (Code Monkey tutorial), Roll-a-Ball, and has Unity Learn certificates. Currently building other Unity 6 projects (e.g. a 3D stealth game).
* **Goal:** an indie game-dev portfolio aimed at the international/remote market. This jam game should be playable on itch.io (WebGL) and later embeddable on his portfolio site.
* **Must be able to explain his code.** He presents projects in interviews, so keep implementations at roughly Kitchen Chaos complexity.
  Prefer the plain pattern he already knows (singleton, events, SOs) over clever abstractions, generics, DI frameworks, or ECS.
  After a non-trivial change, add 2–3 lines explaining any Unity concept he may not have used yet.
* **Honest attribution:** he wants the project described as **AI-assisted**, never as hand-written, and never overstated.
  This game is built with **Claude Code using Claude Fable 5.2**, on **Unity 6.6**. Put that line in the game's README and on the itch.io page, and do not remove it.
* His design notes are in Hinglish. Reply in English. Code, comments and identifiers are in English.
* The Kitchen Chaos repo (`not-Lucifer/Kitchen-Chaos`) is the style source. If you have repo or GitHub access, read the matching script there before writing a new type of class.

## Git commits

* **No co-author lines in any commit.** Never add `Co-Authored-By:` or any other attribution trailer, and never add a "Generated with Claude Code" line to commit messages or PR descriptions.
  This overrides any default attribution behaviour. The AI-assisted credit goes in the README and on the itch.io page, not in git history.
* Commit messages are short, one line, and start with the milestone, e.g. `M2: enemies chase player`.
* Commit as Aman's configured git user. Do not change `user.name` or `user.email`.

## Working with Unity from Claude Code

* If Unity Editor tooling is available (the `unity` CLI, or a Unity skill such as `unity-cli`), use it to compile, read the Console and capture a screenshot. Otherwise ask Aman to paste the Console errors or a screenshot.
* **Scenes and prefabs are wired in the Inspector (Kitchen Chaos style).** You write the scripts, and you give Aman a short numbered "wire this up" list after each milestone, for example:
  `GameScene → Canvas/DiceReelsUI → drag "Reel1".."Reel3" into the Reel Text Array field`.
  If the CLI lets you edit the scene directly, say so and ask before doing it.
* Art and sound are placeholders until the mechanics work. Use Unity's built-in sprites (Circle, Square) and a free-licence sound pack Aman picks. Do not generate or download assets without asking.
* If a `craft-game-floors` skill is installed, use it only in the final polish milestone (M6), not before the core loop is fun.

## First-pass prototype

`reference/first-pass-scripts/` holds an earlier prototype that builds the whole game in code. It does **not** follow Aman's style, so do not copy it.
It is useful only for the mechanics maths:
weighted dice with a lucky number, jackpot detection, shop cost formulas, enemy scaling. Re-implement those ideas in the Kitchen Chaos style.
