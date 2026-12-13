# Elemental Weaving domain

This project contains the first host-neutral executable domain slice for the Elemental Weaving Academy.

## Implemented

- Six distinct elemental identities: Fire, Water, Air, Earth, Spirit and Soul.
- Element-authored emblem material descriptions and distinct quiet-to-peak acoustic identity descriptions.
- A deterministic, seed-driven regular-pentagon layout with exactly four common elements and exactly one of Spirit or Soul.
- Spirit anchors the upper vertex; Soul anchors the lower vertex. The four common elements permute across the remaining vertices.
- Normalized rune-plane coordinates, configurable radius, coordinate-frame identity and stable vertex indices.
- Recipe-authorized casting audio cue data with finite normalized intensity, sequence validation, and shared-world audibility semantics.

The rune-layout generator uses fixed SplitMix64 and Fisher–Yates permutation so a seed produces the same common-element ordering across supported runtimes. The five coordinates form a configurable-radius regular pentagon in a declared coordinate frame. Seed zero is covered by a golden vector shared with the browser lesson preview.

## Explicitly not implemented

This project does not yet implement Spirit/Soul vertical emblem composition, dual-trigger casting admission, spell recipes or phase evaluation, gesture synchronization, hand/arm contribution, strain or burnout, SURPS policy references or consequence evaluation, visual rendering, audio assets/playback, Quest tracking, MyVR presentation, or companion compute.

The audio records describe semantic intent only. Hosts own asset resolution, spatialization, mixing, output safety and device playback. The Academy does not infer spell success from sound or presentation.

## Authority boundaries

Experiences owns elemental identities, casting layout, spell recipes and progression. StoryBuilder owns school canon, characters, campus places, scenes and continuity. SURPS owns alignment and character-rule consequences. Gestures owns reusable procedure evaluation. MyVR owns device observations and immersive presentation. Renderer/Visualize own reusable visual representation. Hosts own output and device integration.

No SURPS thresholds, costs, alignment deltas or consequences are invented here. No cross-repository package dependency is introduced without source and dependency-policy evidence.

Run focused tests with:

    dotnet test tests/ElementalWeaving.Tests/TheSingularityWorkshop.Experiences.ElementalWeaving.Tests.csproj --configuration Release
