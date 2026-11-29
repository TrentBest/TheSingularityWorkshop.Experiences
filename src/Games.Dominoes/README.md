# Workshop Games — Dominoes

**Status:** first rules-engine vertical slice; standalone browser play and host embedding are not yet implemented.

A host-neutral, standard double-six draw-domino rules kernel. It is deliberately separate from Domino Toppling Studio: this project models the tile-matching table game, not rigid-body physics.

## Included in this slice

- Immutable, orientation-independent tile identity and standard 28-tile double-six set.
- Deterministic shuffled dealing for two to four players.
- Opening tile selection (highest double, otherwise highest pip total).
- Alternating turns, legal left/right chain placement, draw, pass, round completion, and round scoring.
- Defensive snapshots suitable for UI rendering, event projection, or persistence adapters.
- A rules boundary that contains no DOM, scenery, theme artwork, or host runtime dependency.

## Rules profile

- Two players receive seven tiles each; three or four players receive five each.
- Highest double opens; if no player has a double, the highest pip-total tile opens.
- A player draws when no tile in hand can match either exposed chain end. Drawing continues one tile per turn until a playable tile is found or the boneyard is empty.
- When the boneyard is empty and no tile is playable, a player passes. A full circuit of passes ends a blocked round.
- Emptying a hand wins immediately. In a blocked round, the player with the lowest pip total wins.
- A round winner receives the total pip value remaining in opponents' hands (or the positive difference between opponents' total and the winner's total in a blocked round).

This is an explicitly versioned first rules profile, not a claim to implement every regional domino variant. Future variants should be separate rule profiles, not theme switches.

## Theme and host boundary

A theme maps the two values on a tile to visual symbols: pips, skulls, runes, faction marks, or another authored vocabulary. It may also supply backs, table surface, frame, turn/score indicators, audio, and animation. It must not change tile identity, legal moves, scoring, or turn order.

A parent Experience supplies its scenery and contextual framing. The same rules kernel should run in a tavern, a spacecraft, or as a standalone table. The host integration contract and playable UI are follow-on work; this library is not yet an embeddable widget.

## Build and test

```sh
dotnet test tests/Games.Dominoes.Tests/TheSingularityWorkshop.Games.Dominoes.Tests.csproj
```
