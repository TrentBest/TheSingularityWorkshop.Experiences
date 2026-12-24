# Model Railway browser Physics runtime

This project compiles the Physics repository's \`HoElectricTrainStepper\` into a .NET 10 browser WebAssembly runtime. The existing Pages player calls the exported C# methods through the .NET JavaScript interop surface.

## Authority

- Physics owns the equations and authoritative longitudinal train state.
- Experiences supplies bounded controller intent (throttle, brake, direction), fixed timestep, and authored route conditions.
- The browser adapter sends commands to the C# WebAssembly API and receives immutable Physics observations.
- The renderer samples the authored closed track from Physics-integrated route distance. It does not calculate speed, assign position, wrap the Physics distance, or infer traction.
- The player receives the actual Physics observation fields, including force, adhesion, slip, energy, and parameter maturity.

The browser runtime uses the same explicitly illustrative HO profile and electrical envelope as the deterministic showcase trace: 12 V supply, 0.5 A current limit, 0.35 kg locomotive, 4 mm driven-wheel radius, and two passive cars. These are authored demonstration inputs, not manufacturer specifications or measured calibration.

## Browser API

\`ModelRailwayPhysicsRuntime.Reset()\` restores the initial state.

\`ModelRailwayPhysicsRuntime.GetState()\` returns the current Physics-owned state as JSON.

\`ModelRailwayPhysicsRuntime.Advance(throttle, brakeForceNewtons, direction, gradeRadians, deltaTimeSeconds)\` advances exactly one Physics step and returns the complete observation as JSON. The browser cannot supply position or velocity.

The JS adapter uses a fixed-step accumulator at 60 Hz. Stop and reversal commands apply braking through Physics; they do not set speed to zero or flip its sign. The route distance remains unwrapped in the Physics state. Only the presentation sampler wraps it around the authored closed route.

## Build and publish

The project references the sibling Physics source checkout directly; no NuGet package is added or published.

\`\`\`bash
dotnet workload install wasm-tools
dotnet publish integrations/ModelRailway.BrowserPhysics/TheSingularityWorkshop.Experiences.ModelRailway.BrowserPhysics.csproj \\
  --configuration Release \\
  --output docs/site/model-railway/physics-runtime \\
  -p:WorkshopUsePhysicsRepositorySource=true
\`\`\`

The Pages workflow publishes the complete WebAssembly runtime beside the Model Railway player and validates that the runtime loader and compiled WASM module are present.

## Model limits

This is still the Physics-owned longitudinal reduced-order HO model: one equivalent driven-wheel set and aggregated passive-car mass/resistance. It does not model articulated bogies, per-car coupler dynamics, derailment, collision response, or deformation. Every parameter remains labelled illustrative until calibrated against identified measurement data.
