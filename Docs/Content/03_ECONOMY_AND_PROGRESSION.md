# Economy, survival and progression — working balance

Below are calculations on the initial GDD 0.6 parameters, not gameplay results. Do not change the current P0; enable the corresponding mechanics in D01–D07. All numbers are in game seconds; pause and a closed application consume no resources.

## 1. Base economy check

Standard: cycle 360+240=600 s; food −0.055/s; the hearth burns one wood per 120 s, capacity 5. A berry gives +12 food, raw glowroot +15, roasted +25; two root crops give 50 food after cooking (one garden bed gives 2 roots), one berry bush gives 2–3 berries every 300 s. Take the active recipes from §22.2; do not create copies. For P0 — the hearth and the bridge; farm/food/fuel are connected after a verified loop.

| Scenario per cycle | Consumption/output | Conclusion |
|---|---:|---|
| Food, Standard | 33 | 3 berries = 36, or 2 roasted roots = 50 |
| Food over 3 days, Standard | 99 | about 9 berries or 4 roasted roots (100), if there is no overflow |
| Night hearth, 240 s | 2 wood | a reasonable supply for a night at home |
| Hearth for the whole cycle | 5 wood | full load = one day, potentially too routine |
| Improved hearth, Full ×0.8 | 4 wood/600 s | saves one wood per full cycle; capacity +50% |
| One root bed, 360 s | 2 roots + seed | theoretically 1.67 harvests per cycle with instant replanting, in practice less |

If wood and fuel compete with the bridge repair, the player may burn all the materials. Therefore P0 uses free lighting or a separate ready kit and does not introduce constant fuel consumption before D01. At least 6 wood and 4 stone are available for the first repair. For the Demo, guarantee renewable branches, not an endless random chest. The fixed minimum for mandatory actions is not multiplied by a low yield. With the starting recipes of workbench 3 wood+1 stone, garden bed 2 wood+1 fiber and chest 4 wood, these three buildings need another 9 wood+1 stone+1 fiber. Together with the bridge 3/2 and a night of 2 wood, that is 14 wood+3 stone+1 fiber, not counting the hearth repair. Do not require all of this on the first day. Explain what is available now, postpone the other upgrades.

### Fuel: how to avoid working as a stoker

Check two behaviors without a new automation system:
- A: fuel the hearth only before night-time human crafting, 2 wood at night; by day the hearth can be deliberately turned off (if the existing system supports it). No save loss and no way to block a quest.
- B: keep the hearth for the whole cycle, but ordinary wood gathering provides 5 wood without a long grind. If five trees must be chopped daily, raise the yield/lower the consumption after testing rather than introducing an automatic mine.

Both are D01/D07 hypotheses; do not change the main GDD before measurements. Reuse the Full improved hearth. What matters is that progress reduces home maintenance time. Do not turn the night into mandatory wood feeding every two minutes.

## 2. Presets and the farm

Use the exact values from GDD §12.1/the actual rules snapshot. The table below compares only the effect of night length and growth speed/fuel consumption, without new parameters.

| Preset | Night (s) | Fuel × | Night consumption in wood equivalent | Growth × | Glowroot to ripeness (s) |
|---|---:|---:|---:|---:|---:|
| Cozy | 180 | 0.7 | 1.05 | 1.25 | 288 |
| Standard | 240 | 1 | 2.00 | 1 | 360 |
| Hard | 270 | 1.15 | 2.59 | 0.85 | 424 |
| Merciless | 300 | 1.3 | 3.25 | 0.75 | 480 |

Consumption is fractional inside the buffer; do not round every second. To start a full night with an empty buffer, ceil(consumption) units must be loaded. Do not spend wood twice on load. Save the remaining fuel. A convenient display is the remaining burn time under current conditions. On harder presets, inactive needs are neither consumed nor shown. For hunger on Hard/Merciless, take the multiplier from the actual table rather than deriving it from the fuel multiplier.

### A farm with a useful choice

| Crop | Everyday function | Reason to grow more | Complexity limit |
|---|---|---|---|
| Glowroot | basic food, 360 s | stew, travel supplies | ordinary climate |
| Berry bush | quick repeat harvest, 300 s | short outings, cooking | the bush does not disappear after harvest |
| Moonleaf | 480 s + a moon window | infusion and a link to night adventures | ripeness is kept, the window is guaranteed |
| Sunleaf | 540 s | protection from cold | Full |
| Frost mushroom | 420 s in cold/shade | northern food | do not require unnecessary physical shade simulation |
| Warmth-loving variety | 540 s with warmth | greenhouse/warm base | Full candidate, only with a useful recipe |

Starting farm: one garden bed and one root. Add a second for convenience, not for mandatory throughput. Moonleaf grows to the bud; the proposed variant — after the bud is reached, a suitable moon window moves it to Ripe, and it stays until harvested. Determine the exact progress fraction for the bud in D03. Do not scale the guaranteed seed down. Harvesting with a full inventory does not destroy the crop. Cozy mode without hunger must not make the farm pointless: infusions heal, produce has decorative/collectible value, but do not introduce new buffs without need. Do not create trading just for surpluses.

## 3. Expedition kits (not new items)

These are recommendations in the journal/hints, not mandatory equipment checks and not a separate loadout system.

| Goal | Preparation | Useful state | What must not be mandatory |
|---|---|---|---|
| First track | starting lantern, empty hands | Ember | crafting weapons and food before the first night |
| Moon garden | inventory space, a simple food supply | Ember, or Verdant once unlocked | owning Verdant for Q02 |
| Ruins | healing/food if needed, lantern | any | combat with enemies Off |
| Northern post | fuel, cooked food, a landmark | Ember or Stone per the task | both forms and a rare random item |
| Night at home | 2–3 wood on Standard, raw materials for the task | Human in sanctuary | leaving the house for a mandatory activity |

The player does not need to carry everything at once. Hints must show actual items and the world state without cluttering the HUD. Food is shared between both forms; a form change does not refresh satiety or cooldowns. Progression must not require XP or an extra currency.

## 4. Progression through capabilities

| Horizon | What the player learns | Long-term benefit |
|---|---|---|
| 0–1 cycle | transformation, home, Q01 | the far bank, a clear reason for the night |
| 2–3 cycles | workbench, first garden bed, moon window | food supply and new night goals |
| 4–6 cycles | Q02/Q03, Q04 if present, improved lantern | a new road, a recipe, a more comfortable home |
| 7–10 cycles | free development and repeatable activities | harvest, decor, caches, mastering the paths |
| 11–20 cycles (Full) | the valley, Q05–Q09 | route choice, processing, new crops and Stone |
| 21–30 cycles (Full) | the north, Q10–Q12 or personal goals | posts, finale, life after the story |

This is an example pace, not a quest unlock timer and not a promised duration. 30 Standard days ≈ 5 real hours without sleep/pauses. If the story ends earlier, that is acceptable. The player can build the house for 20 days and only then go to the valley. Quests unlock through actions and achievements, not the number of days. Unique finds give a permanent result, repeatable ones give ordinary materials. Do not require an artificial wait until day 30 to finish the story.

### Self-directed play scenarios
- **Homebody:** spend two nights as a human, stock fuel and food, improve the interior, go out to the moon garden on the third night. Must have meaningful work and not wait for a forced quest.
- **Explorer:** a minimal house, one food source, Q01–Q03, the cellar as a bonus. Do not force building a huge farm to access the story.
- **Survivalist:** Hard after Full, route preparation, weather and wetness, death with a recoverable bag. Must avoid accumulating several unexplained penalties.
- **Collector:** look for Narrative records, observe events, grow different crops. The almanac displays actually unlocked definitions, not a new collectible economy.
- **After the finale:** new ordinary night events, finishing optional chains, improving the base, restoring the second highway. Do not reset progress and do not return freed travelers to the old story loop.

## 5. Anti-grind control and reward choice

When adding a recipe, record its consumer: what does it change in the player's actions? Do not add three kinds of iron ore if they differ only by icon. Ordinary raw materials should preferably have at least two useful uses (except story items). A new crop needs at least one dish/effect and a sustainable seed. A new state needs a measurable bonus in a real situation and a clear drawback. Furniture may have a purely aesthetic function as long as it is not disguised as a mandatory stat.

Fuel loop check: measure the share of time spent gathering wood over 3 cycles. If the player spends most of the day only maintaining the fire, reduce maintenance. The target diagnostic guideline is no more than 20–25% of active time on mandatory base maintenance after the first upgrade; this is a hypothesis, not a fact. When food is short, look at how many actions and how much time one cycle takes: a short gathering plus an optional farm is preferable to endless berry hunting. If progress is blocked only by a random event, add the availability window provided by the GDD; do not bypass the rules with pointless menu grants.

## 6. Balance test log

For each run fill in: version/commit, seed, preset, actual cycle length, actual speed, number of nights at home/outside, time to Q01/Q02/Q03, number of mandatory actions, wood consumption/gathering, food spent/obtained, number of deaths, what was unclear, what the player wanted to do next. Do not treat formula-based time as an actual measurement. Check one minimal run without the farm, one with farming, one with a missed night; when complex rules are enabled — separate cases. Keep the initial values and the result of the changes; change one significant variable per iteration.
