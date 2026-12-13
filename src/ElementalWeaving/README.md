# Elemental Weaving domain

This project contains the first host-neutral executable domain slice for the Elemental Weaving Academy.

## Implemented
- Six stable elemental identities: Earth, Water, Air, Fire, Spirit, and Soul.
- Element-authored glyph, material, particle, and audio-profile identifiers.
- A deterministic regular-pentagon rune layout with exactly four common elements and one mutually exclusive Spirit/Soul alignment emblem.
- Spirit at the upper vertex and Soul at the lower vertex.
- A dual-trigger casting-admission gate over host-normalized input state.
- Distinct alignment-required, alignment-reinforcing, and alignment-reductive policy references.
- A host-neutral elemental sound intent with normalized authored intensity.

## Not implemented
This project does not acquire controller/hand input, evaluate spatial affordances, synchronize multiple effectors, evaluate spell recipes, calculate strain/burnout, apply SURPS rules, render particles, play spatial audio, or connect to MyVR/AnyApp/ServerApp.

The SURPS reference is deliberately opaque. No local thresholds, alignment deltas, spell costs, or consequences are invented. MyVR and Gestures retain their device and procedure responsibilities. No package dependency is added until source/package and dependency-policy gates are satisfied.

Run focused tests with:

    dotnet test tests/ElementalWeaving.Tests/TheSingularityWorkshop.Experiences.ElementalWeaving.Tests.csproj --configuration Release
