# THE FORGOTTEN ROADS — Game Design Document 0.6

**Status:** target design 0.6, 05.12.2026. Working title. Not a claim that the game is ready.

[Pitch](#1-pitch-and-positioning) · [First experiment](#16-first-experiment--road-house-and-bridge) · [Development](#17-proposals-for-the-next-version) · [P0 status](#19-p0-status) · [R queue](#20-p0-task-queue) · [Asset registry](#21-third-party-asset-registry) · [Content](#22-content-catalog-and-balance) · [After P0](#23-development-queue-after-r06) · [Playtest](#24-verification-plan-and-readiness-criteria)

**How to read:** this file replaces GDD 0.5 as the source of target design, but does not reset the work. For the current
P0, §16 and §20 take priority; for later stages, the corresponding sections of 0.6. §19 and §21 were carried over from
the supplied GDD as a historical reporting snapshot, without independent verification of the repository. Numbers,
content names and extensions are balance hypotheses; not all features are implemented or required for the first release.
In a conflict with The Last Ember documents, use 0.6. Do not change stable IDs, save paths or package versions just for
the sake of renaming. ArtLab already exists: do not create it again.

**Labels:** P0 — minimal verification; Demo — candidate for the public demo; Full — base game goal; Later — conditional
development after interest is confirmed. No Later task blocks the release. Do not rewrite old factual results as new
ones. Current priority: R01 (remaining manual check), then R02–R06.

## 1. Pitch and positioning

By day you build a home. By night you lose your human shape — and see what the living cannot.

A single-player adventure survival game in a fairy-tale abandoned kingdom. The player is a wanderer bound to an ancient
road
spirit. The sun fixes the material shell; darkness reveals the true form. Build a shelter, grow crops,
uncover forgotten routes and return by daylight to the secrets found at night. The night form is not just a penalty but
a new
way of exploring. Each form needs the other.

References: Don't Starve (systemic design, the danger of night and free sandbox), Feel The Snow (beautiful locations,
quests,
home, music), the earlier The Last Ember (spirit, states, cold, farm). Do not copy characters, text, maps, music
or UI from these games. Style — KayKit 3D, soft shadows, light, color contrasts, not pixel art. Windows PC / Steam,
Unity
URP, orthographic camera. Do not change the installed engine version just for the sake of this document.

### Pillars

- Duality of one hero and one space: at night you see, by day you change.
- Home is a place where you can stay human. A beautiful interior and useful functions, not only safety.
- Night is frightening at first, then desired: there is risk and reward, not a mandatory wait for morning.
- Progress unlocks new ways of solving problems and removes routine.
- The world tells its story through places, routes and musical motifs, not long dialogues.

Anti-goals: two maps per biome, complex fluid physics, a companion character with autonomous AI, a second copy
of the inventory, survival with a dozen mandatory meters, multiplayer, population management, an endless procedural
world,
destructible multi-storey houses, mandatory paid assets.

### 1.1. Player promise and distinctive image

On the Steam page, one sequence of shots must explain the game without a feature list: a wanderer walks along a forest
road with a lantern; sunset, the clothes dissolve into particles, a translucent spirit remains with the same amber core;
tracks and a ghostly caravan appear around; in the morning the same wanderer returns to the found waymarker and repairs
the bridge; in the evening cooks dinner in their own home. The main symbol is the lantern/core that links the two
shapes. Do not make the slime's eyes and face too cartoonish, or the world uniformly blue. Tone — a mysterious fairy
tale, not horror and not a children's educational game. The wanderer's look must not evoke Link from The Legend of
Zelda: do not combine a green tunic, a pointed cap, blond hair, sword and shield and elf ears. If the clothing has
green, shift it toward muted olive or moss and balance it with road tones — ochre, grey, brown; the amber lantern
remains the hero's main color accent.

Gameplay promises: feel coziness after a dangerous outing; one day find a passage that seemed a dead end yesterday;
choose for yourself why to go out at night; see your home after a few in-game days and recognize it by your own
decisions. Do not promise a full life simulation, endless lands or deep RPG leveling. Cozy mode is a full game, not a
cut-down version for beginners.

### 1.2. Loops at different scales

| Horizon          | Action                                              | Decision                                | Result                                        |
|------------------|-----------------------------------------------------|-----------------------------------------|-----------------------------------------------|
| 5–20 seconds     | notice a resource, track, enemy, landmark           | take, bypass, risk, mark                | clear feedback                                |
| 1–3 minutes      | a short outing or household task                    | return, take a detour, continue         | recipe, material, prepared food, new landmark |
| 1 game cycle     | day: preparation; night: expedition or life at home | choose the event, form and route        | daytime use of a night find                   |
| 3–6 days         | home, harvest, road puzzle                          | which technology to invest resources in | a stable household and a new path             |
| Chapter          | explore a region, restore the link between roads    | which way to prepare                    | new region, story and infrastructure          |
| After the finale | free life, collections, rare events                 | own goals                               | a finished world without mandatory grind      |

One and the same currency of time serves all loops: do not introduce daily rewards tied to the real calendar. A player
who missed a rare night must not wait for hours because of chance. Story goals are renewable; rare events have clear
forewarnings and a dry-streak limit. Between strong discoveries there should be periods of calm, not constant pop-up
rewards.

### 1.3. Development cost rule

Every feature passes three questions: can it be made with an existing asset/state; does it create a decision for the
player; can the result be shown within one evening of play? If not — Later. Do not require a visually unique mesh for
every item, but distinguish important objects by silhouette. Do not add a separate meter when health, time and resources
already solve the same task. P0 verifies one connected chain, not an encyclopedia of features.

## 2. Canon and mystery

In the past, road wardens maintained the passages between settlements: stone waymarkers, lights, bridges and road
shrines. They
could bind material objects to the memory of places. In the years of calamity they tried to seal the last roads,
using the power of spirits to isolate the danger. The ritual went wrong: the roads remained, but the travelers
returning home became trapped in their memory. Their reflections repeat their last routes at night. By day the
settlements
are empty; at night footsteps are heard and silhouettes are seen.

The protagonist is the last road spirit, to whom an old warden left his own material shell and lantern.
The daytime wanderer and the night slime are one consciousness. Not a werewolf, not two heroes and not a person
controlling a pet.
At first the hero believes they are human; later they understand their origin. Light from the sun or a protected hearth
fixes
the shell, but the small portable lantern only lights the road. The spirit keeps the memory of its equipment and loses
no items on
transformation.

Cause of the catastrophe: the waymarkers were isolated and could not complete the shared ritual. To free the travelers,
the roads' connection
must be restored, not all ghosts destroyed. Three key regions each contain one key restoration. Finale: at the
last outpost the hero restores the connection and sees the figures leave along an open route for the first time instead
of repeating
the circle. The night shape remains the hero's nature, not a punishment; after the finale all survival and night events
are available. Not
all spirits are prisoners: neutral creatures and echoes of places remain. DLC is not required to solve the mystery.

### 2.1. Story by chapter (Full), without mandatory dialogue

**Prologue — The Empty Road.** The hero wakes up by an overturned cart. On the lantern is a symbol of three short
strokes; the same one appears on an old road waymarker. No voiced introduction. A bridge is visible, beyond which rises
the silhouette of a large house. On the first transformation the lantern scatters for a moment, but the core remains.
The hero understands the link between the two forms through action.

**I. Whispering Forest — The One Who Never Arrived.** A night traveler keeps returning to the bridge. The spirit notices
that he is searching not for the hero but for a lost mechanism. After the crossing is repaired, the traveler goes
further for the first time. On the bank lie a fragment of a road seal and a garden with moonleaf. First discovery:
ghosts repeat unfinished routes. The demo finishes this small story and shows the next path; it does not cut off the
scene mid-action.

**II. Amber Valley — The Closed Gates.** In the orchards two diverging caravan trails are found. At night it becomes
clear that the wardens themselves blocked the roads. By day the hero restores the mill or clears the highway, linking
the valley with the forest. In the former road workshop there is a sign matching the hero's core. Discovery: the
disappearance of people is linked not to the destruction of the whole world but to a failed attempt to isolate a threat.
Some echoes reflect memories and are not fully living beings.

**III. Northern Outpost — The Last Warden.** On the cold road there are three posts; each once supported the next. A
night round reveals the broken sequence of waymarkers. By day the hero prepares shelter, restores the connection and
opens the last road. In the main shrine there is the memory of the warden who passed his shell to the spirit. No sudden
genre shift and no mandatory final boss. The climax is a road along which the figures finally leave over the horizon,
and the light of dawn. Then the hero returns to their own home, where play can continue.

### 2.2. Staging and presentation

The story is read through compositions: a cart and scattered crates; an abandoned table with two cups; a road ending
before closed gates; a tool left behind; a restored object. Use the same furniture, ruin, resource and wanderer models.
Ghost routes are short in-world scenes of 10–30 s, without taking away control. A traveler may set down a lantern, look
back, point, or stop. If there is no gesture animation, movement and a pause are enough. Large scenes use a fixed angle
for 2–3 s only by player choice, with skip; in P0 the camera is not taken over.

The main story does not require reading text. The journal keeps the direction of action and an optional record about the
past separately. At most 1–2 lines per find, a rare entry up to 50 words, no dialogue tree. Do not introduce dozens of
warden names and terms. Familiar words: road, waymarker, hearth, echo, traveler.

### 2.3. Texts (working edition RU / EN / UK)

| Key                 | RU                                                     | EN                                                           | UK                                                       |
|---------------------|--------------------------------------------------------|--------------------------------------------------------------|----------------------------------------------------------|
| story.awake         | Кажется, здесь когда-то проходила дорога.              | A road once ran through here.                                | Здається, тут колись пролягала дорога.                   |
| story.first_shift   | Фонарь погас. Но свет остался в тебе.                  | The lantern went out. Its light stayed with you.             | Ліхтар згас. Та світло залишилося в тобі.                |
| story.bridge.echo   | Он всё ещё пытается перейти на другой берег.           | He is still trying to reach the other side.                  | Він досі намагається дістатися іншого берега.            |
| story.bridge.done   | Сегодня дорога ведёт дальше.                           | Today, the road leads onward.                                | Сьогодні дорога веде далі.                               |
| story.valley.memory | Мы закрыли ворота. Думали, что так спасём дома.        | We shut the gates. We thought it would save our homes.       | Ми зачинили брами. Думали, що так врятуємо домівки.      |
| story.warden        | Если кто-то найдёт этот свет, пусть не гасит его.      | If someone finds this light, let them keep it burning.       | Якщо хтось знайде це світло, нехай не дає йому згаснути. |
| story.identity      | Это не чужой облик. Это память, которую тебе доверили. | This is not a stolen shape. It is a memory entrusted to you. | Це не чужа подоба. Це пам’ять, яку тобі довірили.        |
| story.ending        | Они наконец нашли дорогу домой.                        | At last, they found their way home.                          | Нарешті вони знайшли дорогу додому.                      |

The lines are a draft localization; proofread them in the UI. Do not use different keys for the same hint. Do not import
the old story of the sun's disappearance as new canon. Original music and credits are not copied from the reference
games.

## 3. Forms — rules the player can predict

### 3.1 Shape change

| Condition                                                       | Result                                                                        |
|-----------------------------------------------------------------|-------------------------------------------------------------------------------|
| Day/dusk before the night boundary                              | Human, regardless of location                                                 |
| Night begins, hero outside a protected shelter                  | Automatically Spirit                                                          |
| Night begins, Human inside an active shelter                    | Stays Human                                                                   |
| Human leaves the protected area at night or the hearth goes out | Becomes Spirit after 2 s of continuous exposure; warning immediately          |
| Spirit enters a protected area at night                         | Does not transform automatically; may choose "Take human shape" at the hearth |
| Human at the hearth at night                                    | May deliberately take Spirit to set out on an expedition                      |
| Dawn                                                            | Automatically Human, even if in a shelter or on a spirit route                |

P0: one authored shelter with an explicitly defined footprint and an active hearth. After verification — rooms built by
the player.
For such rooms, protected = a closed wall outline with a doorway, a roof cover and an active hearth
inside; the doorway counts as part of the outline even with the door open, but an open door lets enemies through. This
separates safety from attacks from the transformation rule. An open-air campfire gives warmth/rest but does not fix
the human form. Do not build room detection in P0. Do not use visual light as the source of truth; one
component/service determines sanctuary. Prevent flicker when crossing the boundary. Transformation takes 0.6–1 s,
one-shot
VFX and sound, direction and position are preserved, movement input may be slightly slowed, the camera is not taken
away. Do not add
full invulnerability on every change; test the existing damage cooldown and animation safety. Transformation does not
consume resources, heal, or reset aggro or time.

### 3.2 Different abilities

| Action                                                              | Human                                          | Spirit                                                             |
|---------------------------------------------------------------------|------------------------------------------------|--------------------------------------------------------------------|
| Movement, picking up ordinary items, opening UI                     | Yes                                            | Yes                                                                |
| Inventory, eating prepared food, hearth interaction, rest, save     | Yes                                            | Yes                                                                |
| Gathering with axe/pickaxe, crafting, building, planting/harvesting | Yes                                            | No (explicit hint)                                                 |
| Melee combat                                                        | Weapon, normal attack/dodge                    | Short spirit pulse and dodge                                       |
| Night tracks                                                        | Sees ordinary landmarks and faint forewarnings | Sees full ghost routes, activates their waymarkers                 |
| Relics and caches                                                   | Opens material caches by marks                 | Finds and records marks, collects spirit fragments                 |
| Warmth and cold                                                     | Biome rules, equipment                         | The same rules and possible state modifiers; not absolute immunity |

Shared health 100, food (if enabled), energy, wetness, equipment, inventory, quick slots, quests, map and
position. The night form does not use tools but must not be helpless. The base pulse every 5 s
pushes back/damages the nearest enemy and needs no separate mana in P0. Shared cooldowns are not reset on shape change.
The night spirit is visually more compact; P0 base speed is the same, as is the collision capsule. A speed bonus only
after testing. Do not
allow bypassing the whole map through walls.

### 3.3 Spirit states (slime legacy)

These are states of a single night form, not three additional characters. Look, material, a small geometric detail,
one ability/passive property. All keep basic track reading and the pulse. The state is chosen at an active hearth:
by day, the choice of the coming night's state, or at night in a safe zone. Do not switch in the middle of combat. Do
not require a separate
consumable for each transformation.

| State                  | Benefit                                                                                    | Trade-off                                                                                                                   | Stage                                 |
|------------------------|--------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------|---------------------------------------|
| Spark (Ember)          | Short warming, warm pulse, handy in the cold                                               | Small pulse range; brightness makes the silhouette more visible; do not introduce an aggro modifier without a separate test | P0 base pulse only, extension in Demo |
| Resin spirit (Verdant) | Detects hidden seeds and natural tracks in a larger radius; later helps reveal rare plants | Weaker enemy push-back                                                                                                      | Demo after playtest                   |
| Stone spirit (Stone)   | Damage protection, interaction with fragile ancient seals                                  | −15% speed                                                                                                                  | Full                                  |

The base form can always complete the mandatory story. Special states give an alternative path, a bonus or
a speed-up, but do not lock the main campaign. The form does not have to have a special ability of the daytime hero.
Ordinary grass,
food and trees do not require magic. Local ice thawing remains an additional use of the spark in the northern region,
not the main gameplay of the whole map. An additional spirit stability meter is excluded from the first release until
its
necessity is proven.

### 3.4. Night form as a full way to play (Demo/Full)

Besides movement, dodge and universal interaction, the spirit has two actions. **Pulse** — an instant readable
circle/cone that pushes enemies back and gives time to get away. **Echo sight** — brief detection of the nearest active
track or hidden object, without revealing the whole map. For P0, echo sight can be replaced by passive track visibility:
verify the main chain first. Do not make a mini-game for each track, do not spend separate mana. A separate cooldown
that persists through transformation. In Full, range or duration upgrades via road relics are allowed, but the base
ability requires no farming.

| State   | Active addition to the base pulse                                              | Passive                                | Cost of choice                   |
|---------|--------------------------------------------------------------------------------|----------------------------------------|----------------------------------|
| Ember   | local thawing of a prepared object in the northern biome                       | lower warmth consumption (target ×0.8) | no bonus to scouting and defense |
| Verdant | highlighting of hidden natural tracks                                          | echo sight radius ×1.5                 | push-back strength ×0.75         |
| Stone   | interaction with a marked ancient seal, not arbitrary destruction of the world | incoming damage ×0.75                  | speed ×0.85                      |

These are target hypotheses; P0 has one base Spark, without additional modifiers. Verdant unlocks via a found moon
relic, Stone via a stone waymarker; do not consume dozens of ingredients for each change. With events disabled, relics
remain reachable. Each state must be recognizable by silhouette and core, not only by color. At night in a protected
zone, the spirit may first choose a state and then decide whether to return to human form. By day the choice persists
until the next night. Do not create an additional character, do not hand out free items on change.

### 3.5. Edge-case resolution

- At the night boundary, the normal two-second delay on leaving applies only to a human already inside a protected
  shelter. If the hero met the night outdoors, the transformation starts immediately. If protection is restored before
  the countdown ends, the countdown is cancelled.
- A phase change has priority over a manual switch; finish the visual transition or bring the presentation to the
  computed form once. During the 0.6–1 s window, transactional actions (craft, placement, gathering) do not start; an
  already confirmed operation completes once or is cancelled without cost. Do not pause world time.
- In a room with an open door, human form is possible but safety is not guaranteed. Safe rest requires no pursuit/enemy
  attack and a closed approach; do not equate sanctuary with a safe checkpoint.
- On death, load and scene transition, restore the clock, world and position first, then the form. By day always Human;
  at night outside sanctuary Spirit (do not grant the 2 s again on reload); inside, keep the valid chosen shape. No new
  rewards on load.
- In a dungeon the clock is shared: room darkness by itself does not make a spirit. Night interaction points must not
  leave the hero behind a door that closes in the morning. In P0 one collider and ordinary navigation. Later short
  spirit paths — only pre-authored transitions with an exit in both forms; do not implement passing through arbitrary
  walls.
- Main items and armor stay in shared slots; the spirit's visuals change; if equipment bonuses differ, list them
  explicitly in the description. By default, shared passive bonuses work in both forms. Do not restore energy/HP from
  transformation.

### 3.6. Level of freedom

Day: ordinary life and scouting. Night at home: a full alternative to an expedition (cooking, crafting, interior,
supplies, sleep). Night outdoors: tracks, combat, picking up items, rare spirit finds. If the playtest shows that the
tool ban is annoying, the first experiment is to allow the spirit light gathering from the ground and picking ripe
fruit; do not introduce free crafting outside the home. This is not an approved P0 rule. The night form should get
useful finds even on an ordinary night, but does not have to give a unique reward on every outing.

## 4. Core mechanic: night tracks and daytime consequences

One geography. At night, separate effects, ghost NPCs and track points switch on. A ghost walks along a pre-authored
looping route and stops near a mark. No AI, dialogue, resident simulation or new navmesh is needed for each
ghost. The spirit interacts with the mark, sees a short inscription, gets a permanent map mark and/or a memory
fragment. By day the hero returns, opens a chest, restores a mechanism or clears a passage. The mark is stored in the
save
and does not vanish at dawn. A reward cannot be received twice. A missed route repeats on another night; do not block
the story because of one missed event. If the player found the spirit at the end of the night, give a static track as a
fallback;
do not require a timed chase.

Example: at night a ghost carries a lantern to an empty bridge. On the bank it vanishes. The spirit finds tracks under a
slab. By day
the human lifts the slab and finds the drawbridge mechanism. Having made a wooden part, they restore the bridge and
open a new area. The result physically changes the world, not just grants XP.

Quest variants via the same primitives: follow a route → mark an object; inspect a track → obtain a material
item; collect a fragment → activate a relic; restore a structure. Do not build a universal quest graph with
an editor in P0. A few states and conditions are enough. Rewards: recipe, seed, permanent shortcut, equipment,
journal entry. Not every ghost is an enemy. Enemies differ visually; do not rely on color alone.

### 4.1. Track system: not just following an NPC

One route — 3–5 authored nodes. The ghost serves as a living pointer, not a slow escort mission. On approach it shows
the direction; after 15–30 s it stops at an interesting point. The player can overtake it and immediately inspect the
static track. No need to keep a certain distance; no failure from the NPC's death. Once found, the track keeps a record
and a landmark. Do not reveal the exact position of every secret via a global radar. Tracks are story (mandatory
access), exploration (one-time reward), repeatable (ordinary resources with cooldown). Repeatable events do not give
unique keys and do not allow endless farming via exit/load.

| Type                | Night part                              | Day part                                        | What makes it interesting               |
|---------------------|-----------------------------------------|-------------------------------------------------|-----------------------------------------|
| Lost item           | a track leads to a slab                 | open the cache and apply the part               | visible result: a bridge                |
| Road memory         | two caravan trails                      | choose to repair the short or the safe path     | choice of cost and route                |
| Garden after sunset | find a blooming patch                   | collect ripe seeds, plant at home               | link between expedition and farm        |
| Hidden shrine       | reveal the sequence of three waymarkers | turn/repair the marked elements                 | simple spatial puzzle                   |
| Hunter's echo       | discover tracks of a dangerous creature | take an ordinary trophy from the abandoned camp | optional risk                           |
| Lost traveler       | see where the road breaks off           | place a road sign/lantern                       | permanent shortcut or decorative recipe |

Three operations are enough for most tasks: Inspect/Remember, Retrieve, Restore. Extra variants — Activate and Plant
where existing systems allow. Do not write separate code for each note. For routes, Waypoints and conditions are enough;
for quests — a simple enum/states, events and a stable ID. Tasks have a reachable goal, a clear world response, a reward
and a completion confirmation. The player should not need to retell the story to find the mechanism.

### 4.2. Expeditions, discoveries and reward choice

By day the player chooses a route based on unlocked POIs, the forecast and supplies. At night they can first take the
safe road or cut through the forest, where the risk is higher. A forewarning tells the event type and approximate area,
not the exact reward. At the Demo stage there is one short safe branch and one riskier one, both converging in the main
geography. Rewards must not be only currency: a new recipe, access to water/fencing, a convenient route, a new plant, a
lamp or a relic. Do not introduce a separate points shop for each track.

Target rhythm: one significant find per 1–2 outings; a rare find is not a mandatory wait. A mandatory track has no
random spawn chance. If the player has already seen the forewarning, after dawn the journal shows when to return; a
repeat night is guaranteed within the next cycle for a story chain. Do not tie to real dates.

## 5. First minutes and vertical slice

Start on the old road close to sunset. A wrecked cart, an old house and distant lights are visible; the player controls
the hero immediately.
Within the first 60–120 seconds (to verify) the first short night falls. Outside shelter an expressive
transformation is shown, and a ghost walks to the ruins. At the house entrance a prepared hearth can be lit without
grinding. If the player made it into
the house before night, they see the ghost outside and get a clear option to go out/take the spirit form. Do not block
movement with a cutscene.
The first night is relatively calm; one enemy encounter is possible. The goal is to get at least one mark or learn where
to look for it. At dawn the human returns; the music changes, a familiar cache opens with a recipe/bridge part in it.
First day: gather wood/stone, repair the workbench, make a garden bed or a lantern. Next night: prepare and
return to the ruins, study the track. Climax: open the gate/bridge, see the next territory. In the prototype 10–20 min
(compressed test cycles), the public demo 30–60 min to the first story goal plus free life; time does not limit
the player.

### 5.1. First session minute by minute (after minimal P0)

| Time from start | What happens                                                    | What the player can choose            |
|-----------------|-----------------------------------------------------------------|---------------------------------------|
| 0–1             | waking on the road; bridge and roof in view                     | go to the house or inspect the cart   |
| 1–2             | lantern, ready hearth, dusk warning                             | stay human or go out                  |
| 2–5             | transformation, ghost, track at the slab; short safe expedition | follow, bypass the enemy, return home |
| 5–10            | dawn, the part, gathering a few materials                       | bridge first or setting up the house  |
| 10–15           | bridge restoration; a waymarker and the moon garden are visible | explore the bank, stock up on food    |
| 15–25           | next night, first independent event choice                      | outing for a seed or home crafting    |
| 25–40           | planting, a small house upgrade, a new goal                     | continue the story or live freely     |

The timing is a staging goal, not a quest timer. With the standard 360/240 s cycle, windows shift depending on actions.
The first run is deliberately accelerated and requires neither farm nor enemy. The player must never be forced to wait
for the next morning next to a blocked object: some other available interest must exist during that time. If they missed
the first night, repeat the event; do not restart the intro. Showing the far bank before the bridge is repaired is a
promise fulfilled in the same session.

### 5.2. Game modes

One main mode, "New World", with story and freedom. A separate sandbox button is not needed for the first release: hints
can be turned off, threats weakened and optional tasks ignored. In Full, completing the story unlocks continued play in
the same world. New worlds are separate independent slots and seeds; no account required. 10/30-day challenges — Later,
separate local goals, not an online competition.

## 6. World and locations

Hybrid: fixed roads, water bodies, architectural POIs and story routes; the seed affects tree groups, rocks,
ordinary resources and optional caches. P0 is 96×96 m as the starting test area; if the old map fits well,
keep it and measure the distances. Demo is 1 region, sized by travel time, not square kilometers. Goal:
20–60 s between recognizable points, so exploration is not empty. Do not create a new generator if an authored
map + placement works.

| Region            | POIs and atmosphere                                     | New rule                                        |
|-------------------|---------------------------------------------------------|-------------------------------------------------|
| Whispering Forest | old road, house, lake, ruined bridge, ruins             | first transformation, track, bridge restoration |
| Amber Valley      | orchards, mill, village, well, small dungeon            | new crops, production, tracks of a lost caravan |
| Northern Outpost  | snowy forest, stone walls, watchtower, closed last road | cold, weather protection, final restoration     |

Dungeons are small separate scenes/areas assembled from the Dungeon Pack, not endless labyrinths. Time and forms
continue to work in them by the same rule; the daytime form is determined by world time, not local lighting. In
the first version, no shifting physical walls and no passages only for a small body size. Later, paired
interactions with predefined safe entry/exit are allowed if they do not create a trap at dawn. Verify all mandatory
paths independently of the seed.

### 6.1. Planning the world by travel time

The initial P0 is a compact area, target 96×96 m. At 4 m/s, 96 m is crossed in 24 s in a straight line, so POIs cannot
be promised 60 s apart inside this square without detours. Measure Demo goals by actual speed: main road 60–120 s edge
to edge, safe house to first track 15–30 s, second major landmark 25–50 s from the first. Approximate Demo extent
240–400 m along the long axis if measurements confirm useful density; not a mandatory size. The map is not empty but
leaves beautiful areas without resources and visual noise. Do not place an enemy or a tree on a mandatory path.

| Whispering Forest POI | Appearance                    | Gameplay goal                            | Reuse                          |
|-----------------------|-------------------------------|------------------------------------------|--------------------------------|
| Overturned cart       | road, barrels, crates         | starting lantern and direction           | Resource / Medieval            |
| House at the fork     | red roof, fire in the window  | first hearth, storage                    | building_home_A_red, furniture |
| Old bridge bank       | water, stone piers            | night track, repair                      | bridge, rocks, ruins           |
| Memory stone          | small slab with a symbol      | mark/cache                               | dungeon floor tile, decal      |
| Moon garden           | bushes, fence, glowing plants | seeds and the Verdant relic              | Forest, Crops                  |
| Abandoned cellar      | entrance by the ruins         | short puzzle and chest                   | Dungeon Pack                   |
| Road waymarker        | arch, lantern, three signs    | chapter completion, map of the next path | pillar, wall, lantern          |

At first only the first four POIs and the visible bank (P0). The cellar is optional in Demo: if there are no stable
scene transitions, make open ruins on the same map. The bridge must change the collision and the real route, not just
the mesh color. Forbid random generation in road corridors, around doors, story objects and the safe start.

### 6.2. Three regions, three gameplay tasks

**Forest (Demo):** learn transformation, home, the first route and the farm. Palette: green, warm ochre, blue-violet
night; signature sound — wind and birds, a short motif at a track. Landmarks: bridge, roof, waymarker.

**Valley (Full):** choose between a short road through the mill and a longer highway with a safe shelter. Use the same
architectural library, autumn tree variants, farm compositions. Repairing the mill unlocks processing, but not a
mandatory second production game. Roads are interconnected; restoring the second path does not reset the first. New
crops provide ready supplies for the north.

**Outpost (Full):** preparation for cold crossings, warmth in intermediate shelters, locally frozen mechanisms. Reuse
`Valley_P0` and `HeatGrid` after a compatibility check; do not carry over the old story logic. A snow shader is not
needed on the whole map. The three posts can be cleared in sequence over several game cycles, without a mandatory
perfect build. The final waymarker is visible from afar.

### 6.3. Navigation and procedural filling

The world map reveals landmarks on approach; the journal can set one active marker. Do not show a permanent arrow across
the whole world by default. Option to enable assistance in settings. Roads read through ground materials, stone edges,
lanterns and distinctive trees. For environment groups, use authored compositions "grove", "thicket", "stone ridge",
"collapsed camp", and the seed only varies instances. When editing the generator, keep its version and stable resource
identifiers; do not reshuffle an already visited map in the save. Do not build large-world streaming while the region
fits in one scene; switching regions through visible transitions and a short load is acceptable.

## 7. Day cycle, events and weather

Base cycle after the intro: day 6 min, night 4 min (dusk is the last 45 s of the day). First verify the feel and
the ability to perform a meaningful action during a night; do not lengthen the world for the sake of grind. The night
phase is not weather. Separate
schedules: one main night event and one weather profile. The start of night and dawn are explicit through lighting, UI
and audio.
Night cannot be skipped automatically without a deliberate rest. Sleep/fast-forward only in a safe place; postpone in
P0.

| Night           | Event                                                   | Risk and reason to go out                                          |
|-----------------|---------------------------------------------------------|--------------------------------------------------------------------|
| Ordinary        | 1–2 wandering enemies                                   | ordinary resources and familiar routes                             |
| Night of echoes | ghost route and track                                   | story, cache, new path                                             |
| Moon night      | blooming of a rare crop                                 | new seeds, food preparation                                        |
| Starry (Full)   | rare resource at a pre-approved point                   | valuable find, farther expedition                                  |
| Foggy (Full)    | tracks visible at a shorter distance; neutral encounter | caches, orientation risk                                           |
| Restless (Full) | increased enemy activity                                | resources, additional challenge, not a mandatory raid on the house |

P0: only the ordinary night and a guaranteed night of echoes. Demo adds the moon night. The player gets a forewarning
before the event (not
the exact coordinates of all rewards). The story night repeats even if random nights are disabled; Custom clearly states
this. Night remains night in all presets. Random events can be disabled, but not guaranteed access to story tracks and
seeds.

Weather: clear, rain, fog, snow in the northern region, blizzard there too. Factors: visibility, cold, wetness when
enabled,
growth of some crops. No mandatory daily watering; rain can give a growth bonus. Do not simulate the physics
of clouds/water, only profile, schedule, visuals and sound. Do not randomly combine all maximum threats without
a warning. With wetness disabled, the HUD does not show it. The starting shelter protects from weather if the hearth is
active
for cold.

### 7.1. Event schedule and forecast

At the start of the day, the next night opportunity is chosen from the saved seed and the story state. Weather is chosen
independently, but incompatible combinations are filtered out. An event's forewarning appears no later than the start of
dusk. A story track takes priority over a random event and is not displaced by weather. For Demo, while the moon chain
is unfinished, guarantee an available moon night at least once every three full cycles; with randomness disabled — a
separate guaranteed window. The track and ripe seeds persist in a valid state. An event must not create items outside
the boundaries of the accessible map.

| Profile  | Effect                           | Forewarning                | Content                                     |
|----------|----------------------------------|----------------------------|---------------------------------------------|
| Ordinary | basic patrols                    | ordinary sunset            | familiar roads                              |
| Echoes   | 1–2 routes; P0 one               | pale lights at waymarkers  | memory, mark, cache                         |
| Moon     | a special growth stage activates | moon and silver buds       | moonleaf, relic                             |
| Starry   | one rare object in a known area  | a bright streak in the sky | a shard for decoration or a lantern upgrade |
| Foggy    | reduced visibility range         | haze and wind sound        | an echo at a roadside camp                  |
| Restless | up to the active threat limit    | changed wind, warning      | optional challenge                          |

Do not make mandatory enemy waves every night. A night enemy is a threat on the route, not an automatic attack on the
house. Later, optional challenges are activated by the player at a relic, not during loading. P0 has no random event
schedule until the first night is verified. When sleep is skipped/the game is exited, do not regenerate the assigned
profile. Save the event ID, start/end time, target POI, reward receipt and story track state.

### 7.2. Weather as a decision, not a penalty

| Weather          | Target duration | Rule                                                            | Player action                               |
|------------------|----------------:|-----------------------------------------------------------------|---------------------------------------------|
| Clear            |         2–5 min | base conditions                                                 | travel, gathering                           |
| Rain             |         1–3 min | getting wet when wetness is active; ordinary growth bonus ×1.15 | stay home or take clothing                  |
| Fog              |         1–2 min | shorter visibility range, but landmarks and marks stay readable | follow the road, use the lantern            |
| Snow (north)     |         2–4 min | warmth consumption ×1.15                                        | plan stops                                  |
| Blizzard (north) |        45–120 s | warmth consumption ×1.5, wind and visibility                    | wait it out in shelter or shorten the route |

The multipliers are initial; do not stack several profiles uncontrollably. Dusk is not weather. Warn of severe weather
30–60 s ahead, with at least one chance to take shelter on an accessible route. Do not introduce sudden wind damage to
the house. Weather sounds and particles can be disabled/reduced independently of survival rules. Danger clarity is
ensured not by color alone: icon, text and silhouette. Do not simulate a real climate on the global map.

### 7.3. Calendar and rest

A game day is one WorldClock cycle, not real time. The journal shows the elapsed day, current phase and the forecast of
the next event; exact seconds can be hidden by default. In Full, a simple 1–2-day event calendar is acceptable. Real
seasons that replace all geometry, crops, rivers and AI are Later, not part of the mandatory game. The regions already
provide climate variety. During sleep (Demo after testing), fast-forward only in a safe place; stop on loss of
protection, an attack, a critical need or by player choice. Do not simulate dozens of fast Updates during fast-forward:
the needs/growth/fuel systems receive a consistent game delta. If safe fast-forward is not ready, keep rest without
skipping time.

## 8. Survival, combat and death

Standard default: health, food, fuel, night danger, cold in the relevant zones. Fatigue, wetness and
food spoilage are additional rules on harder presets. Food is consumed equally in both forms; hunger cannot be cheated
by transforming. Prepared food is eaten in both shapes. Basic food is available at the start; there are enough resources
to finish
even with a low harvest. Warmth is a conditional need in the northern region, not a global endless forest
timer. An active fire restores warmth, a shelter reduces wind; cold cannot unexpectedly kill the hero in the starting
valley. Resting at a safe fire restores energy if it is enabled; HP is restored by the adopted healing
system, not by switching form.

Enemies: skeleton sentry (straightforward melee with a readable wind-up) and wandering shade (a second model/variant,
not required
in P0). Daytime attack with sword/tool, night pulse with cooldown, both shapes have a dodge. Do not make a complex
soulslike or physical ragdoll. Enemies do not have to attack the house constantly; a shelter with a closed door and
light protects
from basic night threats, but is not absolute invulnerability against late optional challenges. P0 has no
destruction of buildings.

Death: the respawn point is the last safe hearth or the guaranteed start. Key items, quests,
buildings, the farm and unlocked states are kept. Part of the ordinary resources goes into one bag; loss of 0/25/40/50%
by difficulty. On
respawn, the valid form is computed from time and place. Permadeath is a separate opt-in feature later; do not delete
user files without explicit confirmation. In P0 a simplified death without resource loss is allowed if the task has not
yet
reached the corresponding system.

### 8.1. Needs: working balance model

All stats except wetness are in the 0–100 range. Time is counted in WorldClock game seconds, with no consumption during
pause/loading. Stats are shared between the two forms. P0 has only HP and the necessary mechanics that actually exist;
Standard below is the target for Demo, not a requirement to rewrite an already working slice.

| Stat      | Standard       | Initial formula                                          | Consequence                                                                 |
|-----------|----------------|----------------------------------------------------------|-----------------------------------------------------------------------------|
| HP        | yes            | max 100; ordinary healing with an item                   | death at 0                                                                  |
| Food      | yes            | −0.055/s × hungerRate; ≈33 per 10 min                    | at 0: −0.25 HP/s                                                            |
| Warmth    | in a cold zone | −0.8/s × coldRate × weather × protection; at a fire +3/s | at 0 in cold −0.4 HP/s                                                      |
| Energy    | Hard+          | −0.035/s × fatigueRate, rest +1.0/s                      | below 20: −10% speed, no input lock                                         |
| Wetness   | Hard+          | rain +0.6/s, dry weather −0.3/s, protected fire −2/s     | cold ×(1+0.005×wetness)                                                     |
| Freshness | Hard+          | shelf life from ItemDefinition, game time only           | spoiled food becomes a separate inedible item or is removed by a clear rule |

Without cold, warmth gradually recovers to a comfortable level; in the forest there must be no hidden constant drain.
Cap the total damage from needs at a test value of 0.7 HP/s; prevent NaN, negative multipliers and infinite healing. A
disabled need deals no damage and changes no parameters, its HUD is hidden, and related items keep their other useful
effects. Hunger must not force eating every 30 s. When tuning, compare travel range, number of fights, food consumption
per full cycle and the ability to return home. Example: at 4 m/s, 100 warmth and 0.8/s, the theoretical path is 500 m,
so the cold area must be tested on expedition duration, not on a nice consumption figure.

### 8.2. Combat and AI without unnecessary complexity

Combat is needed as a risk and a way to clear the path, not as a core RPG. The daytime character uses a weapon in the
cursor/input direction; the spirit has a pulse around the hero or a readable directional variant (choose one geometry
after testing). Base test: sword 18 damage, interval 0.65 s; pulse 14 damage, cooldown 5 s, radius 2.5 m and a short
push-back; dodge 2 m, cooldown 2 s. Stamina is not required in P0. A dodge does not pass through walls and does not
reset cooldown via transformation. Any invulnerability is a short, explicitly limited window, only if it already exists
or a test confirms the need.

| Enemy           | HP / hit (hypothesis) | Behavior                                                      | Source                                                 |
|-----------------|-----------------------|---------------------------------------------------------------|--------------------------------------------------------|
| Skeleton sentry | 45 / 12               | patrol → notices → wind-up 0.6 s → strike → recovery → return | KayKit Skeletons                                       |
| Wandering shade | 28 / 8                | approaches in short dashes, noticeable forewarning            | existing spirit mesh with a different silhouette, Demo |
| Stone guardian  | 90 / 20               | slow area strike, long response window                        | rock composition/ready skeleton with armor, Full       |
| Northern sentry | 60 / 14               | variant of the first AI with different speed and defense      | same rig and materials, Full                           |

Do not make an enemy type a separate system if only numbers and VFX change. Enemies have a leash, do not chase endlessly
and do not spawn on the character. P0 has one individual; later an initial limit of 2–3 simultaneously attacking. The
threat is clearly distinguishable from a friendly ghost by silhouette and animation. Combat is not required for the main
route on Cozy and with enemies disabled; required resources have a non-combat alternative. Enemy loot can stay ordinary,
with no mandatory rare equipment.

### 8.3. Death, recovery and rest

Proposed contract: death creates one bag with the chosen share of ordinary carried resources, rounded down by total
quantity with deterministic distribution. Weapons/equipment, story keys and recipes are protected. In Cozy nothing is
lost. The bag is created only after a successful transaction write; reloading does not duplicate it. If the death
position is unreachable, place the bag at the nearest valid point. Several bags are allowed on repeated deaths; do not
destroy the previous one without a clear rule. Do not punish death with loss of game days or crops. Respawn: HP 60, food
at least 35, warmth at least 50 (if applicable), short protection against an immediate repeat hit; do not hand out
farmable resources. Verify these values; the first run may use the existing respawn behavior.

Resting at a safe fire is available to both shapes. A manual save at a fire does not change the respawn point
automatically; the player chooses "Set as shelter" at a suitable active hearth. If the fire has gone out by load time,
the world does not have to light it for free: there is a guaranteed safe start for respawn. Autosaves and exit keep the
current clock and state and do not give an extra rewind opportunity. Do not create a permadeath mode until ordinary
death is stable.

## 9. Home, building and farm

The home must have meaning and beauty. P0 — a ready-made hut, restoration of the hearth and workbench, placement of one
garden bed/storage. Demo — single-storey walls/floor/door/roof on a grid with ready modules; if the modular kit
is unsuitable, the MVP builds a ready-made hut and extensions, with no promise of free house building until verified.
Full — interior,
windows, fences, paths, decor, kitchen and workshop. Do not do load calculations, multiple storeys, complex roofs or
destruction
simulation. For free building, check the footprint, object conflicts, passage availability, exit accessibility and
materials. Do not consume items on a failed operation. The roof is automatically hidden/transparent inside and does not
interfere with
control. Visual walls and outline data are synchronized. One hearth can heat a room; portable light does not
make a sanctuary. Saves and rest must not depend on complex geometry. In manual-save-at-fire mode, an accessible safe
campfire is enough, even in the open air: this is not the same as a sanctuary.

Farming: ordinary plants grow in a suitable climate, rare moon plants during a night event, northern ones with warmth.
No mandatory manual watering. At the base level, a garden bed is: Empty → Seed → Growing → Ripe → Harvested. Growth runs
on game
time, not a real calendar; in an unloaded region it is computed from elapsed game time and saved conditions;
in P0 there is one region. When warmth is insufficient, northern crop growth pauses, with no mass die-off. Harvesting
returns a seed or
a sustainable seed source, so that no dead-end situation arises.

| Crop           | Effect/purpose                            | Access                                  |
|----------------|-------------------------------------------|-----------------------------------------|
| Glowroot       | simple food, roasted product              | Demo/P0 if already implemented          |
| Berries        | renewable food                            | P0 ordinary gathering, Demo cultivation |
| Moonleaf       | night blooming, medicine                  | Demo                                    |
| Sunleaf        | infusion, healing/protection from cold    | Full                                    |
| Frost mushroom | grows in the cold biome, northern recipes | Full                                    |

Base recipes: raw berries, roasted root, stew, infusion, dried supplies (if spoilage exists). Do not use new
ingredients until they have a gameplay purpose. The forms do not require two independent economies: daytime farming
provides food
for night outings; night finds unlock new crops and upgrades. Household tasks at night are available to the human at
a protected hearth. The spirit can rest and use containers/prepared food, but not plant or build. The option to
remain human at night is a meaningful alternative to traveling, not a penalty.

### 9.1. Home as a place you want to return to

Three levels of available building, not three architectural engines. P0: a ready-made hut and a working hearth. Demo: a
base house with replaceable/addable modules, interior items, a farm. Full: a single-storey modular building, if ready
models and tests confirm it is feasible. If free building is not implemented, ready-made huts and modules must give real
layout options rather than promise a missing feature. Initial grid 1 m, scale refined against existing meshes; walls on
edges, floors on cells, furniture by footprint, 90° rotation. Placement data is primary, the model is secondary.

| Object                  | Benefit                                             | Stage                   |
|-------------------------|-----------------------------------------------------|-------------------------|
| Hearth                  | fixes Human in a closed house; warmth, cooking/rest | P0                      |
| Workbench               | tools, road parts                                   | after R06 / Demo        |
| Chest                   | prepared supplies and unloading                     | Demo                    |
| Garden bed              | plants and the home cycle                           | Demo                    |
| Bed/rest spot           | energy, optional sleep                              | Demo/Full               |
| Table, chair, shelves   | appearance, not a mandatory buff                    | Demo                    |
| Wall, door, floor, roof | layout and protection                               | Demo with ready modules |
| Lantern, path, fence    | light and decoration                                | Demo/Full               |
| Cooking pot             | dishes for expeditions                              | Demo                    |
| Stone hearth            | larger fuel reserve, fewer manual operations        | Full                    |
| Drying rack             | food preservation on harder modes                   | Full                    |
| Garden arch, flags      | personalization via rewards                         | Full                    |

For a room: a bounded flood-fill from the floor cell by cell to the boundary; prevent infinite traversal; recompute only
when walls/doors/roof change, not every frame. The door frame counts as outline for the form; the door state is separate
for enemy navigation. Floor and roof must cover the protected area. If a room has no roof or is open to the world
through a missing wall, sanctuary turns off and the HUD explains why. Show a preview "Shelter ready / roof missing /
hearth out". When building, check that the player is not locked in a cell; do not allow dismantling a mandatory path. In
P0 an authored footprint, not flood-fill.

Fuel: the starting hearth lights for free/with a ready kit. After testing, target wood consumption 1 wood = 120 game
seconds at ×1; capacity 5 units, can be topped up in advance. In Cozy, consumption ×0.7. An upgraded hearth increases
capacity and efficiency without requiring separate logistics. For renewable wood, provide branches even when ordinary
trees are depleted. A permanent story fire must not be put out in a way that removes a mandatory access point. Severe
weather does not arbitrarily put out the home fire; outdoor campfires may work worse by pre-known Full rules.

### 9.2. Farm: short activities and a useful result

The plantation does not simply replace food gathering. An ordinary bed gives supplies, a moon bed a reason to go out at
night, a northern bed a purpose for heating. Growth state 0..1; visuals in 4–5 stages (use the actual
`Nature Crops Pack` from the registry, verify the stages in the archive, do not assume Ultimate Crops). In P0, do not
rebuild the farm system. After R06, test with one root; further plants are added via one definition. Base formula:
progress += worldDelta × growthMultiplier × climateFactor / growthSeconds. No growth while paused or with the
application closed; when unloaded, elapsed game intervals count only under known conditions. If there is no weather/fuel
history, safely freeze dependent crops and show the rule explicitly instead of a free harvest. For ordinary crops,
computing by elapsed time under a constant climate is allowed. Do not simulate an offline factory.

| Crop                                 | Time/condition                   | Harvest                       | What it unlocks           |
|--------------------------------------|----------------------------------|-------------------------------|---------------------------|
| Glowroot                             | 360 s                            | 2 roots + 1 seed              | food and stew             |
| Berry bush                           | 300 s repeating                  | 2–3 berries, the bush remains | quick supplies            |
| Moonleaf                             | 480 s + an available moon window | 2 leaves + 1 seed             | healing infusion          |
| Sunleaf                              | 540 s, ordinary climate          | 2 leaves + 1 seed             | protection from cold      |
| Frost mushroom                       | 420 s, cold/shade                | 2 mushrooms + 1 spore         | northern food             |
| Warmth-loving variety (Full, option) | 540 s, warmth                    | 2 fruits + seed               | greenhouse at the outpost |

The numbers are calculated for a 600 s cycle and are being tested. Moon condition: growth proceeds to the bud phase;
after a suitable night begins, ripening completes; the ready harvest does not vanish at dawn. The spirit discovers a
wild crop and remembers it, and the human collects the seeds in the morning. Replanting must work without an endless
hunt for a rare night; with random events disabled there are guaranteed windows. Ordinary berries are available at the
start. The harvest does not turn into a penalty for not logging in. If the last seed is eaten by mistake, a sustainable
source is available (another wild bed or a guaranteed bush). Harvest bonuses do not reduce the guaranteed seed. Do not
introduce mandatory fertilizers, watering, diseases, genetics or pests until demand is confirmed.

### 9.3. Cooking and expedition gear

Cooking creates a choice: take raw food now or prepare more efficient supplies. A simple operation at the hearth/cooking
pot, no mini-game. Recipes are visible from unlocked ingredients. Cooking time 1–3 s, cancellable before confirmation;
input items are deducted exactly once; the output goes into the inventory or a guaranteed container if there is no
space. Do not consume ingredients on a placement error. Food has a clear purpose: restore food, health or temporarily
protect from cold. Passive effects of the same type refresh duration rather than stack endlessly. For exact application
see §22.

## 10. Crafting, quests, long-term progression

Resource base: wood, stone, fiber, resin, berries, seed_root, root_food, road_fragment. Ordinary gathering in 0.3–1.2 s
or
with a tool, no mini-games. Simple prices for P0: hearth repair 2 wood + 2 stone, workbench repair 3 wood + 1 stone,
garden bed 2
wood + 1 fiber, bridge/gate 3 wood + 2 stone + a unique item from a found cache. Initial help:
guaranteed fuel and branches near the shelter; do not make the player farm in the first minutes. The numbers are test
values and can be
adapted to the actual old ItemDefinitions. Keep stable IDs. The demo has about 10 resources and 15–20
items/recipes; Full targets 25–35 resources and 45–70 recipes if proven useful. Progress: restore
the home → first track → find a recipe → equip yourself/upgrade the lantern → open a new path → new crops/forms →
restore the roads → finale → free life. No daily mandatory activity or live service.

Quests are a short journal of finds: "Tracks lead to the old bridge", "Inspect the roadside stone by daylight", "Restore
the bridge mechanism". A reward for discovery, not 20 meaningless repeats. Long dialogues are not required. 3–5 short
goals
in Demo, 12–18 meaningful chains/finds in Full (hypothesis). The player chooses the pace. Additional challenges: 10/30
days, crop catalog, relic collection, rare night events. Do not require mandatory farming after the finale.

### 10.1. Long-term growth without levels for the sake of levels

| Stage            | Goal                                  | What changes after it                        |
|------------------|---------------------------------------|----------------------------------------------|
| First 1–2 days   | home, bridge                          | a clear safe route                           |
| 3–5 days         | workbench, first farm, lantern        | stable supplies and convenience              |
| 5–8 days         | moon relic, improved tools            | night exploration is more productive         |
| Chapter II       | mill and roads                        | fewer trips for raw materials, a new highway |
| Chapter III      | northern kit and intermediate hearths | long expeditions, story completion           |
| After the finale | almanac, decor, personal goals        | freedom and completeness                     |

The timings are rhythm targets, not requirements to wait for a specific day. Tool upgrades raise efficiency (for
example, 1.0 → 1.4) without making all old resources useless. The lantern increases visibility and track readability but
does not fix Human outdoors. A backpack adds a few slots, not an endless inventory. Road relics unlock recipes/abilities
through action, not a separate currency and not RNG loot boxes. The base kit allows completing the mandatory story.
Night resources must have a daytime use; daytime crafting prepares the next night.

### 10.2. Journal, almanac, caches

The journal is split into active tasks, found places and memories; the almanac (Full) stores unlocked plants, creatures
and relics. Do not show grey pages of dozens of unknown DLCs. Finds give a permanent result: a recipe, furniture, a
cultivable variety, a restored road. Repeatable caches give ordinary consumables and do not bloat the mandatory quest
list. For fans of self-directed exploration, the automatic marker can be removed, but the landmark record remains. Do
not make NPC trading, pets, a full money economy and daily gathering quests mandatory systems. If a wanderer appears
later, an exchange via a small window is enough, without a dialogue tree.

### 10.3. Quest chains — an example of full content

| ID (design)          | Chapter | Actions                                            | Reward                                   |
|----------------------|---------|----------------------------------------------------|------------------------------------------|
| Q01 Lost Crossing    | I       | night track → slab → part → bridge                 | the far bank                             |
| Q02 Moon Garden      | I       | moon garden → seeds in the morning → first harvest | infusion recipe, Verdant (after testing) |
| Q03 Waystone         | I       | sign on the road → restore the waymarker           | map of the next path                     |
| Q04 Empty Cellar     | I       | find the key by the track → open the cellar        | chest/decor recipe                       |
| Q05 Missing Caravan  | II      | two trails → inspect the track → choose the repair | short/protected highway                  |
| Q06 Silent Mill      | II      | find the part → restore the mill                   | food processing                          |
| Q07 Old Orchard      | II      | the gardener's track → collect seeds               | a new crop                               |
| Q08 Stone Seal       | II      | restore the seal → challenge                       | Stone                                    |
| Q09 Abandoned Camp   | II      | find the camp, clear the passage                   | map of the north                         |
| Q10 Frozen Post      | III     | prepare warm food → first post                     | northern checkpoint                      |
| Q11 Warden's Circuit | III     | night round → daytime waymarker repair             | safe crossing                            |
| Q12 The Last Road    | III     | connect the last path → dawn                       | finale and free life                     |

Q01 is the only mandatory quest of R04. Q02–04 are Demo candidates. The rest are Full; some can be cut without losing
the story if connectivity is preserved. A mandatory quest has no requirement for a random drop, high difficulty or DLC.
Q02 and Q08 give alternative forms; the main route does not depend on unlocking them. Physical changes to the bridge and
waymarker persist. States and localization keys are stable. If the journal gets a new entry on load, do not replay the
reward and do not show the intro hint again.

## 11. UX, story texts, sound

HUD: HP, active needs, time of day/forecast, form icon, a hint explaining why an action is impossible. Before night,
the warning "Dusk. Outside shelter, your shape will change." At night by the house: "The hearth holds your shape"; on
leaving, "In the dark
the shell will fade." After transformation: "You see tracks you did not see by day." If the player tries to build as the
spirit: "Working
with tools requires human shape." At a mark: "Remember the track." At dawn: "The mark remains. Return here
by daylight." Daytime cache: "Someone hid this before the roads were closed." Finale: "At last, they found their way
home." Do not show a hint again on every switch; do not block control; danger takes priority.
Keep the story in en/ru/uk localization keys; do not mix the new canon with old lines. Do not translate all
texts in advance before the game design stabilizes. Example en: “At nightfall, your human form fades outside shelter.”;
uk: «З
настанням ночі поза укриттям твоя людська подоба зникає».

Audio: daytime forest — occasional soft compositions and birds; home — warm music and a quiet fire; night — wind, rare
notes,
spatial sounds; ghost — a short original motif of a few notes (do not copy Feel The Snow). On shape
change, a smooth transition of the atmosphere layer, one short sound and a visual dissolve, without constantly changing
music on
entering/leaving. The ghost has a visual route indication, so a player without sound does not lose the quest. Use CC BY
music
with attribution; do not publish third-party tracks as our own OST. Settings for Master/Music/Ambient/SFX/UI and
flash/shake intensity, readability and color contrast. The camera is fixed at an angle; on occlusion, simplified
hiding of obstructing trees/roofs.

### 11.1. Interface and visual readability

Minimal HUD: HP and active needs at the left/top, the form and a small phase indicator; quick slots at the bottom; next
to an object, an E/assigned-key hint; separate windows for inventory, building, journal, map. Do not require holding the
mouse to read an important goal. New World menu: name, difficulty, short description, an advanced rules button. Settings
are separate from World Rules. When the spirit is selected, the tool-ban hint is not repeated on every click; the
explanation is available in the context of the action. The inventory keeps its order and hotbar slots on form change.
Inactive tools do not disappear — they are dimmed, and the tooltip explains why.

Proposed keys (check the existing EmberInput, do not break current bindings): WASD, mouse for direction/selection, E
interact, LMB attack/action, Left Shift dodge, Space spirit pulse, Tab inventory, B build, J journal, M map, Esc pause.
Transformation at the hearth via an explicit context, not a global unconditional button. Gamepad — Later, with actual
Input System support; do not advertise Steam Deck without verification. Use UI Toolkit and existing Alegreya Sans and
Cormorant SC. Check long localized strings at 1280×720 and 1920×1080, UI scale 80–150% as a hypothesis. State contrast
not by color alone. Inventory and difficulty menus are accessible from the keyboard. Do not block important actions with
a long animation.

### 11.2. Art direction on already available assets

| Element | Current source / rule                                                                                  |
|---------|--------------------------------------------------------------------------------------------------------|
| Human   | `Rogue_Hooded` (ArtLab), Generic Rig, do not replace with another rig without reason                   |
| Echo    | `Ranger`, material `M_Roads_Ghost`, outline/bright core, not transparency to the point of invisibility |
| Spirit  | existing mesh, three material and form variants, keep the shared capsule                               |
| Forest  | KayKit Forest, tree groups, size by height                                                             |
| House   | `building_home_A_red`, check the interior and accessibility; do not assume ready walls                 |
| Bridge  | `bridge` and ruins, real collision and two states                                                      |
| Enemies | Skeletons with Rig_Medium, already available animations                                                |
| Plants  | local Quaternius Nature Crops, palette adapted to KayKit                                               |
| UI      | existing fonts and Kenney, own colors and consistent icons                                             |

Reference colors: day #78956E / #C4AE75, home #C99153 / #F3C77E, night #28384B / #6D9FB4, spirit #AEDBE8 + amber core
#F4BB64. Verify on real frames; do not copy colors into materials without lighting context. R01 already revealed weak
ghost contrast, a small track and an olive sunset — fix exactly these problems first. Show three comparable frames: day
by the house, form transition, track at the slab at night. The track reads from the normal camera at 720p without zoom
and does not look like a HUD button. The ghost is separated from stone by an outline/contrasting background; avoid
constant bright full-screen Bloom. Small glowing particles must not hide an enemy. The day and night forms share a
core/symbol so they are not perceived as a change of hero. Do not mix texture styles and do not generate dozens of
arbitrary models.

### 11.3. Music direction and sound plan

Use the existing `AudioService`, `AudioCue`, `MusicScheduler`, not a second AudioManager. First choose 2–3 tracks from
the local library after checking individual licenses and listening. The candidate `sb_midvinter.mp3` is listed in the
source registry as verified CC BY 4.0; the rest are VERIFY PER TRACK. Do not claim a track fits artistically until it
has been heard in the scene. A daytime composition of 60–180 s between pauses as decided by the Scheduler; a calm layer
at home, wind sound and a rare motif at night. Do not restart the music on entering/leaving the shelter. A short
original cue for an echo appearing (a few notes/a bell from a permitted source) and a transformation sound, so the
player recognizes the event. The cue is not the only information channel. Ambient: forest, fire, rain, northern wind. A
separate AudioMixer for Master/Music/Ambient/SFX/UI; if one is already set up, use it. Smooth crossfade 1–3 s; do not
overlay two full compositions for a long time. Frequently repeated actions have 2–3 SFX variants where available. Night
footsteps must not drown out an enemy warning. With music turned off, gameplay remains fully understandable.

### 11.4. Technical art pipeline

Do not re-import all archives. Use `Assets/ThirdPartyAssets` and project prefabs in `_Project`. New models from existing
families, one palette and scale. Icon generation — a shared orthographic render, transparent background, equal margins,
128/256 px, checked at the actual slot size. A small Editor Tool only if the operation repeats. Keep generation
parameters, sources and license. Do not generate static meshes on every run. For each object: stable ID → prefab →
definition → icon → localization → source/license → in-game check. Do not use NOT VERIFIED in a distributed build.
ArtLab and real-scene captures must differ from the references; do not substitute them for Unity work.

## 12. Presets and the custom world panel

| Rule                        | Cozy     | Standard | Hard     | Merciless      |
|-----------------------------|----------|----------|----------|----------------|
| Transformation              | Yes      | Yes      | Yes      | Yes            |
| Food                        | no       | yes      | yes      | yes            |
| Energy/wetness/spoilage     | no       | no       | yes      | yes            |
| Enemy damage                | 0.65     | 1        | 1.2      | 1.4            |
| Cold consumption multiplier | 0.65     | 1        | 1.2      | 1.4            |
| Day/night, s                | 420/180  | 360/240  | 330/270  | 300/300        |
| Resource yield              | 1.5      | 1        | 0.9      | 0.8            |
| Manual save                 | anywhere | anywhere | anywhere | at a safe fire |
| Death loss                  | 0%       | 25%      | 40%      | 50%            |

Custom: tabs Survival (food, fatigue, wetness, spoilage, cold, fuel, consumption), World (day length, weather
frequency, fog, blizzards, ordinary event frequency, seed), Combat (enemies, frequency, damage, max attackers), Farming
(harvest, growth, resource regeneration), Saves (autosave frequency, manual save, losses, opt-in permadeath later),
Assistance (hints, markers). Form change is the central rule, not a difficulty toggle; risk reduction is achieved
through enemy and weather settings. Mandatory story tracks are kept even if ordinary events are Off. Seed only at
world creation. Settings are serialized in the world snapshot; changing a preset does not overwrite old worlds. P0 only
Standard; Demo Cozy+Standard+limited Custom; Full all approved. When a need is disabled, hide its HUD and
exclude its effects. Autosave on exit regardless of manual save mode. The numbers in the table are starting values for
playtesting. Accessibility settings do not affect difficulty.

### 12.1. Full rules panel (target parameters)

The values below are a single extended preset specification; matching rows of the previous table are kept. P0 has only
the existing/Standard profile without a new panel; Demo implements only what is marked and available, Full the rest
after verification. All multipliers are stored in the world snapshot, not read dynamically from an updatable preset
asset.

| Key                   |     Cozy | Standard |     Hard | Merciless | Range / stage              |
|-----------------------|---------:|---------:|---------:|----------:|----------------------------|
| daySeconds            |      420 |      360 |      330 |       300 | 180–900 / Demo             |
| nightSeconds          |      180 |      240 |      270 |       300 | 120–600 / Demo             |
| hungerEnabled         |    false |     true |     true |      true | bool / Demo                |
| hungerRate            |      0.7 |        1 |     1.15 |       1.3 | 0.5–2 / Demo               |
| fatigueEnabled        |    false |    false |     true |      true | bool / Full                |
| fatigueRate           |      0.7 |        1 |     1.15 |       1.3 | 0.5–2 / Full               |
| wetnessEnabled        |    false |    false |     true |      true | bool / Full                |
| spoilageEnabled       |    false |    false |     true |      true | bool / Full                |
| spoilageRate          |      0.7 |        1 |     1.15 |       1.3 | 0.5–2 / Full               |
| coldEnabled           |     true |     true |     true |      true | bool / Full                |
| coldRate              |     0.65 |        1 |      1.2 |       1.4 | 0.5–2 / Full               |
| fuelRate              |      0.7 |        1 |     1.15 |       1.3 | 0.5–2 / Demo               |
| enemyEnabled          |     true |     true |     true |      true | bool / Demo                |
| enemyDamage           |     0.65 |        1 |      1.2 |       1.4 | 0.5–2 / Demo               |
| enemyFrequency        |      low |   normal |     high |      high | off/low/normal/high / Demo |
| simultaneousAttackers |        1 |        2 |        3 |         3 | 1–4 / Full                 |
| resourceYield         |      1.5 |        1 |      0.9 |       0.8 | 0.75–2 / Demo              |
| resourceRegen         |     1.25 |        1 |      0.9 |       0.8 | 0.5–2 / Full               |
| cropGrowth            |     1.25 |        1 |     0.85 |      0.75 | 0.5–2 / Demo               |
| cropYield             |     1.25 |        1 |      0.9 |       0.8 | 0.75–2 / Full              |
| weatherFrequency      |      low |   normal |     high |      high | off/low/normal/high / Demo |
| fogEnabled            |     true |     true |     true |      true | bool / Demo                |
| blizzardFrequency     |      low |   normal |     high |      high | off/low/normal/high / Full |
| randomNightEvents     |   normal |   normal |   normal |      high | off/low/normal/high / Demo |
| manualSaveMode        | anywhere | anywhere | anywhere | safe_fire | enum / Demo or Full        |
| autosaveSeconds       |      120 |      120 |      120 |       120 | 60–300 / Full              |
| deathDropPercent      |        0 |       25 |       40 |        50 | 0–50 / Demo                |
| questHints            |     true |     true |     true |      true | bool / Demo                |
| questMarkers          |     true |     true |     true |      true | bool / Demo                |
| permadeath            |    false |    false |    false |     false | Later, opt-in              |

Fixed rules: transformation, preservation of mandatory quests, access to story tracks, seeds and keys; they cannot be
disabled in Custom. `seed` and the generation version are set at creation. Frequency `off` removes only optional events;
`enemyEnabled=false` takes priority, attacks and spawning are disabled safely, and mandatory chain rewards do not
require kills. Resource yield multipliers apply to ordinary drops, not to a unique part/guaranteed seed; fractional
quantities use deterministic probabilistic rounding with a minimum of 1 for a mandatory source. A preset is not a
separate save format. When any rule is changed manually, the label becomes Custom. Changing the preset requires
confirmation and shows the changed fields. When a need is disabled/enabled, keep the previous value (on first enable —
comfortable) and recompute the HUD; do not heal HP. A cycle length change applies from the next full day so as not to
trigger a repeat dawn event. A weather frequency change applies at the next profile selection, without resetting already
granted rewards. Changing the seed after creation is forbidden. Permadeath (Later) does not delete the file but marks
the world as finished and keeps a backup. Do not enable it by default.

UI: tabs "Survival", "World and weather", "Enemies", "Resources and farm", "Saves", "Assistance". A short explanation of
each rule and a summary of the difficulty. Hide settings unsupported by the current version instead of showing
non-working toggles. For complex combinations, test the boundaries and pairs (no enemies + Hard, no weather + north, no
random nights + moon garden, save at fire + hearth out). Do not promise perfect balance of all combinations; initial
values are easy to adjust via configuration.

## 13. Saves and technical invariants

One PlayerRoot, one authoritative model for health, items, clock, location, equipment, spirit state; forms are
presentation + capabilities. Save the time, the active/chosen shape and chosen state, active hearths,
markers, rewards, events, crops, buildings, opened roads, seed, preset. On load, reconcile the form with the clock and
zone; do not replay the transformation as a reward; if the position is invalid, return to a known safe
point. Do not silently change GUIDs/IDs or the data path. Migrate old dev saves only with reasonable compatibility;
otherwise
backup + a separate dev namespace and an explanation. Demo → Full transfers compatible progress from the same region;
Full →
Demo is not required. A missing DLC safely blocks loading of the corresponding area and keeps the original data. Do not
consider Cloud working without Steam tests.

### 13.1. Data, operations and world saving

Use the current architecture; the original report names `PlayerController`, `EmberInput`, `Inventory`, `PlayerVitals`,
`WorldClock`, `HeatGrid`, VContainer. Names of new types are tentative, not a requirement to create a parallel
architecture. A single form state provides capabilities; all interactions check them before the transaction.
`FormVisualProbe` remains an ArtLab tool; the working PlayerRoot is driven by the clock/shelter, not a debug key. Save
`worldId`, `schemaVersion`, `contentVersion`, `worldSeed`, `generationVersion`, `edition`, `regionId`, position, time,
chosen form/state, needs, inventory/equipment, active cooldowns, hearths, built objects, quest flags, received rewards,
events and settings. Stable IDs instead of scene names or array indices; do not change existing IDs without a migration
map.

On save: a consistent snapshot at a safe point, temp file → verification → atomic replace as far as the file system
supports it, previous valid file as `.bak`. On load: version check, backup fallback with a warning. Do not discard
unknown DLC fields without migration. Do not overwrite a newer incompatible save. A separate Roads namespace; do not
touch the old `Saves/P0/valley.json`. On Demo import, create a copy in Full; do not modify the source. A form change
during a save serializes the logical state, not the intermediate VFX state. A unique reward is written in the same
operation as the quest change. If the inventory is full, keep the reward in a cache until it is successfully received.
The bridge and its flag do not diverge after a failure. Pause does not consume time; do not allow regeneration and
repeat drops via loading.

### 13.2. Performance and tools

Do not move to ECS/DOTS, do not upgrade Unity 7000.0.0a23 or URP for the sake of this GDD. Check the real build and
packages; do not promise alpha-version compatibility. An engine upgrade is a separate decision after a reproducible
baseline. Activate the heat grid in the relevant biome, update weather and farm timers centrally/with a reasonable step,
do not create thousands of Updates. Pooling for frequently created effects only after measurements. Limits of active
lights, shadows and particles are determined by the Profiler; target 60 fps at 1080p on the target configuration, not a
guaranteed value. Record CPU/GPU, settings, frame time, spikes on load and save. Debug HUD: phase, form, sanctuary,
current event, quest state, seed, time; Development only. Use the actual systems. Keep a fixed seed/camera angle for
screenshot comparisons. Do not add a second DI, Input, Audio, UI or Save system for the sake of new names.

## 14. Release and scope limits

| Stage   | P0                           | Demo                | Full                               |
|---------|------------------------------|---------------------|------------------------------------|
| Region  | 1 test area                  | 1 full              | 3                                  |
| Forms   | Human/Spirit, Ember baseline | + Verdant           | + Stone                            |
| Nights  | 2                            | 3                   | up to 6                            |
| Enemies | 1                            | 2                   | 4–6                                |
| Crops   | 0–1                          | 2–3                 | 4–6                                |
| Home    | authored                     | expandable          | expanded                           |
| Quests  | 1                            | 3–5                 | 12–18                              |
| Goal    | 10–20 min                    | 30–60 min + sandbox | a complete story and free survival |

The proposed limit for the first experiment is 20–40 hours, including integration and verification, if the base systems
exist; not
an estimate of the full project's implementation time. The main version at $12.99–14.99 is a testable price hypothesis,
not a revenue
forecast. A separate Demo Steam App ID, one Unity project, two build profiles, a separate content set; the first region
of the shared world, no timer. The save can be imported after purchase. The Demo does not reveal the finale. Steam Next
Fest after
a quality demo; recheck the exact requirements before release. The full game must be complete; DLCs do not
fix deliberately cut features. Do not build DLC infrastructure before a stable foundation.

### Possible DLC (after commercial confirmation)

1. The Roots Below — underground roads, a mushroom farm, glowing tracks, a new route between regions. Reuse
   of Dungeon and nature; one new mechanic — tracks on crystals. First candidate.
2. The Sleeping Canopy — forest gardens, vanished gardeners, rare night crops, new decorations and restoration
   of an ancient greenhouse. One new system — neighboring of specific crops, if the base farm is engaging.
3. Beyond the Frozen Sea — northern islands, lighthouses, blizzards and ghost caravans on the ice. The spark's warmth
   and the stone form
   get more use; ordinary crossings via authored points (no ship physics).
4. Land of Fire — reserve, not a promise. Overheating and a volcanic biome require separate balancing; postpone until
   there is demand.
   Each expansion is self-contained relative to other DLCs and requires only the base game. It adds a small
   complete story and content, not mandatory base mechanics. Free updates — fixes, quality,
   balance and general technical improvements. Commercial verification: actual sales, reviews, activity and development
   cost, not a notional percentage of buyers.

### 14.1. Organizing Demo, Full and DLC

One repository, one version of the gameplay systems, two reproducible build profiles (if the mechanism already exists,
use it). A separate Steam App ID for the demo, linked to the main App ID; the concrete IDs are filled in by the owner
after the products are created; do not invent them. Until then, local runs do not require Steam. The Demo contains the
starting valley and its complete loop and saves after reaching the bridge/waymarker. The player is not limited by a
timer and can stay and build, but the transition to the next region shows an unobtrusive explanation and a link to the
full game page only on action. Do not load Full-only scenes and content from the Demo: check the scene list, Resources,
prefab dependencies and catalogs, if applicable. Do not introduce Addressables only because of an anticipated DLC. Save
compatibility only with a verified schema: Demo export/Full import with a copy, tested at all points of the story chain.
Connect Steam Cloud after local saves; do not split conflicting files without a strategy. Testing Steam ownership and
offline scenarios is a separate stage with real App IDs.

Full: three chapters, the full set of core mechanics, free life after the finale. Price candidate $12.99–14.99; check
similar games and quality before release. DLC — only after demand and verification of commercial effectiveness; do not
develop in advance. Each expansion has its own region/content ID, localization, at least one complete chain, 1–2 new
uses of old systems, and no ability required for the main game. Possible delivery via a separate depot/package; the base
catalog must not directly pull all DLC content. Separate installed/owned/available states; when a DLC is unavailable, do
not destroy items and progress, warn and offer a safe entry point without overwriting the original save. Do not assume
the Steam API protects against every bypass; do not build homemade DRM.

Release steps (a plan, not verified current platform conditions): main game page, real screenshots, a two-forms trailer,
demo, tests and feedback, a suitable Next Fest, base release, patches, then DLC evaluation. Check the current official
rules before
publishing: https://partner.steamgames.com/doc/store/application/demos ; https://partner.steamgames.com/doc/store/application/dlc ; https://partner.steamgames.com/doc/features/cloud ; https://partner.steamgames.com/doc/marketing/upcoming_events/nextfest .
Do not treat wishlists as a sales forecast; do not promise revenue. Check the availability of the name, licenses,
credits and the AI-content disclosure, if applicable. Do not use third-party music tracks as our own sold OST.

### 14.2. Concrete DLC proposals (not commitments)

| DLC                   | Minimal new mechanic                                        | Gameplay chain                              | Benefit at home                     | Assets / risk                                  |
|-----------------------|-------------------------------------------------------------|---------------------------------------------|-------------------------------------|------------------------------------------------|
| The Roots Below       | track resonance on a crystal: activate 2–3 points           | find a vanished miners' path, open the exit | mushroom beds, lamps                | Dungeon, crystals; underground navigation risk |
| The Sleeping Canopy   | neighboring of two crops as a bonus, not mandatory genetics | gardener's track → restore the garden       | new varieties, greenhouse and decor | Forest/Crops; farm expansion risk              |
| Beyond the Frozen Sea | choosing a protected route between lighthouses              | caravan → lighthouse lights → island road   | northern gear                       | Valley/HeatGrid, ruins; no ship physics        |
| Land of Fire          | overheating as a mirrored climate parameter                 | find shade/shelter → restore the road       | durable materials, decorative fire  | new materials/geometry; high risk, Later       |

Each DLC is verified with a self-contained short session. Do not add a mandatory new character, a separate campaign with
a different inventory or new needs to the base world without a setting. Notional prices of $5.99–7.99 and a scope of
1.5–4 h are only commercial hypotheses, not a promise. Free patches fix base features; paid expansions must not sell
fixes or the completion of the main finale.

## 15. Main risks and selection criteria

Night form risk: the player feels their tools were taken away. Check: can they choose a useful activity in the shelter
or outside it on their own? Track risk: it is just boring NPC following. Check: is there a route choice and a daytime
decision with
a visible result? Graphics risk: stock KayKit without a distinctive image. Check: are a frame of the two forms, the
house at sunset and
a ghost on the road recognizable without text? Building risk: a free editor is too expensive. Check: a ready-made hut
already gives the shelter meaning; expand only after it. Do not add new biomes before these questions are checked.

Playtest with 5–8 external players as qualitative research (not a statistical forecast). Ask without prompting: why
did the shape change, what is the hearth for, what can be done at night, what do they want to do the next morning? Count
who on their own found at least
one track, returned by day and understood the reward. Note control losses, save bugs, boredom. The goal is to play one
more
night by choice, not because a quest forced it. If it does not work, simplify the form/route/restrictions before
expanding
the project. Gameplay numbers, prices and names are hypotheses, not confirmed results.

## 16. First experiment — road, house and bridge

The main P0 question is whether the player wants to return at night to a familiar road because in spirit form they can
discover its
past. Danger and household tasks support this choice. Until the first end-to-end run, one shelter,
one track, one cache and one bridge are enough. The two night types from §7 are the upper bound of P0. In the first run,
the night
of echoes is guaranteed and repeats until the track is found.

| Moment | Player action                                                                                            | World response                                                                                                                |
|--------|----------------------------------------------------------------------------------------------------------|-------------------------------------------------------------------------------------------------------------------------------|
| Sunset | Notices the house and the ruined bridge, restores the hearth from supplies by the house                  | The hearth gives a clear option to spend the night as a human                                                                 |
| Night  | Goes out to the bridge or takes spirit form at the hearth. Notices the traveler or the track at the slab | The track stays at the slab even after the traveler leaves. The spirit remembers the place; the journal shows the next action |
| Dawn   | Returns to the slab as a human and takes out the crossing part                                           | The night record becomes a daytime goal. Interacting with the cache again keeps the already granted result                    |
| Day    | Installs the part and repairs the bridge                                                                 | The bridge becomes passable in both forms. The new bank is visible in advance and reachable within this run                   |

For the first experiment, it is proposed to light the prepared hearth for free or to place the whole repair kit
nearby. Both options from §5 and §10 test access to shelter. Start with the prepared hearth if gathering materials
delays the encounter with the track. The first night can be skipped in favor of the house. On the next suitable night
the track
is available again. A night spent as a human gives time to gather materials available in the shelter or to use
the workbench if it is already connected.

Quest states — "track available", "place remembered", "part obtained", "bridge restored". Before the track is
discovered,
a daytime inspection of the slab gives a short hint about its purpose. After discovery, the record keeps the goal and
the landmark. On
dawn, death or load, the route starts from the current quest state. The key part is kept on death.
When materials are short, the repair remains available and shows what is missing. Deducting materials and opening the
passage
are performed as one operation.

Food, the enemy, the workbench and the garden bed from §5, §8–10 are added after the "track → cache → bridge" run if
they help verify
a specific player choice. The first run uses one profile with an accelerated intro. A separate experiment with
day length is needed before fixing the numbers from §12. The new profile and save use The Forgotten
Roads data.

## 17. Proposals for the next version

### Demo — the first evening after the bridge repair

On the far bank, moonleaf grows by a ruined road waymarker. By day the human sees a garden bed and a place to restore
the waymarker.
At night the spirit learns when the plant opens and remembers its location. In the morning the human collects the ripe
seeds and plants
them at home. Blooming changes the moment of ripening, and the ripe plant stays available after dawn. The first harvest
gives
seeds for the next sowing and an ingredient for a healing infusion. Ordinary food is available regardless of moon
events.

Check: the player can say in advance why they go out at night and apply the find at home. Start with one crop, one
garden bed and one clear forewarning. Verdant detects the plant earlier. The value of the bonus is checked
after the base spirit successfully completes the same chain.

After the first repair, the house can be improved with two small modules. Storage allows stocking materials in advance
for
daytime work. An extension with a workbench gives the human an activity during a skipped outing. Test free
building after the playtest shows that players use the shelter by their own choice.

### Full — three ways to restore a road

| Region            | What the spirit learns at night                                                        | What the human does by day                                        | Long-term result                                                 |
|-------------------|----------------------------------------------------------------------------------------|-------------------------------------------------------------------|------------------------------------------------------------------|
| Whispering Forest | Finds the place where the traveler left the bridge part                                | Repairs the crossing                                              | Opens a new path                                                 |
| Amber Valley      | Finds where the caravan turned off the road and which waymarkers lost their connection | Clears the old highway or restores the short crossing by the mill | Chooses a convenient permanent route to the settlement           |
| Northern Outpost  | Sees the sequence of the warden's round and learns which posts can still be connected  | Prepares an intermediate shelter and restores the waymarker link  | Shortens the cold crossing, then opens the road to the travelers |

Quests use the shared operations "remember", "find", "restore". The difference between regions comes from the daytime
decision: open a passage, choose a route or prepare a long crossing. For Amber Valley it is first enough
to check two routes with different distances and costs on paper. For the outpost, one can assess whether part of
the winter valley geometry fits one cold crossing with a shelter. The story passage works with the base spirit and with
random events disabled.

### What to decide after the playtest

- If players lose the track at dawn, compare a landmark in the journal and a map mark. Start with one method and check
  self-directed return.
- If players wait out the night, check whether they notice the track and understand its benefit. First shorten the path
  and
  show an available goal. Then measure whether the enemy adds an interesting decision.
- If players go out every night and ignore the house, check whether the human's night time is useful for preparing for
  the next day.
- If the bridge feels like the end of the tutorial with no reason to continue, let the next goal be seen from the bank
  and check
  a voluntary second outing.

## 18. Design change log

- 2026-12-05. The Forgotten Roads 0.5 becomes the current design. The winter valley remains the technical basis for
  reusing mechanics.
- 2026-12-05. Added a verification plan for the first cycle and hypotheses for Demo and Full. Playtest results and
  agreed
  rule changes are recorded here after verification.
- 2026-12-05. The GDD combines design, status, queue and asset registry. The R02–R03 numbering follows the migration
  plan: a shared
  hero and form capabilities, then the clock and shelter.

- 2026-12-05. Edition 0.6: expanded chapters, progression loops, transformation rules, night events, farm, home,
  balance, difficulty, content and release. P0 and R01–R06 are kept. New parameters are target hypotheses. The §19
  reports and the §21 registry are not verification results for 0.6.

- 2026-12-05. Asset references are set in the Inspector and saved in scenes, prefabs or `.asset` files. Shared sets
  are authored as typed `ScriptableObject` profiles or catalogs. Code selects an entry by stable gameplay
  ID. For assets that vary by language, Asset Tables are used when Unity Localization is present. For
  deferred or remote loading, serialized `AssetReference` fields are used. The C# rule is recorded in
  [AGENTS.md](../../AGENTS.md).

- 2026-12-05. The wanderer's look must not be associated with Link from The Legend of Zelda. The combination of a green
  tunic, a cap, blond hair, sword and shield and pointed ears is forbidden. Green in the clothing is allowed only muted
  (olive, moss) next to road tones; the main accent is the amber lantern. The rule is added to §1.1 and applies to the
  R01 art review.

- 2026-12-05, R02. Form capabilities are one `FormRules` table (§3.2) with two sets: `Roads` for the new area and
  `Legacy` for the winter valley, where the single hero keeps all previous actions. The set, starting form and
  transformation
  duration (0.8 s) are set in `EmberTuning.Forms`; assets without this field remain `Legacy`. A form refusal shows
  an explicit hint instead of hiding the object. Transactional actions (gathering, crafting, building, planting, cache,
  repair) do not
  start during transformation; a started hold is reset without cost (§3.5).
- 2026-12-05, R02. Profile `EmberTuning_Roads`: pulse with no warmth cost, cooldown 5 s, radius 2.5 m (§3.2, §8.2);
  cold in the forest is turned off by zero profile rates, storms are not scheduled; day cycle 360/240 s (§7); resource
  loss on
  death 0 until the bag system (§8). These are test values for the first run.
- 2026-12-05, R03. In Roads the form is chosen by `FormDirector` (Core) from the clock phase and protection. Day is
  always human.
  Night met outside shelter transforms immediately, without a countdown. A human who loses protection at night (went out
  or the hearth
  died) gets a 2 s warning; returning to protection resets the countdown rather than accumulating it. A spirit inside a
  burning shelter
  does not change on its own: the form is chosen at the hearth with the [F] key. Load and death apply the form
  instantly, without an effect.
- 2026-12-05, R03. Protected = the player is inside the authored house zone and the hearth is burning. The prepared
  hearth is lit once
  for free (360 s), then 1 wood = +120 s, cap 480 s. Dusk is the last 45 s of the day. The Roads test start is 270 s,
  so the first night falls after ~1.5 min. On entry, the house walls become "shadow only" (cutaway) instead of
  disappearing.
- 2026-12-06, N00–N02. Roads text comes only from `EmberStrings.json` keys (ru/en/uk, `{0}` tokens). From the Narrative
  05
  catalog only lines of the current stage are imported; Demo/Full and spoilers do not get into the table (a test checks
  this).
  Mapping of old and new IDs — [N00](../Narrative/N00_LOCALIZATION_AUDIT.md).
- 2026-12-06, R04. A quest is data: `QuestDefinition` (`.asset`: ID, title key, completion key, stages with a goal key
  and
  a dawn hint key). State is `QuestLog` (ID → stage number) in `GameSession`; a stage only moves forward and
  only from the exact current stage (`TryAdvance(id, from, to)`), so repeating an action or loading does not grant a
  reward
  twice. The world is assembled from four reusable components: `EchoWalker` (night ghost, position is a function of
  night
  time), `QuestTrace` (Remember, spirit only, after the echo leaves), `QuestCache` (Retrieve, human only),
  `QuestRestoreSite`
  (Inspect before start, Restore with an `ItemStack[]` cost), plus `QuestStageView` (stage ranges enable objects).
  A new quest of this type is a new `.asset` and placement of the same components, with no new code.
- 2026-12-06, R04. Q01 opens on the first night (or by inspecting the mechanism by day). The cache slab is at (7.0, 0,
  −1.0) on the near
  bank, the mechanism at (6.3, 0, 3.4) at the western end of the bridge; before the repair the passage is closed by an
  invisible block, after the repair
  the authored span is enabled. Repair: 3 wood, 2 stone, 1 `bridge_part`. The part is a quest item and is not lost on
  death.
- 2026-12-06, N01. HUD text priority: form-threat warning > atmospheric line > toasts. There is one atmospheric line,
  below the goal (top 22%); it does not block input; display time 3–8 s depending on word count; while a warning is
  visible, the line
  is hidden and its timer is paused. One-time lines and hints (`NarrateOnce`, `OnceFlags`) are recorded in
  `GameProgress.SeenStoryIds` and do not repeat after load. Action feedback comes before the quest toast.
- 2026-12-06, R05. The Roads slot is `persistentDataPath/Saves/Roads/roads.json` with `.bak`, schema 1, region
  `roads_p0`.
  Facts are stored (clock, hearth, quest stages, one-time flags, resources, items, position, logical form), not text and
  not
  the toast queue. Load order: world → body → form via `FormDirector.RequestResolve` without effect and without
  countdown.
  The valley slot `Saves/P0` is not touched.
- 2026-12-06, R05. A corrupted or incompatible main save file does not block saving and does not overwrite the last
  working copy: if `.bak` passes verification, the main file is set aside as `<slot>.json.rejected-<UTC>`, the copy
  is restored as the main file, and writing proceeds with normal rotation. If there is no valid copy, saving still
  refuses and touches nothing. The rule is shared by Roads and Valley (`SaveSlotRecovery`).
- 2026-12-06, Content 0.6.2. The `Docs/Content` package (World & Gameplay Content) is a set of design proposals for GDD
  0.6 and
  Narrative 0.6.1, not runtime data and not a second queue: tasks C00–C09 refine R/D/F. In a conflict, the GDD takes
  priority.
  Expansion from the package comes after R06, one finished capability at a time (D00 → C03…).
- 2026-12-06, R04/C01. The P0 water barrier runs from edge to edge of the map; before the repair there is no passage at
  all, after the repair
  exactly one, along the bridge deck (rails along the edges). The near bank guarantees 6 wood and 4 stone (two sources
  of each kind, regrowth 240 s), so the hearth can be fed without spending bridge material. New resource nodes
  are added without changing the save schema: nodes missing from an old save start full.
- 2026-12-06, R06. The main menu leads first to The Forgotten Roads ("Continue the road", "The Forgotten Roads"); the
  winter
  valley remains below with its previous items. The shelter hearth is served only from inside the house (E/F with
  `PlayerInside`).
- 2026-12-06, architecture. The game starts from `Scenes/Boot.unity` (build index 0). Boot holds the
  `ApplicationScope` prefab (`ApplicationLifetimeScope`, DontDestroyOnLoad): `SceneCatalog` + `ISceneFlow`
  (RD.SceneFlow),
  `EmberText` (one locale for all scenes) and the settings page. Menu and game scene scopes name it as their parent.
  Scenes change only through `ISceneFlow` with stable IDs (`SceneIds`: boot, menu, valley, roads); runtime code holds no
  scene names. In the Editor, Play always starts from Boot and continues to the scene that was open. The string table is
  passed as a `TextAsset` (no `Resources`); its `languages` list and `language.<code>` keys drive the language picker.
  The Roads player, its camera and HUD are prefabs (`Player_Roads`, `RoadsCamera`, `Hud_Roads`); scene-specific links
  between them are instance overrides. From now on all docs, comments and logs are written in English; only localized
  strings use other languages.
- 2026-12-09, ROADMAP 016. `Roads_P0` uses the existing `SoundscapeProfile`, `GameSoundscape`, `AudioService` and
  `MusicScheduler`. A protected, burning sanctuary drives the warm audio layer without changing thermal gameplay rules;
  the echo appearance uses a spatial Kenney CC0 cue, while transformation keeps the existing cue. Shelter entry/exit
  must not restart the music.
- 2026-12-09, architecture / ROADMAP 019. `Assets/_Project/Content` is the home for authored gameplay definitions
  and catalogs as they are introduced. Existing data assets remain in `Settings`; do not move them without a dedicated
  migration that preserves their GUIDs and serialized references.
- 2026-12-09, architecture / ROADMAP 020. Runtime UI and world-presentation components live in `Runtime/UI` and may
  depend on `Core` and `Gameplay`; `Gameplay` must not depend back on the UI assembly. Keep progression orchestration
  such as `QuestPresenter` in Gameplay, and defer moving `PlayerFormPresenter` until it is decoupled from
  `PlayerController`
  in ROADMAP 023. Keep `Application` and `Infrastructure` ready for real use cases/adapters rather than relocating code
  solely to populate folders.
- 2026-12-09, architecture / ROADMAP 021. Keep project-owned assembly references acyclic. `Core` has no explicit
  project-assembly references; `Gameplay` may depend on `Core`; `UI` on `Core` and `Gameplay`; `Bootstrap` on `Core`,
  `Gameplay` and `UI`; `ArtLab` on `Gameplay` and `UI`. Editor and test assemblies may reference the runtime modules
  they consume.
  `Gameplay` must never reference `UI`; review the graph whenever an assembly boundary changes.
- 2026-12-09, architecture / ROADMAP 022. `ApplicationLifetimeScope` is the persistent application root for scene flow,
  shared text and settings. `MenuLifetimeScope` and each region's `GameLifetimeScope` are scene children that inherit
  application services and dispose scene-owned services on unload. `Valley_P0` and `Roads_P0` are each a single-scene
  world, so `GameLifetimeScope` currently owns both world/session and scene lifetime; add an intermediate world scope
  only
  if a world later spans multiple scenes and needs to outlive an individual scene.
- 2026-12-10, architecture / ROADMAP 023. `PlayerFormPresenter` and the shared `FormTransitionPose` belong in
  `Runtime/UI`.
  `PlayerController` publishes `WeaponAttackPerformed` after permitted attack gameplay; UI subscribes for animation,
  while
  Gameplay keeps no UI assembly reference. `ArtLab` depends on UI only to reuse the authored transformation curve.
- 2026-12-10, architecture / ROADMAP 024. Keep `GameSession` as the plain-C# aggregate and tick coordinator for one run:
  it constructs independent models (`HeatGrid`, `WorldClock`, `Inventory`, `PlayerVitals`, form, sanctuary, progress and
  quest state) and preserves their update order. Extract a subsystem only when it gains an independently owned lifecycle
  or a distinct rule boundary; current direct model access is also used by both save flows, so avoid wrapper-only
  splits.
- 2026-12-10, architecture / ROADMAP 025. Keep independent session models in separate `Runtime/Core` files:
  `PlayerVitals`,
  `FuelTank`, `GateLatch`, `WorldClock` (with its `WeatherState` enum) and `GameProgress`. This is a source-organization
  boundary only; preserve public APIs, serialized fields and the existing `GameSession` composition.
- 2026-12-10, architecture / ROADMAP 026. Keep `EmberTuning` as the scene-selected root profile, with typed child
  `ScriptableObject` assets for world, player, heat, weather, sources, enemies, forms, sanctuary and inventory. Keep
  P0 and Roads child assets independent, preserve the existing balance and save-facing API, and validate required
  references before constructing `GameSession`.
- 2026-12-10, architecture / ROADMAP 027. Keep current serialized gameplay IDs as strings for save compatibility and
  expose their existing values through named constants: items, buildables, regions, quests, quest stages, resource
  nodes,
  and one-time story events. Use `RD.Foundation.Catalog.BuildUniqueDictionary` when a runtime content index is added;
  do not invent IDs or empty registries for content categories that have no authored definitions yet.
- 2026-12-10, architecture / ROADMAP 028. Keep content validation editor-only; runtime rules and data must not depend on
  `UnityEditor`. Scan project-owned `ScriptableObject` assets and the authored localization table for stable-ID
  conflicts,
  missing references and localization keys, invalid tuning values, and non-persistent object dependencies. Extend the
  validator alongside authored content types rather than adding empty catalogs or runtime path-based loading.
- 2026-12-10, architecture / ROADMAP 029. Keep vendor originals under `Assets/ThirdPartyAssets`; game-owned wrappers,
  variants, materials and gameplay components belong under `Assets/_Project`. Reference original model, texture and
  audio
  assets from authored project assets without editing or relocating the source files; record provenance in §21.
- 2026-12-10, architecture / ROADMAP 030. Keep runtime scenes under `Assets/_Project/Scenes`, authoring labs under
  `Scenes/Labs`, and test assemblies/fixtures under `Tests`, outside the Player Build Settings list. `BootSceneBuilder`
  owns the runtime scene IDs and build order; keep Boot first and include only authored runtime scenes. Add a dungeon
  scene when its content is authored, rather than committing an empty placeholder.
- 2026-12-10, architecture / ROADMAP 031. Match object lifetimes to their owner: the persistent application scope owns
  app-wide services, scene scopes own session and scene services, and scene-authored GameObjects are injected by their
  scene scope. Keep gameplay models container-independent; transient runtime objects such as the build preview must be
  released when their owning component is disabled or destroyed.
- 2026-12-10, architecture / ROADMAP 032. Keep the current project-owned assembly graph and concrete extension rules in
  `CODE_MAP.md`; each `.asmdef` remains authoritative for its explicit Unity, RD and VContainer references. Preserve the
  acyclic graph and one-way `Gameplay → UI` boundary; keep rules/models container-independent, compose services in the
  scope matching their lifetime, and add assembly boundaries only for real ownership or compile-time boundaries.
- 2026-12-10, roadmap workflow / ROADMAP 033. Treat a checked box as confirmed DONE only. When a task becomes active,
  record its status, direct task-ID dependencies and check results; sequence alone does not establish a dependency, and
  items without an explicit status remain unaudited. Keep evidence in §19, remove DONE tasks from the active ROADMAP,
  and retain their completion record here.
- 2026-12-10, input architecture / ROADMAP 034. Keep gameplay controls in the `Gameplay` Input System action map and
  menu-level controls in `UI`; preserve current action names, bindings and button-press buffering. Movement remains a
  continuous value read rather than a buffered button press. Keep the two maps independently enableable for later
  context handling.
- 2026-12-10, input bindings / ROADMAP 035. Keep the default action and binding IDs in a serialized
  `InputActionAsset` shared as the source for gameplay and settings instances; do not generate new IDs at runtime.
  Use the `RD.Input` rebinding and `PlayerPrefs` persistence helpers with a dedicated settings key, expose each current
  keyboard/mouse binding in UI Toolkit settings, and allow restoring defaults without changing game-save data.
- 2026-12-10, human movement / ROADMAP 036. Human uses a camera-relative velocity model before the existing
  `TopDownCharacter` motor, with initial serialized values of 4 m/s top speed, 12 m/s² acceleration, 18 m/s² braking and
  540°/s turn rate. Reset the model on form change, pause, respawn and snapshot restore; Spirit keeps immediate
  steering.
  Treat these values as first-pass hypotheses and review subjective response in ROADMAP 046.
- 2026-12-10, spirit movement / ROADMAP 037. Keep Spirit travel on the existing planar motor and shared collision
  capsule.
  Treat the roadmap's hop as visual bob/squash/stretch with the authored trail; do not add a physical jump or wall
  bypass to P0.
- 2026-12-10, human animation / ROADMAP 038. Keep idle, walk and run in the Human Animator's speed-driven locomotion
  blend;
  use one-shot Gather, Attack, Dodge and Hurt states that return to locomotion. Presentation signals may request these
  clips,
  but dodge movement/input/cooldown remains ROADMAP 042 and is not part of this animation task.
- 2026-12-10, object selection / ROADMAP 039. A visible, prompt-bearing interactable under the mouse cursor takes
  priority
  when it is within interaction reach; otherwise select the nearest visible prompt-bearing interactable. Solid colliders
  block
  focus, while trigger volumes do not. Highlight through renderer property blocks without changing shared materials, and
  compose focus tint with `ResourceNode` thaw/frozen tint.
- 2026-12-10, camera / ROADMAP 040. Keep the gameplay camera orthographic with a fixed angle. Reuse the scene-authored
  `TopDownFollowCamera` target and `StrategyCamera` focus clamp; bounds constrain world X/Z focus, not the full
  viewport.
  Keep gameplay zoom on orthographic size in `PlayerController` (0.5 per wheel step, clamped to 4.5–9.0), rather than
  the shared module's perspective dolly zoom.
- 2026-12-10, task consolidation in progress. `Docs/Tasks.md` is the planned single source for the master backlog and all
  R/D/F, level-design, UI/UX, content and narrative tasks. Keep design rules here; record decisions in §18 and verified
  results in §19. Do not remove source queues until their full detail has been transferred and checked.
- 2026-12-10, camera occlusion / ROADMAP 041. Hide only authored renderer groups on the gameplay camera's sightline to
  the
  hero's projected screen position. Keep collision and renderer enablement independent from the camera. Inside the P0
  cabin,
  keep the existing shadows-only cutaway.
- 2026-12-10, dodge / ROADMAP 042. Keep Dodge and Pulse as distinct `Gameplay` actions: Left Shift for Dodge and Space
  for Spirit Pulse. First-pass Dodge tuning is 2 m over 0.25 s with a 2 s cooldown shared by Human and Spirit; use planar
  movement input, fall back to facing when idle, and preserve solid-body collision rather than granting wall bypass.
  Keep the cooldown on the shared player across form changes and saves, but never resume an in-progress dash on load.
  Treat these timings as P0 values for later Game Feel review; keep the HUD and rebinding screen driven by authored
  bindings. UI-004 remains open for its Tab/I and broader prompt audit.
- 2026-12-10, input contexts / ROADMAP 044. Keep the `UI` action map enabled and disable `Gameplay` while Pause or
  Inventory UI is active; clear buffered presses when the context changes so UI input cannot become an attack,
  interaction or build action. On entry, cancel transient build previews and pending interactions and reset movement;
  re-enable gameplay input when the UI context closes. Inventory input gating does not pause world simulation.

## 19. P0 status

The last recorded run is Content 0.6.2 C00–C02 within R04–R06, 6 December 2026 (the last block below the table):
the bridge bypass is closed, the full loop and saves of all its stages are verified; then entering Roads from the menu
and the playtest build. R06 is waiting for
external players.

| Area              | Result                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
|-------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| R00, environment  | Unity `7000.0.0a23`, URP 17.7.0, Pipeline 1.0.1, VContainer 1.19.0. After updating references to `RD.TopDownCharacter` and `RD.MapCamera`, the command `unity recompile --json` finished with zero errors. Revision `319613ad` in `Tools/UnityTemplates.revision` predates local assembly renames in UnityTemplates.                                                                                                                                                                                                                          |
| R00/R01, EditMode | `unity cmd test run --mode editor --filter LastEmber.Tests.EditMode --filter-type Assembly` — 18/18 before and after ArtLab. [R00 report](../../Artifacts/ForgottenRoads/R00/editmode-baseline.json) · [R01 report](../../Artifacts/ForgottenRoads/R01/editmode-after.json)                                                                                                                                                                                                                                                                   |
| R01, ArtLab       | Scene saved: `Assets/_Project/Scenes/Labs/R01_ForgottenRoads_ArtLab.unity`. In Play Mode, Generic Rig animations and Human → Spirit → Human transitions via `FormVisualProbe.Toggle()` were verified; Console has no errors or warnings. Manual input T / 1–3 awaits verification in the Editor with focus. [Contact sheet](../../Artifacts/ForgottenRoads/R01/contact_sheet.png) · [Sunset 720p](../../Artifacts/ForgottenRoads/R01/wide_sunset_720p.png) · [Night transition](../../Artifacts/ForgottenRoads/R01/transform_night_strip.png) |
| R01, art review   | The owner reviews the wanderer, the spirit and the palette. The report notes weak ghost contrast against stone, a small night track and an olive tint to the sunset.                                                                                                                                                                                                                                                                                                                                                                          |
| Winter build      | Build Settings lead from `MainMenu` to `Valley_P0`. After R01, the valley was checked for missing scripts. The old slot is `Application.persistentDataPath/Saves/P0/valley.json` with `.bak`. A separate Roads slot is planned in R05.                                                                                                                                                                                                                                                                                                        |

- 2026-12-05. Checked `Foundation/Runtime/Catalog.cs` and `Modules/Framework/Addressables/README.md` in
  `../UnityTemplates/Assets/UnityTemplates`. `git -C ../UnityTemplates diff 319613ad HEAD --` for `Catalog.cs` showed
  no changes. `RD.Foundation.Catalog.BuildUniqueDictionary` is available via the existing junction
  `Assets/TemplateSources/Foundation/Runtime` and builds an index with an ID uniqueness check. The project already has
  `SoundscapeProfile` and `BuildableDefinition` with typed references. The Addressables loading module requires
  `com.unity.addressables` 4.2–4.x, which is not in `Packages/manifest.json`. Open question: pass `EmberStrings`
  to `EmberText` as a serialized reference via composition instead of the current `Resources.Load`.

**2026-12-05 — R01, ArtLab key check.** PASS (technical). ArtLab scene in Play Mode; key presses were fed via
`InputSystem.QueueStateEvent` (`unity command script eval`), state was read from `FormVisualProbe` and `ArtLabLighting`:
initially Morning/Human → `2` Sunset → `3` Night → `T` Spirit → `1` Morning, Console 0 errors and 0 warnings.
Frames were captured in an earlier pass of the same sequence, where `T` returned Spirit →
Human: [after 2](../../Artifacts/ForgottenRoads/R01/keys/after_Digit2.png) ·
[after 3](../../Artifacts/ForgottenRoads/R01/keys/after_Digit3.png) · [after T](../../Artifacts/ForgottenRoads/R01/keys/after_T.png) ·
[after 1](../../Artifacts/ForgottenRoads/R01/keys/after_Digit1.png). `unity command runtime simulate_key` did not reach
`Keyboard.current`. The art review of silhouettes, track and palette is BLOCKED, waiting for the owner. The new §18 rule
about resemblance to Link
is not met: `Rogue_Hooded` in R01/R02 wears a bright green hood — decide during the review (mute the material or change
the model).

**2026-12-05 — R02, shared hero and form capabilities.** PASS against the §20 criteria in Editor Play Mode; real
keyboard input —
NOT TESTED.

- Changed: `Runtime/Core/PlayerForms.cs` (new: `PlayerForm`, `PlayerAction`, `FormRules`, `PlayerFormState`,
  `FormTuning`), `EmberTuning.cs` (`Forms`), `GameSession.cs` (`Form`, transformation tick in `Advance`);
  `Gameplay/PlayerController.cs` (`Permit`, refusal with a hint, reset of a started action on form change, `_forms`),
  `BuildController.cs`, `IInteractable.Action` and five implementations, `PlayerFormPresenter.cs` (new: presentation of
  the two forms and
  the shared `FormTransitionPose` curve), `RoadsHud.cs` + `UI/Hud/RoadsHud.uxml/.uss` (new, GameHud styles and
  templates);
  `ArtLab/FormVisualProbe.cs` uses the same curve; `EmberStrings.json` (+10 ru/en/uk keys);
  `Editor/Generation/RoadsSliceBuilder.cs` (new, menu "Build Roads P0 Slice"), `RoadsArtLabBuilder.cs` (partial, shared
  `BuildFormRig`), `AudioAssetsBuilder.FormShiftCue`; test `Tests/EditMode/FormRulesTests.cs`.
- New assets: `Scenes/Roads_P0.unity` (added to Build Settings), `Settings/Gameplay/EmberTuning_Roads.asset`,
  `Audio/Cues/Sfx_FormShift.asset` (Kenney impact-sounds `impactBell_heavy_000`, CC0, already in the registry).
  Valley_P0, MainMenu, ArtLab, prefabs and materials are unchanged (checked by file modification times).
- Scene `Roads_P0`: the ArtLab world became walkable (ground, map edge, a stream passable only at the bridge, house,
  trunks),
  one `PlayerRoot` with one 1.8 × 0.35 m capsule and two child presentations, resources `roads.wood.01` and
  `roads.stone.01`, `AtmospherePresenter` with R01 palettes by time of day, form HUD.
- Compilation: `unity recompile --json` — 0 errors, 0 warnings in `Assets`.
- EditMode: `unity cmd test run --mode editor --filter LastEmber.Tests.EditMode --filter-type Assembly` — 40/40 (18
  previous + 22 R02). [Report](../../Artifacts/ForgottenRoads/R02/editmode.json)
- Play Mode `Roads_P0` ([log](../../Artifacts/ForgottenRoads/R02/playmode-log.txt), probes in
  `Artifacts/ForgottenRoads/R02/scripts`): one `PlayerController`, one capsule. Human: E at a tree +3 wood, E at a rock
  +2 stone, Space → «Это под силу только духу» ("Only the spirit can do this"). Transformation into Spirit: position, HP
  100, 3 wood / 2 stone unchanged;
  after 0.8 s only the spirit presentation is visible; at 0.19 of the transition `Gather` = `WrongForm`. Spirit: E at a
  tree → hint
  «(нужны руки человека)» ("(human hands needed)") and refusal, resources 0; Space → pulse, cooldown 5 s; LMB → refusal.
  Back to Human: the pulse cooldown
  keeps running (2.28 s), at 0.18 of the transition `Gather` = `Transforming`. Console 0 errors, 0 warnings.
  Frames: [start](../../Artifacts/ForgottenRoads/R02/00_start_human_day.png) ·
  [Human after gathering](../../Artifacts/ForgottenRoads/R02/01_human_after_gather.png) ·
  [mid-transformation](../../Artifacts/ForgottenRoads/R02/02_transform_mid.png) ·
  [Spirit](../../Artifacts/ForgottenRoads/R02/03_spirit.png) ·
  [Spirit at a tree, refused](../../Artifacts/ForgottenRoads/R02/06_spirit_at_wood_denied.png).
- Valley_P0 regression: `Legacy` rules, Spirit form, `Gather/Pulse/Build` allowed, warmth 100, Console 0 errors and
  0 warnings. [Frame](../../Artifacts/ForgottenRoads/R02/07_valley_regression.png)
- How it was verified: an Editor without focus disables the Input System keyboard
  (`ResetAndDisableNonBackgroundDevices`), so
  E/Space/LMB presses were placed into the `EmberInput` buffer via reflection; from there the normal
  `PlayerController.Update` runs.
  Approaching nodes — by moving the `Rigidbody`. Form change — a direct call to `GameSession.Form.Transform` (the
  clock/hearth rule is
  R03). A temporary `InputSettings` override on the first attempt produced 3 errors on exiting Play Mode; the settings
  were restored to defaults, the next Play Mode cycle is clean.
- NOT TESTED: movement and all keys from real input in the Editor with focus and in a build; the transformation sound by
  ear;
  the human strike animation (no targets in Roads).
- Open questions: Roads does not yet have a gameplay way to become the spirit (R03); `AtmospherePresenter` keeps the
  valley's low sun (18–30°) — refine together with R03 dusk; dodge is in the table but not implemented (§8.2, later);
  the spirit pulse
  is only VFX and a `HeatGrid` source for now, there are no enemies in Roads; the human's LMB hits only `FrostMote`; the
  lantern staff in idle
  points down; `Roads_P0` does not open from MainMenu (R05/R06).
- Next task: R03 — dusk in `WorldClock`, an authored shelter footprint with a hearth, the §3.1/§3.5 rule (two-second
  countdown, dawn, form choice at the hearth), HUD hints.

**2026-12-05 — R03, clock, dusk and the authored shelter.** PASS against §20 acceptance in Editor Play Mode (the same
input-focus
workaround as in R02); real keyboard input — NOT TESTED.

- Changed. Core: `Sanctuary.cs` (new: `Sanctuary`, `FormDirector`, `FormRequest`); `EmberTuning.cs`
  (`WeatherTuning.DuskSeconds/StartSeconds`, `SanctuaryTuning`); `SessionModels.cs` (`WorldClock.IsDusk`,
  `SecondsToNight/ToDawn`, `DayIndex`); `GameSession.cs` (`Sanctuary`, `Forms`, start time). Gameplay:
  `ShelterHearth.cs`, `SanctuaryZone.cs` (new); `EmberInput` (action `Alternate` = F); `SessionServices`
  (`IAlternateInteractable`); `PlayerController` (alternate action, `RequestResolve` on death);
  `AtmospherePresenter` (sun altitude and azimuth are serialized fields); `RoadsHud` (phase card, shelter,
  warning). UI: `RoadsHud.uxml/.uss`. Editor: `RoadsSliceBuilder` (shelter house with walls, doorway, floor,
  hearth and zone; profile `roads-p0-r03`), `RoadsArtLabBuilder.BuildFire`. R03 strings in `EmberStrings.json`
  (en/ru/uk).
  Tests: `FormDirectorTests.cs` (10).
- Compilation: `unity recompile --json` — 0 errors, 0 warnings. Rebuilding `Roads_P0` via the menu
  "Build Roads P0 Slice" — console clean.
- EditMode: `unity cmd test run --mode editor --filter LastEmber.Tests.EditMode --filter-type Assembly --json` —
  50/50 Passed (40 previous + 10 R03). [Report](../../Artifacts/ForgottenRoads/R03/editmode.json)
- Play Mode `Roads_P0` ([log](../../Artifacts/ForgottenRoads/R03/playmode-log.txt), probes in
  `Artifacts/ForgottenRoads/R03/scripts`; time was set with `Clock.Restore`, movement in the house's coordinate system):
    - Entry: the zone marks the player inside, the house walls are in shadow mode, hint «[E] Разжечь подготовленный
      очаг» ("[E] Light the prepared hearth").
      E — the hearth burns for 360 s, a protection
      message. [Frame](../../Artifacts/ForgottenRoads/R03/00_inside_cutaway.png) ·
      [hearth](../../Artifacts/ForgottenRoads/R03/01_hearth_lit.png) · [dusk](../../Artifacts/ForgottenRoads/R03/02_dusk.png)
    - P02: night inside the burning house — Human, hint «[F] Уйти духом дороги» ("[F] Leave as the road spirit").
      [Frame](../../Artifacts/ForgottenRoads/R03/03_night_inside_human.png)
    - P03: stepping out for 1.2 s — countdown 1.22 s, returning — 0, form Human.
    - P04: stepping out for 2.6 s — Spirit (maximum countdown 1.99 s). The hearth dying inside — also Spirit after 2 s.
      [Warning](../../Artifacts/ForgottenRoads/R03/10_exposure_warning.png) ·
      [Spirit outside](../../Artifacts/ForgottenRoads/R03/04_exposed_spirit.png) ·
      [hearth out](../../Artifacts/ForgottenRoads/R03/07_hearth_out_spirit.png)
    - P05: the spirit enters the burning house — stays Spirit for 3 s; F — Human.
      [Frames](../../Artifacts/ForgottenRoads/R03/05_spirit_inside_stays.png) ·
      [choice](../../Artifacts/ForgottenRoads/R03/06_hearth_choice_human.png)
    - Dead hearth: E without wood — «Нужно 1 wood» ("Need 1 wood"), F — refusal «Очаг погас» ("The hearth is out"). The
      hint «[E] Снова разжечь очаг дровами» ("[E] Relight the hearth with wood")
      was added after the run. [Frame](../../Artifacts/ForgottenRoads/R03/09_hearth_relight_prompt.png)
    - P06: dawn — Human even inside the dark house; F is not offered by day.
      [Frame](../../Artifacts/ForgottenRoads/R03/08_dawn_human.png) ·
      [contact sheet](../../Artifacts/ForgottenRoads/R03/contact_sheet.png)
    - Death at night: respawn at the start, Spirit form without the transformation animation.
    - `Valley_P0` regression: `Forms` = null (Legacy), previous form and clock; 0 errors, 0 warnings.
- NOT TESTED: real input (E/F) in the Editor with focus and in a build; adding wood with a real wood supply; the
  transformation
  and hearth sounds by ear; the character body passing through the door (teleporting in and out was tested); P01 in Play
  Mode
  only indirectly (spirit outside after 2 s); night falling directly on the road is covered by an EditMode test.
- Open questions: saves do not yet write `Sanctuary`/form (R05); the dawn frame is still olive — choose a gradient
  during
  the art review; the green hood of `Rogue_Hooded`, the staff in idle, dodge, enemies, entry from MainMenu — as in R02.
- Next task: R04 — ghost and the track after it leaves, a cache with a record, the bridge part once, bridge repair by
  day,
  passage in both forms.

**2026-12-06 — N00–N02, R04, R05: texts, Q01 "The Lost Crossing", Roads saves.** PASS against R04/R05 §20 acceptance in
Editor Play Mode (the same input-focus workaround as in R02/R03); real input, sound and build — NOT TESTED.

- N00: [localization audit](../Narrative/N00_LOCALIZATION_AUDIT.md) — the 469-key catalog is valid; only what R03–R04
  needs
  was imported, a 195-key table; the list of connected, new, removed and unconnected keys is in the file.
- Changed. Core: `QuestDefinition.cs`, `QuestLog.cs` (new: `QuestLog`, `QuestEntry`, `OnceFlags`, `ReadingTime`);
  `GameSession` (`Quests`, `Narrated`, `NarrateOnce`); `Inventory` (`ItemIds.BridgePart`). Gameplay:
  `Quests/EchoWalker`,
  `QuestTrace`, `QuestCache`, `QuestRestoreSite`, `QuestStageView`, `QuestPresenter` (new);
  `Persistence/RoadsSaves.cs` (new, Singleton in `GameLifetimeScope`); `RoadsHud` (form/phase/threat lines by catalog
  keys, atmospheric line, Save/Load in pause, goal from `QuestPresenter`); `ShelterHearth`, `PlayerController`
  ("[E]/[F] …" hints, refusals naming the form that solves them), `SanctuaryZone.Refresh`. UI: `RoadsHud.uxml/.uss`
  (`story-line`,
  save buttons). Editor: `RoadsQuestBuilder.cs` (new partial: `Settings/Quests/Q01_LostCrossing.asset`, the broken
  crossing, slab, echo, track, mechanism), `RoadsSliceBuilder` (profile `roads-p0-r04`). Scene `Roads_P0` rebuilt via
  the "Build Roads P0 Slice" menu. Tests: `QuestRulesTests.cs` (5).
- Compilation: `unity recompile --json` — success, Console 0 errors, 0 warnings.
- EditMode: `unity cmd test run --mode editor --filter LastEmber.Tests.EditMode --filter-type Assembly --json` — 55/55
  Passed (50 previous + 5). [Report](../../Artifacts/ForgottenRoads/R04/editmode.json)
- Play Mode `Roads_P0` ([log](../../Artifacts/ForgottenRoads/R04/playmode-log.txt), probes
  `Artifacts/ForgottenRoads/R04/scripts`: `act.cs` puts
  E/F into the `EmberInput` buffer, sets the clock and position, calls `RoadsSaves`, changes the language):
    - Day: inspecting the mechanism — `quest.q01.start`, toast "New entry: The Lost Crossing", goal «ночью осмотри след»
      ("inspect the track at night"). The slab by day —
      `quest.q01.blocked`. [start](../../Artifacts/ForgottenRoads/R04/00_start.png) · [mechanism](../../Artifacts/ForgottenRoads/R04/01_day_inspect_bridge.png) · [slab](../../Artifacts/ForgottenRoads/R04/02_day_slab_blocked.png)
    - Night on the road: Spirit, `story.first_shift`, the echo walks from the road to the slab; the track appears after
      it leaves (~19 s), nearby
      —
      `ui.info.spirit`. [transformation](../../Artifacts/ForgottenRoads/R04/03_first_shift_story.png) · [echo](../../Artifacts/ForgottenRoads/R04/04_echo_walking.png) · [track](../../Artifacts/ForgottenRoads/R04/05_trace_visible.png)
    - NT05: the human at the track — hint «(только дух)» ("(spirit only)") and refusal, the stage does not change; the
      spirit at the slab — «(нужны руки человека)» ("(human hands needed)").
      [frame](../../Artifacts/ForgottenRoads/R04/06_human_at_trace_denied.png)
    - Remember: stage 1, `story.bridge.echo`, toasts «Место запомнено.» ("Place remembered.") → «Цель обновлена» (
      "Objective updated") (order fixed in the second
      run). [frame](../../Artifacts/ForgottenRoads/R04/07_remembered_story.png)
    - NT09: the atmospheric line is visible → the human outside at night → the line is hidden, `ui.warn.unprotected` is
      visible; spirit again —
      the line returned with its remaining
      time. [warning](../../Artifacts/ForgottenRoads/R04/18_nt09_warning_over_story.png) ·
      [line returned](../../Artifacts/ForgottenRoads/R04/19_nt09_story_back.png)
    - Dawn: Human, `ui.info.dawn_marked`, a place mark at the slab. NT03: skipping the night at stage 0 — at dawn
      `quest.q01.repeat`; the next night the echo walks again and the track is
      available. [frame](../../Artifacts/ForgottenRoads/R04/09_dawn_marked.png)
    - NT06: full bag — «Сумка полна.» ("Bag is full."), the part stays; after freeing a slot — the part, stage 2;
      repeat — «Здесь больше
      ничего нет.» ("There is nothing else
      here.") [bag](../../Artifacts/ForgottenRoads/R04/10_cache_bag_full.png) · [part](../../Artifacts/ForgottenRoads/R04/11_part_obtained.png)
    - Repair: shortfall — a hint listing what is missing, refusal without cost; 3 wood + 2 stone + part — stage 3, the
      span is enabled,
      the block is removed (a ray across the crossing has no hits), items deducted, completion toasts,
      `story.bridge.done`.
      [shortfall](../../Artifacts/ForgottenRoads/R04/12_repair_shortfall.png) · [bridge](../../Artifacts/ForgottenRoads/R04/13_bridge_restored.png)
    - NT01: switching language ru/uk/en with an active goal changes only the text; the stage and hints stay the same.
      [RU](../../Artifacts/ForgottenRoads/R04/16_objective_ru.png) · [UK](../../Artifacts/ForgottenRoads/R04/17_objective_uk.png)
    - R05: save/load before the track (stage 0, night, spirit), after the record (stage 1), after the part (stage 2: the
      cache does not give the part
      again) and after the repair (stage 3: bridge open, block removed). At night in a burning house Human loads,
      outside — Spirit;
      in both cases without the transformation animation and without repeated toasts and lines. Slot
      `Saves/Roads/roads.json` + `.bak`;
      the `Saves/P0` directory is neither created nor
      changed. [load in the house](../../Artifacts/ForgottenRoads/R04/20_load_in_shelter.png)
    - Console in Play Mode and after exit — 0 errors, 0 warnings.
- Fixed along the way: the atmospheric line overlapped the message list (frame 13) — moved below the goal (top 22%);
  the toast «Цель обновлена» ("Objective updated") came before «Место запомнено.» ("Place remembered."). Frames 08 and
  14–15 are from the first run (NT09 is not conclusive there;
  the language was changed at stage 3 without a goal).
- NOT TESTED: real input and walking across the bridge with the character body (collider toggles and a ray were
  checked); sound; a player
  build; 720p/large UI by hand; `Valley_P0` regression after R04 (valley code unchanged, valley tests pass);
  loading a save made during transformation.
- Open questions: grammatical case of item names in the ru/uk gather hint («Зібрати Деревина»); the spirit can light
  the prepared hearth (R03 behavior — confirm against §3.2); `ui.info.spirit` may appear at the end of the night and
  finish reading after dawn; `EmberText` still goes through `Resources.Load`; the `M_Spirit_Body/Core.mat` assets are
  re-saved
  by the builder.
- R06 — BLOCKED: an external playtest is needed (N03 questions: did the player understand the transformation, find the
  track on their own, return to
  the slab in the morning, want to go out the next night, what happened on a missed night).

**2026-12-06 — independent verification of R04/R05 (P07–P11).** A repeat run by a separate session over the code and
scene above, without
code changes. PASS on P07–P10 and P11 in Editor Play Mode; one save defect found (below).

- Compilation 0/0; EditMode 55/55 Passed. [Report](../../Artifacts/ForgottenRoads/R04/verify/editmode.json)
- Play Mode `Roads_P0` ([log](../../Artifacts/ForgottenRoads/R04/verify/playmode-log.txt), R04 probe + action
  `Walk:x;z;s` — movement via `TopDownCharacter.SetMoveInput` with capsule physics, not teleport):
    - Before the repair: walking from the western bank along the bridge runs into the block (x 5.4 →
      7.2). [Frame](../../Artifacts/ForgottenRoads/R04/verify/00_blocked_before_repair.png)
    - P07: the whole first night spent in the burning house as a human — Q01 stage 0, at dawn "The trail will be visible
      again next
      night."; second night — the echo walks, the track reads, Remember → stage 1. The first transformation
      (`story.first_shift`)
      fell on the second night, as it
      should. [Frames](../../Artifacts/ForgottenRoads/R04/verify/02_p07_dawn_repeat.png) ·
      [track](../../Artifacts/ForgottenRoads/R04/verify/04_trace_after_echo.png)
    - P10: full bag (16 stacks of stone) — "Inventory full.", the part is not given, stage 1; after freeing a slot — the
      part,
      stage 2; repeat — "There is nothing else here.". Save → load at stage 2 — one part, the cache is empty.
    - P08: shortfall — "Need 3 Wood", no cost; 3 wood + 2 stone + part — stage 3, the span is enabled. On foot: the
      human by day
      to the far bank (14.9, 3.3), the spirit at night back and there again — arrived. After loading the stage 3 save in
      a new Play Mode
      the bridge is open and passable. [Bridge](../../Artifacts/ForgottenRoads/R04/verify/08_repaired.png) ·
      [human crossed](../../Artifacts/ForgottenRoads/R04/verify/09_human_crossed.png) ·
      [spirit at night](../../Artifacts/ForgottenRoads/R04/verify/10_spirit_crossed_night.png)
    - P11: `Valley_P0` — `Forms` = null, 0 quests, console clean; the `Saves/P0` directory is not created.
      [Frame](../../Artifacts/ForgottenRoads/R04/verify/11_valley_regression.png)
    - Console in all cycles — 0 errors, 0 warnings.
- Defect (R05): with a corrupted `roads.json`, loading correctly takes `.bak`, but `SaveAsync` afterwards fails ("Could
  not deserialize…") and does not save until the file is fixed by hand. A code comment promises "primary or
  backup must load". The same pattern is in `ValleySaves` (older code). Fixed — see the block below.
- Minor: at the cache the toast "Objective updated" comes before "Received: Bridge Part." (for the track the order is
  already fixed);
  after Q01 is complete, the slab still offers "[E] Inspect" with the reply "There is nothing else here.".
- NOT TESTED: real keyboard, sound, build (P12), loading a save made during transformation.

**2026-12-06 — fixes from the R04/R05 verification.** PASS in EditMode and Editor Play Mode.

- Changed: `Core/SaveSlotRecovery.cs` (new); `Persistence/RoadsSaves.cs`, `Persistence/ValleySaves.cs` (call slot
  recovery
  before writing, a Console warning when a file is set aside); `Quests/QuestCache.cs` (the item and
  its line come before the stage change, in the same synchronous operation). Tests: `SaveSlotRecoveryTests.cs` (2).
- Compilation 0/0. EditMode 57/57 Passed. [Report](../../Artifacts/ForgottenRoads/R05/fix/editmode.json)
- Play Mode `Roads_P0` ([log](../../Artifacts/ForgottenRoads/R05/fix/playmode-log.txt)): the main `roads.json` was
  replaced with
  `{ broken`, `.bak` valid → Save succeeds, `roads.json.rejected-…` appeared with the original garbage, `roads.json` and
  `.bak` are
  valid JSON; a repeat Save and Load pass; the Console has one expected warning about the set-aside file. Cache at
  stage 1: "Received: Bridge Part." → "Objective updated", stage 2, part 1; repeat — "There is nothing else here.".
  [Frame](../../Artifacts/ForgottenRoads/R05/fix/01_cache_toast_order.png)
- NOT TESTED: `ValleySaves` with a corrupted file in Play Mode (the same call, covered by the rule test); both files
  corrupted — saving refuses as before (there is no new game with overwrite yet).

**2026-12-06 — Content 0.6.2 (C00/C01/C02) within R04–R06: the closed bridge could be bypassed; full loop on foot with
saves.**
FAIL found and fixed (CT01); full loop PASS in Editor Play Mode; R06 is still BLOCKED.

- Documents. The World & Gameplay Content 0.6.2 package was in `Docs/Narrative/`, and its `00_README.md` overwrote the
  Narrative 0.6.1 README. The package was moved to [Docs/Content](../Content/00_README.md) (as its README instructs);
  the Narrative README
  was restored from the Git index. C tasks refine R/D/F and are not a separate queue (§18).
- C00, audit. Scene `Roads_P0` 96 × 96 m (edges ±48), start (0.5, 1.2), house (−7.2, 5), bridge (10.3, 2.3), slab (7,
  −1),
  mechanism (6.3, 3.4), ruins on the far bank (18, −3.2). Mapping against the 05 candidates:
  | Candidate                   | Fact                                    | Decision                                         |
  |-----------------------------|-----------------------------------------|--------------------------------------------------|
  | forest_cart                 | start at a campfire (0.5, 1.2), no cart | reuse, do not add a cart in P0                   |
  | forest_house                | `Cabin` + `Shelter` (R03)               | existing                                         |
  | forest_fork                 | —                                       | deferred (Demo D08)                              |
  | forest_bridge / forest_slab | `Q01_LostCrossing` (R04)                | existing                                         |
  | forest_far_bank             | `Ruins` + waymarker (R01)               | existing, the final Q01 frame without a new find |
  | resources 6 wood / 4 stone  | was 3 / 2 (one source each)             | missing → added (below)                          |
  | E01                         | `EchoWalker` + `QuestTrace`             | existing; E02–E16 deferred until D               |
- Found (the pre-fix run is in the [log](../../Artifacts/ForgottenRoads/R06/playmode-log.txt)): the stream wall ended
  at z ±32.3 while the map edges are ±48, and the crossing block (3.4 m along the stream) did not cover the gap in the
  wall (±3.2 m). A sphere sweep
  with the capsule radius across the stream with the bridge closed: free at z < −32.5, z > 32.5 and z ≈ 5.0. Walking
  from the start around
  the northern end of the stream, the character reached the ruins (18.1, 2.4) with Q01 −1 → 0 and the bridge closed.
  Earlier checks only ran
  along the bridge axis.
- Changed. `RoadsSliceBuilder`: the Roads scene stream is extended beyond both map edges (`SliceStreamPoints`, its own
  meshes
  `Art/Meshes/Roads/Roads_Stream(Bank).asset`; R01 and ArtLab meshes untouched), trees/bushes removed from the new
  channel,
  the stream wall is built along it; added `roads.wood.02` (−1.2, −3.4, 3 wood) and `roads.stone.02` (1.6, 5.6, 2
  stone).
  `RoadsQuestBuilder`: a 5.6 × 7.6 m crossing block covers the whole gap; after the repair `BridgeRails` are enabled —
  two
  walls along the deck edges (deck ±1.34 m per the mesh), passage only via the bridge. `RoadsSaves.Validate`: a save may
  list
  fewer resource nodes than the scene (new ones start full); unknown and duplicate IDs are still rejected.
  The scene was rebuilt via the "Build Roads P0 Slice" menu: Console — only two `[Roads]` logs, 0 errors.
- Compilation: `unity recompile --json` — 0 errors, no warnings in `Assets` (packages only). EditMode:
  `unity cmd test run --mode editor --filter LastEmber.Tests.EditMode --filter-type Assembly --json` — 55/55 Passed.
  [Report](../../Artifacts/ForgottenRoads/R06/editmode.json)
- Play Mode `Roads_P0`. Probes in `Artifacts/ForgottenRoads/R06/scripts`: `act` from R04 (E/F into the `EmberInput`
  buffer, clock,
  save/load), `walk.cs` — walking through points: during the walk `PlayerController` is disabled, every physics step
  calls
  `TopDownCharacter.SetMoveInput`, the body and colliders are real (an Editor without focus disables the keyboard; an
  added
  virtual keyboard was disabled too). `gaps.cs` — a sweep across the stream every 0.25 m.
    - CT01: with the bridge closed, 0 free lanes; the northern detour ran into `Stream_45` (1.4, 45.3), the southern one
      into
      `Stream_01/02` (15.0, −46.6); the spirit at night by the bridge — into `CrossingBlocker` (7.3, 1.4). After the
      repair the block is off, the rails
      are on, one lane is free — at the bridge. [South](../../Artifacts/ForgottenRoads/R06/01_south_end_blocked.png)
    - The loop in one run: start → house on foot through the doorway (11.8 m, 3.1 s) → E: hearth, protection → night:
      human in the house,
      Q01 toast → F: spirit, `story.first_shift` → outside to the slab (15.8 m, 4.5 s) → the echo passed by the 30th
      second of the night → track → E:
      stage 1, `story.bridge.echo` → the spirit at the closed bridge — blocked → dawn: human, "The mark remains…" →
      slab: part,
      stage 2 → four sources: 6 wood, 4 stone → mechanism: stage 3, `story.bridge.done`, "The far bank is now open." →
      the human by day to the far bank and back, the spirit at night there and back — arrived. No items were granted via
      the console.
      [start](../../Artifacts/ForgottenRoads/R06/02_start.png) · [night in the house](../../Artifacts/ForgottenRoads/R06/03_night_in_shelter.png) ·
      [echo](../../Artifacts/ForgottenRoads/R06/04_echo_walking.png) · [track](../../Artifacts/ForgottenRoads/R06/05_trace_visible.png) ·
      [remembered](../../Artifacts/ForgottenRoads/R06/06_remembered.png) · [dawn](../../Artifacts/ForgottenRoads/R06/07_dawn.png) ·
      [part](../../Artifacts/ForgottenRoads/R06/08_part.png) · [before repair](../../Artifacts/ForgottenRoads/R06/09_before_repair.png) ·
      [after repair](../../Artifacts/ForgottenRoads/R06/10_after_repair.png) · [far bank](../../Artifacts/ForgottenRoads/R06/11_far_bank_human.png) ·
      [spirit at night](../../Artifacts/ForgottenRoads/R06/12_far_bank_spirit_night.png)
    - Travel times (walking, ≈3.8 m/s with a 4 m/s setting): start → door 9.6 m / 2.5 s; door → ruins past the bridge
      26.7 m / 6.9 s;
      ruins → inside the house 28.9 m / 7.5 s. The P0 area is much more compact than example 01 §2 (60 m to the house);
      the layout was not
      stretched — a decision after R06.
    - Saves of all loop stages ([files](../../Artifacts/ForgottenRoads/R06/saves)): S1 day in the house with the fire,
      S2 night in the house (human), S3 night outside (spirit) before the track, S4 after the record, S5 dawn, S6 part,
      S7 after the repair, S8 on the far
      bank. Loading each over the final state (stage 3, night, spirit) and S8/S4/S2 in a new Play Mode restores
      the stage, form, position, items, fuel, block/rails/span; toasts and story lines do not repeat. After S6 the slab
      says
      "There is nothing else here.", one part. From S8 the human walked home across the bridge. A save from the previous
      session (R04 schema,
      two resource nodes) loads. The user's slot was saved before the run and restored byte for byte; `Saves/P0` was not
      created.
    - Console in all cycles — 0 errors, 0 warnings.
- NOT TESTED: real keyboard and mouse (Editor with focus or a build), sound, player build, 720p/large UI, `Valley_P0`
  regression after this change (valley code unchanged), a save during transformation.
- Open issues:
    - Bridge visuals: the arch deck is 1.7–2.4 m above the ground, the ends are vertical; the character walks on the
      ground through the arch and in the middle
      of the bridge only the lantern is visible. [Frame](../../Artifacts/ForgottenRoads/R06/14_mid_bridge.png) Options —
      lower the span (a low hump ≤0.5 m + deck collider), ramps to the arch, or another bridge from the registry; decide
      together with the R01 art
      review.
    - At the map edge the cut of the ground plane is visible
      ([frame](../../Artifacts/ForgottenRoads/R06/01_south_end_blocked.png)); this was also the case
      before the change.
    - `Roads_P0` does not open from MainMenu — closed below (R06, preparation).
    - An old save made on the far bank before the repair (possible only via the removed bypass) will load without a way
      back; there is no migration; such saves existed only in test runs.
    - Remaining from the verification above: `.bak` and the next `SaveAsync`; toast order at the cache ("Objective
      updated" before
      "Received…"); "[E] Inspect" at the slab after Q01.
- R06 — BLOCKED: external players are needed (N03, C02: 5–8 people); internal runs do not replace them.

**2026-12-06 — R06, preparation: entering Roads from the menu, playtest build, hearth through the wall.** PASS in the
Editor and in the build;
external playtest — BLOCKED.

- Changed. `MainMenu.cs` + `UI/Menu/MainMenu.uxml`: at the top, two authored buttons — `entry-roads-continue` "Continue
  the
  road" (active when a Roads save exists) and `entry-roads-play` "The Forgotten Roads"; the valley buttons ("Continue",
  "New game")
  remain below unchanged. `RoadsSaves.HasSave` / `ContinueRequested`; with `ContinueRequested`, `RoadsHud` loads
  the slot at scene start (without `story.awake` — one-time flags come from the save); "Load save" in pause is active
  only when
  a save exists. Strings `menu.roads.continue/play` (en/ru/uk) — [N00](../Narrative/N00_LOCALIZATION_AUDIT.md).
  `ShelterHearth`: E/F at the hearth only when `Sanctuary.PlayerInside`.
- Found in the build: from behind the house wall (outside by the back wall) E lit the hearth — focus is taken by a
  sphere without regard to walls.
  [Before](../../Artifacts/ForgottenRoads/R06/build/21_build_hearth_through_wall_before.jpg) ·
  [after](../../Artifacts/ForgottenRoads/R06/build/22_build_hearth_through_wall_fixed.jpg). In Play Mode after the fix:
  outside by the back wall there is no hint and E does nothing; inside — "[E] Light hearth", the hearth burns; at night
  inside F → spirit.
- Compilation 0 errors; EditMode 57/57 Passed ([report](../../Artifacts/ForgottenRoads/R06/editmode-menu.json));
  Console 0/0. Test runner and Pipeline errors at 11:48 — a parallel session ran tests during Play Mode, not game code.
- Real input (first time): mouse and keyboard through the focused Editor window — menu → "The Forgotten Roads" →
  `Roads_P0`;
  walking A/W/D, E at the hearth, Esc → pause → "Main menu"; "Continue the road" loaded the save (bridge restored),
  across the bridge
  with the keyboard to the far bank.
- Build: `unity command build run --target StandaloneWindows64 --output-path Builds/R06_Playtest/TheLastEmber.exe
  --confirm true` — Succeeded, 0 errors, 2 warnings (both in the VContainer package), 207 MB. Smoke test in a 1280×720
  window:
  menu → "The Forgotten Roads" → walking with the keyboard → the hearth does not light through the wall → pause → menu →
  "Quit to desktop";
  the [player log](../../Artifacts/ForgottenRoads/R06/build/player.log) has no exceptions (only `Curl error 6` from
  Unity cloud
  services without a network). [Frame](../../Artifacts/ForgottenRoads/R06/build/20_build_roads_from_menu.jpg)
- Saves: the build and the Editor write to the same `persistentDataPath` (`DefaultCompany/The Last Ember`) — a tester
  with the build has
  their own slot. During this work, a parallel session overwrote the Roads slot (12:02, starting state); the original
  R04 slot is in `…/The Last Ember/SavesBackup-R06`, the slot after 12:02 in `SavesBackup-R06-b`; my checks did not
  change the slot.
- NOT TESTED: the full loop in the build (only start, hearth and menu), sound by ear, 1080p/fullscreen, another machine.
- Open: the build is unsigned and named "The Last Ember" (productName); `companyName` is DefaultCompany. Bridge visuals,
  the map edge cut and R05 minor issues — as above.
- R06 — BLOCKED: the `Builds/R06_Playtest` build is ready to distribute to 5–8 external players; questions — N03 and
  §20.

**Boot scene and application composition (2026-12-06)**

- Done: `Assets/_Project/Scenes/Boot.unity`, `Prefabs/Bootstrap/ApplicationScope.prefab`,
  `Settings/SceneFlow/SceneCatalog.asset` (boot/menu/valley/roads), `Runtime/Bootstrap/ApplicationBootstrap.cs`,
  `Runtime/Bootstrap/LifetimeScopes/ApplicationLifetimeScope.cs`, `Runtime/Gameplay/SceneIds.cs`; editor tools
  `Last Ember/Build Boot Scene` (`Editor/Bootstrap/BootSceneBuilder.cs`) and `PlayModeStartScene`. `RD.SceneFlow` linked
  from UnityTemplates `588d6cca` via `Tools/Link-UnityTemplates.ps1`. `EmberStrings.json` moved from
  `Localization/Resources/` to `Localization/` (GUID kept); `language.en/ru/uk` keys added (200 keys).
  `MainMenu`, `GameHud`, `RoadsHud` change scenes through `ISceneFlow`; restart uses `ReloadActiveSceneAsync`.
  `MainMenu` music fade and `RoadsHud` message time/count are serialized fields. Roads player, camera and HUD are
  prefabs saved by `Build Roads P0 Slice`.
- Verified (Editor, Pipeline CLI): `unity recompile` 0 errors in project code; EditMode 57/57
  ([report](../../Artifacts/ForgottenRoads/R06/editmode-boot.json)). Play Mode: Play from Roads → Boot → Roads with the
  game
  scope parented to the application scope; pause → menu → "The Forgotten Roads" → Roads; menu → valley → restart → menu.
  Rebuilt `Roads_P0` loads saves S4 (night, remembered) and S7 (bridge restored) and the walker crosses the bridge (15.9
  m in 4.1 s); the closed crossing still blocks at the near bank
  ([log](../../Artifacts/ForgottenRoads/R06/playmode-log.txt)). The user's Roads slot was copied aside and restored.
- Verified (player build): `Builds/R06_Playtest/TheLastEmber.exe` built (0 errors, 207 MB, Boot is scene 0); it opens
  into the main menu and "The Forgotten Roads" loads Roads with a real mouse click
  ([menu](../../Artifacts/ForgottenRoads/R06/build/23_boot_menu.jpg),
  [roads](../../Artifacts/ForgottenRoads/R06/build/24_menu_to_roads.jpg)); the
  [player log](../../Artifacts/ForgottenRoads/R06/build/player-boot.log) has no exceptions (only offline
  `Curl error 6`).
- Fixed during the check: scene changes no longer pass the calling object's `destroyCancellationToken` (the load
  destroyed the caller and threw `OperationCanceledException` after a successful change).
- Open: the valley player/HUD are still built inline by `ValleySceneBuilder`; GDD and Docs/Content text is still in
  Russian and should be translated; an unknown process replaced the new `ApplicationLifetimeScope.cs` with an empty
  template once (12:22); it was restored and verified.

**2026-12-09 — R06 handoff check.** BLOCKED: external playtest results are not available in this session.

- Verified with `Get-ChildItem -Force 'Builds\R06_Playtest'`: `TheLastEmber.exe` and `TheLastEmber_Data` are present;
  the executable is 575,488 bytes. This confirms the build files exist, not that this copy was launched or re-tested.
- NOT TESTED: current build launch, gameplay by external players, and the N03/§20 observations.
- Next: distribute the build to 5–8 external players and record their unprompted answers and observations per N03; keep
  D/F work deferred until R06 is complete or the owner explicitly decides otherwise.

In the new area, reuse `PlayerController`, `EmberInput`, the camera, `Inventory`, `PlayerVitals`, UI Toolkit and
the VContainer composition. Extend `WorldClock` with dusk. Keep the form and allowed actions in the shared character
model.
Keep `HeatGrid` and the winter weather for the northern zones. For sound there are `AudioService`, `AudioCue` and
`MusicScheduler`. At
the start, the forest atmosphere, the hearth and the transformation cue are enough.

**2026-12-09 — R01, ArtLab follow-up.** Synthetic input verification PASS; R01 remains BLOCKED on physical keyboard
input and owner review.

- Opened `Assets/_Project/Scenes/Labs/R01_ForgottenRoads_ArtLab.unity` with `unity command scene open`; started Play
  Mode with
  `unity command editor.playmode start`. `unity command script eval` using `InputSystem.QueueStateEvent` verified
  Human → Spirit → Human
  with `T`, and `2` → Sunset (index 1), `3` → Night (2), `1` → Morning (0). These are injected Input System events, not
  physical key presses.
- Read-only review of the [contact sheet](../../Artifacts/ForgottenRoads/R01/contact_sheet.png) and
  [sunset 720p frame](../../Artifacts/ForgottenRoads/R01/wide_sunset_720p.png): the bright green hood remains prominent;
  the Spirit and
  night track are small at the wide scale, and the sunset reads olive. These observations do not constitute owner
  approval.
- `unity command console status`: 0 errors and 0 warnings; `unity command editor status`: ready, Play Mode stopped;
  `unity command scene list_open`: ArtLab is clean. Unity `7000.0.0a23`.
- NOT TESTED: physical keyboard input with the Game view focused. BLOCKED: owner review of silhouettes, track
  readability and palette,
  including whether to mute the green hood or change the model. Next: owner performs the focused key check and reviews
  the saved frames;
  keep R01 at the head of the queue until confirmed.

**2026-12-09 — ROADMAP 001, project audit.** DONE: reviewed the existing code, scenes, prefabs and recorded R01–R06
results; no gameplay code or Unity assets changed.

- Structure: five project scenes (`Boot`, `MainMenu`, `Valley_P0`, `Roads_P0`, ArtLab), with the first four enabled in
  Build Settings in that order; 11 game-owned prefabs include the application scope, Roads player, camera and HUD. Six
  project assembly definitions separate Core, Gameplay, Bootstrap, ArtLab, Editor and EditMode tests.
- Architecture: application-wide and scene scopes are present in `Runtime/Bootstrap/LifetimeScopes`; shared form
  rules/state, shelter and quest/save rules live in Core/gameplay, with authored scene/prefab references. Roads has its
  own scene and save flow; Valley retains its legacy form rules and save slot.
- R01–R06: R01 remains BLOCKED on focused physical-key verification and owner art review; R02–R05 retain their recorded
  Editor PASS evidence from §19 but were not replayed in this audit; R06 remains BLOCKED pending external playtest. The
  R06 playtest build files exist, but this audit did not launch that build.
- Unity/Pipeline checks (`7000.0.0a23`, Pipeline `1.0.1`): `unity command editor status` — ready, Play Mode stopped;
  `unity command console status` — 0 errors / 0 warnings; `unity command build get_settings` — `StandaloneWindows64`,
  enabled scene order Boot → MainMenu → Valley_P0 → Roads_P0; `unity command scene list_open` — ArtLab active and clean.
- Compilation/tests: `unity command script recompile` — `up_to_date`; `unity command test run --mode editor` — 57/57
  Passed; `unity command test list --mode playmode` — no tests available. PlayMode behavior was NOT TESTED. Evidence is
  the command output from this audit; no new screenshots, logs or build were generated.
- Findings / open issues: there is no PlayMode test coverage; R01 still needs a human art decision, and R06 needs 5–8
  external players. Pre-existing staged changes and the untracked ROADMAP were preserved. No new design decision was
  made; next ROADMAP task is 002 (compilation and asmdef audit).

**2026-12-09 — ROADMAP 002, compilation and asmdef audit.** DONE: no compiler errors or asmdef dependency cycles found;
no source or asmdef changes were needed.

- Unity/Pipeline verification (`7000.0.0a23`, Pipeline `1.0.1`): `unity command script recompile` returned `up_to_date`
  (no pending script compilation); `unity command console status` reported `compilationFailed=false`, `compiling=false`,
  0 errors and 0 warnings; `unity command editor status` reported ready. No clean rebuild was forced because the project
  was already up to date.
- Asmdef review: all six project assemblies (`Core`, `Gameplay`, `Bootstrap`, `ArtLab`, `Editor`, `Tests.EditMode`) have
  distinct names. Project references are layered from `Core` to `Gameplay`, then to `Bootstrap`/`ArtLab`, with `Editor`
  referencing project assemblies as an Editor-only assembly; the EditMode assembly is Editor-only and references `Core`.
  No project-assembly cycle was found, and Unity's current compilation state reports no errors.
- Tests were not run as they belong to the next ROADMAP task, 003. No source, asmdef, design decision, or unrelated
  working-tree change was modified. Next ROADMAP task is 003 (EditMode and PlayMode test verification).

**2026-12-09 — ROADMAP 003, test run.** PARTIAL: all 57 available EditMode tests passed; no PlayMode tests are
registered, so PlayMode behavior remains untested.

- Discovery: `unity command test list --mode editor` listed 57 tests in `LastEmber.Tests.EditMode`;
  `unity command test list --mode playmode` returned no tests.
- Execution: `unity command test run --mode editor` — PASS, 57/57 Passed (exit 0).
  `unity command test run --mode playmode --async-tests true` started without test output;
  `unity command test status --detail summary` reported `completed`, 0 total tests and `No selected tests found` (exit
  2). This is NOT TESTED, not a PlayMode test failure.
- Environment: Unity `7000.0.0a23`; `unity command editor status` — ready, Play Mode stopped;
  `unity command console status` — 0 errors, 0 warnings, `compilationFailed=false`, `compiling=false`.
- No code or Unity assets changed. ROADMAP 001–002 were removed from the active list as completed; their historical
  evidence remains above. Task 003 remains PARTIAL until PlayMode coverage is available; task 004 is not started.

**2026-12-09 — ROADMAP 003, PlayMode coverage.** DONE: added two lifecycle tests for `PlayerFormPresenter`; the current
EditMode and PlayMode suites pass.

- Added `Assets/_Project/Tests/PlayMode/LastEmber.Tests.PlayMode.asmdef` and `PlayerFormPresenterPlayModeTests.cs`.
  Tests cover start-up snapping to a restored form without a transition, animated form-change notification, and
  immediate snapping after restore. Test objects and tuning assets are destroyed during teardown.
- Verification: `unity command script recompile` triggered compilation; `unity command script recompile_status` reported
  `failed=false`, `compilationFailed=false`, and the Editor subsequently returned to ready.
  `unity command test list --mode playmode` — two tests discovered;
  `unity command test run --mode playmode --async-tests true` and `unity command test status --detail summary` — 2/2
  Passed, 0 failed or skipped; `unity command test run --mode editor` — all 57 tests Passed (exit 0).
- Environment: Unity `7000.0.0a23`; final `unity command editor status` — ready, not compiling, Play Mode stopped;
  `unity command console status` — 0 errors and 0 warnings. `git diff --check` exited 0 with only Git's LF/CRLF warning.
- Open observation: `Assets/_Project/Art/Materials/Roads/M_Roads_Ghost.mat` has an unstaged keyword/blend diff that
  appeared after the initial Git status; its source is unknown, it is not referenced by the test code, and it was left
  untouched. No design decision was made. ROADMAP 003 is removed from the active list; next is 004.

**2026-12-09 — ROADMAP 004, Boot and LifetimeScope.** DONE: verified application and scene DI, Boot startup, scene
transitions, and scene-scope disposal in Unity; no runtime source or Unity assets changed.

- Configuration review: `ApplicationLifetimeScope` is authored in Boot, validates its scene catalog and strings,
  registers `ISceneFlow` and application services, and survives scene changes. `MenuLifetimeScope` and both
  `GameLifetimeScope` instances reference it as parent; the scene catalog maps stable IDs to enabled build scenes in the
  order Boot → MainMenu → Valley_P0 → Roads_P0.
- Runtime evidence (`unity command editor.playmode start`, `unity command script eval`): starting Play Mode with ArtLab
  open passed through Boot back to ArtLab; starting with `Boot.unity` open entered `MainMenu`. The app scope count
  stayed at one and its container resolved `ISceneFlow`. Live Menu → Roads → Menu transitions resolved `MainMenu`,
  shared `EmberText`, menu `AudioService`, `PlayerController` and `PauseService`; each scene scope had the application
  scope as parent and was destroyed on leaving its scene. Pausing Roads set `Time.timeScale` to 0; unloading the Roads
  scope restored it to 1 through `PauseService.Dispose()`.
- Verification: `unity command build get_settings` — StandaloneWindows64, Boot → MainMenu → Valley_P0 → Roads_P0
  enabled; `unity command script recompile` — `up_to_date`; PlayMode — 2/2 Passed; EditMode — 57/57 Passed. Final Editor
  status was ready, Play Mode stopped, and `scene list_open` showed the original ArtLab scene loaded and clean.
- Console/open issues: final `console status` returned no entries and ground-truth 0 errors / 0 warnings
  (`compilationFailed=false`), while its aggregate counters showed 90 warnings and 16 logs; these accumulated entries
  were not attributed to this verification. A standalone Player build was not launched. No design decision was made;
  task 004 was removed from the active ROADMAP list, and task 005 is next.

**2026-12-09 — ROADMAP 005, two forms, player, inventory, camera and controls.** DONE: verified the current `Roads_P0`
scene and runtime behavior; no gameplay code or Unity assets changed.

- Authored/live wiring: the `Roads_P0` `PlayerRoot` prefab instance has one `PlayerController`, one shared capsule and
  Human/Spirit presentations. Its scene override connects the orthographic Main Camera; `TopDownFollowCamera` targets
  the same root, and the live `StrategyCamera` focus matched the player position after movement.
- Input/inventory: injected `KeyboardState` events through the enabled Input System keyboard. W produced `Move=(0,1)`
  and moved the root by approximately `(1.99,0,1.99)`; release returned movement input to zero. Tab toggled
  `InventoryOpen` on/off; `RoadsHud` binds that state to the bag and slot display. Physical keyboard presses in a
  focused Editor/build remain NOT TESTED.
- Shared state/forms: with a known Human baseline, `PlayerFormState.Transform` changed Human → Spirit → Human and
  updated the presenter; Human allowed Gather and refused Pulse, while Spirit refused Gather and allowed Pulse. The root
  reference, capsule count (1), position, HP (90) and 3 wood remained unchanged. Transactional Gather reports
  `Transforming` during the transition; the existing EditMode test covers the completion boundary.
- Runtime note: Play Mode began at clock `t=276` in Human; while it remained active the clock advanced past night
  (`t=491.9`) and the outdoor form rule selected Spirit. A forced Human restore was corrected to Spirit on the next tick
  at night, as expected; Play Mode was stopped and this transient state was discarded.
- Verification: `unity command script recompile` — `up_to_date`; EditMode — 57/57 Passed; PlayMode — 2/2 Passed.
  Editor — ready, Play Mode stopped; `scene list_open` — original ArtLab active and clean. Console ground-truth — 0
  errors / 0 warnings, `compilationFailed=false`; aggregate historical counters showed 90 warnings / 21 logs.
  `git diff --check` passed; no screenshot or Player build was produced.
- No design decision was made. ROADMAP 005 is removed from the active list; next sequential task is 006. Physical
  keyboard input remains an open manual check, alongside the R01 art review and focused key check recorded in §19–20.

**2026-12-09 — ROADMAP 006, transformations.** DONE: verified dusk, dawn, the authored shelter, death/respawn and Roads
save/load in the live `Roads_P0` scene; no runtime source or Unity assets changed.

- Runtime environment: Unity `7000.0.0a23`, Pipeline `1.0.1`; opened `Assets/_Project/Scenes/Roads_P0.unity` and started
  Editor Play Mode. The clock was advanced deterministically with `WorldClock.Restore` and `GameSession.Advance` through
  `unity command script eval` (not by waiting for a full real-time cycle): at `t=315` dusk remained Human, at `t=360`
  night changed an exposed player to Spirit, and crossing `t=600` dawn returned Human; both presentations settled
  without a transition left running.
- Shelter: the player inside the authored zone at `(-7.11, 0, 5.24)` and a lit prepared hearth remained Human at night.
  Leaving for 1 second started exposure; re-entry cancelled it. Extinguishing the hearth followed by 2.1 seconds
  unprotected changed the player to Spirit, as required by the two-second grace rule.
- Death/respawn: lethal damage in the live session reached `PlayerController.Die()` on the next frame and respawned at
  checkpoint `(0.50, 0, 1.20)` with HP restored to 100. Roads tuning sets `DeathDropFraction = 0`, so 3 wood, 2 stone
  and 1 `bridge_part` remained in inventory and no loot bag spawned; night form resolved to Spirit immediately without a
  transformation animation.
- Save/load: `RoadsSaves` wrote only to a newly created isolated directory under `Artifacts/ForgottenRoads/Roadmap006`,
  which was deleted after the checks. Loading a protected night snapshot restored the shelter position, burning hearth,
  Human form, HP 73, 3 wood and 1 `bridge_part`; a separate night snapshot with Human form outside an unlit shelter was
  reconciled to Spirit immediately, with no transition animation. `RoadsSaves.HasSave` was true before the check; the
  existing user save slot was not read or modified.
- Verification: `unity command script recompile` — `up_to_date`; EditMode — 57/57 Passed; PlayMode — 2/2 Passed. Final
  Editor status — ready, not compiling, Play Mode stopped; `scene list_open` — original `R01_ForgottenRoads_ArtLab`
  active and clean. Console had no returned entries; ground-truth 0 errors / 0 warnings (`compilationFailed=false`),
  aggregate counters 90 warnings / 26 logs. No build or screenshots were produced.
- No design decision or implementation change was needed. ROADMAP 006 is removed from the active list; next sequential
  task is 007. The clock test used controlled runtime time rather than a full real-time cycle; the existing R01
  physical-key/art review remains a separate open item.

**2026-12-09 — ROADMAP 007, action restrictions and item conservation across form changes.** DONE: closed a gap in the
existing form-action gate; inventory rules and save data were unchanged.

- Cause/fix: `FormRules.IsTransactional` omitted `Pickup`, `Hearth` and `UseItem`, allowing item transfers/consumption
  to pass `PlayerController.Permit` during the transformation window. Added these to the existing transaction set; they
  remain permitted in either stable form. Existing pending interactions still cancel on a form change, and inventory
  add/spend operations remain atomic.
- Regression evidence: the new `FormRulesTests.ItemTransactionsAreBlockedDuringFormTransition` cases for Pickup, Hearth
  and UseItem failed before the fix (all returned `Allowed` instead of `Transforming`) and passed after it (3/3). The
  full EditMode run listed 60/60 Passed, including shared-action availability and
  `SwitchingFormsKeepsSharedHealthItemsAndClock`; PlayMode passed 2/2.
- Live Unity check (`Roads_P0`): `PlayerController.Permit` denied all three actions during a transform and allowed them
  after `Form.Tick(TransitionSeconds)`; wood count stayed 0 → 0 → 0. No user save slot was accessed or changed.
- Verification: Unity `7000.0.0a23`; `unity command script recompile` — `up_to_date`;
  `unity command test run --mode editor --filter ItemTransactionsAreBlockedDuringFormTransition --filter-type testName` —
  3/3 Passed after the red reproduction; `unity command test run --mode editor` — 60/60 Passed;
  `unity command test run --mode playmode --async-tests true` and `unity command test status --detail summary` — 2/2
  Passed. `unity command editor status` — ready, Play Mode stopped; `scene list_open` — original ArtLab active and
  clean; `console status` ground truth — 0 errors and 0 warnings (`compilationFailed=false`).
- `git diff --check` passed. `git diff --cached --check` reported trailing spaces in the pre-existing staged
  `Assets/_Project/Tests/PlayMode.meta` and `LastEmber.Tests.PlayMode.asmdef.meta`; those unrelated files were left
  untouched. No design decision was made; ROADMAP 007 was removed from the active list and 008 is next. Existing R01
  physical-key/art review remains open.

**2026-12-09 — ROADMAP 008, first shelter.** DONE: verified the authored Roads shelter, protection boundary, fuel
interactions, night form choices, roof cutaway and contextual prompts in Unity; no gameplay code or Unity assets
changed.

- Runtime evidence (`Roads_P0`, Unity `7000.0.0a23`): outside the authored zone, the hearth exposed no prompt and could
  not be lit; inside, `[E] Light hearth` lit it once for free with 360 seconds. Repeating without wood did not add fuel.
  Adding one wood then interacting increased fuel to 480 seconds and consumed exactly one wood. The live configuration
  is 360 seconds prepared fuel, 120 seconds per wood and a 480-second cap.
- Boundary evidence: authored footprint is `3.8 × 3.8` with a `0.3` exit margin. A short exit during night exposure was
  cancelled on re-entry; 2.1 seconds continuously outside changed Human to Spirit, and re-entering did not change form
  until `[F] Take human form` was selected at the burning hearth. The zone remained inside at local X `2.19`, exited at
  `2.21`, stayed outside when returning to `2.19`, and re-entered at `1.85` (half-width `1.9`). At the exact calculated
  threshold `2.20`, the world/local float conversion evaluated just outside; this precision edge is recorded for
  observation, while the margin behavior with 1 cm clearance on either side passed. No source change was made.
- Visual evidence: `Artifacts/ForgottenRoads/Roadmap008_shelter_warning.png` shows the exposure warning;
  `Artifacts/ForgottenRoads/Roadmap008_shelter_inside.png` shows the roof cutaway and live `[E]` fuel / `[F]` form
  prompts. The inside HUD displayed the current fuel value and the shelter protection state.
- Verification: `unity command script recompile` — `up_to_date`; `unity command test run --mode all --async-tests true`
  and `unity command test status --detail summary` — 62/62 Passed (60 EditMode, including `FormDirectorTests`
  shelter/fuel cases, plus 2 PlayMode); 0 skipped or inconclusive. Editor returned to ready with Play Mode stopped and
  the original ArtLab scene active and clean. Final Console returned no entry details; ground truth: 0 errors, 0
  warnings and 2 logs, `compilationFailed=false`. Aggregate counters showed 134 warnings and 46 logs; the two current
  logs could not be identified from the status response.
- `git diff --check` passed. The global staged check still reports trailing whitespace in the pre-existing staged
  PlayMode `.meta` files; left untouched. No design decision was made (no §18 change); ROADMAP 008 was removed from the
  active list, next is 009. GDD §20 item R01 remains a separate open manual input/art review.

**2026-12-09 — ROADMAP 009, ghost traveler.** DONE: verified the existing authored route and static trace in live
`Roads_P0`; no gameplay code or Unity scene assets changed.

- Implementation review: `RoadsQuestBuilder` authors four route nodes; `EchoWalker` moves the traveler on the night
  clock, reaches the last node after about 15.2 night-seconds, and fades after `PassedAfter = 18.193434` seconds.
  `QuestTrace` then exposes the static slab mark for the remaining night and allows the spirit to remember it; no escort
  or distance-to-echo condition gates quest progress.
- Live evidence (Unity `7000.0.0a23`): at 8.27 night-seconds the visible traveler was at `(0.58, 0, 0.35)`, 0.86 m from
  the player, with the Q01 night objective active. At 18.55 seconds the traveler was hidden and trace visual/prompt were
  active while the controlled test player was 38.6 m away. Returning to the slab as Spirit passed
  `PlayerController.Permit(RememberTrace)` and remembering the trace advanced Q01 to “Return to the slab in human form
  and retrieve the bridge part.” The frame at `Artifacts/ForgottenRoads/Roadmap009_echo.png` shows the night objective,
  traveler and blue slab mark; the artifact is local and ignored by the repository's `artifacts/` rule.
- Verification: `unity command script recompile` — `up_to_date`; `unity command test run --mode all --async-tests true`
  and `unity command test status --detail summary` — 62/62 Passed, 0 failed/skipped/inconclusive.
  `unity command editor status` — ready, Play Mode stopped; original `R01_ForgottenRoads_ArtLab` active and clean.
  `unity command console status` — no returned entries; ground truth 0 errors and 0 warnings
  (`compilationFailed=false`), 2 current logs. `git diff --check` passed with only the existing LF/CRLF normalization
  warning.
- No design decision was made (§18 unchanged). ROADMAP 009 is removed from the active list; next is 010. R01
  physical-key/art review and R06 external playtest remain separate open items. Existing staged changes were left
  untouched; `git diff --cached --check` still reports EOF blank lines in staged `.agents/skills/unity-cli` and
  `.claude/skills/unity-cli` docs plus trailing whitespace in the two PlayMode `.meta` files. The screenshot remains
  local/ignored and was not force-staged.

**2026-12-09 — ROADMAP 010, repeat the missed night trace.** DONE: verified the existing Q01 recurrence in live
`Roads_P0`; no runtime code, tests, or Unity assets were changed.

- Design/implementation: GDD §§4.1/5.1 require a guaranteed repeat within the next cycle without restarting the
  introduction. Q01 remains at stage 0 (`available`) until the trace is remembered; `QuestPresenter` opens it at night,
  `EchoWalker` derives its route from the current night's elapsed time while Q01 is at that stage, and `QuestTrace`
  becomes readable after the echo passes.
- Live evidence (Unity `7000.0.0a23`; `unity command scene open Assets/_Project/Scenes/Roads_P0.unity`,
  `unity command editor.playmode start`, controlled `unity command script eval`, then
  `unity command editor.playmode stop`; deterministic `session.Clock.Restore`, not real-time waiting): on the first
  night at +8 s, the echo was visible and the Q01 objective was active. At `PassedAfter = 18.193434` s the trace was
  readable and intentionally left untouched. At dawn Q01 remained at stage 0 and the trace was unavailable; during the
  next night the echo appeared again at +8 s, and after the same threshold the trace was readable with
  `[E] Remember trail`. Q01 remained at stage 0; no user save was read or written, and Play Mode was stopped to discard
  the controlled runtime state.
- Verification: `unity command script recompile` — `up_to_date`;
  `unity command test run --mode all --async-tests true` + `unity command test status --detail summary` — 62/62 Passed
  (60 EditMode, 2 PlayMode; 0 failed/skipped/inconclusive). Editor — ready, Play Mode stopped; original
  `R01_ForgottenRoads_ArtLab` active and clean.
  `unity command console get --since 22 --since-session d11576fbe58f45beb7f9afbedc6001cf --level log` returned only the
  four TestResultCollector start/finish logs for those two passing suites. Final Console ground truth — 0 errors and 0
  warnings (`compilationFailed=false`); 2 current logs. The retained buffer still held 22 warnings from the initial
  snapshot. `git diff --check` passed; Git only warned about LF/CRLF normalization.
- No design decision was made (§18 unchanged). This acceptance was validated through the controlled live scenario; the
  full in-game cycle was not awaited and there is no dedicated recurrence regression test. ROADMAP 010 is removed from
  the active list; 011 is next. R01 physical-key/art review and R06 external playtest remain independent open items.

**2026-12-09 — ROADMAP 011, Q01 cache and bridge part.** DONE: verified the existing cache flow with a full inventory,
retry, repeat interaction and death/respawn in live `Roads_P0`; no runtime code, tests, Unity assets or user saves were
changed.

- Design/implementation: GDD §§4.1, 8.3, 13 and 16 require the bridge part to remain in the cache when the bag is full,
  to be granted once with the Q01 stage transition, and to be protected from death loss. `QuestCache.Interact` checks
  capacity before adding and advancing the quest; `ItemIds.IsOrdinary` excludes `bridge_part`. Roads P0 tuning sets
  `DeathDropFraction = 0`.
- Live evidence (Unity `7000.0.0a23`; `Roads_P0`; controlled `unity command script eval --code`, followed by stopping
  Play Mode): the probe called `QuestCache.Interact` directly after `PlayerController.Permit(OpenCache)` allowed the
  human-form action; physical keyboard input was not tested. At Q01 stage 1, a 16-slot bag containing wood rejected the
  cache interaction with “Inventory full.”, kept stage 1 and contained zero parts (wood 16). After freeing one slot,
  interaction advanced to stage 2 and granted exactly one part (wood 15); repeating left stage 2/part count 1 and showed
  “There is nothing else here.”
- Death/respawn evidence: lethal damage after obtaining the part respawned at checkpoint `(0.50, 0, 1.20)` with HP 100;
  Q01 remained stage 2, inventory remained 1 `bridge_part` + 15 wood, and no loot bag spawned (configured death-drop
  fraction 0). No save slot was accessed. The positive-fraction death-drop rule was not exercised in this Roads P0
  scenario.
- Verification: `unity command script recompile` — `up_to_date`;
  `unity command test run --mode all --async-tests true` + `unity command test status --detail summary` — 62/62 Passed,
  0 failed/skipped/inconclusive. `unity command console status` — 0 errors/warnings, `compilationFailed=false`; Editor
  ready, Play Mode stopped, original `R01_ForgottenRoads_ArtLab` active and clean. Aggregate buffer held 22 historical
  warnings and 8 logs; ground truth showed 0 warnings and 2 current logs. `git diff --check` passed; Git reported only
  LF/CRLF normalization warnings.
- No design decision was made (§18 unchanged). ROADMAP 011 is removed from the active list; 012 is next. R01 manual/art
  review and R06 external playtest remain independent open items.

**2026-12-09 — ROADMAP 012, Q01 bridge repair.** DONE: verified the existing atomic repair, stage-driven crossing and
physical traversal in live `Roads_P0`; no runtime code, tests or Unity assets changed.

- Implementation review: `QuestRestoreSite` exposes Restore at Q01 stage 2, refuses a resource shortfall before changing
  inventory or quest stage, and spends the authored cost of 3 Wood, 2 Stone and 1 `bridge_part` when advancing to
  stage 3. `QuestStageView` enables the bridge span and rails and disables the crossing blocker at stage 3;
  `story.bridge.done` is recorded.
- Live evidence (Unity `7000.0.0a23`, controlled `unity command script eval --file` in Editor Play Mode): with Q01 at
  stage 2 and 2 Wood, 2 Stone and 1 `bridge_part`, `PlayerController.Permit(Restore)` allowed the action. The prompt
  showed `Need 1 Wood`; interaction kept stage 2 and all counts unchanged. Before repair, capsule movement from X 5.4
  stopped at X 7.22 against the blocker. After adding the missing Wood and interacting, stage became 3, all 3 Wood / 2
  Stone / 1 part were spent, the span and rails were active, the blocker was inactive, and the story flag was recorded.
  Repeating interaction kept stage 3 and did not spend more Wood.
- Physical traversal used `TopDownCharacter.SetMoveInput` with the capsule: Human by day crossed from `(5.4, 0, 1.25)`
  to `(15.04, 0, 3.37)`; Spirit at night returned to `(5.26, 0, 1.16)`. The probe invoked `QuestRestoreSite.Interact`
  directly after checking `PlayerController.Permit`; physical E input was not tested. The controlled quest, inventory,
  clock and form state was discarded by stopping Play Mode; no user save was read or written.
- Verification: `unity command script recompile` — `up_to_date`; `unity command test run --mode all --async-tests true`
  and `unity command test status --detail summary` — 62/62 Passed (60 EditMode, 2 PlayMode; 0
  failed/skipped/inconclusive). Final Console ground truth — 0 errors and warnings, `compilationFailed=false`;
  `console get --since 34 --level error` returned no entries. Editor ready, Play Mode stopped, original
  `R01_ForgottenRoads_ArtLab` active and clean. `git diff --check` was run after the documentation update.
- No design decision was made (§18 unchanged). ROADMAP 012 is removed from the active list; 013 is next. R01
  physical-key/art review and R06 external playtest remain separate open items.

**2026-12-09 — ROADMAP 013, Q01 saves across stages and forms.** DONE: verified the existing `RoadsSaves` round trip for
every Q01 stage in both forms; no gameplay code or Unity assets changed.

- Implementation review: `RoadsSaves.Capture` persists `QuestLog.Capture()` and the current form; load restores quest
  state and form, then requests `FormDirector` reconciliation against the clock and sanctuary. Both forms are valid at
  night inside the burning shelter, so the test used that controlled state for every stage.
- Live evidence (Unity `7000.0.0a23`, `Roads_P0`, Editor Play Mode): for each Q01 stage 0–3 and each form (`Human`,
  `Spirit`), the probe saved using the real `RoadsSaves.SaveAsync`, cleared the quest and changed to the opposite form,
  then loaded through `RoadsSaves.LoadAsync`. All 8 combinations restored the exact stage and form immediately and
  retained both after `session.Advance` processed form resolution. The probe used a unique temporary directory under
  `Artifacts/ForgottenRoads` and deleted it in `finally`; the normal user save slot was not read or written.
- Verification: `unity command script eval --file Artifacts\ForgottenRoads\Roadmap013_probe.cs` — 8/8 scenarios passed
  without warnings; the temporary probe was removed. `unity command test run --mode all --async-tests true` +
  `unity command test status --detail summary` — 62/62 Passed (60 EditMode, 2 PlayMode; 0 failed/skipped/inconclusive).
  `unity command script recompile` — `up_to_date`. Console ground truth — 0 current errors and warnings,
  `compilationFailed=false`; `console get --since 34 --since-session d11576fbe58f45beb7f9afbedc6001cf --level error`
  returned no entries. Editor ready, Play Mode stopped, original `R01_ForgottenRoads_ArtLab` active and clean;
  `auto-tick` restored to disabled.
- Scope note: this was a controlled same-session persistence round trip through the real file-backed service;
  process-restart recovery and clicking the HUD save/load buttons were not separately exercised. No design decision was
  made (§18 unchanged). ROADMAP 013 is removed from the active list; 014 is next. R01 physical-key/art review and R06
  external playtest remain separate open items.

**2026-12-09 — ROADMAP 014, first-session orientation.** DONE: verified the existing Roads opening against §§5/5.1 and
increased the Roads control strip's readability; no new tutorial, cutscene, gameplay rule or save field was added.

- Implementation/design: the fresh-start path in `RoadsHud.Start` shows `story.awake`; the localized control strip leads
  with movement keys and lists the available actions. `RoadsHud.uss` styles it as a high-contrast, medium-weight 22 px
  panel. `EmberTuning_Roads` starts at 270 s in a 360 s day with a 45 s dusk, so the first night arrives about 90 s
  after start; the existing `QuestPresenter` and `FormDirector` open Q01 and resolve the form without a blocking
  cutscene. The localized strings were already present in the pre-staged diff.
- Live evidence (Unity `7000.0.0a23`, fresh-start path in `Roads_P0`, controlled clock advancement in Editor Play Mode):
  initial state `Elapsed=270.17`, `SecondsToNight=89.83`, Day/Human; at `315.24`, dusk and the HUD warning about
  changing form outside shelter; at `360.13`, outside shelter, Spirit and Q01 stage 0; at eight night-seconds,
  `EchoWalker` active. HUD goal: “At night, inspect the trail by the stone slab near the bridge in spirit form.” No user
  save contents were loaded or written (`ContinueRequested=false`; the usual save-availability check only
  enables/disables Continue).
  Frames: [first session](../../Artifacts/ForgottenRoads/Roadmap014_first_session.png) · [first night](../../Artifacts/ForgottenRoads/Roadmap014_first_night.png);
  both are local/ignored artifacts.
- Verification: `unity command script recompile` — `up_to_date`;
  `unity command test run --mode all --async-tests true` + `unity command test status --detail summary` — 62/62 Passed,
  0 failed/skipped/inconclusive. `unity command console status` — ground truth 0 errors/warnings,
  `compilationFailed=false`; `console get --since 34 --since-session d11576fbe58f45beb7f9afbedc6001cf --level error` —
  no entries. Editor ready, Play Mode stopped, `R01_ForgottenRoads_ArtLab` active and clean. `git diff --check` passed
  after this documentation update.
- Scope: fresh start was triggered through the menu handler and clock advanced deterministically; physical keyboard
  input and external usability testing were not performed. No design decision was made (§18 unchanged); R01
  physical-key/art review and R06 external playtest remain separate open items. ROADMAP 014 is removed from the active
  list; 015 is next.

**2026-12-09 — ROADMAP 015, ArtLab transfer to the playable world.** DONE: verified that `Roads_P0` already reuses the
ArtLab world and presentation; no runtime code, project assets or scene files needed changes.

- Implementation: `RoadsArtLabBuilder.Build` and `RoadsSliceBuilder.BuildSlice` share `BuildAssets`, `BuildGround`,
  `BuildHouse`, `BuildBridgeAndRuins`, `BuildForest`, `BuildCrossing` and `BuildFormRig`; the playable scene adds
  `BuildAtmosphere`, which drives the authored day/dusk/night palette from the Roads clock. This is one authored visual
  kit, not a second asset path.
- Live evidence (Unity `7000.0.0a23`, controlled Editor Play Mode in `Roads_P0`): at `Elapsed=335.36`, Dusk/Human showed
  the warm road and campfire while the night trace was hidden. At `Elapsed=422.76`, Night/Spirit, Q01 stage 0 and
  `EchoWalker.HasPassedTonight=true`; the static trace was visible by the slab with the `[E] Remember trail` prompt.
  Frames: [dusk](../../Artifacts/ForgottenRoads/Roadmap015_dusk_before.png) · [trace](../../Artifacts/ForgottenRoads/Roadmap015_trace_before.png);
  local/ignored artifacts.
- Verification: `unity command script recompile` — `up_to_date`;
  `unity command test run --mode all --async-tests true` + `unity command test status --detail summary` — 62/62 Passed,
  0 failed/skipped/inconclusive. Console ground truth — 0 errors and warnings (`compilationFailed=false`);
  `console get --since 45 --level error` returned no entries. Editor ready, Play Mode stopped, original
  `R01_ForgottenRoads_ArtLab` active and clean.
- Scope/open issues: the clock and player position were controlled for visual inspection; no user save was loaded or
  written, and physical keys were not tested. No design decision was made (§18 unchanged). ROADMAP 015 is removed from
  the active list; 016 is next. R01 remains BLOCKED pending physical-key testing and owner art review, including
  approval of the human silhouette and its green wardrobe; R06 still awaits external players.

**2026-12-09 — ROADMAP 016, first-night soundscape.** PARTIAL: the first-night audio path is wired and technically
verified in `Roads_P0`; human listening and track-specific license review remain open, so 016 stays active.

- Changes: `RoadsSliceBuilder` authors `GameSoundscape` with the existing Valley profile; `GameSoundscape` fades its
  warm layer from `Sanctuary.IsProtected` as well as gameplay warmth (no `HeatGrid`/`PlayerVitals` rule change).
  `RoadsQuestBuilder` assigns `Sfx_EchoAppears`, a spatial Kenney CC0 bell (`impactBell_heavy_001.ogg`, 2–18 m);
  `EchoWalker` plays it on appearance through the existing `AudioService`. `Sfx_FormShift` remains the transformation
  cue. No new audio pack was added.
- Live evidence (Unity `7000.0.0a23`, forward-only Editor Play Mode in `Roads_P0`): with `Vitals.IsWarm=false`, a lit
  protected home reached warm-layer gain 1.0; dusk at 335 s remained Human, night at 360 s opened Q01 stage 0, and a
  requested Human→Spirit change returned `Changed` with `impactBell_heavy_000` playing. At night +4.5 s, the echo
  appeared and `impactBell_heavy_001` played; at `PassedAfter=18.193434` s the trace was visible. The first Calm music
  started during that same night at world clock 477.20 s with the `Echoes` clip playing and `AudioListener.volume=1`.
  Leaving the shelter preserved the same music source and advanced its playback time from 59.285 to 59.413 s; re-entry
  restored protection and warm-layer gain 1.0.
- Verification: `unity command script recompile` — `up_to_date`; `unity command test run --mode all --async-tests true`
  and `unity command test status --detail summary` — 62/62 Passed, 0 failed/skipped/inconclusive.
  `unity command console status` — ground truth 0 errors/warnings (`compilationFailed=false`);
  `console get --since 98 --level error` — no entries. Editor ready, Play Mode stopped, original
  `R01_ForgottenRoads_ArtLab` active and clean. `git diff --check` passed for docs and C# (Git only reported LF/CRLF
  normalization); the `Roads_P0.unity` diff check returned exit 2 on Unity-serialized empty `m_Name:` whitespace at line
  44707, left untouched.
- Not tested: human audition/volume-balance review. The played `Echoes` track remains `VERIFY PER TRACK` in §21 (the
  general Scott Buckley library statement is recorded, but its individual track page was not checked); artistic fit is
  not claimed. No user save was read or written. ROADMAP 016 remains the first active task pending listening and license
  review; 017 is next after 016 closes. R01 and R06 remain independent open items.

**2026-12-09 — ROADMAP 017, repeatable Windows Standalone build.** DONE: produced and launched a fresh
`StandaloneWindows64` player using the project's enabled build scenes; the existing `Builds/R06_Playtest` build was left
untouched.

- Build configuration: no Unity Build Profile or `UnityCliConfig.json` exists.
  `ProjectSettings/EditorBuildSettings.asset` enables `Boot.unity` → `MainMenu.unity` → `Valley_P0.unity` →
  `Roads_P0.unity`; Boot is the first player scene. Used Unity CLI `1.3.0` and Editor `7000.0.0a23`.
- Build command:
  `unity build . --target StandaloneWindows64 --output Builds\Roadmap017\TheLastEmber.exe --allow-dirty-build --timeout 1200 --format json`.
  Result: success via the open Editor (`build_07951158229c`), output `Builds/Roadmap017/TheLastEmber.exe` (575,488
  bytes) and `TheLastEmber_Data`; the CLI wrote `Builds/Roadmap017/TheLastEmber.provenance.json` with `outcome=success`,
  `target=StandaloneWindows64`, Editor version, package set, source revision `ca844ca337f1de4a40dfa18ba2fbefd94e3181ef`
  and `dirty=true`. This records how to repeat the build but is not a clean-checkout or release build: the pre-existing
  working tree was dirty, so `--allow-dirty-build` was necessary. The output directory is ignored by Git; no project
  source or existing build was changed.
- Player smoke check: `unity build run . --build-path Builds\Roadmap017\TheLastEmber.exe` returned a native process;
  `TheLastEmber` responded with window title `The Last Ember`. This confirms launch/startup, not menu navigation or
  physical input. The Player remains open for manual inspection.
- Verification: `unity command script recompile` — `up_to_date`; `unity command test run --mode all --async-tests true`
  and `unity command test status --detail summary` — 62/62 Passed, 0 failed/skipped/inconclusive. Final
  `unity command console status` — 0 current errors/warnings, `compilationFailed=false`; no new error entries. The build
  emitted two dependency warnings from VContainer (`CS0414` and `UAC0005`) and the CLI noted that the open Editor's
  active build target switched to `StandaloneWindows64`; no project-owned compile warnings were reported.
- Scope/open issues: the build is a local verification artifact from dirty source, not a release candidate or proof of
  byte-for-byte deterministic output. No user save was loaded or written. ROADMAP 017 is removed from the active list;
  018 follows once the pending 016 human listening/license checks are resolved. R01 and R06 remain separate open items.

**2026-12-09 — ROADMAP 016 follow-up, individual music license checks.** PARTIAL: official track pages confirm CC BY 4.0
for all five tracks currently referenced by the soundscape profile; human listening and volume-balance review remain
open.

- License evidence: the configured dawn, hearth and Calm pool tracks are `Snowfall` (`sb_snowfall.mp3`), `Midvinter`
  (`sb_midvinter.mp3`), `The Long Dark` (`TheLongDark.mp3`), `Echoes` (`Echoes.mp3`) and `Katabasis I`
  (`Katabasis_I.mp3`). Their individual official
  pages [Snowfall](https://www.scottbuckley.com.au/library/snowfall), [Midvinter](https://www.scottbuckley.com.au/library/midvinter), [The Long Dark](https://www.scottbuckley.com.au/library/the-long-dark), [Echoes](https://www.scottbuckley.com.au/library/echoes)
  and [Katabasis I](https://www.scottbuckley.com.au/library/katabasis-i) state CC BY 4.0, including commercial use with
  attribution. The required credit format remains recorded below in §21.
- Verification: official artist track pages fetched and checked on 2026-12-09; configured clip names cross-checked
  against `AudioAssetsBuilder`. No Unity compile or tests run because this was a documentation-only update;
  `git diff --check` is recorded after the edit.
- Not tested/open: a human has not auditioned the tracks in the game or reviewed relative loudness, so artistic fit is
  not claimed. Other Scott Buckley library files not assigned by the soundscape profile remain `VERIFY PER TRACK`.
  ROADMAP 016 remains the active task; 018 is queued after its listening review.

**2026-12-09 — ROADMAP 018, internal end-to-end playtest.** DONE: in `Roads_P0` Play Mode, followed Q01 from stage 0
through the bridge repair and physically traversed the opened crossing; no gameplay code or Unity assets changed.

- Live evidence: the trace was unavailable in Day/Human (hidden and `Permit(RememberTrace)=false`), then became readable
  on a later Night/Spirit run. At the slab, the `[E] Remember trail` prompt was visible; distance `1.131 m`, prompt and
  `PlayerController.Permit` passed, and the 0.6 s interaction advanced Q01 `0→1` and recorded `story.bridge.echo`. At
  dawn (`WorldClock.Restore(1200f, ...)`), `FormDirector` returned the player to Human while preserving stage 1. The
  cache at `1.130 m` passed prompt/permission and advanced `1→2`, granting exactly one `bridge_part`; resources remained
  6 Wood / 4 Stone.
- Repair and traversal: at the mechanism, Human/Restore was permitted at `1.072 m`; after its 1 s interaction Q01
  advanced `2→3` and inventory changed from 6 Wood / 4 Stone / 1 `bridge_part` to 3 / 2 / 0. `QuestStageView` showed
  `Bridge` and `BridgeRails` active and `CrossingBlocker` and `BrokenCrossing` inactive. The physical
  `TopDownCharacter.SetMoveInput` path moved from `(6.29, 2.35)` to `(15.33, 3.40)`, `0.291 m` from the far-bank
  checkpoint.
  Evidence: [trace prompt](../../Artifacts/ForgottenRoads/Roadmap018_trace.png) · [repaired crossing](../../Artifacts/ForgottenRoads/Roadmap018_bridge.png);
  local/ignored artifacts.
- Verification: Unity CLI `1.3.0`, Editor `7000.0.0a23`; `unity recompile --project-path ...` — `up_to_date`, 0
  errors/warnings; `unity command test run --mode all --async-tests true` and `test status --detail summary` — 62/62
  Passed, 0 failed/skipped/inconclusive. Console ground truth — 0 current errors/warnings (`compilationFailed=false`, 2
  current logs); aggregate buffer had 69 warnings / 45 logs. `console get --since 110 --level error` — no entries.
  Editor ready, Play Mode stopped. `git diff --check` and `git diff --cached --check` passed; Git reported only LF/CRLF
  normalization warnings for the worktree diff.
- Scope/open issues: movement used the real game motor, but interactions called the existing `IInteractable.Interact()`
  only after checking in-game distance, prompt and `Permit`; physical keyboard input and external-player usability were
  not tested. Time was controlled to reach the next night/day; no user save was read or written. No design decision was
  made (§18 unchanged). ROADMAP 018 is removed from the active list; ROADMAP 016 remains PARTIAL pending human listening
  and volume-balance review. R01's physical-key/art review and R06's external playtest remain independent blockers.

**2026-12-09 — ROADMAP 016, human listening and volume review.** DONE: the user auditioned the live first-night
`Roads_P0` mix and approved its relative balance and tone; no audio settings changed.

- Listening state (Unity `7000.0.0a23`, Editor Play Mode): `Roads_P0`, elapsed `391.56 s`, Night/Spirit, Q01 stage 0.
  `Echoes` was playing during fade-in (`AudioSource.volume=0.092`) alongside snowfall (`0.21`) and cold wind (`0.55`).
  These are source gains, not perceived loudness measurements.
- Feedback: music-to-ambience balance was rated balanced and the first-night tone was rated fitting. This closes the
  outstanding human listening/volume-balance review for the first-night mix; it does not claim an individual audition of
  unassigned library tracks. No gains or design decisions changed; §18 remains unchanged.
- Verification: Unity CLI `1.3.0`, Editor `7000.0.0a23`; `unity recompile` — `up_to_date`, 0 errors/warnings;
  `unity command test run --mode all --async-tests true` — 62/62 Passed, 0 failed/skipped/inconclusive. Final Console
  ground truth — 0 errors/warnings and no new error entries. Editor returned to clean `Boot.unity`, Play Mode stopped.
  The user's live listening feedback applies to the mix described above.
- Scope: no gameplay code or Unity assets changed; no user save was read or written. ROADMAP 016 is removed from the
  active list; ROADMAP 019 is next. R01 and R06 remain independent open items.

**2026-12-09 — ROADMAP 019, `Assets/_Project` structure.** DONE: the required project-owned root layout is present;
added the missing `Content` folder without moving existing assets.

- Audit: `Runtime`, `Editor`, `Tests`, `Content`, `Art`, `Audio`, `UI`, `Scenes` and `Settings` now exist under
  `Assets/_Project`. `Content` is an empty root, ready for authored gameplay definitions/catalogs. The project also
  retains its existing `Prefabs` and `Localization` roots. `Runtime` has `Core`, `Gameplay`, `Bootstrap`,
  `Infrastructure` and `UI`; `Tests` has EditMode and PlayMode assemblies.
- Change: Unity Pipeline `asset create_folder` created `Assets/_Project/Content` (GUID
  `92d29a8db28a7f14bb7af0af70191727`). Existing profiles and definitions in `Settings/Gameplay`, `Settings/Quests`,
  rendering settings and scene flow remain at their current paths; no assets or references were migrated.
- Verification: Unity `7000.0.0a23`; `unity recompile --project-path ...` — `up_to_date`, 0 errors/warnings.
  `unity command test run --mode all --async-tests true` + `test status --detail summary` — 62/62 Passed, 0
  failed/skipped/inconclusive. Console ground truth — 0 errors/warnings (`compilationFailed=false`);
  `console get --since 118 --since-session d11576fbe58f45beb7f9afbedc6001cf --level error` returned no entries.
  `Assets/_Project/AGENTS.md` documents the Content/Settings boundary and GUID-preserving migration rule.
- Scope: no runtime behavior or serialized asset paths changed; no design beyond the folder convention was introduced.
  ROADMAP 019 is removed from the active list; 020 is next. R01 and R06 remain independent open items.

**2026-12-09 — ROADMAP 020, Runtime module layout.** DONE: added the required `Application`, `Infrastructure` and `UI`
roots, and moved UI/world-presentation components into a one-way `LastEmber.UI` assembly without changing their
serialized script GUIDs.

- Changes: moved `GameHud`, `RoadsHud`, `AtmospherePresenter`, `SnowMaskPresenter` and `QuestStageView` to
  `Assets/_Project/Runtime/UI` and namespace `LastEmber.UI`; created `LastEmber.UI.asmdef` with references to Core,
  Gameplay, RP Core, RD.SceneFlow and VContainer. Updated Bootstrap and Editor assembly references and the
  scene-generation imports. `PauseService.SaveOperationInProgress` is now public for the UI assembly's existing
  save-operation coordination; behavior is unchanged.
- Structure: Runtime now contains `Core`, `Application`, `Gameplay`, `Infrastructure`, `Bootstrap`, `UI` and the
  existing `ArtLab`. Correction to the ROADMAP 019 audit above: immediately before this task, only `ArtLab`,
  `Bootstrap`, `Core` and `Gameplay` existed under Runtime; the earlier statement that `Infrastructure` and `UI` were
  already present was inaccurate. `Application` and `Infrastructure` remain empty until their corresponding use
  cases/adapters exist. `QuestPresenter` remains in Gameplay because it advances progression; `PlayerFormPresenter`
  remains coupled to `PlayerController` and is deferred to ROADMAP 023.
- Verification: Unity `7000.0.0a23`; `script recompile_status` — completed, `failed=false`, `compilationFailed=false`;
  final Console ground truth — 0 current errors and 0 current warnings, with no new errors after the final compile.
  EditMode + PlayMode — 62/62 Passed, 0 failed/skipped/inconclusive. Editor ready; Play Mode stopped. Moved `.meta`
  files retain their GUIDs; `QuestStageView` was checked against its staged pre-move `.meta`
  (`3896ab2db797f7b44923f9dcf62b6ebf`). `git diff --check` passed; `git diff --cached --check` reports only trailing
  spaces in Unity-generated blank YAML fields of `LastEmber.UI.asmdef.meta`.
- Scope/open issues: the first recompile attempts exposed and fixed the missing RP Core reference and cross-assembly
  visibility for `SaveOperationInProgress`; the final compile is clean. Recompile output listed 22 warnings from
  Unity/package code, not project-owned sources; final Console has none currently. No gameplay visual/runtime behavior
  changed or was separately auditioned. ROADMAP 020 is removed from the active list; 021 is next. Existing staged and
  unstaged work remains preserved; R01 and R06 remain independent open items.

**2026-12-09 — ROADMAP 021, asmdef dependency graph.** DONE: audited all eight project-owned asmdef files; no assembly
cycles or `Gameplay → UI` dependency were found.

- Graph (`A → B` means assembly A references B): `Core → ∅`; `Gameplay → Core`; `UI → Core, Gameplay`;
  `Bootstrap → Core, Gameplay, UI`; `ArtLab → Gameplay, UI`; `Editor → Core, Gameplay, Bootstrap, ArtLab, UI`;
  `EditMode tests → Core`; `PlayMode tests → Core, Gameplay, UI`. External Unity, RD and VContainer references are
  outside this project-owned graph. A targeted source search also found no `LastEmber.UI` reference in
  `Runtime/Gameplay`.
- Verification: Unity CLI `1.3.0`, Editor `7000.0.0a23`;
  `unity recompile --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` — `up_to_date`, 0
  errors/warnings;
  `unity command test run --mode all --async-tests true --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json`
  followed by
  `unity command test status --detail summary --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` —
  62/62 Passed, 0 failed/skipped/inconclusive.
  `unity command console status --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` — 0 current
  errors/warnings, `compilationFailed=false`;
  `unity command console get --since 320 --level error --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` —
  no entries. Editor ready, Play Mode stopped.
- Scope: no asmdef or runtime code changes were needed; this was a verification and documentation task.
  `git diff --check -- Docs/Design/GDD.md Docs/ROADMAP.md` and
  `git diff --cached --check -- Docs/Design/GDD.md Docs/ROADMAP.md` passed; Git reported only LF/CRLF normalization
  warnings for the worktree. ROADMAP 021 is removed from the active list; 022 is next. Existing staged and unstaged
  changes were preserved; R01 and R06 remain independent open items.

**2026-12-09 — ROADMAP 022, VContainer scopes.** DONE: verified the persistent application scope and the menu/region
scene-child scopes in both authored game worlds; no code or Unity assets needed changes.

- Wiring: `Boot.unity` owns the `ApplicationScope` prefab (`ApplicationLifetimeScope`, `DontDestroyOnLoad`). `MainMenu`,
  `Valley_P0` and `Roads_P0` each serialize a parent reference to `ApplicationLifetimeScope`; the scene builders apply
  the same reference. The application container provides `SceneCatalog`/`ISceneFlow`, `EmberText` and settings;
  `MenuLifetimeScope` and `GameLifetimeScope` own their scene registrations. The project keeps one `GameLifetimeScope`
  per single-scene region rather than adding an unused intermediate world scope.
- Runtime evidence: Unity `7000.0.0a23`, CLI `1.3.0`. `Boot → MainMenu` built both containers; the menu parent was the
  application scope, and it resolved identical application instances of `EmberText`, `ISceneFlow` and `SettingsPage`,
  plus its local `AudioService`, `MainMenu` and `MenuSoundscape`. `ISceneFlow.ChangeSceneAsync(SceneIds.Roads)` and
  `ChangeSceneAsync(SceneIds.Valley)` each produced a child game scope with the same application parent/text and
  resolvable `GameSession`, `PlayerController`, `EmberTuning` and `PauseService`.
- Lifetime evidence: pausing each game and changing back to `MainMenu` destroyed the game scope and restored
  `Time.timeScale` to `1`; the same application scope remained ready. Re-entering Roads created a new `GameSession`
  while reusing the application scope. Valley and Roads `ContinueRequested` remained false; no explicit save/load action
  was invoked. Play Mode ended stopped on `Boot.unity`, `Time.timeScale=1`.
- Verification: `unity command editor.playmode start` / `stop` and targeted `script eval` probes exercised the scene
  transitions and resolver assertions.
  `unity recompile --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` — `up_to_date`, 0
  errors/warnings.
  `unity command test run --mode all --async-tests true --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` +
  `test status --detail summary` — 62/62 Passed, 0 failed/skipped/inconclusive. Final Console status and
  `console get --since 331 --since-session d11576fbe58f45beb7f9afbedc6001cf --level error` — 0 current errors/warnings,
  no new errors; Editor ready on `Boot.unity`, Play Mode stopped and `Time.timeScale=1`.
- Scope/open issues: the existing VContainer wiring passed live checks, so no assembly, registrations or prefabs were
  changed and no new test fixture was needed; validation used targeted runtime probes plus the existing full suite. R01
  and R06 remain independent blockers. ROADMAP 022 is removed from the active list; 023 is next.

**2026-12-10 — ROADMAP 023, rules and presentation boundary.** DONE: moved the player form presentation out of Gameplay
while preserving gameplay rules, the serialized script GUID and attack feedback.

- Changes: moved `PlayerFormPresenter.cs` and its `.meta` from `Runtime/Gameplay` to `Runtime/UI`, changing the
  namespace to `LastEmber.UI` while preserving GUID `e7d0461ade6055c4e9e07ed25e43dff5`. `PlayerController` no longer
  serializes or calls the presenter; after a permitted attack it publishes `WeaponAttackPerformed`, and the UI presenter
  subscribes/unsubscribes with its lifecycle. The controller's existing `EmberVisual` fallback remains for scenes
  without the form presenter. `LastEmber.UI.asmdef` explicitly references `RD.Audio`; ArtLab and PlayMode tests
  reference UI. Removed the obsolete `_forms` serialized field from `Player_Roads.prefab` and `Valley_P0.unity` using
  Unity serialization.
- Assembly graph: `Core → ∅`; `Gameplay → Core`; `UI → Core, Gameplay`; `Bootstrap → Core, Gameplay, UI`;
  `ArtLab → Gameplay, UI`; `Editor → Core, Gameplay, Bootstrap, ArtLab, UI`; `EditMode tests → Core`;
  `PlayMode tests → Core, Gameplay, UI`. No `LastEmber.UI` or `PlayerFormPresenter` references remain in
  `Runtime/Gameplay`.
- Verification: Unity `7000.0.0a23`; EditMode + PlayMode — 62/62 Passed, 0 failed/skipped/inconclusive. In live
  `Roads_P0`, the presenter resolved from `LastEmber.UI`, matched the session's current form, and
  `PlayerController.WeaponAttackPerformed` had one subscriber; the game scope was ready. Unity serialization removed
  `_forms` from the prefab and Valley scene (one-line deletion in each). Editor Play Mode was stopped afterward; Console
  ground truth: 0 current errors and 0 current warnings.
- Commands/evidence:
  `unity command script recompile --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` and
  `script recompile_status` — completed, `failed=false`, `compilationFailed=false`;
  `unity command test run --mode all --async-tests true` then `unity command test status --detail summary` — 62/62;
  `unity command editor.playmode start` / `stop`; targeted `unity command script eval` scene transition and resolver
  probe; `unity command script eval --file Roadmap023Reserialize.cs` called `AssetDatabase.ForceReserializeAssets` for
  the two affected assets. Final `git diff --check` and Console status are recorded after documentation updates.
- Scope/open issues: Unity retains the old `m_EditorClassIdentifier` text in `Player_Roads.prefab`, but the unchanged
  script GUID resolved to `LastEmber.UI.PlayerFormPresenter` in live Play Mode; no missing script or runtime issue was
  observed. R01 and R06 remain independent blockers. ROADMAP 023 is removed from the active list; 024 is next. Existing
  staged and unstaged work was preserved.

**2026-12-10 — ROADMAP 024, GameSession subsystem boundaries.** DONE: audited the session aggregate and retained its
current composition; no extraction was justified by a separate responsibility or lifecycle.

- Design evidence: `GameSession` constructs standalone domain models and coordinates their deterministic update order;
  `SessionTicker` only supplies scaled time. `ValleySaves` and `RoadsSaves` capture/apply the session's independently
  owned models directly, so adding wrapper-only subsystems would expand the API without reducing coupling. Existing
  `SessionTests` cover zero-delta behavior and storm-unlock integration; model-specific behavior has separate tests.
- Verification: Unity CLI `1.3.0` (latest check reports current), Editor `7000.0.0a23`;
  `unity status --until-ready --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` — Editor `ready`.
  One parallel `editor status` query returned `EDITOR_CONNECTION_LOST`; the ready check succeeded afterward.
  `unity command script recompile --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` —
  `up_to_date`; `unity command test run --mode all --async-tests true` and `test status --detail summary` — 62/62
  Passed, 0 failed/skipped/inconclusive. Final Console status and
  `console get --since 160 --since-session 51a3c7bfbe7644c790da491fa2613467 --level error` — 0 current errors/warnings,
  `compilationFailed=false`, no new errors.
- Scope/open issues: no runtime source or Unity assets changed; the existing aggregate and serialization access remain
  intact. R01 and R06 remain independent open items. `git diff --check` is recorded after this documentation update;
  ROADMAP 024 is removed from the active list and 025 is next.

**2026-12-10 — ROADMAP 025, independent session model files.** DONE: split the independent models from
`SessionModels.cs` without changing their rules or public APIs.

- Changes: moved `PlayerVitals` to `Runtime/Core/PlayerVitals.cs`, preserving the existing script GUID
  `78d42344ba1c7b84b8b9c12b960448d6`; extracted `FuelTank`, `GateLatch`, `WorldClock` (keeping `WeatherState` beside its
  clock) and `GameProgress` into their own files. Unity generated `.meta` files for the new scripts. `GameSession`, save
  flows, assembly references and serialized data fields were unchanged.
- Verification: Unity CLI `1.3.0`, Editor `7000.0.0a23`;
  `unity status --until-ready --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` — ready.
  `unity command script recompile --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` followed by
  `script recompile_status` — completed, `failed=false`, `compilationFailed=false`, no errors.
  `unity command test run --mode all --async-tests true` and `test status --detail summary` — 62/62 Passed, 0
  failed/skipped/inconclusive. Final Editor status — ready, Play Mode stopped; Console ground truth — 0 current errors
  and 0 current warnings; `console get --since 184 --since-session 51a3c7bfbe7644c790da491fa2613467 --level error` — no
  new errors.
- Scope/open issues: this was a file-boundary refactor with no gameplay behavior change, so no additional tests or live
  gameplay probe were needed; full EditMode and PlayMode suites were run. R01 and R06 remain independent open items.
  ROADMAP 025 is removed from the active list; 026 is next.

**2026-12-10 — ROADMAP 026, configuration groups.** DONE: split `EmberTuning` into a root profile with typed,
independently authored tuning assets while preserving P0 and Roads values.

- Changes: added `WorldTuning`, `PlayerTuning`, `HeatTuning`, `WeatherTuning`, `SourceTuning`, `EnemyTuning`,
  `FormTuning`, `SanctuaryTuning` and `InventoryTuning` assets. `EmberTuning` now references those groups and keeps
  compatibility accessors for world and inventory values; `GameSession` validates required references before
  construction. `FormTuningSettings` remains plain serialized data inside the `FormTuning` asset. Added editor
  generation for P0/Roads profiles and EditMode test setup plus a missing-reference regression test.
- Assets/evidence: `Settings/Gameplay` now contains 20 profile assets: two roots and nine separate child assets per
  profile. P0 retains seed 42, 64×64 world, Legacy/Spirit defaults and original cold/player/heat/weather values. Roads
  retains seed 5011, 64×64, Roads/Human, start time 270 s, no storm scheduling, free pulse and zero death-drop fraction.
  The profiles reference distinct child assets.
- Verification: Unity `7000.0.0a23`, CLI `1.3.0`.
  `unity command script recompile --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` and
  `script recompile_status` — completed, `failed=false`, `compilationFailed=false`.
  `unity command test run --mode all --async-tests true --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json`
  and `test status --detail summary` — 63/63 Passed, 0 failed/skipped/inconclusive.
  `unity command script eval --file AgentScripts/ValidateTuningProfiles.cs` loaded both assets, validated references and
  distinct child assets, and constructed sessions; output `P0=42/Spirit, Roads=5011/Human/t=270`. Temporary verification
  script removed. Console status — 0 current errors and warnings; Editor ready, Play Mode stopped.
- Scope/open issues: no gameplay balance changes were intended. The old internal `Legacy*Tuning` declarations still
  present in `Runtime/Core/EmberTuning.cs` are unused; no active consumers remain. R01 and R06 remain independent
  blockers. ROADMAP 026 is removed from the active list; 027 is next.

**2026-12-10 — ROADMAP 027, stable identifiers.** DONE for currently authored content: existing string IDs are
centralized without changing serialized values.

- Changes: added stable constants for buildables, regions, the Q01 quest and its stages, all 28 Valley and four Roads
  resource nodes, and one-time story IDs. Existing `ItemIds` and `SceneIds` remain authoritative. Updated Valley/Roads
  generators, save-region keys, story presenters and Q01 setup to use the constants; added a regression test for exact
  values, non-empty IDs and uniqueness. EditMode tests now reference `LastEmber.Gameplay` directly.
- Verification: Unity `7000.0.0a23`;
  `unity command script recompile --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json`, then
  `script recompile_status` — completed, `failed=false`, `compilationFailed=false`.
  `unity command test run --mode all --async-tests true --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json`,
  then `test status --detail summary` — 64/64 Passed, 0 failed/skipped/inconclusive. `console status` — 0 current errors
  and warnings; Editor ready, Play Mode stopped. `git diff --check` passed with LF/CRLF notices;
  `git diff --cached --check` flags trailing whitespace in Unity-generated empty fields of the new `.asset.meta` files.
  Initial compile found `CS0234` for a missing Gameplay reference in the EditMode test assembly; adding that reference
  resolved it.
- Scope/open issues: no authored recipe, plant or enemy definition/catalog exists in P0, so no speculative IDs or empty
  registries were added; define those IDs alongside future authored content. No runtime ID index was introduced, so
  `Catalog.BuildUniqueDictionary` is not yet needed. R01 and R06 remain independent blockers. ROADMAP 027 is removed
  from the active list; 028 is next.

**2026-12-10 — ROADMAP 028, Content Validator.** DONE: added editor-only project content validation without changing
authored gameplay assets.

- Changes: `Assets/_Project/Editor/ContentValidator.cs` adds the `Last Ember/Validate Content` menu check and a report
  API. It scans project-owned `ScriptableObject` assets and the localization JSON for duplicate
  buildable/quest/stage/localization IDs, missing required references and keys, incomplete translations, invalid tuning
  constraints, non-finite numeric data, and non-persistent asset references.
  `Assets/_Project/Tests/EditMode/ContentValidatorTests.cs` covers the current authored project, duplicate IDs, missing
  localization keys, invalid/non-finite values, missing profile references and incomplete quest stages; the EditMode
  assembly now references the Editor assembly.
- Verification: Unity `7000.0.0a23`, Unity CLI `1.3.0` (`self-update --check` confirmed current);
  `unity command script recompile --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json`, then
  `script recompile_status` — completed, `failed=false`, `compilationFailed=false`. Focused `ContentValidatorTests` —
  5/5 Passed; full `unity command test run --mode all --async-tests true` and `test status --detail summary` — 69/69
  Passed, 0 failed/skipped/inconclusive. `AuthoredProjectContentPassesValidation` scanned the authored project assets
  and localization table and reported no issues. Final Editor status — ready, Play Mode stopped; `console status` — 0
  current errors and 0 current warnings;
  `console get --since 640 --since-session 51a3c7bfbe7644c790da491fa2613467 --level error` — no new errors.
- Scope/open issues: validation is opt-in through the Editor menu or tests; it does not block runtime startup. No
  content definitions or tuning values were altered. R01 and R06 remain independent blockers. ROADMAP 028 is removed
  from the active list; 029 is next.

**2026-12-10 — ROADMAP 029, third-party source separation.** DONE: audited the existing asset layout and references; no
asset moves or source edits were needed.

- Audit: all 11 project-owned prefab assets are under `Assets/_Project/Prefabs`; Unity AssetDatabase found no prefab
  assets under `Assets/ThirdPartyAssets` and 2,039 imported model assets there. Project-owned prefab dependencies point
  into the separate source tree (for example `Human_Wanderer`/`Player_Roads` use the KayKit character and lantern
  models, `Campfire` uses KayKit rocks/logs, and `Player_Roads` uses a Kenney cue). These are authored wrapper
  references, not edits to vendor originals.
- Source integrity: `git status --short -- Assets/ThirdPartyAssets` returned no changes. The registry remains the source
  of provenance in §21; this structural task did not re-check licenses, so existing `NOT VERIFIED` entries such as
  KayKit Holiday Bits remain open.
- Verification: Unity `7000.0.0a23`, Unity CLI `1.3.0`;
  `unity command script eval --file AgentScripts\Roadmap029Audit.cs --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json`
  reported 11 project prefabs, 0 third-party prefabs and 2,039 third-party models (the temporary read-only audit script
  was removed afterward). `unity command script recompile` — `up_to_date`; full EditMode+PlayMode — 69/69 Passed. Editor
  status — ready, Play Mode stopped; Console ground truth — 0 current errors and warnings;
  `console get --since 666 --since-session 51a3c7bfbe7644c790da491fa2613467 --level error` — no new errors.
- Scope/open issues: no project prefab, source asset or import setting changed. R01 and R06 remain independent blockers.
  ROADMAP 029 is removed from the active list; 030 is next.

**2026-12-10 — ROADMAP 030, scene organization.** DONE: audited the authored scenes, build list, scene-flow wiring and
test assemblies; no scene or gameplay-code changes were needed.

- Layout: four runtime scenes (`Boot`, `MainMenu`, `Valley_P0`, `Roads_P0`) are in `Assets/_Project/Scenes`;
  `R01_ForgottenRoads_ArtLab` is isolated in `Scenes/Labs`. EditMode and PlayMode test assemblies are under
  `Assets/_Project/Tests`, not represented as Player scenes. No dungeon scene is authored yet; GDD §6 defines dungeons
  as small separate areas and the cellar as optional in Demo, so a dungeon scene remains deferred until its content
  exists.
- Wiring: `BootSceneBuilder` declares the four stable `SceneIds`, their catalog paths and build order.
  `EditorBuildSettings` matches the catalog exactly with all four enabled and Boot first; the ArtLab is excluded.
  Runtime navigation uses `ISceneFlow`; direct path loading is Editor-only for continuing Play Mode in the scene
  selected for testing.
- Unity evidence: Unity `7000.0.0a23`, Unity CLI `1.3.0`. `unity command build get_settings` returned `Boot`,
  `MainMenu`, `Valley_P0`, `Roads_P0` in that order. `unity command scene get_hierarchy --path` was run for all five
  authored scenes: Boot has `ApplicationScope` and `BootCamera`; MainMenu has its menu scope/UI and authored backdrop;
  both region scenes have one `GameLifetimeScope` and their authored gameplay/presentation roots; ArtLab has its
  isolated form/character probes. Every scene was clean; the Editor was restored to clean Boot.
  `unity command script recompile` — `up_to_date`; `unity command test run --mode all --async-tests true` and
  `test status --detail summary` — 69/69 Passed, 0 failed/skipped/inconclusive. Final `editor status` — ready, Play Mode
  stopped; `console status` — 0 current errors and warnings;
  `console get --since 670 --since-session 51a3c7bfbe7644c790da491fa2613467 --level error` — no new errors.
- Documentation checks: `git diff --check -- Docs/Design/GDD.md Docs/ROADMAP.md` and
  `git diff --cached --check -- Docs/Design/GDD.md Docs/ROADMAP.md` — passed.
- Scope/open issues: no empty dungeon or test scene was added; a dungeon scene should arrive with its designed content.
  No scene assets or build settings changed. ROADMAP 030 is removed from the active list; 031 is next.

**2026-12-10 — ROADMAP 031, object lifecycles.** DONE: audited VContainer scope ownership and runtime object
creation/destruction; fixed the build preview remaining alive when its owner component is disabled.

- Changes: `BuildController.OnDisable` now calls the existing `DestroyGhost`, which destroys the transient preview and
  clears its reference. Application services remain registered in the persistent `ApplicationLifetimeScope`; session,
  pause, save, tick and game-audio services remain in `GameLifetimeScope`, while menu services stay in
  `MenuLifetimeScope`. `GameSession` and gameplay rules remain plain/container-independent.
- Runtime evidence: in `Valley_P0`, a preview was created through `BuildController.Begin`; disabling the controller
  cleared `IsActive` and destroyed the preview on the next frame. Transitioning through `ISceneFlow` to `MainMenu`
  removed the game scope; returning to `Valley_P0` created a new `GameLifetimeScope` and a distinct `GameSession`. The
  temporary `AgentScripts/Roadmap031RuntimeCheck.cs` was removed; output was
  `previewCreated=True;previewReferenceCleared=True;previewDestroyed=True;gameScopeUnloaded=True;newSessionCreated=True;finalScene=Valley_P0`.
  User save slots were not accessed.
- Regression and compile verification: before the fix,
  `unity command test run --mode playmode --filter BuildControllerLifecyclePlayModeTests --async-tests true` failed 0/1
  (`Expected: False; But was: True`). After the fix the targeted test passed 1/1;
  `unity command test run --mode all --async-tests true` — 70/70 Passed, 0 failed/skipped/inconclusive.
  `unity command script recompile` completed; subsequent `editor status` reported ready, not compiling, Play Mode
  stopped, Unity `7000.0.0a23`.
- Final state: `Valley_P0` is active and clean. `console status` reported 0 current errors and warnings; error query
  since cursor 674 returned no entries, though the old Console buffer reported `dropped=true`. No other cleanup defect
  was found in the reviewed runtime instantiate/destroy call sites. R01 and R06 remain independent blockers; ROADMAP 031
  is removed from the active list and 032 is next.

**2026-12-10 — ROADMAP 032, architecture documentation.** DONE: documented the current assembly dependencies and
concrete extension rules in `CODE_MAP.md`; runtime code and Unity assets were not changed.

- Current graph: `Core → ∅`; `Gameplay → Core`; `UI → Core, Gameplay`; `Bootstrap → Core, Gameplay, UI`;
  `ArtLab → Gameplay, UI`; `Editor → Core, Gameplay, Bootstrap, ArtLab, UI`; `EditMode tests → Core, Gameplay, Editor`;
  `PlayMode tests → Core, Gameplay, UI`. The graph from the eight current `.asmdef` files is acyclic; `Gameplay` has no
  `UI` reference. Unity, RD and VContainer references remain listed in their owning `.asmdef` files. The current
  EditMode test references include `Gameplay` and `Editor`, added after the earlier graph snapshots in ROADMAP 021/023.
- Extension guidance: keep domain rules/models container-independent, preserve the gameplay-to-presentation boundary,
  compose dependencies in the lifetime scope that owns them, add assembly boundaries only for real
  responsibility/compile-time boundaries, and keep authored content/IDs and UI within the project rules summarized in
  `CODE_MAP.md`.
- Verification: Unity CLI `1.3.0` (`unity self-update --check --format json` — current); Editor `7000.0.0a23`.
  `unity command script recompile --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` —
  `up_to_date`; `unity command test run --mode all --async-tests true` and `test status --detail summary` — 70/70
  Passed, 0 failed/skipped/inconclusive. Final `editor status` — ready, Play Mode stopped; `console status` — 0 current
  errors/warnings, `compilationFailed=false`; `console get --since 17053 --level error` — no entries.
  `git diff --check -- CODE_MAP.md Docs/Design/GDD.md Docs/ROADMAP.md` and
  `git diff --cached --check -- CODE_MAP.md Docs/Design/GDD.md Docs/ROADMAP.md` — passed; Git emitted only an LF/CRLF
  normalization warning for `CODE_MAP.md`.
- Scope/open issues: no code, scene or asset changes. R01 and R06 remain independent blockers. ROADMAP 032 is removed
  from the active list; 033 is next.

**2026-12-10 — ROADMAP 033, task status tracking.** DONE: added explicit status, dependency and verification rules to
the roadmap and assessed the next task without changing gameplay code.

- Workflow: active tasks record `Status`, direct `Depends on` task IDs, and `Checks`; order alone is not a dependency.
  Tasks without explicit status remain unaudited, and `[ ]` does not mean NOT STARTED. DONE entries are removed from the
  active ROADMAP and retained in this log. Dependency links now identify 034 as a prerequisite for 035, 044 and 045.
- Next-task audit: ROADMAP 034 is PARTIAL. `Assets/_Project/Runtime/Gameplay/EmberInput.cs` already creates/enables
  gameplay and UI-related actions in one flat collection, and `PlayerController` constructs it; separate gameplay/UI
  action maps are not present. No prior ROADMAP task is a confirmed prerequisite for 034. Runtime and automated checks
  for the action split are NOT TESTED; this was a static source review only.
- Verification: documentation-only change; Unity compilation and tests were NOT TESTED.
  `git diff --check -- Docs/Design/GDD.md Docs/ROADMAP.md` and
  `git diff --cached --check -- Docs/Design/GDD.md Docs/ROADMAP.md` — PASS (no whitespace issues reported).
- Scope/open issues: no source, scene, asset or save data changed. Items without explicit status in ROADMAP remain
  unaudited; 034 is next and remains PARTIAL. R01 and R06 remain independent blockers.

**2026-12-10 — ROADMAP 034, split input action maps.** DONE: separated gameplay and UI actions in `EmberInput` while
preserving the existing action API and bindings.

- Changes: `GameplayMap` owns `Move`, `Interact`, `Alternate`, `Attack`, `Cancel`, `Pulse`, `Build`, `Rotate`, `Slot1`
  and `Slot2`; `UIMap` owns `Pause` and `Inventory`. Both maps are enabled initially and can be disabled independently.
  `PlayerController` and authored UI were not changed. `Move` remains a continuous read and is excluded from the
  one-shot performed buffer; button actions retain the existing `Consume` behavior.
- Tests: `EmberInputTests` checks map membership, independent disabling, and all existing keyboard/mouse binding paths.
  `EmberInputPlayModeTests` uses the Input System `InputTestFixture` to press virtual W/E and verify continuous movement
  plus one-time `Interact` consumption.
  `unity command script recompile --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` completed with
  `failed=false`, `compilationFailed=false`; targeted
  `unity command test run --mode playmode --filter EmberInputPlayModeTests --async-tests true` — 1/1 Passed; full
  `unity command test run --mode all --async-tests true` and `test status --detail summary` — 74/74 Passed, 0
  failed/skipped/inconclusive.
- Final Unity state: Editor `7000.0.0a23`, ready, Play Mode stopped; `console status` reported 0 current errors and
  warnings, `compilationFailed=false`. Input was exercised in PlayMode using a virtual keyboard; physical keyboard input
  was not separately tested.
- Next-task audit: ROADMAP 035 is NOT STARTED; its direct dependency 034 is DONE. No binding override/rebinding
  persistence implementation was found under `Assets/_Project`; the existing `EmberInput` comment defers rebinding to
  the demo. Checks for 035 remain NOT TESTED.
- Scope/open issues: no player controller, scene, authored content, save data or runtime UI binding changed. Both action
  maps are initially enabled; contextual suppression remains for ROADMAP 044. R01 and R06 remain independent blockers;
  ROADMAP 034 is removed from the active list and 035 is next.

**2026-12-10 — ROADMAP 035, control rebinding.** DONE: added player-settings binding overrides and an authored,
localized controls page; existing gameplay action names and default bindings remain intact.

- Changes: added `Modules/Core/Input` to `UnityTemplates.txt` and ran sibling `Link-UnityTemplates.ps1`; existing
  junctions and `.meta` files were preserved. Reused the authored `DefaultInputActions.asset`, referenced it from
  `ApplicationScope.prefab`, and registered it in `ApplicationLifetimeScope`. `EmberInput.cs` and
  `LastEmber.Gameplay.asmdef` now clone that asset per consumer, load/save overrides through `RD.Input` under
  `last-ember.settings.input-bindings`, filter rebinding to the original keyboard or mouse device family, and restore
  defaults without touching game saves. `LastEmber.Bootstrap.asmdef`, `MainMenu.cs` and `PlayerController.cs` wire the
  shared asset into settings and gameplay. `MainMenu.uxml`, `MainMenu.uss` and `EmberStrings.json` provide 19 authored
  controls (both WASD and arrow composites, gameplay actions, Pause and Inventory) with localized labels and a reset
  button. `EmberInputTests.cs` and `EmberInputPlayModeTests.cs` cover bindings, persistence, reset and interactive
  rebinding.
- Tests: EditMode `EmberInputTests` — 4/4 Passed, including binding persistence across instances and reset. PlayMode
  `EmberInputPlayModeTests` — 2/2 Passed, including interactive rebind with maps disabled and persistence into a new
  instance. Full EditMode+PlayMode — 76/76 Passed, 0 failed/skipped/inconclusive.
  `unity command script recompile --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json` —
  `up_to_date` after linking.
- Unity evidence: Editor `7000.0.0a23`; runtime `PlayerController` reported `Valley_P0|True|У|Ц|Up`, confirming enabled
  gameplay input and effective bindings; `MainMenu` reported `MainMenu|Controls|У|Up`, and the controls page rendered in
  Game View ([frame](../../Artifacts/ForgottenRoads/Roadmap035_controls.png)). Final Editor status — ready, Play Mode
  stopped. Console ground truth — 0 current errors and warnings;
  `console get --since 20 --since-session 3dc4eadfb49f4e3d9524819294bd6e3d --level error` returned no entries.
- Documentation checks: `git diff --check` and `git diff --cached --check` on the task files excluding
  `DefaultInputActions.asset` — PASS. The staged-check including that asset reports trailing whitespace in
  Unity-serialized empty YAML fields; the pre-existing staged asset was left unchanged.
- Scope/open issues: virtual-keyboard rebind and authored UI were verified; physical keyboard operation was not
  separately tested. Test-only PlayerPrefs keys were removed, user save slots were not accessed, and no new asset pack
  or save-format change was introduced. ROADMAP 035 is removed from the active list; 036 is next and remains unaudited.
  R01 and R06 remain independent blockers.

**2026-12-10 — ROADMAP 036, human movement.** DONE: added data-tuned acceleration, braking and gradual direction changes
for Human without changing Spirit steering or the existing movement motor.

- Status/dependencies: DONE; no confirmed ROADMAP predecessors.
- Changes: `HumanMovement` in Core accelerates toward the camera-relative input, brakes on release and limits turn rate;
  `PlayerController` feeds its velocity to `TopDownCharacter` and resets movement on form change, pause, respawn and
  snapshot restore. `PlayerTuning_P0` and `PlayerTuning_Roads` retain the existing 4 m/s speed and author initial rates
  (12 m/s² acceleration, 18 m/s² braking, 540°/s turning). `ContentValidator` checks the new rates are positive.
- Tests: `HumanMovementTests` covers acceleration/top-speed cap, braking/stop, turning and diagonal input;
  `ContentValidatorTests` checks invalid acceleration.
  `unity command script recompile --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` —
  `up_to_date`.
  `unity command test run --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --mode all --async-tests true --format json`,
  followed by
  `unity command test status --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --detail summary --format json` —
  80/80 Passed, 0 failed/skipped/inconclusive.
- Runtime:
  `unity command scene open --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --path Assets/_Project/Scenes/Roads_P0.unity`,
  then `unity command editor.playmode start`; a temporary `unity command script eval` probe sent virtual `W`/`D` input
  through the Input System. Editor `7000.0.0a23`, scene `Roads_P0`, Human. At the early sample speed was 2.61 m/s,
  rising near the 4 m/s cap (3.88 m/s); release reduced speed to 1.48 m/s and then 0; `W→D` changed direction by about
  −72° over the sample window. A repeated probe after the player had crossed the starting area was excluded because
  scene collisions affected its values; a fresh-scene run confirmed the result. Editor returned to `Valley_P0`, ready
  and not in Play Mode. Console ground truth: 0 current errors and warnings; 41 warnings remain in the historical
  buffer. `console get` since cursor 57 returned no errors.
- Documentation/verification: Unity CLI 1.3.0 (current/latest); working-tree `git diff --check` on touched tracked
  files — PASS (LF/CRLF normalization warnings only);
  `git diff --cached --check -- Docs/Design/GDD.md Docs/ROADMAP.md` — PASS. Physical keyboard operation and subjective
  movement feel were NOT TESTED; review the provisional rates in ROADMAP 046. No user save data was read or changed;
  temporary probes were removed.
- Scope/open issues: no Spirit movement changes, animation, dodge, collision rules or authored scenes changed. ROADMAP
  036 is removed from the active list; 037 is next and remains unaudited. R01 and R06 remain independent blockers.

**2026-12-10 — ROADMAP 037, Spirit movement.** DONE: the existing movement presentation satisfies the task; no gameplay
code or prefab changes were required.

- Status/dependencies: DONE; no confirmed ROADMAP predecessors.
- Existing implementation: `EmberVisual.Update` provides a 3 cm sinusoidal bob, speed-driven squash/stretch and tilt;
  `PlayerController.Update` supplies Rigidbody velocity, and `Spirit_Ember.prefab` contains an enabled `TrailRenderer`
  with a 5 cm minimum vertex distance. Spirit retains the shared planar motor and collision capsule.
- Tests: `unity command script recompile --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json` —
  `up_to_date`;
  `unity command test run --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --mode all --async-tests true --format json`,
  then
  `unity command test status --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --detail summary --format json` —
  80/80 Passed, 0 failed/skipped/inconclusive.
- Runtime: in `Roads_P0` Play Mode, the temporary `script eval` probe advanced the clock to night and let `FormDirector`
  resolve Spirit. With `PlayerController` temporarily disabled to isolate from unfocused-Editor keyboard resets, the
  existing `TopDownCharacter` motor moved the root 4.743 m over 45 frames at 3.882 m/s; the `TrailRenderer` accumulated
  28 points. Bob varied by 0.0268 m; `EmberVisual` scale Y changed from 1.0004 at idle to 1.0412 after receiving
  measured Rigidbody velocity. The probe re-enabled the controller; Play Mode was stopped, `Valley_P0` restored, and
  `Time.timeScale` was 1.
- Final checks: Editor `7000.0.0a23` ready, Play Mode stopped; Console ground truth 0 errors and 0 warnings,
  `console get` since cursor 61 returned no errors. Historical buffer: 41 warnings and 24 logs; current ground-truth
  logs: 2. The temporary probe was deleted, and no user save data was read or written.
- Open issues/scope: real/physical keyboard input and subjective movement feel were NOT TESTED because the unfocused
  Editor reset the virtual keyboard after one frame; direct motor control verified the presentation only. No gameplay
  logic, scene, prefab, save format or asset changed. ROADMAP 037 is removed from the active list; 038 is next. R01 and
  R06 remain independent blockers.

**2026-12-10 — ROADMAP 038, human Animator.** DONE: verified the Human Animator's locomotion blend and one-shot actions
in runtime and automated tests.

- Status/dependencies: DONE; no confirmed ROADMAP predecessors.
- Implementation: `AC_Human.controller` maps speed-driven idle/walk/run locomotion and one-shot Gather, Attack, Dodge
  and Hurt states back to locomotion. `ResourceNode.Gathered` fires only after a successful gather;
  `PlayerVitals.Damaged` exposes damage feedback; `PlayerFormPresenter` routes both to Human triggers and exposes Dodge
  for the later movement task. Project clips are under `Assets/_Project/Art/Animations/Human`; no root-motion or dodge
  movement behavior was added.
- Runtime: Unity `7000.0.0a23`, `Roads_P0` Play Mode; the temporary
  `script eval --file AgentScripts/Roadmap038RuntimeProbe.cs` advanced 8 frames and confirmed Human form, active
  Animator, successful gather at `roads.stone.02`, and entry to Gather/Attack/Dodge/Hurt. Nonlethal damage changed
  health from 99 to 98; `Time.timeScale` was 1. No user save data was read or written.
- Tests: `unity command script recompile --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json` —
  `up_to_date`.
  `unity command test run --mode editor --filter HumanAnimatorTests --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json`
  and
  `unity command test run --mode editor --filter PlayerVitalsTests --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json` —
  1/1 Passed each.
  Full
  `unity command test run --mode all --async-tests true --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json`,
  then
  `unity command test status --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --detail summary --format json` —
  82/82 Passed, 0 failed/skipped/inconclusive.
- Editor/Console: after stopping Play Mode,
  `unity command editor.playmode set_run_in_background --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" -- --enabled false --format json`
  returned `runInBackground=false`, `overridden=false`, `projectValue=false`, matching
  `ProjectSettings/ProjectSettings.asset`.
  Final `unity command editor status --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json`:
  `7000.0.0a23`, ready, Play Mode stopped, not compiling.
  `unity command console status --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json`: 0 current
  errors and warnings, `compilationFailed=false`;
  `unity command console get --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" -- --since 15776 --since-session 3dc4eadfb49f4e3d9524819294bd6e3d --level error --format json`
  returned no entries.
  The retained Console buffer contains historical warnings; none are current.
- Scope/open issues: the initial fixed 8-frame Dodge observation was too short; the later condition-based runtime probe
  confirmed entry. Dodge movement/input/cooldown remains ROADMAP 042. R01 and R06 remain independent blockers; ROADMAP
  039 is next.

**2026-12-10 — ROADMAP 039, object selection.** DONE: mouse hover has priority over proximity fallback, solid obstacles
block focus, and the focused object receives a reversible highlight.

- Status/dependencies: DONE; no confirmed ROADMAP predecessors.
- Design/implementation: `InteractionSelector` receives the existing camera pointer ray from
  `PlayerController.FindFocus`. A visible prompt-bearing cursor target inside `InteractionDistanceMeters` wins; without
  one, the nearest visible prompt-bearing `IInteractable` wins. Non-trigger geometry occludes the player-to-target ray;
  unrelated trigger volumes do not block mouse picking. Generic renderers use a temporary `MaterialPropertyBlock`;
  `ResourceNode` composes the focus tint with its frozen/thaw tint. Shared materials and authored scenes are unchanged.
- Tests: Unity `7000.0.0a23`;
  `unity command script recompile --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json` completed
  with `failed=false` and no errors.
  `unity command test run --mode playmode --filter InteractionSelectorPlayModeTests --async-tests true --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json`,
  then
  `unity command test status --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --detail summary --format json` —
  4/4 Passed. Full
  `unity command test run --mode all --async-tests true --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json`,
  then the same test-status command — 86/86 Passed, 0 failed/skipped/inconclusive.
- Unity evidence: the PlayMode harness exercised nearest-target choice, cursor-target priority, solid-wall
  rejection/alternative selection, and highlight restoration; the authored test material remained unchanged. `Roads_P0`
  was open and not dirty, but physical mouse operation in the scene was not separately tested. No save data was read or
  written.
- Final checks:
  `unity command editor status --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json` — Unity
  `7000.0.0a23`, ready, Play Mode stopped, `runInBackground=false`.
  `unity command console status --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json` —
  `compilationFailed=false`, 0 current errors and warnings; the retained buffer includes earlier transient
  compile/constructor errors and historical warnings. Working-tree and staged `git diff --check` for
  `Docs/Design/GDD.md` and `Docs/ROADMAP.md` — PASS.
- Scope/open issues: no cursor click interaction, camera, attack/build contexts, scene or save format changed; physical
  mouse input was NOT TESTED. ROADMAP 039 is removed from the active list; 040 is next and unaudited. R01 and R06 remain
  independent blockers.

**2026-12-10 — ROADMAP 040, camera.** DONE: existing follow, orthographic zoom and authored focus bounds verified; no
runtime implementation was needed.

- Status/dependencies: DONE; no confirmed ROADMAP predecessors.
- Implementation/configuration: `Roads_P0` assigns `TopDownFollowCamera.Target` to the player. Its existing
  `StrategyCamera` clamps focus to the scene-authored X/Z rectangle; `PlayerController.UpdateZoom` consumes
  `EmberInput.Scroll`, steps orthographic size by 0.5, and clamps to 4.5–9.0. `RoadsCamera` starts at size 6.5 with
  bounds −48…48; `Valley_P0` authors size 6.5 and bounds 0…64. The clamp applies to the focus, not the full viewport
  footprint.
- Runtime: Unity `7000.0.0a23`, `Roads_P0` Play Mode. The follow target was the player and focus started at
  `(0.50, 0, 1.20)`. A temporary target offset by `(3, 0, 2)` was followed to within 0.018 m after 0.75 s; an off-map
  target clamped focus to `(48, 0, 48)`. A synthetic Input System wheel event changed size 6.5 → 6.0; min/max remained
  4.5/9.0. Temporary target and size were restored; no save data was read or written. Physical wheel operation was NOT
  TESTED.
- Verification:
  `unity command script recompile --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json` —
  `up_to_date`.
  `unity command test run --mode all --async-tests true --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json`,
  then `unity command test status --project-path "C:\\_DiskE\\Projects\\Unity\\The Last Ember" --format json` — 86/86
  Passed, 0 failed/skipped/inconclusive; the suite has no dedicated camera test. Editor ready, Play Mode stopped,
  `runInBackground=false`; Console ground truth 0 current errors and warnings. `git diff --check` and staged checks for
  both documents — pending.
- Scope/open issues: camera focus is bounded but the screen footprint can extend beyond map edges, matching the shared
  camera module's documented contract. Physical mouse-wheel input was NOT TESTED; synthetic Input System input and live
  scene behavior were verified. ROADMAP 040 is removed from the active list; 041 is next. R01 and R06 remain independent
  blockers.

**2026-12-10 — Task documentation index.** Added `Docs/TASKS.md` as the shared navigation entry point to the P0 queue,
ROADMAP, and content, narrative, level-design and UI task documents. Canonical checklists and statuses remain in their
source files. `Test-Path` and `git diff --check` results are recorded after validation. Unity tests were not run
(documentation-only); no design rules or task statuses were changed.

**2026-12-10 — ROADMAP 041, camera occlusion.** DONE. Direct dependencies: none confirmed.

- Audit and fix: reused the occluder groups authored in the P0 scenes. The previous cast ran from the camera center,
  which is inaccurate for an off-center character in orthographic projection. The presenter now casts along the camera
  ray through the character, and retries with a larger hit buffer if the query fills it. The target uses
  `Renderer.forceRenderingOff` so collider state and renderer enablement are independent. The cutaway's `ShadowsOnly`
  mode continues to cast shadows while inside the cabin.
- Verification on Unity `7000.0.0a23`: `unity command script recompile --project-path . --format json` and
  `script recompile_status` — PASS.
  `unity command test run --project-path . --mode all --async-tests true --format json` and
  `test status --detail failures` — 90/90 passed, zero skipped. PlayMode regressions verify off-center orthographic
  occlusion, renderer state restoration and the shadows-only cutaway.
- Authored scene: `unity command editor.playmode start` and
  `unity command script eval --file Library/Roadmap041Probe.cs` — PASS in `Roads_P0`. At sampled hero positions,
  `Trunk_103` and `wall_cracked` each hid with their colliders enabled; 148 other trees stayed visible in the tree
  sample. Inside the cabin, the model reported `ShadowsOnly` with `forceRenderingOff=false`. Returning to the starting
  position restored all sampled renderers. The probe was removed.
  `unity command console get --since 16021 --since-session 3dc4eadfb49f4e3d9524819294bd6e3d --level error` returned no
  entries. The pose probe produced warnings by making a Rigidbody kinematic while its motor was active.
- Open: the scene probe used scripted positioning. Manual traversal, the separate Valley scene and the Demo-wide LD-072
  visual pass are NOT TESTED.
- Next-task audit: ROADMAP 042 is PARTIAL. Human has the Dodge Animator state and both forms allow `PlayerAction.Dodge`.
  Movement and a shared cooldown are missing. GDD §11.1 proposes Space for dodge, and the authored input uses Space for
  Pulse. The binding conflict is tracked in UI-004. Checks for 042 are NOT TESTED.

**2026-12-10 — LD-001, level design document audit.** DONE. Related work: R01–R06, C00–C02 and N00–N03. Direct LD
dependencies: none.

- Source of truth: this repository uses GDD 0.6 (§16, §18–20) and the [task list](../Tasks.md). Narrative 0.6.1,
  Content 0.6.2 and the [Level Design Bible](LEVEL_DESIGN_BIBLE.md) refine the design. The imported references to
  `Docs/LevelDesign/` and a root GDD describe the source package. The repository keeps the level design documents
  in `Docs/Design/`.
- Start and fork: Level Design Bible §4 and Content §2 show a cart and a fork. The C00 audit above records the existing
  Roads start at `(0.5, 1.2)`, near a campfire, and defers the fork to D08. Use the existing start for LD-010 and
  evaluate
  whether the opening reads from the actual camera. Check the authored road and resource access in LD-011.
- Map and gate: the Content §2 diagram draws the slab across the stream, while its table and prose and Level Design
  Bible §4 put it on the starting bank. The scene audit and `RoadsQuestBuilder` agree with the latter. Use the existing
  Roads footprint (96 × 96 m, edges ±48), slab `(7, −1)` and mechanism `(6.3, 3.4)` on the starting bank.
  LD-008 will overlay the proposed layout, and LD-009 will recheck the closed crossing.
- Echo: the supplementary layout proposes a route of about 28 m. `RoadsQuestBuilder` authors about 12.3 m at 1.1 m/s
  with a 4 s delay and a 3 s end pause. `EchoWalker.PassedAfter` puts the trace at about 18 s after night begins,
  of which about 14 s is visible echo time. LD-017 will measure the actual pass and trace timing in Play Mode.
- Quest and fuel: Narrative Q01 matches the authored repair cost of 3 wood, 2 stone and one bridge part. Content offers
  either a prepared hearth or a separate repair kit for P0. `ShelterHearth` uses free first lighting inside the shelter;
  subsequent refueling spends one wood. The authored Roads settings give 360 s for the first light and 120 s per wood.
  LD-014 and LD-020 own the resource and transaction checks.
- Verification: compared the linked design sections, GDD's C00–C02 results, the scene/build configuration and authored
  quest and hearth values. `unity command editor status --project-path . --format json` reported Unity `7000.0.0a23`
  ready and stopped. `unity command console status --project-path . --format json` reported no compile failures and
  zero current errors. Play Mode, route measurements and save/load were NOT TESTED in this documentation audit.
- Next: LD-002 inventories scene paths, GUIDs, Build Settings, prefabs and dependencies. R01 still needs focused input
  and owner art review. R06 still needs external players. Demo work follows the approved R06/D00 decision.

**2026-12-10 — LD-002, scene and prefab inventory.** DONE. Related work: R01–R06 and ROADMAP 030–032. Documentation
baseline: LD-001.

Paths are relative to `Assets/_Project/Scenes/`. The index is the enabled Build Settings index. The scene IDs come
from [SceneCatalog.asset](../../Assets/_Project/Settings/SceneFlow/SceneCatalog.asset), and all four catalog entries
match the [Build Settings](../../ProjectSettings/EditorBuildSettings.asset).

| Scene                                  | GUID                               | ID / index   | Project prefabs and main dependencies                                                                                                                                                                                                                                |
|----------------------------------------|------------------------------------|--------------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `Boot.unity`                           | `728f7668b2698d84a9f8ebc6675c5bd6` | `boot` / 0   | `ApplicationScope` owns the catalog, `EmberStrings.json` and `DefaultInputActions.asset`.                                                                                                                                                                            |
| `MainMenu.unity`                       | `892e5df571aebc34fa1031801346b462` | `menu` / 1   | `MenuValley` is an instance in the scene. `MenuLifetimeScope` uses the application parent. `MainMenu.uxml`, `HudPanelSettings.asset` and `MenuSoundscape` drive the menu.                                                                                            |
| `Valley_P0.unity`                      | `dff565a2e29dcb2409a643ee7bea069b` | `valley` / 2 | Scene-authored `Ember`, camera and `GameHud`; `EmberTuning_P0`; `LootBag` and `FrostMote` are references. The Campfire and Lantern buildable definitions reference the corresponding prefabs.                                                                        |
| `Roads_P0.unity`                       | `fb0e11b113425884b82771a34149cb79` | `roads` / 3  | Instances of `Player_Roads`, `RoadsCamera` and `Hud_Roads`; the player contains the `Human_Wanderer` and `Spirit_Ember` instances and references `LootBag`. Scene overrides link player and camera. `EmberTuning_Roads` and `Q01_LostCrossing` supply gameplay data. |
| `Labs/R01_ForgottenRoads_ArtLab.unity` | `0eaf05d2100057c409b06c09e3e54d5e` | Editor only  | `Human_Wanderer` and two `Spirit_Ember` instances, Roads day/night volume assets, `ArtLabLighting` and its own camera.                                                                                                                                               |

- Scene flow: Boot enters MainMenu. The menu opens Roads or Valley through `ISceneFlow`; both HUDs return to MainMenu.
  The two game scopes use the same persistent application parent and distinct scene tuning. Both game scenes reference
  `Soundscape_Valley.asset`. Unity reported no scene-to-scene asset dependencies. The Editor can enter the ArtLab
  through Boot's editor continuation path.
- Authoring checks (Unity `7000.0.0a23`) — PASS.
  `unity command script eval --project-path . --file Library/LD002SceneAudit.cs --format json`
  opened 5 preview scenes, read `AssetDatabase.GetDependencies`, and inspected serialized references on 2,168 scene
  objects and all 11 referenced project prefabs. Missing scripts, prefab assets and broken serialized object references
  detected: 0. `ContentValidator.ValidateProject()` checked 64 assets and 394 references with 0 issues.
- Play Mode checks — PASS. `unity command editor.playmode start` and temporary Pipeline probes
  (`Library/LD002SceneFlow.cs`, `Library/LD002ArtLab.cs`) verified
  Boot → MainMenu → Roads → MainMenu → Valley → MainMenu and the separate Boot → ArtLab editor path. The application
  scope persisted, each game scope resolved its player and tuning, each camera followed the resolved player, and both
  HUDs
  were present. ArtLab loaded its three lighting presets without a game scope. Play Mode was stopped and clean Boot
  restored. `unity command console status --project-path . --format json` reported 0 current errors and warnings.
  Temporary probes were removed.
- Standalone build, keyboard input, level traversal and save/load were NOT TESTED in this inventory. Next: LD-003,
  map the authored POIs and their IDs to the Level Design Bible.

**2026-12-10 — Task consolidation in progress.** `Docs/Tasks.md` contains task IDs and condensed acceptance summaries;
§§20/23 point there. Several task sources are already absent from the working tree in the pre-existing staged diff, but
their full detailed acceptance/execution notes have not been transferred. These deletions were not made in this session.

- Verification: `git diff --check` across touched documentation in the three edited repositories — PASS (exit 0; Git
  emitted LF-to-CRLF warnings only). Unity tests were NOT RUN (documentation-only).
- Open issues: transfer and verify the full detail from staged source revisions before committing deletions; validate all
  links; the remaining Unity sibling projects are not migrated yet.

**2026-12-10 — перенос доступных критериев ROADMAP 025–041.** Критерии добавлены в `Docs/Tasks.md` из сохранённой
версии `HEAD:Docs/ROADMAP.md`; статусы DONE сохранены из существующей сводки и повторно не проверялись. Документационная
проверка `git diff --check` — PASS (exit 0; Git сообщил только предупреждения LF-to-CRLF). Unity-тесты не запускались;
код и игровые assets не изменялись.

**2026-12-10 — ROADMAP 042, Dodge.** DONE. Реализация в `DodgeState`, `PlayerController`, `EmberInput`, snapshot/save
моделях, `PlayerFormPresenter`, `MainMenu`, двух HUD, UXML и `EmberStrings.json`; serialized `DefaultInputActions.asset`
содержит отдельный Dodge action, привязанный к `<Keyboard>/leftShift`, а оба PlayerTuning профиля задают 2 м / 0,25 с / 2 с.

- Verification: `unity status --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` reported
  Unity `7000.0.0a23`. `unity command test run --mode all --async-tests true --project-path
  "C:\_DiskE\Projects\Unity\The Last Ember"` + `unity command test status --detail failures --project-path
  "C:\_DiskE\Projects\Unity\The Last Ember"` — 100 passed, 0 failed, 0 skipped. Coverage includes binding
  separation, authored action asset, tuning validation, distance/cooldown, Human/Spirit use, cooldown across form change
  and static-wall collision.
- Runtime: `unity command script run --file AgentScripts/RoadsDodgeProbe.cs --entry RoadsDodgeProbe.Run --project-path
  "C:\_DiskE\Projects\Unity\The Last Ember"` entered `Roads_P0` through MainMenu; the probe measured 1.969 m in
  0.35 s and 1.609 s cooldown remaining. Probe удалён; Play Mode остановлен.
- Content validation: `unity command script eval "return LastEmber.Editor.ContentValidator.ValidateProject().Issues.Count;"
  --project-path "C:\_DiskE\Projects\Unity\The Last Ember" --format json` returned 0 issues.
- Console: `unity command console status --project-path "C:\_DiskE\Projects\Unity\The Last Ember"` reported
  `compilationFailed=false`, 0 current errors and 0 current warnings. `unity command console get --since 16253 --level
  error --project-path "C:\_DiskE\Projects\Unity\The Last Ember"` returned no entries.
- Open: physical keyboard/manual traversal and visual animation/UI review are NOT TESTED; the new cooldown's save/load
  round-trip was not tested separately. UI-004 still owns Tab/I and the broader prompt audit. The retained Console buffer
  has a historical Rider URI error for the absent
  `Assets/TemplateSources/Modules/Presentation/Menus/Runtime/UI/Menus.uss`; it is not current. Next master task: 043.

**2026-12-10 — task-criteria reconciliation (partial).** Re-compared the saved `HEAD` versions of the Content and
Narrative task queues with `Docs/Tasks.md`; restored omissions in C01/C02/C05/C08 and N00/N01/N02/N04/N05/N06, and
checked the remaining criteria, report format and continuation instructions. This verifies only those source sections,
not the full project migration. `ROADMAP` IDs 025–594
are represented in `Docs/Tasks.md`, but full line-by-line fidelity has not been certified. The original standalone LD/UI
task files are absent from both the working tree and `HEAD`; their existing summaries cannot be proven complete from the
available repository history. Unity tests were not run because this was documentation-only work. **Open:** recover the
original LD/UI criteria, complete the ROADMAP comparison and neighboring-project migrations; do not commit staged source
deletions until all criteria have been restored and verified.

**2026-12-10 — ROADMAP 043, transformation feedback.** DONE. `PlayerFormPresenter` runs the one-shot wisps/ring,
`Sfx_FormShift`, light flash and form-pose transition on animated changes; restore snaps to the saved form without
replaying effects. `Player_Roads.prefab` has all presentation references assigned, and the cue resolves to an authored
clip.

- PlayMode: `unity command test run --mode playmode --filter PlayerFormPresenterPlayModeTests --async-tests true
  --project-path "C:\_DiskE\Projects\Unity\The Last Ember"` followed by `unity command test status --detail summary
  --project-path "C:\_DiskE\Projects\Unity\The Last Ember"` — 2 passed, 0 failed, 0 skipped.
- Runtime: temporary `AgentScripts\RoadsFormFxVerification.cs` via `unity command script eval --file` in `Roads_P0`
  confirmed Spirit → Human and Human → Spirit. Mid-transition: both particle systems playing, both forms visibly animating,
  light peaks 5.64/5.50 (configured intensity 6), cue and AudioService assigned; first transition increased active audio
  voices 6 → 7. Both completed with only the target form active; immediate position delta 0 and facing dot 1. The probe
  temporarily held the scene in a protected state to avoid the night exposure rule and was removed afterward.
- Console: `unity command console status` reported no current errors/warnings and compilation failure false; no new
  errors or warnings were returned since cursor 16277. Editor is stopped with the original, clean `Roads_P0` scene open.
- Open: sound playback was detected but not subjectively auditioned; no capture/art-direction review was performed.
  R01's owner art review remains independently BLOCKED. No design decision changed; §18 is unchanged. Next master task: 044.

**2026-12-10 — ROADMAP 044, input context routing.** DONE. `EmberInput` independently enables the Gameplay map;
`PlayerController` synchronizes it with Pause and Inventory state, clears buffered presses on context changes, and
cancels build previews and pending interactions when gameplay input is blocked.

- Regression reproduction: before the fix, `PlayerDodgePlayModeTests.InventoryContextDisablesGameplayAndCancelsBuildPreview`
  failed because `GameplayMap` remained enabled after opening Inventory. After the fix, `unity command test run --mode
  playmode --filter Context --async-tests true --project-path "C:\_DiskE\Projects\Unity\The Last Ember"` and
  `unity command test status --detail summary --project-path "C:\_DiskE\Projects\Unity\The Last Ember"` — 2 passed,
  0 failed, 0 skipped.
- Full suite: `unity command test run --mode all --async-tests true --project-path
  "C:\_DiskE\Projects\Unity\The Last Ember"` followed by `unity command test status --detail full --project-path
  "C:\_DiskE\Projects\Unity\The Last Ember"` — 102 passed, 0 failed, 0 skipped or inconclusive. Compilation
  commands `unity command script recompile` and `unity command script recompile_status` completed with no errors.
- Console: `unity command console status` reported `compilationFailed=false`, 0 current errors and 0 current warnings;
  `unity command console get --since 16281 --level error --project-path
  "C:\_DiskE\Projects\Unity\The Last Ember"` returned no entries. Package/API warnings are present in the retained
  history, but none are current.
- Open: synthetic keyboard/mouse input and gameplay-map state were tested; physical-device and visual review of actual
  UI clicks were not performed. §18 records the context rule; next master task: 045.

## 20. P0 task queue

The approved P0 queue, current status, acceptance criteria and verification instructions are maintained in the single
[Tasks.md](../Tasks.md) document. Record verified implementation results and evidence in §19, not in a duplicate queue.

## 21. Third-party asset registry

Originals are stored in `Assets/ThirdPartyAssets`. USED means used in the project or ArtLab; AVAILABLE means an
available asset with the stated license. NOT VERIFIED entries require confirmation before publishing.

### Models and fonts in use

| Pack                                                              | Version                                                   | Author / source                                                                      | License                                                                                                                  | Used models                                                                                                                                                                                                            | Modifications                                                                                                                                                                     | AI restrictions |
|-------------------------------------------------------------------|-----------------------------------------------------------|--------------------------------------------------------------------------------------|--------------------------------------------------------------------------------------------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-----------------|
| KayKit Forest Nature Pack                                         | 1.0 FREE                                                  | Kay Lousberg, kaylousberg.com                                                        | CC0 (`License.txt` in pack)                                                                                              | `Tree_1_A/B`, `Tree_2_A/C`, `Tree_3_A`, `Tree_4_A`, `Tree_Bare_1_A/B`, `Tree_Bare_2_A/B`, `Rock_1_A–E/F/H`, `Rock_2_A/B/C/F`, `Rock_3_B/C/E/H/J`, `Bush_2_A` (`_Color1` FBX)                                           | Project material with the pack atlas `forest_texture.png`, frost tint variant; uniform scale by height                                                                            | none stated     |
| KayKit Resource Bits                                              | 1.0 FREE                                                  | Kay Lousberg                                                                         | CC0 (`License.txt` in pack)                                                                                              | `Wood_Log_Stack`, `Wood_Log_A`, `Stone_Chunks_Large`, `Textiles_A`                                                                                                                                                     | Project material with `resource_bits_texture.png`; scale by height                                                                                                                | none stated     |
| KayKit Holiday Bits                                               | 1.0 FREE                                                  | Kay Lousberg                                                                         | **NOT VERIFIED** — no license file in the pack folder; KayKit free packs are published as CC0, confirm on the store page | `lantern`                                                                                                                                                                                                              | Project material with `holiday_bits_texture.png`                                                                                                                                  | unknown         |
| KayKit Adventurers (R01 ArtLab)                                   | 2.0 FREE (pack date 22/10/2025)                           | Kay Lousberg, kaylousberg.com                                                        | CC0 (`License.txt` in pack)                                                                                              | `Characters/fbx/Rogue_Hooded` (human wanderer), `Ranger` (night ghost)                                                                                                                                                 | Project materials `M_Human_Rogue` (pack `rogue_texture.png`) and `M_Roads_Ghost` (`ranger_texture.png`, transparent, emissive); scale to 1.8 m; FBX and import settings unchanged | none stated     |
| KayKit Character Animations (R01 ArtLab)                          | 1.1 (pack date 10/12/2025)                                | Kay Lousberg                                                                         | CC0 (`License.txt` in pack)                                                                                              | `Rig_Medium_General/Idle_A`, `Rig_Medium_MovementBasic/Walking_A`, `Running_A`, `Rig_Medium_CombatMelee/Melee_1H_Attack_Chop`; project clips `Human_Gather`, `Human_Dodge`, `Human_Hurt`                               | Copied to `_Project/Art/Animations/Human/*.anim` with locomotion loops and one-shot action clips; source FBX unchanged                                                            | none stated     |
| KayKit Medieval Hexagon / Medieval Builder / Dungeon (R01 ArtLab) | 1.0 FREE / 1.0 / 1.1 FREE                                 | Kay Lousberg                                                                         | CC0                                                                                                                      | `building_home_A_red`, `wheelbarrow`; `bridge` (own embedded materials); `wall_broken`, `wall_cracked`, `wall_half`, `pillar`, `pillar_decorated`, `column`, `rubble_*`, `floor_tile_small_broken_A/B`, `barrel_large` | URP Lit materials with the pack atlases (`hexagons_medieval.png`, `dungeon_texture.png`); scale by height or span                                                                 | none stated     |
| Alegreya Sans (font)                                              | google/fonts @ `3fc01a2455a31f5da6614954e8fb8203c1704114` | Juan Pablo del Peral, Huerta Tipográfica; github.com/google/fonts `ofl/alegreyasans` | SIL OFL 1.1 (`OFL.txt` in `ThirdPartyAssets/Fonts/AlegreyaSans`)                                                         | Regular, Medium, Bold — HUD and body text, Latin + Cyrillic (RU/UK)                                                                                                                                                    | Dynamic UI Toolkit font assets `_Project/UI/Fonts/UI_Body*.asset`; TTF unchanged                                                                                                  | none stated     |
| Cormorant SC (font)                                               | google/fonts @ `05ed0d97625bba76f85bbd3d180b38af741482ea` | Christian Thalmann; github.com/google/fonts `ofl/cormorantsc`                        | SIL OFL 1.1 (`OFL.txt` in `ThirdPartyAssets/Fonts/CormorantSC`)                                                          | SemiBold, Bold — titles, objective, pause, menu title                                                                                                                                                                  | Dynamic font assets `_Project/UI/Fonts/UI_Title*.asset`, fallback to Alegreya Sans; TTF unchanged                                                                                 | none stated     |

### Additional visual packs

| Pack (folder in `ThirdPartyAssets`)    | Author               | License                                                                                          | Status       | Purpose                                       |
|----------------------------------------|----------------------|--------------------------------------------------------------------------------------------------|--------------|-----------------------------------------------|
| KayKit_RPGToolsBits_1.0_FREE           | Kay Lousberg         | CC0                                                                                              | AVAILABLE    | workshop props                                |
| KayKit_Skeletons_1.1_FREE              | Kay Lousberg         | CC0 (`License.txt` in pack)                                                                      | AVAILABLE    | skeleton sentry (GDD §8), the same Rig_Medium |
| KayKit_Restaurant_Bits_1.0_FREE        | Kay Lousberg         | CC0                                                                                              | AVAILABLE    | cauldron, cookware (Full)                     |
| KayKit_HalloweenBits_1.0_FREE          | Kay Lousberg         | CC0                                                                                              | AVAILABLE    | lanterns, candles — only after a tone check   |
| Ultimate Modular Ruins Pack - Aug 2021 | Quaternius           | CC0                                                                                              | AVAILABLE    | large ruins and hearth arches                 |
| Ultimate Fantasy RTS - Aug 2022        | Quaternius           | CC0 (the license file is titled "Ultimate Platformer Pack" — an author typo; the license is CC0) | AVAILABLE    | buildings, distant silhouettes                |
| Nature Crops Pack - Jan 2020           | Quaternius           | CC0                                                                                              | AVAILABLE    | farm crops                                    |
| Ultimate Food Pack - Oct 2019          | Quaternius           | CC0                                                                                              | AVAILABLE    | food icons and models                         |
| Textured Fantasy Nature - Mar 2017     | Quaternius (by name) | **NOT VERIFIED** — no license file                                                               | NOT VERIFIED | giant background trees after confirmation     |
| kenney_survival-kit                    | Kenney               | CC0                                                                                              | AVAILABLE    | campfire, tools, props                        |
| kenney_particle-pack                   | Kenney               | CC0                                                                                              | AVAILABLE    | fire, sparks, snow, steam                     |
| kenney_smoke-particles                 | Kenney               | CC0                                                                                              | AVAILABLE    | smoke, melting steam                          |
| kenney_light-masks-1.0                 | Kenney               | CC0                                                                                              | AVAILABLE    | light masks, rays, glow                       |
| kenney_fantasy-ui-borders              | Kenney               | CC0 (the preview font is not included)                                                           | AVAILABLE    | HUD and menu frames                           |
| kenney_ui-pack                         | Kenney               | CC0                                                                                              | AVAILABLE    | menu elements                                 |
| kenney_game-icons                      | Kenney               | CC0                                                                                              | AVAILABLE    | interface icons                               |
| kenney_input-prompts_1.5               | Kenney               | CC0                                                                                              | AVAILABLE    | keyboard and gamepad prompts                  |

### Audio and credits

| Pack / file                                                                                             | Author / source                                                                                                                | License                                                                     | Status           | Purpose                                                                                                  |
|---------------------------------------------------------------------------------------------------------|--------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------|------------------|----------------------------------------------------------------------------------------------------------|
| kenney_impact-sounds                                                                                    | Kenney                                                                                                                         | CC0                                                                         | AVAILABLE        | hits, gathering, building                                                                                |
| kenney_interface-sounds                                                                                 | Kenney                                                                                                                         | CC0                                                                         | AVAILABLE        | interface                                                                                                |
| kenney_ui-audio                                                                                         | Kenney                                                                                                                         | CC0                                                                         | AVAILABLE        | interface                                                                                                |
| kenney_rpg-audio                                                                                        | Kenney                                                                                                                         | CC0                                                                         | AVAILABLE        | footsteps, items                                                                                         |
| legit_audio_fire_staff_-_free                                                                           | LEGIT Audio                                                                                                                    | **NOT VERIFIED** — no license file                                          | NOT VERIFIED     | fire, pulse                                                                                              |
| `ThirdPartyAssets/Audio/Freesound/455929__florianreichelt__fresh-and-light-snowfall.wav`                | florianreichelt, [Freesound 455929](https://freesound.org/s/455929/)                                                           | CC0 (verified 2026-12-05)                                                   | AVAILABLE        | snowfall layer                                                                                           |
| `ThirdPartyAssets/Audio/Freesound/536935__defaultv__campfire.wav`                                       | Defaultv, [Freesound 536935](https://freesound.org/s/536935/)                                                                  | CC0 (verified 2026-12-05)                                                   | AVAILABLE        | campfire warmth layer                                                                                    |
| `ThirdPartyAssets/Audio/Freesound/836535__silverillusionist__hearthfire-louder.wav`                     | SilverIllusionist, [Freesound 836535](https://freesound.org/s/836535/) (derived from Spandau s/40699 and HECKFRICKER s/729396) | CC0 (verified 2026-12-05; sources not checked)                              | AVAILABLE        | hearth, reserve                                                                                          |
| `ThirdPartyAssets/Audio/Freesound/846045__dakenber__woodcrek_…wav`                                      | Dakenber, [Freesound 846045](https://freesound.org/s/846045/)                                                                  | CC0 (verified 2026-12-05)                                                   | AVAILABLE        | branches creaking in the frost                                                                           |
| `ThirdPartyAssets/Audio/Freesound/473815__guyburns__wind-during-snow-storm-1.ogg`                       | guyburns, [Freesound 473815](https://freesound.org/s/473815/)                                                                  | CC0 (verified 2026-12-05)                                                   | AVAILABLE        | cold wind; **modified:** Unity does not import the original .m4a, re-encoded to Ogg Vorbis q5 via ffmpeg |
| `ThirdPartyAssets/Audio/Freesound/574552__trp__winter-storm-wind-…flac`                                 | TRP, [Freesound 574552](https://freesound.org/s/574552/)                                                                       | CC0 (verified 2026-12-05)                                                   | AVAILABLE        | storm wind                                                                                               |
| `ThirdPartyAssets/Audio/Freesound/802195__mamickabeegames__fire-nature-sounds.mp3`                      | MamickaBeeGames, [Freesound 802195](https://freesound.org/s/802195/)                                                           | CC0 (verified 2026-12-05)                                                   | AVAILABLE        | "life" of the warm zone after the hearth                                                                 |
| `ThirdPartyAssets/Audio/ScottBuckley/sb_midvinter.mp3`                                                  | Scott Buckley, [Midvinter](https://www.scottbuckley.com.au/library/midvinter/)                                                 | CC BY 4.0 (track page verified 2026-12-05)                                  | AVAILABLE        | hearth theme; credits                                                                                    |
| `ThirdPartyAssets/Audio/ScottBuckley/sb_snowfall.mp3`                                                   | Scott Buckley, [Snowfall](https://www.scottbuckley.com.au/library/snowfall)                                                    | CC BY 4.0 (track page verified 2026-12-09; commercial use with attribution) | AVAILABLE        | dawn theme; credits                                                                                      |
| `ThirdPartyAssets/Audio/ScottBuckley/TheLongDark.mp3`                                                   | Scott Buckley, [The Long Dark](https://www.scottbuckley.com.au/library/the-long-dark)                                          | CC BY 4.0 (track page verified 2026-12-09; commercial use with attribution) | AVAILABLE        | Calm music pool; credits                                                                                 |
| `ThirdPartyAssets/Audio/ScottBuckley/Echoes.mp3`                                                        | Scott Buckley, [Echoes](https://www.scottbuckley.com.au/library/echoes)                                                        | CC BY 4.0 (track page verified 2026-12-09; commercial use with attribution) | AVAILABLE        | Calm music pool; credits                                                                                 |
| `ThirdPartyAssets/Audio/ScottBuckley/Katabasis_I.mp3`                                                   | Scott Buckley, [Katabasis I](https://www.scottbuckley.com.au/library/katabasis-i)                                              | CC BY 4.0 (track page verified 2026-12-09; commercial use with attribution) | AVAILABLE        | Calm music pool; credits                                                                                 |
| `ThirdPartyAssets/Audio/ScottBuckley/` `sb_lightindarkplaces`, `Incredulity`, `Sentinel`, `WinterWaltz` | Scott Buckley (per ID3 tags), [Scott Buckley library](https://www.scottbuckley.com.au/library/)                                | CC BY 4.0 — general library statement; individual track pages not opened    | VERIFY PER TRACK | not currently assigned; verify before use                                                                |

Scott Buckley credit format: `'<Title>' by Scott Buckley - released under CC-BY 4.0. www.scottbuckley.com.au`.

For Freesound: open the page by number and record the license (CC0, CC BY or CC BY-NC). **Do not use CC BY-NC in a
commercial
game.** For CC BY — author and link in the credits.

Before publishing, confirm the license of Holiday Bits and the other NOT VERIFIED entries, check the license of each
chosen Scott Buckley track and prepare the credits for CC BY.

## 22. Content catalog and balance

The tables below are working design for Codex, not a requirement to implement every entry. The identifiers are
tentative: first map them to the existing definitions and do not create duplicates. P0 uses the minimal economy of §16.
For Demo, add only the items that the finished loop needs. All quantities are test values.

### 22.1. Resources and items

| Candidate ID   | Name               | Source               | Purpose                 | Stage |
|----------------|--------------------|----------------------|-------------------------|-------|
| wood           | Wood               | branches, tree       | fire, bridge, furniture | P0    |
| stone          | Stone              | rocks on the ground  | repair, hearth          | P0    |
| fiber          | Fiber              | grass                | garden bed, clothing    | Demo  |
| resin          | Resin              | tree/bush            | lantern, parts          | Demo  |
| berries        | Berries            | bush                 | +12 food                | Demo  |
| seed_root      | Glowroot seed      | wild root, harvest   | planting                | Demo  |
| root_food      | Glowroot           | garden bed           | +15 food                | Demo  |
| bridge_part    | Bridge part        | unique cache         | repair, not lost        | P0    |
| road_fragment  | Waymarker fragment | story find           | restoration, key        | Demo  |
| seed_moon      | Moonleaf seed      | moon garden, harvest | planting                | Demo  |
| moon_leaf      | Moonleaf           | garden bed           | infusion                | Demo  |
| iron_scrap     | Scrap metal        | ruins                | tools                   | Full  |
| cloth          | Cloth              | fiber, workshop      | clothing, interior      | Full  |
| sun_leaf       | Sunleaf            | garden               | warming food            | Full  |
| frost_mushroom | Frost mushroom     | north                | northern recipes        | Full  |
| stone_relic    | Stone relic        | waymarker            | Stone state             | Full  |
| moon_relic     | Moon relic         | garden               | Verdant state           | Demo  |
| star_shard     | Star shard         | optional night       | lamp/decor              | Full  |

Target stack sizes: ordinary 20, food 10, equipment/keys 1; inventory 16–20 slots, expansion later. Do not require a
separate key inventory if the existing one supports protected items. With full slots, an interaction does not destroy
the loot. Check picking up and splitting stacks transactionally. Berries and branches regrow; trees can be restored
after a few game days or alternative branches provided. In P0, the starting kit for the hearth, the workbench (if
connected) and the bridge is checked against the actually available resources. The bridge needs 3 wood + 2 stone + the
unique part; starting resources must not run out because of a mistaken craft. The resource zone opened by the repair
provides an alternative source.

### 22.2. Recipes and consumable effects

| Recipe           | Input                            | Output/effect                               | Station / stage    |
|------------------|----------------------------------|---------------------------------------------|--------------------|
| Hearth repair    | prepared kit or 2 wood + 2 stone | working hearth                              | P0                 |
| Bridge repair    | 3 wood + 2 stone + bridge_part   | permanent path                              | P0                 |
| Workbench        | 3 wood + 1 stone                 | crafting                                    | Demo               |
| Garden bed       | 2 wood + 1 fiber                 | planting spot                               | Demo               |
| Chest            | 4 wood                           | 12 slots (hypothesis)                       | Demo               |
| Stone axe        | 2 wood + 2 stone + 1 fiber       | gathering                                   | Demo               |
| Improved lantern | 2 wood + 2 resin                 | visibility, not Human outdoors              | Demo               |
| Roasted root     | 1 root_food                      | +25 food                                    | hearth / Demo      |
| Stew             | 2 root_food + 1 berries          | +48 food, +10 warmth                        | cooking pot / Demo |
| Moon infusion    | 1 moon_leaf + 1 berries          | +25 HP, +8 food                             | cooking pot / Demo |
| Warming infusion | 1 sun_leaf + 1 root_food         | +15 warmth, ×0.75 cold consumption for 90 s | Full               |
| Dried berries    | 2 berries                        | +20 food, long storage                      | Full               |
| Stone hearth     | 8 stone + 3 wood                 | fuel capacity +50%, consumption ×0.8        | Full               |

Do not stack food bonuses of the same type endlessly. For spoilage: raw produce 3 game days, cooked stew 2, dried 8 as
starting numbers; save the crafting time/remaining freshness. When merging stacks with different freshness, choose a
transparent rule (for example, the minimum remaining), and do not refresh the shelf life through crafting unless the
recipe provides for it. Do not include this functionality in P0. Cozy mode without hunger keeps dishes useful for
healing/warmth; simple food can be an optional activity.

### 22.3. First-day economy test

Manual check: new world → free hearth lighting → night/track → dawn → cache → bridge. The accessible side must have at
least 6 wood and 4 stone in ordinary sources, of which 3/2 are needed for the bridge; if hearth repair is enabled, add
its guaranteed kit separately. After R06, the garden bed and workbench do not compete with the mandatory part. On
Standard, one full cycle consumes ~33 food; a harvest of two roots gives 50 food after cooking, and the seed comes back.
The player does not have to farm every minute. On Hard with a low harvest, a guaranteed source of food and seeds
remains. If the game starts requiring the same action to be repeated more than 5–8 times in a row for the first unlock,
lower the cost or raise the result rather than adding a new meter. Example target time to the first significant reward:
less than one cycle after meeting the echo. Night resources are used in daytime upgrades; otherwise the transformation
stays decorative.

## 23. Development queue after R06

The D/F/L queues and their gates are maintained in the single [Tasks.md](../Tasks.md) document. Use this section for
design context only; do not maintain a duplicate implementation backlog here.

## 24. Verification plan and readiness criteria

### 24.1. P0: mandatory scenarios

| ID  | Scenario                                | Expectation                                                                      |
|-----|-----------------------------------------|----------------------------------------------------------------------------------|
| P01 | Day → night on the road                 | one transformation, the same HP/items/position                                   |
| P02 | Night inside an active house            | Human stays, tools allowed                                                       |
| P03 | Leaving the house for 1 s and returning | timer cancelled, no flicker                                                      |
| P04 | Leaving for 2+ s / hearth dying         | Spirit, warning, no item loss                                                    |
| P05 | The spirit enters at night              | does not change without an explicit action at the hearth                         |
| P06 | Dawn during an interaction              | Human, the transaction is not duplicated                                         |
| P07 | Skipping the first night                | the track repeats, no dead end                                                   |
| P08 | Track → cache → bridge                  | the mark is permanent, one part, the passage is actually open                    |
| P09 | Save at four Q01 stages                 | loading restores exactly that stage, without a repeat reward                     |
| P10 | Full inventory at the cache             | the part does not vanish, space can be freed                                     |
| P11 | Old Valley_P0                           | the previous slot is untouched, base regressions checked                         |
| P12 | Real Windows run                        | launch, controls, night, bridge, save/load; if there is no environment — BLOCKED |

P0 art acceptance: with the normal camera Human and Spirit are distinguishable, the track is visible near the stone, the
warm house reads from the road, the night is not completely black. Use the existing screenshots as a baseline, new ones
after fixes. External test with 5–8 people, without hints from the author; this is a qualitative check. Questions: what
made you go out? why did the shape change? what can you do in the morning? do you want to repeat the night? Where does
the tool ban annoy you? Separately record the number of people who completed the chain on their own, skipped a night,
got stuck, went out a second time voluntarily. Do not claim a statistically reliable conversion. If most do not
understand the track or do not want a second night, first fix readability and reward rather than adding a biome.
Proposed decision criterion: at least 4 of 6 understood the loop without help, at least 3 want to repeat the outing on
their own; this is a diagnostic threshold, not a forecast of success.

### 24.2. Demo and Full: additional checks

- Farm: growth in an ordinary climate, stopping in the cold, moon ripening and the harvest surviving the morning, seeds
  with a low multiplier, random nights disabled.
- Home: room boundary, roof, open door, dead hearth, placement/dismantling without a trap, checking a save at a campfire
  outside sanctuary.
- Difficulty: disabled needs do not affect HP, disabled enemies do not block a quest, disabled weather does not break
  the north, Custom is saved, day length changes without a double dawn.
- Economy: full inventory, double press, crafting during a form transition, death/bag/reload, unique keys not lost.
- Audio and UI: without sound the track and warning are visible; without music no information is lost; flash reduction
  and scaling; ru/en/uk are not truncated; licenses of all distributed assets are confirmed.
- Versions: the Demo does not pull Full content, completion does not close the save, Full imports a copy, different
  profiles do not overwrite each other. DLC scenarios only on actual implementation, including a missing pack and
  offline. Check the real Steam configuration separately.
- Performance: Profiler in an ordinary forest, at night, at the base and while saving; a test on target hardware, a
  report on p95 frame time and spikes; do not claim FPS from a single ArtLab frame.

### 24.3. Release readiness

No blocking bugs in the main chain and saves; the player understands the transformation and the home; there is a
finished Demo chapter or a completed Full story; settings actually work and unsupported ones are hidden; real
screenshots and the trailer match the build; the license registry is up to date, credits are ready. A commercial release
and expansions require the owner's decision. Do not ship content that exists only in the GDD.

## 25. Edition 0.6 decisions and open questions

Kept: two shapes, three spirit states, three regions, the key chain "learn at night — change by day", cold in the
northern region, KayKit, the existing ArtLab, R01–R06, Demo/Full/DLC. Refined: the shared collider, the transformation
delay, separate protection and save rules, track repeatability, the choice of night activities, guaranteed moon seeds,
presets with differing needs, limits of free building, economy, short quests and sound. New numeric parameters, content
names, exact world sizes and rewards require testing. Not approved: free building in Demo without verifying the modules,
the exact number of enemies and the Full duration, extended sleep, Stone/Verdant balance, the final price, Steam
settings, commercial forecasts. The title is a working title. The actual implementation after R01 was not inspected by
the author of this edition; take the current status from the repository. The license check in §21 is a carried-over
report, not a new independent check. The main next step remains R01 (manual check and art review), then R02 and R03, not
mass implementation of §22–24. 