# Domino Studio

**Status:** interactive browser layout authoring exists; a deterministic Hermit layout composer now creates several patterns and selects a diegetic environment. The first host-neutral double-six draw rules kernel and tests also exist. A playable browser table, embedding adapter, live model-driven composition, and Physics-backed toppling experiment remain separate implementation milestones.

Dominoes gives the Workshop two valuable demonstrations of Experience composition:

1. **Domino Table** — the familiar tile-matching game, with independent rules and a reskinnable presentation contract. It should run standalone or be embedded in a parent Experience (for example, a Tavern table while visitors wait for a story event).
2. **Domino Toppling Studio** — a physics experiment in which dominoes stand upright on their short edges, with their long dimension vertical. A visitor can tap any domino to initiate a physical fall, inspect propagation and failure, reset to the ready state, and try another layout.

These are separate Experiences with different state machines and dependencies. Domino Table does not require Physics. Domino Toppling Studio consumes shared Physics; it is not itself a Physics MicroBundle.

## Domino Table: reusable game

The first rules kernel now lives in [`src/Games.Dominoes`](../../src/Games.Dominoes/README.md), with independent tests in `tests/Games.Dominoes.Tests`. It implements a double-six draw-game profile for two to four players: dealing, opening tile selection, legal matching, drawing, passing, round completion, and scoring. It does not know about tavern scenery, a gas giant, browser DOM, or skull artwork. A complete visitor-facing table and host embedding adapter are still outstanding.

The presentation contract should expose theme slots for:
- tile faces and backs;
- pips/value symbols (classic pips, skulls, runes, faction marks);
- table surface and frame;
- score and turn indicators;
- interaction feedback, sound, and animation.

Theme data must not silently change the rules. A host may provide scenery, lighting, placement, and diegetic framing. The game retains its identity, rule version, state, and event contract.

The target is a single game that can be launched standalone or embedded as an activity in many parent Experiences—not a separate implementation for every setting.

## Domino Toppling Studio: Physics experiment

The intended physical arrangement is explicit: each domino rests on its short edge on the support surface, with its long dimension standing vertically.

The interaction contract should include:
- construct and inspect layouts;
- select/tap **any** domino as the initial trigger;
- apply one physical initial impulse at that selected body;
- allow subsequent motion and contacts to emerge from the Physics model;
- inspect which dominoes fell, which did not, and where propagation stopped;
- reset the exact initial ready state;
- load, save, compare, and create additional layouts;
- replay a run only when its initial state and Physics model inputs match.

A chain reaction must not be implemented as a scripted sequence of domino animations. A trigger starts the physical simulation; it does not dictate the result. If a run fails, diagnostics should distinguish a gap/no contact, insufficient transfer, support instability, geometry issue, or unknown cause. Only report causes the solver actually observes.

The current browser page is an authoring preview: its grid and orientation data do not yet prove 3D placement, support stability, collision, or toppling. The next implementation must connect the layout to the shared Physics runtime rather than inventing a second physics engine in the page.

## Current authoring preview

Open the [Domino Studio layout authoring preview](../../docs/site/domino-studio/index.html). It supports placing, rotating, and stacking dominoes on a grid, inspecting basic authoring constraints, and exporting occupancy/orientation data as JSON. It is not yet the toppling experiment or the tabletop game.

## Shared Physics boundary

Domino Toppling Studio owns layout authoring, trigger selection, run controls, result visualization, and experiment records. Physics owns authoritative body state, integration, collision/contact evidence and response, stepping, and diagnostics.

The current boundary and capability gaps are documented in [Marble Run and Domino Studio: Experience and MicroBundle Boundaries](../../docs/MARBLE_RUN_AND_DOMINO_MICROBUNDLE_BOUNDARY.md). In particular, existing contact observations and limited impulse components are not proof of a complete rigid-body toppling solver.

## Delivery sequence

1. Finish the Domino Table rules engine and tests, independently of theme and host.
2. Define the theme and embedded-host contracts; prove the same game can be launched standalone and embedded without forking its rules.
3. Expand Toppling Studio layouts into stable 3D body placements with correct short-edge support and vertical long dimension.
4. Integrate only against executable shared Physics capabilities; do not claim missing solver features.
5. Apply one impulse to any selected domino, record contacts/outcomes, and support exact reset/replay.
6. Add multiple canonical layouts, including layouts designed to expose choke points and propagation failures.
7. Measure and report solver limits separately from layout-storage limits.

The goal is two finished, reusable Experiences that demonstrate different strengths of the Workshop: one portable game that can inhabit many worlds, and one scientific experiment whose behavior is determined by shared Physics.
