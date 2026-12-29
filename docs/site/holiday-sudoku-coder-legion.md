<!-- The Singularity Workshop animated moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="900" />
  </a>
</p>

<p align="center">
  <a href="https://coderlegion.com/user/The+Singularity+Workshop">
    <img src="https://coderlegion.com/cl_badge_logo1.png" alt="Join The Singularity Workshop on CoderLegion" height="42" />
  </a>
  &nbsp;&nbsp;
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.Experiences/actions/workflows/sith-policy.yml">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Experiences/development/assets/sith-policy.svg" alt="Sith Policy branch compliance badge" width="440" />
  </a>
</p>

# Nine Symbols, One Pattern

A little Sudoku puzzle is a familiar thing: nine rows, nine columns, and the quiet satisfaction of finding where each piece belongs.

I wanted to make that familiar pattern feel like a small world you could step into.

So this Sudoku lets the numbers become symbols. The rules stay recognizably Sudoku; the visual language can change around them.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Experiences/development/docs/site/sudoku/sudoku-board.svg" alt="A nine-by-nine Sudoku board using Christmas-themed symbols, with the 3-by-3 regions clearly separated." width="760" />
</p>

The board is the anchor. Each symbol stands for one of the nine values, and the usual constraints still apply: each symbol appears once in every row, every column, and every three-by-three region.

## A puzzle that follows the year—and your interests

The first theme collection grew around the calendar. It includes familiar holidays and seasons, alongside the eight observances of the Pagan Wheel of the Year:

- Imbolc
- Ostara
- Beltane
- Litha
- Lughnasadh
- Mabon
- Samhain
- Yule

But I didn't want the idea to stop at holiday skins. The catalogue has grown to **83 themes across nine categories**: holidays and seasons, trains and railways, vehicles, nature, hobbies and making, technology, arts and culture, science and imagination, plus an all-themes view.

That means the same little puzzle can become a railway puzzle, a woodland puzzle, a spacecraft puzzle, or something seasonal. The theme changes the symbols and atmosphere—not the basic Sudoku rules.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Experiences/development/docs/site/sudoku/sudoku-experience.svg" alt="A concept illustration of the Sudoku experience: a large themed puzzle board beside the theme browser and symbol palette." width="900" />
</p>

The game recommends the nearest upcoming holiday when it opens, while still letting the player browse categories and choose another theme. The selection is year-round rather than tied to a one-off seasonal event.

## The little details matter

A theme is more than swapping a digit for an emoji. The symbols need to remain distinct at board size, the selected cell needs to be clear, and the interface needs to keep the puzzle readable while showing the player where they are in the interaction.

The experience includes:
- a nine-by-nine board with visible three-by-three regions;
- a theme browser organized by category;
- a nine-symbol entry palette;
- cell selection and peer highlighting;
- conflict checking, reset, clear, and puzzle controls;
- a restrained visual pulse that groups matching symbols without pretending to be a hint.

The aim is a quiet, approachable puzzle—not a dashboard wearing a game costume.

## A small proof, not a grand claim

This project is one small piece of The Singularity Workshop. It gives us a concrete experience to build, inspect, and improve while we work on the boundaries between puzzle-domain logic, state management, GUI composition, and rendering.

We have also started measuring the C# Sudoku domain and player-service operations separately. Those measurements are useful evidence about that code path; they are not a claim that the entire browser experience, renderer, or interactive frame pipeline has been benchmarked end-to-end. Keeping those distinctions honest is part of the engineering.

The broader direction is to have the Workshop's own systems do the work they are designed to do. A web page should host the experience; it shouldn't quietly become a second, unrelated game engine. That architecture is still evolving, and this little Sudoku is a handy place to make the seams visible.

## Come have a look

**[Play the Sudoku experience](https://trentbest.github.io/TheSingularityWorkshop.Experiences/sudoku/landing.html)**

**[Explore the Experiences source](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/tree/development/src/LogicPuzzles)** · **[Read the Sudoku benchmark report](https://github.com/TrentBest/TheSingularityWorkshop.Benchmarks.GUI/blob/development/docs/SUDOKU_DOMAIN_SERVICE_BASELINE_2026-12-28.md)**

The board is small. The Workshop behind it is not. There's plenty more life to put into this thing.

**[Explore The Singularity Workshop](https://github.com/TrentBest)** · **[Join us on CoderLegion](https://coderlegion.com/user/The+Singularity+Workshop)**
