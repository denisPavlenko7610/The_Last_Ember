# Codex — production tasks for World & Gameplay Content 0.6.2

## General contract

Read the current GDD 0.6, Narrative 0.6.1 and this package. Start with `git status`, the repository instructions, the current status and the existing systems. Do not overwrite user changes. The C tasks below detail the current R/D/F; they are not a second queue or a new mandatory roadmap. Do not start D/F before R06 is complete or the owner explicitly decides so. Do not treat the 5 December report as proof of the current state. Do not change Unity/packages/DI. Keep stable IDs and the winter slot. Do not add new external dependencies or paid assets. If a tool or asset is missing, record BLOCKED; do not quietly substitute a different design.

### C00 — map of actual content (audit within the current task)
**Tied to:** R01/R02/R04. Find the scenes, prefabs, definitions, real speed, clock, interaction, save, ArtLab and the local library. Map candidate IDs to the current ones. Do not create new objects in R02 for future quests. If R01 is already complete, do not rebuild ArtLab. Output: a small existing / reuse / missing / deferred table with links to the actual files. Accept existing models if they read well; do not change all materials for the sake of this document.

### C01 — road, house and bridge
**Tied to:** R04, after R02/R03. Use World Layout §2 as a guideline, not mandatory coordinates. Make the existing scene fit for the full route. One authored shelter, one slab, one bridge, one static track, one ghost path if available. Guarantee resources and a visible bank. Check the path there and back in both forms; the closed bridge cannot be bypassed, the open one is actually reachable. Do not add a farm, combat, a weather scheduler or biome generation. Keep the Q01 stages per Narrative. Acceptance: the first gameplay route without console item grants and without a restart; a screenshot before/after the bridge; record the travel time.

### C02 — runs and checking the game's promise
**Tied to:** R05/R06, then D00. Saves in the four Q01 states, skipping the first night, briefly leaving the house, re-entering, dawn, full inventory, double press. Check the different forms without loss of HP/items. Keep the winter slot. Propose to the owner tests with 5–8 people per the GDD, record observations, do not pose as external players. Check what happens when the player does not go out on the first night. Do not change time, damage, cost and visuals all at once: isolate one discovered problem, then retest.

### C03 — night at home and the economy
**Tied to:** D01. Workbench and container from existing systems. If Q04 later grants a chest, a base container is already available; Q04 may give an upgrade/decorative variant after agreement. Fuel 120 s/wood per the GDD as the initial candidate. Check 3 cycles, a dead hearth, the option to go out as the spirit, safe rest, saving the remaining fuel. The spirit uses the container but not tools. Do not implement production automation. Acceptance: a night at home gives a concrete useful activity, not waiting.

### C04 — root and the moon garden
**Tied to:** D02 → D03 → D04, separately. First one crop, one container/garden bed, seed return, cooking, growth only in game time. Then Q02, guaranteed blooming, ripeness kept in the morning, a full inventory does not destroy the harvest. Then Verdant only after the chain works; the base Ember completes it. Do not add other crops until one example passes the tests. Acceptance: a full seed → harvest → food/infusion cycle, loading at all stages; with events Off access is kept; measure the Verdant bonus.

### C05 — patrol and forecast
**Tied to:** D05. One sentry from the available Skeletons, a clear wind-up, bypass, pulse, retreat. One additional weather profile. Behavior does not depend on music being on. The enemy does not block a mandatory track, does not enter through a closed door, does not spawn inside the player, and is disabled with enemies Off. Do not make base raids. For D08 a second enemy — only after testing the first, not mandatory.

### C06 — expandable house and world rules
**Tied to:** D06/D07. Check whether the real meshes are fit for walls/floor/roof. If the modules are poor, a ready-made hut + extensions is preferable to rewriting the scene. The sanctuary state is separate from safe rest. Check an open door, dismantling the roof, a dead fire, loading. Connect Cozy/Standard and Custom Lite with actually supported fields; save the snapshot. Do not show non-working settings. Mandatory events work without random nights, enemies and food. Acceptance: two independent worlds with different rules, without settings leaking.

### C07 — the first full area
**Tied to:** D08. Expand the area beyond the bridge: garden, waymarker, cellar if possible, a side route and renewable food. First a block-out and time measurement, then compositions. Do not make a large empty map. Q03 gives the chapter resolution, Q04 is optional. Do not add new mandatory quests from the catalog. Check 3–5 different seeds, no blockers, track readability, transitions in both forms. Do not change the layout of saved worlds without a version/migration. Acceptance: the chapter can be completed and life can continue after it.

### C08 — polish, Demo build
**Tied to:** D09–D11. Use the existing AudioService and MusicScheduler, the Narrative localization, approved licenses. Compare real 720p/1080p frames with the ArtLab baseline, check night brightness, track contrast and the house's visual state. Do not publish automatically. The Demo physically does not include Full scenes/spoilers/unavailable data per the GDD rules. Steam App ID and real checks only when provided by the owner. Do not declare Steam Cloud/ownership verified without a real test.

### C09 — valley, outpost and life after the finale
**Tied to:** F00–F04. After an evaluated Demo, first the map of the valley's two routes, then the northern chain of posts and warmth. Q05–Q12 per Narrative, Q06–08 optional. Measure real times; do not copy distances from the document without verification. For repeatable encounters, take one candidate and assess its usefulness. Full completes the story and keeps the world. Do not implement DLC. Check transitions, region saving, the full campaign in base Ember and with the additional needs/enemies disabled.

## Verification matrix

| ID | Scenario | Success | Stage |
|---|---|---|---|
| CT01 | Bridge closed/open | no bypass before the repair, a passage after | R04 |
| CT02 | The ghost vanished before approach | the track is available, a repeat does not double the key | R04 |
| CT03 | Skipping the first night | the next night is available | R04–06 |
| CT04 | Dead fire, open door | form and safety are computed separately | R03/D06 |
| CT05 | Full inventory at a cache/harvest | the grant is not lost, a repeat does not duplicate | R05/D02 |
| CT06 | Save at dusk | the assigned profile does not change | D03/D05 |
| CT07 | Moonleaf with events Off | a guaranteed window, the harvest remains in the morning | D03 |
| CT08 | Three days of food/fuel | costs and time recorded, no soft-lock | D01–07 |
| CT09 | Enemies disabled | the mandatory path is available | D07 |
| CT10 | A night without sound | forewarning, track and threat are visible | D09 |
| CT11 | The valley's second route | repairing one does not block the other | F01 |
| CT12 | The north with cold Off | all story goals are available | F02 |
| CT13 | After the finale | quests and the base are kept, new ordinary events | F04 |
| CT14 | Demo import | the original slot is kept, the copy is compatible | F04 |

## Report format

Task/commit; actual files; commands and PASS/FAIL/BLOCKED/NOT TESTED results; real frames/logs; measured times; conformance to the GDD; discovered contradictions; decision on the next task. Do not assign PASS to an art review based only on compilation. Document new data and localized keys in the existing sources; do not create a parallel database.

## Launch prompt

"Study Docs/Content and map it to GDD 0.6 and Narrative 0.6.1. Continue the current R task, not the whole content pack. Use C00 as an audit, C01 only when you reach R04. Do not expand P0. After R06, use C03–C09 as the concrete form of D/F. If the current task is already complete, verify it against the actual artifacts and do not repeat it. Update the existing status. Do not create a new queue, do not buy assets and do not start DLC."
