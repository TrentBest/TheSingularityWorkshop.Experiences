# HO rolling-stock geometry contract

`createHoRollingStockMesh` compiles an explicitly dimensioned HO rolling-stock asset into separate, stable semantic mesh parts. The first parametric vocabulary includes body shell, roof, windows/glazing, doors, underframe, bogie frames, wheelsets, couplers, and locomotive-specific cab, hood, and headlights.

- Geometry is expressed in metres in a rolling-stock-local coordinate frame.
- HO gauge defaults to 16.5 mm between inner rail faces; wheel radius, wheel thickness, body dimensions, axle inset and window count are explicit parameters.
- Parts remain separate and carry semantic roles and material keys. This preserves the ability to assign real Visualize geometry/material resources rather than flattening a train into an opaque mesh.
- Near/mid/far tiers reuse stable part identities. Near includes all detail; mid removes selected fine parts; far keeps body, roof and wheel silhouettes.
- The compiler validates dimensions, finite vertex positions, triangle index generation and supported stock kinds. Tests cover the parametric freight car and locomotive vocabulary plus distance-tier reduction.
- This is procedural showcase geometry, not manufacturer-specific product geometry, an exact historical locomotive, or a claim of validated rolling-stock physics. The dimensions are illustrative HO scene parameters.
- It does not assign Renderer or Visualize resource IDs, register resources, create a RenderSceneSnapshot, or claim that a train is already rendered. The next adapter must turn these actual part buffers into registered Visualize resources and connect them to Renderer with coherent source/observer revisions.

The visual-first acceptance contract is tracked in [issue #95](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/95).