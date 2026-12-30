# Model Railway browser Physics runtime

This project compiles the Physics repository's `HoElectricTrainStepper` and the Experience-owned immutable observation factory into a .NET 10 browser WebAssembly runtime. The Pages player calls the exported C# methods through the .NET JavaScript interop surface.

## Authority and lineage

- Physics owns the equations and authoritative longitudinal train state.
- Experiences owns the revision-bound, immutable observation envelope and invokes Physics exactly once per accepted browser step.
- The browser supplies bounded controller intent (throttle, brake, direction), authored supply voltage/current limit, local grade, and fixed timestep; it cannot submit speed, position, or route distance.
- Each reset creates a new runtime session. Each observation binds the stable Experience/layout identity, monotonically increasing observation revision, UTC timestamp, previous exact Physics state, and full Physics source commit SHA.
- The Pages workflow captures the checked-out Physics commit with `git rev-parse HEAD`, validates the full 40-character SHA, and passes it as `WorkshopPhysicsSourceRevision`. The browser build fails closed when this provenance is missing or malformed; the mutable branch name is never stored as source identity.
- The renderer samples the authored closed track from Physics-integrated route distance. It may wrap distance for presentation only; it does not calculate speed, assign position, wrap the Physics observation, or infer traction.
- The player receives the actual Physics observation fields, including force, adhesion, slip, energy, parameter maturity, and session/revision provenance.

The browser runtime defaults to the explicitly illustrative HO electrical envelope used by the deterministic showcase trace: 12 V supply and 0.5 A current limit. The controller forwards its configured supply voltage and current limit to Physics on every step, allowing the host to author a different envelope within the Physics validation limits. The demonstration profile uses a 0.35 kg locomotive, 4 mm driven-wheel radius, and two passive cars. These are authored inputs, not manufacturer specifications or measured calibration.

## Browser API

- `ModelRailwayPhysicsRuntime.Reset()` restores the initial state and begins a new session lineage.
- `ModelRailwayPhysicsRuntime.GetState()` returns the current Physics-owned longitudinal state as JSON.
- `ModelRailwayPhysicsRuntime.GetObservation()` returns the last immutable Experience observation, or null before the first step.
- `ModelRailwayPhysicsRuntime.Advance(throttle, brakeForceNewtons, direction, supplyVoltageVolts, supplyCurrentLimitAmperes, gradeRadians, deltaTimeSeconds)` invokes the observation factory exactly once, which invokes one Physics step and returns a provenance-bound browser envelope.

The JS adapter uses a fixed-step accumulator at 60 Hz. Stop and reversal commands apply braking through Physics; they do not set speed to zero or flip its sign. The route distance remains unwrapped in the Physics state. Only the presentation sampler wraps it around the authored closed route.

## Build and publish

The project references the sibling Physics source checkout directly and links the Experience observation factory source; no NuGet package is added or published.

```bash
dotnet workload install wasm-tools
PHYSICS_SHA="$(git -C TheSingularityWorkshop.Physics rev-parse HEAD)"
dotnet publish integrations/ModelRailway.BrowserPhysics/TheSingularityWorkshop.Experiences.ModelRailway.BrowserPhysics.csproj \
  --configuration Release \
  --output docs/site/model-railway/physics-runtime \
  -p:WorkshopUsePhysicsRepositorySource=true \
  -p:WorkshopPhysicsSourceRevision="$PHYSICS_SHA"
```

The Pages workflow publishes the complete WebAssembly runtime beside the Model Railway player and validates that the runtime loader and compiled WASM module are present.

## Model limits

This remains the Physics-owned longitudinal reduced-order HO model: one equivalent driven-wheel set and aggregated passive-car mass/resistance. It does not model articulated bogies, per-car coupler dynamics, derailment, collision response, or deformation. Every parameter remains labelled illustrative until calibrated against identified measurement data.
