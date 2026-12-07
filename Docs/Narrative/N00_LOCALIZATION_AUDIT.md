# N00 — localization audit and key mapping

Date: 2026-12-05, updated 2026-12-06. Status: audit done; the R03–R04 strings are imported and connected (see "Import result").

## Actual state

| What | Fact in the repository |
|---|---|
| String table | `Assets/_Project/Localization/EmberStrings.json` (one table, `id` + `ru/en/uk`, fallback `en`). At commit `d5ad9894` — 147 keys; in the working tree another session added 18 more (R03). |
| Loading | `EmberText` (`Runtime/Gameplay/Localization/EmberText.cs`) — `Resources.Load("EmberStrings")` + `RD.Localization.LocalizationService`; the language is in `PlayerPrefs` `last-ember.locale`. Unity Localization is not installed. Violates the AGENTS.md rule on string-based `Resources.Load`; already recorded as an open question in GDD §19. |
| Notifications | `GameSession.Notify(string)` → the `RoadsHud` message list (4 lines, 5 s, a duplicate refreshes the timer). There are no priorities, no separate warning line and no atmospheric line. |
| Goal | `RoadsHud.Objective` — a placeholder string, filled by nothing. No journal, map or quest model. |
| One-time facts | `GameProgress.SeenStoryIds` (used only by the winter valley, saved by `ValleySaves`). There is no Roads save. |
| R01–R06 | R01 — keys PASS, the art review is waiting for the owner; R02 — PASS in the Editor; R03 — **in progress in a parallel session** (unsaved changes: `Core/Sanctuary.cs`, `Gameplay/SanctuaryZone.cs`, `Gameplay/ShelterHearth.cs`, `FormDirectorTests.cs`, edits to `PlayerController`, `RoadsHud`, `WorldClock`, `EmberStrings.json`, GDD); R04–R06 not started. |

## Checking the `05_LOCALIZATION_CATALOG.json` catalog

- UTF-8, schema 1, 469 entries, all with the fields `key, category, stage, context, ru, en, uk`.
- No duplicate keys; no empty values; the `{…}` token sets match across all three languages.
- Stages: P0 63, Demo 221, Full 183, Later 2.
- The catalog's token format is named (`{title}`); `EmberText` uses `string.Format` (`{0}`). When importing `ui.quest.new` / `ui.quest.completed`, the token must be rewritten to `{0}` in all three languages, or `EmberText` must learn named arguments. Recommendation: `{0}` — less code.

## Keys the code uses that are missing from the table

`graphics.resolution` is the `name` of a UXML element in `MainMenu.cs`, not a key (false positive). The keys
`interaction.hearth.*`, `event.hearth.lit` were added by a parallel session in the working tree — absent at the commit.

## old/new → actual ID mapping

The "actual" decision is which ID to use in code. Existing IDs are not renamed; "retire" is a proposal
to delete after the code is switched, and requires confirmation.

### The eight `story.*` from GDD §2.3

| GDD/catalog | In the table | Actual | When to connect |
|---|---|---|---|
| story.awake | no; the same meaning in `hud.roads.start` (first sentence) | `story.awake`; `hud.roads.start` → retire, the functional part moves to the Q01 goal | R03 (N01) |
| story.first_shift | added by a parallel session (R03) | `story.first_shift` | R03 |
| story.bridge.echo | no | import | R04 |
| story.bridge.done | no | import | R04 |
| story.valley.memory, story.warden, story.identity, story.ending | no | do not import (Demo/Full) | later |

The old `story.a.wake`, `story.c.life`, `story.l.paths`, `story.r3.empty`, `story.h.first`, `story.lake.*`,
`story.heights.*` are winter valley canon; Roads does not use them; they stay for `Valley_P0`.

### Functional strings with the same meaning

| Catalog | Existing ID | Actual |
|---|---|---|
| ui.form.human / ui.form.spirit («Человек»/«Дух») | hud.form.human / hud.form.spirit («Странник»/«Дорожный дух») | `ui.form.*` per the catalog glossary; `hud.form.*` → retire (used only by `RoadsHud`) |
| ui.phase.day / dusk / night / dawn | hud.day, hud.night (Valley); hud.dusk (R03, with a timer) | Roads: `ui.phase.*`; Valley stays on `hud.day/night`; `hud.dusk` → replace with `ui.phase.dusk` (seconds until night do not need a separate argument) |
| ui.warn.dusk | event.dusk, event.dusk.lit (R03) | `ui.warn.dusk`; consolidate the R03 keys into it |
| ui.warn.unprotected | hud.exposed (R03) | `ui.warn.unprotected` |
| ui.warn.hearth_out | hud.exposed.hearth (R03) | `ui.warn.hearth_out` |
| ui.info.sanctuary | hud.shelter (R03, with fuel) | `ui.info.sanctuary` for the first entry; keep the `hud.shelter` fuel line as functional |
| ui.action.ignite | interaction.hearth.light (R03) | `ui.action.ignite` |
| ui.action.spirit / ui.action.human | interaction.hearth.spirit / .human (R03) | `ui.action.*` |
| ui.error.human_required | form.denied.human | keep `form.denied.human` (says how to fix it); do not import the catalog one |
| ui.error.spirit_required | form.denied.spirit (generic) | `form.denied.spirit` for the pulse; import `ui.error.spirit_required` for the Q01 track |
| ui.error.materials | gameplay.notenough (unused), build.need | `ui.error.materials` + `build.need` for the list; `gameplay.notenough` → retire |
| ui.error.inventory_full | interaction.full («Сумка полна.») | `interaction.full` (shared with the valley); do not import the catalog one |
| ui.info.saved / ui.error.save_failed / ui.error.load_failed | save.saved / save.write.failure / save.load.failure | the existing `save.*` |
| ui.action.save / ui.action.continue | pause.save / pause.resume | the existing `pause.*` |
| item.wood.name / item.stone.name | item.wood / item.stone | the existing ones (`item.<id>` scheme) |
| item.bridge_part.name | — | import as `item.bridge_part` |
| item.*.desc, item.hearth.* | — | do not import: there is no description UI |

### Import for R03–R05 (the other P0 keys are not needed by the current task)

- R03: `story.awake`, `story.first_shift`, `ui.form.human/spirit`, `ui.phase.day/dusk/night/dawn`, `ui.warn.dusk`,
  `ui.warn.unprotected`, `ui.warn.hearth_out`, `ui.info.sanctuary`, `ui.info.spirit`, `ui.action.ignite`,
  `ui.action.human`, `ui.action.spirit`, `ui.error.sanctuary_required`.
- R04 (Q01 only): `quest.q01.title/start/obj_echo/obj_cache/obj_repair/blocked/repeat/done`, `story.bridge.echo`,
  `story.bridge.done`, `ui.action.remember/inspect/open/restore`, `ui.info.remembered`, `ui.info.dawn_marked`,
  `ui.error.spirit_required`, `ui.error.materials`, `ui.error.already_taken`, `ui.quest.new/updated/completed`,
  `item.bridge_part`.
- Do not connect: `quest.q01.journal` (there is no journal), `ui.menu.*`, `ui.form.ember`, `ui.error.combat` (there are no enemies in Roads),
  `ui.error.night_required` (no code path), `ui.action.interact/take`.

Import manually into `EmberStrings.json` without `context`, with `stage`/`kind`, as the code is connected. No generator is needed.
Demo/Full/Later and the whole JSON do not go into the build; `Docs/` is not runtime.

## Import result (2026-12-06)

The parallel R03 session finished before the import; its work is preserved. The `EmberStrings.json` table has 195 keys.

- Imported from the catalog (token `{title}` → `{0}` in all three languages): `story.awake`, `story.first_shift`,
  `story.bridge.echo`, `story.bridge.done`, `ui.form.human/spirit`, `ui.phase.day/dusk/night`, `ui.warn.dusk`,
  `ui.warn.unprotected`, `ui.warn.hearth_out`, `ui.info.sanctuary/spirit/remembered/dawn_marked`,
  `ui.action.ignite/human/spirit/remember/inspect/open/restore`,
  `ui.error.sanctuary_required/spirit_required/materials/already_taken`,
  `quest.q01.title/start/obj_echo/obj_cache/obj_repair/blocked/repeat/done`, `ui.quest.new/updated/completed`,
  `item.bridge_part`.
- New functional keys (not from the catalog): `hud.prompt.e` "[E] {0}", `hud.prompt.f` "[F] {0}", `hud.prompt.cost`
  "{0} · {1}", `form.prompt.spirit` (a "spirit only" suffix for the hint), `event.item.got`.
- Deleted after switching the code: `hud.form.human/spirit`, `hud.roads.start`, `event.shift.spirit`, `event.dawn`,
  `event.dusk`, `event.dusk.lit`, `hud.dusk`, `hud.exposed`, `hud.exposed.hearth`, `interaction.hearth.light/spirit/human`,
  `gameplay.notenough`. Kept as functional: `interaction.hearth.relight/fuel/full/out/day`, `event.hearth.lit`,
  `hud.shelter`.
- Not imported (no code path): `ui.phase.dawn` (dawn is shown by the phase switching to "Day"), `quest.q01.journal`,
  `ui.error.night_required`, `ui.error.combat`, `ui.menu.*`, `ui.form.ember`, `ui.action.interact/take`, `item.*.desc`,
  `item.hearth.*`, all Demo/Full/Later.
- Check: `QuestRulesTests.StringTableHasUniqueIdsAllLanguagesAndMatchingTokens` — unique IDs, three languages,
  identical tokens, no named tokens, no `quest.q02`–`q12` and no spoiler `story.valley.memory/warden/identity/ending`.
- Known rough edge: the gather hint glues the action and the item together («Зібрати Деревина ×3»); the grammatical case of item names
  in ru/uk is the existing behavior of `interaction.gather` and was not changed.

## R06 addendum (2026-12-06): entering Roads from the main menu

- New functional keys (the Narrative 05 catalog has no suitable P0 keys; `ui.menu.new_world/load_world` is
  the Demo world-creation screen and is not used): `menu.roads.continue` "Continue the road / Продолжить путь / Продовжити
  шлях", `menu.roads.play` "The Forgotten Roads / Забытые дороги / Забуті дороги". The table has 197 keys.
