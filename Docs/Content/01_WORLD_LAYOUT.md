# World & Level Design — from the road to the kingdom

## 1. Geography principle

Do not generate a random flat clearing with evenly placed trees. The world should resemble a place where someone lived. Roads lead to clear goals, buildings face the road with their entrance, near villages there are garden beds, by the water — the remains of a crossing. Distant landmarks matter more than the number of meshes. Distinguish the main road (light soil, stones, waymarkers), side trails (narrow, uneven) and off-road (dense tree groups). Do not make random impassable forests.

Each POI contains 1 main image + 1 interactive action + 1 Narrative find if needed. Empty areas exist for a change of pace and a beautiful shot. Do not hide a gameplay object with decorative clutter. From afar a large silhouette reads, closer — the entrance and purpose, at interaction distance — a concrete hint.

## 2. P0: Whispering Forest, one area

Keep the existing scene/ArtLab as a baseline, create gameplay content in an agreed scene. Example for 96×96 m, XZ 0..96, Y on the surface. The coordinates are tentative; do not transfer them mechanically onto the existing map. At 4 m/s a 60 m route takes 15 s without obstacles. Measure the real speeds first. The camera should show landmarks along the way, not necessarily all at once.

```text
                         NORTH
  96 +--------------------------------------+
     |     forest, rocks    visible ruin    |
     |       . . .          on the new bank |
     |                 ~~~        [B]       |
     |  [house]---path-~~~==bridge==--+     |
     |      |          ~~~ [slab]           |
     |      +----------+                    |
     |      |        grove      forest      |
     |  [cart]                              |
   0 +--------------------------------------+
     0                                     96
```

| Candidate ID | X,Z | Content | Condition |
|---|---|---|---|
| forest_cart | 15,15 | cart, 2 crates, starting orientation | start |
| forest_house | 25,60 | red roof, entrance from the south, prepared hearth | available immediately |
| forest_fork | 28,35 | fork; branches and stones nearby | ordinary resources |
| forest_bridge | 65,60 | bridge over water, two banks, real blockers | Q01 |
| forest_slab | 53,58 | stone slab and a static track | Q01 |
| forest_far_bank | 82,60 | ruins/chest visible in advance, without a new mandatory puzzle | Q01 restored |

Example water barrier X=61..69, across the whole accessible width of the map or joined with impassable cliffs. After the repair exactly one passable crossing opens; before the repair a detour along the edge is impossible. Check colliders, enemy NavMesh if present, movement of both forms. No teleport through a closed bridge. The slab is on the starting bank. The guaranteed part does not lie on the other bank.

### Q01 echo route
Points (29,44) → (38,49) → (48,54) → (53,58). Check for collisions with obstacles; tune the pace to the 15–30 s from the GDD. The neutral Ranger in the ghost material does not chase or push the player. The static track remains until dawn even if the NPC has left. A player who missed the route finds the track by the landmark. If the route does not work, a static track is enough for P0, but mark the visual part as NOT TESTED.

### First evening scenario
- At the cart, control is immediate. The house is noticeable across the road. Do not force chopping trees before the first transformation.
- Dry branches/stones are placed along the way, not beyond the bridge. The hearth is already ready for free lighting, or a separate kit is nearby.
- Fire is audible near the house; on the road at dusk the daytime atmosphere fades. The player can see the track from a safe point.
- Road marks contrast with the stones. Check at minimum brightness/without sound. The ghost must not blend with the stone, as noted in the R01 report.
- At dawn the goal from Narrative points to the slab. The entrance to the mechanism is from the same side. Repair cost 3 wood + 2 stone + bridge_part. After the repair the camera is not taken over; sound and a visible opening of the passage are enough.
- The new bank gives a view of the next landmark and a small find only if such an item exists. Do not promise non-working Full content.

### P0 resource groups
At least 3 groups of 2 wood + 2 groups of 2 stone in the accessible zone (GDD §22.3). If the actual system gives 1 each, place 6 and 4 sources respectively. A separate 2/2 kit for the hearth repair if that option is chosen. Do not treat these quantities as a supply for endless play. A resource regrowth point or renewable branches/stones is needed before fuel and free crafting are enabled. Do not scale the mandatory minimum down by difficulty.

## 3. Demo: expanding the Whispering Forest

Target long dimension 240–400 m only if the density is verified. Do not scale P0 as a whole. Add the second half beyond the bridge, close one detour route, keep the house a convenient hub. Target edge-to-edge road time 60–120 s including turns. In the example, distances are along the route, not in a straight line.

| Area | Links and length | Meaning and reward | Content |
|---|---|---|---|
| A Start | house 60 m | orientation and supplies | Q01 |
| B House | bridge 70 m, berry clearing 35 m | shelter and the home cycle | Q01, D01–02 |
| C Old bridge | garden 55 m, cellar 65 m | the first permanent discovery | Q01 |
| D Moon garden | waymarker 70 m | seeds, future Verdant | Q02 |
| E Cellar | waymarker 85 m | optional find | Q04 |
| F Road waymarker | return path to the garden | chapter completion, pointer to the valley | Q03 |
| G Berry clearing | bridge 45 m | renewable food, a short detour | no mandatory quest |

D and E do not require each other. Q04 unlocks a chest or decor, not an item critical for Q03. Ordinary storage is available without Q04 if D01 assumes its use; the Q04 blueprint may be a decorative variant/upgrade; agree the reward with Narrative, do not show wrong text. The moon garden is visible by day as closed buds. At night the glow of the buds and a static point allow discovering it. The ready plant remains in the morning. The passage to the waymarker does not require Verdant. The transition to Amber Valley in the Demo is closed only by the edition boundary: show the chapter completion and the return to free life; do not call a missing scene.

### POI compositions from the local library
| Composition | Contents | Unique accent |
|---|---|---|
| House | existing building_home_A_red, logs, crate, lantern, furniture | a warm window and an open door |
| Garden | Forest Bush, Crops (check the stages), a fence of simple elements | silver buds |
| Cellar | wall_broken, floor_tile_small_broken, barrels, door | steps and a contrasting entrance |
| Waymarker | pillar_decorated, stone slab, lantern | three signs, readable even without glow |
| Road camp | logs, barrels, cloth, stones | the trace of an old campfire |
| Bank | Rock groups, bare trees, bridge | a view of the opposite side |

Do not claim furniture/a modular roof exists without looking at the files. Use the existing resource pack, originals in ThirdPartyAssets, gameplay prefabs separately. If the ready-made house has no usable interior, make an authored shell/interior from modules or a separate compact extension after assessment. Do not switch the camera to FPS.

## 4. Full: Amber Valley

The point is a choice of route and supplies, not just a second forest. An authored network of 6 nodes: entrance → fork → mill or protected highway → central settlement → camp on the northern road. The old orchard is a side branch; the stone seal is optional ruins. Q05/Q09 are mandatory, Q06/Q07/Q08 are not.

The short route via the mill: candidate 100 m and a mechanism/crossing repair. The long one is 170 m, repairable from base materials, with an intermediate shelter. At 4 m/s the difference is 17.5 s per crossing; if the player crosses the valley 6 times, the saving is ~105 s. This is useful, but not so much as to make the long path a false choice. With enemies present, the short path may pass near a sentry, the long one is safer. With enemies Off both routes are useful. Choose real prices in F01; do not invent new mandatory raw materials. Q06 may open the short path, but not the only access. In the end both paths are repairable.

Visual compositions: golden trees, wooden carts, sacks, hedges, a mill from existing modules or a simple rotating wheel, water without simulation. The orchard — rows of trees and one abandoned row. The settlement does not require resident simulation. The night caravan — 2–3 repeated ghost instances only if they read well; otherwise one traveler and wheel tracks. Do not create a full cart with physics.

## 5. Full: Northern Outpost

The point is an expedition between safe fires. Reuse Valley_P0 and HeatGrid after verification. Structure: entrance with a protected post → forest pass → middle post → frozen section → the last outpost. Q10 gives a checkpoint, Q11 links the waymarkers, Q12 completes the story. Stone and Ember thawing are only alternatives.

Distance check: with warmth 100, consumption 0.8/s, speed 4 m/s, the base path to 0 = 500 m; in a blizzard ×1.5 = 333 m; on Hard ×1.2 and wetness 100 ×1.5 = about 185 m (without clothing). These are idealized maximums, not the length of a safe expedition. Leave a 30–40% margin, count actual detours, combat, speed-ups and recovery. For the first experiment, 90–120 m between posts; if warmth does not create a decision, change the local profile/length after testing, not the global speed. On Standard, short distances may turn out too easy; this is a deliberate initial safe hypothesis. Without cold/weather Q10–12 are passable; restored posts are still useful as form and rest points.

The blizzard warns in advance. Do not close the way back with an unexpected wall. The spirit does not get absolute immunity. The old three hearths from The Last Ember are not canon, but the geometry and systems are usable. The final waymarker and the travelers leaving are an emotional shot on the shared map, not a new cutscene.

## 6. World assembly rules
- Authored POIs, paths, doors and mandatory resources are placed before random filling. Protection zones around them do not take part in random placement.
- The seed is used for variations of trees, stones and optional caches. Keep the generation version; a place's stable ID does not depend on its index in a list.
- For each mandatory POI, check the path in both forms, with the crossing open/closed, after loading. If generation blocks a route, fix the generator itself or lock the authored area.
- A rare object must read by shape, light and surroundings, not only by color. Check 720p/1080p, night, fog, low effects quality.
- For three composition variants, existing models with rearrangement, scale, material and small props are enough. Do not turn the whole map into identical clusters.
- Record actual distances, travel times and frames in the report; do not substitute the data in this document.
