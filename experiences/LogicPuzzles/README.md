# Logic Puzzles

**A playable puzzle wing of the Experiences Observatory.** Holiday Sudoku is the first visitor encounter; the family grows toward story-driven logic-grid mysteries and other constraint-based Experiences.

## Enter and play

- **Observatory:** [Experiences home](../../docs/site/index.html)
- **Holiday Sudoku:** [Play the 9×9 symbol puzzle](../../docs/site/sudoku/index.html)
- **The Winter Gathering:** [Play the logic-grid mystery](../../docs/site/logic-grid/index.html)

Both puzzle pages run directly inside the Experiences Pages artifact. They are not links out to another game host. Browser play is the first manifestation; puzzle semantics remain owned by Experiences rather than the browser page.

## Holiday Sudoku

The board is ordinary 9×9 Sudoku expressed through nine stable semantic symbol identities. Every row, column, and 3×3 region contains each identity exactly once.

The Observatory home opens with an Experiences-specific winter overture: nine Christmas symbol identities assemble into a 3×3 constellation before the visitor enters Holiday Sudoku. The scene has explicit enter/skip controls, Escape-to-skip, a replay control, no autoplay audio, and an instant-entry path when reduced motion is preferred. It is a short invitation, not a separate story runtime or a gate that hides the playable board. The browser manifestation currently provides:
- a playable board with fixed givens, cell selection, symbol entry, erase, reset, and new puzzle;
- Sudoku-preserving row/column/symbol transformations of a known-unique template;
- row, column, and region conflict feedback, progress, and completion checks;
- keyboard entry and reduced-motion handling;
- seasonal symbol mappings, with the nearest upcoming holiday selected from the visitor's browser-local calendar and Evergreen available as an override;
- a synchronized visual emphasis cycle in which every visible cell belonging to the active symbol identity is highlighted together.

The seasonal choice changes presentation only, not puzzle rules. A manual skin choice remains with the active game. The selector displays the next occurrence date for each holiday skin.

### Domain and update contracts

- `src/LogicPuzzles/SudokuDomain.cs` owns the host-independent puzzle definition, validated solution, deterministic variant generation, bounded solution counting/uniqueness check, player game state, entry validation, conflict detection, and completion.
- `src/LogicPuzzles.FsmApi/SudokuSemanticGroupFsm.cs` adapts semantic symbol-group progression to the existing integer-backed FSM_API processing-group update path.
- `tests/LogicPuzzles.Tests/SudokuDomainTests.cs` covers deterministic variants, uniqueness, givens, conflicts, and completion.
- `tests/LogicPuzzles.FsmApi.Tests/SudokuSemanticGroupFsmTests.cs` covers processing-group advancement and lifecycle cleanup.

The C# adapter creates no timer or scheduler; the host supplies elapsed time and owns processing-group ticks. The browser currently realizes the visual cycle in its own presentation loop. The C# FSM_API adapter is separately implemented and tested; an end-to-end browser-to-.NET FSM_API execution bridge is **not** claimed.

## Seasonal catalogue

[Seasonal skin catalogue](seasonal-skins.json) defines Evergreen, New Year, Valentine's Day, St Patrick's Day, Spring, Summer, Halloween, Thanksgiving, and Christmas. Dates are evaluated using the browser-local calendar; Thanksgiving uses the fourth Thursday in November. Each pack maps the same nine symbol identities to a different presentation.

The current emoji artwork is a dependency-free prototype, not a claim of final commissioned artwork or audio. The opening scene uses the same nine identities as the Christmas skin, so the visual overture and puzzle are one coherent experience rather than unrelated branding. The next-occurrence date is shown to the player. The selected skin is not silently changed while a game is active.

## Logic-grid mysteries and StoryBuilder

[The Winter Gathering](../../docs/site/logic-grid/index.html) is a small browser-playable deduction prototype with six clues and two candidate matrices (guest × drink and guest × room). Its intended arrangement was checked by enumerating the small assignment space; the clue set has one satisfying arrangement. It is not yet a general-purpose logic-grid solver or a StoryBuilder-authored export.

Ownership is explicit:
- **StoryBuilder** owns narrative canon and authorship: characters, places, objects, events, relationships, chronology, clue wording, observer knowledge, and provenance.
- **Experiences** owns puzzle dimensions, constraint compilation, solving, uniqueness verification, player elimination state, Experience identity, and manifestation.
- The handoff is coordinated in [StoryBuilder issue #16](https://github.com/TrentBest/StoryBuilder/issues/16) and [Experiences issue #71](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/71).

The future handoff must be a versioned, renderer-independent data export with stable source record IDs/revisions, authored clue text, machine-readable constraint intent, canon/observer status, provenance, deterministic serialization, and diagnostics for unsupported, ambiguous, or contradictory clues. Experiences must not copy StoryBuilder's story engine or take a StoryBuilder runtime dependency.

## Learning paths

- **Play:** use the browser manifestations above.
- **Compose:** inspect the Experience/MicroBundle boundary and shared composition contracts.
- **Build:** study the C# domain and FSM_API adapter alongside their tests.
- **Understand:** inspect the catalogue, ownership boundaries, evidence, and known limitations.

## Evidence and maturity

The current PR candidate is [draft PR #78](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/pull/78), head `fb2e4cd43e711fdc07380e24bb10c44fb8a7b92e`. The PR Pages workflow [47626744270](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/actions/runs/47626744270) passed visitor-facing site validation and .NET restore/build/test. The full repository build matrix [47626744075](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/actions/runs/47626744075) also passed, including Sudoku domain tests, FSM_API semantic-group integration tests, and adapter build/pack against FSM_API development. PR checks verify; Pages artifact preparation and deployment remain gated and were not performed by these PR runs.

Publication evidence belongs to CiAi/WebPage's Publication Observatory. Experiences links to that authoritative evidence rather than maintaining a competing deployment database. StoryBuilder coordination for narrative canon, the future story-to-puzzle handoff, and shared visitor navigation is tracked in [StoryBuilder issue #16](https://github.com/TrentBest/StoryBuilder/issues/16) and [issue #21](https://github.com/TrentBest/StoryBuilder/issues/21).

### Known gaps

- Player-facing candidate-pencil/elimination UI, hint policy, and explicit difficulty metadata are not yet complete.
- The browser animation loop is not yet driven end-to-end by the C# FSM_API adapter.
- The seasonal calendar is browser-local and intentionally small; locale-specific holiday policy and Easter-date handling can be expanded.
- The Winter Gathering is a small hand-authored browser prototype, not a general constraint authoring/export pipeline.
- The StoryBuilder story-to-puzzle export and provenance diagnostics are not yet implemented.
- Browser, AnyApp, and future VR consumption of one shared serialized puzzle definition remains a wider integration goal.

Keep these maturity distinctions visible. A playable prototype is not the same as a complete domain capability, verified integration, or published Pages deployment.
