# A little holiday puzzle from the Singularity Workshop

*Nine symbols. One living pattern.*

The holidays are a good excuse to slow down, notice a pattern, and enjoy a small challenge.

We made **Holiday Sudoku** as a playful seasonal exhibit in the Singularity Workshop Experiences Observatory. It is a familiar 9×9 Sudoku, but the digits become nine holiday symbol families: gingerbread, snowman, evergreen, candy cane, present, mistletoe, Santa, reindeer, and snowflake.

![Holiday Sudoku — a little winter puzzle](https://trentbest.github.io/TheSingularityWorkshop.Experiences/holiday-sudoku-storyboard.svg)

Choose a cell, choose a symbol, and work through the rows, columns, and 3×3 regions. The board's gentle breathing highlight groups matching symbols; it is a visual cue, not a hint or a change to the puzzle rules. You can choose a seasonal skin or keep the evergreen palette.

**[Play Holiday Sudoku](https://trentbest.github.io/TheSingularityWorkshop.Experiences/sudoku/)**

## A small peek behind the puzzle

The seasonal artwork and the Sudoku rules are separate. Changing the skin changes the symbols and colors, not the puzzle's constraints. That separation is one of the ideas we're exploring across the Workshop: keep the underlying capability distinct from the way a person experiences it.

The browser board is an openly labelled playable prototype. The C# Sudoku domain and deduction engine have their own source and tests, but the standalone static exhibit does not bundle the WebPage WebAssembly host needed to run the companion Domain Lab. The browser board does not yet share its player-entry state with that C# domain. We would rather say exactly what works today than pretend the whole system is already connected.

If you're curious, the exhibit links to the [deduction engine](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/development/src/LogicPuzzles/SudokuDeductionEngine.cs), its [tests](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/blob/development/tests/LogicPuzzles.Tests/SudokuDeductionEngineTests.cs), and the [C# Domain Lab](https://github.com/TrentBest/WebPage/blob/development/TheSingularityWorkshop/Pages/SudokuDomainLab.razor). No need to read any of that before playing.

## Happy holidays

Whether you solve the whole grid, try a different seasonal skin, or simply stop by to see what we're making, thanks for visiting. We hope you find a little room for curiosity, discovery, and fun.

**Happy holidays from the Singularity Workshop.**

---

*For the Coder Legion article: use the image above as the article's lead visual and link the Play button directly to the Sudoku page. We intentionally keep the game outside the article rather than embedding an iframe, so the puzzle remains responsible for its own keyboard, pointer, and touch input.*
