![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Capsule Clinic browser slice

Run a small playable Capsule Clinic session in a browser. The Experiences session remains authoritative for game state, rules, keyboard mapping, intent validation, and accepted-command sequencing. The arena SVG is manifested from its snapshot through **Renderer → Visualize → GUI.SVG**.

## Run it

The presentation bridge is source-linked while these Workshop packages are being developed together. From the Experiences repository root, check out the integration sources at these paths:

- `VisualizeSource/`: `TrentBest/TheSingularityWorkshop.Visualize`, branch `development`.
- `VisualizeSource/integrations/RendererAdapter/RendererSource/`: `TrentBest/TheSingularityWorkshop.Renderer`, branch `development`.
- `VisualizeSource/integrations/GuiSvg/GuiSource/`: `TrentBest/TheSingularityWorkshop.GUI`, branch `development`.

Then run:

    dotnet run --project samples/CapsuleClinic.Web/CapsuleClinic.Web.csproj --urls http://127.0.0.1:5088

Open http://127.0.0.1:5088. Use arrow keys to move/rotate/drop and Space to hard-drop. The five on-screen controls provide the same inputs.

## What this demonstrates

- Real browser keyboard and button events.
- Key mapping to stable `capsule.*` intent identifiers.
- Authoritative command validation and monotonically sequenced accepted commands.
- A fresh authoritative snapshot after each submitted intent.
- Four-pane arena rendering from the captured snapshot through Renderer, Visualize, and GUI.SVG.
- A server-generated `visualize.browser-submission.v1` JSON envelope at `GET /api/browser-submission`, carrying the exact source and fixed observer revisions for the existing Visualize WebGPU runtime.
- Accessible control labels, keyboard focus indication, and live status feedback.

## Browser WebGPU handoff

`GET /api/browser-submission` captures the same authoritative session snapshot used by the SVG path, exports it through `CapsuleClinicRenderSceneSnapshotFactory.Export`, and returns the immutable browser-v1 envelope. The sample's observer is currently fixed at `capsule-clinic/main`, revision 1. A host that changes camera or viewport state must advance that revision and request a fresh Renderer evaluation/export; changing only the view matrix is not sufficient.

This endpoint establishes the producer-to-runtime transport handoff. The original `/` route continues to display CPU-generated SVG. The separate `/browser.html` route now loads the existing Visualize browser runtime and submits this endpoint's response to its WebGPU backend. The WebGPU host assets are linked directly from the Visualize source checkout during build; they are not copied into a separately maintained Experiences runtime. The page supplies the exact observer sample carried by the exported envelope and refreshes the frame after accepted or rejected input.

## Browser WebGPU verification boundary

The browser page is a real runtime consumer, but this is not yet an FPS/3D scene: the Capsule Clinic producer still exports its established orthographic XY arena view. CI verifies that the page and all five Visualize-owned ES modules are served, and the existing browser-slice job validates the producer envelope and input lifecycle. A successful HTTP smoke test is not browser pixel evidence. WebGPU pixels must be captured and inspected in a supported browser separately; the current host does not claim Quest hardware validation or a live movable-camera observer loop.

## Boundary

Experiences owns the game session and authoritative state. The integration project maps an immutable snapshot into Renderer draw commands and Visualize resources; the Renderer adapter carries the frame into Visualize, and GUI.SVG produces the SVG document returned by `GET /api/arena.svg`. Rendering does not advance game rules or authorize player intents. The room is in-process; this is not network multiplayer. The separate Petri-dish Lab Mode is not part of this puzzle.

## Build and test

    dotnet build samples/CapsuleClinic.Web/CapsuleClinic.Web.csproj --configuration Release
    dotnet test tests/CapsuleClinic.Tests/TheSingularityWorkshop.Experiences.CapsuleClinic.Tests.csproj --configuration Release

The browser workflow checks out the source repositories, builds the integration graph, and smoke-tests the authoritative state, SVG, browser-submission envelope, accepted-input, and invalid-input endpoints.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/Avatar.jpg" alt="The Singularity Workshop avatar" width="180" /></p>
