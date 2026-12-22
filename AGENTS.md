# The Forgotten Roads (Unity project: The Last Ember)

- Use [Docs/Tasks.md](Docs/Tasks.md) as the planned consolidated task source and [Docs/Design/GDD.md](Docs/Design/GDD.md)
  for design rules and implementation status (§19). The migration is incomplete: some source queues are staged for deletion
  before their full detail was transferred. Do not commit those deletions until the full task content is recovered into
  `Docs/Tasks.md`. Record design decisions in §18 and verified results in §19, including commands, evidence and open issues.
  Check Git status, preserve existing changes and apply the closest nested `AGENTS.md`.
- If the next task is blocked or depends on unavailable human/external input, leave it open and continue with the earliest open task whose documented dependencies are satisfied. Do not waive a task's design or acceptance gates; return to blocked tasks when their blockers are cleared.
- `Docs/Design/GDD.md` is ~229 KB. Locate §19 (status) and any design section by heading, read only sections the task
  touches, and read the whole file only for a design-wide change. Re-read the exact section before editing it and never
  cite a file you only searched.
- Use the installed Unity version and Unity CLI with Pipeline from this project root. Add another Unity integration only
  for a demonstrated gap.
- Use the linked `RD.DependencyInjection` module for dependency injection. Put composition in `Assets/_Project/Runtime/Bootstrap`; keep
  rules and data usable outside the container. Follow the LifetimeScope wiring in the sibling `Planet_IO` as a reference
  for application-wide and scene-specific lifetimes.
- Before implementing a reusable feature, check the sibling `../UnityTemplates`. If it has a suitable module or kit, use
  that source via the Windows junction workflow: list the units in `UnityTemplates.txt` and run
  `../UnityTemplates/Tools/Link-UnityTemplates.ps1`. Read its README and dependencies, select only the units the current
  task uses and preserve `.meta` files. Keep game-specific wiring and variants in this project. Treat linked folders as shared source.
- Put new game-owned assets under `Assets/_Project` following its folder guide. Keep existing third-party source
  material under `Assets/ThirdPartyAssets`.
- Author asset references in Unity and save them with the scene, prefab, or `.asset` that owns them. Use typed
  serialized fields for local dependencies and typed `ScriptableObject` profiles or catalogs for shared sets or
  lookup by stable gameplay ID. Pass shared catalogs through the relevant `LifetimeScope` when services need them.
  Validate required references and unique IDs during authoring. Reuse `RD.Foundation.Catalog.BuildUniqueDictionary`
  when building a runtime index. Use Localization Asset Tables for assets that vary by locale when Unity Localization
  is in use. For deferred or remote loading, use serialized Addressables `AssetReference` fields and check
  `Modules/Framework/Addressables` in `UnityTemplates` before adding loading code.
- Do not hard-code asset paths, names, GUIDs, or Addressables keys in runtime C# to locate content. This includes
  string-based `Resources.Load` and `Shader.Find` lookups for project assets. Stable gameplay IDs may select entries
  in an authored catalog. Editor import and generation tools may use paths required for their workflow and must
  persist the resulting references in editable Unity assets.
- Use assets already in the project first. Only when nothing there fits, look for free assets with a confirmed license
  that permits commercial use and matches the game's visual style, and download those that fit well. Register every added pack in
  the [GDD asset registry](Docs/Design/GDD.md#21-third-party-asset-registry) with its source, version and license.
- Build all UI (HUD, menus, prompts, debug overlays) with UI Toolkit (UXML/USS, `UIDocument`). Do not use uGUI or IMGUI.
- Author UI layouts in UXML/USS and assemble GameObject hierarchies in Unity scenes and prefabs ahead of time.
  Save the authored assets and their references in version control. Runtime code binds data and actions, switches
  authored UI states, and instantiates existing UXML templates or prefabs. Do not construct UI or prefab hierarchies
  in runtime code. Editor tools may assist authoring and must save their output as editable Unity assets.
- Use `Awaitable` for asynchronous code. Do not add coroutines, `Task`-based Unity flows or UniTask.
- Target Unity 7 APIs: prefer current replacements over obsolete or deprecated ones and keep new code free of
  obsolete-API warnings.
- Use a concise English Git commit title only. Leave out the body, trailers, signatures and attribution.

## Check UnityTemplates first

- Before writing reusable code (parsing, saves, settings, audio, input, navigation, UI helpers, timers, localization, startup, state machines, stats, wallet, inventory, quests, cameras and so on), look in the sibling `../UnityTemplates` for an existing module or kit. Scan `../UnityTemplates/Assets/UnityTemplates/Documentation/ModulesCatalog.md` (every package in one line with its dependencies), then read the module `README.md`.
- Reuse or adapt a fitting module. Write own code only when nothing fits, and say why in the task report. Never copy or fork module sources into this project.
- Link a module by adding its unit to `UnityTemplates.txt` and running `../UnityTemplates/Tools/Link-UnityTemplates.ps1` with Unity closed.

## Tasks come from Tasks.md

- Always take the next task from `Docs/Tasks.md` first. It is the single task list: keep new tasks there, not in other docs, and mark a task done there only after its acceptance criterion holds.

## Task reports

- Report task results in the chat reply only. Never create report, summary or status files for a task (for example `*_Report.md`, `*_SUMMARY.md`, `TASK_RESULT.md`).

## Partial types

- Do not use `partial` types. Allow `partial` only when a framework or source generator requires it (for example attributes or Unity/source-generated code); otherwise keep each type in one file.

## No side branches

- Commit directly to `master`. Do not create feature or task branches unless the user asks for one.
