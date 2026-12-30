# Logic Puzzles — C# domain

This project is the renderer-independent domain behind the first browser Sudoku manifestation. It owns puzzle definition, deterministic variant generation, uniqueness verification, player entry, derived candidate calculation, conflict detection, and semantic-group update projection.

## Mathematical boundaries

- A board maps the 81 cell coordinates (r,c), with 0 ≤ r,c < 9, to {0,1,…,9}; zero denotes empty.
- A completed solution is a bijection over {1,…,9} in every row, column, and 3×3 region.
- Givens are a partial function whose nonzero values agree with one verified complete solution.
- For an empty cell, the legal candidate set is the complement of values already present in its row, column, and 3×3 region. `SudokuGame.CandidatesAt` derives this set from the current board; it is not persisted pencil-mark state.
- `SudokuPencilMarks` stores player-authored annotations independently of legal candidates. Marks are distinct per cell, returned in ascending symbol order, and are never silently rewritten when the board changes. The session/host decides when to clear marks after an entry, erase, or reset.
- A pencil mark is not a solver deduction and is not proof that a symbol remains legal. The renderer should present player annotations separately from derived candidates and future solver eliminations.
- `SudokuDeductionEngine.FindNextDeduction` is a non-mutating, deterministic first-step detector. It prioritizes naked singles, then scans hidden singles by rows, columns, boxes, and symbol value. Each result records the target cell, symbol, technique, target-cell candidates before placement, and (for hidden singles) the supporting unit. `null` means no naked or hidden single was found; it does not mean the puzzle is unsolvable. The detector is not yet a complete solver, does not apply placements, and does not maintain elimination history. Tests cover naked-single priority and hidden-single explanations for rows, columns, and boxes.
- `SudokuDeductionSession` is the explicit application layer above that detector. `FindNextDeduction` previews without mutation; `ApplyNextDeduction` applies exactly one currently legal naked/hidden single only when requested and appends a one-based step containing the explanation plus immutable before/after board snapshots. `Reset` restores the puzzle givens and clears the session history. It does not auto-solve, guess, or turn the single-step detector into a complete solver.
- Variant generation permutes bands, rows within bands, stacks, columns within stacks, and symbol identities. These transformations preserve the Sudoku constraint system and therefore preserve the template's unique solution count.
- The solver uses a minimum-remaining-values choice and stops at a caller-supplied solution limit. Exactly one solution is the acceptance condition.

## Semantic-group update contract

For sequence index n ∈ N₀, the active symbol is s(n) = 1 + (n mod 9).

For board state B, group membership is the row-major ordered set G(B,n) = {(r,c) | B(r,c)=s(n)}.

With duration Δ = 1.5 seconds by default, frame n occupies the half-open interval [nΔ,(n+1)Δ). SemanticGroupUpdateContract.At is a pure projection of a board snapshot and sequence index into a frame containing the active symbol, exact member cells, sequence index, start offset, and duration. Next advances one discrete frame while preserving duration.

There is no timer, scheduler, animation, or board mutation in this domain. The renderer owns interpolation of border intensity within a frame. Every member cell receives the same frame and therefore shares the same phase. Reduced-motion handling remains a renderer/accessibility concern; it must not alter discrete group membership or puzzle state.

This is deliberately not the complete pose-to-pose gesture system. Future gesture work can define named poses and legal transitions as discrete states, with timing and interpolation kept separate.

## Integration boundary

The core domain has no FSM_API or FSM_Execution dependency. The optional adapter in [src/LogicPuzzles.FsmApi](../LogicPuzzles.FsmApi/README.md) registers a nine-state integer-backed FSM_API definition and projects each state entry into this frame contract. The host—not the adapter—ticks the established FSM_API processing group. FSM_Execution owns higher-level workflow definition and execution; it does not own FSM mechanics and is not inserted into this per-frame symbol cycle.

WebPage consumes this project in source mode through two distinct host-owned browser routes:

- The primary [domain-backed Holiday Sudoku player](https://github.com/TrentBest/WebPage/blob/development/TheSingularityWorkshop/Pages/SudokuPlayer.razor) adapts `SudokuGame` for immutable board snapshots, legal-candidate lookup, entry/erase results, and conflict projection. It adapts `SudokuPencilMarks` separately so player annotations never masquerade as legal candidates. Its host service contains no duplicate Sudoku rules.
- The companion [C# Sudoku Domain Lab](https://github.com/TrentBest/WebPage/blob/development/TheSingularityWorkshop/Pages/SudokuDomainLab.razor) projects `SudokuPuzzleDefinition` plus `SudokuDeductionSession` into a browser board, non-mutating deduction preview, explicit one-step apply, and immutable history.

The Experiences static-site entry in `docs/site/sudoku/index.html` is a lightweight handoff to the WebPage C# player; it is not a standalone JavaScript Sudoku game. The separate `docs/site/holiday-sudoku.html` page is an introductory exhibit with authored SVG illustrations, not a rules engine. The WebPage player and Domain Lab consume the C# domain in source mode and do not duplicate candidate or solver implementation. Neither route consumes the optional FSM_API semantic-group adapter yet.
