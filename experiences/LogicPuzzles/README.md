# Logic Puzzles

**A living collection of puzzles that teaches players to see structure.**

Logic Puzzles is an Experience family in the Experiences Observatory. Its first browser manifestation is **Holiday Sudoku**, a themed 9×9 player hosted by WebPage and backed by the Experiences C# domain. Nine stable semantic symbol identities can be mapped to seasonal symbol packs or number systems. Standard decimal, Roman, Arabic-Indic, Devanagari, Thai, Chinese, Japanese formal, Hebrew, and Greek numeral sets are now canonical display alphabets; synchronized semantic-group emphasis is defined and tested in the optional FSM_API adapter but is not yet connected to the live player.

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

The current playable browser manifestation is hosted by WebPage at the [domain-backed Holiday Sudoku player](https://trentbest.github.io/WebPage/experiences/observatory/sudoku/play/). Its thin host service consumes this C# domain directly: it projects immutable board snapshots, asks the domain for legal candidates and conflicts, applies entry/erase/reset/new-seed operations, and keeps player-authored pencil marks in `SudokuPencilMarks`. It does not calculate Sudoku constraints or maintain a second board. The companion [Sudoku Domain Lab](https://trentbest.github.io/WebPage/experiences/observatory/sudoku/domain/) previews explainable deductions and applies one supported step only when requested. The Experiences-owned [Sudoku entry page](../../docs/site/sudoku/index.html) is a small handoff to the WebPage player; it is not a second browser game.

The core C# domain remains independent of runtime packages. The optional FSM_API adapter drives the semantic-group frame contract through an integer-backed nine-state cycle; the host supplies measured elapsed time and owns processing-group ticks, while the adapter creates no timer or scheduler. FSM_Execution remains outside this per-frame state-machine path because it owns higher-level workflows, not FSM primitives. The adapter is covered by its own integration tests but is not yet consumed by the WebPage player or Domain Lab. The C# projects are not yet MicroBundles.

The C# domain now distinguishes three concepts:
- **Legal candidates** are recomputed from the current board's row, column, and region; filled cells have none.
- **Pencil marks** are player-authored annotations stored independently by `SudokuPencilMarks`. They are distinct per cell and are not automatically removed when the board changes; the session/host owns their lifecycle.
- **Solver deductions** now have an initial C# capability: `SudokuDeductionEngine.FindNextDeduction` returns the next naked single, or (if none exists) the first hidden single in deterministic row/column/box and symbol order. Results include the technique, target cell, symbol, pre-placement candidate set, and supporting unit for hidden singles. The engine is non-mutating; `null` means no supported single was found, not that the puzzle is unsolvable. It is not yet a complete solver. A separate `SudokuDeductionSession` now previews without mutation, applies exactly one supported deduction only when explicitly requested, and records the explanation with immutable before/after board snapshots; reset restores the givens and clears that history. Tests exercise naked-single application, no-op behavior when no supported single exists, and reset.
- **Applied solver-step history** is now recorded by the C# deduction session. Player-facing hint policy remains unimplemented and must be derived from explainable solver steps, not conflated with player notes or legal-candidate calculation.

Player pencil marks are integrated into the WebPage player through the host service and remain separate from derived legal candidates. The WebPage player does not yet consume the optional FSM_API semantic-group adapter. Player-facing hint policy, difficulty metadata, and broader multi-step solving techniques remain future work.

## Sudoku: nine living symbols

Every row, column, and 3×3 region contains each symbol exactly once. A skin maps stable identities to artwork; it does not alter puzzle values, candidate legality, solving, or validation. The `Number systems` category includes decimal (`1–9`), Roman (`I–IX`), Arabic-Indic, Devanagari, Thai, Chinese, Japanese formal (daiji), Hebrew numeral letters, and Greek numerals. These are display alphabets only: the numeric domain identities remain integers 1 through 9 regardless of the selected alphabet. Interface language is a separate embedded `sudoku-locales.json` catalogue with English, Spanish, French, Japanese, and Simplified Chinese. Locale changes translate controls and accessibility labels without changing puzzle values or the selected numeral alphabet.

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

The domain and optional FSM_API adapter now define and test a synchronized semantic-group cycle:

- There are nine semantic groups, one per stable symbol identity.
- Group membership is derived from the latest immutable board snapshot.
- The default frame duration is 1.5 seconds; each frame identifies one symbol and all matching cells.
- The pure domain projection does not animate, schedule, or mutate puzzle state.
- The FSM_API adapter maps the cycle to nine integer-backed states. The host supplies elapsed time and ticks the established processing group; the adapter creates no timer.
- The adapter is tested against the real FSM_API runtime, including group ticks, frame membership, duration, sequence wrap, ID collision rejection, and scoped cleanup.

**Integration status:** the WebPage player and Domain Lab do not yet consume this adapter, so synchronized group emphasis is a tested domain/runtime contract, not a claim about the current live player. Renderer interpolation, pause/resume, visibility suspension, and reduced-motion presentation remain host/presentation work. Do not add a competing scheduler.

This is deliberately not the complete pose-to-pose gesture system. Future gesture work can define named poses and legal transitions as discrete states, with timing and interpolation kept separate.

The same semantic grouping mechanism can later support rows, columns, regions, clue categories, relationships, and other meaningful equivalence classes.
## Seasonal skins

The theme catalogue is data, not separate puzzle implementations. It includes seasonal and evergreen symbol packs, with the Wheel of the Year represented alongside other holiday and interest categories. A skin maps stable symbol identities to artwork; it never changes puzzle values, candidate legality, or validation.

The Experiences static-site calendar module at `docs/site/sudoku/seasonal-calendar.mjs` has tests for upcoming-date rollover, local-calendar selection, Thanksgiving, Evergreen, and unknown skin identities. The current WebPage player exposes theme-category and theme selectors, but its initial selection currently follows catalogue order rather than applying the nearest-upcoming-holiday recommendation. Connecting the tested calendar recommendation to the domain-backed player, displaying the selected occurrence date, and pinning the chosen skin for the active game remain follow-up work. Calendar policy belongs to the host/presentation boundary, not the Sudoku constraint engine.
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
