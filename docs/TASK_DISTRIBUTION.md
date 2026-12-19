# Task Distribution

Project: **Duck Runner** (Unity 3D, C#)
Way of working: **sequential**. Dev A builds the gameplay first, then hands the project over to Dev B for visuals and UI.
Deadline: **Tuesday, 22 December 2026**

| Role | Name | Focus |
|---|---|---|
| Dev A | Fathiya Nayla Husna Wibowo | Gameplay and C# logic |
| Dev B | Jeihan Shawmy Prasetya | Visuals, lighting, UI, report |

Tick `[x]` when a task is done.

---

## Phase 1: Gameplay with primitive objects (Sat 19 - Sun 20 Dec) — Dev A

All objects are Unity primitives. Objects are told apart by shape and size.

### Setup
- [x] Create the Unity project (URP) and Git repository

### Player
- [x] Forward movement and 3-lane switching
- [x] Jump (Rigidbody, gravity)
- [x] Duck tilts when changing lanes (rotation)
- [x] Follow camera (with Rigidbody interpolation fix)

### Road
- [x] Road chunk spawner (spawn ahead, recycle behind)
- [x] Side walls and trees on the road chunk

### Obstacles
- [x] Low and tall obstacle prefabs, spawning and recycling
- [x] Obstacle collision and game over
- [x] Obstacle rows (1 to 3 obstacles) and difficulty ramp (speed up, spawn interval down)
- [x] Medium obstacle (not jumpable), every row has at least one empty or low lane

### Ducklings
- [x] Duckling prefab and random spawning (never on top of an obstacle)
- [x] Collection and squash on collect (scaling)
- [x] Trail follow with delay (AI)
- [x] Obstacle hit removes the last duckling, game over at 0 ducklings

### Handoff (Sun 20 Dec)
- [x] Play test everything and fix bugs
- [x] Commit and merge to `main`, notify Dev B
- [x] Write a short handoff note: list of scripts, how they depend on each other, main Inspector values

---

## Phase 2: Visuals, UI and report (Mon 21 - Tue 22 Dec) — Dev B

### Look and lighting
- [ ] Textures and materials on all assets (note source and license of each)
- [ ] Directional light
- [ ] Point light
- [ ] `C` key toggles follow camera and top view
- [ ] Duck bob animation

### UI
- [ ] HUD: duckling counter and score
- [ ] Start menu (Start, Help buttons)
- [ ] Game over screen with Restart button
- [ ] Help / Controls panel
- [ ] Achievement logic and popup (only at 5, 25 and 50 ducklings)

---

## Phase 3: Finalization (Tue 22 Dec) — Both

- [ ] Final play test and bug fixes
- [ ] Verify the minimum requirements checklist (see README)
- [ ] Build and test on another machine
- [ ] Record the demonstration video
- [ ] Prepare the presentation slides (15 minutes, following the format in the assignment document)
- [ ] Complete the README: asset sources, use of AI, references
- [ ] Final build and push to GitHub

---

## Risks to watch

- [ ] Primitive-only assets may not count as "3D objects" under the rubric. Confirm with the lecturer.
- [ ] Difficulty tuning: 3-obstacle rows at maximum speed must still be passable (check `minRowDistance`).
- [ ] No buffer day: if Dev A is not done by Sunday evening, Dev B's time is cut.
- [ ] Achievement popups at 25 and 50 ducklings need enough ducklings in the pool (pool size of at least 60).
- [ ] No extra features beyond this list before the core checklist is complete.