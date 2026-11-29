# Logic Puzzles — FSM_API adapter

This project is the optional runtime adapter between the renderer-independent Logic Puzzles domain and FSM_API's integer-backed runtime.

## Ownership and execution

- src/LogicPuzzles owns Sudoku rules, player state, uniqueness verification, board snapshots, and the pure semantic-group frame contract.
- This adapter owns only the mapping from a semantic-group sequence to a nine-state integer-backed FSM_API definition.
- The first processing-group tick enters frame zero. Before each subsequent host tick, the host supplies measured elapsed time with SudokuSemanticGroupFsm.AccumulateElapsed(deltaTime), then calls TheSingularityWorkshop.FSM_API.IntegerBacked.FsmApi.Interaction.Update(processingGroupId) once for the processing group.
- The renderer consumes SudokuSemanticGroupFsm.CurrentFrame and applies the shared border-breathing phase to every member cell.

The adapter requires caller-reserved, process-wide FSM and processing-group IDs. It fails if the FSM ID is already registered. Disposal unregisters only the exact definition instance created by this adapter; stale disposal cannot remove a replacement definition.

## State-cycle contract

Nine FSM states form a closed cycle. Each state-entry callback increments a monotonic sequence index and projects the latest game snapshot through SemanticGroupUpdateContract.At. The state IDs are implementation details; the semantic symbol is selected by sequence index, so sequence numbers continue increasing across repeated nine-symbol cycles.

The adapter does not call Update, create a timer, or schedule work. Its transition guard waits until accumulated host elapsed time reaches the frame duration; the target state's frame is projected on the following FSM tick. The host's existing FSM_API processing-group tick is the sole driver. FSM_Execution is not a dependency: its workflow runner owns higher-level ordered workflows, not FSM state transitions.

## Verification

tests/LogicPuzzles.FsmApi.Tests exercises the real published FSM_API package, including initial state entry, group ticking, monotonic sequence wrap, board-snapshot membership, ID collision rejection, and scoped cleanup.
