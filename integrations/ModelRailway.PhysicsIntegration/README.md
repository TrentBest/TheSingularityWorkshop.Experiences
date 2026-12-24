# Model Railway Physics integration

This source integration calls the Physics repository's HO electric locomotive stepper and projects one calculated fixed step into a bounded, read-only Experience observation.

## Ownership

- Experiences supplies the accepted layout revision, stable session identity, monotonic observation revision, controller intent, local grade, track supply, locomotive definition and consist definition.
- Physics calculates motor/electrical state, tractive effort, adhesion, resistance, braking, wheel speed/slip, energy, and the integrated longitudinal train state.
- The route distance returned by Physics remains authoritative. Experiences may map that scalar distance onto accepted track geometry for presentation, but must not wrap, snap, clamp, or overwrite it as a movement solver.
- Renderer and Visualize consume the resulting pose; they do not calculate train motion.
- Hermit receives only the resulting immutable observation and its evidence labels. It has no mutation authority.

## Contract

The observation factory calls HoElectricTrainStepper.Advance exactly once. It requires the full 40-character Physics source commit SHA and host-supplied UTC observation time, exact layout revision identity, session identity, and monotonically increasing observation revision. A previous observation from another session, a regressing observation revision, or a regressing layout revision is rejected.

The result contains only primitive values, strings, and a read-only consist identity list. It records Physics parameter-set provenance and maturity on every step, as well as all available electrical, traction, resistance, braking, wheel-speed and slip evidence.

## Current model limits

The Physics model is longitudinal and reduced-order: one equivalent driven-wheel set and aggregated passive-car mass/resistance. It does not yet model individual articulated bogies/wheelsets, per-car coupler dynamics, derailment, collision response, or deformation. Illustrative default parameters are not manufacturer-calibrated. These limits are carried into each observation so Hermit and CreatorNetwork cannot narrate unsupported capabilities.

## Build and test

The integration uses a project reference to the sibling Physics source checkout; it does not add or publish a NuGet dependency.

Run dotnet test tests/ModelRailway.PhysicsIntegration.Tests/TheSingularityWorkshop.Experiences.ModelRailway.PhysicsIntegration.Tests.csproj -p:WorkshopUsePhysicsRepositorySource=true.

Set WorkshopPhysicsRoot if the Physics checkout is not located beside the Experiences repository. This source adapter is now consumed by the .NET 10 browser WebAssembly host in [ModelRailway.BrowserPhysics](../ModelRailway.BrowserPhysics/README.md). The Pages player sends controller commands to the Physics-owned stepper and maps its integrated distance to Visualize poses; the deterministic 120-step trace remains a separate reproducible evidence artifact.
