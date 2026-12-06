# Story, direction and text rules

## 1. What the player learns and when

| Stage | Player's question | World's answer | What not to reveal yet |
|---|---|---|---|
| Prologue | Where am I? Why is the road empty? | A cart, three strokes on the lantern, a house and a bridge ahead. The first night changes the body. | Who created the shell, the cause of the disappearance. |
| I. The One Who Never Arrived | Why does the traveler keep returning to the bridge? | A track under the slab, a found part, a restored path. The traveler goes further for the first time. | The hero's nature, details of the ritual. |
| II. The Closed Gates | Who closed the roads? | The wardens' order, two caravan trails, the miller's empty orders. The waymarkers did not work in isolation. | The passing of the shell and the final solution. |
| III. The Last Warden | Why do the lantern and the core bear the same sign? | Three posts, the warden's memory, the voluntary passing of the shell. | Do not leave the main solution to a DLC. |
| After the finale | Where to go now? | The roads are connected; the trapped travelers leave. Echoes of places and ordinary night events remain. | Do not promise the removal of the night form. |

Main theme: home is not just walls but a place there is a road to. The wardens closed the paths, believing isolation would save the settlements; the ritual broke the connection, and the returning travelers became trapped in the memory of the roads. The hero is the last road spirit with a voluntarily entrusted human shell. It did not forcibly possess someone else's body. Do not add a universal villain, a mandatory final fight, a curse as a disease or the disappearance of the sun. Heroism shows in a concrete repair and in restoring the ability to move on.

The story must be understandable without reading every note: the first chapter shows one unfinished path and its completion, the second the very fact of the paths being closed, the third the passing of the shell and the joining of the waymarkers. In each case we show the world's state before/after. The gameplay action stays clear even with atmospheric captions disabled.

## 2. Text layers

| Layer | Where | Length / rule |
|---|---|---|
| Action | Prompt at the object | 1–5 words; one verb and an object |
| Goal | HUD, journal | 1 short phrase, what and where; if a form is needed, name it |
| Warning | HUD | 1–2 lines, a concrete reason and action |
| Atmospheric thought | Lower central area outside the HUD | usually up to 15 words, 3–5 s, no stop |
| Echo | A caption at the ghostly silhouette or a subtitle | 1 line, up to 15 words, no player reply |
| Find | Optional on inspection | 1–2 short sentences; at most 50 words |
| Journal | Opened manually | the goal separately, the memory separately; can be reread |
| Description | Inventory and almanac | 1–2 sentences; properties from data separately |

Do not show NPC portraits, "Next" windows, answer choices, voice-over for all lines, mandatory note reading or a separate reward screen after every trifle. The player does not have to press a button to dismiss an atmospheric line. Do not give the character personality through a chatty inner narrator: thoughts are short, mostly observations, with no jokes about the interface.

### Visual presentation

- Goal text in the existing HUD, a separate form/fire line; landmarks readable without color. `Alegreya Sans` for ordinary text; `Cormorant SC` only for titles and chapters, per the GDD registry. Check the actual fonts and fallback in RU/UK.
- Under an atmospheric line, a dark translucent gradient or the existing panel background is allowed, not a solid darkening cutscene. White/ivory, adaptive size; 2 lines at 720p; with large UI, wrap or the journal. No letter-by-letter if it hinders reading.
- On inspecting an item, the journal opens by choice; if there is danger, the text stays saved and does not block control. Pause depends on the existing single-player menu logic, not on the caption itself.
- Minimum display time: max(3, 1 + word count / 3) seconds, at most 8 s for short messages. Long notes are read in the journal. An accessibility setting may increase the duration or turn atmospheric captions off; gameplay warnings remain.
- Priority: critical damage/danger → reason for refusing an action → current goal/important event → atmospheric line. At most one story caption and one compact goal at a time; do not hide the HUD. Critical warnings do not wait in the queue. An outdated hint is cancelled when the state changes.
- For one event, choose the main text (for example `story.first_shift`); do not show it together with `ui.info.spirit`, a new entry and three lines. Functional information stays in the goal/icon. On repeated form changes — only sound/VFX; do not repeat the story.

## 3. Staging key scenes (from existing assets)

| Scene | What we see | Sound | Text | What happens after |
|---|---|---|---|---|
| Start | Rogue_Hooded, the cart, the road and the house; the lantern | forest, occasional notes | story.awake | control immediately |
| First night | the lantern goes out for a moment, the core remains, the spirit appears at the same position | a short transformation sound | story.first_shift | the Q01 goal is available |
| Traveler | Ranger with a transparent material and a readable silhouette walks to the slab | a quiet motif of 2–4 original notes | echo.bridge.01 OR story.bridge.echo by trigger | the track remains after he leaves |
| Repair | the mechanism model changes state, the crossing opens | wood, metal, a short chord | story.bridge.done | the other bank is accessible |
| Moon garden | a closed bud opens, soft highlight | light rustling | ambient.forest.moon | ripe seeds remain until morning |
| Fork | two short routes, a rut, closed gates | distant footsteps | story.valley.memory | a choice of road opens |
| Mill | after the repair the wheel turns; no flow physics | water and wood | ambient.valley.mill | recipes are available, if implemented |
| North | fire visible through the snow, a sequence of posts | wind, muffled near the fire | story.warden | the path becomes safer |
| Revelation | next to the lantern, the warden's silhouette and the hero's core; the same sign | a pause, then a quiet motif | story.identity | the last link becomes available |
| Dawn | the figures walk along the road out of frame instead of an endless circle | the musical motif develops | story.ending | the finale is recorded; the game continues |

Use scenes only at the corresponding stage. Do not create new unique animations for each gesture: a pause, a turn, walking, flickering and placing the lantern are enough. Art and sound are verified on real frames, not on concepts. In P0, do not take over the camera; later shots are not required to progress. If the player was not near the finale, the journal entry remains, and the scene can be watched again at the waymarker without rewards.

## 4. Small stories that do not require the quest system

These are sets of 2–3 objects, optional for the main chain. Do not create a new NPC, unique inventory, new quest or counter for each. One journal entry if desired; the objects can be read in any order. If suitable models are lacking, use existing furniture/crates/stones and an interaction point, or cut the set.

| Mini-story | Objects/keys | Meaning | Stage |
|---|---|---|---|
| The house where they waited | lore.forest.table → lore.forest.door → lore.forest.wall | The vanished people had ordinary lives; not every track leads to a reward. | Demo |
| The road blanket | lore.forest.shelf → lore.forest.lantern → lore.valley.camp | People shared supplies on the roads. | Demo/Full |
| Uncollected flour | lore.valley.orders → lore.valley.wheel → lore.valley.market | The settlement's last day without a direct account. | Full |
| The unfinished garden | lore.valley.orchard → lore.valley.seeds → quest.q07.journal | The future through growing things, not only struggle. | Full |
| The wardens' mistake | lore.valley.gate_order → lore.valley.gate_margin → quest.q05.journal | Not only enemies were left behind the closed gates. | Full; after two marks |
| Three fires | lore.north.first_post → lore.north.second_post → lore.north.third_post | The waymarkers are connected; isolation caused the catastrophe. | Full; Q11 |
| The entrusted light | lore.north.warden_desk → lore.north.last_ritual → lore.north.empty_lantern | The shell was a gift; do not reveal before Q12. | Full |
| Tracks after dawn | story.ending → lore.north.after → ambient.ending.home | A resolution, but the world stays open. | Full; after the finale |

## 5. Long-term life and repeatability

A big game must not be a big amount of reading in one evening. Spread notes along natural routes, at interesting places and inside buildings. A guideline, not a mandatory norm: 1 atmospheric line per significant event, 1–3 finds per POI with a story; do not clutter empty paths. On a first chapter playthrough the player will see only part of all fragments. The rest opens through exploration, optional chains and repeat expeditions.

A repeatable event does not repeat a unique story. For example, after the first moon garden the player gets an ordinary forecast and a functional caption about ripeness, rather than reading the gardener's note again. Repeat quests/an almanac may appear later, but do not require daily visits or a random reward for the story. After the finale, ordinary nights continue, and the trapped story travelers no longer repeat their old unfinished cycle; if repeat tracks are needed, use the memory of the place rather than the same rescued residents.

## 6. Tone, localization and spoilers

Everywhere address the player with the informal "you" (RU «ты»), short verbs, simple names. Do not mix `дух` (spirit) and `отголосок` (echo): the hero is the spirit, ghostly figures are echoes/travelers. `Human` — человек/человеческий облик, `Spirit` — дух, `Ember` — Искра, `Verdant` — Смоляной дух, `Stone` — Каменный дух. The English and Ukrainian names are the catalog's working glossary. Do not create separate names for one object in the UI and the journal.

In EN do not calque Russian syntax; in UK do not copy RU endings. Strings in curly braces are variables; do not translate tokens. Do not glue sentences from fragments; apply plural/locale formatting through the existing system. A description must not promise a bonus that is not implemented. Numbers, costs and durations are shown from game data. Additional proofreading by native speakers is mandatory before release; this document does not confirm artistic localization or UI fit.

DLC: do not write final texts before the content is approved. Acceptable directions — underground roads, gardeners, northern caravans, overheating. None of them cancels the finale or explains the mandatory mystery instead of the base game. If needed, extend this same catalog with new namespaces; do not copy the main story.
