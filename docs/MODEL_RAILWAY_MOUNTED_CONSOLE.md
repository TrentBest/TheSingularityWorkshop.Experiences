# Model Railway — Mounted Console Interaction Boundary

The warehouse scene now has an initial browser-host interaction path for the physical operator console attached to the selected railway table.

## What is implemented

- The scene exporter supplies stable world-space positions and semantic intent names for four physical controls on each table.
- The browser projects the active table's control centers through the same observer view/projection matrices used to build the Renderer frame.
- A primary pointer press is treated as a console selection only when the pointer moves no more than five CSS pixels. Camera drags remain camera gestures.
- The picker chooses the nearest projected control inside a 30 CSS-pixel target radius.
- The host maps the allow-listed intents to the active Physics-owned train controller:
  - transport toggle starts the consist at the current throttle or invokes the controller's braking stop;
  - throttle decrease/increase adjusts the existing throttle slider in five-point increments;
  - direction reverse requests the opposite direction through the Physics controller.
- Projection, WebGPU clip-depth rejection, nearest-control selection, and hit-radius behavior have deterministic Node tests in `experiences/ModelRailway/layout/model-railway-console-pointer.test.mjs`. Semantic intent validation and the resolved start/stop, throttle, and direction commands are covered by `experiences/ModelRailway/layout/model-railway-console-browser-adapter.test.mjs`.

## Deliberate boundary

This is canvas pointer picking against authored in-world geometry. It is not yet a first-person walk-up interaction: the current browser camera is an orbit/pan/dolly observer, not an avatar with physical proximity.

The browser adapter creates a plain, versioned semantic envelope and a deterministic host command. It does **not** construct or impersonate the .NET `FSM_UserIO` types, invoke a .NET `SemanticInteraction` dispatcher, or claim a package-level runtime binding. The experience host validates the authored control/intent pair and applies the resolved command to its Physics-owned controller.

The production host integration still owns:

1. native source acquisition and release;
2. avatar proximity, focus, and interaction lifecycle;
3. conversion into the actual FSM_UserIO semantic value carriers;
4. domain validation and authorization;
5. command execution and side effects against Physics.

Camera gestures remain separate from train-operation intents. The existing side-panel controls remain available as diagnostics/fallback until the mounted console path is verified in the published Pages build and the next host manifestation is wired.

## Verification status

The source tests are committed, but they are not considered passed until the workflow for the exact commit reports success. This browser-host step must not be described as a completed FSM_UserIO integration or a walk-up/VR interaction.
