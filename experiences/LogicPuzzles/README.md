# Logic Puzzles

**A living collection of puzzles that teaches players to see structure.**

Logic Puzzles is an Experience family in the Experiences Observatory. Its first browser manifestation is **Holiday Sudoku**: a playable 9×9 board using nine stable semantic symbol identities, seasonal symbol packs, and synchronized group emphasis.

## Try it

Open the [Holiday Sudoku experience](../../docs/site/sudoku/index.html) from the repository, or use **Check it out** on the Logic Puzzles card in the Observatory.

The Holiday Sudoku page has its own silent exhibit overture: the nine winter symbol identities assemble into a 3×3 constellation before the player enters the board. Enter, Skip, Escape, and Replay are available; visitors who prefer reduced motion go directly to the puzzle. This is a game-specific introduction beneath the repository-wide Observatory arrival, not a competing root scene.

The prototype includes:
- A year-independent seasonal calendar: recurring labels show month and day only, never a year.
- The eight commonly used Wheel of the Year observances—Samhain, Yule, Imbolc, Ostara, Beltane, Litha, Lughnasadh, and Mabon—as selectable Pagan themes with distinct symbol palettes.
- Equinox and solstice dates calculated with an astronomical approximation; Pagan traditions differ in how and when they observe these dates.
- Randomized Sudoku variants generated from a known-unique template using row/column band and symbol permutations; givens remain immutable.
- Nine symbol identities mapped to seasonal emoji artwork, with the same winter identity set driving the exhibit overture.
- The nearest upcoming holiday is the default skin, with evergreen and the other seasonal packs available as manual overrides. The next local-calendar date is displayed for each holiday skin without displaying a year. The selected skin remains active for the current game.
- A tested calendar module at `docs/site/sudoku/seasonal-calendar.mjs`; its Node tests cover upcoming-date rollover, local-calendar selection, Thanksgiving, Evergreen, and unknown skin identities.
- Cell selection, symbol entry by mouse or keyboard, clearing, conflict detection, completion validation, and reset.
- A deterministic cycle through the nine symbol identities. Every cell containing the active symbol receives a synchronized breathing border for 1.5 seconds.
- Pause, manual next-group, visibility suspension, and reduced-motion behavior.

The browser is the first playable manifestation. Its reasoning panel links directly to the current C# deduction implementation and its tests on the development branch; the page explicitly says that the browser is not yet connected to that engine. A renderer-independent C# domain now lives in [src/LogicPuzzles](../../src/LogicPuzzles/README.md), with a deterministic variant generator, bounded solution counter, player-entry rules, live row/column/region candidate calculation, player-owned pencil marks, conflict detection, and a pure semantic-group frame projector. The core C# domain remains independent of runtime packages. An optional adapter now drives its semantic-group frame contract through FSM_API's integer-backed nine-state cycle; the host supplies measured elapsed time and owns processing-group ticks, while the adapter creates no timer or scheduler. FSM_Execution remains outside this per-frame state-machine path because it owns higher-level workflows, not FSM primitives. The browser cycle still uses its local presentation driver and is not yet connected to the C# adapter. The projects are not yet MicroBundles.

The C# domain now distinguishes three concepts:
- **Legal candidates** are recomputed from the current board's row, column, and region; filled cells have none.
- **Pencil marks** are player-authored annotations stored independently by `SudokuPencilMarks`. They are distinct per cell and are not automatically removed when the board changes; the session/host owns their lifecycle.
- **Solver deductions** now have an initial C# capability: `SudokuDeductionEngine.FindNextDeduction` returns the next naked single, or (if none exists) the first hidden single in deterministic row/column/box and symbol order. Results include the technique, target cell, symbol, pre-placement candidate set, and supporting unit for hidden singles. The engine is non-mutating; `null` means no supported single was found, not that the puzzle is unsolvable. It is not yet a complete solver. A separate `SudokuDeductionSession` now previews without mutation, applies exactly one supported deduction only when explicitly requested, and records the explanation with immutable before/after board snapshots; reset restores the givens and clears that history. Tests exercise naked-single application, no-op behavior when no supported single exists, and reset.
- **Applied solver-step history** is now recorded by the C# deduction session. Player-facing hint policy remains unimplemented and must be derived from explainable solver steps, not conflated with player notes or legal-candidate calculation.

Persistent notes are currently a C# domain capability only; the browser has not yet been wired to this model. Player-facing hint policy, difficulty metadata, and broader multi-step solving techniques remain future work.

## Sudoku: nine living symbols

Every row, column, and 3×3 region contains each symbol exactly once. A skin maps stable identities to artwork; it does not alter puzzle values, candidate legality, solving, or validation.

| Identity | winter symbol |
|---|---|
| gingerbread | Gingerbread person |
| snowman | Snowman |
| evergreen | Christmas tree |
| candy-cane | Candy cane |
| present | Wrapped present |
| mistletoe | Mistletoe |
| santa | Santa |
| reindeer | Reindeer |
| snowflake | Snowflake |

Symbols remain distinguishable by shape and accessible text, not colour alone.

## Group animation: teach the eye

The first motion implementation uses the simplest useful cue: **the borders of every cell containing the active symbol breathe together**.

- There are nine semantic groups, one per stable symbol identity.
- Group membership is derived from the current visible cell values.
- The cycle is deterministic; one group is emphasized for 1.5 seconds before advancing.
- The effect is emphasis only. It does not reveal the solution or mutate values, candidates, score, or puzzle validity.
- The player can pause the cycle or advance manually.
- Reduced-motion settings replace the breathing animation with a static outline cue.

This is deliberately a first gesture primitive, not the full gesture system. A future gesture model should describe a sequence of poses, the transition between poses, timing, and interpolation separately. The discrete pose/transition model should be deterministic and testable; the renderer should only visualize it.

The same semantic grouping mechanism can later support rows, columns, regions, clue categories, relationships, and other meaningful equivalence classes. Do not create a competing scheduler: use the repository's established update/execution contracts when the C# integration is added.

## Seasonal skins

The catalogue is data, not separate puzzle implementations. Include evergreen/classic and holiday packs across the year: New Year, Valentine's Day, St Patrick's Day, spring/Easter where appropriate, summer, Halloween, Thanksgiving, Christmas/winter, and the Wheel of the Year.

The default recommendation is the nearest upcoming holiday using the browser's local calendar. The selector displays the next occurrence date for each holiday skin; Evergreen is explicitly year-round. Players can override the recommendation. The selected skin is pinned to the active game; changing the calendar later does not silently reskin it. The calendar calculations are presentation policy isolated from Sudoku rules and covered by `seasonal-calendar.test.mjs`.

## Logic-grid mysteries and StoryBuilder

Experiences owns puzzle dimensions, entities, constraints, solver, uniqueness check, player elimination state, validation, and playable manifestation.

StoryBuilder owns characters, places, objects, events, relationships, chronology, provenance, and clue language. The integration is a versioned data handoff from StoryBuilder-authored facts and clues into an Experiences-owned logic-grid puzzle definition. Experiences must not copy StoryBuilder's story engine or take a runtime dependency on StoryBuilder.

Coordination contract: [StoryBuilder issue #16](https://github.com/TrentBest/StoryBuilder/issues/16).

## Experiences as a learning space

Every puzzle should expose four paths at the appropriate depth:

- **Play** — enter the complete ready-to-use experience.
- **Compose** — inspect and reuse existing capabilities as larger, non-atomic MicroBundles.
- **Build** — study the source and implement custom C# capabilities against the actual contracts.
- **Understand** — read the theory, diagrams, tests, benchmarks, limitations, and maturity/evidence.

## Domain boundaries

- Sudoku and logic-grid rules/solvers: Experiences.
- Story facts, chronology, clue authorship, provenance: StoryBuilder.
- Experience identity, manifests, MicroBundle composition requirements: Experiences.
- Composition/dependency closure: FSM_COS.
- State-machine/update semantics: FSM_API and the established execution path.
- Rendering and input adapters: host/GUI/Renderer contracts.
- Browser/AnyApp/VR lifecycle: the respective host.

Do not hard-code puzzle rules or story semantics into the Observatory page.

## WebPage host integration

The Experiences Observatory is also consumed by the WebPage Workshop host. During a WebPage Pages build, WebPage checks out this repository's `development` branch and stages the complete `docs/site` tree under:

```text
TheSingularityWorkshop/wwwroot/experiences/observatory/
```

The WebPage-hosted Sudoku route is `/experiences/observatory/sudoku/`. Visitors can enter it from the Workshop navigation, the manifest-backed Singularity Laboratory gallery, or the Ecosystem launchpad. The Observatory home and its other relative destinations are staged alongside Sudoku.

This is a **build-time static-site integration**, not a runtime package dependency and not a browser-to-C# execution bridge. WebPage records the exact Experiences source SHA in its Pages `build.json` and adds a source-revision link to the hosted Sudoku footer. The WebPage staging step also applies the shared Workshop Jazz Hands mark and a return link to the Workshop root.

The Experiences repository remains the owner of the puzzle rules, C# domain, FSM_API adapter, and browser source. WebPage owns only the host artifact, navigation, and visitor handoff. The separate Experiences Pages deployment is not required for the WebPage-hosted route; WebPage publication still requires its own explicit authorization.

See the WebPage [Holiday Sudoku host integration contract](https://github.com/TrentBest/WebPage/blob/development/docs/WEBPAGE_HOLIDAY_SUDOKU_SHOWCASE.md) for the consumer-side build and verification details.
