# Duckleling

A 3D *endless runner* built with **Unity 3D (C#)** for the **Computer Graphics (Grafika Komputer)** final project (Department of Informatics, Institut Teknologi Sepuluh Nopember).

The player controls a duck that runs forward automatically on an endless road. The duck switches between 3 lanes, jumps, and collects ducklings that spawn along the road. Collected ducklings trail behind the duck and follow its lane changes and jumps with a delay. Hitting an obstacle costs the last duckling in the trail, and hitting an obstacle with no ducklings ends the game. Obstacles and speed get harder over time.

> Status: playable build. See [`docs/TASK_DISTRIBUTION.md`](docs/TASK_DISTRIBUTION.md) for the task checklist and [`docs/HANDOFF.md`](docs/HANDOFF.md) for the technical handoff. Deadline: Tuesday, 22 December 2026.

---

## Team

| Name | Student ID | Role | Account |
|---|---|---|---|
| Fathiya Nayla Husna Wibowo | 5025241204 | Dev A: Gameplay / C# | [@artificialangel](https://github.com/artificialangel) |
| Jeihan Shawmy Prasetya | 5025241132 | Dev B: Visual / UI | [@jeipra](https://github.com/jeipra) |

---

## Platform

- Unity 3D (C#), Universal Render Pipeline (URP)
- Unity version: `6000.6.10f1`

## How to Run

1. Clone this repository.
2. Open the project folder with Unity Hub using the same Unity version.
3. Open the main scene: `Assets/Scenes/SampleScene.unity`.
4. Press **Play**.

## Links

- **Demo Video:** _(paste video link here)_
- **Game Download:** _(paste build/download link here)_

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

- The game starts in the **Menu** state (`Start` / `Help` on the left side of the pixel-art background). Nothing moves until **Start** is selected.
- The duck runs forward automatically along `+Z`. Speed ramps up gradually from `8` to `20` units/sec (`+0.25/s`), and the obstacle spawn interval ramps down from `1.0s` to `0.4s` (`-0.02/s`, `minRowDistance = 6`).
- Ducklings spawn at random in the 3 lanes (`x = -2, 0, 2`) and never overlap active obstacles (and vice versa). Idle ducklings hop in place (`DucklingIdleJump`). Touching a duckling plays a squash-and-restore animation and a yellow sparkle burst, and adds it to the trail behind the duck.
- Collected ducklings trail behind the duck (`DucklingTrail`): each duckling copies the duck's lane (`X`) and jump height (`Y`) from earlier in a timestamped history buffer (`followDelay = 0.15s`, `spacing = 0.8`).
- There are 3 obstacle types in `ObstacleSpawner` (`Low`, `Medium`, `Tall`):
  - **Low obstacle:** jumpable (`0.5` high in `LowObstacle.prefab`).
  - **Medium obstacle:** not jumpable (`2.6` high in `MediumObstacle.prefab`); change lanes.
  - **Tall obstacle:** not jumpable (`3.0` high in `TallObstacle.prefab`); change lanes.
- Obstacles spawn in weighted rows of 1 to 3 (`40 / 40 / 20`). Every 3-obstacle row forces at least one `Low` obstacle, so every row always has at least one lane that is empty or jumpable.
- Hitting an obstacle plays an orange-red particle burst, deactivates that obstacle, and removes the last duckling in the trail (returned to the pool). Hitting an obstacle with `0` ducklings ends the run (`GameOver`).
- There is no win state. Score counts whole units of forward distance traveled (`ScoreTracker`).
- Achievement popups appear once per run at **5**, **25**, and **50** ducklings collected (`AchievementPopup`).
- The high score is saved locally with `PlayerPrefs` under the key `"HighScore"` and shown as `Best: N` on both the start menu and the game over screen.

---

## Controls

| Input | Action |
|---|---|
| `A` / `←` | Move one lane left |
| `D` / `→` | Move one lane right |
| `Space` | Jump (only during gameplay; does not start the game from the menu) |
| `C` | Toggle between follow camera and top view |
| `W` / `S` or `↑` / `↓` | Move selection cursor in menus (`MenuCursor`) |
| `Enter` / Numpad `Enter` | Select the highlighted menu button (`Start`, `Help`, `Close`, `Restart`) |
| Mouse | Hover moves the menu cursor; click selects buttons (`Start`, `Help`, `Close`, `Restart`) |

The Help / Controls panel is opened from the **Help** button on the start menu.

---

## Minimum Requirements Coverage

| Requirement | Implementation |
|---|---|
| 3D objects (min. 5 distinct assets) | `Player` (`duck.gltf` model or capsule + beak), `Duckling.prefab` (`duckliings.gltf` model or sphere + beak), `LowObstacle.prefab`, `MediumObstacle.prefab`, `TallObstacle.prefab`, `RoadChunk.prefab` (`RoadSurface`, `GrassLeft`, `GrassRight`, walls, and scenery prefabs from `assets.fbx` such as `Willow_Tree`, `Tree2`, flowers) |
| Transformations | **Translation:** forward/lane movement (`PlayerController.cs`), pooled repositioning (`RoadSpawner.cs`, `ObstacleSpawner.cs`, `DucklingSpawner.cs`, `DucklingTrail.cs`), camera tracking (`CameraFollow.cs`). **Rotation:** lane-switch tilt (`PlayerController.cs` via `rb.MoveRotation`), camera `LookAt` (`CameraFollow.cs`). **Scaling:** duckling squash-and-restore on collect (`Duckling.cs`), achievement popup scale-in (`AchievementPopup.cs`) |
| Camera and navigation | Follow camera behind the duck (`offset = (0, 4, -7)`) with `C` key toggle to top view (`topViewOffset = (0, 15, -3)`) in `CameraFollow.cs`; freezes on `GameOver` |
| Materials and textures | Imported texture images are used on the scenery pack (`assets.fbx` prefabs via `Assets/Materials/*.png` & `Assets/Materials/Materials/*.mat`) and embedded textures inside `duck.gltf` / `duckliings.gltf`. **Plain colors / default material (no texture yet):** `RoadSurface`, `GrassLeft`/`GrassRight` (`Mat_Grass.mat`), `Mat_Beak.mat`, `Mat_Particle.mat`, and the primitive obstacle prefabs (`LowObstacle`, `MediumObstacle`, `TallObstacle`) |
| Lighting (min. 2 types) | `Directional Light` (Directional) and `Player/Point Light` (Point, warm color, range `8`, intensity `3`) in `Assets/Scenes/SampleScene.unity` |
| Animation | `DuckBob.cs` sine-wave bob while running on the ground, `DucklingIdleJump.cs` idle hop for uncollected ducklings, lane tilt (`PlayerController.cs`), squash-and-restore (`Duckling.cs`), and popup scale-in (`AchievementPopup.cs`) |
| User interaction (min. 2 types) | Keyboard via New Input System (`Keyboard.current`: movement, jump, camera toggle, menu cursor navigation, `Enter` select) and mouse via `EventSystem` + `InputSystemUIInputModule` (hover and click on `Start`, `Help`, `Close`, `Restart`) |
| Informative UI | Pixel-art theme using `PixelifySans SDF` (`RASTER_HINTED`, `Point` filtering), `Display-screen.jpeg` background, `title-card.png` card sprite, and `PixelCursor.png`. Screens: HUD (`Ducklings: N`, `Score: N`), left-aligned start menu (`MenuPanel` with `DUCK RUNNER`, `Best: N`, `Start`, `Help`), game over screen (`GameOverPanel` with `Score`, `Best`, `Ducklings`, `Restart`), and achievement popup (`AchievementPopupPanel`) |
| Help feature | `HelpPanel` opened via the `Help` button and closed via `Close`, listing `A`/`D` or arrows, `Space`, `C`, and the one-line goal |

## Bonus Features

| Feature | Implementation |
|---|---|
| Physics Simulation | `Player` uses a non-kinematic `Rigidbody` with gravity, `ForceMode.Impulse` jump, `linearVelocity` movement, `MoveRotation` tilt, and `ContinuousDynamic` collision detection (`PlayerController.cs`). Obstacle hits use `CapsuleCollider`/`BoxCollider` collisions; duckling collection uses a trigger `SphereCollider`. |
| Particle System | `EffectsManager.cs` drives 3 pooled Unity `ParticleSystem` objects (`CollectBurst`, `LandDust`, `HitBurst`) using `Mat_Particle.mat` (`Universal Render Pipeline/Particles/Unlit`) and `Simulation Space = World`. Zero runtime `Instantiate`/`Destroy`. |

*(Note: collected ducklings follow behind the duck via `DucklingTrail.cs`, which is a delayed copy of the duck's lane (`X`) and jump height (`Y`) using a timestamped position history — not pathfinding or ML.)*

---

## Repository Structure

```
.
├── Assets/
│   ├── Materials/         # Materials and imported texture images
│   ├── Pixelify_Sans/     # Static TTFs, OFL.txt, and PixelifySans SDF font asset
│   ├── Prefabs/           # RoadChunk, Duckling, Low/Medium/TallObstacle, imported models/props
│   ├── Scenes/            # SampleScene.unity
│   ├── Scripts/           # 15 C# scripts (gameplay, pooling, trail, effects, UI, cursor)
│   ├── Settings/          # URP pipeline and volume profile assets
│   ├── UI/                # PixelCursor.png sprite
│   ├── Display-screen.jpeg
│   └── title-card.png
├── docs/
│   ├── HANDOFF.md 
│   └── TASK_DISTRIBUTION.md   # Task checklist
├── Packages/
├── ProjectSettings/
└── README.md
```

---

## Asset Sources

Required by the course rules.

| Asset | Source | License |
|---|---|---|
| `Assets/Pixelify_Sans/` (`PixelifySans-Regular.ttf`) | Copyright 2021 The Pixelify Sans Project Authors (https://github.com/eifetx/Pixelify-Sans) | SIL Open Font License, Version 1.1 (`Assets/Pixelify_Sans/OFL.txt`) |
| `Assets/Display-screen.jpeg` | TODO: fill in | TODO: fill in |
| `Assets/title-card.png` | TODO: fill in | TODO: fill in |
| `Assets/Prefabs/duck.gltf` | TODO: fill in | TODO: fill in |
| `Assets/Prefabs/duckliings.gltf` | TODO: fill in | TODO: fill in |
| `Assets/Prefabs/assets.fbx` (and pack textures in `Assets/Materials/`: `Building.png`, `Campsite.png`, `Extra_Assets.png`, `Flowers.png`, `GirlAdventurer.png`, `Gradiant_Maple.png`, `GuyAdventurer.png`, `Rocks.png`, `Tree_Gradiant.png`, `Wood.png`) | TODO: fill in | TODO: fill in |
| `Assets/Prefabs/road_assets/` and `Assets/Materials/road_textures/` | TODO: fill in | TODO: fill in |
| `Assets/Materials/minecraft_cube_x_iayseozdemir_baseColor.jpeg` | TODO: fill in | TODO: fill in |
| `Assets/UI/PixelCursor.png` | Generated in Unity Editor for this project | Project asset |

## Use of AI

As required, the use of generative AI is stated here. All team members understand and can explain the code that is used.

- Tool used: Antigravity (Gemini)
- Used for:
  - Project planning, task breakdown, documentation, and bug/asset audits (`docs/HANDOFF.md`, `README.md`).
  - Standalone cosmetic and UI helper scripts (with exact file locations and affected code):
    - `Assets/Scripts/DucklingIdleJump.cs` — idle hop for uncollected ducklings (`Mathf.Abs(Mathf.Sin(timer)) * jumpHeight` on the duckling's visual child).
    - `Assets/Scripts/DuckBob.cs` — vertical sine-wave bob while running on the ground (`Mathf.Sin(bobTime) * amplitude` on `Player/Visual`).
    - `Assets/Scripts/EffectsManager.cs` — pooled particle bursts via `PlayCollect`, `PlayLand`, and `PlayHit` (called from one line in `Assets/Scripts/Duckling.cs` line 41 and `Assets/Scripts/PlayerController.cs` line 152).
    - `Assets/Scripts/AchievementPopup.cs` — scale-in popup banner triggered once per run at `5`, `25`, and `50` ducklings (`GameManager.Instance.DucklingCount`).
    - `Assets/Scripts/MenuCursor.cs` — keyboard (`W`/`S`, arrows, `Enter`) and mouse-hover cursor logic for `MenuPanel`, `GameOverPanel`, and `HelpPanel` buttons.

## References

- https://sketchfab.com/3d-models/low-road-e353f90e42b542689bade5e3f714f710
- https://sketchfab.com/3d-models/rubber-duck-3100647808744cadb13a6847eb721e3b
- https://sketchfab.com/3d-models/minecraft-style-duck-blockbench-2c7fd8edfbb5490489fbdcc5855035bf
- https://sketchfab.com/3d-models/low-poly-adventure-asset-pack-bda2fd1158df425fb703f53d926b1ec6
