# Duck Runner

A 3D *endless runner* built with **Unity 3D (C#)** for the **Computer Graphics (Grafika Komputer)** final project (Department of Informatics, Institut Teknologi Sepuluh Nopember).

The player controls a duck that runs forward automatically on an endless road. The duck switches between 3 lanes, jumps, and collects ducklings that spawn along the road. Collected ducklings trail behind the duck and copy its lane changes and jumps with a delay. Hitting an obstacle costs the last duckling in the trail, and hitting an obstacle with no ducklings ends the game. Obstacles and speed get harder over time.

> Status: in progress. See [`docs/TASK_DISTRIBUTION.md`](docs/TASK_DISTRIBUTION.md) for the task checklist. Deadline: Tuesday, 22 December 2026.

---

## Team

| Name | Student ID | Role | Account |
|---|---|---|---|
| Fathiya Nayla Husna Wibowo | 5025241204 | Dev A: Gameplay / C# | [@artificialangel](https://github.com/artificialangel) |
| Jeihan Shawmy Prasetya | 5025241132 | Dev B: Visual / UI | [@jeipra](https://github.com/jeipra) |

---

## Platform

- Unity 3D (C#), Universal Render Pipeline (URP)
- Unity version: 6.6

## How to Run

1. Clone this repository.
2. Open the project folder with Unity Hub using the same Unity version.
3. Open the main scene: `Assets/Scenes/` _(fill in the scene name)_.
4. Press **Play**.

---

## Git Workflow

We work one after the other (Dev A first, then Dev B) on the `main` branch, so there should be no merge conflicts as long as only one person works at a time.

**Before you start working: get the latest changes**

```bash
git fetch              # download what is new on GitHub, without changing your files
git status             # see if you are behind or have unsaved changes
git pull               # fetch and apply the new changes to your files
```

Close Unity or save the scene before you pull, so Unity does not overwrite the pulled files.

**After you finish a piece of work: commit and push**

```bash
git status                       # see which files changed
git add .                        # stage all changes (or: git add path/to/file)
git commit -m "feat: add duckling trail"
git push                         # upload to GitHub
```

If `git push` is rejected because GitHub has newer commits, run `git pull` first, then `git push` again.

**Commit message format**

Use a short prefix, a colon, and a short description in the present tense:

| Prefix | Use for | Example |
|---|---|---|
| `feat:` | A new feature | `feat: add medium obstacle` |
| `fix:` | A bug fix | `fix: reset RoadSpawner scale to 1` |
| `docs:` | README or other documentation | `docs: update task checklist` |
| `chore:` | Settings, cleanup, no gameplay change | `chore: raise duckling pool size` |

Commit small and often, with one thing per commit. Always commit the `.meta` files together with their assets, because Unity needs them.

---

## Gameplay

- The duck runs forward automatically. Speed increases gradually over time.
- Ducklings spawn at random in the 3 lanes (never on top of an obstacle). Touching one collects it, and it joins the trail behind the duck.
- There are 3 obstacle types:
  - **Low obstacle:** can be jumped over.
  - **Medium obstacle:** cannot be jumped over, change lanes.
  - **Tall obstacle:** cannot be jumped over, change lanes.
- Obstacles come in rows of 1 to 3. Every row always has at least one lane that is empty or has a low obstacle, so it can always be passed.
- Hitting an obstacle removes the last duckling in the trail. Hitting one with 0 ducklings is game over.
- There is no win state. Achievement popups appear at 5, 25 and 50 ducklings collected.

---

## Controls

| Key | Action |
|---|---|
| `A` / `←` | Move one lane left |
| `D` / `→` | Move one lane right |
| `Space` | Jump |
| `C` | Toggle between follow camera and top view |
| Mouse | Click buttons in the menu and UI (Start, Restart, Help) |

The Help / Controls panel is opened from the Help button.

---

## Minimum Requirements Coverage

| Requirement | Implementation |
|---|---|
| 3D objects (min. 5 distinct assets) | Duck body, beak, duckling, low obstacle, medium obstacle, tall obstacle, road, side wall, tree (all built from Unity primitives) |
| Transformations | Translation (forward movement, lane switching), rotation (the duck tilts when changing lanes), scaling (a duckling squashes when collected) |
| Camera and navigation | Third-person follow camera, plus a key (`C`) to toggle a top view |
| Materials and textures | Textures and materials on all assets |
| Lighting (min. 2 types) | Directional light and point light |
| Animation | Duck bob animation while running |
| User interaction (min. 2 types) | Keyboard (movement, jump, camera toggle) and mouse (menu and UI buttons) |
| Informative UI | Duckling counter, score, game over screen, achievement popup |
| Help feature | Help / Controls panel listing the controls |

## Bonus Features

| Feature | Implementation |
|---|---|
| AI Integration | Collected ducklings follow the duck: each one copies the duck's lane and jump height with a per-duckling delay |
| Physics Simulation | The duck jumps with a Rigidbody, gravity and impulse force; collisions with obstacles and ducklings use Unity physics |

_(Update these tables to match what is actually finished.)_

---

## Repository Structure

```
.
├── Assets/            # Unity assets, scripts, scenes, prefabs
├── docs/
│   ├── TASK_DISTRIBUTION.md   # Task checklist
│   └── HANDOFF.md             # Handoff note from Dev A to Dev B
└── README.md
```

---

## Asset Sources

Required by the course rules. Fill in every asset that is used (for example, textures).

| Asset | Source | License |
|---|---|---|
| _(example: road texture)_ | _(URL)_ | _(example: CC0)_ |
| _(example: tree texture)_ | _(URL)_ | _(fill in)_ |

## Use of AI

As required, the use of generative AI is stated here. All team members understand and can explain the code that is used.

- Tool used: _(example: Claude)_
- Used for: _(example: project planning, task breakdown, help writing code)_

## References

- _(fill in tutorials, documentation, or reference repositories that were used)_