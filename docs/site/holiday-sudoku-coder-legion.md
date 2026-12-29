<!-- The Singularity Workshop animated moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="900" />
  </a>
</p>

# A Little Sudoku, A Bigger Workshop

A familiar puzzle is a good place to start exploring.

Nine rows. Nine columns. Nine symbols. Each symbol belongs once in every row, every column, and every three-by-three region. The rules are simple to recognize; the experience around them can become something much more expressive.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Experiences/development/docs/site/sudoku/sudoku-board.svg" alt="A nine-by-nine Sudoku board using a themed set of symbols, with the three-by-three regions clearly separated." width="760" />
</p>

## What can a Sudoku become?

Instead of being locked to digits, the board can take on a new visual identity. Choose a collection of symbols and the same underlying puzzle becomes a different little world: seasonal, natural, mechanical, creative, or technological.

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Experiences/development/docs/site/sudoku/sudoku-experience.svg" alt="A concept illustration of the Sudoku experience, showing the puzzle board beside theme browsing and a symbol palette." width="900" />
</p>

The theme collection already reaches across holidays and seasons, trains and railways, vehicles, nature, hobbies and making, technology, arts and culture, science, and imagination. The Wheel of the Year is represented too, from Imbolc and Ostara through Beltane, Litha, Lughnasadh, Mabon, Samhain, and Yule.

The theme changes the symbols and atmosphere—not the familiar Sudoku constraints.

## Take a look around

The current experience gives you a themed nine-by-nine board, a way to browse categories and themes, a symbol palette, cell selection, peer highlighting, and entry checking. You can clear a selected cell, reset your entries, or start another puzzle. The subtle symbol pulse is a visual grouping cue, not a hint.

This is an invitation to explore, not a claim that every part of the Workshop architecture is finished. The project gives us a small, visible experience to keep improving while we connect the Workshop's domain, state, GUI, and rendering systems in the right places.

Our direction is to make the Workshop's own technology do the work wherever it belongs. The web experience should host and present the result; it should not become a parallel implementation of the game rules. There is already a C# Sudoku domain and a separate domain-backed player path, but the public themed Sudoku page still contains browser-side JavaScript game logic. That connection is not finished yet, and we should close that gap rather than call it done.

## Come play

**[Open the Sudoku experience](https://trentbest.github.io/TheSingularityWorkshop.Experiences/sudoku/landing.html)**

**[Explore the Sudoku source](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/tree/development/src/LogicPuzzles)** · **[Explore The Singularity Workshop](https://github.com/TrentBest)**

Start with the puzzle. Follow the themes. Then take a look at the systems behind it—we're just getting started.
