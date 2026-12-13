# Elemental Weaving domain

This project contains the first host-neutral executable domain slice for the Elemental Weaving Academy.

## Implemented
- Five stable Academy aspects: Fire, Water, Air, Earth and Spirit.
- Material emblem grammars: each emblem's substance, motion/structure and readability evidence its element rather than merely displaying a colored icon.
- Distinct acoustic identities from quiet texture through sustained body to peak character, with a spatial character for each aspect.
- Recipe-authorized casting audio cue data with normalized intensity and sequence metadata.
- Shared-world audibility: magical visual-perception rules do not mute casting sound for observers who cannot see in-progress magic.
- A deterministic regular-pentagon rune layout with Spirit fixed at the upper vertex and the four common elements permuted from a seed.
- A dual-trigger casting-admission gate over host-normalized input state.
- Distinct alignment-required, reinforcing and reductive policy references.

## Not implemented
This project does not acquire controller/hand input, evaluate spatial affordances, synchronize multiple effectors, evaluate spell recipes, calculate strain/burnout, apply SURPS rules, render particles, play spatial audio, or connect to MyVR/ServerApp.

Spirit is the current canon-bound alignment aspect. The lower Soul variant remains gated on authoritative SURPS terminology and must not be invented locally. SURPS references are opaque; no local thresholds, alignment deltas, spell costs or consequences are inferred. MyVR and Gestures retain their device and procedure responsibilities.

Run focused tests with:

    dotnet test tests/ElementalWeaving.Tests/TheSingularityWorkshop.Experiences.ElementalWeaving.Tests.csproj --configuration Release
