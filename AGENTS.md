# Project: Duck Runner (Computer Graphics Final)

## Overview
- 3D endless-runner game built in Unity 3D with C#.
- Team of 2 students. Deadline is short, so keep everything as simple as possible.
- The duck runs forward automatically, switches between 3 lanes and jumps.
- The player collects ducklings that spawn along the road. Collected ducklings trail behind the duck.

## Gameplay Rules
- Obstacle hit: the last duckling in the trail is lost. A hit with 0 ducklings is game over.
- No win state. The run continues until game over.
- Achievement popups appear only at 5, 25 and 50 ducklings collected.
- Ducklings and obstacles must not spawn overlapping each other.
- Not included: slide, spinning collectibles.

## Assets (Unity primitives or ProBuilder shapes only)
| Asset | Shape | Scale (x, y, z) |
|---|---|---|
| Duck body | Capsule or sphere | 1, 1, 1 |
| Duck beak | Small cube, child of the duck | 0.3, 0.15, 0.4 |
| Duckling | Smaller duck (body plus beak) | 0.5, 0.5, 0.5 |
| Low obstacle (jump over) | Cylinder lying down | 1.5, 0.5, 1 |
| Medium obstacle (not jumpable) | Cylinder lying down | 1.5, 2.6, 1 |
| Tall obstacle (dodge) | Tall cube | 1, 3, 1 |
| Road chunk | Flat cube | 6, 0.2, 20 |
| Side wall | Thin tall cube | 0.3, 1, 20 |
| Tree (scenery) | Cylinder trunk plus sphere top | trunk 0.5, 2, 0.5, top 2, 2, 2 |

Sizes in this table are world dimensions in units, not Unity localScale values. Convert them for each primitive (a default Cylinder is 2 high and 1 wide, a Capsule is 2 high and 1 wide, a Cube and a Sphere are 1 in every direction).

- Colliders must match each object's scale.
- Lane spacing is 2 units between lane centers.
- Jump peak height must be clearly above 0.5 so the low obstacle can be cleared.

## Assignment Checklist (must all be satisfied)
- Transformations: translation (movement), rotation (duck tilts when changing lanes), scaling (duckling squashes when collected).
- Camera: follow camera behind the duck, plus a key (C) to toggle a top view.
- Materials and textures: free textures on road and obstacles. Credit sources in the report.
- Lighting: a directional light plus a point light.
- Animation: duck bob while running.
- Interaction: keyboard (A/D or arrows, Space) plus mouse clicks on UI buttons (Start, Restart, Help).
- UI: duckling counter, score, achievement popup, and a Help/Controls panel.
- Bonus features: AI Integration (ducklings follow the duck's lane and jump with a delay) and Physics Simulation (Rigidbody jump).

## Code Conventions
- Language: C#. Classes and methods in PascalCase, private fields in camelCase.
- One script per responsibility (for example PlayerController, ObstacleSpawner, RoadSpawner, DucklingSpawner, DucklingFollower, GameManager, UIManager).
- Spawned objects are prefabs. Road chunks and obstacles are reused (pooled or recycled), not created and destroyed every frame.
- Keep tunable values (speed, lane distance, jump height, follow delay) as public or [SerializeField] fields so they can be changed in the Inspector.

## Working Rules
- Do only what I ask. Do not add features, rewrites or extra advice I didn't request.
- Do not modify files or code I haven't asked to change.
- Ask for confirmation before editing files, running commands, or doing anything destructive.
- Do not flatter or agree by default. Flag flawed assumptions and edge cases directly.