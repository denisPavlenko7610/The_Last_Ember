# N00 — аудит локализации и сопоставление ключей

Дата: 2026-12-05, обновлено 2026-12-06. Статус: аудит выполнен; строки R03–R04 импортированы и подключены (см. «Результат импорта»).

## Фактическое состояние

| Что | Факт в репозитории |
|---|---|
| Таблица строк | `Assets/_Project/Localization/EmberStrings.json` (одна таблица, `id` + `ru/en/uk`, fallback `en`). На коммите `d5ad9894` — 147 ключей; в рабочем дереве другая сессия добавила ещё 18 (R03). |
| Загрузка | `EmberText` (`Runtime/Gameplay/Localization/EmberText.cs`) — `Resources.Load("EmberStrings")` + `RD.Localization.LocalizationService`; язык в `PlayerPrefs` `last-ember.locale`. Unity Localization не установлен. Нарушает правило AGENTS.md о строковых `Resources.Load`; уже записано открытым вопросом в GDD §19. |
| Уведомления | `GameSession.Notify(string)` → список сообщений `RoadsHud` (4 строки, 5 с, дубликат обновляет таймер). Приоритетов, отдельной строки предупреждения и атмосферной строки нет. |
| Цель | `RoadsHud.Objective` — строка-заглушка, ничем не заполняется. Журнала, карты, квестовой модели нет. |
| Одноразовые факты | `GameProgress.SeenStoryIds` (используется только зимней долиной, сохраняется `ValleySaves`). Сейва Roads нет. |
| R01–R06 | R01 — клавиши PASS, арт-оценка ждёт владельца; R02 — PASS в Editor; R03 — **в работе в параллельной сессии** (несохранённые изменения: `Core/Sanctuary.cs`, `Gameplay/SanctuaryZone.cs`, `Gameplay/ShelterHearth.cs`, `FormDirectorTests.cs`, правки `PlayerController`, `RoadsHud`, `WorldClock`, `EmberStrings.json`, GDD); R04–R06 не начаты. |

## Проверка каталога `05_LOCALIZATION_CATALOG.json`

- UTF-8, schema 1, 469 записей, поля `key, category, stage, context, ru, en, uk` у всех.
- Дубликатов ключей нет; пустых значений нет; наборы токенов `{…}` совпадают во всех трёх языках.
- Стадии: P0 63, Demo 221, Full 183, Later 2.
- Формат токенов каталога — именованный (`{title}`), `EmberText` использует `string.Format` (`{0}`). При импорте `ui.quest.new` / `ui.quest.completed` токен нужно переписать на `{0}` во всех трёх языках или научить `EmberText` именованным аргументам. Рекомендация: `{0}` — меньше кода.

## Ключи, которые использует код, но нет в таблице

`graphics.resolution` — это `name` элемента UXML в `MainMenu.cs`, не ключ (ложное срабатывание). Ключи
`interaction.hearth.*`, `event.hearth.lit` добавлены параллельной сессией в рабочем дереве — на коммите отсутствуют.

## Сопоставление old/new → actual ID

Решение «actual» — какой ID использовать в коде. Существующие ID не переименованы; «retire» — предложение
удалить после переключения кода, требует подтверждения.

### Восемь `story.*` из GDD §2.3

| GDD/каталог | Есть в таблице | Actual | Когда подключать |
|---|---|---|---|
| story.awake | нет; тот же смысл в `hud.roads.start` (первая фраза) | `story.awake`; `hud.roads.start` → retire, функциональная часть уходит в цель Q01 | R03 (N01) |
| story.first_shift | добавлен параллельной сессией (R03) | `story.first_shift` | R03 |
| story.bridge.echo | нет | импортировать | R04 |
| story.bridge.done | нет | импортировать | R04 |
| story.valley.memory, story.warden, story.identity, story.ending | нет | не импортировать (Demo/Full) | позже |

Старые `story.a.wake`, `story.c.life`, `story.l.paths`, `story.r3.empty`, `story.h.first`, `story.lake.*`,
`story.heights.*` — канон зимней долины, Roads их не использует; остаются для `Valley_P0`.

### Функциональные строки с тем же смыслом

| Каталог | Существующий ID | Actual |
|---|---|---|
| ui.form.human / ui.form.spirit («Человек»/«Дух») | hud.form.human / hud.form.spirit («Странник»/«Дорожный дух») | `ui.form.*` по глоссарию каталога; `hud.form.*` → retire (используется только `RoadsHud`) |
| ui.phase.day / dusk / night / dawn | hud.day, hud.night (Valley); hud.dusk (R03, с таймером) | Roads: `ui.phase.*`; Valley остаётся на `hud.day/night`; `hud.dusk` → заменить `ui.phase.dusk` (секунды до ночи — отдельный аргумент не нужен) |
| ui.warn.dusk | event.dusk, event.dusk.lit (R03) | `ui.warn.dusk`; R03-ключи свести к нему |
| ui.warn.unprotected | hud.exposed (R03) | `ui.warn.unprotected` |
| ui.warn.hearth_out | hud.exposed.hearth (R03) | `ui.warn.hearth_out` |
| ui.info.sanctuary | hud.shelter (R03, с топливом) | `ui.info.sanctuary` для первого входа; строка топлива `hud.shelter` — оставить как функциональную |
| ui.action.ignite | interaction.hearth.light (R03) | `ui.action.ignite` |
| ui.action.spirit / ui.action.human | interaction.hearth.spirit / .human (R03) | `ui.action.*` |
| ui.error.human_required | form.denied.human | оставить `form.denied.human` (говорит, как исправить); каталожный не импортировать |
| ui.error.spirit_required | form.denied.spirit (общий) | `form.denied.spirit` для импульса; `ui.error.spirit_required` импортировать для следа Q01 |
| ui.error.materials | gameplay.notenough (не используется), build.need | `ui.error.materials` + `build.need` для списка; `gameplay.notenough` → retire |
| ui.error.inventory_full | interaction.full («Сумка полна.») | `interaction.full` (общий с долиной); каталожный не импортировать |
| ui.info.saved / ui.error.save_failed / ui.error.load_failed | save.saved / save.write.failure / save.load.failure | существующие `save.*` |
| ui.action.save / ui.action.continue | pause.save / pause.resume | существующие `pause.*` |
| item.wood.name / item.stone.name | item.wood / item.stone | существующие (схема `item.<id>`) |
| item.bridge_part.name | — | импортировать под `item.bridge_part` |
| item.*.desc, item.hearth.* | — | не импортировать: нет UI описаний |

### Импортировать на R03–R05 (остальные P0 — не нужны текущей задаче)

- R03: `story.awake`, `story.first_shift`, `ui.form.human/spirit`, `ui.phase.day/dusk/night/dawn`, `ui.warn.dusk`,
  `ui.warn.unprotected`, `ui.warn.hearth_out`, `ui.info.sanctuary`, `ui.info.spirit`, `ui.action.ignite`,
  `ui.action.human`, `ui.action.spirit`, `ui.error.sanctuary_required`.
- R04 (только Q01): `quest.q01.title/start/obj_echo/obj_cache/obj_repair/blocked/repeat/done`, `story.bridge.echo`,
  `story.bridge.done`, `ui.action.remember/inspect/open/restore`, `ui.info.remembered`, `ui.info.dawn_marked`,
  `ui.error.spirit_required`, `ui.error.materials`, `ui.error.already_taken`, `ui.quest.new/updated/completed`,
  `item.bridge_part`.
- Не подключать: `quest.q01.journal` (журнала нет), `ui.menu.*`, `ui.form.ember`, `ui.error.combat` (врагов в Roads
  нет), `ui.error.night_required` (нет пути кода), `ui.action.interact/take`.

Импорт — вручную в `EmberStrings.json` без `context`, со `stage`/`kind`, по мере подключения кода. Генератор не нужен.
Demo/Full/Later и весь JSON в сборку не попадают; `Docs/` не runtime.

## Результат импорта (2026-12-06)

Параллельная сессия R03 завершилась до импорта; её работа сохранена. Таблица `EmberStrings.json` — 195 ключей.

- Импортированы из каталога (токен `{title}` → `{0}` во всех трёх языках): `story.awake`, `story.first_shift`,
  `story.bridge.echo`, `story.bridge.done`, `ui.form.human/spirit`, `ui.phase.day/dusk/night`, `ui.warn.dusk`,
  `ui.warn.unprotected`, `ui.warn.hearth_out`, `ui.info.sanctuary/spirit/remembered/dawn_marked`,
  `ui.action.ignite/human/spirit/remember/inspect/open/restore`,
  `ui.error.sanctuary_required/spirit_required/materials/already_taken`,
  `quest.q01.title/start/obj_echo/obj_cache/obj_repair/blocked/repeat/done`, `ui.quest.new/updated/completed`,
  `item.bridge_part`.
- Новые функциональные ключи (не из каталога): `hud.prompt.e` «[E] {0}», `hud.prompt.f` «[F] {0}», `hud.prompt.cost`
  «{0} · {1}», `form.prompt.spirit` (суффикс «только дух» к подсказке), `event.item.got`.
- Удалены после переключения кода: `hud.form.human/spirit`, `hud.roads.start`, `event.shift.spirit`, `event.dawn`,
  `event.dusk`, `event.dusk.lit`, `hud.dusk`, `hud.exposed`, `hud.exposed.hearth`, `interaction.hearth.light/spirit/human`,
  `gameplay.notenough`. Оставлены как функциональные: `interaction.hearth.relight/fuel/full/out/day`, `event.hearth.lit`,
  `hud.shelter`.
- Не импортированы (нет пути кода): `ui.phase.dawn` (рассвет показывается сменой фазы на «День»), `quest.q01.journal`,
  `ui.error.night_required`, `ui.error.combat`, `ui.menu.*`, `ui.form.ember`, `ui.action.interact/take`, `item.*.desc`,
  `item.hearth.*`, все Demo/Full/Later.
- Проверка: `QuestRulesTests.StringTableHasUniqueIdsAllLanguagesAndMatchingTokens` — уникальные ID, три языка,
  одинаковые токены, нет именованных токенов, нет `quest.q02`–`q12` и спойлерных `story.valley.memory/warden/identity/ending`.
- Известная шероховатость: подсказка сбора склеивает действие и предмет («Зібрати Деревина ×3»); падеж названий
  предметов в ru/uk — существующее поведение `interaction.gather`, не менялось.

## Дополнение R06 (2026-12-06): вход в Roads из главного меню

- Новые функциональные ключи (в каталоге Narrative 05 подходящих P0-ключей нет; `ui.menu.new_world/load_world` —
  Demo-экран создания мира, не используется): `menu.roads.continue` «Continue the road / Продолжить путь / Продовжити
  шлях», `menu.roads.play` «The Forgotten Roads / Забытые дороги / Забуті дороги». Таблица — 197 ключей.
