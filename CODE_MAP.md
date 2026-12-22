# CODE_MAP — The Last Ember

Purpose: index of project code and architecture. See `AGENTS.md` for working rules and task entry points.

## Code / asset areas
- `Assets/ (Unity project assets/code)`
- `Packages/`
- `ProjectSettings/`

## Current architecture
Project-owned assembly references (`A → B` means A references B):
- `Core → ∅`; `Gameplay → Core`; `UI → Core, Gameplay`; `Bootstrap → Core, Gameplay, UI`; `ArtLab → Gameplay, UI`; `Editor → Core, Gameplay, Bootstrap, ArtLab, UI`; `EditMode tests → Core, Gameplay, Editor`; `PlayMode tests → Core, Gameplay, UI`.
- This graph excludes Unity and RD assemblies (including RD.DependencyInjection); each `.asmdef` is authoritative for its explicit references. The graph is acyclic, and `Gameplay` must not depend on `UI`.

Responsibilities and extension rules:
- Keep rules and session models in `Core` independent of the DI container. Put Unity-facing mechanics, progression and persistence in `Gameplay`; presenters and HUD in `UI`; dependency composition in `Bootstrap`.
- Keep `ArtLab` isolated to lab scenes and out of the Player build; keep `Editor` tooling editor-only. Runtime assemblies must not depend on `UnityEditor`. Add an assembly boundary only for a real ownership or compile-time boundary, preserve the acyclic graph, and update consumers/tests when references change.
- Register app-wide services in `ApplicationLifetimeScope`, scene/session services in the corresponding scene scope, and inject scene-authored objects there. `Core` rules remain usable without a container.
- Author UI with UI Toolkit. Keep shared content in typed assets/catalogs and stable IDs; do not locate project content through runtime string paths. Keep original vendor assets separate from project-owned wrappers and variants.
- `ApplicationLifetimeScope` persists from Boot; `MenuLifetimeScope` and each region's `GameLifetimeScope` are scene-owned children. A game scope owns that scene's `GameSession` and services and is disposed on unload.
