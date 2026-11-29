# Logic Puzzles

**A living collection of puzzles that teaches players to see structure.**

Logic Puzzles is an Experience family in the Experiences Observatory. It begins with a nine-symbol Sudoku and grows into story-driven logic-grid mysteries, deduction games, and other constraint-based experiences.

This folder is the authored, host-independent home for the family. Browser, AnyApp, and future VR manifestations must consume the same puzzle semantics. The host presents the experience; it does not own the rules.

## Visitor journey

1. Discover **Logic Puzzles** in the Experiences Observatory.
2. Choose a puzzle family: Sudoku, Logic-Grid Mysteries, or a future puzzle type.
3. Enter Sudoku and choose a game.
4. Choose a seasonal skin, or accept **Nearest Upcoming Holiday**.
5. Play. The active skin changes the nine semantic symbols and atmosphere, never the underlying Sudoku rules.

The seasonal choice is pinned to the new game/session. Crossing a holiday boundary does not silently reskin an active puzzle.

## Sudoku: nine living symbols

The first puzzle is ordinary 9×9 Sudoku expressed through nine semantic symbols rather than digits. Every row, column, and 3×3 region contains each symbol exactly once.

Initial Christmas symbol pack:

| Identity | Symbol |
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

A skin is a mapping from the nine stable symbol identities to artwork, labels, and optional sound/motion assets. It must not alter puzzle data, candidate legality, solving, or validation. Keep symbols distinguishable by shape and accessible text, not colour alone.

## Group animation: teach the eye

The signature motion is semantic and synchronized:

- Build nine processing groups, one per symbol identity.
- Each group contains every currently visible cell instance of that identity.
- Cycle through the nine groups deterministically.
- When a group becomes active, issue one update to that group's established FSM_API-backed processing path. Every member responds together.
- Target 1.5 seconds per group by default (configurable within a readable 1–2 second range), then transition to the next group.
- Animate emphasis—such as a gentle lift, glow, pulse, or outline—not the puzzle value itself.
- Never reveal the solution or mutate candidates, values, score, or puzzle validity.
- Allow pause/resume and manual next/previous. Respect reduced-motion preferences; reduced motion may replace movement with a static outline/contrast cue.
- Stop or suspend the cycle when the player is actively editing if the animation would obscure input.

The same group-update mechanism should later support rows, columns, regions, clue categories, relationships, and other meaningful equivalence classes. It is not a second scheduler: use the repository's existing update/execution contracts. Group membership and semantic identity are authoritative; renderers interpolate the visual effect.

## Seasonal skins

The seasonal catalogue is data, not separate puzzle implementations. Include evergreen/classic and holiday packs across the year: New Year, Valentine's Day, St Patrick's Day, spring/Easter where appropriate, summer, Halloween, Thanksgiving, and Christmas/winter.

The default recommendation is the nearest upcoming holiday in the configured calendar and locale. Display its name and date, and let the player override it. If no configured holiday is suitable, recommend evergreen. Keep the catalogue and date-selection policy independently testable.

See [seasonal-skins.json](seasonal-skins.json) for the initial catalogue contract. Artwork is intentionally not claimed complete by the catalogue entries.

## Logic-grid mysteries and StoryBuilder

Experiences owns the puzzle: dimensions, entities, constraint model, solver, uniqueness check, player elimination state, validation, and playable manifestation.

[StoryBuilder](https://github.com/TrentBest/StoryBuilder) owns the story: characters, places, objects, events, relationships, chronology, provenance, and clue language. The integration is a versioned data handoff from StoryBuilder-authored facts and clues into an Experiences-owned logic-grid puzzle definition. Experiences must not copy StoryBuilder's story engine or take a runtime dependency on StoryBuilder.

A mystery may be authored either by designing a puzzle and wrapping a story around it, or by authoring a story and deriving a puzzle from its established facts. Ordinary published mysteries require a consistent, uniquely solvable clue set.

## Experiences as a learning space

Every puzzle should expose four paths, at the appropriate depth:

- **Play** — enter the complete ready-to-use experience.
- **Compose** — inspect and reuse existing capabilities as larger, non-atomic MicroBundles.
- **Build** — study the source and implement custom C# capabilities against the actual contracts.
- **Understand** — read the theory, diagrams, tests, benchmarks, limitations, and maturity/evidence.

These are learning paths, not four separate registries or tiers of user worth. Make the working implementation the example; label plans and previews honestly.

## Implementation status

This authored home and initial catalogue define the direction. They are not evidence of a completed playable Sudoku, working animation loop, StoryBuilder integration, or deployed Observatory route. Track implementation and exact-SHA CI evidence in [Experiences issue #71](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/71).

## Domain boundaries

- Sudoku and logic-grid rules/solvers: Experiences.
- Story facts, chronology, clue authorship, provenance: StoryBuilder.
- Experience identity, manifests, MicroBundle composition requirements: Experiences.
- Composition/dependency closure: FSM_COS.
- State-machine/update semantics: FSM_API and the established execution path.
- Rendering and input adapters: host/GUI/Renderer contracts.
- Browser/AnyApp/VR lifecycle: the respective host.

Do not hard-code puzzle rules or story semantics into the Observatory page.
