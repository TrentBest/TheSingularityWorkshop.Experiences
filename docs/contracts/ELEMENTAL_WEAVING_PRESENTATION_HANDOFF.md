# Elemental Weaving presentation handoff

## Decision

The Academy's production presentation must use the Workshop rendering stack:

`Experiences snapshot → Renderer → Visualize → host surface`

Do not build a parallel renderer in the Academy, whether SVG, Canvas, WebGL, Three.js, or a bespoke browser drawing layer. SVG remains acceptable for documentation, inspection, and explicitly labelled teaching artifacts; it is not the production rendering target for this Experience.

The existing browser lesson remains a **simulated teaching preview** while the real path is built. Its rune/thread/sphere illustration is not the C# evaluator, not a live tracked-hand view, and not the production Renderer/Visualize output. Do not remove it until a replacement visitor path exists, but do not extend it as the target architecture.

## Ownership and data flow

1. **Experiences** owns authoritative spell and lesson state: recipe, rune identities and deterministic placements, Spirit/Soul policy, accepted procedure evidence, progress, strain/recovery/burnout, interruption, completion, and observer-perception policy.
2. Experiences publishes an immutable, revisioned presentation snapshot. The first implemented Academy snapshot carries stable semantic IDs, rune placements, thread progress, sphere state, observer visibility decisions, guidance affordances, coordinate-frame identity, and source/observer revisions. It does not yet carry hand-pose coordinates, explicit thread endpoint geometry, or a renderer resource catalog; those must come from the appropriate host/provider and scene-resource composition, never be fabricated by the Experience.
3. **Renderer** consumes the host's observer context and Experience-owned semantic scene inputs. It owns Event Horizon/bucket classification, representation choice, and renderer-neutral `RenderFrame` output. It must preserve stable entity/part identity and source/observer provenance. It does not own spell rules or visual treatment.
4. **Visualize** consumes the existing Renderer adapter output, resolves resource identities/ranges, manifests geometry/materials/instances, reuses valid work, and executes the selected backend. It owns no Academy game rules, input acquisition, or host lifecycle.
5. **AnyApp/MyVR/WebApp** own device/window/browser lifecycle, input mapping, camera/observer updates, and the final surface. The same semantic snapshot and Renderer frame contract should remain host-neutral.

## Existing contracts to reuse

- Renderer already has immutable `RenderFrame` / `RenderDrawCommand` values with geometry/material IDs, transforms, index ranges, representation, entity/part identity, and source/observer provenance.
- Visualize already has `RendererFrameAdapter`, `VisualizerFrame`, resource-provider/resolver contracts, and a GPU workload path.
- Visualize's Vulkan proof path can provide the first non-SVG executable correctness proof. Software Vulkan readback is correctness evidence only; it is not physical-GPU performance or live AnyApp/MyVR presentation.
- The Renderer adapter is an integration boundary. Experiences must not add an upward dependency from Renderer to Visualize or place rendering implementation in the domain project.
- MicroBundleRepository/FSM_COS and the host own exact artifact resolution and capability composition. A project reference used only for source integration tests is not a substitute for runtime manifest composition.

## First scene

The first spatial Academy scene should be deliberately small and meaningful:

- a casting plane with five stable rune anchors;
- two hand/effector guide anchors, driven only by host-normalized observations (not yet present in the current snapshot contract; do not synthesize positions);
- thread segments whose progress is projected from authoritative Experience state, with endpoint geometry supplied by the scene/resource composition;
- a sphere whose growth is driven by the Experience evaluator's accepted progress;
- observer-dependent visibility for Spirit/Soul and in-progress manifestations;
- high detail near the active casting plane and cheaper context representations farther away.

The scene must not infer acceptance, spell completion, or burnout from animation, distance, frame rate, or pixel output.

## Evidence ladder

Keep these claims separate:

- **Domain-backed:** deterministic Experience snapshot and tests.
- **Renderer-backed:** exact source/observer revisions produce stable frame commands and representation choices.
- **Visualize-backed:** resource resolution and a non-SVG backend execute the frame with deterministic readback.
- **Host-backed:** AnyApp/MyVR/WebApp actually presents the result and owns input/surface lifecycle.
- **Hardware-verified:** the identified physical device/runtime is exercised. A software-Vulkan test or successful build does not satisfy this level.

## Active coordination

- Experiences consumer and snapshot work: [#80](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/80)
- Experiences rendering migration: [#88](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/88)
- Visualize non-SVG 3D proof: [Visualize #67](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/67)
- Renderer observer-to-presentation handoff: [Renderer #29](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/issues/29)
- MyVR host adapter: [MyVR #47](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/47)

No Visualize/Renderer NuGet package dependency is introduced here. Any runtime capability dependency remains subject to CiAi's exact-commit dependency gate.
