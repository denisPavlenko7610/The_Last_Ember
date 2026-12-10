# The Forgotten Roads — World & Gameplay Content Pack 0.6.2

A supplement to GDD 0.6 and Narrative 0.6.1. Not a new concept and not an implementation report. The goal is to turn the existing systems into engaging content and make the next stage after R06 predictable.

## How to use
Place in `Docs/Content/`. The main GDD is kept. The source of quest texts is `Docs/Narrative/05_LOCALIZATION_CATALOG.json`. The IDs of places, events and parameters below are candidates for mapping to the real definitions, not a requirement to change existing IDs. In a conflict, the GDD and approved changes take priority; record the discrepancy, do not change rules on your own. All concrete places, numbers, routes and reward variants below are design proposals.

- `01_WORLD_LAYOUT.md` — layout of the first area, the forest expansion, design of the two later regions, environment compositions.
- `02_ENCOUNTERS_AND_EVENTS.md` — night situations, detection, risk, rewards and AI variants.
- `03_ECONOMY_AND_PROGRESSION.md` — a testable economy, interconnections, activities for 30 days and anti-grind.
- [Tasks.md — Content queue](../Tasks.md#content-tasks) — content tasks tied to the existing R/D/F and their verification criteria.
- `05_CONTENT_CANDIDATES.json` — a compact catalog of proposed POIs and situations, not a runtime database.

## Priority
1. R01–R06 remain the only current route. For R04 only the P0 map and Q01 are allowed. Do not add new items/AI/weather to the first run for the sake of this package.
2. After R06, choose D00 and the follow-on queue in [Tasks.md](../Tasks.md#after-p0). Do not implement the whole catalog at once. First one finished evening and morning, then one additional activity at home.
3. Demo: Q01–Q03, Q04 a candidate. Full: Q05–Q12. Additional encounters and caches are not new mandatory quests. No artificial time limit in the demo.
4. Existing assets from GDD §21. No need to download or buy new ones. Check the real meshes/licenses, use KayKit as the reference. Do not use NOT VERIFIED assets in a shipped build without confirmation.

## Do not
New need meters, a second world, mandatory stealth, a global population simulator, separate biomes only for events, daily quests, separate currencies, new DLCs now. Do not build a generator for all content types until there is a recurring need. Do not consider the sizes/economy measured in Unity. Story lines stay in Narrative; do not duplicate the catalog.

Basis: GDD 0.6 §§3–10, 16–17, 19–24; Narrative 0.6.1 Quest Bible Q01–Q12. The current repository was not inspected; check the status of R tasks against the actual logs.
