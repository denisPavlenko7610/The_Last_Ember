# The Forgotten Roads — Narrative & Quest Bible 0.6.1

Supplementary documentation to `GDD.md` 0.6. It does not replace the main GDD and does not change the current R01–R06. This is an authored script draft and content catalog, not an implementation report.

**Contents:** 469 unique text keys, 1407 localized values (RU/EN/UK), 12 chains Q01–Q12, staging and integration rules. The key count includes functional UI, items and settings, not only narrative texts.

## Files
- `01_STORY_AND_PRESENTATION.md` — canon, dramaturgy, staging, small environmental stories, reading rules and musical accents.
- `02_QUEST_BIBLE.md` — all 12 chains with conditions, rewards, Russian texts and keys.
- `03_WORLD_TEXTS.md` — all lines, finds, inscriptions and item descriptions in Russian, with the place/condition of display.
- `04_UI_AND_RULES_TEXTS.md` — all interface, warning, difficulty and item hint texts.
- `05_LOCALIZATION_CATALOG.json` — a single catalog of all keys with RU/EN/UK, stage and context. The source of texts for import; not a runtime system.
- Narrative integration tasks, acceptance and tests are consolidated in [Tasks.md](../Tasks.md#narrative-tasks).

## Status and scope
- Demo: 221 keys
- Full: 183 keys
- Later: 2 keys
- P0: 63 keys

P0 means a line may be needed by an existing R task, but does not require a separate implementation. Include only features that actually work. Demo/Full are deferred content; Later — do not include without approval. In P0 only Q01 is mandatory. In the Demo, Q02–Q04 are candidates, Q03 is a convenient chapter resolution; decide the final set after R06. Do not do all Full chapters now.

## Source priority
1. The actual implementation and the latest repository status determine what already works. Do not treat ArtLab as a full game.
2. GDD 0.6 defines the rules and stages; this document details the texts and story staging. If a new artistic detail conflicts with a mechanic, record the conflict and do not change code on your own.
3. The old The Last Ember texts about the eternal winter and three hearths are not Roads canon.
4. The eight `story.*` keys from GDD §2.3 are kept with their original texts. Where functional keys with the same meaning exist, use the existing IDs or an explicit mapping table; do not multiply duplicates.

## Installation
Keep the narrative specification files in `Docs/Narrative/`; task lists are maintained in `Docs/Tasks.md`. `05_LOCALIZATION_CATALOG.json` contains script notes and spoilers; do not put the whole file into Resources/StreamingAssets of a public build. Import only approved keys and localization fields. The translations are a working edition; proofreading in-game and by native speakers is needed before release. The story does not depend on language, random event frequency, sound, DLC or difficulty mode.

Basis: GDD 0.6, §2–4, §5–7, §9–12, §16–17, §20, §22–25; Q01–Q12 and region names are kept. New everyday details, wording and staging are proposed in this supplement, not extracted from code.
