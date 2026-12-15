![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Capsule Clinic

**A capsule-matching arcade Experience and a hands-on demonstration of reusable game logic, deterministic simulation, and multiplayer networking.**

Capsule Clinic is an original Workshop project in the falling-capsule puzzle genre. The aim is to combine a quick-to-understand game with an architecture visitors can explore: one rules engine, explicit match rules, replaceable presentation, and a small, inspectable multiplayer boundary.

The deterministic game core, FSM_API-backed lifecycle, in-process authority contract, replay serialization/playback, and four-pane selection policy are implemented and tested. A first playable local browser host now accepts real keyboard and button input, submits semantic intents to the authoritative session, captures fresh snapshots, and renders the arena through Renderer → Visualize → GUI.SVG. This is a local single-player/practice slice, not a public hosted service or networked multiplayer game.

## 01 — What

Players rotate and place two-color capsules to match groups of the same color, clear viruses, and build chains. A versus mode will let two players compete using the same deterministic rules.

The project will use original naming, artwork, sound, interface design, and effects. It will not reuse Dr. Mario branding or protected game assets.

## 02 — Why

A familiar puzzle makes the architecture approachable. Visitors should be able to understand the rules quickly, then discover how the same engine can support:

- a solo puzzle;
- a local versus match;
- a networked room;
- a replay or test harness;
- a custom variant with different rules or presentation.

The showcase should make the simple path simple, while leaving the deeper engineering visible and testable.

## 03 — How

The intended ownership boundaries are:

- **Puzzle engine:** board, capsule movement/rotation, matching, gravity, chain resolution, scoring, and deterministic seeded piece generation.
- **Match rules:** players, turns/ticks, versus pressure, match lifecycle, winner, and rematch.
- **Presentation:** input, animation, sound, visual effects, and responsive UI; it does not decide game outcomes.
- **Networking:** versioned messages, room/session identity, validated player intent, bounded payloads, sequencing, and explicit disconnect behavior.
- **Replay and diagnostics:** record accepted commands/events and reproduce the resulting state transitions.
- **Host:** runs the match authority and presents the Experience. Clients request moves; they do not get to declare authoritative board state or winners.

CreatorNetwork already exists for creator-owned publishing and distribution. It is not presumed to be a real-time game transport. Capsule Clinic will use an explicit networking seam and help determine whether a separate reusable networking package is warranted.

## Multiplayer arena concept

The room can contain more players than the local screen can show. The local view uses four narrow jars in a 2×2 arena, with a **wider central standings bar** so the score/rank information stays readable.

| Upper left | Upper right |
|---|---|
| **You** — always pinned here | Selected contender |
| **Lower left** | **Lower right** |
| Selected contender | Selected contender |

- With **1–4 players**, show every participant at once and leave unused panes empty.
- With **5+ players**, keep the local player upper-left. If the local player is in the top four, show the other top-four contenders; otherwise show the leader and the local player's nearest active rank-neighbors. A full roster remains in the central standings.
- Every standings row has two separate values: **current round rank** and **rounds won in the match series**. Example: #2 · 4 wins. The host owns these values; clients cannot submit their own score or rank.
- **“Unlimited” means hardware-scaled, not mathematically infinite:** we do not impose an arbitrary product-level player cap. The room should support as many concurrent players as the host can sustain; stronger hardware can raise that capacity without changing the game or its four-pane layout. Load tests and runtime resource controls discover the practical envelope, and any emergency safety ceiling is operational protection—not a gameplay limit.

The pure ArenaPaneSelector and its tests define the selection policy. The browser slice currently renders a four-pane CPU/SVG arena with a local practice opponent. The larger multiplayer arena, central standings bar, authoritative versus pressure rules, real network transport, and disconnect/reconnect behavior remain outstanding.

## 04 — See the intended path

1. Build and test the deterministic rules without a renderer.
2. Make a complete single-player loop.
3. Add versus rules and an in-process transport adapter.
4. Connect two independent clients through an authoritative match host.
5. Record and replay a match.
6. Add diagnostics, named benchmarks, and a tutorial that shows how to create a variant.

Each stage should remain useful and testable. Real sockets should come after the protocol and transport seam are covered by tests.

## 05 — Documentation and progress

- [Experience and implementation contract](design/EXPERIENCE.md)
- [Canonical product acceptance checklist](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/22)
- [First playable presentation integration: GUI → Renderer → Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/29)
- [Runnable browser slice](../../samples/CapsuleClinic.Web/README.md) — launch instructions, keyboard/button input, authoritative local session, and Renderer → Visualize → GUI.SVG arena

### Current status

**Implemented and locally runnable:** deterministic capsule rules, FSM_API-backed game/match lifecycle, in-process authority validation, replay serialization/playback, four-pane selection policy, semantic keyboard bindings, and the browser host. The host submits real browser input to the authoritative local session and refreshes the visible arena from a captured snapshot through Renderer → Visualize → GUI.SVG. Its current practice opponent and session are in-process and local to the running host. **Not yet delivered:** public visitor hosting, per-visitor session isolation, multiplayer transport, versus pressure rules, disconnect/reconnect, the full central standings presentation, and named performance benchmarks.

**Availability boundary:** this sample is not a one-click public game yet. GitHub Pages can publish the static Observatory, but it cannot run the ASP.NET Core API endpoints used by this browser host. The current host also creates one process-wide session, so publishing it unchanged would make visitors share state. Before offering a public Play link, the host needs isolated per-visitor sessions and lifecycle cleanup, a supported ASP.NET Core hosting target, and an end-to-end smoke test against that deployed target. See the [availability handoff in issue #29](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/29).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>
