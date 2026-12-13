# Elemental Weaving domain

This project contains the host-neutral executable domain foundation for the Elemental Weaving Academy.

## Implemented
- Six aspect identities: Fire, Water, Air, Earth, Spirit and Soul. Each cast presents four common aspects and exactly one of the two alignment aspects.
- Material emblem grammars: each aspect has a primary medium, motion/structure and readability cue.
- Distinct acoustic identities from quiet texture through sustained body to peak character, plus a spatial character.
- Recipe-authorized casting audio cue data with normalized intensity, sequence metadata and stable asset IDs.
- Six original mono WAV SFX assets plus a manifest, packed as domain content; the consuming host owns spatialization, mixing, attenuation and playback.
- Shared-world audibility: magical visual-perception rules do not mute casting sound for observers who cannot see in-progress magic.
- A deterministic regular-pentagon rune layout: Spirit occupies the upper vertex, Soul the lower vertex, and the four common aspects are permuted from a stable seed.
- A dual-trigger casting-admission gate over host-normalized input state.
- Distinct alignment-required, reinforcing and reductive policy references.

## Not implemented
This project does not acquire controller/hand input, evaluate spatial affordances, synchronize multiple effectors, evaluate spell recipes, calculate strain/burnout, apply SURPS rules, render particles, play spatial audio, or connect to MyVR/ServerApp.

The catalog uses Soul as the owner's intended term, not Darkness. The WAV assets are original procedural synthesis authored for this Experience; no third-party samples are used. Eligibility and consequences remain SURPS-owned; the Experience stores opaque references and does not invent thresholds, alignment deltas, spell costs or consequences. MyVR and Gestures retain their device and procedure responsibilities.

Run focused tests with:

    dotnet test tests/ElementalWeaving.Tests/TheSingularityWorkshop.Experiences.ElementalWeaving.Tests.csproj --configuration Release
