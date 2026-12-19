# Duck Runner — Dev B Handoff

## 1. Overview
Duck Runner is a 3D endless runner built in Unity (`6000.6.10f1`, URP). The player runs forward automatically along `+Z`, switches between 3 lanes (`x = -2, 0, 2`) with `A`/`D` or arrow keys, and jumps with `Space` using a `Rigidbody` while road chunks, obstacles, and ducklings are recycled via object pools. Collected ducklings follow behind the player in a delayed trail; hitting an obstacle destroys the obstacle and costs the last duckling in the trail, and hitting one with `0` ducklings ends the run (`GameOver`).

## 2. Scripts
| Script | What it does | Dependencies |
|---|---|---|
| `Assets/Scripts/GameManager.cs` | Singleton holding `GameState` (`Playing`, `GameOver`), `CurrentState`, `IsPlaying`, `DucklingCount`, `SetDucklingCount(int)`, and `EndGame()`. | None |
| `Assets/Scripts/PlayerController.cs` | Moves, jumps, and tilts the player via `Rigidbody` (`linearVelocity`, `AddForce`, `MoveRotation`) using `UnityEngine.InputSystem.Keyboard.current`, ramps speed over time, collects ducklings, and handles obstacle hits. | `GameManager`, `DucklingTrail`, `Duckling` |
| `Assets/Scripts/CameraFollow.cs` | Smoothly follows the player in `LateUpdate()` with frame-rate-independent exponential lerp, optional X tracking, and `LookAt`; freezes on `GameOver`. | `GameManager` |
| `Assets/Scripts/RoadSpawner.cs` | Pre-instantiates a `Queue<GameObject>` pool of road chunks and recycles the oldest chunk behind the player to the front while `IsPlaying`. | `GameManager` |
| `Assets/Scripts/ObstacleSpawner.cs` | Pools `Low`, `Medium`, and `Tall` obstacles; spawns weighted 1/2/3-obstacle rows (guaranteeing at least one empty or `Low` lane), enforces `minRowDistance`, checks duckling overlap, ramps spawn interval down, and exposes `IsPositionBlocked(...)`. | `GameManager`, `DucklingSpawner` |
| `Assets/Scripts/Duckling.cs` | Attached to `Duckling.prefab`; disables its collider on collect, joins `DucklingTrail`, runs a squash-and-restore coroutine, and resets state/scale/collider in `OnEnable()` for recycling. | `DucklingTrail` |
| `Assets/Scripts/DucklingSpawner.cs` | Pools ducklings (`poolSize = 75`), spawns in unblocked lanes ahead of the player, skips trailing ducklings when recycling/blocking, and exposes `IsPositionBlocked(...)`. | `GameManager`, `ObstacleSpawner`, `Duckling` |
| `Assets/Scripts/DucklingTrail.cs` | Records timestamped player `(x, heightAboveGround)` history, positions trailing ducklings behind the player at delayed X/Y with linear interpolation, removes the last duckling on hit, and syncs `GameManager.DucklingCount`. | `GameManager`, `Duckling` |

## 3. Prefabs and Scene Objects
### Prefabs (`Assets/Prefabs/`)
| Prefab | Purpose | Key Details / Scripts |
|---|---|---|
| `RoadChunk.prefab` | Flat road segment recycled by `RoadSpawner`. | Root Cube scale `(6, 0.2, 20)` with `BoxCollider`. Child `Decorations` (cancels root scale, origin at road top `y = 0`) holds `LeftWall`, `RightWall`, and 4 trees (`Tree_Left_1`, `Tree_Left_2`, `Tree_Right_1`, `Tree_Right_2`, each with `Trunk` + `Crown`). Decorations have no colliders and tag `Untagged`. |
| `LowObstacle.prefab` | Jumpable lying cylinder obstacle. | Scale `(0.5, 0.75, 1)`, rotation `(0, 0, 90)` (world `1.5` wide, `0.5` high, `1` deep), tag `Obstacle`, `BoxCollider` local size `(1, 2, 1)`. |
| `MediumObstacle.prefab` | Un-jumpable lying cylinder obstacle. | Scale `(2.6, 0.75, 1)`, rotation `(0, 0, 90)` (world `1.5` wide, `2.6` high, `1` deep), tag `Obstacle`, `BoxCollider` local size `(1, 2, 1)`. |
| `TallObstacle.prefab` | Dodgeable tall cube obstacle. | Scale `(1, 3, 1)`, tag `Obstacle`, default `BoxCollider` size `(1, 1, 1)`. |
| `Duckling.prefab` | Collectible duckling that joins the trail. | Root Sphere scale `(0.5, 0.5, 0.5)`, tag `Duckling`, trigger `SphereCollider`, `Duckling` script. Child Cube `Beak` (no collider) at local pos `(0, 0, 0.5)`, local scale `(0.3, 0.15, 0.4)`. |

### Scene Objects (`Assets/Scenes/SampleScene.unity`)
| Object | Purpose | Attached Scripts |
|---|---|---|
| `Main Camera` | Starting position is `(0, 5, -7)`; `CameraFollow` follows with `offset = (0, 4, -7)`. | `CameraFollow` (target = `Player`) |
| `Directional Light` | Default scene directional light. | None (built-in `Light`) |
| `Global Volume` | Default URP volume. | Built-in `Volume` |
| `Player` | Player capsule at `(0, 1, 0)`, scale `(1, 1, 1)`, `Rigidbody` (`useGravity = true`, `FreezeRotation`, `Interpolate = Interpolate`), `CapsuleCollider`. | `PlayerController` |
| `RoadSpawner` | Spawns/recycles road chunks. | `RoadSpawner` |
| `GameManager` | Holds game state and duckling count. | `GameManager` |
| `ObstacleSpawner` | Spawns/recycles obstacle rows. | `ObstacleSpawner` |
| `DucklingSpawner` | Spawns/recycles ducklings. | `DucklingSpawner` |
| `DucklingTrail` | Updates trailing duckling positions and history. | `DucklingTrail` |

## 4. Inspector Values Worth Tuning
Current values saved in `SampleScene.unity` / prefabs:
- **`PlayerController`**: `forwardSpeed = 8`, `speedIncreasePerSecond = 0.25`, `maxForwardSpeed = 20`, `laneDistance = 2`, `laneSwitchSpeed = 12`, `jumpForce = 6.5`, `groundCheckDistance = 1.15`, `tiltAngle = 15`, `tiltSpeed = 12`.
- **`CameraFollow`**: `offset = (0, 4, -7)`, `followX = false`, `smoothing = 10`.
- **`RoadSpawner`**: `chunkLength = 20`, `chunksAhead = 6`, `recycleDistanceBehind = 25`, `roadY = -0.1`.
- **`ObstacleSpawner`**: `laneDistance = 2`, `spawnInterval = 1.5`, `spawnIntervalDecreasePerSecond = 0.02`, `minSpawnInterval = 0.6`, `spawnDistanceAhead = 40`, `minRowDistance = 10`, `minDucklingGap = 3`, `recycleDistanceBehind = 15`, `poolSizePerType = 12`, `mediumPoolSize = 12`, row count weights `40 / 40 / 20` (1/2/3 obstacles), obstacle type weights `40 / 30 / 30` (Low/Medium/Tall), heights `lowObstacleY = 0.25`, `mediumObstacleY = 1.3`, `tallObstacleY = 1.5`.
- **`DucklingSpawner`**: `laneDistance = 2`, `spawnInterval = 1.2`, `spawnDistanceAhead = 40`, `minObstacleGap = 3`, `recycleDistanceBehind = 15`, `poolSize = 75`, `ducklingY = 0.25`.
- **`DucklingTrail`**: `spacing = 0.8`, `followDelay = 0.15`, `playerBaseY = 1`, `ducklingBaseY = 0.25`.
- **`Duckling` (`Duckling.prefab`)**: `squashDuration = 0.15`, `squashAmount = 0.4`.

## 5. Rules the Code Relies On
- **Input system:** `ProjectSettings/ProjectSettings.asset` has `activeInputHandler: 1` (New Input System only). Do not use legacy `UnityEngine.Input`.
- **UI input:** Because the project uses the New Input System only, UI needs an `EventSystem` with the `Input System UI Input Module`.
- **Lanes:** 3 lanes indexed `-1`, `0`, `1` with `laneDistance = 2` (`x = -2, 0, 2`). Both spawners and `PlayerController` assume the same `laneDistance`.
- **Road height:** Road chunk top surface is `y = 0` (`roadY = -0.1`, height `0.2`). Player center sits at `y = 1`, duckling center at `y = 0.25`.
- **Tags (`ProjectSettings/TagManager.asset`):** `Obstacle` (checked in `PlayerController.OnCollisionEnter`) and `Duckling` (checked in `PlayerController.OnTriggerEnter`).
- **Obstacle hit:** The collided obstacle is deactivated (`SetActive(false)`). If `ducklingTrail.RemoveLast()` returns `true`, the run continues and `GameManager.DucklingCount` decreases; if the trail is empty, `Player` stops (`isKinematic = true`) and `GameManager.EndGame()` sets state to `GameOver`.
- **Row passability:** `ObstacleSpawner` forces at least one `Low` obstacle when a 3-obstacle row rolls all `Medium`/`Tall`.
- **Jump height vs. obstacles:** With `jumpForce = 6.5`, `mass = 1`, and gravity `-9.81`, the player's feet reach `~2.15` units — clearing `LowObstacle` (`0.5`) and failing to clear `MediumObstacle` (`2.6`) or `TallObstacle` (`3.0`).
- **Overlap prevention:** `ObstacleSpawner` and `DucklingSpawner` mutually check each other's `IsPositionBlocked(laneX, posZ, minZGap)` before spawning.
- **No runtime `Instantiate`/`Destroy`:** Road chunks, obstacles, and ducklings are pooled once in `Start()` and reused via `SetActive`.

## 6. Safe to Change vs. Do Not Touch
- **Safe to change:**
  - Materials, textures, colors, and lighting (including adding a point light).
  - UI (Canvas, Start/Restart/Help buttons, score, duckling counter, achievement popups at 5/25/50) reading `GameManager.Instance.CurrentState` and `GameManager.Instance.DucklingCount`.
  - Adding a child beak mesh or bob animation on `Player` (visual child only, no collider).
  - Adding a top-view toggle (`C` key) in camera handling.
  - Decoration layout/appearance inside `RoadChunk/Decorations` (keep colliders off and tag `Untagged`).
  - Tuning `[SerializeField]` values in the Inspector (keep `maxForwardSpeed > forwardSpeed` and `minSpawnInterval < spawnInterval`).
- **Do not touch without coordinating:**
  - Prefab scales, rotations, or collider sizes on `LowObstacle`, `MediumObstacle`, `TallObstacle`, `Duckling`, or `RoadChunk` root.
  - `laneDistance` in only one script (it must match across `PlayerController`, `ObstacleSpawner`, and `DucklingSpawner`).
  - Tags `Obstacle` and `Duckling`.
  - `RoadSpawner.transform.localScale` (see known issue below).
  - `Duckling.OnEnable()` reset logic or `DucklingSpawner`'s `!duckling.IsTrailing` guards.
  - `Player`'s `Rigidbody` movement/interpolation setup (`isKinematic` on `GameOver`, `Interpolate` enabled).

## 7. Known Issues & Unfinished Parts
- **Camera `LookAt`:** `CameraFollow.LateUpdate()` still calls `transform.LookAt` directly on `target.position` every frame (only position is exponentially smoothed).
- **Unfinished (per `AGENTS.md` checklist):**
  - No `Player` beak, running bob animation, or materials/textures yet.
  - No `C` key top-view camera toggle.
  - No point light in `SampleScene.unity`.
  - No UI (duckling counter, score, achievement popups at 5/25/50, Help/Controls panel, Start/Restart buttons) and no restart flow yet (state only starts in `Playing` and stops at `GameOver`).
  - No strict "always 1 empty lane" rule in `ObstacleSpawner`; replaced intentionally by "at least 1 empty or `Low` lane" to allow 3-obstacle rows.
