# Model Railway browser scene exporter

This console sample is the typed bridge between the JavaScript starter-layout/rolling-stock compilers and the Workshop Renderer / Visualize integration.

## Generate the browser frame

From a Workshop checkout with Visualize, Renderer, FSM_API, ProtocolAi, and MicroBundleDomain at the sibling paths expected by the integration projects:

```bash
node experiences/ModelRailway/layout/create-model-railway-showcase-input.mjs artifacts/model-railway-frame-input.json artifacts/railway-manifest.json
dotnet restore samples/ModelRailwayShowcase/ModelRailwayShowcase.csproj
dotnet run --project samples/ModelRailwayShowcase/ModelRailwayShowcase.csproj --configuration Release -- artifacts/model-railway-frame-input.json artifacts/model-railway-scene.json
```

The output is the exact `visualize.browser-submission.v1` envelope produced by `ModelRailwayVisualFrameFactory` and `VisualizerFrameSubmissionExporter`. The Pages workflow stages the Visualize-owned browser runtime beside that envelope and publishes the player at:

`https://trentbest.github.io/TheSingularityWorkshop.Experiences/model-railway/`

The player uses the exported geometry/material resources and updates the train's world transforms through the Visualize browser backend. Motion is deterministic host kinematics for the first playable milestone; it is not yet a live Renderer observer loop or Physics-owned rail dynamics.
