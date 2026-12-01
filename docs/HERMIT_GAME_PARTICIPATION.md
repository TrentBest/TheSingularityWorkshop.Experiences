# Hermit as a game participant

**Status:** first playable integration pattern; the Hermit Checkers implementation is a local deterministic browser opponent, not yet a shared MicroBundle or cross-Experience runtime integration.

## Product intent

Hermit should be able to participate in games, not merely describe them. Checkers is the first rules-driven proof. Chess, dominoes, cards, puzzles, and games embedded in larger worlds should reuse the same separation of responsibilities.

## Ownership

- **Experience host:** owns identity, session lifecycle, presentation, player input, persistence, and any host-specific permissions.
- **Game rules engine:** owns authoritative state, legal actions, turn order, scoring, and terminal outcomes.
- **Hermit:** observes a versioned game state, considers the legal action set, selects a strategy, explains its choice, and requests an action through the host.
- **Model adapter (optional):** may provide strategic proposals or explanations. Model output is never a source of legal moves or authority.

The rules engine must remain independently testable and usable without Hermit. Hermit must remain replaceable by a human, another agent, or a scripted opponent without changing the rules engine.

## Minimum game-agent contract

A portable game adapter should expose:

1. observe — immutable, versioned state and active player identity.
2. getLegalActions — authoritative legal actions for that exact revision.
3. chooseAction — Hermit's bounded strategy result, including an explanation and the observation revision.
4. submitAction — host-validated submission; stale revisions and actions outside the legal set are rejected.
5. verifyOutcome — authoritative post-action state and correlated completion evidence.

The host rechecks the active player, session, revision, and legal-action identity immediately before submission. A proposal is not a move; an accepted request is not proof of a completed move. Hermit cannot mutate the engine's state directly.

## First proof: checkers

The Hermit repository now contains a local browser game and deterministic checkers rules/search modules. It implements mandatory captures, multi-jumps, kings, promotion, turn alternation, terminal detection, and a bounded alpha-beta opponent. The UI presents move history and a short strategic explanation.

Current limits are explicit:
- The opponent uses deterministic search and hand-authored evaluation, not a live LLM.
- The board and engine run in the browser as a local fixture.
- There is no networked multiplayer, persistent match record, or cross-device session.
- The game is not yet packaged as an Experiences MicroBundle.
- Chess is not yet implemented.

## Dominoes: player and creator are separate roles

Dominoes now has two independent Experience paths:

- **Domino Table:** `src/Games.Dominoes` owns the double-six draw-game rules. It is independent of Hermit's strategy and of any tavern, Workshop, or other scenery.
- **Domino Toppling Studio:** `src/DominoStudio` owns editable layout proposals. Hermit's first browser composer creates deterministic cascade, wave, spiral, branching, and overpass layouts and selects a diegetic setting (Workshop table, tavern, garden, or observatory).

The browser composer is a procedural proposal generator, not a live LLM integration. The human can inspect and edit its result. The environment is currently a themed authoring stage, not a simulated 3D room.

Physics remains authoritative for body state, contact, motion, and any actual toppling outcome. The initial impulse is the only authored push; subsequent falls must emerge from the solver. The current composer does not simulate a chain reaction or claim that a proposed layout is physically stable.

The visitor entry point is the [Domino Studio composer](site/domino-studio/index.html), with implementation boundaries in [Domino Studio notes](../experiences/DominoStudio/README.md) and [the Physics boundary](MARBLE_RUN_AND_DOMINO_MICROBUNDLE_BOUNDARY.md).

## Dice games: first reusable rules foundation

Experiences now contains `src/Games.Dice`, a host-neutral dice capability:

- `Die` validates face count and rolls through an injected `Random` source.
- `DiceCup` rolls any requested count and returns a read-only result.
- `PigGame` provides immutable state transitions for roll, bust-on-one, hold/bank, turn advancement, and target-score completion.
- Tests use a deterministic random source, so rule outcomes do not depend on animation timing or nondeterministic test runs.

This is the first game profile, not a complete dice-game catalog or a finished visitor experience. Craps, Yahtzee, Ship/Captain/Crew, multiplayer session hosting, and dice presentation remain future work.

The former `DiceFSM` Unity project is abandoned and is not part of the target architecture. Do not extend it, add Unity dependencies, or build adapters for it. The native Experience path is the shared `Games.Dice` rules assembly with host-neutral session contracts and browser/native presentation built on the Singularity Workshop stack. A host's visual roll animation must never decide or alter the authoritative result.

## Next steps

1. Verify the checkers engine and browser build in Hermit's Actions pipeline.
2. Improve the evaluation function and add draw/repetition and move-limit rules.
3. Extract a versioned game-agent contract shared by Hermit and Experiences.
4. Package checkers as a portable Experience and host it in the Experiences Observatory.
5. Add chess with a separately verified rules engine and legal-action generator.
6. Build the dice visitor experience directly on the native Workshop stack, sharing the same rules assembly across supported hosts.
7. Add optional model-driven strategy only behind the same legal-action and host-policy gates.

The first demonstration should be playable and honest about what is deterministic, model-driven, and host-authoritative.
