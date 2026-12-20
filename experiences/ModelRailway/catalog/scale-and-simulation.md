# Railway scale and simulation contract

**Status:** domain contract for the hobby-space catalogue; full-size operation is a future extension, not a first-slice feature.

## Scale is not the physics model

A catalogue scale describes the physical representation and dimensions of a model. It does not, by itself, define the locomotive's motor, electrical supply, gearing, traction, braking, mass, or operating performance. HO, N, Z, O, G and 1:1 are not interchangeable simulation presets, and track gauge must not be inferred from a scale label.

The catalogue's `scaleDefinitions` records nominal representation ratios. The initial examples include HO (1:87), N (1:160), Z (1:220), and FULL_SIZE (1:1). These are scale descriptors only. Product-specific gauge compatibility and manufacturer specifications remain separate claims with their own provenance.

## Two simulation contexts

1. **Scale-model locomotive:** simulate the actual model being operated. A model-specific profile describes its motor and drive arrangement, electrical pickup and supply, controller limits, gearing, wheel/rail interface, measured or estimated mass, and braking behavior. Electric HO is not a miniature steam locomotive just because its prototype was steam; its model motor and electrical system determine how the model responds.
2. **Prototype vehicle:** simulate a real-world locomotive and train using prototype parameters and an explicitly declared physical model. This is a separate future context and must not silently inherit scale-model parameters.

When a player enters a model locomotive's cab, the active vehicle context is the selected model's simulation profile. The scale sets representation and geometric context; the selected model's parameter set controls the modeled operating behavior. Prototype horsepower or speed metadata is not substituted for model motor data.

## Dimensional and evidence rules

- Keep canonical physical quantities dimensioned and unit-labelled. Do not use a scale multiplier as a substitute for force, energy, power, voltage, current, torque, or mass.
- Record parameter provenance and maturity: illustrative, derived, fitted, or validated.
- Mark measured model behavior separately from manufacturer claims and estimated values.
- Where a model's motor/electrical characteristics are unknown, use an explicitly illustrative profile or leave propulsion unavailable; do not invent a realistic-looking number.
- Any conversion between model geometry and prototype-equivalent dimensions must be explicit and reversible. It must not alter the selected model's actual operating parameters.
- Full-size / 1:1 is a valid future scale context in the catalogue vocabulary, but does not imply real-world GPS, point-cloud, route, or railway-network integration.

## First-slice boundary

The first playable target remains a modest HO hobby layout inside the shop's rented bay. Catalogue and simulation contracts should not prevent future N, Z, other scales, user-defined ratios, or 1:1 contexts, but no global-world railway or real-world data ingestion is part of this implementation.
