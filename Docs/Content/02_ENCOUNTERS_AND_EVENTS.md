# Encounters & Events — interesting nights without a second world

## 1. Encounter model

The goal is not to hand out a quest every night but to let the player choose a short outing, a long expedition or life at home. An encounter is a small set of existing objects, a spawn condition, a readable forewarning, an action, a result and a repeat rule. A story encounter is tied to progress and is not used up by RNG; an ordinary one is tied to the day number and the POI. The ghost does not have to be an NPC that must be chased. It points to the static memory of a place.

One main night profile per GDD §7, and separately one weather profile. A small cache or patrol behavior does not create a new night profile. Do not generate additional events on top of the mandatory chain in a way that prevents the player from completing it. The forewarning comes no later than dusk. The first P0 night is fully predictable. After R06, check two or three events first. Take all texts from Narrative; for new lines, add keys to the same catalog as they are implemented.

## 2. Situation catalog

| ID | Stage | Where and when | Player decision | Result and repeat |
|---|---|---|---|---|
| E01 | P0 | bridge, night of echoes | stay home or go out as the spirit to the slab | Q01, repeats until Remember; after the repair no repeat part |
| E02 | Demo D03 | moon garden, moon night | go to the garden before dawn or wait for the next window | Q02, ripe seeds are kept in the morning, the seed is not lost |
| E03 | Demo D08 | abandoned house, echoes | a short outing to the ruins instead of the long road | Q04, key and blueprint once |
| E04 | Demo D08 | waymarker, echoes | find the sign, then return with materials | Q03, permanent map/exit, repeats until completed |
| E05 | Demo D05 | ordinary night at the fork | bypass the sentry or push it back and pass | a familiar route, an ordinary resource only if the enemy has a loot table; no unique key |
| E06 | Demo D08 (candidate) | ordinary night, roadside camp | a short safe scouting trip | a small stock of wood/berries, no more than once per 3 game days per point |
| E07 | Full F01 | caravan, night of echoes | learn both trails and choose where to spend materials | Q05, both trails remain repairable |
| E08 | Full F01 | mill, night of echoes | examine the miller's workplace | Q06, part and processing once |
| E09 | Full F01 | old orchard | the gardener's track, then collect seeds | Q07, a renewable source |
| E10 | Full F01/F02 | seal, echoes | collect the memory, restore and activate | Q08, Stone once; with enemies Off, no combat |
| E11 | Full F01/F02 | a known clearing, starry night | decide whether a long trip for a rare resource is worth it | star_shard, one object per event; decor or lantern via existing recipes |
| E12 | Full F02 | foggy night, old post | walk along the road by the waymarkers or wait it out | an echo at the camp, a small find; not a mandatory key |
| E13 | Full F03 | restless night | choose a detour, home or a voluntary challenge | ordinary trophies; no mandatory raid on the base |
| E14 | Full F02 | northern posts, echoes | recognize the order of the posts, plan daytime repairs | Q11, connection and a shorter crossing |
| E15 | Full F04 | the last waymarker, story night | finish the path in a suitable shape | Q12, the travelers leave and the finale; the story scene once |
| E16 | Full after the finale | a familiar road, night of echoes | see a different echo of the place, without a forced replay of the old quest | an optional record/view, no repeat story loot |

E06 is the only new repeatable cache candidate for the Demo; if there is already enough ordinary content after D08, do not make it. E11–13 are not required for release until the foundation is confirmed. E14 does not change Q10 (the northern shelter), E15 does not replace the final texts. E16 must use an existing neutral echo rather than return freed travelers to their old trap. The identifiers are internal and not shown to the player.

## 3. Three concrete situations to test engagement

### A. Two goals in one evening (Demo)

By dusk the player sees a moon night forecast. They have not yet unlocked the garden and the cellar. The garden can be reached in 35–55 s from the house; the remaining time is enough to return, or to inspect the cellar only if its track is active. Do not enable Q04 at the same time if it is unavailable under the profile rules. The choice may be between the garden and safe home crafting, not between two mandatory timers. Moonleaf ripens and remains until harvested. The player does not lose a unique resource because of a short route, combat or quitting the game. In the morning the collected seed gives meaningful work at home.

### B. The road is blocked by an enemy (Demo)

The player sees the sentry from afar, hears its footsteps and notices an alternative path. Three ways: bypass, use the pulse and run, fight. The spirit does not have to defeat the enemy with a single pulse. At low HP, returning home is genuinely available. The sentry does not appear at the house door and does not chase the player endlessly. The story point stays accessible with enemies disabled. If the player does not see the alternative because of the camera, fix the composition rather than just lowering the enemy's HP.

### C. Weather against the plan (Full)

Before heading to the northern post, the player learns about a blizzard. The nearest roof is clear in the journal and the surroundings. They can take a warming infusion, choose Ember, take a shorter restored path or postpone the outing. Do not require all three bonuses at once. The blizzard does not cancel a mandatory track; if the episode is too hard, it remains available the next night. In Cozy and with weather Off, the post's point is shelter and saving, not an artificial requirement to change clothes.

## 4. Encounter states and schedule

For a one-time find: locked → eligible → visible/available → remembered (if a mark is needed) → claimed. For a repair — a separate structure status; do not duplicate it in a new manager. For a repeatable encounter, save lastClaimDay or the instance ID and nextEligibleDay; reload does not generate a new event. Grant key items through the inventory atomically; with a full inventory the object remains. For Q01 and Q02 use the Narrative stages; do not replace them with this generic scheme.

Algorithm (after P0):
1. At the start of the day, get the mandatory unfinished events available in the current region.
2. If there is a mandatory guarantee deadline (Q02 — at least once every three full cycles), reserve a suitable profile and do not let another event displace the guarantee. Repeat the Q01 echo until it is discovered, not until the bridge is repaired. After the find, the player does not have to see the same scene every night.
3. Otherwise choose from the available profiles with a deterministic RNG over the saved state. Empty list — an ordinary night. Do not show Full events in the Demo.
4. Save the assignment before showing the forewarning. Weather is chosen separately; exclude combining a heavy blizzard with a mandatory dangerous timer that cannot be avoided. Do not re-roll the assignment on load.
5. At the start of night, create/activate only the relevant objects; at dawn, hide the temporary visuals but do not destroy the memory or ripe seeds. When a saved event is complete, do not replay the reward on re-entry.

Do not build a separate event scheduler in P0 until one guaranteed track is implemented. Map it to `WorldClock`, the existing events and the save system.

## 5. Enemies: a small catalog with different behavior

The main goal is to add decisions, not the number of meshes. Use the ready Skeletons and animations from the registry. Do not rely on color alone to tell the neutral Ranger ghost from an enemy. The neutral traveler holds a lantern and does not turn toward the hero with a weapon; the hostile sentry has a weapon, a readable pose and a warning.

| Enemy | Stage | Behavior | Counterplay | Production |
|---|---|---|---|---|
| Skeleton sentry | Demo D05 | patrol over 2–4 points, aggro, approach, wind-up, strike, recovery, return | bypass, dodge, pulse | Skeletons, existing melee clips |
| Wandering shade | Demo D08 candidate | short pursuit, a stop before a dash; does not teleport behind the player | keep distance, bypass | the existing spirit mesh/a confirmed skeleton, a distinct silhouette |
| Stone guardian | Full F01 | slow melee, long recovery | movement, strike after the wind-up | a Skeleton variant with available props or a simple composition, no unique rig |
| Northern sentry | Full F02 | the same base AI, a different speed/patrol/damage profile, cold zone | route between fires, equipment | Skeleton variant, frost material |

Do not count a fourth enemy as new behavior if only data changes. In P0 an enemy is not needed to verify Q01. Do not promise bosses in the first release. The voluntary Q08 challenge may use one existing enemy; if combat is off — activation without it.

Minimal sentry state machine: Idle/Patrol → Alert → Chase → Windup → Hit → Recovery → Return. Hit is one event per attack (check Animation Events or the existing system). The dodge uses the existing cooldown. On losing the target/exceeding the leash — Return, without restoring a unique reward. An ordinary sentry cannot enter behind a closed door. An open door does not cancel human form, but allows danger. An attack does not pass through a wall. Do not create a generic AI framework; build the behavior on existing components.

Test candidates (not a replacement for the actual GDD §8.2 settings): detection radius 6–9 m, leash 14–20 m from the patrol's home, 1 active enemy in a P0-like area, wind-up about 0.7 s. Measure the real speeds, capsule size and animations first; the parameters must not contradict the existing ones. The spirit pulse in the base form every 5 s per the GDD. The goal is that the player has time to recognize the threat and choose a path, not a mathematically perfect fight.

## 6. Acceptance

- With zero sound, the echo direction, the mark state and the wind-up are visible. With music off, no gameplay information is lost.
- An ordinary patrol does not block guaranteed tasks. The player can retreat; the enemy does not respawn nearby on reload for farming.
- On a missed night, death or exit, repeatability and guarantees work. Saving at dusk does not change the assigned profile.
- Repeatable events give value without duplicating unique keys. Do not open a dialogue screen automatically.
- For each new event, record the actual time it took to add, which prefabs and systems were reused, which new materials were needed. If an ordinary cache requires a separate runtime component per instance, first improve the existing content-adding path.
