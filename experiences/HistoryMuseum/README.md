![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# History Museum — Experience preforge

**Status:** authored experience plan; not a claim that a museum venue, exhibit runtime, or historical-content bundles are implemented.

The History Museum is a persistent Singularity Universe destination for exploring human history through curated, inspectable exhibits. An exhibit is a **booth within the museum**: a focused encounter with a subject, supported by independently versioned MicroBundles and composed into the visitor's current Experience.

The first planned booth is **Castle Sieges**. It connects historical context to the existing Castle Siege authored scene and, when available, the Physics-owned experiment. It must not merge those authorities into one monolithic “history bundle.”

## Ownership boundaries

| Concern | Owner |
|---|---|
| Museum identity, visitor journey, exhibit placement, curatorial sequencing | Experiences / History Museum |
| Historical claims, source references, chronology, uncertainty and interpretation | Versioned historical-content bundles, authored and reviewed in the Experience domain |
| Castle, terrain, apparatus, stable authored object identities | Castle Siege Experience content |
| Trajectory, target intersection, impact and physical outcomes | TheSingularityWorkshop.Physics |
| Visitor controls, narration, camera, accessible presentation | WebPage / WebApp manifestation |
| Drawing and visual representation | Visualize / Renderer or host presentation |
| Artifact retrieval and immutable version/hash | MicroBundleRepository |
| Dependency resolution and runtime composition | FSM_COS |
| Stateful behavior and lifecycle coordination | FSM_API at the appropriate boundary |

The museum is an Experience, not a new engine, global knowledge database, physics solver, or composition host. The host composes capabilities; it does not decide whether a historical claim is true.

## Grand Hall — the first inhabitable room

The museum's first spatial destination is the **Grand Hall**, designed as a genuinely walkable first-person environment rather than a web gallery with a 3D backdrop. Its initial architectural target is 40 m wide × 28 m deep × 6 m clear interior height: a large open floor, a monumental double-height ceiling, long sightlines, and freestanding exhibit podiums.

The visitor arrives inside the room at human scale, looks and walks freely, approaches podiums, and operates the museum through live GUI controls attached to those physical objects. GUI is the museum's control system, not a separate editor or decorative overlay.

See [Grand Hall spatial and podium design](GRAND_HALL_DESIGN.md) for the room envelope, spatial layout, podium contracts, visitor loop, cross-repository ownership, and first executable acceptance slice. This is an authored design contract; it does not claim that the room or its runtime is already implemented.

The Experiences-owned domain seed now lives in `src/HistoryMuseum/GrandHallDefinition.cs` and is exercised by `tests/HistoryMuseum.Tests`. It validates the 40 × 28 × 6 m minimum envelope, local-metre placement and approach clearances, distinct podium/surface/action identities, and target ownership. Initial podium actions are deliberately marked `DeclaredNotExecutable`: the catalogue does not pretend that GUI surfaces, host dispatch, or exhibit state transitions are live before their owning repositories integrate them.

The first Experience-owned 3D placement schedule now lives in `src/HistoryMuseum/GrandHallSpatialLayout.cs`. It defines a stable scene identity/revision and a local right-handed, Y-up metre frame, then describes the floor, ceiling, four walls, perimeter columns, and podium placements as authored spatial objects with stable logical content keys. Podium centers and footprints are derived from `GrandHallDefinition`, not re-entered as competing coordinates. The first source-owned asset publication now lives in `src/HistoryMuseum/GrandHallAssetCompiler.cs`. It compiles that schedule plus an explicit material profile catalog into deterministic, revisioned CPU mesh/material payloads for every object. Geometry is a canonical unit box, so the authored placement dimensions are applied exactly once by the host transform rather than being baked into the mesh and scaled again. The current assets are intentionally labelled `procedural-blockout`: actual indexed box meshes and declared material parameters, not finished museum art or historical material claims. The publication carries stable object/content identities, local-frame/unit metadata, and per-object SHA-256 digests; unresolved or extra content keys, invalid profiles, future material revisions, and conflicting material identities fail closed. It contains no Renderer/Visualize IDs, GPU handles, or collision data. AnyApp remains responsible for resolving these Experience-owned payloads into host bindings; Renderer and Visualize own representation and manifestation, while Physics owns collision/world building. This is still an asset publication and CPU integration seam—not a playable room or proof of GPU pixels.

A first cross-repository adapter now lives in `src/HistoryMuseum.GuiIntegration`. It maps each Museum-owned surface/target identity onto GUI's existing `GuiWorldSurface` and `GuiWorldSurfaceTargetBinding` contracts. The host must provide actual 3D placement, orientation, coordinate space, and panel dimensions; the adapter does not infer these from the Museum's 2D room layout. Tests run against the GUI repository's `development` source. This proves semantic-tree membership only—not physical hit testing, host authorization, executable actions, or a walkable room.

## First vertical slice

1. Establish a museum destination with an exhibit index and a clear “enter booth / return to museum” journey.
2. Present one Castle Sieges booth using versioned historical context, a timeline, a glossary, source notes, and an inspectable scene.
3. Distinguish **documented evidence**, **scholarly interpretation**, **uncertain or disputed claims**, and **illustrative reconstruction** in both content and UI.
4. Link historical objects to the Castle Siege authored content through stable semantic IDs, not duplicate scene definitions.
5. Offer a clearly labeled experiment only when it consumes actual Physics outputs. A historical explanation can exist before the solver integration is complete.
6. Preserve exhibit/content versions and provenance so a visitor's result or lesson can be reproduced against the exact material shown.

## The wider Siege Wing

Castle Sieges is the first booth in a broader proposed **Siege Wing**, where visitors can explore siege and defense across documented history, epic and literature, and science fiction. The shared learning questions cover objectives, terrain, fortification, logistics, technology, time, and consequences; each domain keeps its own evidence rules. Historical claims, literary narrative, fictional canon, interpretation, reconstruction, and simulation output must remain visibly distinct.

See [Siege Wing design](SIEGE_WING_DESIGN.md) for the cross-domain architecture, proposed bundle vocabulary, visitor journey, and implementation gates. The wing is a design plan, not an implemented runtime or a claim that these content bundles already exist.

## Initial booth contract

See [Castle Sieges exhibit design](exhibits/CastleSieges/EXHIBIT_DESIGN.md) for the proposed content-bundle map, visitor flow, learning objectives, provenance rules, and implementation gates.

## Authoring rules

- A booth is a composition of focused capabilities, not a single all-purpose bundle.
- Historical context is independent of visual assets and simulation. The same content should support a text exhibit, guided tour, diagram, classroom activity, or future interactive reconstruction.
- Every factual claim should carry source/provenance metadata appropriate to its strength. Do not invent citations or present a plausible reconstruction as direct historical evidence.
- Dates and regional labels must make scope explicit; “medieval” is not one uniform culture, technology, or century.
- Explain siege warfare through logistics, engineering, fortification, disease, diplomacy, civilian experience, and consequences—not just weapons and spectacle.
- Use stable semantic IDs for people, places, events, objects, claims, and sources. Display names may change without breaking references.
- Do not claim a historical-content bundle, persistent museum, guided narration, or Physics-backed exhibit is implemented until its artifacts and runtime path exist and are tested.

## Related source of truth

- [Castle Siege Experience](../CastleSiege/README.md)
- [Castle Siege MicroBundle growth plan](../CastleSiege/design/MICROBUNDLE_GROWTH_PLAN.md)
- [Singularity Universe model in WebPage](https://github.com/TrentBest/WebPage/blob/development/docs/SINGULARITY_UNIVERSE.md)
- [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain)
- [MicroBundleRepository](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository)

---

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop" aria-label="The Singularity Workshop living avatar">
    <img src="https://raw.githubusercontent.com/TrentBest/WebPage/development/TheSingularityWorkshop/wwwroot/Images/TheSingularityWorkshopLivingAvatar.svg" alt="The Singularity Workshop living avatar — a digital vortex converging on its central eye" width="112" />
  </a><br />
  <strong>The Singularity Workshop</strong><br />
  <em>If a picture is worth a thousand words, what is a living picture worth?</em><br />
  <a href="https://github.com/TrentBest">GitHub</a> · <a href="https://www.patreon.com/TheSingularityWorkshop">Support the Workshop</a>
</p>
