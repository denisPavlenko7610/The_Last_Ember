# Quest Bible — 12 chains

All chains match the GDD 0.6 §10.3 IDs. Below are the script metadata, the Russian texts and stable candidate keys. EN/UK are in the JSON. Stages, new marks and everyday details are a proposal for implementation, not a claim that the quests already work.

Main path: Q01 → Q03 → Q05 → Q09 → Q10 → Q11 → Q12. Q03 may be replaced by an equivalent short goal that opens the next path if the demo is cut after R06; the other optional quests Q02, Q04, Q06, Q07, Q08 must not lock the main story. This is a proposed dependency scheme; verify the concrete transitions against the scenes. Q06 helps the short path of Q05, but the long path is always available without it. Verdant and Stone are additional capabilities; Ember is enough for the story. Do not turn 12 entries into 12 mandatory night chases.

## General rules
- An entry opens on inspecting an object/reaching a stage, not from a separate NPC quest giver. One concrete goal on screen; the other goals in the journal.
- The journal stores the current stage key, the set of discovered facts, the landmark and the reward fact; do not store localized text as state. Switching language updates the presentation.
- `obj_*` texts only for the corresponding state. Display the required items from the actual recipe; do not copy quantities into the string. If the conditions are not met, keep the current goal and show one refusal reason.
- All stages are restored after load, death, dawn. A unique item does not vanish with a full inventory: it stays in the cache until a successful transaction. A stage does not advance on a single click, only after a successful operation. A missed night story track repeats; no soft-lock from Off events, enemies, cold or hunger.
- A visual landmark is needed without sound; with questMarkers and questHints disabled, basic actions remain readable. Do not reveal a cache before it is known.
- A reward may be a permanent change to the world. Do not introduce XP or currency for completing a quest. Do not add a unique scene/model if the existing stones, crates, doors, light, animation and a mark are enough.

## Q01 — The Lost Crossing (P0)

Lost Crossing / Потерянная переправа. Chapter I, mandatory R04. Access: the first story night; before it the bridge and the slab are visible. States from the original §16: available → remembered → part_obtained → restored. Remembering is Spirit only; the cache and repair are Human only (by day, or if the human form is valid and the point is accessible). The track is static after the traveler leaves; it repeats the next night if missed. Repair: 3 wood + 2 stone + bridge_part per the GDD; check the economy. The reward is a passable bridge, not XP. The final visual shot is the next bank; the traveler crossing the bridge can be postponed to the Demo and does not block P0. No separate quest-accept button.

| Key | Stage | Context | RU text |
|---|---|---|---|
| `quest.q01.title` | P0 | Entry title | Потерянная переправа |
| `quest.q01.start` | P0 | Daytime bridge inspection | Старая переправа разрушена. Кто-то разобрал её механизм. |
| `quest.q01.obj_echo` | P0 | Before the track is recorded; landmark | Ночью осмотри след у каменной плиты возле моста в облике духа. |
| `quest.q01.obj_cache` | P0 | remembered | Вернись к плите в человеческом облике и достань деталь моста. |
| `quest.q01.obj_repair` | P0 | part_obtained | Почини мост у старого механизма. |
| `quest.q01.journal` | P0 | Optional entry after the track | Путник оставил деталь под плитой. Он возвращался к переправе даже тогда, когда её уже не было. |
| `quest.q01.blocked` | P0 | Inspecting the slab before the track | Плита сдвигается, но непонятно, с какой стороны её поддеть. |
| `quest.q01.repeat` | P0 | Dawn before remembered | След можно будет увидеть следующей ночью. |
| `quest.q01.done` | P0 | Completion | Переправа восстановлена. Другой берег теперь доступен. |

## Q02 — The Moon Garden (Demo)

Moon Garden. Chapter I, an optional chain after Q01, D03; Verdant only after D04. By day a closed bud is noticeable. A guaranteed blooming window even with random events Off. Spirit records the track, the bloom does not vanish at dawn; Human collects the seeds, plants and harvests. States discovered → marked → seed_obtained → planted → harvested. Seeds come from a sustainable source; the first harvest unlocks the infusion recipe. If D04 is absent, do not show the Verdant promise; grant it only as a separate conditional result.

| Key | Stage | Context | RU text |
|---|---|---|---|
| `quest.q02.title` | Demo | Title | Лунный сад |
| `quest.q02.start` | Demo | Inspecting the bud | На этом участке всё растёт иначе. Бутоны закрыты даже на солнце. |
| `quest.q02.obj_mark` | Demo | Before the mark | Во время лунной ночи осмотри сад за мостом в облике духа. |
| `quest.q02.obj_seed` | Demo | After the mark | Собери зрелые семена лунолиста в человеческом облике. |
| `quest.q02.obj_plant` | Demo | After the seeds | Посади лунолист на грядке. |
| `quest.q02.obj_harvest` | Demo | After planting | Собери первый урожай лунолиста. |
| `quest.q02.journal` | Demo | The garden's memory | Садовник оставлял одну грядку для тех, кто приходил после заката. Теперь она осталась без присмотра. |
| `quest.q02.done` | Demo | Recipe reward | Первый урожай собран. Теперь можно приготовить лунный настой. |
| `quest.q02.verdant` | Demo | Only when Verdant is actually unlocked | Открыто состояние Смоляного духа. |

## Q03 — The Sign by the Road (Demo)

Waystone. Chapter I. The story direction toward the valley, after Q01. A broken waymarker has three strokes matching the lantern. Spirit finds a memory/waymarker fragment; Human repairs it. Does not require Verdant or Q02. Repair per the actual recipe; the map of the next path opens permanently. The Demo does not load Full, but completes the task and shows the road. States found → remembered → restored.

| Key | Stage | Context | RU text |
|---|---|---|---|
| `quest.q03.title` | Demo | Title | Знак у дороги |
| `quest.q03.start` | Demo | Inspecting the broken waymarker | Три штриха на камне. Точно такие же есть на твоём фонаре. |
| `quest.q03.obj_mark` | Demo | Before the mark | Ночью осмотри сломанную веху за мостом. |
| `quest.q03.obj_restore` | Demo | After obtaining the required fragment | Восстанови дорожную веху в человеческом облике. |
| `quest.q03.journal` | Demo | After the track | Вехи не указывали путь в одиночку. Каждая была связана со следующей. |
| `quest.q03.done` | Demo | Actual unlock of the mark | На карте отмечена дорога к Янтарной долине. |

## Q04 — The Empty Cellar (Demo)

Empty Cellar. An optional cellar with a separate small POI. By day a closed door; at night a track at the threshold/behind the crates; Human finds the key in the marked cache and opens the cellar. One grant of the key and the blueprint. No need to introduce a new lock or dialogue system; a cellar scene is optional, a niche is enough. States found → remembered → key_obtained → opened.

| Key | Stage | Context | RU text |
|---|---|---|---|
| `quest.q04.title` | Demo | Title | Пустой подвал |
| `quest.q04.start` | Demo | Closed door | Замок цел, но ключа рядом нет. |
| `quest.q04.obj_trace` | Demo | Before the mark | Найди ночной след у заброшенного дома. |
| `quest.q04.obj_key` | Demo | After the mark | Проверь тайник за ящиками в человеческом облике. |
| `quest.q04.obj_open` | Demo | After the key | Открой дверь подвала. |
| `quest.q04.journal` | Demo | Find in the cellar | На полке два пустых места. На третьем кто-то оставил чертёж сундука, аккуратно свёрнутый и перевязанный. |
| `quest.q04.done` | Demo | After receiving the recipe | Чертёж сундука добавлен к известным рецептам. |

## Q05 — The Missing Caravan (Full)

Missing Caravan. Chapter II, main. Two daytime routes (short via the mill / longer via the protected highway) are visible as a fork. The spirit records two marks, available in one guaranteed night or later ones. As Human, repairs one path; the second remains available later. Repairing both does not give a repeat main reward. States arrived → marks (set) → route_choice → first_route_restored. Q06 is not required for the long branch; refine the short branch's dependency on the mill in F01.

| Key | Stage | Context | RU text |
|---|---|---|---|
| `quest.q05.title` | Full | Title | Пропавший караван |
| `quest.q05.start` | Full | At the fork | Две дороги ведут к долине. На обеих остались следы колёс. |
| `quest.q05.obj_marks` | Full | Before both marks | Ночью осмотри два следа каравана у развилки. |
| `quest.q05.obj_choose` | Full | After the marks | Выбери путь и восстанови хотя бы один проход. |
| `quest.q05.route_mill` | Full | Option; only if actually available | Короткий путь через мельницу |
| `quest.q05.route_shelter` | Full | Option | Длинный тракт с укрытием |
| `quest.q05.journal` | Full | After the second mark | Они не бежали от чего-то за воротами. Они пытались вернуться домой, когда дорогу закрыли изнутри. |
| `quest.q05.done` | Full | After the first repair | Один из трактов снова открыт. Второй можно восстановить позже. |

## Q06 — The Silent Mill (Full)

Silent Mill. An optional technology and a possible part of the Q05 short route. Daytime inspection, a night mark at the miller's workplace, a daytime cache, repair. The reward is food processing via available recipes, not a new complex production simulation. States found → remembered → part_obtained → restored.

| Key | Stage | Context | RU text |
|---|---|---|---|
| `quest.q06.title` | Full | Title | Молчаливая мельница |
| `quest.q06.start` | Full | At the mill | Вода всё ещё течёт. Колесо не вращается: не хватает крепления. |
| `quest.q06.obj_mark` | Full | Before the track | Осмотри ночной след возле мастерской мельника. |
| `quest.q06.obj_part` | Full | After the mark | Найди крепление в отмеченном тайнике. |
| `quest.q06.obj_restore` | Full | After the part | Почини механизм мельницы. |
| `quest.q06.journal` | Full | After the repair | Мельник записал последние заказы мелом на двери. Большинство так и не забрали. |
| `quest.q06.done` | Full | After processing unlocks | Мельница работает. Доступны новые способы приготовления припасов. |

## Q07 — The Old Orchard (Full)

Old Orchard. An optional crop. A repeatable gardener's track at a dry tree leads to a seed store. Human collects. No rain or specific rare night type is required; once obtained, the seeds are renewable. States found → remembered → seeds_obtained.

| Key | Stage | Context | RU text |
|---|---|---|---|
| `quest.q07.title` | Full | Title | Старый сад |
| `quest.q07.start` | Full | In the orchard | Деревья посажены ровными рядами. Последний ряд так и не закончили. |
| `quest.q07.obj_mark` | Full | Before the mark | Ночью найди след садовника между деревьями. |
| `quest.q07.obj_seed` | Full | After the mark | Собери семена из отмеченного запаса. |
| `quest.q07.journal` | Full | After receiving the seeds | На мешочках подписаны не сорта, а имена тех, кому их обещали. |
| `quest.q07.done` | Full | Reward | Семена солнцелиста найдены. |

## Q08 — The Stone Seal (Full)

Stone Seal. An optional Stone challenge; does not block Q09–Q12. Three nearby marks (a shared Remember), Human restores the seal; Spirit activates it. The challenge is one existing sentry, or a safe activation with enemies Off; no mandatory combat victory for the peaceful mode. Grant Stone after verifying the actual unlock. States found → remembered → restored → activated.

| Key | Stage | Context | RU text |
|---|---|---|---|
| `quest.q08.title` | Full | Title | Каменная печать |
| `quest.q08.start` | Full | Inspecting the seal | На камне видны три углубления. Одно из них ещё светится. |
| `quest.q08.obj_marks` | Full | Before knowing | В облике духа осмотри отмеченные части печати. |
| `quest.q08.obj_restore` | Full | After the marks | Восстанови печать в человеческом облике. |
| `quest.q08.obj_activate` | Full | After the repair | Ночью прикоснись к восстановленной печати в облике духа. |
| `quest.q08.journal` | Full | After activation | Камень помнит прикосновение тех, кто строил дороги. В нём нет враждебности. |
| `quest.q08.done` | Full | After the actual unlock | Открыто состояние Каменного духа. |

## Q09 — The Last Camp (Full)

Abandoned Camp. The main transition to the north; after at least one Q05 highway is open. Find the camp, clear the rubble with an available tool or a repair. The night track is optional and helps find the landmark. The map of the north can be obtained without Q06/Q07/Q08. States found → cleared → map_obtained.

| Key | Stage | Context | RU text |
|---|---|---|---|
| `quest.q09.title` | Full | Title | Последний привал |
| `quest.q09.start` | Full | At the camp | Кто-то спешно покинул лагерь. Дорога дальше завалена. |
| `quest.q09.obj_clear` | Full | Before clearing | Освободи проход у лагеря. |
| `quest.q09.obj_map` | Full | After clearing | Осмотри оставленную карту на столе. |
| `quest.q09.journal` | Full | Optional entry | Последний караван ждал разрешения идти на север. Разрешение не пришло. |
| `quest.q09.done` | Full | Map unlocked | Путь к Северной заставе отмечен на карте. |

## Q10 — The Frozen Post (Full)

Frozen Post. The main northern crossing, after Q09. Preparing hot food is recommended but not a condition on Cozy or with cold disabled. Road landmarks, one hearth repair; a checkpoint only after the safe point is successfully activated. A guaranteed starting supply at the post. States arrived → post_found → lit.

| Key | Stage | Context | RU text |
|---|---|---|---|
| `quest.q10.title` | Full | Title | Замёрзший пост |
| `quest.q10.start` | Full | Before the cold crossing | Северная дорога открыта ветру. Впереди видна крыша старого поста. |
| `quest.q10.obj_prepare` | Full | Advice, not a mandatory goal | Возьми тёплую еду и топливо, если собираешься идти в холод. |
| `quest.q10.obj_post` | Full | Before discovery | Доберись до первого дорожного поста. |
| `quest.q10.obj_light` | Full | After discovery | Восстанови очаг в укрытии. |
| `quest.q10.journal` | Full | After the fire | На стене висят сухие рукавицы. Хозяин, похоже, собирался вернуться. |
| `quest.q10.done` | Full | When the checkpoint is set | Северное укрытие восстановлено. Здесь можно закрепить точку возвращения. |

## Q11 — The Warden's Circuit (Full)

Warden's Circuit. Main chain. Three authored posts; at night the spirit records the round's sequence, by day Human repairs the waymarkers. Remembering accumulates across nights, with no timer and no reset on death. The UI shows the actual progress {current}/{total}. The waymarkers create a safe crossing per the GDD; do not promise global fast travel. States discovered → marked (set) → repaired (set) → connected.

| Key | Stage | Context | RU text |
|---|---|---|---|
| `quest.q11.title` | Full | Title | Обход хранителя |
| `quest.q11.start` | Full | At the first waymarker | От одного знака к другому тянется оборванная линия. |
| `quest.q11.obj_mark` | Full | Before all marks | Запомни следы обхода у трёх постов: {current}/{total}. |
| `quest.q11.obj_repair` | Full | After the marks | Восстанови дорожные вехи: {current}/{total}. |
| `quest.q11.journal` | Full | After the night round | Хранитель зажигал каждый пост только после того, как видел огонь предыдущего. Один огонь не мог заменить всю дорогу. |
| `quest.q11.done` | Full | After connecting | Вехи снова связаны. Путь к последней заставе открыт. |

## Q12 — The Last Road (Full)

The Last Road. Finale. After Q11; a night memory at the shrine confirms the origin, Human restores the last link, Spirit activates it on a suitable night, the next dawn is the visual resolution. If the player left, the scene can be read in the journal as text or replayed at the waymarker (without a repeat reward); the finale is recorded on the event and does not depend on viewing. Do not force sleep, do not take away the form, do not block the world. States arrived → remembered → restored → activated → completed.

| Key | Stage | Context | RU text |
|---|---|---|---|
| `quest.q12.title` | Full | Title | Последняя дорога |
| `quest.q12.start` | Full | At the shrine | Знак на камне совпадает с тем, что скрыт внутри тебя. |
| `quest.q12.obj_memory` | Full | Before the memory | Ночью осмотри память последнего хранителя. |
| `quest.q12.obj_restore` | Full | After the memory | Восстанови последнюю дорожную связь в человеческом облике. |
| `quest.q12.obj_activate` | Full | After the repair | В облике духа активируй восстановленную веху. |
| `quest.q12.obj_dawn` | Full | After activation | Дождись рассвета. Можешь остаться здесь или вернуться домой. |
| `quest.q12.journal` | Full | After the memory | Хранитель отдал свою оболочку дорожному духу, чтобы кто-то мог вновь связать дороги. Ты не забрал её. Он доверил её тебе. |
| `quest.q12.done` | Full | Finale | Последняя дорога открыта. Твоя история может продолжаться. |

## Additional challenges for long play (Later, no mandatory text at launch)

Existing counters and the almanac can be used: survive 10/30 days, discover all landmarks of one region, collect the known crops, restore the second Q05 path, meet different night events. Do not grant achievements for impossible rule combinations. Do not require daily logins, do not reset the counter on exit. Approve names/rewards only after these systems exist; do not include them in the current queue. The story is complete with Q12 regardless of these activities.
