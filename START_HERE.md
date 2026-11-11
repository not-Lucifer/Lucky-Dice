# Start here: Lucky Dice kit for Claude Code

This kit gives Claude Code your game idea, your code style and a milestone plan. It contains no game yet.

## Setup (5 minutes)

1. Unity Hub → new project using the **2D (URP)** template on **Unity 6.6**. Name it `LuckyDice`.
2. Unzip this kit into the **project root**, next to `Assets/` and `ProjectSettings/`.
   You should see `CLAUDE.md`, `AGENTS.md`, `docs/` and `reference/` beside `Assets/`.
3. Add the Unity `.gitignore`, then `git init` and make a first commit.
4. Install the **Input System** and **TextMeshPro** from Package Manager if they are not already present.
5. Open a terminal in the project root, run `claude`, and paste the prompt below.
6. Delete this file after setup.

## Kickoff prompt (paste into Claude Code)

```
Read CLAUDE.md, AGENTS.md, docs/GDD.md and docs/PROGRESS.md first.

We are building "Lucky Dice" for Unity Game Jam 2026 (theme: Lucky Number), a 2D top-down
survival game where every attack is a dice roll. The design is in docs/GDD.md, which comes
from my own notes.

Rules:
- Write every script in my Kitchen Chaos code style exactly as described in AGENTS.md. If you
  are unsure, read the matching script in github.com/not-Lucifer/Kitchen-Chaos first.
- Keep it at Kitchen Chaos complexity, because I have to explain all of it in interviews.
- Scenes and prefabs are wired in the Inspector. Give me a numbered "wire this up" list after
  each milestone.
- The code in reference/ is NOT my style. Use it only for the maths.

Step 1, no code yet:
1. Check the Unity version, installed packages and folder layout against AGENTS.md. List
   anything that needs fixing.
2. Ask me the remaining open decisions in docs/GDD.md (shop access, art direction, jam
   deadline and rules). Ask them together in one question. The run length, the 3 jackpot
   rewards and the Lucky Number mechanic are already decided, so do not ask about them.
3. Then give me a short plan for M0 and M1.

Step 2, after I answer: implement M0, then M1, committing after each. Compile-check before
you tell me it works. Stop after M1 so I can playtest. Update docs/PROGRESS.md at the end of
every session.
```

## What is in the kit

| File | Purpose |
|---|---|
| `AGENTS.md` | Project spec and **your code style** (for any coding agent) |
| `CLAUDE.md` | Claude-specific rules, notes about you, session routine. Imports `AGENTS.md` and `docs/GDD.md` |
| `docs/GDD.md` | Your design notes turned into a spec, with formulas, open questions, architecture and milestones |
| `docs/PROGRESS.md` | Project memory between sessions. Claude reads it first and updates it last |
| `reference/` | Earlier code-built prototype, **not** in your style. Not part of the Unity project (see its README) |
