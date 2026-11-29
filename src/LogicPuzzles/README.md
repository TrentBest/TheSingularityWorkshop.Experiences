# Logic Puzzles — C# domain

This project is the renderer-independent domain behind the first browser Sudoku manifestation. It owns puzzle definition, deterministic variant generation, uniqueness verification, player entry, conflict detection, and semantic-group update projection.

## Mathematical boundaries

- A board maps the 81 cell coordinates (r,c), with 0 ≤ r,c < 9, to {0,1,…,9}; zero denotes empty.
- A completed solution is a bijection over {1,…,9} in every row, column, and 3×3 region.
- Givens are a partial function whose nonzero values agree with one verified complete solution.
- Variant generation permutes bands, rows within bands, stacks, columns within stacks, and symbol identities. These transformations preserve the Sudoku constraint system and therefore preserve the template's unique solution count.
- The solver uses a minimum-remaining-values choice and stops at a caller-supplied solution limit. Exactly one solution is the acceptance condition.

## Semantic-group update contract

For sequence index n ∈ N₀, the active symbol is s(n) = 1 + (n mod 9).

For board state B, group membership is the row-major ordered set G(B,n) = {(r,c) | B(r,c)=s(n)}.

With duration Δ = 1.5 seconds by default, frame n occupies the half-open interval [nΔ,(n+1)Δ). SemanticGroupUpdateContract.At is a pure projection of a board snapshot and sequence index into a frame containing the active symbol, exact member cells, sequence index, start offset, and duration. Next advances one discrete frame while preserving duration.

There is no timer, scheduler, animation, or board mutation in this domain. The renderer owns interpolation of border intensity within a frame. Every member cell receives the same frame and therefore shares the same phase. Reduced-motion handling remains a renderer/accessibility concern; it must not alter discrete group membership or puzzle state.

This is deliberately not the complete pose-to-pose gesture system. Future gesture work can define named poses and legal transitions as discrete states, with timing and interpolation kept separate.

## Integration boundary

This project currently has no FSM_API or FSM_Execution dependency. FSM_API is the relevant primitive for discrete state transitions and processing-group ticks. FSM_Execution owns higher-level workflow definition and execution; it explicitly does not own FSM mechanics, so it should not be inserted into this per-frame symbol cycle unless a genuine workflow boundary emerges. A future thin adapter can register an integer-backed FSM with caller-assigned IDs and project each state entry into this frame contract. The host—not the adapter—must tick the established FSM_API processing group. This avoids a competing scheduler and keeps the browser prototype an independent presentation proof until a host adapter consumes the contract.
