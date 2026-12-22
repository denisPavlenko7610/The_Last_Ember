# Tasks — The Forgotten Roads

The single task list. Verified results and evidence live in [GDD §19](Design/GDD.md#19-p0-status), approved design
changes in [GDD §18](Design/GDD.md#18-design-change-log).

## How to pick the next task

1. Start with R01 and R06. If the nearest task is blocked, leave it open and take the earliest open task whose stated
   dependencies are met. Never waive acceptance criteria or gates.
2. Until R06 closes, only approved P0 work and the maintenance audit (AU) below are allowed. AU tasks fix, verify or
   clean what exists; they add no gameplay scope. Demo, Full and Later start only at their recorded gates.
3. LD, UI, C and N IDs detail the master and R/D/F tasks. They are not separate queues.

| Section | Specification |
|---|---|
| P0, audit, master backlog | [GDD](Design/GDD.md) |
| [Level design](#level-design-tasks) | [Level Design Bible](Design/LEVEL_DESIGN_BIBLE.md) |
| [UI/UX](#ui-ux-tasks) | [UI Design Bible](UI/UI_DESIGN_BIBLE.md) |
| [Content](#content-tasks) | [Content README](Content/00_README.md) |
| [Narrative](#narrative-tasks) | [Narrative README](Narrative/00_README.md) |

## Task rules

- Keep tasks, criteria, dependencies and statuses here only.
- Check the real repository before changing anything; do not rewrite working systems without a reason.
- Reuse RD.DependencyInjection, UI Toolkit and the linked UnityTemplates modules. Keep stable IDs, save compatibility
  and original third-party assets.
- Buying assets, paid services, publishing, Steamworks access, scope changes and final approval need the owner.
- Task statuses: DONE, PARTIAL, BLOCKED, NOT STARTED, DEFERRED. Check results: PASS, FAIL, NOT TESTED. Compilation is
  not a playthrough; an art review needs real frames and the owner.
- Mark a task done only after its acceptance criterion holds, record evidence in GDD §19, then remove it from here.

<a id="p0-r01-r06"></a>

## Current P0 queue

| ID | Task | Acceptance | Status |
|---|---|---|---|
| R01 | Finish the ArtLab checks | Form and preset keys checked by hand; owner review of silhouettes, trace and palette from saved frames. | BLOCKED: physical keyboard check, owner review |
| R06 | External playtest | Record whether players understood the transformation, found the trace unaided, returned in the morning and want to go out again; check the missed-night case; choose a hypothesis from GDD §17. | BLOCKED: external players |

**Implemented P0 state.** Human and Spirit share one root and capsule; a form change keeps position, HP and inventory.
The shared clock drives dusk and night; hearth and return state drive the form. The trace survives the night, the part
is granted once, the repaired bridge is passable in both forms. Save slots restore progress; pause and inventory block
gameplay input only.

**Already done** (evidence in GDD §19): master 001–044, 047–050, 341–342; LD-003–006, 008–011, 015, 034; UI-001–011,
013–039, 041–048; content C00.

<a id="audit-tasks"></a>

## Project audit — AU (maintenance, allowed before R06)

Found by a static audit on 2026-12-22. Unity execution results are recorded in [GDD §19](Design/GDD.md#19-p0-status).

### Bugs and risks

- [ ] **AU-005. Scene load failure feedback.** `MainMenu` only logs a failed scene change. Show a localized message and
  keep a retry path (UI-119, UI-120).

### Verification gaps

- [ ] **AU-010. Retry Pipeline-blocked tasks.** Complete the remaining checks: 046, 051 and LD-007/012/014/016. UI-002,
  UI-003 and LD-006 passed this Editor session; see GDD §19. Keep AU-010 open until the remaining gates pass.
- [ ] **AU-015. Physical input pass.** Keyboard and mouse in a focused Player build for every binding, including rebinding.
- [ ] **AU-016. Fresh Windows build check.** Build from the current commit; record build report, size and errors.

### Code health

- [ ] **AU-018. Split `RoadsHud`** (~710 lines) into presenters per panel, following `InventoryPanelPresenter`.
- [ ] **AU-019. Shared HUD code.** List duplication between `GameHud` and `RoadsHud` and move it into shared presenters.
- [ ] **AU-020. One type per concern in `SessionServices.cs`.** `SessionTicker`, `PauseService` and the interaction
  interfaces go to their own files.
- [ ] **AU-021. Allocations in combat.** `TryAttack` and `TryPulse` copy `FrostMote.Active` on each use; profile first.
- [ ] **AU-022. Scene searches.** Replace `FindObjectsByType`/`FindAnyObjectByType` in `FrostMote` with registries
  supplied by the scope; reuse one helper in both save classes (master 501).
- [ ] **AU-024. Content validation gate.** `ContentValidator` is opt-in; run it from an EditMode test and before a build.

### Project hygiene

- [ ] **AU-025. Product identity.** `productName` is "The Last Ember", the menu title matches it, `companyName` is
  `DefaultCompany`, the game is "The Forgotten Roads". Owner confirms the names; check the save path impact first (the
  change moves `persistentDataPath`).
- [ ] **AU-026. Winter valley decision.** `Valley_P0` is still in the build list and main menu. Owner decides keep,
  dev-only or remove; Demo must not ship it (LD-080, UI-134).
- [ ] **AU-027. Unused packages.** Check `com.unity.feature.2d`, `com.unity.ugui` and unused modules in the manifest;
  remove only what recompile, tests and a build prove unnecessary.
- [ ] **AU-028. Local output cleanup.** `Artifacts/` (~1.7 GB), `Builds/` (~0.8 GB), root `RDDependencyInjection-*.xml`
  and empty `AgentScripts/`. Owner approves deletion; ignore test result files.
- [ ] **AU-029. Git LFS coverage.** Only four files use LFS; the pack is ~330 MB. Add patterns for new binaries; any
  history rewrite needs the owner.
- [ ] **AU-030. CI.** There is none. Add a local or hosted script that compiles, runs tests and validates content.
- [ ] **AU-031. Unverified licenses.** Resolve or exclude every NOT VERIFIED entry in GDD §21 (master 302, 563).

### Documentation

- [ ] **AU-032. Translate the Level Design Bible** to English; keep IDs, numbers and anchors.
- [ ] **AU-033. Translate the UI Design Bible** to English; keep screen IDs and test IDs.
- [ ] **AU-034. Remaining Russian in GDD and Narrative.** Translate explanatory prose; keep RU game lines as
  localization content.
- [ ] **AU-035. Slim the GDD.** §19 is most of a ~470 KB file. Move old evidence to a dated archive under `Docs/` and keep
  current status per task; update AGENTS.md links.
- [ ] **AU-036. Bible drift.** Compare both bibles with the implemented UI and scenes and mark what is built, changed or
  not started.
- [ ] **AU-037. Text catalogs.** Check `05_LOCALIZATION_CATALOG.json` against `EmberStrings.json` for drifted P0 keys
  (the old N00 mapping is in git history: `Docs/Narrative/N00_LOCALIZATION_AUDIT.md`).

<a id="after-p0"></a>

## After P0 — D00–D11, F00–F04, L00

Do not start until R01–R06 are closed or explicitly revised.

| ID | Task | Acceptance |
|---|---|---|
| D00 | Playtest review | One first-night problem chosen, change recorded, rerun. |
| D01 | Daytime home tasks | Workbench, chest, cooking; the night has a meaningful human activity, the spirit gets a clear refusal. |
| D02 | One-crop farm | Plant, grow, harvest, seeds, save; growth ignores pause and restart. |
| D03 | Moon garden and second quest | Forewarning, night mark, morning seeds, home use; a skip does not block. |
| D04 | Verdant | New look and measurable trace bonus, shared inventory; Ember completes the same quest. |
| D05 | Combat and weather | One sentry and a second weather profile; readable attack, dodge, no endless chase. |
| D06 | House and building modules | Extend the ready house or a minimal verified grid; sanctuary respects shape, furniture persists. |
| D07 | Difficulty and needs | Cozy/Standard, Custom Lite, food and enemies off without blocking story; world snapshot. |
| D08 | First region | Finished route, 3–5 chains or finds, readable map, checked POI density. |
| D09 | Audio, art, UX | Licensed tracks, readable traces, three languages, real 720p/1080p run. |
| D10 | Demo build | Separate content set without Full scenes, working saves, play continues after the chapter. |
| D11 | Steam preparation | Owner provides App ID; release checks, page and trailer from the real game. |
| F00 | Full plan | Estimate from the real Demo; confirm three regions or cut. |
| F01 | Amber Valley | Two routes, mill, new crops, chapter II. |
| F02 | Northern Outpost | Heat and blizzard, Stone, safe routes, final chapter. |
| F03 | Full systems | Hard/Merciless, extended rules and extra buildings only with proven value. |
| F04 | Completion | Finale, free life, Demo import, regression, performance, licenses. |
| L00 | DLC decision | Only after real release data. |

<a id="content-tasks"></a>

## Content and game systems — C01–C09

C tasks detail R/D/F. Do not start D/F before R06 or an explicit owner decision. Read GDD 0.6, Narrative 0.6.1 and the
content specifications, check `git status` and existing systems first. Do not change Unity, packages, DI, stable IDs or
the winter slot; add no dependencies or paid assets. Report BLOCKED when a check is unavailable. Do not extend P0.

- **C01 — road, house, bridge (R04 after R02/R03).** Adapt the current scene per World Layout §2: one authored shelter,
  slab, bridge, static trace, ghost path if present; guaranteed resources, visible bank. Keep Q01 stages. No farm, combat,
  weather scheduler or biome generation. Acceptance: the first route there and back in both forms without console grants
  or restart; closed bridge cannot be bypassed; before/after frames and measured time.
- **C02 — runs and the game's promise (R05/R06, then D00).** Saves at four Q01 stages; skipped first night, staying home,
  short exit and return, dawn, full inventory, double press. Both forms without HP or item loss; winter slot untouched.
  Propose a 5–8 person test and record observations; never pose as external players. Change one factor at a time.
- **C03 — night at home and economy (D01).** Existing workbench and container; a later Q04 chest is an upgrade only after
  agreement. Candidate fuel 120 s per wood; three cycles, dead hearth, spirit exit, rest, fuel save. The spirit uses the
  container, not tools. No automation. Acceptance: a night at home has a useful activity, not waiting.
- **C04 — root and moon garden (D02 → D03 → D04, separately).** One crop and bed, seed return, cooking, game-time growth;
  then Q02 with guaranteed bloom, ripeness kept in the morning, full inventory keeps the harvest; then Verdant, with base
  Ember still completing Q02. No more crops until one example passes. Acceptance: full seed → harvest → food cycle, load
  at every stage, access with events off, measured Verdant bonus.
- **C05 — patrol and forecast (D05).** One Skeleton with readable wind-up, bypass, pulse and retreat; one extra weather
  profile. No dependence on music. The enemy never blocks a mandatory trace, passes a closed door or spawns inside the
  player; off with Enemies Off. No raids. A second enemy only after testing the first.
- **C06 — expandable house and world rules (D06/D07).** Check real meshes; prefer the ready hut with extensions over
  rewriting the scene. Sanctuary is separate from safe rest. Check door, roof, dead fire, load. Connect Cozy/Standard/
  Custom Lite to supported fields only and save the snapshot. Acceptance: two worlds with different rules, no leaking.
- **C07 — first full area (D08).** After the bridge: garden, waymarker, cellar if possible, side route, renewable food.
  Blockout and timing first; no large empty map. Q03 ends the chapter, Q04 optional. Check 3–5 seeds, blockers, trace
  readability, both forms. No layout change for saved worlds without migration.
- **C08 — polish and Demo build (D09–D11).** Existing AudioService, MusicScheduler, Narrative localization, approved
  licenses. Compare 720p/1080p frames with ArtLab; night brightness, trace contrast, home state. Demo contains no Full
  scenes or spoilers. No automatic publishing; Steam checks need the owner's App ID and a real test.
- **C09 — valley, outpost, life after the finale (F00–F04).** After Demo evaluation: map the valley's two routes, then the
  northern posts and warmth. Q05–Q12 per Narrative, Q06–Q08 optional. Measure real times. No DLC. Check transitions,
  regional saves and the campaign on base Ember with extra needs and enemies off.

### Content check matrix

| ID | Scenario | Success | Stage |
|---|---|---|---|
| CT01 | Bridge closed/open | No bypass before repair, passage after | R04 |
| CT02 | Ghost gone before approach | Trace available, no duplicate key | R04 |
| CT03 | First night skipped | Next night available | R04–06 |
| CT04 | Dead hearth, open door | Form and safety computed separately | R03/D06 |
| CT05 | Full inventory at cache or harvest | Nothing lost or duplicated | R05/D02 |
| CT06 | Save at dusk | Assigned profile unchanged | D03/D05 |
| CT07 | Moonleaf with events off | Guaranteed window, harvest stays in the morning | D03 |
| CT08 | Three days of food and fuel | Costs and time recorded, no soft-lock | D01–07 |
| CT09 | Enemies off | Mandatory path available | D07 |
| CT10 | Night without sound | Warning, trace and threat visible | D09 |
| CT11 | Second valley route | Repairing one does not close the other | F01 |
| CT12 | North with cold off | All story goals reachable | F02 |
| CT13 | After the finale | Quests and base persist, ordinary events continue | F04 |
| CT14 | Demo import | Original slot kept, copy compatible | F04 |

Report for content tasks: task and commit, files, commands with results, frames, logs, measured times, GDD fit,
contradictions, next task.

<a id="narrative-tasks"></a>

## Story and localization — N00–N06

Mechanics come from the GDD, new wording from the narrative catalog. No separate story, dialogue or quest-graph
framework, scripting language, voice-over or save system. Keep scenes, stable IDs, UI Toolkit, PlayerRoot and saves.
Import only the lines the current task uses; never ship the whole JSON with spoilers.

- **N00 — localization check inside the nearest R task.** Find the real tables, notifications and objective UI. Map the
  eight `story.*` keys of GDD §2.3 and new keys to actual IDs; never rename silently. Check keys, languages, arguments,
  stages and contexts. No importer until there is a recurring need. Record connected and unconnected strings.
- **N01 — R02/R03 form and hints.** `story.awake`, `story.first_shift`, `ui.warn.dusk/unprotected/hearth_out`,
  `ui.info.sanctuary/spirit`, form hints and refusal reasons. One line for the first transformation. Dead fire and leaving
  are one grace state; cancel hides the stale warning. An open door affects enemies, not the form. Acceptance: day, night
  and form are clear; refusals explain why; language change keeps state; Verdant/Stone hidden until unlocked.
- **N02 — R04 Q01 from trace to bridge.** Only Q01, states `available/remembered/part_obtained/restored`. The trace stays
  after the ghost and repeats after a missed night; the mark survives dawn; the objective names the place; hints match the
  stage. No demo-end screen. Acceptance: full loop, missed night, wrong form, repeat cache, no materials, full inventory;
  no double reward or early spoiler.
- **N03 — R05/R06 saves and playtest.** Save facts, one-time flags, tasks and rewards, not localized strings or toasts; no
  story replay on load; Roads slot only. Ask players without explanation why the night form matters, where the trace is,
  what to do in the morning, why the home matters and what they want next. Record who found the trace without lore, wanted
  another night or skipped captions. No statistics from a small sample; fix unclear goals with landmarks before notes.
- **N04 — after R06, D01–D04.** Home observations, farm lines, Q02 and item descriptions with their mechanics. Moon bloom
  persists into morning; Verdant lines only after D04; Q03/Q04 at D08. A few everyday finds, one simple journal page.
- **N05 — D08–D11 Demo and editing.** Demo keys, real chapter end, CTA only with a valid link and Steam context; the player
  stays in the forest. No Full/DLC spoilers or test entries. Check three languages and accessibility; translations are not
  release-proofread.
- **N06 — F01/F02/F04 full story.** Q05–Q12, regional finds, three posts, final scene; the mandatory chain works with
  enemies and random weather off; no identity spoiler before Q12 is remembered. After the finale both forms and the free
  world remain, events repeat, freed travellers do not walk their old route. DLC only after L00.

### Narrative check matrix

| ID | Scenario | Expected |
|---|---|---|
| NT01 | Switch RU/EN/UK with an active objective | Correct text and arguments, state unchanged |
| NT02 | Re-import the catalog | No duplicate keys, manual edits kept |
| NT03 | Night skipped | Q01 trace guaranteed next cycle |
| NT04 | Dawn before the trace / after remembered | Correct objective, mark kept |
| NT05 | Human reads trace / Spirit repairs bridge | Clear refusal, state unchanged |
| NT06 | Full inventory on part grant | Unique item kept, no false success |
| NT07 | Save at each Q01 stage | No repeated toasts, rewards or items |
| NT08 | Hearth dies, exit and return | Stale warning cancelled, no spam |
| NT09 | Danger during a story line | Danger wins, input not blocked |
| NT10 | Sound and atmosphere captions off | Main objective still clear |
| NT11 | 720p/1080p, large UI, three languages | No clipping, fallback and tokens correct |
| NT12 | Random night events off + Q02 | Moon garden available, harvest survives dawn |
| NT13 | Enemies off + Q08 | Activation possible without combat |
| NT14 | Demo build | No Q05–Q12 or Full spoilers, CTA matches the product |
| NT15 | Finale while the player is elsewhere | Completion saved, replay gives no reward |
| NT16 | After the finale | Both forms, home, farm and ordinary nights work |

Manual proofreading and art review are separate criteria. No PASS for missing systems.

## Master backlog — 045–594

Set statuses from the real repository only. Items overlapping UI, LD or C IDs close together with them.

### Controls and character

- [ ] **045. Gamepad.** Controls and navigation. DEFERRED: P0 gate open; UI Bible §5.2 needs an owner decision.
- [ ] **046. Game feel.** Check responsiveness and feedback. PARTIAL: input response observed; full feedback and movement
  measurements remain (AU-010).

### Items and inventory

- [ ] **051. Inventory UI.** Icons, count, description. OPEN: `ItemDefinition` has no icon or description references; the
  presenter binds name and count only; author the data/UI feature before verification (AU-010).
- [ ] **052. Drag and drop.** Move, split, merge.
- [ ] **053. Dropping.** Persistent loot objects.
- [ ] **054. Quick slots.** Consumables and tools.
- [ ] **055. Equipment.** Weapon, tool, clothing, lantern, backpack, accessory.
- [ ] **056. Consumables.** Food, healing, effects.
- [ ] **057. Visual equipment.** KayKit models and attachments.
- [ ] **058. Quest items.** Protected from loss and consumption.
- [ ] **059. Storage.** Persistent containers.
- [ ] **060. Icon rendering.** One camera, light and background.
- [ ] **061. Inventory tests.** Filling, swapping, death, form, load.

### Gathering and crafting

- [ ] **062. ResourceNode.** Types, time, requirements, rewards.
- [ ] **063. Wood.** Branches, trees, axes.
- [ ] **064. Stone.** Deposits and pickaxes.
- [ ] **065. Plants.** Berries, herbs, mushrooms, seeds.
- [ ] **066. Tools.** Requirements and efficiency.
- [ ] **067. Resource renewal.** By game time.
- [ ] **068. RecipeDefinition.** Ingredients, result, station, unlock.
- [ ] **069. CraftingService.** Atomic crafting.
- [ ] **070. Hand crafting.** First tools and campfire.
- [ ] **071. Workbench.** Complex items.
- [ ] **072. Recipe unlocks.** Finds, quests, structures.
- [ ] **073. Crafting menu.** Categories, filters, requirements.
- [ ] **074. Starting recipes.** Axe, pickaxe, sword, lantern, chest, workbench, building.
- [ ] **075. Gathering effects.** Sound and particles.
- [ ] **076. Resource economy.** Mandatory resources never run out.

### Survival

- [ ] **077. PlayerVitals.** Independent needs.
- [ ] **078. Food.** Satiety and hunger.
- [ ] **079. Health.** Damage, healing, regeneration.
- [ ] **080. Temperature.** Adapt to biomes.
- [ ] **081. Spirit abilities.** Separate cost from temperature.
- [ ] **082. Fuel.** Stock, warnings, multipliers.
- [ ] **083. Rest.** Recovery in safe places.
- [ ] **084. Bed.** Rest and respawn point.
- [ ] **085. Timed effects.** Healing, warmth, food bonuses.
- [ ] **086. Death.** Losses, form, quest items.
- [ ] **087. Recovering belongings.** Persistent bags.
- [ ] **088. Softlock protection.** Play can always continue.
- [ ] **089. First-day balance.** Food, fuel, building, adventure.

### Building

- [ ] **090. BuildController.** Drop the mandatory HeatEmitter (`SpawnBuilding` assumes one).
- [ ] **091. BuildableDefinition.** Footprint, category, cost, prefab, conditions.
- [ ] **092. Grid.** Sizes and rotation.
- [ ] **093. Cell occupancy.** Structures and obstacles.
- [ ] **094. Preview.** Valid and invalid placement.
- [ ] **095. Surfaces.** Height, slope, floor, ground.
- [ ] **096. Floors.** Wood and stone modules.
- [ ] **097. Walls.** Cell edges.
- [ ] **098. Doors.** Opening and enemy access.
- [ ] **099. Windows.** Wall variants.
- [ ] **100. Roofs.** Single-storey rooms.
- [ ] **101. Rooms.** Closed outline and roof.
- [ ] **102. Sanctuary.** Several shelters and hearths.
- [ ] **103. Form at home.** Stay human at night.
- [ ] **104. Rest safety.** Separate from form protection.
- [ ] **105. Roof hiding.** Interior visibility.
- [ ] **106. Dismantling.** Refunds and consequences.
- [ ] **107. Moving furniture.** Rearranging.
- [ ] **108. Fences and gates.** Protect the plot.
- [ ] **109. Paths.** Decor.
- [ ] **110. Furniture.** Tables, chairs, beds, shelves, chests, cabinets.
- [ ] **111. Lighting.** Lanterns, candles, lamps.
- [ ] **112. Production structures.** Workbench, pot.
- [ ] **113. Building menu.** Categories, cost, icons.
- [ ] **114. House compositions.** Settlements and test scenes.
- [ ] **115. Building saves.** Containers, doors, furniture, hearths.
- [ ] **116. Building playtest.** Comfort and interest.

### Farming

- [ ] **117. PlantDefinition.** Stages, climate, yield, seeds.
- [ ] **118. Garden beds.** Place, plant, harvest, save.
- [ ] **119. Growth stages.** Quaternius Crops.
- [ ] **120. Growth.** Game time and load.
- [ ] **121. Seeds.** Crop renewal.
- [ ] **122. Lightroot.** Base crop.
- [ ] **123. Berries.** Renewable food.
- [ ] **124. Moonleaf.** Night bloom.
- [ ] **125. Weather.** Growth modifiers.
- [ ] **126. Temperature.** Climate requirements.
- [ ] **127. Cooking.** Shared recipes and stations.
- [ ] **128. Dishes.** Root, berries, stew, infusion.
- [ ] **129. Cooking UI.** Ingredients, effects, time.
- [ ] **130. Farm effects.** Growth, harvest, sound.
- [ ] **131. Farm economy.** Less food-search routine.
- [ ] **132. Forms.** Human grows, spirit finds night crops.

### Combat

- [ ] **133. Damage intake.** Remove the direct FrostMote dependency (`PlayerController` iterates `FrostMote.Active`).
- [ ] **134. EnemyDefinition.** Stats, attacks, rewards, behavior.
- [ ] **135. Combat states.** Idle, patrol, chase, attack, recovery, retreat, dead.
- [ ] **136. Navigation.** Obstacle avoidance.
- [ ] **137. Detection.** Range, line of sight, pursuit.
- [ ] **138. Human attack.** Animation, direction, hit window.
- [ ] **139. Weapons.** Stats and visuals from definitions.
- [ ] **140. Spirit pulse.** Damage, knockback, cooldown.
- [ ] **141. Dodge.** Align movement and damage.
- [ ] **142. Hits.** Sound, particles, reaction.
- [ ] **143. Telegraphing.** Readable attack warnings.
- [ ] **144. Skeleton sentry.** KayKit Skeletons.
- [ ] **145. Wandering shadow.** Fast spirit.
- [ ] **146. Attacker count.** Limit surrounding.
- [ ] **147. Spawning.** Night, region, distance, rules.
- [ ] **148. Disengage.** Limit chases.
- [ ] **149. Shelters.** Walls and doors stop enemies.
- [ ] **150. Enemy loot.** Definitions without duplication.
- [ ] **151. Peaceful play.** Quests without enemies.
- [ ] **152. Combat playtest.** Readability, difficulty, fun.

### Time, weather and spirit

- [ ] **153. WorldClock.** One time across regions.
- [ ] **154. Day phases.** Dawn, Day, Dusk, Night.
- [ ] **155. Lighting.** Smooth transitions, fog, shadows.
- [ ] **156. WeatherDefinition.** Probability, duration, modifiers.
- [ ] **157. Weather schedule.** Detach from the old winter quest.
- [ ] **158. Clear weather.** Base profile.
- [ ] **159. Rain.** Particles, sound, light.
- [ ] **160. Fog.** Visibility and mood.
- [ ] **161. Forecast.** Warnings.
- [ ] **162. NightEventDefinition.** Conditions, probability, content.
- [ ] **163. Night schedule.** Deterministic choice and save.
- [ ] **164. Ordinary night.** Standard exploration.
- [ ] **165. Echo night.** Travellers and traces.
- [ ] **166. Moon night.** Rare plants.
- [ ] **167. Omens.** Sky, sound, messages.
- [ ] **168. Calendar.** Day, phase, weather, events.
- [ ] **169. Repeatability.** A skip never blocks story.
- [ ] **170. Combinations.** Check weather with night events.
- [ ] **171. SpiritAspectDefinition.** Aspect configurations.
- [ ] **172. Ember.** Pulse and warmth.
- [ ] **173. Echo sight.** Reveal hidden things.
- [ ] **174. Hidden traces.** Form, event, progress.
- [ ] **175. Spirit finds.** Memories, seeds, relics.
- [ ] **176. Verdant.** Nature traces, weaker pulse.
- [ ] **177. Visual differences.** Core, geometry, particles, sound.
- [ ] **178. Unlocking aspects.** Exploration and story.
- [ ] **179. Hearth choice.** Persist the choice.
- [ ] **180. Abilities menu.** Benefits and conditions.
- [ ] **181. Balance.** No obviously best aspect.
- [ ] **182. Night playtest.** New options, not only limits.

### Difficulty

- [ ] **183. WorldRules.** Persistent world settings.
- [ ] **184. Cozy.** Calm play.
- [ ] **185. Standard.** Main balance.
- [ ] **186. Multipliers.** Damage, fuel, growth, resources, needs.
- [ ] **187. Disabling mechanics.** Food, enemies, events, weather.
- [ ] **188. New world.** Name, difficulty, seed.
- [ ] **189. Custom Lite.** Demo settings.
- [ ] **190. Survival tab.** Needs and drain.
- [ ] **191. World and weather tab.** Day length and events.
- [ ] **192. Enemies tab.** Frequency and damage.
- [ ] **193. Resources and farm tab.** Yield and growth.
- [ ] **194. Saves tab.** Manual saves and losses.
- [ ] **195. Help tab.** Hints and markers.
- [ ] **196. Changing rules.** Confirmation and safe apply.
- [ ] **197. Saving rules.** Presets do not change old worlds.
- [ ] **198. Edge combinations.** Story with mechanics off.

### Quests and story

- [ ] **199. QuestDefinition and QuestLog.** Conditions, unlock, tracking.
- [ ] **200. Stable stages.** Migrations.
- [ ] **201. Rewards.** No double grants.
- [ ] **202. Journal.** Active, completed, optional.
- [ ] **203. Tracked objective.** HUD selection.
- [ ] **204. Story finds.** Items, notes, signs.
- [ ] **205. Atmosphere lines.** Never block control.
- [ ] **206. Notification queue.** Critical messages first.
- [ ] **207. Echo lines.** No dialogue trees.
- [ ] **208. Rereading.** Journal records.
- [ ] **209. Almanac.** Plants, enemies, relics, places.
- [ ] **210. Narrative localization catalog.** Existing EmberText.
- [ ] **211. Q01 Lost Crossing.** Bring to completion.
- [ ] **212. Q02 Moon Garden.** Seeds, Verdant, growing.
- [ ] **213. Q03 Roadside Sign.** Waymarker and chapter end.
- [ ] **214. Q04 Empty Cellar.** Dungeon, cache, blueprint.
- [ ] **215. The house that waited.** Items and notes.
- [ ] **216. Traveller stories.** Narrative 0.6.1.
- [ ] **217. Chapters.** Titles and staging.
- [ ] **218. RU/EN/UK.** Keys, fonts, overflow.

### World

- [ ] **219. RegionDefinition.** ID, scene, bounds, climate, resources, music.
- [ ] **220. Hybrid generation.** Authored geography, procedural decor.
- [ ] **221. Seed.** Repeatable placement.
- [ ] **222. Object IDs.** Stable across versions.
- [ ] **223. Biomes.** Density and resources.
- [ ] **224. Forests.** Groves and clearings.
- [ ] **225. Rocks.** Clusters and deposits.
- [ ] **226. Vegetation.** Grass, flowers, bushes, mushrooms.
- [ ] **227. Environment composer.** Reusable compositions.
- [ ] **228. Roads.** Routes and landmarks.
- [ ] **229. Water.** Rivers, lakes, banks.
- [ ] **230. POI.** IDs, availability, states.
- [ ] **231. Traversal.** Mandatory roads and approaches.
- [ ] **232. Build exclusion.** Quest zones.
- [ ] **233. Map.** Discovered areas and landmarks.
- [ ] **234. Markers.** Home, resources, places.
- [ ] **235. Transitions.** Loading, clock, inventory, position.
- [ ] **236. Region performance.** Measure before streaming.

### Whispering Forest

- [ ] **237. Geography.** Content 0.6.2 and playtest.
- [ ] **238. Start.** Cart, road, resources.
- [ ] **239. House at the fork.** Interior, fuel, story.
- [ ] **240. Berry clearing.** Food and side route.
- [ ] **241. Old bridge.** Before and after states.
- [ ] **242. Moon garden.** Ruins and night bloom.
- [ ] **243. Cellar.** Entrance, dungeon, reward.
- [ ] **244. Waymarker.** Chapter end.
- [ ] **245. Roadside finds.** Camps, chests, secrets.
- [ ] **246. Abandoned buildings.** KayKit.
- [ ] **247. Night routes.** Ghosts and traces.
- [ ] **248. Enemies.** Safe paths.
- [ ] **249. Farm plots.** Base sites.
- [ ] **250. Landmarks.** Trees, towers, ruins.
- [ ] **251. Area size.** No long empty walks.
- [ ] **252. Content density.** Regular discoveries.
- [ ] **253. Forest playtest.** Story, home, farm, night.

### Dungeons

- [ ] **254. Entrances.** Existing SceneFlow.
- [ ] **255. Dungeon kit.** Walls, floors, doors, columns.
- [ ] **256. Interactions.** Levers, keys, chests, seals.
- [ ] **257. Puzzles.** Night observation, day action.
- [ ] **258. Conditional passages.** Safe exit in both forms.
- [ ] **259. Rewards.** Relics, blueprints, finds.
- [ ] **260. Dungeon saves.** Doors, chests, enemies, puzzles.
- [ ] **261. First dungeon.** A finished location.
- [ ] **262. Dungeon check.** Entry, exit, death, dawn, load.

### Art

- [ ] **263. ArtLab.** Approve palette, proportions, light.
- [ ] **264. KayKit.** Unify materials without editing originals.
- [ ] **265. Quaternius Crops.** Match style.
- [ ] **266. Nature materials.** Grass, ground, rock, water, wood.
- [ ] **267. Seasonal variants.** Green, autumn, snowy trees.
- [ ] **268. Wind.** Cheap vegetation animation.
- [ ] **269. Water.** Color, reflection, motion.
- [ ] **270. House.** Warm lighting.
- [ ] **271. Campfire.** Flame, sparks, smoke.
- [ ] **272. Spirit.** Core, trail, pulse, transformation.
- [ ] **273. Ghosts.** Transparency, glow, fade.
- [ ] **274. Weather.** Rain, fog, snow, blizzard.
- [ ] **275. Gathering.** Chips, dust, plants.
- [ ] **276. Building.** Preview, place, dismantle.
- [ ] **277. Combat.** Hits, damage, dodge, death.
- [ ] **278. Structure reveals.** Bridge, waymarkers, mechanisms.
- [ ] **279. Post-processing.** Bloom and grading.
- [ ] **280. Effect intensity.** Flashes and shake.
- [ ] **281. Screenshots.** Fixed angles for comparison.
- [ ] **282. Visual audit.** Remove placeholders and inconsistencies.

### Audio

- [ ] **283. AudioService.** Extend RD.Audio.
- [ ] **284. Volume.** Master, Music, Ambient, SFX, UI.
- [ ] **285. SoundscapeProfile.** Regions and states.
- [ ] **286. Day forest.** Birds, wind, leaves.
- [ ] **287. Night.** Quiet and mysterious sounds.
- [ ] **288. Home.** Fire and comfort.
- [ ] **289. Dungeons.** Echo, drips, wind.
- [ ] **290. Weather.** Rain, snow, blizzard.
- [ ] **291. Footsteps.** Surfaces and forms.
- [ ] **292. Tools.** Gathering and crafting.
- [ ] **293. Farm.** Planting and harvest.
- [ ] **294. Combat.** Hits, misses, warnings.
- [ ] **295. Transformation motif.** Recognizable cue.
- [ ] **296. Traveller motif.** Short theme.
- [ ] **297. MusicScheduler.** Home, exploration, night, danger, discovery.
- [ ] **298. Music pauses.** Not continuous.
- [ ] **299. Transitions.** Priorities and smoothness.
- [ ] **300. Menu music.** A fitting track.
- [ ] **301. Looping.** Level and no clicks.
- [ ] **302. Audio licenses.** Sources and attribution.
- [ ] **303. Audio playtest.** A full session.

### UI and UX (see also the UI queue)

- [ ] **304. Design system.** Colors, fonts, spacing, components; check against UI-013–018.
- [ ] **305. Main menu.** Background, music, styling.
- [ ] **306. HUD.** Stats, form, time.
- [ ] **307. Needs.** Hide disabled mechanics.
- [ ] **308. Form indicator.** Human, Spirit, state.
- [ ] **309. Hearth indicator.** Fuel and protection.
- [ ] **310. Sunset.** Visual and audio warning.
- [ ] **311. Weather UI.** Conditions and forecast.
- [ ] **312. Tooltips.** Purpose and requirements.
- [ ] **313. Notifications.** Items, recipes, quests, abilities.
- [ ] **314. Map and journal.** Linked tabs.
- [ ] **315. Pause.** Resume, save, settings, exit.
- [ ] **316. Graphics UI.** Resolution, quality, shadows, FPS, VSync.
- [ ] **317. Accessibility.** Scale, contrast, effects, captions.
- [ ] **318. Loading.** Progress and hints.
- [ ] **319. UI errors.** Clear messages.
- [ ] **320. Confirmations.** Delete, exit, reset.
- [ ] **321. Resolutions.** 720p, 1080p, 1440p, 4K.
- [ ] **322. UI control.** Mouse, keyboard, gamepad.
- [ ] **323. Teaching.** Through actions and environment.

### Saves and tools

- [ ] **324. RoadsSaves.** Keep RD.Save and backups.
- [ ] **325. World schema.** Version, seed, region, WorldRules.
- [ ] **326. Multiple worlds.** Separate IDs and files.
- [ ] **327. Metadata.** Name, difficulty, time, region, date.
- [ ] **328. Save selection.** Continue, load, create.
- [ ] **329. World deletion.** Confirmation and backup.
- [ ] **330. Player in save.** Position, form, state, equipment, needs, cooldowns.
- [ ] **331. Region in save.** Resources, POI, structures.
- [ ] **332. Buildings in save.** ID, position, rotation, fuel, contents.
- [ ] **333. Farm in save.** Growth, yield, beds.
- [ ] **334. Weather and nights in save.** Schedule, timers, rewards.
- [ ] **335. Loot in save.** Bags, chests, notable enemies.
- [ ] **336. Quests in save.** Stages, flags, records, rewards.
- [ ] **337. Autosave.** Intervals and events.
- [ ] **338. Manual save.** Difficulty rules.
- [ ] **339. Save on exit.** Handle abnormal termination.
- [ ] **340. Atomic write.** Temp file, backup, replace.
- [ ] **343. RoadsSaves bounds.** Use region configuration.
- [ ] **344. Restore order.** Data, objects, player, presentation.
- [ ] **345. Repeated loads.** No object or subscription build-up.
- [ ] **346. Damaged files.** Backup and incompatible versions.
- [ ] **347. End-to-end save test.** All Demo mechanics after restart.
- [ ] **348. Dev menu.** Editor and Development builds only.
- [ ] **349. Dev: time.** Day, dusk, night.
- [ ] **350. Dev: weather.** Force a profile.
- [ ] **351. Dev: night events.** Start a chosen encounter.
- [ ] **352. Dev: items.** Grant for tests.
- [ ] **353. Dev: needs.** Edit stats.
- [ ] **354. Dev: quests.** Stages through real systems.
- [ ] **355. Dev: teleport.** Existing POI only.
- [ ] **356. Building grid view.** Cells and rooms.
- [ ] **357. AI tools.** Routes and detection.
- [ ] **358. HeatGrid tools.** Heat view.
- [ ] **359. Prefab builder.** Common objects.
- [ ] **360. Material variant tool.** Color and season.
- [ ] **361. Creature variant tool.** Enemies and spirit.
- [ ] **362. POI tools.** IDs and surroundings.
- [ ] **363. Localization check.** Missing and unused keys.
- [ ] **364. Test world.** Fixed seed.
- [ ] **365. Content documentation.** Items, recipes, plants, enemies, buildings, regions, quests.
- [ ] **366. Production check.** Add an item, plant and building without core changes.

### Demo and Steam

- [ ] **367. EditionConfig.** Content and feature availability.
- [ ] **368. One Unity project.** Shared systems and repository.
- [ ] **369. Demo build profile.** Windows.
- [ ] **370. Full build profile.** Base regions.
- [ ] **371. Development build profile.** Diagnostics.
- [ ] **372. Boot.** Edition initialization.
- [ ] **373. SceneCatalog.** Available regions.
- [ ] **374. Demo content.** Forest, forms, first chapter, free play.
- [ ] **375. Demo boundary.** Explanation and store page.
- [ ] **376. Demo ending.** Life continues in the forest.
- [ ] **377. No timer.** Never cut a session.
- [ ] **378. Data separation.** Exclude Full-only content.
- [ ] **379. Edition dependencies.** Check Resources, scenes, prefabs.
- [ ] **380. Save paths.** Separate Demo and Full.
- [ ] **381. Demo → Full.** Import keeping the original.
- [ ] **382. Import compatibility.** Schema and content.
- [ ] **383. Demo UI.** Badge, chapter end, store.
- [ ] **384. Exclude ArtLab.** No test scenes in release.
- [ ] **385. Automated build.** Version, edition, scenes, report.
- [ ] **386. Standalone Demo/Full.** Runs without Editor.
- [ ] **387. Steamworks requirements.** Check current documentation.
- [ ] **388. Title.** Clear "The Forgotten Roads".
- [ ] **389. App ID.** Owner provides real IDs.
- [ ] **390. Steam API.** Minimal, no custom DRM.
- [ ] **391. Fallback.** Works without Steam API.
- [ ] **392. Overlay.** Store and pause.
- [ ] **393. Steam Cloud.** After local saves are verified.
- [ ] **394. Cloud conflicts.** Offline, several PCs and versions.
- [ ] **395. Depots.** Separate Demo/Full delivery.
- [ ] **396. Closed branch.** Testing.
- [ ] **397. Steam Playtest.** If needed.
- [ ] **398. Store description.** Genre, features, localization.
- [ ] **399. Store screenshots.** Real gameplay.
- [ ] **400. Store art.** Capsules, logo, background.
- [ ] **401. Trailer.** Show human and spirit.
- [ ] **402. System requirements.** Measured.
- [ ] **403. Credits and licenses.** Third-party material.
- [ ] **404. AI disclosure.** Actual use and platform rules.
- [ ] **405. Clean system.** Install and play through.
- [ ] **406. Closed test.** Player feedback.
- [ ] **407. Demo fixes.** Controls, clarity, stability.
- [ ] **408. Full game page.** Publish when materials are ready.
- [ ] **409. Public demo.** Check and owner approval.
- [ ] **410. Next Fest.** Current terms and dates.
- [ ] **411. Demo results.** Feedback, problems, purchase interest.

### Full and regions

- [ ] **412. Feedback.** Strengths and problems.
- [ ] **413. Game loop.** Pick the interesting mechanics.
- [ ] **414. Balance.** Gathering, food, building, combat, night.
- [ ] **415. Full scope.** Confirm three regions or cut.
- [ ] **416. Item catalog.** Useful items only.
- [ ] **417. Building catalog.** Base, production, furniture.
- [ ] **418. Enemy catalog.** Distinct behaviors.
- [ ] **419. Story chains.** Narrative 0.6.1.
- [ ] **420. Schedule.** From real Demo velocity.
- [ ] **421. Amber Valley look.** Autumn trees and settlements.
- [ ] **422. Valley geography.** Routes, mill, orchards.
- [ ] **423. Forest transition.** Save both regions.
- [ ] **424. Village.** KayKit Medieval and Furniture.
- [ ] **425. Caravan.** Carts, crates, tracks.
- [ ] **426. Mill.** Restoration and recipes.
- [ ] **427. Processing.** Products and dishes.
- [ ] **428. Old orchard.** Rare crops.
- [ ] **429. Valley plants.** Sunleaf and approved crops.
- [ ] **430. Materials.** More building.
- [ ] **431. Q05 Missing Caravan.** Restore the route.
- [ ] **432. Q06 Silent Mill.** Technology.
- [ ] **433. Q07 Old Orchard.** Seeds.
- [ ] **434. Q08 Stone Seal.** Stone.
- [ ] **435. Q09 Last Camp.** Prepare for the north.
- [ ] **436. Stone.** Defense, speed, seals.
- [ ] **437. Stone guardian.** Slow strong attacks.
- [ ] **438. Star night.** Magic materials.
- [ ] **439. Fog night.** Encounters and finds.
- [ ] **440. Valley dungeons.** Modular assets.
- [ ] **441. Chapter records.** Miller, gardener, caravan, gate.
- [ ] **442. Valley music.** Regional character.
- [ ] **443. Valley playtest.** Cross-region progression.
- [ ] **444. Winter valley.** Reuse HeatGrid, snow, ice.
- [ ] **445. Northern look.** Mountains, lakes, shelters.
- [ ] **446. Northern routes.** Distance between hearths.
- [ ] **447. Thawing.** Local exploration.
- [ ] **448. Blizzards.** Warnings, visibility, heat.
- [ ] **449. Northern shelters.** Intermediate rest.
- [ ] **450. Warm gear.** Slower cooling.
- [ ] **451. Ember.** Thawing and cold bonuses.
- [ ] **452. Frost mushrooms.** Crops and recipes.
- [ ] **453. Northern sentry.** Fitting behavior.
- [ ] **454. FrostMote.** Heat interaction.
- [ ] **455. Frost night.** Cold and finds.
- [ ] **456. First post.** Start of the keepers chain.
- [ ] **457. Second and third posts.** Routes and infrastructure.
- [ ] **458. Q10 Frozen Post.** Restore the shelter.
- [ ] **459. Q11 Keeper's Round.** Link the waymarkers.
- [ ] **460. Last sanctuary.** Main location.
- [ ] **461. Q12 Last Road.** Story finale.
- [ ] **462. Hero's origin.** Records and environment.
- [ ] **463. Finale staging.** Light, music, ghosts.
- [ ] **464. After the finale.** Both forms, free play.
- [ ] **465. North playtest.** Cold, abilities, story.

### Full systems and DLC

- [ ] **466. Fatigue.** Extra need.
- [ ] **467. Wetness.** Rain, clothing, cooling.
- [ ] **468. Spoilage.** Batch shelf life.
- [ ] **469. Preservation.** Drying and recipes.
- [ ] **470. Hard.** Harsh economy.
- [ ] **471. Merciless.** Maximum difficulty.
- [ ] **472. Custom.** GDD §12.1 settings.
- [ ] **473. Gear.** Better tools, weapons, clothing, lanterns, backpacks.
- [ ] **474. Stations.** Only for new options.
- [ ] **475. Hearths.** Base autonomy.
- [ ] **476. Building.** Materials, furniture, decor.
- [ ] **477. Farming.** Approved crops.
- [ ] **478. Cooking.** Expedition dishes.
- [ ] **479. Restored roads.** Convenient travel.
- [ ] **480. Rare finds.** Repeatable events.
- [ ] **481. Almanac.** Full content.
- [ ] **482. Long-term goals.** Collections, base, challenges.
- [ ] **483. Post-finale events.** Existing systems.
- [ ] **484. Free play.** Without story progress.
- [ ] **485. Long-term economy.** No chores, no useless resources.
- [ ] **486. Content IDs.** Base and additional.
- [ ] **487. Content catalog.** Register regions and configs.
- [ ] **488. Optional packages.** Base never needs DLC.
- [ ] **489. DLC availability.** Ownership, install, compatibility.
- [ ] **490. DLC saves.** Keep absent-content data.
- [ ] **491. Unavailable region.** Safe exit without overwriting.
- [ ] **492. DLC delivery.** App ID, depots, packages doc.
- [ ] **493. DLC compatibility.** Additions never break a world.
- [ ] **494. Extension test.** New region and items without core changes.
- [ ] **495. DLC plans.** Roots Below, Sleeping Canopy, Frozen Sea, Land of Fire; nothing before release.

### Performance, testing and release

- [ ] **496. Targets.** Minimum hardware and resolution.
- [ ] **497. CPU profiling.** Logic, AI, UI, world.
- [ ] **498. GPU profiling.** Light, shadows, water, particles.
- [ ] **499. Memory.** Scenes, textures, models, audio.
- [ ] **500. Update.** Optimize measured hot paths.
- [ ] **501. Object searches.** Frequent `FindObjectsByType` (AU-022).
- [ ] **502. Combat.** Allocations and extra checks.
- [ ] **503. Resources and plants.** Batched updates.
- [ ] **504. HeatGrid.** Cost of large areas.
- [ ] **505. Lighting.** Dynamic shadows and sources.
- [ ] **506. Materials.** SRP Batcher and instancing.
- [ ] **507. Environment.** LOD, culling, density.
- [ ] **508. Particles.** Limit excess.
- [ ] **509. Audio.** Voices and import.
- [ ] **510. UI Toolkit.** Do not update unchanged elements.
- [ ] **511. Scene loading.** Async and transitions.
- [ ] **512. Saves.** Large worlds without hitches.
- [ ] **513. Leaks.** Menu, regions, loads.
- [ ] **514. Soak test.** Several game days.
- [ ] **515. Large base.** Buildings, containers, plants, light.
- [ ] **516. Weak hardware.** Not only RTX 5070 Ti.
- [ ] **517. Steam Deck.** If possible.
- [ ] **518. Performance report.** Before and after.
- [ ] **519. Test plan.** Systems and interactions.
- [ ] **520. EditMode.** Inventory, formulas, crafting, time, progress.
- [ ] **521. PlayMode.** Objects, forms, scenes, UI, saves.
- [ ] **522. Recipes.** Cost, unlock, results.
- [ ] **523. Items.** Icons, descriptions, use.
- [ ] **524. Buildings.** Place, dismantle, rooms.
- [ ] **525. Plants.** Growth, harvest, seeds.
- [ ] **526. Enemies.** Navigation, attacks, death, rewards.
- [ ] **527. Quests.** Stages, rewards, repeat interactions.
- [ ] **528. Dungeons.** Entry, exit, puzzles.
- [ ] **529. Night events.** Schedule and repeats.
- [ ] **530. Weather.** Needs, plants, visibility.
- [ ] **531. Spirit aspects.** Abilities and switching.
- [ ] **532. Difficulty.** Each preset is completable.
- [ ] **533. Custom.** Conflicting combinations.
- [ ] **534. Region transitions.** Inventory, time, form, state.
- [ ] **535. Load during transformation.** No repeat rewards.
- [ ] **536. Death during quests.** Progress kept.
- [ ] **537. Building near POI.** Never blocks story.
- [ ] **538. Demo → Full test.** Various stages and bases.
- [ ] **539. Incompatible saves.** Message, original intact.
- [ ] **540. Offline.** Launch and local saves.
- [ ] **541. Cloud and overlay.** Real App IDs.
- [ ] **542. Localization.** RU, EN, UK.
- [ ] **543. Accessibility.** Readability and controls.
- [ ] **544. Full playthrough.** Without the dev menu.
- [ ] **545. After the finale.** Home, farm, night.
- [ ] **546. External Full test.** New players.
- [ ] **547. Critical bugs.** Fix without scope growth.
- [ ] **548. Regression.** Recheck after fixes.
- [ ] **549. First five minutes.** Build interest.
- [ ] **550. First transformation.** A memorable moment.
- [ ] **551. First night discovery.** Teach the unique mechanic.
- [ ] **552. First bridge.** Emotional reward.
- [ ] **553. Home.** Comfort and personalization.
- [ ] **554. Regions.** Own atmosphere.
- [ ] **555. Story moments.** Staging without long dialogue.
- [ ] **556. Finale.** Closure and climax.
- [ ] **557. Visual artifacts.** Clipping, flicker, materials.
- [ ] **558. Audio artifacts.** Clicks, repeats, levels.
- [ ] **559. Temporary UI.** Remove debug panels.
- [ ] **560. Placeholders.** Replace unfinished elements.
- [ ] **561. Texts.** Terms, grammar, translations.
- [ ] **562. Icons.** Readable and accurate.
- [ ] **563. Credits.** Authors and licenses.
- [ ] **564. Achievements.** Story, exploration, building.
- [ ] **565. Achievement grants.** Load and offline.
- [ ] **566. Steam Cloud.** Final paths and conflicts.
- [ ] **567. Release depot.** No test content.
- [ ] **568. Beta branch.** Final testing.
- [ ] **569. Release candidate.** Frozen code and content.
- [ ] **570. RC contents.** Regions, quests, items, licenses.
- [ ] **571. Debug tools.** Excluded from public builds.
- [ ] **572. Versioning.** Version, commit, build report.
- [ ] **573. Final trailer.** Real gameplay.
- [ ] **574. Screenshots.** Best real scenes.
- [ ] **575. Description.** Actual features.
- [ ] **576. Steam art.** Current requirements.
- [ ] **577. Localized pages.** EN, RU, UK.
- [ ] **578. Price.** Market and owner decision.
- [ ] **579. Demo/Full differences.** Clear description.
- [ ] **580. Demo update.** Fixes and compatibility.
- [ ] **581. FAQ.** Controls, difficulty, saves, performance.
- [ ] **582. Bug reports.** Version, log, description.
- [ ] **583. Known issues.** Significant limits.
- [ ] **584. Support.** Saves, cloud, settings.
- [ ] **585. Rollback.** Previous stable build.
- [ ] **586. Steamworks forms.** Questionnaires, licenses, declarations.
- [ ] **587. Steam review.** Submit after owner approval.
- [ ] **588. Install from Steam.** Check the real build.
- [ ] **589. Final RC playthrough.** Start to finale.
- [ ] **590. Feature freeze.** Fixes only.
- [ ] **591. Release announcement.** Description and trailer.
- [ ] **592. First patch.** Critical fix process.
- [ ] **593. Owner approval.** Quality and store readiness.
- [ ] **594. Release The Forgotten Roads.** Publish the approved version.

<a id="level-design-tasks"></a>

## Level design — LD

Details R/D/F and master tasks. Check the real scene first; before R06 only audit and P0. Demo starts after R06/D00,
Full after F00, DLC only by owner decision. Ranges: 006–024 P0, 025–085 Demo, 086–118 Full valley and north,
119–128 integration and release, 129–132 Later.

### P0

- [ ] **LD-007. Metrics.** Measure form speeds, capsule, step, camera, interaction, day length. PARTIAL: authored values
  inspected; calibrated movement and step verification remain (AU-010).
- [ ] **LD-012. House.** Door, hearth, sanctuary footprint and work sides reachable regardless of visual light. PARTIAL:
  hearth and form transition checked; work sides and lighting-independent access remain (AU-010).
- [ ] **LD-013. Form at the boundary.** Night, exit, return, dying fire, manual change, dawn; no flicker.
- [ ] **LD-014. Start resources.** At least 6 wood and 4 stone before the bridge, plus hearth supplies if needed. OPEN:
  static totals pass; the physical gathering route remains to be verified (AU-010).
- [ ] **LD-016. Slab and cache.** Slab reachable, trace and cache co-located, no part before Remember. OPEN: static checks
  pass; physical access and the in-play Remember gate remain to be verified (AU-010).
- [ ] **LD-017. Echo path.** Reuse EchoWalker; check collisions and 15–30 s staging; the mark stays, no escort required.
- [ ] **LD-018. Night readability.** Normal-camera frames at 720p/1080p without sound and bloom; ghost and trace visible on stone.
- [ ] **LD-019. Skipped night.** Skip event, night and load; story repeats, progress kept.
- [ ] **LD-020. Q01 repair.** Spends 3 wood + 2 stone + bridge_part and opens once; a refusal spends nothing.
- [ ] **LD-021. Far bank.** A reachable view or find without Full content; both forms cross after repair.
- [ ] **LD-022. P0 saves.** Before trace, after Remember, with part, after repair; death, full inventory and reload never duplicate or block.
- [ ] **LD-023. P0 standalone.** Start to far bank without dev menu; time, frames, log.
- [ ] **LD-024. R06.** External playtest and one improvement iteration.

### Demo: geography, home, POI, events

- [ ] **LD-025. Forest size.** Compare P0 with a 320×192 m candidate by speed and density.
- [ ] **LD-026. Reachability graph.** House, bridge, garden, cellar, waymarker, exit; mandatory path needs no Q02/Q04.
- [ ] **LD-027. River and edges.** Blockers, both-side bypasses and edges before repair.
- [ ] **LD-028. Main road.** Authored turns and sightlines; 60–120 s of pure walking to the exit.
- [ ] **LD-029. Side paths.** West berry clearing and east garden–cellar–waymarker loop; branches return or reward.
- [ ] **LD-030. POI pads.** Match the Bible to real scenes and entrances; no empty pads.
- [ ] **LD-031. Base sites.** West yard and east candidate clear of road, resources, entrances, quests.
- [ ] **LD-032. Transitions.** Safe anchors; Demo never references a Full scene.
- [ ] **LD-033. Authoring layers.** Separate geometry, POI, resources, patrols, decor, anchors in the current structure.
- [ ] **LD-035. Generation exclusions.** Roads, entrances, quest points, banks, base and resources stay clear.
- [ ] **LD-036. Seed.** Keep authored geography and generation version; 10 seeds automated plus hand-picked.
- [ ] **LD-037. Blockout map.** Top view with legend, POI, distances, gates; approve before the art pass.
- [ ] **LD-038. Resource groups.** Branches, stones, berries, fibre grouped with a guaranteed minimum.
- [ ] **LD-039. Renewable stock.** Wood, food, seeds before and after the bridge; bad yields never exhaust the story minimum.
- [ ] **LD-040. Home yard.** Workbench, chest and bed spots; work sides reachable in view.
- [ ] **LD-041. Interior.** Hearth, bed, table, ready furniture; check roof and doors.
- [ ] **LD-042. Berry clearing.** LF04: open composition, 2–3 bush groups, short way home.
- [ ] **LD-043. First garden bed.** Growth, harvest, saved stage, full inventory, seed return.
- [ ] **LD-044. Build limits.** Bridge, road, door, anchors, guaranteed resources cannot be blocked; refusal spends nothing.
- [ ] **LD-045. Several shelters.** With D06 the second base uses its own sanctuary.
- [ ] **LD-046. Rest and save.** A campfire does not keep Human; rest, manual save and door safety follow rules.
- [ ] **LD-047. Home loop.** Three days of crafting, cooking, farming; measure fuel chores.
- [ ] **LD-048. Moon garden geometry.** Fence, plants, silver buds, two approaches; mandatory harvest open.
- [ ] **LD-049. Moon garden night.** E02 on the existing schedule, guaranteed window, spirit marks, seeds persist.
- [ ] **LD-050. Moon garden reward.** Human collects and plants for Q02; full inventory keeps items.
- [ ] **LD-051. Moon relic and Verdant.** Real unlock after D04; base Ember completes Q02/Q03.
- [ ] **LD-052. Cellar volume.** Niche or small scene; defer if SceneFlow is risky, without blocking Demo.
- [ ] **LD-053. Cellar door and trace.** Q04/E03 night mark and day key; the cache is not locked behind the door.
- [ ] **LD-054. Cellar reward.** One chest or blueprint agreed with D01.
- [ ] **LD-055. Cellar transition.** If separate scene: entry, exit, dawn, death, reload in both forms.
- [ ] **LD-056. Waymarker composition.** Three strokes and an arch readable from afar, work side free.
- [ ] **LD-057. Waymarker Q03.** Night memory and day repair leave a permanent mark; materials without Q02/Q04.
- [ ] **LD-058. Chapter end.** Show the finished story and free life; no control lock, no Full reveal.
- [ ] **LD-059. East view.** Add a camp only if it helps density; shorten an empty branch.
- [ ] **LD-060. Environment stories.** Optional ready items and notes from Narrative, no new dialogue.
- [ ] **LD-061. Map and journal.** Discovered POI and one objective; cache hidden; road readable with hints off.
- [ ] **LD-062. Fork patrol.** E05 with readable swing, leash, berry bypass, away from the start door.
- [ ] **LD-063. East patrol.** Safe path to garden and waymarker; no POI locked by an enemy.
- [ ] **LD-064. Wandering shadow.** Only if D08 proves the need.
- [ ] **LD-065. Roadside cache.** Conditional E06, small reward and cooldown; reload never regrants.
- [ ] **LD-066. Night omens.** Ordinary, echo and moon nights distinguishable without required sound.
- [ ] **LD-067. Weather readability.** Clear, rain, fog never hide roads, traces, doors.
- [ ] **LD-068. Settings off.** Enemies, weather, random nights, hunger off do not block Q01–Q03 or seeds.

### Demo: art, sound, acceptance

- [ ] **LD-069. Forest frame.** Day, night, house, trace from the real camera; palette and scale per ArtLab.
- [ ] **LD-070. Forest compositions.** Reusable groves, ruins, camps; varied silhouettes, no grid.
- [ ] **LD-071. Road and water.** Distinct road, path, bank, bridge materials; collisions stay separate from shaders.
- [ ] **LD-072. Character visibility.** Trees, walls, roof, occlusion.
- [ ] **LD-073. POI lighting.** Warm house, readable trace, recognizable waymarker at minimum effects, 720p.
- [ ] **LD-074. Sound zones.** Forest, house, water, ruins via AudioService without restarting tracks.
- [ ] **LD-075. Musical accents.** Licensed local cues for transformation, trace, bridge, chapter.
- [ ] **LD-076. Environment localization.** Existing RU/EN/UK keys; new lines only if needed.
- [ ] **LD-077. Visual acceptance.** Day/night frames, clipping, voids, doors; owner agrees.
- [ ] **LD-078. Region state.** Bridge, traces, resources, buildings, plants, doors, containers saved without duplicate POI.
- [ ] **LD-079. Demo boundary.** After Q03 the exit explains the limit, loads nothing Full, allows return, no timer.
- [ ] **LD-080. Demo contents.** Profiles, scenes, Resources hold no Full regions, strings or test scenes.
- [ ] **LD-081. Import contract.** Stable forest IDs, seed, generation version; test save copy.
- [ ] **LD-082. Free life.** 3–10 days after Q03 with base and farm, skipping nights.
- [ ] **LD-083. Map run.** Applicable LD-Q01–08, Q12–14, Q17, Q19–22.
- [ ] **LD-084. Demo playtest.** Story and home styles; time, discoveries, confusion, empty walks.
- [ ] **LD-085. Build and Steam material.** Standalone, real frames and map; publish only by owner decision.

### Full: valley, north, release

- [ ] **LD-086. Valley size.** Approve from Demo; adapt the 360×240 m candidate to real speed.
- [ ] **LD-087. Two-road blockout.** Fork, mill, sheltered road, settlement form a loop after two repairs.
- [ ] **LD-088. Forest–valley transition.** Two-way anchors, shared clock and inventory, old base kept.
- [ ] **LD-089. Caravan fork.** Both roads marked from the near side; E07 needs no two in one night.
- [ ] **LD-090. Q05 long road.** Repair, shelter, return without Q06–Q08.
- [ ] **LD-091. Mill.** Wheel, water, sacks, workspace; part reachable before its gate.
- [ ] **LD-092. Q06 shortcut.** Useful, not mandatory; no double Q05 reward.
- [ ] **LD-093. Routes.** Measure length, time, risk; both meaningful with enemies off.
- [ ] **LD-094. Settlement.** A few facades, one working interior, yard and farm; no villager simulation.
- [ ] **LD-095. Old orchard Q07.** Trees, trace, seed stock; sunleaf renewable and not required up north.
- [ ] **LD-096. Stone seal Q08.** Three marks, day repair, night activation; Stone once, no combat with enemies off.
- [ ] **LD-097. Stone guardian.** Optional encounter with bypass, if AI is ready.
- [ ] **LD-098. Last camp Q09.** Camp, rubble, map, north path; reachable by either road, no Stone or rare crop.
- [ ] **LD-099. Star and fog finds.** Approved events only; one reward, reachable.
- [ ] **LD-100. Underground workshop.** Small optional interior with a safe exit; defer if useless.
- [ ] **LD-101. Valley art and sound.** Golden trees, wheel, fields, roofs, music and water from licensed assets.
- [ ] **LD-102. Valley acceptance.** Q05 both branches, Q09 without optionals, return, saves, forms, farm; LD-Q09–10.
- [ ] **LD-103. Winter scene.** Check Valley_P0, HeatGrid, snow, ice; reuse and keep old saves.
- [ ] **LD-104. North blockout.** Entrance, three posts, separate sanctuary; measure length and visibility.
- [ ] **LD-105. Heat budget.** Speed, drain, blizzard, fatigue, wetness; margin and way back.
- [ ] **LD-106. Entry and return.** Sheltered anchor, view of the post, fuel, way out of dead ends.
- [ ] **LD-107. First post Q10.** Hearth, roof, stock, checkpoint; passable with cold off.
- [ ] **LD-108. Middle post.** Waymarker, shelter, fork, events only when ready; road never locked.
- [ ] **LD-109. Third post.** Waymarker and sanctuary view, separate from Q12.
- [ ] **LD-110. Q11 memory.** Three marks on different nights as a saved set; death, dawn, reload keep it.
- [ ] **LD-111. Q11 repair.** Day repair opens a permanent way; shortcut only if useful.
- [ ] **LD-112. Ice niche.** Optional Ember/Stone find; defer if useless.
- [ ] **LD-113. Northern resources.** Real definitions, minimum outside the optional seal.
- [ ] **LD-114. Blizzard navigation.** Waymarkers visible, forecast or safe window; presets and cold off.
- [ ] **LD-115. Northern enemies.** Never spawn in shelter or mandatory passage.
- [ ] **LD-116. Sanctuary Q12.** Memory, day repair, night activation, dawn; no mandatory boss.
- [ ] **LD-117. Finale staging.** Echoes leave down the road; saved even if the player left; one reward.
- [ ] **LD-118. North acceptance.** Q10–Q12 without Stone or Verdant, blizzard and off, return, saves, measurements.
- [ ] **LD-119. World map pass.** Transitions, roads, POI, markers; no false promises or spoilers.
- [ ] **LD-120. Demo → Full.** Import Q01–Q03 copies with base and farm; source, IDs, positions kept.
- [ ] **LD-121. Geography migration.** Visited regions never reshuffle; unknown IDs not dropped silently.
- [ ] **LD-122. Settings and forms.** Applicable difficulties; story reachable with threats off.
- [ ] **LD-123. Life after finale.** Return to regions and grow bases; freed travellers do not repeat.
- [ ] **LD-124. Region performance.** CPU, GPU, memory, transitions, base, effects.
- [ ] **LD-125. Spatial regression.** Applicable LD-Q01–Q22 with blockers.
- [ ] **LD-126. External Full playtest.** No dev menu; route clarity and wish to return.
- [ ] **LD-127. Final art audit.** Palettes, doors, collisions, traces, localization, sound; no placeholders.
- [ ] **LD-128. Release candidate.** Install, scenes, saves, Demo/Full, dev tools, Steam material; publish only with approval.
- [ ] **LD-129. Region contract.** New region and content IDs without rewriting base quests.
- [ ] **LD-130. Unavailable content.** Fallback, save safety, no mandatory DLC dependency.
- [ ] **LD-131. Extension points.** Roots Below, Sleeping Canopy, Frozen Sea, Land of Fire as candidates only.
- [ ] **LD-132. DLC decision.** After real sales and feedback; pick one plan.

<a id="ui-ux-tasks"></a>

## UI/UX — UI

Details screens S01–S43 and R/D/F. Build UI with its mechanic; use UI Toolkit and existing services; check real UXML/USS
and scenes. No Unity, GUID, stable ID, save path or binding changes for cosmetics; no mocks in place of integration.
DONE needs evidence. Ranges: 049–062 inventory, 063–082 crafting and home, 083–096 journal and map, 097–120 worlds and
settings, 121–132 localization and accessibility, 133–140 Demo, 141–152 Full, 153–158 regression.

### Open P0 and HUD

- [ ] **UI-012 (S13–17).** R06 playtest on form, hearth, trace and return; pick one D00 problem, no mass redesign. BLOCKED: external players.
- [ ] **UI-040 (S13).** Food, damage and danger effects with symbol and text, no constant blinking.

### Inventory, crafting, home, journal

- [ ] **UI-049 (S18).** Categories, filters, selection; filtering moves nothing, selection survives refresh.
- [ ] **UI-050 (S18, S22).** Tooltip and detail from real properties, forms, refusal reasons.
- [ ] **UI-051 (S18).** Drag ghost and drop validation through Inventory; no change before commit; swap, merge, move.
- [ ] **UI-052 (S18, S22).** Cancel drag on Esc, death, form, scene, pointer loss without loss or duplication.
- [ ] **UI-053 (S22).** Split dialog, 1..count-1; cancel changes nothing.
- [ ] **UI-054 (S22).** Use and drop; protected keys never lost; the world gets the spent stack.
- [ ] **UI-055 (S18).** Sorting only with model support; hotbar and equipment keep assignments.
- [ ] **UI-056 (S19).** Equipment screen with real slots and comparison; safe backpack removal.
- [ ] **UI-057 (S20).** Hotbar from real bindings, counts, cooldowns; form change keeps slots.
- [ ] **UI-058 (S21).** Shared container screen over two real inventories.
- [ ] **UI-059 (S21, S22).** Quick transfer and take all if supported; full bag shows the remainder.
- [ ] **UI-060 (S21).** Q01 cache uses shared feedback without replacing the quest grant.
- [ ] **UI-061 (S18–22).** Keyboard alternative for move, split, equip, use, transfer.
- [ ] **UI-062 (S18–22).** End-to-end inventory, equipment, container save/load/death tests.
- [ ] **UI-063 (S23).** Shared recipe screen and station filter; unknown recipes unspoiled.
- [ ] **UI-064 (S23).** Recipe detail from definitions, with disabled reason.
- [ ] **UI-065 (S23).** Craft command, busy state, real result; no partial spend.
- [ ] **UI-066 (S23).** Batch quantity only if supported; service validates the maximum.
- [ ] **UI-067 (S24).** Pot reuses the recipe screen with real effects and time.
- [ ] **UI-068 (S23, S24).** Form change, leaving or station removal ends the operation and closes the UI.
- [ ] **UI-069 (S28).** Hearth fuel, refuel, ignite from the model; several hearths distinct.
- [ ] **UI-070 (S28).** Form, rest, return point from capability; open door does not confuse.
- [ ] **UI-071 (S29).** Seed choice for an empty bed; cancel spends nothing.
- [ ] **UI-072 (S29).** Growth stage and pause reason from the model, no fake countdown.
- [ ] **UI-073 (S29).** Harvest and lunar conditions; full bag keeps the crop.
- [ ] **UI-074 (S30).** Ember/Verdant cards, later Stone; real bonuses, locked hidden.
- [ ] **UI-075 (S30).** Aspect choice at the hearth without resetting HP or cooldowns.
- [ ] **UI-076 (S25).** Building catalog with categories, icons, footprint.
- [ ] **UI-077 (S26).** Preview rotate/confirm/cancel on real bindings, no attack.
- [ ] **UI-078 (S26).** Placement reason by symbol, text and color; invalid spends nothing.
- [ ] **UI-079 (S26).** Form change, death, UI or transition cancel the preview cleanly.
- [ ] **UI-080 (S27).** Door, furniture, building actions only when available.
- [ ] **UI-081 (S27).** Dismantle confirmation with real consequences for container, roof, hearth, passage.
- [ ] **UI-082 (S23–30).** End-to-end home loop and UX-T20–23.
- [ ] **UI-083 (S31).** Move night/dawn transitions out of QuestPresenter into gameplay; Q01 tests pass.
- [ ] **UI-084 (S31).** Active and completed quests by stable ID and stage, no spoilers.
- [ ] **UI-085 (S31).** Track one objective without changing QuestLog.
- [ ] **UI-086 (S31).** Missed-night hint; the quest does not fail.
- [ ] **UI-087 (S32).** Read notes and long texts by keyboard; rereading grants nothing.
- [ ] **UI-088 (S32).** Narrative 0.6.1 key mapping for Q01–Q04 without duplicate strings.
- [ ] **UI-089 (S33).** Forest map from authored geography (LD 0.6.3).
- [ ] **UI-090 (S33).** World XZ → map rect and player position without aspect distortion.
- [ ] **UI-091 (S33).** Discovery, home, road, bridge states; cache hidden until remembered.
- [ ] **UI-092 (S33).** Pan, zoom, reset, legend, POI list with keyboard access, no fast travel.
- [ ] **UI-093 (S33).** User and tracked markers when ready, saved per region.
- [ ] **UI-094 (S34).** Almanac of discovered plants, creatures, relics, places.
- [ ] **UI-095 (S35).** Calendar and forecast from clock and night-event state.
- [ ] **UI-096 (S31–35).** Journal, map, navigation, localization; UX-T15/26/34, Q01–Q04, hints off.

### Worlds, settings, localization, accessibility

- [ ] **UI-097 (S02).** Main menu with real background: Continue/Worlds/New/Settings/Credits/Quit, legacy dev-only, version shown.
- [ ] **UI-098 (S03).** World list and metadata with stable IDs and empty/loading/ready/error states.
- [ ] **UI-099 (S03).** Select and load a compatible world; no duplicate on double click.
- [ ] **UI-100 (S03, S17).** Missing, corrupt, newer-schema recovery; source kept, Retry/Back clear.
- [ ] **UI-101 (S03, S42).** Safe world deletion with name confirmation and visible errors.
- [ ] **UI-102 (S04).** World creation: name, seed, preset, validation, one operation, draft kept on error.
- [ ] **UI-103 (S05).** WorldRules schema and capability filter; Full/Later hidden.
- [ ] **UI-104 (S05).** Survival settings from the model.
- [ ] **UI-105 (S05).** World and weather settings; seed read-only after creation.
- [ ] **UI-106 (S05).** Combat and farming settings.
- [ ] **UI-107 (S05).** Save and assistance settings for supported keys only.
- [ ] **UI-108 (S05).** Custom draft, preset diff, apply, cancel, reset.
- [ ] **UI-109 (S05, S13).** Changing rules updates HUD without heals or repeated dawn.
- [ ] **UI-110 (S06).** One SettingsPage from menu and pause; dirty draft apply/discard; app vs world settings.
- [ ] **UI-111 (S07).** Display, quality, FPS, VSync; FPS disabled with VSync.
- [ ] **UI-112 (S07, S42).** Screen mode confirmation with timeout rollback.
- [ ] **UI-113 (S08).** Master/Music/Ambient/SFX with live preview and cancel.
- [ ] **UI-114 (S09).** Rebind with capture, cancel, conflict, swap, reset; persists (check against master 035).
- [ ] **UI-115 (S10).** Language and accessibility: scale, contrast, motion, flashes, captions, reading time.
- [ ] **UI-116 (S16).** Pause shell and nested back; no buffered attack.
- [ ] **UI-117 (S17).** Manual save and save-and-exit; refusal reason, stay paused on error.
- [ ] **UI-118 (S17).** Load status and UI reset after restore.
- [ ] **UI-119 (S12).** Loading screen with real or indeterminate progress.
- [ ] **UI-120 (S01, S11, S42).** Boot failure, credits, errors and confirm with fallback and licenses.
- [ ] **UI-121.** Map Narrative keys to the EmberText catalog without duplicates.
- [ ] **UI-122.** Named tokens vs `string.Format`; validate placeholders in RU/EN/UK.
- [ ] **UI-123.** Validator for missing keys and glyphs; fallback is not a translation.
- [ ] **UI-124.** Open windows update on language change without restart or focus loss.
- [ ] **UI-125.** Long strings, numbers, units, names, escaping; +30–50% pseudo-locale.
- [ ] **UI-126.** 720p to 4K, 16:10 and 21:9, scale 80–150%.
- [ ] **UI-127.** Contrast without sound or color; reduced motion.
- [ ] **UI-128.** Keyboard only across all mandatory screens.
- [ ] **UI-129.** Gamepad navigation if accepted, else DEFERRED.
- [ ] **UI-130.** Visual audit of glyphs, hover, focus, disabled, empty states.
- [ ] **UI-131.** UI profiling over repeated open/close; no callback or tree build-up.
- [ ] **UI-132.** External Demo UX playtest and blocking fixes.

### Demo, Full, regression

- [ ] **UI-133 (S02, S04, S05).** EditionConfig in menus and catalogs.
- [ ] **UI-134 (S33, S34).** Demo physically holds no Full spoilers.
- [ ] **UI-135 (S38).** Demo end after Q03 with "stay in the forest", no timer.
- [ ] **UI-136 (S38).** Region boundary explanation, not repeated fullscreen.
- [ ] **UI-137 (S02, S38).** Store action with verified URL/App ID, explicit press, fallback.
- [ ] **UI-138 (S03, S17).** Separate Demo saves; Valley and Full not overwritten.
- [ ] **UI-139 (S43).** Dev menu, UI Lab, test data excluded from release.
- [ ] **UI-140.** Clean system and Steam branch; UX-T01–30, logs, owner blockers.
- [ ] **UI-141 (S05, S13).** Hard/Merciless and northern needs, implemented keys only.
- [ ] **UI-142 (S18, S19, S24).** Full food, equipment, stations without screen copies.
- [ ] **UI-143 (S29, S30).** Full crops and Stone from definitions.
- [ ] **UI-144 (S31–35).** Valley and north maps, Q05–Q12, journal, almanac.
- [ ] **UI-145 (S35, S36).** Full weather, blizzard, night, threat warnings.
- [ ] **UI-146 (S37).** Full death and return per WorldRules.
- [ ] **UI-147 (S39).** Q12 finale and credits, not replayed on load.
- [ ] **UI-148 (S40).** Find compatible Demo worlds and preview import.
- [ ] **UI-149 (S40).** Import with errors handled; Demo source unchanged (UX-T31).
- [ ] **UI-150 (S17).** Real Steam Cloud conflicts, no custom cloud.
- [ ] **UI-151 (S41).** Missing content and incompatibility; save kept.
- [ ] **UI-152.** Shared components with the Full catalog, no HUD copies.
- [ ] **UI-153.** Map S01–43 to implementation and edition; hide or BLOCK unready.
- [ ] **UI-154.** UX-T01–36 and automated tests with status, log, frame, build.
- [ ] **UI-155.** Errors, double clicks, scene changes, async cancellation.
- [ ] **UI-156.** All languages and scales in the release candidate.
- [ ] **UI-157.** Standalone, Steam, offline, saves, Demo→Full.
- [ ] **UI-158.** Final UI/UX report with frames, measurements, blockers.
