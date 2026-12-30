<!-- The Singularity Workshop animated moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="900" />
  </a>
</p>

# A Little Sudoku, A Bigger Workshop

A familiar puzzle is a good place to explore how the Workshop separates domain truth from presentation.

Nine rows. Nine columns. Nine symbols. Each symbol appears once in every row, every column, and every three-by-three region. A theme can change the symbols and atmosphere without changing those constraints.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Experiences/development/docs/site/sudoku/sudoku-board.svg" alt="A nine-by-nine Sudoku board using a themed set of symbols, with the three-by-three regions clearly separated." width="760" />
</p>

## Play the live domain-backed experience

**[Open Holiday Sudoku](https://trentbest.github.io/WebPage/experiences/observatory/sudoku/play/)**

The live player is hosted by WebPage, but the puzzle rules and player state come from the Experiences C# domain. The host adapts the domain; it does not implement a second Sudoku rules engine.

The current player includes:

- A deterministic puzzle seed, so a selected seed reproduces the same variant.
- A verified-unique puzzle generated from a Sudoku-preserving transformation of a known solution.
- Theme categories and symbol packs that change presentation, not puzzle semantics.
- Cell selection, symbol entry, erase, reset, and a new verified puzzle.
- Legal candidates derived from the current row, column, and 3×3 region.
- Player-authored pencil marks kept separate from legal candidates.
- Conflict reporting and completion validation from the C# domain.
- Keyboard and pointer input.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Experiences/development/docs/site/sudoku/sudoku-experience.svg" alt="A concept illustration of the Sudoku experience, showing the puzzle board beside theme browsing and a symbol palette." width="900" />
</p>

## Inspect the reasoning

**[Open the Sudoku Domain Lab](https://trentbest.github.io/WebPage/experiences/observatory/sudoku/domain/)**

The companion Domain Lab exposes the C# deduction session: preview the next supported naked-single or hidden-single deduction, explicitly apply one step, and inspect immutable before/after history. A missing supported single is not a claim that a puzzle is unsolvable; the current detector is intentionally not a complete solver.

## How the Workshop divides the work

- **Experiences / LogicPuzzles** owns puzzle definitions, deterministic variants, uniqueness checks, player entry rules, candidates, pencil marks, conflicts, deduction explanations, and semantic-group frame definitions.
- **FSM_API** provides the integer-backed state-machine runtime used by the optional semantic-group adapter. The adapter does not create a timer or scheduler; the host supplies elapsed time and ticks its processing group.
- **WebPage** owns the Blazor route, browser input, theme controls, and presentation. Its service calls the Experiences domain rather than duplicating Sudoku rules.
- **StoryBuilder** will own narrative facts, characters, chronology, provenance, and clue language when logic-grid mysteries are introduced. Experiences will own the resulting puzzle constraints and solver.

The semantic-group cycle is deterministic and covered by FSM_API integration tests, but the current player and Domain Lab do not yet consume that adapter. Likewise, the theme selector is live, while nearest-upcoming-holiday recommendation and occurrence-date display are not yet wired into the domain-backed player. Player-facing hints, difficulty metadata, and broader multi-step solving remain future work.

## Follow the source

- [C# Logic Puzzles domain and mathematical contracts](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/development/src/LogicPuzzles/README.md)
- [FSM_API semantic-group adapter](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/development/src/LogicPuzzles.FsmApi/README.md)
- [WebPage player source](https://github.com/TrentBest/WebPage/blob/development/TheSingularityWorkshop/Pages/SudokuPlayer.razor)
- [WebPage player service](https://github.com/TrentBest/WebPage/blob/development/TheSingularityWorkshop/Services/SudokuPlayerExperienceService.cs)
- [Sudoku implementation roadmap](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/71)

Start with the puzzle. Change its visual world. Then inspect the domain and the contracts that make the same rules reusable across hosts.
