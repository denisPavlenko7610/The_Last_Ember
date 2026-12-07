# Codex — integrating the story and texts of The Forgotten Roads

## Assignment for the current stage

Study GDD 0.6 and Docs/Narrative/00_README.md, 01–06. Do not start a separate story infrastructure. An audit of the actual state and the existing localization is mandatory. Keep R01–R06, the working scenes, stable IDs, UI Toolkit, VContainer, PlayerRoot, saves and The Long Night code. The source of mechanics is the GDD; the source of new wording is the catalog. Do not import the outdated Last Ember canon. Do not create a dialogue framework, a quest graph, a universal scripting language, voice-over, a new save system or a separate story project.

### N00 — localization reconciliation (within the nearest R task)

1. Find the actual localization tables, notification mechanisms and journal/objective UI. Check the current status of R01–R06. If a system already works, use it. Do not claim components exist just because they are named in the documentation.
2. Map the eight `story.*` keys of GDD §2.3, the existing functional strings and the new keys. Build an old/new → actual ID mapping; do not change existing IDs silently.
3. Read the catalog as UTF-8; check keys, languages, argument sets, stages, contexts. Import only the P0 strings actually used by the current task. For the first checks a small table or the existing method is acceptable; do not write a generator/automatic importer until there is a recurring need.
4. Do not put the whole JSON with `context` and Full spoilers into a public build. `Docs` is source documentation, not runtime. Do not use Resources as a universal catalog.
5. Record what was done, which strings already exist and which are not yet connected. Continue the current approved R task; do not rewrite the queue.

### N01 — R02/R03: form and clear hints

Connect only `story.awake`, `story.first_shift`, `ui.warn.dusk`, `ui.warn.unprotected`, `ui.warn.hearth_out`, `ui.info.sanctuary`, `ui.info.spirit`, the Human/Spirit hints and refusal reasons as the mechanics become ready. Choose one atmospheric line for the first transformation; do not stack them all at once. An extinguished fire and leaving the shelter are one authoritative grace-period state; on cancel, hide the outdated warning. An open door affects enemies, not the formal fixing of the shell per the GDD. Do not change rules for the sake of text.

Acceptance: the player distinguishes day/night/shape, understands how to stay human and how to take the spirit form; a forbidden action reports a concrete reason; changing language does not reset the form, items or quests. Do not show `ui.form.verdant`/Stone as available before they are unlocked.

### N02 — R04: Q01 fully from the track to the bridge

Implement only Q01 from 02_QUEST_BIBLE.md. Use the simple states available/remembered/part_obtained/restored and the actual IDs. A stable track exists after the ghost leaves and repeats if the night is missed. The mark persists at dawn. The functional goal points to the place even without reading lore. The slab hint before the track, obtaining the part and the repair are shown according to the actual state. The bridge becomes passable only after a successful repair. Do not show a demo-end screen after the P0 test bridge. Do not implement Q02–Q12 now.

Acceptance: the full loop, a missed night, an interaction attempt in the wrong form, a repeat cache, insufficient materials, a full inventory. No attempt gives an extra reward. The text does not reveal the cache in advance. If the human is in a valid zone at night and can interact, the form rules, not a forced wait for day, determine the result.

### N03 — R05/R06: saving and playtest

Save unique facts/first-time flags, discovered memory, current tasks, rewards — not ready localized strings or the toast queue. Do not replay the story on load. Use a separate Roads slot per the GDD; do not change the winter slot. When restoring state, rebuild the UI from current data. No repeat grant or bridge opening by replaying the presentation.

In the playtest, ask without explanations: why the night form is needed, where the track is, what to do in the morning, why the house matters, what the player wants to do after the bridge. Record the answers, how many players found and used the track without reading lore, how many wanted the next night, how many skipped the captions. Do not turn a small sample into sales statistics. Do not add 30 notes to fix an unclear goal — first a landmark, composition and short text.

### N04 — only after R06, tasks D01–D04

Connect home observations, farm strings, Q02 and item descriptions together with the corresponding gameplay. The moon bloom does not vanish by morning, there are guaranteed windows; Verdant strings only after D04. Q03 and Q04 — in D08 after the scope is approved. Place a few everyday finds from chapter I using ready objects, without adding separate UI for one note. Make one simple journal page/an existing tab; recheck night events and repeatability.

### N05 — D08–D11: demo and editing

Connect the selected Demo keys, check the actual chapter-end state, a CTA only with a valid link and an available Steam context. The player can stay in the forest. Exclude Full and DLC spoilers, localization of unavailable mechanics and test entries from the demo; check the build contents. Verify the UI in three languages and accessibility. Do not treat the translations as release-proofread. Check links to the journal, as well as chapters/signposts that actually exist.

### N06 — F01/F02/F04: the full story

Q05–Q12, regional finds, mini-stories, three posts and the final scene. Do not create an unreachable mandatory chain with enemies or random weather disabled. Forbid revealing the identity spoiler before Q12 remembered. After the finale the main story is complete, the hero is still a spirit at night, repeatable events work; the specific freed figures no longer repeat their old route. Do not write DLC until L00 is approved.

## Tests / acceptance criteria

| ID | Scenario | Expectation |
|---|---|---|
| NT01 | Switching RU/EN/UK on an active goal | Correct text and arguments, the state does not change |
| NT02 | Re-running/re-importing the catalog | No duplicate keys and no loss of manual edits |
| NT03 | A night is skipped | The Q01 track is guaranteed in the next cycle, the goal is available |
| NT04 | Dawn before the track / after remembered | The correct goal, the mark is not lost |
| NT05 | Human tries to read the track, Spirit to repair the bridge | A clear refusal reason; no state mutations |
| NT06 | Full inventory when receiving the part | The unique item is kept, no false success |
| NT07 | Save at every Q01 stage | After reload no repeat toasts, rewards or duplicated items |
| NT08 | Hearth dying, going back in, form change | The outdated warning is cancelled, no spam |
| NT09 | Danger during a story line | Danger takes priority, control is not blocked |
| NT10 | Sound off, atmospheric captions off | The main goal is clear and completable visually |
| NT11 | 720p/1080p, large UI, RU/EN/UK | Text not truncated, fallback and tokens correct |
| NT12 | RandomNightEvents Off + Q02 | The moon garden is available, the harvest remains after dawn |
| NT13 | Enemies Off + Q08 | The challenge allows a non-combat activation |
| NT14 | Demo build | No Q05–Q12 and no Full spoilers; the CTA matches the product |
| NT15 | Finale while the player is elsewhere | Completion is saved, the entry/scene replay is available without a reward |
| NT16 | After the finale | Both forms, the house, the farm and ordinary nights work |

Do not run tests of missing systems as fake PASS. Mark results PASS/FAIL/BLOCKED/NOT TESTED/DEFERRED. For each stage: actual files, commands, log, screenshot/video from Unity, scenario, remarks, next step; update the existing GDD §19 status or the related status file. Keep the original relative GDD links. Manual language proofreading, actual UI fit and the art review remain separate criteria and are not replaced by a successful compilation.
