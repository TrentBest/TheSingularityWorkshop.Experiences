# Model Railway — FSM_API Interlocking Boundary

Status: architecture contract; **not a runtime integration claim**.

This note records the supported integration boundary between the current Model Railway
routing prototype and FSM_API. It exists to prevent the JavaScript prototype from being
mistaken for the authoritative railway runtime while the C# integration is built.

## Current ownership

- Experiences owns railway topology, stable track/port/device identities, route intent,
  interlocking policy, operating scenarios, and deterministic validation.
- FSM_API owns operational state-machine definitions, live FSM instances, and state
  transitions. The railway must not create a second authoritative state engine.
- Physics owns train motion, wheel/track interaction, braking, and movement execution.
- Renderer → Visualize own the visible manifestation of track and switch state.
- GUI owns semantic operator controls and status presentation.
- FSM_REST is the intended external read/command boundary, using its existing
  descriptor/executor/transport contracts. This note does not invent REST endpoints.

The existing `model-railway-turnout-routing.mjs` and
`model-railway-turnout-track-graph.mjs` modules are deterministic domain prototypes.
They validate route intent, revisions, turnout reservations, and connected graph steps.
They are not connected to an FSM_API runtime, persistent event stream, FSM_REST, or the
Physics train controller yet.

## FSM_API integration shape

Use the native integer-backed API from the FSM_API `development` source:

1. Define stable integer identities for the turnout FSM, its processing group, and its
   states. Keep the identity mapping in versioned railway domain/catalogue data; do not
   derive IDs from display names at runtime.
2. Build the definition with
   `TheSingularityWorkshop.FSM_API.IntegerBacked.FsmApi.Create.CreateFiniteStateMachine`,
   `FSMBuilderInt.State`, `WithInitialState`, `Transition`, and
   `BuildDefinition`.
3. Register the definition with
   `IntegerBacked.FsmApi.Create.RegisterDefinition` and create instances with
   `IntegerBacked.FsmApi.Create.CreateInstance`.
4. Bind a railway-owned POCO implementing `IStateContext`. The context is caller-owned:
   FSM_API does not own or dispose it. Its `IsValid` flag is a computation gate, not a
   command to destroy or unregister the FSM instance.
5. Let validated commands update command inputs in the context and let guarded FSM
   transitions decide whether the operational state changes. Do not use a forced
   transition as a substitute for validating an operator command.
6. Expose the current FSM state and validated domain snapshot to Physics, GUI, and
   FSM_REST through explicit adapters. These consumers must not maintain competing
   copies of turnout authority.

The integer-backed API exposes `FSMHandleInt` and integer state identity; retain that
representation through definition and runtime execution. Do not introduce a parallel
string-state registry for the railway.

## State and safety model

The eventual state model must distinguish at least:

- aligned straight and aligned diverging;
- reserved/locked for a specific train;
- detector-confirmed occupancy versus route reservation;
- unavailable/faulted or contradictory detector state.

Reservation is not proof of physical occupancy. A command must not release a reservation
merely because a train's planned route ended; release requires the authoritative
occupancy/clearance policy to confirm the protected section is clear.

A route request is accepted only when all relevant topology, turnout, block, signal,
reservation, and revision checks pass. Multi-device route acquisition must be atomic from
the railway domain's perspective: if any requested resource cannot be acquired, no
partial authority may escape. Until the authoritative transaction mechanism is integrated,
the current single-turnout reservation prototype must not be represented as network-wide
dispatching or multi-train interlocking.

Physics receives a validated movement authority/next graph edge. If the authority is
missing, stale, revoked, or blocked, Physics must brake/hold rather than teleport or
continue on a stale path. The visible switch blades and GUI status must render the same
authoritative state; animation is not a source of truth.

## Required integration proof

- [ ] An integer-backed FSM_API definition and instance control one turnout's operational
      state using a caller-owned `IStateContext`.
- [ ] Commands with stale revisions, invalid positions, or conflicting reservations are
      rejected without changing the authoritative state.
- [ ] Two trains cannot acquire conflicting block/turnout authority; acquisition is
      all-or-nothing across a multi-device route.
- [ ] Occupancy detection and reservation ownership remain distinct and independently
      testable.
- [ ] A train traverses graph edges through the Physics controller without teleportation;
      loss of authority causes a safe hold.
- [ ] FSM_REST reads and commands the same runtime state through its existing contracts.
- [ ] GUI controls, visible switch geometry, Physics, and replay all reflect the same
      state revision.
- [ ] State and event restoration reproduces the same route/authority decisions.

## Guardrails

Do not add a second renderer, REST framework, or authoritative JavaScript state machine.
Do not publish NuGet packages, change `master`, or add dependencies to accomplish this
integration. Keep the current JavaScript prototype useful as a deterministic contract and
test fixture until the FSM_API-backed runtime replaces it.
