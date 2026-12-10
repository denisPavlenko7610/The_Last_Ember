# CODE_MAP — The Last Ember

Purpose: small stable index for AI agents. Read before exploring.

## Start here
- `AGENTS.md`
- `Docs/Tasks.md`
- `CODE_MAP.md` (this file)

## Code / asset areas
- `Assets/ (Unity project assets/code)`
- `Packages/`
- `ProjectSettings/`

## Current architecture
Project-owned assembly references (`A → B` means A references B):
- `Core → ∅`; `Gameplay → Core`; `UI → Core, Gameplay`; `Bootstrap → Core, Gameplay, UI`; `ArtLab → Gameplay, UI`; `Editor → Core, Gameplay, Bootstrap, ArtLab, UI`; `EditMode tests → Core, Gameplay, Editor`; `PlayMode tests → Core, Gameplay, UI`.
- This graph excludes Unity, RD and VContainer assemblies; each `.asmdef` is authoritative for its explicit references. The graph is acyclic, and `Gameplay` must not depend on `UI`.

Responsibilities and extension rules:
- Keep rules and session models in `Core` independent of VContainer. Put Unity-facing mechanics, progression and persistence in `Gameplay`; presenters and HUD in `UI`; dependency composition in `Bootstrap`.
- Keep `ArtLab` isolated to lab scenes and out of the Player build; keep `Editor` tooling editor-only. Runtime assemblies must not depend on `UnityEditor`. Add an assembly boundary only for a real ownership or compile-time boundary, preserve the acyclic graph, and update consumers/tests when references change.
- Register app-wide services in `ApplicationLifetimeScope`, scene/session services in the corresponding scene scope, and inject scene-authored objects there. `Core` rules remain usable without a container.
- Author UI with UI Toolkit. Keep shared content in typed assets/catalogs and stable IDs; do not locate project content through runtime string paths. Keep original vendor assets separate from project-owned wrappers and variants.
- `ApplicationLifetimeScope` persists from Boot; `MenuLifetimeScope` and each region's `GameLifetimeScope` are scene-owned children. A game scope owns that scene's `GameSession` and services and is disposed on unload.

## Notes
- Prefer reading only the needed doc section/heading.
- Record actual verification results; do not guess.
- Keep changes scoped to the current task/item.

## Docs inventory (all docs files)
All documentation files currently present under `Docs/`/`docs/`:

- `Docs/Content/00_README.md`
- `Docs/Content/01_WORLD_LAYOUT.md`
- `Docs/Content/02_ENCOUNTERS_AND_EVENTS.md`
- `Docs/Content/03_ECONOMY_AND_PROGRESSION.md`
- `Docs/Design/GDD.md`
- `Docs/Design/LEVEL_DESIGN_BIBLE.md`
- `Docs/Tasks.md`
- `Docs/Narrative/00_README.md`
- `Docs/Narrative/01_STORY_AND_PRESENTATION.md`
- `Docs/Narrative/02_QUEST_BIBLE.md`
- `Docs/Narrative/03_WORLD_TEXTS.md`
- `Docs/Narrative/04_UI_AND_RULES_TEXTS.md`
- `Docs/Narrative/N00_LOCALIZATION_AUDIT.md`
- `Docs/UI/UI_DESIGN_BIBLE.md`
- `docs/Content/00_README.md`
- `docs/Content/01_WORLD_LAYOUT.md`
- `docs/Content/02_ENCOUNTERS_AND_EVENTS.md`
- `docs/Content/03_ECONOMY_AND_PROGRESSION.md`
- `docs/Design/GDD.md`
- `docs/Design/LEVEL_DESIGN_BIBLE.md`
- `docs/Tasks.md`
- `docs/Narrative/00_README.md`
- `docs/Narrative/01_STORY_AND_PRESENTATION.md`
- `docs/Narrative/02_QUEST_BIBLE.md`
- `docs/Narrative/03_WORLD_TEXTS.md`
- `docs/Narrative/04_UI_AND_RULES_TEXTS.md`
- `docs/Narrative/N00_LOCALIZATION_AUDIT.md`
- `docs/UI/UI_DESIGN_BIBLE.md`
